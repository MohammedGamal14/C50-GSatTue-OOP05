using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment? shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("Shipment is null.");
                return;
            }

            shipment.PrintShipment();
        }
    }
}