using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    public class DeliveryAddress
    {
        private string city = "Unknown";
        private string street = "Unknown";
        private int buildingNumber;

        public string City
        {
            get { return city; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    city = value;
                }
            }
        }
        public string Street
        {
            get { return street; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    street = value;
                }
            }
        }

        public int BuildingNumber
        {
            get { return buildingNumber; }
            set
            {
                if (value >= 0)
                {
                    buildingNumber = value;
                }
            }
        }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }
}
