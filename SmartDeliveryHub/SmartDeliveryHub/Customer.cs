using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal class Customer : Person
    {
        public int Loyaltypoints { get; set; }
        public Customer(string id, string name, string phonenumber)
            : base(id, name, phonenumber)
        {
        }

    }
}
