using System.Drawing.Drawing2D;

namespace EquipmentHealthMonitor.Controls;

/// <summary>Lightweight line chart drawn with GDI+ (no external packages).</summary>
public class TrendChart : Panel
{
    private List<double> _values = new();
    private double _threshold;
    private string _title = "";

    public TrendChart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
    }

    public void SetData(IEnumerable<double> values, double threshold, string title)
    {
        _values = values.ToList();
        _threshold = threshold;
        _title = title;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var area = new Rectangle(50, 30, Width - 70, Height - 55);
        if (area.Width < 20 || area.Height < 20) return;

        using var titleFont = new Font("Segoe UI", 10, FontStyle.Bold);
        g.DrawString(_title, titleFont, Brushes.Black, 10, 6);
        g.DrawRectangle(Pens.Gray, area);

        if (_values.Count < 2) return;

        double max = Math.Max(_values.Max(), _threshold) * 1.1;
        double min = 0;

        float X(int i) => area.Left + i * (float)area.Width / (_values.Count - 1);
        float Y(double v) => area.Bottom - (float)((v - min) / (max - min) * area.Height);

        using var thresholdPen = new Pen(Color.Crimson, 1.5f) { DashStyle = DashStyle.Dash };
        g.DrawLine(thresholdPen, area.Left, Y(_threshold), area.Right, Y(_threshold));
        g.DrawString($"Limit {_threshold:F1}", Font, Brushes.Crimson, area.Right - 70, Y(_threshold) - 16);

        var points = _values.Select((v, i) => new PointF(X(i), Y(v))).ToArray();
        using var linePen = new Pen(Color.SteelBlue, 2f);
        g.DrawLines(linePen, points);

        g.DrawString($"{max:F0}", Font, Brushes.Black, 8, area.Top - 6);
        g.DrawString("0", Font, Brushes.Black, 30, area.Bottom - 8);
    }
}
