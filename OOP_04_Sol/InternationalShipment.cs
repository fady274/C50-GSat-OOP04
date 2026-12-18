using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class InternationalShipment : Shipment
    {
        #region Feilds

        string destinationCountry = "UnKnown";
        decimal customsFee;

        #endregion

        #region Properties

        public string DestinationCountry
        {
            get => destinationCountry;
                set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value.Trim();
            }
        }

        public decimal CustomsFee
        {
            get => customsFee;
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5) + CustomsFee;

        #endregion

        #region Constructors

        public InternationalShipment(string trackingCode, string description, decimal weight,
           decimal deliveryFee, DeliveryAddress destination, string destinationCountry ,decimal customsFee, string status = "Ready")
           : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine($"Delivary Info : \n{Destination.GetFullAddress()}\nTracking code : {TrackingCode}\n" +
                  $"Description : {Description}\nWeight : {Weight}\n" +
                  $"DeliveryFee : {DeliveryFee}\nEstimatedCost : {EstimatedCost}\nDestinationCountry {DestinationCountry}\nCustomsFee :{CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report - Tracking Code: {TrackingCode}, Destination: {DestinationCountry}, Customs Fee: {CustomsFee}");
        }

        public override decimal CalculateInsurance()
        {
            return (EstimatedCost * 0.12m);
        }

        #endregion

    }
}
