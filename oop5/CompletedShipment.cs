using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            PrintBaseDetails();
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
        public override string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Delivered.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.03m;
        }
    }
}