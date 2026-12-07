using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSession04.Shipments
{
    internal class DeliveryAddress
    {
        string City = default!;
        string Street = default!;
        int BuildingNumber = default!;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public override string ToString()
        {
            return $"{City}, {Street} {BuildingNumber}";
        }

    }
}

