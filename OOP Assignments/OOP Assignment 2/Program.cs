using OOP_Assignment_2.Models;
using OOP_Assignment_2.PracticeTask;

namespace OOP_Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Practice Task
            //CreditCard creditCard = new CreditCard(500m, 300m);
            //DebitCard debitCard = new DebitCard(500m);
            //ProcessPayment(creditCard, 700m);
            //ProcessPayment(debitCard, 700m);
            #endregion


            #region Standard Shipment
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine() ?? "Unknown";

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\nDelivery Center Created Successfully!");

            Console.WriteLine("\n--- Standard Shipment ---");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine() ?? "1");

            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine() ?? "50");

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

            StandardShipment standard = new StandardShipment(
                trackingCode, description, weight, deliveryFee, address);

            center.AddShipment(standard);

            Console.WriteLine("\nStandard Shipment Added Successfully!");
            #endregion


            #region Express Shipment

            Console.WriteLine("\n--- Express Shipment ---");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine() ?? "1");

            Console.Write("Delivery Fee: ");
            decimal expressDeliveryFee = decimal.Parse(Console.ReadLine() ?? "50");

            Console.Write("City: ");
            string expressCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress expressAddress =
                new DeliveryAddress(expressCity, expressStreet, expressBuilding);

            ExpressShipment express = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressDeliveryFee,
                expressAddress,
                extraFee);

            center.AddShipment(express);

            Console.WriteLine("\nExpress Shipment Added Successfully!");
            #endregion

            #region International Shipment

            Console.WriteLine("\n--- International Shipment ---");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine() ?? "1");

            Console.Write("Delivery Fee: ");
            decimal internationalDeliveryFee = decimal.Parse(Console.ReadLine() ?? "50");

            Console.Write("City: ");
            string internationalCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress internationalAddress =
                new DeliveryAddress(internationalCity, internationalStreet, internationalBuilding);

            InternationalShipment international = new InternationalShipment(
                internationalCode,
                internationalDescription,
                internationalWeight,
                internationalDeliveryFee,
                internationalAddress,
                country,
                customsFee);

            center.AddShipment(international);

            Console.WriteLine("\nInternational Shipment Added Successfully!");

            #endregion

            #region All Shipment

            Console.WriteLine("\n========== ALL SHIPMENTS ==========");
            center.PrintAllShipments();
            #endregion

            #region  SEARCH SHIPMENT

            Console.WriteLine("\n========== SEARCH SHIPMENT ==========");

            Console.Write("Enter Tracking Code to search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found!");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("\nShipment Not Found!");
            }
            #endregion

            #region REMOVE SHIPMENT

            Console.WriteLine("\n========== REMOVE SHIPMENT ==========");

            Console.Write("Enter Tracking Code to remove: ");
            string removeCode = Console.ReadLine() ?? "";

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("\nShipment Removed Successfully!");
            }
            else
            {
                Console.WriteLine("\nShipment Not Found!");
            }

            Console.WriteLine("\n========== REMAINING SHIPMENTS ==========");
            center.PrintAllShipments();

            #endregion


        }

        #region Practice Task
        //public static void ProcessPayment(PaymentMethod paymentMethod, decimal amount)
        //{
        //    bool result = paymentMethod.Charge(amount);
        //    if (result)
        //    {
        //        Console.WriteLine("Payment Successful");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Payment Failed");
        //    }

        //    Console.WriteLine($"Remaining Balance: {paymentMethod.Balance}");
        //}
        #endregion
    }
}
