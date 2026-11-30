using C50_GSatTue_OOP01.Smart_Delivery_Management_System;

namespace C50_GSatTue_OOP01
{

    #region Part 01 : Theoretical Questions
    #region Question 1 
    //a)  What happens when a DeliveryAddress variable is copied
    //into another variable and the copy is modified?

    //=> first the copy copies the original variable values not the address(struct is value type) 
    //and when you modify the copy the original variable not affected and the copy change

    //b)  What happens when a Customer variable is copied into another
    //variable and one variable modifies the object 

    //=> copy variable copies the original variable(object) refrence
    //so any changes in the copy affects the original variable value.
    #endregion
    #region Question 2
    //a) Identify at least three problems with this design
    //from an encapsulation perspective. 

    //=> 1)No protection (anyone can edit public fields outside the class)
    //   2)No validation (anyone can set invalide data)
    //   3)not maintainable(if you changed field name you have to change its name
    //   all over the whole program)

    //b)How can private fields and public properties improve this design?
    
    //=> 1)Data Hiding (private fields prevent external code from accessing or editing 
    //      data directly)
    //   2) Data Validatiom (properties allow us to validate the data before assigning them
    //   3) controlled access (we can provide set or get )
    //   4) Maintainablity (if you cahnge the internal implementation,
    //   you do not have to change in the whole code)
    
    #endregion
    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1. Create a DeliveryAddress struct with:
            // DeliveryAddress deliveryAddress = new DeliveryAddress();
            // Console.WriteLine("Enter your City Name");

            //string? x =  Console.ReadLine();
            // deliveryAddress.City = x!;

            // Console.WriteLine("Enter your Street Name");
            // x= Console.ReadLine();

            // deliveryAddress.Street = x!;

            // Console.WriteLine("Enter your Building Number");

            // bool b = int.TryParse(Console.ReadLine(), out int result);

            // deliveryAddress.BuildingNumber = result;
            // Console.WriteLine(deliveryAddress);

            // DeliveryAddress copy = new DeliveryAddress();
            //     copy = deliveryAddress;


            // Console.WriteLine("*******Before change*********");
            // Console.WriteLine(deliveryAddress + "\n" + copy);

            // copy.City = "Tanta";
            // copy.Street = "tahrir";
            // copy.BuildingNumber = 3;

            // Console.WriteLine("********After********");
            // Console.WriteLine(deliveryAddress+"\n" + copy);

            #endregion


            #region Question6
            // a) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // b + c) Read 3 shipments and add them
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\n--- Shipment {i + 1} ---");

                Console.Write("Tracking code: ");
                string code = Console.ReadLine()!;

                Console.Write("Description: ");
                string desc = Console.ReadLine()!;

                Console.Write("Weight: ");
                double.TryParse(Console.ReadLine(), out double weight);

                Console.Write("Delivery fee: ");
                decimal.TryParse(Console.ReadLine(), out decimal fee);

                Console.Write("City: ");
                string city = Console.ReadLine()!;

                Console.Write("Street: ");
                string street = Console.ReadLine()!;

                Console.Write("Building number: ");
                int.TryParse(Console.ReadLine(), out int building);

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, desc, weight, fee, address);

                if (!center.AddShipment(shipment))
                    Console.WriteLine("Delivery center is full!");
            }

            // d) Print the 3 shipments
            Console.WriteLine("\n===== All Shipments =====");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(center.GetShipment(i));
                Console.WriteLine();
            }

            // e + f + g) Search by tracking code
            Console.Write("Enter tracking code to search: ");
            string searchCode = Console.ReadLine()!;

            Shipment found = center.FindByTrackingCode(searchCode);

            if (found.TrackingCode == null)
                Console.WriteLine("Shipment not found.");
            else
                Console.WriteLine(found);

            // h) DeliveryAddress struct copy behavior
            Console.WriteLine("\n===== Struct Copy Demo =====");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Nasr St", 10);
            DeliveryAddress copy = original;  

            copy.City = "Tanta";
            copy.Street = "Tahrir";
            copy.BuildingNumber = 3;

            Console.WriteLine("Original:\n" + original);
            Console.WriteLine("\nCopy:\n" + copy);
           
            #endregion
        }
    }
}
