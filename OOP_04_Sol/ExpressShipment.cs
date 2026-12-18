using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class ExpressShipment : Shipment
    {
        #region Fields

        decimal extrafee;

        #endregion
        #region Properties

        public decimal ExtraFee
        {
            get => extrafee;
            set
            {
                if (value >= 0)
                    extrafee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5) + extrafee;

        #endregion
        #region Constructors

        public ExpressShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, decimal extrafee, string status = "Ready") 
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            ExtraFee = extrafee;        
        }

        #endregion

        #region Methods
        public override void PrintShipment()
        {
            Console.WriteLine($"Delivary Info : \n{Destination.GetFullAddress()}\nTracking code : {TrackingCode}\n" +
                             $"Description : {Description}\nWeight : {Weight}\n" +
                             $"DeliveryFee : {DeliveryFee}\nEstimatedCost : {EstimatedCost}\nExtraFee : {ExtraFee} ");
        }

        public override decimal CalculateInsurance()
        {
            return (EstimatedCost * 0.08m);
        }

        #endregion

    }
}
