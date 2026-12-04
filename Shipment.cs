using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal struct Shipment
    {
        private string? TrackingCode;
        private string? Description;
        private double Weight;
        private decimal DeliveryFee;
        public DeliveryAddress Destination { get; set; }
        public string trackingCode
        {
            get { return TrackingCode; }
            private set { if (!string.IsNullOrWhiteSpace(value))
                {
                    TrackingCode = value;
                } }
        }
        public string description
        {
            get { return Description; }
             set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    Description = value;
                }
            }
        }
        public double weight
        {
            get { return Weight ; }
            set
            {
                if (value>0)
                {
                    Weight = value;
                }
            }
        }
        public decimal deliveryFee
        {
            get { return DeliveryFee; }
           private set
            {
                if (value > 0)
                {
                    DeliveryFee = value;
                }
            }
        }
        public DeliveryAddress deliveryaddress { get; set; }
        public decimal EstimatedCost
        {
            get
            {
                return (DeliveryFee + (decimal)(Weight * 5));
            }
        }
        public Shipment(string trackingcode) : this(trackingcode, "Unknown", 1, 50, new DeliveryAddress()) { }
        public Shipment(string? trackingCode, string? description, double weight, int deliveryFee, DeliveryAddress destination)
        {
            Description = "Unknown"; Weight = 1; DeliveryFee = 50;
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
          // لسة مخدناش ال indexer 

    }
}
