using System.Security.Principal;
using static OOP_1_Assigment.SmartDeliveryManagementSystem;

namespace OOP_1_Assigment
{
    internal class Program
    {
        static void Main(string[] args)

        {
            #region  DeliveryAddress
            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);


            DeliveryAddress address2 = address1;

            address2.City = "Giza";
            address2.Street = "Pyramids Street";
            address2.BuildingNumber = 20;

            Console.WriteLine("Original Address:");
            Console.WriteLine(address1.GetFullAddress());

            Console.WriteLine("Copied Address:");
            Console.WriteLine(address2.GetFullAddress());
            #endregion

            #region DeliveryCenter

            DeliveryCenter center = new DeliveryCenter(10);

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data:");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                double weight;
                Console.Write("Weight: ");

                while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
                {
                    Console.Write("Invalid weight! Enter a positive number: ");
                }

                decimal deliveryFee;
                Console.Write("Delivery Fee: ");

                while (!decimal.TryParse(Console.ReadLine(), out deliveryFee) || deliveryFee <= 0)
                {
                    Console.Write("Invalid delivery fee! Enter a positive number: ");
                }

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                int buildingNumber;
                Console.Write("Building Number: ");

                while (!int.TryParse(Console.ReadLine(), out buildingNumber))
                {
                    Console.Write("Invalid building number! Enter a valid number: ");
                }

                DeliveryAddress destination =
                    new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    destination
                );

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment Added Successfully!");
                }
                else
                {
                    Console.WriteLine("Delivery Center is Full!");
                }
            }

            #endregion

            #region Print Shipments

            Console.WriteLine("\n========== All Shipments ==========");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nShipment Number {i + 1}:");

                center[i].PrintShipment();
            }

            #endregion

            #region Search Shipment

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }

            #endregion


        }
    }
}
