# Equipment Health Monitor

A C# (.NET 8) Windows desktop tool that simulates live sensor data from industrial equipment (temperature, vibration, pressure), scores equipment health, flags anomalies, and forecasts when maintenance will be needed.

## Features
- **Live monitoring dashboard** built with Windows Forms (custom GDI+ trend chart, alert log, data grid)
- **Health score (0-100)** from weighted sensor deviations, with Healthy / Warning / Critical status
- **Anomaly detection** using rolling z-scores on each sensor
- **Predictive maintenance forecast** using linear regression on the vibration trend to estimate readings left before the failure limit
- **CSV export** of all collected readings for further analysis (Excel, Power BI, Python)

## Project structure
```
Models/     SensorReading, HealthResult
Services/   SensorSimulator, HealthAnalyzer, CsvExporter
Controls/   TrendChart (custom-drawn chart)
MainForm.cs Dashboard UI
```

## Run
Requires Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download).
```
dotnet run
```
Click **Start** to stream data. Vibration gradually rises as the simulated equipment wears, so you will see anomalies, a falling health score, and a maintenance warning before the Critical state stops the run.

## Possible extensions
- Load real sensor data from CSV or a database
- Add an ML model (e.g. scikit-learn exported to ONNX) for remaining-useful-life prediction
- Add a guided troubleshooting panel driven by detected alerts
