using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace C50_GSatTue_OOP01.Smart_Delivery_Management_System
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;
        public DeliveryCenter()
        {
            shipments = new Shipment[10];
            count = 0;
        }
        public Shipment GetShipment(int index)
        {
            if (index < 0 || index > shipments.Length)
                return default;
            return shipments[index];
        }

        public void setShepments(int index, Shipment shipment)
        {
            if (index < 0 || index > shipments.Length)
                return;
            shipments[index] = shipment; 
        }
        public Shipment FindByTrackingCode(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                    return shipments[i];
            }
            return default;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (count >= shipments.Length)
                return false;

            shipments[count] = shipment;
            count++;
            return true;
        }
    }
}

