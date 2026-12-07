using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        #region Constructors
        public StandardShipment(string trackingCode,
                         string description,
                         decimal weight,
                         decimal deliveryFee,
                         DeliveryAddress destination,
                         ShipmentStatus status) : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

      
        #endregion

        #region Methods
        public override void PrintShipment()
        {
            Console.WriteLine("=== Standard Shipment ===");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Status: {TrackingCode} is {Status}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Destination: {Destination}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Insurance: {CalculateInsurance()}");
            Console.WriteLine();
        }

        public string GetTrackingStatus()
        {
            Console.WriteLine($"Status: {TrackingCode} is {Status}");
            return Status.ToString();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
        #endregion

    }

}

