using System;
using System.Collections.Generic;
using System.Text;


namespace task1_oop
{

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }


    #region Q2(practical)

    // Create a Shipment struct with private fields:
    // TrackingCode, Description, Weight, and DeliveryFee

    // Apply proper encapsulation using public properties:
    // TrackingCode cannot be null, empty, or whitespace.
    // Description cannot be null, empty, or whitespace.
    // Weight must be greater than 0.
    // DeliveryFee must be greater than 0.
    // If an invalid value is assigned, keep the previous valid value.

    // Add the following properties:
    // - TrackingCode: read-only from outside the struct.
    // - Description: read/write with validation.
    // - Weight: read/write with validation.
    // - DeliveryFee: public getter and private setter.
    // - Destination: public read/write property.
    // - EstimatedCost: calculated property that returns
    //   DeliveryFee + (Weight * 5).
    // - EstimatedCost must not be stored in a separate field.
    // Solution


    // Assignment02 - Q1 (Practical)
    // Shipment Class

    // Reuse Shipment from Assignment 01.
    // Keep all properties and validation rules.
    // Keep constructor overloading.
    // Keep EstimatedCost, UpdateDeliveryFee()and PrintShipment().
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get
            {
                return weight;
            }

            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }

            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }



        #region Q3(practical)

        // Add constructor overloading to Shipment:

        // 1. The first constructor receives only trackingCode
        // It uses default values:
        // Description = "Unknown", Weight = 1,DeliveryFee = 50, and a default destination

        // 2. The second constructor receives trackingCode,description, weight, deliveryFee, and destination
        // Each constructor must initialize the object with valid data


        // Solution
        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, default)
        {
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        #endregion

        #region Q4(practical)

        // Add the following methods to Shipment:

        // UpdateDeliveryFee(decimal newFee): Updates the fee only when newFee is greater than 0.
        // PrintShipment():Prints all shipment information, includingthe estimated cost.


        // Solution
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        #endregion

    }

    #endregion

    // Assignment02  Q4 Demonstrate Class Relationships
    // Inheritance Relationship (IS-A)
    // Shipment 
    //   |-- StandardShipment
    //   |-- ExpressShipment
    //   |-- InternationalShipment
    


    #region Assignment02 Q2 (A) - StandardShipment

    // Create a class named StandardShipment that inherits from Shipment.
    // No additional properties.
    // Use constructor chaining.

    // Solution

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        // Override PrintShipment to display the shipment type :
        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");
            base.PrintShipment();
            Console.WriteLine("--------------------------------");
        }
    }

    #endregion

    #region Assignment02 Q2 (B) - ExpressShipment

    // Create ExpressShipment that inherits from Shipment.
    // Add ExtraFee with validation.
    // Override EstimatedCost.
    // Use constructor chaining.

    // Solution

    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        // Override PrintShipment to display the shipment type and the extra fee

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
            Console.WriteLine("--------------------------------");
        }
    }

    #endregion

    #region Assignment02 Q2 (C) - InternationalShipment

    // Create InternationalShipment that inherits from Shipment.
    // Add DestinationCountry and CustomsFee with validation.
    // Override EstimatedCost.
    // Use constructor chaining.

    // Solution

    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;

        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + CustomsFee;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description,
             weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // Override PrintShipment to display the shipment type, destination country and customs fee :

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            Console.WriteLine("--------------------------------");
        }
    }

    #endregion

    #region Assignment02 Q3 

    // Create a DeliveryCenter struct

    // Store up to 10 shipments using a private Shipment[] array.

    // Add an integer indexer:
    // Returns the shipment at the given position.
    // Allows replacing a shipment.
    // If the index is invalid, the getter returns default.
    // If the index is invalid while setting, do nothing.

    // Add a string indexer:
    //  Returns the first shipment with the matching
    //  tracking code.
    //  Returns default if no matching shipment is found.

    // Add a method named AddShipment:
    //  Adds the shipment to the first available position.
    //  Returns true if added successfully.
    //  Returns false if the delivery center is full.


    // Solution
    public class DeliveryCenter
    {
        private Shipment?[] shipments;
        public string CenterName { get; set; } = "";

        public DeliveryCenter()
        {
            shipments = new Shipment?[20];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i]?.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        // Remove a shipment by its tracking code :
        // Return true if removed, otherwise false :
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i]?.TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        // Print all shipments stored in the delivery center
        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                shipments[i]?.PrintShipment();
            }
        }


    }
       #endregion


    
}
