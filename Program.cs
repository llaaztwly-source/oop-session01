using System.Diagnostics.Metrics;

namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            // a) DeliveryAddress variable is a value type when is modified create independent copy of data
            // b)Customer variable is a reference type when is modified create dependent copy of data
            #endregion

            #region Q2

            //a)No data validation ,No access control,Tight coupling
            //b)Enforce Validation,Control Access,Decouple Implementation

            #endregion

            #region Q3
            //DeliveryAddress d1= new DeliveryAddress("Cairo","Shoubra",14);
            //DeliveryAddress d2= new DeliveryAddress();
            //d2 = d1;
            //d2.Street = "Zamalek";
            //Console.WriteLine(d1.GetFullAddress());
            //Console.WriteLine(d2.GetFullAddress());
            #endregion


            #region Q4
            int counter = 0;
            Shipment[] shipment = new Shipment[3];
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment: {i+1} Data");
                Console.Write("Tracking Code: ");
                string trackingcode=Console.ReadLine()??"";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine() ?? "1");
                Console.Write("Delivery Fee: ");
                int deliveryFee = int.Parse(Console.ReadLine() ?? "50");
                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";
                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine() ?? "0");
                Console.WriteLine();
                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment newShipment = new Shipment(trackingcode, description, weight, deliveryFee, address);
                if (counter < shipment.Length)
                {
                    shipment[counter] = newShipment;
                    counter++;
                    Console.WriteLine("Shipment added successfully.");
                }
                Console.WriteLine("--- All Shipments ---");
                for (int j = 0; j < counter; j++)
                {
                    Shipment s = shipment[j];
                    Console.WriteLine($"Tracking Code: {s.trackingCode}");
                    Console.WriteLine($"Description: {s.description}");
                    Console.WriteLine($"Weight: {s.weight} KG");
                    Console.WriteLine($"Delivery Fee: {s.deliveryFee} EGP");
                    Console.WriteLine($"Destination: {s.Destination.GetFullAddress()}");
                    Console.WriteLine($"Estimated Cost: {s.EstimatedCost} EGP\n");
                }
                Console.Write("Enter a tracking code to search: ");
                string searchcode = Console.ReadLine() ?? "";
                bool isFound = false;
                for (int j = 0; j < shipment.Length; j++)
                {
                    if (shipment[j].trackingCode == searchcode)
                    {
                     isFound = true;
                        Console.WriteLine($"Shipment Found:{shipment[j].trackingCode} - {shipment[j].description}");
                        break;
                    }
                    if(!isFound)
                    {
                        Console.WriteLine("Shipment is not found");
                    }
                }
            }
            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress Originaladdress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress Copyaddress = Originaladdress;
            Copyaddress.BuildingNumber = 20;
            Copyaddress.City = "Makram Ebied Street";
            Console.WriteLine($"Original Address: {Originaladdress.GetFullAddress()}");
            Console.WriteLine($"Copy Address: {Copyaddress.GetFullAddress()}");
             
            #endregion




        }
    }
}
