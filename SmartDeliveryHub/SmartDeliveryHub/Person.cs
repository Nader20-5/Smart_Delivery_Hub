using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDeliveryHub
{
    internal abstract class Person
    {
        public String ID;
        public String Name;
        public string PhoneNumber;

        protected Person(string id, string name, string phonenumber)
        {
            ID = id;
            Name = name;
            PhoneNumber= phonenumber;
        }
    }
}
