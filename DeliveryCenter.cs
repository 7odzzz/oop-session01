using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_1_Oop_Assigment
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipments;
        public DeliveryCenter()
        {
            shipments = new Shipment[10]; // intialize array

        }
        // int indexer
        public Shipment this[int index]
        {
            get 
            {
                //return shipments[index];
                if (index < 0 || index >= shipments.Length)
                    return default;
                return shipments[index];
            }

            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;
                shipments[index] = value;

            }


        }
    
        // string indexer {Return only }
        public Shipment this[string trackingCode] 
        {
            get
            {
                for(int i =0; i< shipments.Length;i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                       return shipments[i];

                }
                    return default;
            }
        }


        public bool AddShipment(Shipment shipment)
        {
            for (int i =0;i<shipments.Length;i++)
            {
                if (shipments[i].TrackingCode == null)
                {
                    shipments[i] = shipment;
                    return true;
                }

            }
                return false; //center is full

        }

    }
}
