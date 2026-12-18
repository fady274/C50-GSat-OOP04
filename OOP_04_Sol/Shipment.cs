using OOP_04_Sol;
using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal abstract class Shipment : ITrackable , IInsurable
    {
        #region Fields

        string trackingCode = "UnKnown";
        string description = "UnKnown";
        decimal weight = 1;
        protected decimal deliveryFee = 50;
        #endregion

        #region Properties

        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get => trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value.Trim();
            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (!String.IsNullOrWhiteSpace(value))
                    description = value.Trim();
            }

        }
        public decimal Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get => deliveryFee;
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public abstract decimal EstimatedCost { get; }

        public string Status { get; set; } = "Ready";

        #endregion

        #region Constructors

        public Shipment (string trackingCode ,string description, decimal weight , decimal deliveryFee ,DeliveryAddress destination, string status = "Ready")
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            Status = status;
        }

        public Shipment(string trackingcode) : this(trackingcode, "UnKnown", 1, 50, default, "Ready") 
        {  }


        #endregion

        #region Methods

        public void UpdateDeliveryFee(decimal newfee)
        {
            DeliveryFee = newfee;
        }

        public abstract void PrintShipment();

        public void UpdateWeight(decimal weight)
        {
            Weight = weight;
        }

        public void UpdateWeight(decimal weight ,decimal extraPackingWeight )
        {
            if (extraPackingWeight > 0)
            Weight = weight + extraPackingWeight;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {Status}";
        }

        public abstract decimal CalculateInsurance();

        #endregion
    }
}
