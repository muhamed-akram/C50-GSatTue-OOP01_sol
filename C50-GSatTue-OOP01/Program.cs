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
   
    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
