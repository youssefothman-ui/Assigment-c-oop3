using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_c_oop3
{
    internal class Class1
    {
        // 1. DeliveryAddress
        public struct DeliveryAddress
        {
            public string City;
            public string Street;

            public DeliveryAddress(string city, string street)
            {
                City = city;
                Street = street;
            }
        }

        // 2. Driver
        public class Driver
        {
            public int DriverId { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }

            public Driver(int driverId, string fullName, string phoneNumber)
            {
                DriverId = driverId;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
        }

        // 3. Shipment (Parent Class)
        public class Shipment
        {
            public string TrackingCode { get; set; }
            public string Description { get; set; }
            public double Weight { get; set; }
            public decimal DeliveryFee { get; set; }
            public string Destination { get; set; }

            public DeliveryAddress Address { get; set; }

            public Shipment(string trackingCode, string description,
                double weight, decimal deliveryFee, string destination,
                DeliveryAddress address)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
                Address = address;
            }

            // Virtual Property
            public virtual decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (decimal)Weight * 5;
                }
            }

            // Overloading - Version 1
            public void UpdateWeight(double newWeight)
            {
                Weight = newWeight;
            }

            // Overloading - Version 2
            public void UpdateWeight(double newWeight, double packingWeight)
            {
                Weight = newWeight + packingWeight;
            }

            // Virtual Method
            public virtual void PrintShipment()
            {
                Console.WriteLine("Tracking Code : " + TrackingCode);
                Console.WriteLine("Description : " + Description);
                Console.WriteLine("Weight : " + Weight + " KG");
                Console.WriteLine("Delivery Fee : " + DeliveryFee + " EGP");
                Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
            }
        }

        // 4. StandardShipment
        public class StandardShipment : Shipment
        {
            public StandardShipment(string trackingCode, string description,
                double weight, decimal deliveryFee, string destination,
                DeliveryAddress address)
                : base(trackingCode, description, weight,
                      deliveryFee, destination, address)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment");
                base.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
        }

        // 5. ExpressShipment
        public class ExpressShipment : Shipment
        {
            public decimal ExtraFee { get; set; }

            public ExpressShipment(string trackingCode, string description,
                double weight, decimal deliveryFee, string destination,
                DeliveryAddress address, decimal extraFee)
                : base(trackingCode, description, weight,
                      deliveryFee, destination, address)
            {
                ExtraFee = extraFee;
            }

            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (decimal)Weight * 5 + ExtraFee;
                }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine("Tracking Code : " + TrackingCode);
                Console.WriteLine("Description : " + Description);
                Console.WriteLine("Weight : " + Weight + " KG");
                Console.WriteLine("Delivery Fee : " + DeliveryFee + " EGP");
                Console.WriteLine("Extra Fee : " + ExtraFee + " EGP");
                Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
                Console.WriteLine("------------------------------------------");
            }
        }

        // 6. InternationalShipment
        public class InternationalShipment : Shipment
        {
            public string DestinationCountry { get; set; }
            public decimal CustomsFee { get; set; }

            public InternationalShipment(string trackingCode,
                string description, double weight, decimal deliveryFee,
                string destination, DeliveryAddress address,
                string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight,
                      deliveryFee, destination, address)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (decimal)Weight * 5 + CustomsFee;
                }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                Console.WriteLine("Tracking Code : " + TrackingCode);
                Console.WriteLine("Description : " + Description);
                Console.WriteLine("Weight : " + Weight + " KG");
                Console.WriteLine("Delivery Fee : " + DeliveryFee + " EGP");
                Console.WriteLine("Destination Country : " + DestinationCountry);
                Console.WriteLine("Customs Fee : " + CustomsFee + " EGP");
                Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
                Console.WriteLine("------------------------------------------");
            }

            public virtual void GenerateCustomsReport()
            {
                Console.WriteLine("Customs Report Generated.");
            }
        }

        // 7. PriorityInternationalShipment
        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string trackingCode,
                string description, double weight, decimal deliveryFee,
                string destination, DeliveryAddress address,
                string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee,
                      destination, address, destinationCountry, customsFee)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine("Priority Customs Report Generated.");
            }
        }

        // 8. CompletedShipment (Sealed Class)
        public sealed class CompletedShipment : Shipment
        {
            public CompletedShipment(string trackingCode, string description,
                double weight, decimal deliveryFee, string destination,
                DeliveryAddress address)
                : base(trackingCode, description, weight,
                      deliveryFee, destination, address)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Completed Shipment");
                base.PrintShipment();
            }
        }

        // 9. DeliveryCenter
        public class DeliveryCenter
        {
            public string CenterName { get; set; }
            public Driver Driver { get; set; }

            private Shipment[] shipments = new Shipment[20];
            private int count = 0;

            public DeliveryCenter(string centerName)
            {
                CenterName = centerName;
            }

            public bool AddShipment(Shipment shipment)
            {
                if (count >= shipments.Length)
                    return false;

                shipments[count] = shipment;
                count++;
                return true;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < count - 1; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }

                        shipments[count - 1] = null;
                        count--;
                        return true;
                    }
                }

                return false;
            }

            // Indexer using Index
            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= count)
                        return null;

                    return shipments[index];
                }

                set
                {
                    if (index >= 0 && index < count)
                        shipments[index] = value;
                }
            }

            // Indexer using TrackingCode
            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                            return shipments[i];
                    }

                    return null;
                }
            }

            // Dynamic Binding
            public void PrintAllShipments()
            {
                Console.WriteLine("==========================================");
                Console.WriteLine("Delivery Center");
                Console.WriteLine("==========================================");

                if (Driver != null)
                    Console.WriteLine("Driver : " + Driver.FullName);

                Console.WriteLine("------------------------------------------");

                for (int i = 0; i < count; i++)
                {
                    shipments[i].PrintShipment();
                }
            }
        }

        // 10. DeliveryHelper (Static Class)
        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                shipment.PrintShipment();
            }
        }
    }
}
