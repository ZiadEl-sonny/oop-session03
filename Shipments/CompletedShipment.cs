using oop_session02;
using oop_session02.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03.Shipments
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
             string trackingCode,
             string description,
             decimal weight,
             decimal deliveryFee,
             DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            base.PrintShipment();
            PrintRow("Status", "Delivered");
        }
    }
}
