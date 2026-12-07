
namespace Smart_Delivery_Managment_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Create a Driver (a)
            Driver driver = new Driver("Ahmed Yousry", "01512345678");
            #endregion

            #region Create Delivery Center (b)
            string centerName;

            do
            {
                Console.Write("Enter Delivery Center Name: ");
                centerName = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(centerName))
                    Console.WriteLine("Center name cannot be empty.");

            }
            while (string.IsNullOrWhiteSpace(centerName));

            DeliveryCenter center = new DeliveryCenter(centerName);

            #endregion

            #region Assign the Driver to the DeliveryCenter (c)
            center.Driver = driver;
            #endregion

            #region Create one StandardShipment (d)

            Console.WriteLine($"\nEnter Standard Shipment Data");

            // trackingCode
            string trackingCode;

            while (true)
            {
                Console.Write("Tracking Code: ");
                trackingCode = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    Console.WriteLine("Tracking code cannot be empty.");
                    continue;
                }

                if (center.ContainsTrackingCode(trackingCode))
                {
                    Console.WriteLine("Tracking code already exists.");
                    continue;
                }

                break;
            }

            // description
            string description;
            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(description))
                    Console.WriteLine("Description cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(description));

            // weight
            decimal weight;
            while (true)
            {
                Console.Write("Weight: ");

                if (!decimal.TryParse(Console.ReadLine(), out weight))
                {
                    Console.WriteLine("Invalid weight.");
                    continue;
                }

                if (weight <= 0)
                {
                    Console.WriteLine("Weight must be greater than 0.");
                    continue;
                }

                break;
            }

            // deliveryFee
            decimal deliveryFee;
            while (true)
            {
                Console.Write("Delivery Fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out deliveryFee))
                {
                    Console.WriteLine("Invalid delivery fee.");
                    continue;
                }

                if (deliveryFee <= 0)
                {
                    Console.WriteLine("Delivery fee must be greater than 0.");
                    continue;
                }

                break;
            }

            // address
            string city;
            do
            {
                Console.Write("City: ");
                city = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(city))
                    Console.WriteLine("City cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(city));

            string street;
            do
            {
                Console.Write("Street: ");
                street = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(street))
                    Console.WriteLine("Street cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(street));

            int buildingNumber;
            while (true)
            {
                Console.Write("Building Number: ");

                if (!int.TryParse(Console.ReadLine(), out buildingNumber))
                {
                    Console.WriteLine("Invalid building number.");
                    continue;
                }

                if (buildingNumber <= 0)
                {
                    Console.WriteLine("Building number must be greater than 0.");
                    continue;
                }

                break;
            }

            // status
            Console.WriteLine("Choose Shipment Status:");
            Console.WriteLine("1. Ready");
            Console.WriteLine("2. Out For Delivery");
            Console.WriteLine("3. Delivered");

            int statusChoice;
            while (!int.TryParse(Console.ReadLine(), out statusChoice) ||
                   statusChoice < 1 || statusChoice > 3)
            {
                Console.Write("Invalid choice. Enter 1, 2, or 3: ");
            }

            ShipmentStatus status = (ShipmentStatus)statusChoice;

            try
            {
                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                StandardShipment standardShipment =
                    new StandardShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address,
                        status);

                if (center.AddShipment(standardShipment))
                    Console.WriteLine("Standard Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            #endregion

            #region Create one ExpressShipment (e)

            Console.WriteLine($"\nEnter Express Shipment Data");

            // Reusing variables for ExpressShipment
            // trackingCode
            while (true)
            {
                Console.Write("Tracking Code: ");
                trackingCode = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    Console.WriteLine("Tracking code cannot be empty.");
                    continue;
                }

                if (center.ContainsTrackingCode(trackingCode))
                {
                    Console.WriteLine("Tracking code already exists.");
                    continue;
                }

                break;
            }

            // description
            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(description))
                    Console.WriteLine("Description cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(description));

            // weight
            while (true)
            {
                Console.Write("Weight: ");

                if (!decimal.TryParse(Console.ReadLine(), out weight))
                {
                    Console.WriteLine("Invalid weight.");
                    continue;
                }

                if (weight <= 0)
                {
                    Console.WriteLine("Weight must be greater than 0.");
                    continue;
                }

                break;
            }

            // deliveryFee
            while (true)
            {
                Console.Write("Delivery Fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out deliveryFee))
                {
                    Console.WriteLine("Invalid delivery fee.");
                    continue;
                }

                if (deliveryFee <= 0)
                {
                    Console.WriteLine("Delivery fee must be greater than 0.");
                    continue;
                }

                break;
            }

            // city
            do
            {
                Console.Write("City: ");
                city = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(city))
                    Console.WriteLine("City cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(city));

            // street
            do
            {
                Console.Write("Street: ");
                street = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(street))
                    Console.WriteLine("Street cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(street));

            // buildingNumber
            while (true)
            {
                Console.Write("Building Number: ");

                if (!int.TryParse(Console.ReadLine(), out buildingNumber))
                {
                    Console.WriteLine("Invalid building number.");
                    continue;
                }

                if (buildingNumber <= 0)
                {
                    Console.WriteLine("Building number must be greater than 0.");
                    continue;
                }

                break;
            }

            // extraFee
            decimal extraFee;

            while (true)
            {
                Console.Write("Extra Fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out extraFee))
                {
                    Console.WriteLine("Invalid extra fee.");
                    continue;
                }

                if (extraFee < 0)
                {
                    Console.WriteLine("Extra fee cannot be negative.");
                    continue;
                }

                break;
            }

            // status
            Console.WriteLine("Choose Shipment Status:");
            Console.WriteLine("1. Ready");
            Console.WriteLine("2. Out For Delivery");
            Console.WriteLine("3. Delivered");

            while (!int.TryParse(Console.ReadLine(), out statusChoice) ||
                   statusChoice < 1 || statusChoice > 3)
            {
                Console.Write("Invalid choice. Enter 1, 2, or 3: ");
            }

            status = (ShipmentStatus)statusChoice;

            // Create DeliveryAddress and ExpressShipment objects and add to center
            try
            {
                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                ExpressShipment expressShipment =
                    new ExpressShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address,
                        extraFee,
                        status);

                if (center.AddShipment(expressShipment))
                    Console.WriteLine("Express Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            #endregion

            #region Create one InternationalShipment (f)

            Console.WriteLine($"\nEnter International Shipment Data");

            // trackingCode
            while (true)
            {
                Console.Write("Tracking Code: ");
                trackingCode = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    Console.WriteLine("Tracking code cannot be empty.");
                    continue;
                }

                if (center.ContainsTrackingCode(trackingCode))
                {
                    Console.WriteLine("Tracking code already exists.");
                    continue;
                }

                break;
            }

            // description
            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(description))
                    Console.WriteLine("Description cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(description));

            // weight
            while (true)
            {
                Console.Write("Weight: ");

                if (!decimal.TryParse(Console.ReadLine(), out weight))
                {
                    Console.WriteLine("Invalid weight.");
                    continue;
                }

                if (weight <= 0)
                {
                    Console.WriteLine("Weight must be greater than 0.");
                    continue;
                }

                break;
            }

            // deliveryFee
            while (true)
            {
                Console.Write("Delivery Fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out deliveryFee))
                {
                    Console.WriteLine("Invalid delivery fee.");
                    continue;
                }

                if (deliveryFee <= 0)
                {
                    Console.WriteLine("Delivery fee must be greater than 0.");
                    continue;
                }

                break;
            }

            // address
            do
            {
                Console.Write("City: ");
                city = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(city))
                    Console.WriteLine("City cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(city));

            do
            {
                Console.Write("Street: ");
                street = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(street))
                    Console.WriteLine("Street cannot be empty.");
            }
            while (string.IsNullOrWhiteSpace(street));

            while (true)
            {
                Console.Write("Building Number: ");

                if (!int.TryParse(Console.ReadLine(), out buildingNumber))
                {
                    Console.WriteLine("Invalid building number.");
                    continue;
                }

                if (buildingNumber <= 0)
                {
                    Console.WriteLine("Building number must be greater than 0.");
                    continue;
                }

                break;
            }

            // destinationCountry
            string destinationCountry;

            do
            {
                Console.Write("Destination Country: ");
                destinationCountry = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(destinationCountry))
                    Console.WriteLine("Destination Country cannot be empty.");

            }
            while (string.IsNullOrWhiteSpace(destinationCountry));

            // customsFee
            decimal customsFee;

            while (true)
            {
                Console.Write("Customs Fee: ");

                if (!decimal.TryParse(Console.ReadLine(), out customsFee))
                {
                    Console.WriteLine("Invalid customs fee.");
                    continue;
                }

                if (customsFee < 0)
                {
                    Console.WriteLine("Customs fee cannot be negative.");
                    continue;
                }

                break;
            }

            // status
            Console.WriteLine("Choose Shipment Status:");
            Console.WriteLine("1. Ready");
            Console.WriteLine("2. Out For Delivery");
            Console.WriteLine("3. Delivered");

            while (!int.TryParse(Console.ReadLine(), out statusChoice) ||
                   statusChoice < 1 || statusChoice > 3)
            {
                Console.Write("Invalid choice. Enter 1, 2, or 3: ");
            }

            status = (ShipmentStatus)statusChoice;

            try
            {
                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                InternationalShipment InternationalShipment =
                    new InternationalShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address,
                        destinationCountry,
                        customsFee, status);

                if (center.AddShipment(InternationalShipment))
                    Console.WriteLine("International Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            #endregion

            #region Print All Shipments (h)
            Console.WriteLine("\n======================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("======================================");

            center.PrintAllShipments();
            #endregion

            #region Print Using DeliveryHelper (i)

            for (int i = 0; i < center.Count; i++)
            {
                DeliveryHelper.PrintShipmentDetails(center[i]);
            }

            #endregion

            #region Demonstrate both versions of UpdateWeight() (j)

            Console.WriteLine("\n--- Demonstrating UpdateWeight() Overloading ---");

            Shipment shipment = center[0];

            Console.WriteLine($"Original Weight: {shipment.Weight}");

            shipment.UpdateWeight(10);
            Console.WriteLine($"Updated Weight(10): {shipment.Weight}");

            shipment.UpdateWeight(10, 2);
            Console.WriteLine($"Updated Weight After Packaging UpdateWeight(10, 2): {shipment.Weight}");

            #endregion

            #region Mixed Shipment Array (k)

            Shipment[] shipments = { center[0], center[1], center[2] };

            Console.WriteLine("\n--- Mixed Shipment Array ---");

            foreach (Shipment everyShipment in shipments)
            {
                everyShipment.PrintShipment();
                Console.WriteLine();
            }

            #endregion

            #region Print Tracking Status of Every Shipment

            Console.WriteLine("\n--- Tracking Statuses ---");
            center.PrintTrackingStatuses();

            #endregion

            #region Print Insurance Costs of Every Shipment

            Console.WriteLine("\n--- Insurance Costs ---");
            center.PrintInsuranceCosts();

            #endregion

            #region Store Shipments in ITrackable[] and Print Statuses

            ITrackable[] trackableShipments =
            {
                 center[0] as ITrackable,
                 center[1] as ITrackable,
                 center[2] as ITrackable
            };

            Console.WriteLine("\n--- Tracking Statuses ---");

            foreach (ITrackable t in trackableShipments)
            {
                t.GetTrackingStatus();
            }

            #endregion

            #region Store Shipments in IInsurable[] and Print Statuses

            IInsurable[] insurableShipments =
            {
                 center[0] as IInsurable,
                 center[1] as IInsurable,
                 center[2] as IInsurable
            };

            Console.WriteLine("\n--- Insurance Costs ---");

            foreach (IInsurable i in insurableShipments)
            {
                Console.WriteLine($"Insurance Cost: {i.CalculateInsurance()}");
            }

            #endregion





        }
    }
}
