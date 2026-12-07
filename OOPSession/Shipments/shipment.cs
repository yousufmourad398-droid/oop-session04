using System;
using System.Collections.Generic;
using System.Text;

namespace OOPSession04.Shipments
{
   
        internal abstract class Shipment
        {

            protected string TrackingCode = default!;
            protected string Description = default!;
            protected decimal Weight = default!;
            protected decimal Deliveryfee = default!;

            protected DeliveryAddress Destination = default!;
            public DeliveryAddress destination { get; set; } = default!;
            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                Deliveryfee = deliveryFee;
                Destination = destination;
            }
            public string trackingCode
            {
                get
                {
                    return TrackingCode;
                }

                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("Tracking code updated.");
                    }
                    TrackingCode = value;
                }
            }
            public string description
            {
                get
                {
                    return Description;
                }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("Description updated.");
                    }
                    Description = value;
                }
            }
            public decimal weight
            {
                get
                {
                    return Weight;
                }
                set
                {
                    if (value > 0)
                    {
                        Console.WriteLine("Weight updated.");
                    }
                    Weight = value;
                }
            }
            public decimal deliveryFee
            {
                get
                {
                    return Deliveryfee;
                }
                set
                {
                    if (value > 0)
                    {
                        Console.WriteLine("Delivery fee updated.");
                    }
                    Deliveryfee = value;
                }
            }
            public abstract decimal EstimatedCost { get; }
            public abstract void PrintShipment();
        }
    }

