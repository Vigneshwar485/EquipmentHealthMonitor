namespace EquipmentHealthMonitor.Models;

/// <summary>One snapshot of the equipment's sensors.</summary>
public record SensorReading(DateTime Time, double Temperature, double Vibration, double Pressure);

/// <summary>Result of analysing the latest reading against recent history.</summary>
public record HealthResult(
    double Score,
    string Status,
    IReadOnlyList<string> Alerts,
    double? ReadingsToFailure);
