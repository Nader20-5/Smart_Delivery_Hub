using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryHub
{
    internal class MessageService
    {
        private readonly Action<string>? _defaultChannel;
        public MessageService(Action<string>? defaultChannel = null)
        {
            _defaultChannel = defaultChannel;
        }
        public void SendMessage(string message, Action<string>? channel = null)
        {
            var targetChannel = channel ?? _defaultChannel;
            targetChannel?.Invoke(message);
        }
        public void OnShipmentStatusChanged(object? sender, ShipmentStatusEventArgs e)
        {
            if (e is null) return;

            string text = $"Hello {e.CustomerName}, your shipment [{e.TrackingID}] status changed to {e.NewStatus} at {e.Timestamp:yyyy-MM-dd HH:mm:ss}.";
            SendMessage(text);
        }
    }
}
