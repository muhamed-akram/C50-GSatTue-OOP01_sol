using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP01.Smart_Delivery_Management_System
{
    #region Part 02 : Practical - 1

    internal struct DeliveryAddress
    {
        //i don't you want these fields private or public so 
        //i will make them private and set them with setters which take data from user.
       private string? city;
       private string? street;
       private int buildingNumber;
        public DeliveryAddress() { }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }


        public override string ToString()
        {
            return $"City: {City}\nStreet: {Street}\nBuilding number: {BuildingNumber}";
        }

        public string City
            {
            set
            {
              city = value ?? city;
            }
            get
            {
                return city;
            }

            }
        public string Street
        {
            set
            {
                street = value ?? street;
            }
            get
            {
                return street;
            }
        }
        public int BuildingNumber { set; get; }
        

    }
}
    #endregion