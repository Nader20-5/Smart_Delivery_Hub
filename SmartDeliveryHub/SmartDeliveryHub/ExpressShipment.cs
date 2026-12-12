using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment(string trackingID, decimal weight, string customerName, string destinationAddress)
            : base(trackingID, weight, customerName, destinationAddress)
        {
        }

        public override decimal CalculateShippingPrice() => Weight * 8m;

        public override decimal CalculateShippingTime() => 24m;
    }
}
