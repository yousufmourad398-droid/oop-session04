using System;
using System.Collections.Generic;
using System.Text;
using OOPSession04.InterFace;

namespace OOPSession04.Shipments
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }

        public override decimal EstimatedCost => throw new NotImplementedException();

        public string GetTrackingStatus()
        {
            throw new NotImplementedException();
        }

        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;

        }
    }
}
