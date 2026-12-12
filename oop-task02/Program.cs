using task1_oop;
namespace oop_task02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 (Theoretical)

            // a) What is the difference between a class and a struct?

            // Class:
            //  Reference type.
            //  Supports inheritance.
            //  Copying a class variable copies the reference.

            // Struct:
            //  Value type.
            //  Does not support class inheritance.
            //  Copying a struct variable copies its value.

            // b) Why are classes more suitable than structs for large applications?

            // Because classes support inheritance, polymorphism, and code reusability,
            // making large applications easier to maintain and extend.

            #endregion

            #region Q2 (Theoretical)

            // a) Which class is the parent class?
            // Shipment

            // b) Which class is the child class?
            // ExpressShipment

            // c) What members are inherited by ExpressShipment?
            // TrackingCode property

            // d) Why is inheritance better than duplicating the same code in multiple classes?

            // Because inheritance allows code reuse, reduces code duplication, and makes maintenance easier.

            #endregion

            #region Assignment02 Q5 

            // 1. Create a DeliveryCenter:
            DeliveryCenter center = new DeliveryCenter();

            // 2. Read the center name from the user:
            Console.WriteLine("Enter Delivery Center Name:");
            center.CenterName = Console.ReadLine() ?? "";

            // 3. Create one StandardShipment:
            Console.WriteLine("\nEnter Standard Shipment Data:");

            Console.Write("Tracking Code: ");
            string standardCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string standardCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int standardBuilding = int.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress standardAddress = new DeliveryAddress(
                standardCity, standardStreet, standardBuilding);

            StandardShipment standard = new StandardShipment(
                standardCode,standardDescription,standardWeight,standardFee,standardAddress);


            // 4. Create one ExpressShipment.
            // Read ExpressShipment data from the user.

            Console.WriteLine("\nEnter Express Shipment Data:");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string expressCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress expressAddress = new DeliveryAddress(
                expressCity, expressStreet, expressBuilding);

            ExpressShipment express = new ExpressShipment(expressCode,expressDescription, 
                expressWeight,expressFee,expressAddress,extraFee);

            // 5. Create one InternationalShipment:
            // 6. Read all shipment data from the user:

            Console.WriteLine("\nEnter International Shipment Data:");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string internationalCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress internationalAddress = new DeliveryAddress(
                internationalCity,internationalStreet, internationalBuilding);

            InternationalShipment international = new InternationalShipment(
                internationalCode,internationalDescription, internationalWeight,
                internationalFee, internationalAddress,destinationCountry,customsFee);


            // 7. Add the shipments to the delivery center:
            if (center.AddShipment(standard))
              Console.WriteLine("Shipment Added Successfully.");
            

            if (center.AddShipment(express))
             Console.WriteLine("Shipment Added Successfully.");
           

            if (center.AddShipment(international))
              Console.WriteLine("Shipment Added Successfully.");



            // 8. Print all shipments:
            Console.WriteLine("\n================================");
            Console.WriteLine($"Delivery Center: {center.CenterName}");
            Console.WriteLine("================================");

            center.PrintAllShipments();


            // 9. Search for a shipment using the tracking code indexer :
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment? foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // 10. Remove one shipment using its tracking code:
            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // 11. Print the remaining shipments:
            Console.WriteLine("\n================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("================================");

            center.PrintAllShipments();


            #endregion
        }

    }
}
