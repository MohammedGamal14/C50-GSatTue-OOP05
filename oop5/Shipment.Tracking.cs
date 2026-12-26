using System;
using System.Collections.Generic;
using System.Text;

namespace oop5
{
    public abstract partial class Shipment : ITrackable
    {
        private string trackingStatus = "Ready";

        public string TrackingStatus
        {
            get { return trackingStatus; }
        }
        public virtual string GetTrackingStatus()
        {
            if (trackingStatus == "Delivered")
            {
                return "Shipment " + TrackingCode + " has been Delivered.";
            }
            return "Shipment " + TrackingCode + " is " + trackingStatus + ".";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return;
            }

            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
        partial void OnTrackingStatusChanged(string newStatus);
    }
}