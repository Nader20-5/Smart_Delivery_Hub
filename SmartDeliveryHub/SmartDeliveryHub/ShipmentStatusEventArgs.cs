using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliveryHub
{
    internal class ShipmentStatusEventArgs : EventArgs
    {
        public string? TrackingID { get; init; }
        public string? CustomerName { get; init; }
        public ShipmentStatus NewStatus { get; init; }
        public DateTime Timestamp { get; init; }

        public ShipmentStatusEventArgs(string ID, string Name, ShipmentStatus Status, DateTime time)
        {
            TrackingID = ID;
            CustomerName = Name;
            NewStatus = Status;
            Timestamp = time;

        }


    }
}
