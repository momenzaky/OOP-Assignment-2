using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2.Models
{
    internal class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
            }
        }

        public ExpressShipment( string trackingCode,string description, decimal weight,decimal deliveryFee,DeliveryAddress destination,decimal extraFee): base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
    }

}

