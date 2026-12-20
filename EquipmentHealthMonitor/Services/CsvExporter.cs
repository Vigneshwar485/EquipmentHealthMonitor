using System.Globalization;
using System.Text;
using EquipmentHealthMonitor.Models;

namespace EquipmentHealthMonitor.Services;

public static class CsvExporter
{
    public static void Export(string path, IEnumerable<SensorReading> readings)
    {
        var sb = new StringBuilder("Time,Temperature,Vibration,Pressure\n");
        foreach (var r in readings)
        {
            sb.AppendLine(string.Join(",",
                r.Time.ToString("yyyy-MM-dd HH:mm:ss"),
                r.Temperature.ToString("F2", CultureInfo.InvariantCulture),
                r.Vibration.ToString("F2", CultureInfo.InvariantCulture),
                r.Pressure.ToString("F2", CultureInfo.InvariantCulture)));
        }
        File.WriteAllText(path, sb.ToString());
    }
}
