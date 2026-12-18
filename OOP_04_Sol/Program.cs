using Delivery_Management_System;

namespace OOP_04_Sol
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // a)  What is Abstraction in Object-Oriented Programming? 
            /*
             Abstraction is hiding complex implementation details and showing only the essential features of an object.
             */

            //============================================================================
            // b)  Why is abstraction considered one of the four pillars of OOP?

            /*
             Because it reduces complexity, improves maintainability, and makes code easier to understand and extend.
             */
            #endregion

            #region Q02

            // a)  What is the difference between an Abstract Class and an Interface?
            /*
             An abstract class can have fields, constructors, and implemented methods.
             An interface defines a contract of members that a class must implement .
             */

            //==========================================================================
            // b)  When would you choose an Interface instead of an Abstract Class? 
            /*
             When you want unrelated classes to share a common behavior/contract, or when a class needs to implement multiple contracts.
             */

            //==========================================================================
            // c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            /*
             No, a class in C# can inherit from only one abstract class, but it can implement multiple interfaces.
             */

            //==========================================================================
            #endregion

            #region Last
            string centerName = InputHandler.GetString("Center Name");
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("Enter Standard Shipment Details:");
            StandardShipment standard = InputHandler.GetStanderedShipmentFromUser();

            Console.WriteLine("Enter Express Shipment Details:");
            ExpressShipment express = InputHandler.GetExpressShipment();

            Console.WriteLine("Enter International Shipment Details:");
            InternationalShipment international = InputHandler.GetInternationalShipment();

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("==========================================");
            Console.WriteLine(center.CenterName);
            Console.WriteLine("==========================================");
            center.PrintAllShipments();

            Console.WriteLine("Tracking Status");
            center.PrintTrackingStatuses();

            Console.WriteLine("Insurance");
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);

            ITrackable[] trackables = { standard, express, international };
            Console.WriteLine("==========================================");
            Console.WriteLine("ITrackable Array");
            foreach (ITrackable item in trackables)
            {
                DeliveryReport.PrintShipment(item);
            }

            IInsurable[] insurables = { standard, express, international };
            Console.WriteLine("==========================================");
            Console.WriteLine("IInsurable Array");
            foreach (IInsurable item in insurables)
            {
                DeliveryReport.PrintInsurance(item);
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully");
            #endregion

        }
    }
}
