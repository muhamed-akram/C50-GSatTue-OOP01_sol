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

        }
    }
}
