using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Lec_1_Oop_Assigment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1

            #region 1.
            //   public struct DeliveryAddress
            //{
            //    public string city;
            //    public string street;
            //}

            //    public class Customer
            //{
            //        public string name;

            //}

            // a) assuming city is copied and modified
            // {nothing changes at all every var has it's own ref cause it's stuct value type}

            //b)
            // Customer c1 = new Customer("mohamed");
            // Customer c2 = c1; // both refers the same obj in memory
            //c2.name =  "ali"
            // now both will points for ali and both prints ali 



            #endregion



            #region 2.

            /*
                public struct Shipment
            {
            public string;
            description; public
            double weight; public
            decimal DeliveryFee; 

            }
            
            a) 1.We cannot make variables read only
               2.Public fields All fields are public, any code can access and modify them directly
               3.No data validation: We can assign invalid values


            b)
             1. Make fields private to prevent direct access from outside the struct.
             2. Create public properties to control how data is accessed and modified.
             3. Add validation inside the properties using get and set.
            
             */




            #endregion


            #endregion




            #region Part 2 (Practical)

            #region a)
            //DeliveryAddress d1 = new DeliveryAddress(); // Generated the prameter less ctor

            //DeliveryAddress d1 = new DeliveryAddress("cairo", "rabeaa road", 32);
            //DeliveryAddress d2 = d1;


            //Console.WriteLine(d1.GetFullAddress());
            //Console.WriteLine(d2.GetFullAddress());


            //Console.WriteLine("===========================");
            //d2.City = "Alexandria";
            //d2.Street = "hassan-mamoun";
            //d2.BuildingName = 21;

            //Console.WriteLine(d1.GetFullAddress()); // nothing get affected
            //Console.WriteLine(d2.GetFullAddress()); // has it's new value

            #endregion



            // No Validations

           

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            for (int i = 0; i<2;i++)
            {
                Shipment shipment = ReadShipment(i + 1);

                if (deliveryCenter.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery center is full!");
            }

            Console.WriteLine("=================================================================");



            // d) Print the three shipments using the int indexer
            Console.WriteLine("\n========== All Shipments ==========");
            for (int i = 0; i< 2; i++)
            {
                deliveryCenter[i].PrintShipment();
            }





            // e) + f) + g) Search by tracking code using the string indexer
            
            Console.WriteLine("\nEnter a tracking code to search: ");
            string? searchCode = Console.ReadLine();

            
            Shipment found = deliveryCenter[searchCode!];

            if (found.TrackingCode != null)
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // h) Demonstrate DeliveryAddress struct copy behavior
            DemonstrateStructCopy();



        }



            #endregion


        

        #region HelperMethod

        static Shipment ReadShipment(int number)
        {
            string? trackingCode, description;
            int weight, bulidingNumber;
            decimal deliveryFee;
            string? city, street;
            DeliveryAddress destination;

            DeliveryCenter deliveryCenter = new DeliveryCenter(); // Nothing intialized




            Console.WriteLine($"Enter Shipment {number} Tracking code: ");
            trackingCode = Console.ReadLine();

            Console.WriteLine($"Enter Shipment {number} Description: ");
            description = Console.ReadLine();

            Console.WriteLine($"Enter Shipment {number} Weight: ");
            weight = int.Parse(Console.ReadLine()!);

            Console.WriteLine($"Enter Shipment {number} DeliveryFee: ");
            deliveryFee = decimal.Parse(Console.ReadLine()!);

            Console.WriteLine($"Enter Shipment {number} City: ");
            city = Console.ReadLine();

            Console.WriteLine($"Enter Shipment {number} Street: ");
            street = Console.ReadLine();

            Console.WriteLine($"Enter Shipment {number} Building number: ");
            bulidingNumber = int.Parse(Console.ReadLine()!);

            Console.WriteLine("=================================================================");

            destination = new DeliveryAddress(city, street, bulidingNumber);

            return new Shipment(trackingCode, description, weight, deliveryFee,destination);
        }


        static void DemonstrateStructCopy()
        {
            Console.WriteLine("\n========== DeliveryAddress Copy Test ==========");

            DeliveryAddress d1 = new DeliveryAddress("cairo", "rabeaa road", 32);
            DeliveryAddress d2 = d1; // a COPY (value type)

            d2.City = "Alexandria";
            d2.Street = "hassan-mamoun";
            d2.BuildingName = 21;

            Console.WriteLine("Original: " + d1.GetFullAddress()); // nothing got affected
            Console.WriteLine("Copy    : " + d2.GetFullAddress()); // has the new values
        }

        #endregion

    }
}
