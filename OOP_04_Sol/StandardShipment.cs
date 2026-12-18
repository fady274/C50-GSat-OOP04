using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class StandardShipment : Shipment 
    {

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5);
        #region Constructors
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string status = "Ready")
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        { }

        #endregion

        #region Methods
        public override void PrintShipment()
        {
            Console.WriteLine($"Delivary Info : \n{Destination.GetFullAddress()}\nTracking code : {TrackingCode}\n" +
                             $"Description : {Description}\nWeight : {Weight}\n" +
                             $"DeliveryFee : {DeliveryFee}\nEstimatedCost : {EstimatedCost}");
        }

        public override decimal CalculateInsurance()
        {
            return (EstimatedCost * 0.05m);
        }

        #endregion
    }
}
