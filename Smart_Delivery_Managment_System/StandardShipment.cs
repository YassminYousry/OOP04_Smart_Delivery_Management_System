using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    internal class StandardShipment : Shipment
    {
        #region Constructors
        public StandardShipment(string trackingCode,
                         string description,
                         decimal weight,
                         decimal deliveryFee,
                         DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);
        #endregion

        #region Methods
        public override void PrintShipment()
        {
            Console.WriteLine("=== Standard Shipment ===");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
        #endregion

    }

}

