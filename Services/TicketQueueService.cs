using MultiCounterTicketQueue.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiCounterTicketQueue.Services
{
    internal class TicketQueueService
    {
        //stores every customer according to their arrival order
        private Queue<Customer> vipQueue = new Queue<Customer>();

        private Queue<Customer> seniorQueue = new Queue<Customer>();
        private Queue<Customer> normalQueue = new Queue<Customer>();

        //for customer lookup in O(1)
        private Dictionary<int, Customer> customers = new Dictionary<int, Customer>();

        private int consecutiveHigherPriorityServices = 0;
        private int nextCounter = 1; //Tracks which counter receives the next customer.



        public bool AddCustomer(Customer customer)
        {
            // Check duplicate ticket number
            if (customers.ContainsKey(customer.TicketNumber))
            {
                return false;
            }

            // Validate and add customer according to type
            if (customer.CustomerType.Equals(
                "VIP", StringComparison.OrdinalIgnoreCase))
            {
                customer.CustomerType = "VIP";
                vipQueue.Enqueue(customer);
            }
            else if (customer.CustomerType.Equals(
                "Senior", StringComparison.OrdinalIgnoreCase))
            {
                customer.CustomerType = "Senior";
                seniorQueue.Enqueue(customer);
            }
            else if (customer.CustomerType.Equals(
                "Normal", StringComparison.OrdinalIgnoreCase))
            {
                customer.CustomerType = "Normal";
                normalQueue.Enqueue(customer);
            }
            else
            {
                return false;
            }

            // Add customer to dictionary
            customer.Status = "Waiting";
            customers.Add(customer.TicketNumber, customer);

            return true;
        }

        private bool HasWaitingNormalCustomer()
        {
            return normalQueue.Any(
                customer => customer.Status == "Waiting");
        }

        //beforing serving remove cancelled customers
        private void RemoveCancelledCustomers()
        {
            while (vipQueue.Count > 0 &&
                   vipQueue.Peek().Status == "Cancelled")
            {
                vipQueue.Dequeue();
            }

            while (seniorQueue.Count > 0 &&
                   seniorQueue.Peek().Status == "Cancelled")
            {
                seniorQueue.Dequeue();
            }

            while (normalQueue.Count > 0 &&
                   normalQueue.Peek().Status == "Cancelled")
            {
                normalQueue.Dequeue();
            }
        }

        //actual serve method
        public Customer? ServeNext()
        {
            RemoveCancelledCustomers();

            // Step 2: Reset fairness if no Normal customer waits
            if (!HasWaitingNormalCustomer())
            {
                consecutiveHigherPriorityServices = 0;
            }

            Customer? customer = null;

            // Step 3: Apply fairness rule if vips=5 have reached, serve normal customer
            if (consecutiveHigherPriorityServices >= 5 &&
                HasWaitingNormalCustomer())
            {
                customer = normalQueue.Dequeue();
            }
            // otherwise follow priority order : vip>senior>normal
            else if (vipQueue.Count > 0)
            {
                customer = vipQueue.Dequeue();
            }
            else if (seniorQueue.Count > 0)
            {
                customer = seniorQueue.Dequeue();
            }
            else if (normalQueue.Count > 0)
            {
                customer = normalQueue.Dequeue();
            }

            if (customer == null)
            {
                return null;
            }

            // Step 6: Update customer status
            customer.Status = "Served";

            // Step 7: Assign counter
            customer.AssignedCounter = nextCounter;

            nextCounter++;

            if (nextCounter > 3)
            {
                nextCounter = 1;
            }

            // Step 8: Update fairness counter
            if (customer.CustomerType == "Normal")
            {
                consecutiveHigherPriorityServices = 0;
            }
            else if (HasWaitingNormalCustomer())
            {
                consecutiveHigherPriorityServices++;
            }
            else
            {
                consecutiveHigherPriorityServices = 0;
            }

            return customer;
        }
        public bool CancelTicket(int ticketNumber)
        {
            if (!customers.ContainsKey(ticketNumber))
            {
                return false;
            }

            Customer customer = customers[ticketNumber];

            if (customer.Status != "Waiting")
            {
                return false;
            }

            customer.Status = "Cancelled";

            if (!HasWaitingNormalCustomer())
            {
                consecutiveHigherPriorityServices = 0;
            }

            return true;
        }

        public Customer? FindTicket(int ticketNumber)
        {
            customers.TryGetValue(ticketNumber, out Customer? customer);
            return customer;
        }
        public List<Customer> GetWaitingCustomers()
        {
            RemoveCancelledCustomers();

            List<Customer> waiting = new List<Customer>();

            // Fairness rule changes the next service order
            //means the normal queue will be processed first if vip customer have processd >= 5
            if (consecutiveHigherPriorityServices >= 5 &&
                HasWaitingNormalCustomer())
            {
                waiting.AddRange(normalQueue);
                waiting.AddRange(vipQueue);
                waiting.AddRange(seniorQueue);
            }
            else
            {
                waiting.AddRange(vipQueue);
                waiting.AddRange(seniorQueue);
                waiting.AddRange(normalQueue);
            }

            return waiting
                .Where(customer => customer.Status == "Waiting")
                .ToList();
        }


    }
}
