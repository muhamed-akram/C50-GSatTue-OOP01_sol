using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP01.Smart_Delivery_Management_System
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFees;

        #region Constructors
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            description = "Unknown";
            weight = 1; // here should i put the default value to property or to field ?
            deliveryFees = 50;
             DeliveryAddress Destination = new DeliveryAddress(); //i don't know if this correct to put Destination defult value?
        }

        public Shipment(string trackingCode, string description, double weight,
                        decimal deliveryFee,DeliveryAddress destination) 
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFees = deliveryFee;
            Destination = destination;
        }
        #endregion
        #region Properties
        public DeliveryAddress Destination { set; get; }
       public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
           private set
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
        public double Weight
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
           private set
            {
                if(value > 0)
                    deliveryFees = value;
            }
        }
        public decimal EstimatedCost  => DeliveryFees + ((decimal)Weight * 5);
        #endregion
        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if(newFee > 0)
                DeliveryFees = newFee;
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracing code: {TrackingCode}\nDescription: {Description}\n" +
                              $"Weight: {Weight}\nDelivery Fees: {DeliveryFees}\n" +
                              $"Destination: {Destination}\nEstimated Cost: {EstimatedCost}");
        }
        #endregion
    }
}
