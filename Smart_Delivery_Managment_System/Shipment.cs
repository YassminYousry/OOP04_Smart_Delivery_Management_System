using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    public class Shipment
    {
        #region Fields
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        #endregion

        #region Properties
        // public getter and setter for destination
        public DeliveryAddress Destination { get; set; }

        // Read-only property for tracking code
        public string TrackingCode
        {
            get { return trackingCode; }
        }

        // public getter and setter for description
        // Validation: description cannot be null or whitespace
        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be null, empty, or whitespace.");

                description = value;
            }
        }

        // public getter and setter for weight
        // Validation: weight must be greater than 0
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Weight),
                        "Weight must be greater than 0.");

                weight = value;
            }
        }

        // public getter and private setter for delivery fee
        // Validation: delivery fee must be greater than 0
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(DeliveryFee),
                        "Delivery fee must be greater than 0.");

                deliveryFee = value;
            }
        }

        // Calculated property
        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }
        #endregion

        #region Constructors

        // Constructor with only tracking code
        // validation: tracking code cannot be null or whitespace or empty
        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be null, empty, or whitespace.");

            this.trackingCode = trackingCode;

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 1);
        }

        // Constructor with all properties
        // validation: tracking code and description cannot be null or whitespace or empty, weight and delivery fee must be greater than 0
        public Shipment(
                         string trackingCode,
                         string description,
                         decimal weight,
                         decimal deliveryFee,
                         DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be null, empty, or whitespace.");

            this.trackingCode = trackingCode;

            Description = description;
            Weight = weight;

            if (deliveryFee <= 0)
                throw new ArgumentOutOfRangeException(nameof(deliveryFee),
                    "Delivery fee must be greater than 0.");

            DeliveryFee = deliveryFee;

            Destination = destination;
        }
        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee <= 0)
                throw new ArgumentOutOfRangeException(nameof(newFee),
                    "Delivery fee must be greater than 0.");

            DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }

        #region Method Overloading 
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(newWeight),
                    "Weight must be greater than 0.");

            Weight = newWeight;
        }

        public void UpdateWeight(decimal shipmentWeight, decimal packingWeight)
        {
            if (shipmentWeight <= 0)
                throw new ArgumentOutOfRangeException(nameof(shipmentWeight),
                    "Shipment weight must be greater than 0.");

            if (packingWeight < 0)
                throw new ArgumentOutOfRangeException(nameof(packingWeight),
                    "Packing weight cannot be negative.");

            Weight = shipmentWeight + packingWeight;
        }
        #endregion

        #endregion

    }
}
