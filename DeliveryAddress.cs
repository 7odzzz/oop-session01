using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_1_Oop_Assigment
{
    internal struct DeliveryAddress
    {
        
        #region Fields/Prop
        
        public string? City { get; set; } 
        public string? Street { get; set; }
        public int BuildingName { get; set; }   

        #endregion

        #region ctor

        public DeliveryAddress(string? city, string? street, int buildingName)
        {
            City = city;
            Street = street;
            BuildingName = buildingName;
        }
        #endregion
    

        #region methods
        public string GetFullAddress()
        {
            return $"City: {City} -- Street: {Street} -- BuildingName:  {BuildingName}";
        }

        #endregion  
    }
    }
