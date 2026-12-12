using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingID, decimal weight, string customerName, string destinationAddress) 
            :base(trackingID, weight, customerName, destinationAddress)
        {
        }

        public override decimal CalculateShippingPrice() => Weight * 5m;

        public override decimal CalculateShippingTime() => 72m;
    }
}
