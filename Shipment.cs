using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_1_Oop_Assigment
{
    internal struct Shipment
    {
        #region priv.fields
        private string? trackingCode;
        private string? description;
        private int weight;
        private decimal deliveryFee;

        #endregion

        #region Properties validated



        public string? TrackingCode
        {
            get { return trackingCode; }
            
            private set //cannot be modified outside the struct
            {
                if (!String.IsNullOrWhiteSpace(value))
                    trackingCode = value;
               

            } 
        }

      
        public string? Description
        {
            get { return description; }
            set 
            {
                // description by default is null
                if (!String.IsNullOrEmpty(value) && !String.IsNullOrWhiteSpace(value)) //dynamically
                    description = value; 

              
            }
        }

        
        public int Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            } 
        }
        
        
        public decimal  DeliveryFee
        {
            get { return deliveryFee;  }

            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }


        public DeliveryAddress Destination { get; set; } // read , write {obj}
        
        public decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } } //Computed property


        




        #endregion


        #region CTOR
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "UNKNOWN";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("unknown" , "unknown" ,0);  // destnation with defaults value of ctor

        }

        public Shipment(string? trackingCode, string? description, int weight, decimal deliveryFee, DeliveryAddress destnation):this("Unknown")
        {

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destnation;

            
        }


        #endregion





        #region Methods

        public void UpdateDeliveryFee(decimal newFee) => DeliveryFee = newFee > 0 ? newFee : DeliveryFee;

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code {TrackingCode} ::: Description of the Shipment: {Description} ::: Weight: {Weight} ::: DeliveryFee: {DeliveryFee} ::: Destination: {Destination.GetFullAddress()} ::: Estimated Cost {EstimatedCost}");

        }
        #endregion



    }
}
