using System;
using System.Collections.Generic;
using System.Text;
using OOPSession04.InterFace;

namespace OOPSession04.Shipments
{
    internal class ExpressShipment
    {
        internal class InternationalShimpment : Shipment, ITrackable, IInsurable
        {
            protected decimal CustomsFee = default!;
            protected string Destinationcountry = default!;
            public InternationalShimpment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
            {
                CustomsFee = customsFee;
                Destinationcountry = destinationCountry;
            }
            public decimal customsFee
            {
                get
                {
                    return CustomsFee;
                }
                set
                {
                    if (value > 0)
                    {
                        Console.WriteLine("Customs fee updated.");
                    }
                    CustomsFee = value;
                }
            }
            public string destinationCountry
            {
                get
                {
                    return Destinationcountry;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("Destination country updated.");
                    }
                    Destinationcountry = value;
                }
            }
          
            public override decimal EstimatedCost => (Weight * 5) + Deliveryfee + CustomsFee;
            public override void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {trackingCode} Description: {description} Weight: {weight} Delivery Fee: ${deliveryFee} Customs Fee: ${customsFee} Destination Country: {destinationCountry} Destination: {destination}");
            }
            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.08m;

            }

            public string GetTrackingStatus()
            {
                throw new NotImplementedException();
            }
        }
        
    }
}
