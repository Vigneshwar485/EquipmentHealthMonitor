using EquipmentHealthMonitor.Models;

namespace EquipmentHealthMonitor.Services;

/// <summary>
/// Generates realistic engine-style sensor data: values drift as the
/// equipment wears, plus random noise and occasional vibration spikes.
/// </summary>
public class SensorSimulator
{
    private readonly Random _rng = new(42);
    private int _tick;

    public void Reset() => _tick = 0;

    public SensorReading Next()
    {
        _tick++;
        double wear = Math.Pow(_tick / 300.0, 2);   // 0 -> 1 over ~300 readings

        double temperature = 80 + 30 * wear + Noise(1.5);
        double vibration = 2.5 + 5.5 * wear + Noise(0.3);
        double pressure = 100 - 15 * wear + Noise(1.0);

        if (_rng.NextDouble() < 0.01)               // occasional spike
            vibration += 2.5;

        return new SensorReading(DateTime.Now, temperature, vibration, pressure);
    }

    private double Noise(double scale) => (_rng.NextDouble() * 2 - 1) * scale;
}
