using Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP03
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string status = "Ready")
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5);

        public override decimal CalculateInsurance()
        {
            throw new NotImplementedException();
        }

        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }
    }
}
