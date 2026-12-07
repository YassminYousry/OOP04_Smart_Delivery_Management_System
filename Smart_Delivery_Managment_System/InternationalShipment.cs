using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        #region Fields
        private string destinationCountry;
        private decimal customsFee;
        #endregion

        #region Properties
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Destination country cannot be null, empty, or whitespace.");

                destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(CustomsFee),
                        "Customs fee cannot be negative.");

                customsFee = value;
            }
        }
        #endregion

        #region Constructors
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee, ShipmentStatus status) : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        #endregion

        #region Methods
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("=== International Shipment ===");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Status: {TrackingCode} is {Status}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Destination: {Destination}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Insurance: {CalculateInsurance()}");
            Console.WriteLine();
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("=== Customs Report ===");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

        public string GetTrackingStatus()
        {
            Console.WriteLine($"Status: {TrackingCode} is {Status}");
            return Status.ToString();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        #endregion
    }
}
