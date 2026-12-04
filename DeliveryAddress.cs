using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal struct DeliveryAddress
    {
        public string? City;
        public string?Street;
        public int BuildingNumber;
        public DeliveryAddress(string ?City, string ?Street, int BuildingNumber)
        {
            this.City=City;
            this.Street=Street;
            this.BuildingNumber=BuildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{this.BuildingNumber},{this.Street},{this.City}";
        }
    }

}
