using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        #region Fields
        private decimal extraFee;
        #endregion

        #region Properities
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(ExtraFee),
                        "Extra fee cannot be negative.");

                extraFee = value;
            }
        }
        #endregion

        #region Constructors
        public ExpressShipment(string trackingCode,
                         string description,
                         decimal weight,
                         decimal deliveryFee,
                         DeliveryAddress destination, decimal extraFee, ShipmentStatus status) : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            ExtraFee = extraFee;
        }
        #endregion

        #region Methods
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("=== Express Shipment ===");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Status: {TrackingCode} is {Status}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Destination: {Destination}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");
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
            return EstimatedCost * 0.08m;
        }
        #endregion



    }
}
