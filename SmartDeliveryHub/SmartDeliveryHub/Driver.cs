using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal class Driver : Person
    {
        public bool IsAvailable { get; set; }
        public Driver(string id, string name, string phonenumber) 
            : base(id, name, phonenumber)
        {
            IsAvailable = true;
        }

        public void markUnavailable() => IsAvailable = false;
        public void markAvailable() => IsAvailable = true;
    }
}
