using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal abstract class Shipment
    {
        public String TrackingId { get; set; }
        public decimal Weight { get; set; }
        public string CustomerName { get; set; }
        public string DestinationAddress { get; set; }
        public ShipmentStatus Status { get; protected set; }

        protected Shipment(String trackingID, decimal weight , string customerName, string destinationAddress)
        {
            TrackingId = trackingID;
            Weight = weight;
            CustomerName = customerName;
            DestinationAddress = destinationAddress;
            Status = ShipmentStatus.Pending;
        }

        public abstract decimal CalculateShippingPrice();

        public abstract decimal CalculateShippingTime();

        public virtual void Dispatch()
        {
            if (Status != ShipmentStatus.Pending)
            {
                throw new InvalidOperationException($"Cannot dispatch a shipment with status {Status}.");
            }

            Status = ShipmentStatus.Dispatched;
        }

        public virtual void MarkDelivered()
        {
            if (Status != ShipmentStatus.Dispatched)
            {
                throw new InvalidOperationException($"Cannot mark shipment as delivered when status is {Status}.");
            }

            Status = ShipmentStatus.Delivered;
        }

        public virtual void Cancel()
        {
            if (Status == ShipmentStatus.Delivered)
            {
                throw new InvalidOperationException("Delivered shipments cannot be cancelled.");
            }

            Status = ShipmentStatus.Cancelled;
        }

    }
}
