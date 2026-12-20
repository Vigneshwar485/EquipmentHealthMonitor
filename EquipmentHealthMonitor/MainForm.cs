using System.ComponentModel;
using EquipmentHealthMonitor.Controls;
using EquipmentHealthMonitor.Models;
using EquipmentHealthMonitor.Services;

namespace EquipmentHealthMonitor;

public class MainForm : Form
{
    private readonly SensorSimulator _simulator = new();
    private readonly HealthAnalyzer _analyzer = new();
    private readonly List<SensorReading> _allReadings = new();
    private readonly BindingList<SensorReading> _recentRows = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 500 };

    private readonly Button _startButton = new() { Text = "Start", Width = 90, Height = 36 };
    private readonly Button _stopButton = new() { Text = "Stop", Width = 90, Height = 36, Enabled = false };
    private readonly Button _resetButton = new() { Text = "Reset", Width = 90, Height = 36 };
    private readonly Button _exportButton = new() { Text = "Export CSV", Width = 110, Height = 36 };
    private readonly Label _scoreLabel = new() { Text = "Health: --", AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
    private readonly Label _forecastLabel = new() { Text = "Forecast: --", AutoSize = true, Font = new Font("Segoe UI", 10) };
    private readonly TrendChart _chart = new() { Dock = DockStyle.Fill };
    private readonly ListBox _alerts = new() { Dock = DockStyle.Right, Width = 340 };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Bottom,
        Height = 170,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false
    };

    public MainForm()
    {
        Text = "Equipment Health Monitor";
        Size = new Size(1150, 700);
        StartPosition = FormStartPosition.CenterScreen;

        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 70,
            Padding = new Padding(8),
            WrapContents = false
        };
        topPanel.Controls.AddRange(new Control[] { _startButton, _stopButton, _resetButton, _exportButton, _scoreLabel, _forecastLabel });
        _scoreLabel.Margin = new Padding(25, 4, 10, 0);
        _forecastLabel.Margin = new Padding(10, 10, 0, 0);

        _grid.DataSource = _recentRows;

        Controls.Add(_chart);
        Controls.Add(_alerts);
        Controls.Add(_grid);
        Controls.Add(topPanel);
        _chart.BringToFront();

        // Format the table columns once the form has loaded
        Load += (_, _) =>
        {
            _grid.Columns["Time"].DefaultCellStyle.Format = "HH:mm:ss";
            _grid.Columns["Temperature"].DefaultCellStyle.Format = "F2";
            _grid.Columns["Vibration"].DefaultCellStyle.Format = "F2";
            _grid.Columns["Pressure"].DefaultCellStyle.Format = "F2";
        };

        _startButton.Click += (_, _) => SetRunning(true);
        _stopButton.Click += (_, _) => SetRunning(false);
        _resetButton.Click += (_, _) => ResetAll();
        _exportButton.Click += (_, _) => ExportCsv();
        _timer.Tick += (_, _) => Tick();
    }

    private void SetRunning(bool running)
    {
        _timer.Enabled = running;
        _startButton.Enabled = !running;
        _stopButton.Enabled = running;
    }

    private void Tick()
    {
        var reading = _simulator.Next();
        var result = _analyzer.Analyze(reading);
        _allReadings.Add(reading);

        _recentRows.Insert(0, reading);
        if (_recentRows.Count > 50) _recentRows.RemoveAt(_recentRows.Count - 1);

        _scoreLabel.Text = $"Health: {result.Score:F0}/100 ({result.Status})";
        _scoreLabel.ForeColor = result.Status switch
        {
            "Healthy" => Color.SeaGreen,
            "Warning" => Color.DarkOrange,
            _ => Color.Crimson
        };
        _forecastLabel.Text = result.ReadingsToFailure is { } n
            ? $"Vibration limit in ~{n:F0} readings"
            : "Forecast: stable";

        foreach (var alert in result.Alerts)
            _alerts.Items.Insert(0, $"{reading.Time:HH:mm:ss}  {alert}");

        _chart.SetData(_allReadings.TakeLast(120).Select(r => r.Vibration),
                       HealthAnalyzer.VibLimit, "Vibration trend (mm/s)");

        if (result.Status == "Critical") SetRunning(false);
    }

    private void ResetAll()
    {
        SetRunning(false);
        _simulator.Reset();
        _analyzer.Reset();
        _allReadings.Clear();
        _recentRows.Clear();
        _alerts.Items.Clear();
        _scoreLabel.Text = "Health: --";
        _scoreLabel.ForeColor = Color.Black;
        _forecastLabel.Text = "Forecast: --";
        _chart.SetData(Array.Empty<double>(), HealthAnalyzer.VibLimit, "Vibration trend (mm/s)");
    }

    private void ExportCsv()
    {
        if (_allReadings.Count == 0)
        {
            MessageBox.Show("No data to export yet.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = "sensor_data.csv" };
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            CsvExporter.Export(dialog.FileName, _allReadings);
            MessageBox.Show("Data exported.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}