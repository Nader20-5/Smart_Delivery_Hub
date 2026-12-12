using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryHub
{
    internal class LoyaltyService
    {
        private readonly Dictionary<string, int> _pointsByCustomer = new();
        private readonly Func<ShipmentStatusEventArgs, int> _pointsCalculator;
        private readonly Action<string>? _onPointsAwarded;
        public LoyaltyService(Action<string>? onPointsAwarded = null, Func<ShipmentStatusEventArgs, int>? pointsCalculator = null)
        {
            _pointsCalculator = pointsCalculator ?? (_ => 10);
            _onPointsAwarded = onPointsAwarded;
        }

        public IReadOnlyDictionary<string, int> PointsByCustomer => _pointsByCustomer;

        public void OnShipmentStatusChanged(object? sender, ShipmentStatusEventArgs e)
        {
            if (e is null) return;

            if (e.NewStatus != ShipmentStatus.Delivered) return;

            int earnedPoints = Math.Max(0, _pointsCalculator(e)); 
            if (earnedPoints == 0) return;

            string customerKey = e.CustomerName ?? "Unknown";
            _pointsByCustomer.TryGetValue(customerKey, out int currentPoints);
            _pointsByCustomer[customerKey] = currentPoints + earnedPoints;

            string notice = $"[LOYALTY] +{earnedPoints} points awarded to {customerKey} for shipment [{e.TrackingID}]. Total: {_pointsByCustomer[customerKey]} pts.";
            _onPointsAwarded?.Invoke(notice);

        }
    }
}
