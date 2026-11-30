using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP01.Smart_Delivery_Management_System
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private float weight;
        private decimal deliveryFees;

        
        public DeliveryAddress Destination { set; get; }
       public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                trackingCode = value;
            }
        }

        public string Description
        {
            get => description;

              set => description = string.IsNullOrWhiteSpace(value) ? description : value;   
        }
        public float Weight
        {
            set
            {
                if(value > 0)
                    weight = value;
            }
            get => weight;
        }
        public decimal DeliveryFees
        {
            get => deliveryFees;
            set
            {
                if(value > 0)
                    deliveryFees = value;
            }
        }
    }
}
