using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryHub
{
    internal class LogService
    {
        private readonly List<string> _logs = new();
        private readonly Action<string>? _sink;
        public LogService(Action<string>? sink = null)
        {
            _sink = sink;
        }
        public IReadOnlyList<string> Logs => _logs.AsReadOnly();

        public void OnShipmentStatusChanged(object? sender, ShipmentStatusEventArgs e)
        {
            if (e is null) return;

            string entry = $"[AUDIT] {e.Timestamp:yyyy-MM-dd HH:mm:ss} | Shipment: {e.TrackingID} | Customer: {e.CustomerName} | Status: {e.NewStatus}";
            _logs.Add(entry);
            _sink?.Invoke(entry);
        }
    }
}
