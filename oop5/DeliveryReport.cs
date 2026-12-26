using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable? shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("Shipment is null.");
                return;
            }

            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable? shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("Shipment is null.");
                return;
            }

            Console.WriteLine(shipment.GetType().Name + " Insurance : "
                              + shipment.CalculateInsurance().ToString("F2") + " EGP");
        }
    }
}