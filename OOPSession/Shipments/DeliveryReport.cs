using OOPSession04.InterFace;
using System;
using System.Collections.Generic;
using System.Text;


namespace OOPSession04.Shipments
{
    internal class DeliveryReport :Shipment, ITrackable, IInsurable
    {
        public DeliveryReport(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
       
            public void PrintShipment(ITrackable shipment)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            public void PrintInsurance(IInsurable shipment)
            {
                string label = shipment switch
                {
                    StandardShipment => "Standard Shipment Insurance",
                    ExpressShipment => "Express Shipment Insurance",
                    InternationalShimpment => "International Shipment Insurance",
                    _ => "Shipment Insurance"
                };

                Console.WriteLine($"{label}: {shipment.CalculateInsurance():F2} EGP");
            }
        


        public override decimal EstimatedCost => throw new NotImplementedException();

        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }

        string ITrackable.GetTrackingStatus()
        {
            throw new NotImplementedException();
        }

        decimal IInsurable.CalculateInsurance()
        {
            throw new NotImplementedException();
        }
    }
}
