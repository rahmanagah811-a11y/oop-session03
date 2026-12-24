namespace ConsoleApp7
{
    using System;

    namespace SmartDeliverySystem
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

        // Q1
        public class Shipment
        {
            private string _trackingCode = "Unknown";
            private string _description = "Unknown";
            private decimal _weight = 1;
            private decimal _deliveryFee = 50;

            public string TrackingCode
            {
                get { return _trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _trackingCode = value;
                }
            }

            public string Description
            {
                get { return _description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _description = value;
                }
            }

            public decimal Weight
            {
                get { return _weight; }
                set
                {
                    if (value > 0)
                        _weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return _deliveryFee; }
                private set
                {
                    if (value > 0)
                        _deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public virtual decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public Shipment(string trackingCode)
                : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
            {
            }

            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public void UpdateWeight(decimal newWeight)
            {
                if (newWeight > 0)
                    Weight = newWeight;
            }

            public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
            {
                if (newWeight > 0 && extraPackingWeight >= 0)
                    Weight = newWeight + extraPackingWeight;
            }

            public virtual void PrintShipment()
            {
                Console.WriteLine("Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }

            protected void PrintCommonDetails(int width = 14)
            {
                PrintLine("Tracking Code", TrackingCode, width);
                PrintLine("Description", Description, width);
                PrintLine("Weight", $"{Weight} KG", width);
                PrintLine("Delivery Fee", $"{DeliveryFee} EGP", width);
            }

            protected static void PrintLine(string label, object value, int width = 14)
            {
                Console.WriteLine($"{label.PadRight(width)}: {value}");
            }
        }

        // Theoretical Q1
        // a) What is the difference between Method Overloading and Method Overriding?
        // Method Overloading means having several methods with the same name in the same class but with
        // different parameter lists (different number, types, or order of parameters). The compiler decides
        // which version to call, and the return type alone is not enough to distinguish the methods.
        // For example: UpdateWeight(decimal) and UpdateWeight(decimal, decimal) in Shipment.
        // Method Overriding means a derived class provides its own implementation of a virtual (or abstract)
        // method that it inherited from the base class, using the same signature. It needs inheritance and the
        // virtual/override keywords. For example: every shipment type overrides PrintShipment().
        //
        // b) What is the difference between Static Binding and Dynamic Binding?
        // Static (early) binding means the method call is resolved at compile time, based on the declared type
        // of the variable. It is used with overloaded methods, non-virtual methods, static methods, and private methods.
        // Dynamic (late) binding means the method call is resolved at runtime, based on the actual type of the object.
        // It is used with virtual and overridden methods. For example, with
        // Shipment s = new ExpressShipment(...); s.PrintShipment(); the ExpressShipment version runs,
        // even though the declared type of s is Shipment.

        // Q2
        public class StandardShipment : Shipment
        {
            public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            // Q4
            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }
        }

        public class ExpressShipment : Shipment
        {
            private decimal _extraFee;

            public decimal ExtraFee
            {
                get { return _extraFee; }
                set
                {
                    if (value >= 0)
                        _extraFee = value;
                }
            }

            // Q2
            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            // Q3
            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            }

            // Q4
            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Extra Fee", $"{ExtraFee} EGP");
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }
        }

        public class InternationalShipment : Shipment
        {
            private string _destinationCountry = "Unknown";
            private decimal _customsFee;

            public string DestinationCountry
            {
                get { return _destinationCountry; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _destinationCountry = value;
                }
            }

            public decimal CustomsFee
            {
                get { return _customsFee; }
                set
                {
                    if (value >= 0)
                        _customsFee = value;
                }
            }

            // Q2
            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            // Q3
            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            // Q4
            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                Console.WriteLine();
                PrintCommonDetails(21);
                PrintLine("Destination Country", DestinationCountry, 21);
                PrintLine("Customs Fee", $"{CustomsFee} EGP", 21);
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP", 21);
            }

            // Q9
            public virtual void GenerateCustomsReport()
            {
                Console.WriteLine($"Customs Report - Shipment {TrackingCode}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            }
        }

        // Theoretical Q2
        // a) What is the purpose of the sealed keyword when applied to a class?
        // A sealed class can't be inherited, so no other class can derive from it. It is used when the design
        // of the class is final and we want to protect its behavior from being changed by inheritance
        // (for example CompletedShipment, which represents a shipment that is already completed).
        //
        // b) What is the difference between a sealed class and a sealed method?
        // A sealed class stops inheritance completely: no class can derive from it at all.
        // A sealed method stops overriding only: the class can still be inherited, but the derived classes
        // can't override that specific method again. A sealed method must itself be an override of a virtual
        // method from a base class (sealed override).
        //
        // c) Can a sealed method be overridden? Why?
        // No. Once a method is marked as sealed override, no class further down the inheritance chain
        // can override it again, and trying to do that causes a compile-time error. The purpose of sealing
        // the method is to end the overriding chain and lock its implementation at that level.

        // Q5
        public class Driver
        {
            public int DriverId { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }

            public Driver(int driverId, string fullName, string phoneNumber)
            {
                DriverId = driverId;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
        }

        // Q6
        public class DeliveryCenter
        {
            private Shipment[] _shipments = new Shipment[20];

            public string CenterName { get; set; } = "Unknown";

            // Q5
            public Driver Driver { get; set; }

            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= _shipments.Length)
                        return null;

                    return _shipments[index];
                }
                set
                {
                    if (index >= 0 && index < _shipments.Length)
                        _shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < _shipments.Length; i++)
                    {
                        if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                            return _shipments[i];
                    }

                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null)
                    return false;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] == null)
                    {
                        _shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    {
                        _shipments[i] = null;
                        return true;
                    }
                }

                return false;
            }

            public void PrintAllShipments()
            {
                bool isFirst = true;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] == null)
                        continue;

                    if (!isFirst)
                    {
                        Console.WriteLine(new string('-', 42));
                        Console.WriteLine();
                    }

                    isFirst = false;
                    _shipments[i].PrintShipment();
                    Console.WriteLine();
                }

                if (isFirst)
                    Console.WriteLine("No shipments to display.");
            }
        }

        // Q7
        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                if (shipment == null)
                    return;

                shipment.PrintShipment();
            }
        }

        // Q8
        public sealed class CompletedShipment : Shipment
        {
            public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Completed Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }
        }

        // Q9
        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine($"Priority Customs Report - Shipment {TrackingCode}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            }
        }

        internal class Program
        {
            // Q10
            static void Main(string[] args)
            {
                Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

                DeliveryCenter center = new DeliveryCenter();
                center.Driver = driver;

                StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
                ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Street", 8), 30);
                InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Alexandria", "Corniche Street", 20), "Germany", 100);

                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                PrintBar('=');
                Console.WriteLine("Delivery Center");
                PrintBar('=');
                Console.WriteLine();
                Console.WriteLine($"Driver : {center.Driver.FullName}");
                Console.WriteLine();
                PrintBar('-');
                Console.WriteLine();
                center.PrintAllShipments();

                PrintBar('=');
                Console.WriteLine();
                Console.WriteLine("Printing Using DeliveryHelper...");
                Console.WriteLine();

                DeliveryHelper.PrintShipmentDetails(standard);
                Console.WriteLine();
                Console.WriteLine("Standard Shipment Printed Successfully.");
                Console.WriteLine();

                DeliveryHelper.PrintShipmentDetails(express);
                Console.WriteLine();
                Console.WriteLine("Express Shipment Printed Successfully.");
                Console.WriteLine();

                DeliveryHelper.PrintShipmentDetails(international);
                Console.WriteLine();
                Console.WriteLine("International Shipment Printed Successfully.");
                Console.WriteLine();

                PrintBar('=');
                Console.WriteLine();
                Console.WriteLine("Updating Weight...");
                Console.WriteLine();
                Console.WriteLine($"Original Weight : {standard.Weight} KG");
                Console.WriteLine();

                standard.UpdateWeight(5);
                Console.WriteLine($"Updated Weight : {standard.Weight} KG");
                Console.WriteLine();

                standard.UpdateWeight(5, 0.5m);
                Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
                Console.WriteLine();

                PrintBar('=');
                Console.WriteLine();
                Console.WriteLine("Printing Using Shipment[]...");
                Console.WriteLine();

                Shipment[] shipments = { standard, express, international };
                foreach (Shipment shipment in shipments)
                {
                    shipment.PrintShipment();
                    Console.WriteLine();
                }

                PrintBar('=');
                Console.WriteLine();
                Console.WriteLine("Sealed Class and Sealed Method...");
                Console.WriteLine();

                CompletedShipment completed = new CompletedShipment("SH004", "Keyboard", 1, 40, new DeliveryAddress("Cairo", "Makram Ebeid Street", 30));
                completed.PrintShipment();
                Console.WriteLine();

                PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Camera", 2, 150, new DeliveryAddress("Cairo", "Nasr City Street", 12), "France", 60);
                priority.GenerateCustomsReport();
                Console.WriteLine();

                PrintBar('=');
            }

            static void PrintBar(char symbol)
            {
                Console.WriteLine(new string(symbol, 42));
            }
        }
    }
}
