using OOPSession04.InterFace;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;


namespace OOPSession04.Shipments
{
    internal class DeliveryCenter : Shipment, ITrackable, IInsurable
    {
      
            protected string Centername = default!;
            private Shipment[] Shipments;
        int count = default!;


        public DeliveryCenter(int capacity, string centerName, string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
            {
                Centername = centerName;
                Shipments = new Shipment[capacity];

            }

       
        public void AddShipment(Shipment shipment)
        {
            if (count < Shipments.Length)
            {
                Shipments[count] = shipment;
                count++;
            }
            else
            {
                Console.WriteLine("Delivery Center is full!");
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("================================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("================================================");

            for (int i = 0; i < count; i++)
            {
                Shipments[i].PrintShipment();
                Console.WriteLine("------------------------------------------------");
            }
        }

 
        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < count; i++)
            {
                if (Shipments[i] is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
        public override decimal EstimatedCost => throw new NotImplementedException();


        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }

        public string GetTrackingStatus()
        {
            throw new NotImplementedException();
        }

        public decimal CalculateInsurance()
        {
            throw new NotImplementedException();
        }
    }

    }
