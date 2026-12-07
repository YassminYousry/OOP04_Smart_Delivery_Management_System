using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
           : base(trackingCode, description, weight, deliveryFee,
              destination, destinationCountry, customsFee, ShipmentStatus.Ready)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("=== Priority Customs Report ===");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }
    }
}
