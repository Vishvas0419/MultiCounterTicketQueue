using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiCounterTicketQueue.Models
{
    public class Customer
    {
        public int TicketNumber { get; set; }
        public string CustomerName { get; set; }
        public int ArrivalSequence { get; set; }
        public string CustomerType { get; set; } //vip,senior, normal
        public int ServiceTime { get; set; } //service time in minutes
        public string Status { get; set; } // Waiting, Served or Cancelled.
        public int AssignedCounter { get; set; } // stores the counter number (1, 2 or 3). Zero means not yet assigned.

        public Customer(
            int ticketNumber,
            string customerName,
            int arrivalSequence,
            string customerType,
            int serviceTime)
        {
            TicketNumber = ticketNumber;
            CustomerName = customerName;
            ArrivalSequence = arrivalSequence;
            CustomerType = customerType;
            ServiceTime = serviceTime;
            Status = "Waiting";
            AssignedCounter = 0;
        }
    }
}
