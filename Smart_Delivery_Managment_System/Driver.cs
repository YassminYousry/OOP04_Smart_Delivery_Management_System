using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Managment_System
{
    public class Driver
    {
        #region Fields
        private int driverId;
        private static int nextId = 1;

        private string fullName = string.Empty;
        private string phoneNumber = string.Empty;
        #endregion

        #region Properties
        public int DriverId
        {
            get { return driverId; }
        }

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.");

                fullName = value;
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone number cannot be empty.");

                phoneNumber = value;
            }
        }
        #endregion

        #region Constructor
        public Driver(string fullName, string phoneNumber)
        {
            driverId = nextId++;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
        #endregion

        #region Methods
        public void PrintDriver()
        {
            Console.WriteLine($"Driver ID: {DriverId}");
            Console.WriteLine($"Full Name: {FullName}");
            Console.WriteLine($"Phone Number: {PhoneNumber}");
        }
        #endregion
    }
}
