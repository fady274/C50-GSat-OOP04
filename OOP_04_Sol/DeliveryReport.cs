using OOP_04_Sol;
using System;

namespace Delivery_Management_System
{
    internal static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment is not null)
                Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment is not null)
                Console.WriteLine($"{shipment.GetType().Name} Insurance : {shipment.CalculateInsurance()} EGP");
        }
    }
}
