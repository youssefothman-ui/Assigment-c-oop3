using System.Numerics;
using System.Text;
using static Assigment_c_oop3.Class1;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assigment_c_oop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region             Q1
            //a) What is the difference between Method Overloading and Method Overriding?

            //            Method Overloading:
            //-Having multiple methods with the same name but different parameters in the same class.
            //- It can have different numbers or types of parameters.

            //Method Overriding:
            //- Redefining a parent class method in a child class using the same name and parameters.
            //- It is used to provide a different implementation.

            // b) What is the difference between Static Binding and Dynamic Binding?

            // Static Binding:
            //-The method call is decided at compile time.
            //-Usually happens with method overloading and static methods.

            //Dynamic Binding:
            //-The method call is decided at runtime.
            //- Happens with method overriding using virtual and override methods.
            #endregion


            #region Q2
            //Q2: Sealed Classes and Methods

            //a) What is the purpose of the sealed keyword when applied to a class?

            //- The sealed keyword prevents a class from being inherited by another class.
            //- It means no child classes can be created from it.

            //b) What is the difference between a sealed class and a sealed method?

            //- Sealed Class: Prevents other classes from inheriting from it.
            //- Sealed Method: Prevents child classes from overriding that method again.

            //c) Can a sealed method be overridden? Why?

            //-No, a sealed method cannot be overridden again because it prevents further overriding in child classes.
            //- In C#, a sealed method must be an overridden method using sealed override.

            #endregion

            #region PRACTICAL
            // Create Driver
            Console.WriteLine("Enter Driver Name:");
            string driverName = Console.ReadLine();

            Console.WriteLine("Enter Driver ID:");
            int driverId = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Driver Phone:");
            string phone = Console.ReadLine();

            Driver driver = new Driver(driverId, driverName, phone);

            // Create Delivery Center
            DeliveryCenter center = new DeliveryCenter("Main Center");
            center.Driver = driver;


            // Standard Shipment
            Console.WriteLine("\n===== Standard Shipment =====");

            Console.Write("Tracking Code: ");
            string tracking1 = Console.ReadLine();

            Console.Write("Description: ");
            string desc1 = Console.ReadLine();

            Console.Write("Weight: ");
            double weight1 = double.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee1 = decimal.Parse(Console.ReadLine());

            Console.Write("Destination: ");
            string dest1 = Console.ReadLine();

            DeliveryAddress address1 =
                new DeliveryAddress(dest1, "Main Street");

            StandardShipment standard = new StandardShipment(
                tracking1, desc1, weight1, fee1, dest1, address1);


            // Express Shipment
            Console.WriteLine("\n===== Express Shipment =====");

            Console.Write("Tracking Code: ");
            string tracking2 = Console.ReadLine();

            Console.Write("Description: ");
            string desc2 = Console.ReadLine();

            Console.Write("Weight: ");
            double weight2 = double.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee2 = decimal.Parse(Console.ReadLine());

            Console.Write("Destination: ");
            string dest2 = Console.ReadLine();

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address2 =
                new DeliveryAddress(dest2, "Main Street");

            ExpressShipment express = new ExpressShipment(
                tracking2, desc2, weight2, fee2,
                dest2, address2, extraFee);


            // International Shipment
            Console.WriteLine("\n===== International Shipment =====");

            Console.Write("Tracking Code: ");
            string tracking3 = Console.ReadLine();

            Console.Write("Description: ");
            string desc3 = Console.ReadLine();

            Console.Write("Weight: ");
            double weight3 = double.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee3 = decimal.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address3 =
                new DeliveryAddress(country, "Main Street");

            InternationalShipment international =
                new InternationalShipment(
                    tracking3, desc3, weight3, fee3,
                    country, address3, country, customsFee);


            // Add Shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // Print Delivery Center
            Console.WriteLine("\n==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine("Driver : " + driver.FullName);
            Console.WriteLine("------------------------------------------");

            center.PrintAllShipments();


            // Delivery Helper
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");

            Console.WriteLine("Standard Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(standard);

            Console.WriteLine("Express Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(express);

            Console.WriteLine("International Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(international);


            // Update Weight
            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");

            Console.WriteLine("Original Weight : " + standard.Weight + " KG");

            Console.Write("Enter Updated Weight: ");
            double newWeight = double.Parse(Console.ReadLine());

            standard.UpdateWeight(newWeight);

            Console.WriteLine("Updated Weight : " + standard.Weight + " KG");

            Console.Write("Enter Extra Packing Weight: ");
            double packingWeight = double.Parse(Console.ReadLine());

            standard.UpdateWeight(newWeight, packingWeight);

            Console.WriteLine("Updated Weight After Packing : "
                + standard.Weight + " KG");


            // Shipment Array
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");

            Shipment[] allShipments =
            {
            standard,
            express,
            international
        };

            foreach (Shipment shipment in allShipments)
            {
                Console.WriteLine(shipment.GetType().Name + "...");
            }

            Console.WriteLine("==========================================");


            #endregion
        }
    }
}
