using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal class RefrigeratedShipment : Shipment
    {
        private decimal _refrigeratedPrice = 10m;
        public decimal targetTemperature;
        public RefrigeratedShipment(string trackingID, decimal weight, string customerName, string destinationAddress, decimal targetTemperature)
            : base(trackingID, weight, customerName, destinationAddress)
        {
            this.targetTemperature = targetTemperature;
        }



        public override decimal CalculateShippingPrice() => (Weight * 5m) + _refrigeratedPrice;

        public override decimal CalculateShippingTime() => 2m;
    }
}
