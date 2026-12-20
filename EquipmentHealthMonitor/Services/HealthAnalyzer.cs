using EquipmentHealthMonitor.Models;

namespace EquipmentHealthMonitor.Services;

/// <summary>
/// Turns raw readings into a 0-100 health score, anomaly alerts (z-score),
/// and a simple predictive-maintenance forecast (linear regression on vibration).
/// </summary>
public class HealthAnalyzer
{
    // Nominal values and failure limits for each sensor
    public const double TempNominal = 80, TempLimit = 110;
    public const double VibNominal = 2.5, VibLimit = 8.0;
    public const double PressNominal = 100, PressTolerance = 15;

    private const int BaselineWindow = 30;   // readings used for anomaly baseline
    private const int TrendWindow = 40;      // readings used for the forecast
    private const double ZThreshold = 3.0;

    private readonly List<SensorReading> _history = new();

    public void Reset() => _history.Clear();

    public HealthResult Analyze(SensorReading reading)
    {
        var alerts = new List<string>();

        // 1. Anomaly detection against the previous window
        if (_history.Count >= 10)
        {
            var window = _history.TakeLast(BaselineWindow).ToList();
            CheckAnomaly("Temperature", reading.Temperature, window.Select(r => r.Temperature), alerts);
            CheckAnomaly("Vibration", reading.Vibration, window.Select(r => r.Vibration), alerts);
            CheckAnomaly("Pressure", reading.Pressure, window.Select(r => r.Pressure), alerts);
        }

        _history.Add(reading);

        // 2. Health score: weighted penalty per sensor
        double tempPenalty = Clamp01((reading.Temperature - TempNominal) / (TempLimit - TempNominal));
        double vibPenalty = Clamp01((reading.Vibration - VibNominal) / (VibLimit - VibNominal));
        double pressPenalty = Clamp01(Math.Abs(reading.Pressure - PressNominal) / PressTolerance);

        double score = 100 * (1 - (0.35 * tempPenalty + 0.45 * vibPenalty + 0.20 * pressPenalty));

        string status = score >= 80 ? "Healthy" : score >= 50 ? "Warning" : "Critical";

        // 3. Predictive maintenance: readings until vibration hits its limit
        double? readingsToFailure = ForecastVibrationFailure();
        if (readingsToFailure is <= 50)
            alerts.Add($"Maintenance advised: vibration limit in ~{readingsToFailure:F0} readings");

        return new HealthResult(score, status, alerts, readingsToFailure);
    }

    private static void CheckAnomaly(string name, double value, IEnumerable<double> baseline, List<string> alerts)
    {
        var data = baseline.ToList();
        double mean = data.Average();
        double std = Math.Sqrt(data.Sum(v => (v - mean) * (v - mean)) / data.Count);
        if (std < 1e-9) return;

        double z = (value - mean) / std;
        if (Math.Abs(z) > ZThreshold)
            alerts.Add($"{name} anomaly (z = {z:F1}): {value:F1}");
    }

    private double? ForecastVibrationFailure()
    {
        var recent = _history.TakeLast(TrendWindow).Select(r => r.Vibration).ToList();
        if (recent.Count < 15) return null;

        // Least-squares slope of vibration over time
        int n = recent.Count;
        double xMean = (n - 1) / 2.0, yMean = recent.Average();
        double num = 0, den = 0;
        for (int i = 0; i < n; i++)
        {
            num += (i - xMean) * (recent[i] - yMean);
            den += (i - xMean) * (i - xMean);
        }

        double slope = num / den;
        if (slope <= 1e-6) return null;                       // not degrading

        double fittedNow = yMean + slope * ((n - 1) - xMean); // trend value at latest reading
        return Math.Max(0, (VibLimit - fittedNow) / slope);
    }

    private static double Clamp01(double v) => Math.Min(1, Math.Max(0, v));
}
