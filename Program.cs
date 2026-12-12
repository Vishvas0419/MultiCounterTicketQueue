
using System;
using System.Collections.Generic;
using MultiCounterTicketQueue.Models;
using MultiCounterTicketQueue.Services;

namespace MultiCounterTicketQueue
{
    class Program
    {
        static void Main(string[] args)
        {
            TicketQueueService service = new TicketQueueService();

            string? input;

            while ((input = Console.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                input = input.Trim();

                // ADD uses comma-separated values.
                if (input.StartsWith("ADD ", StringComparison.OrdinalIgnoreCase))
                {
                    string[] parts = input.Split(
                        ',',
                        StringSplitOptions.TrimEntries
                    );

                    string[] firstPart = parts[0].Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries
                    );

                    if (parts.Length != 5 || firstPart.Length != 2)
                    {
                        Console.WriteLine("Rejected 0");
                        continue;
                    }

                    if (!int.TryParse(firstPart[1], out int ticketNumber) ||
                        !int.TryParse(parts[2], out int arrivalSequence) ||
                        !int.TryParse(parts[4], out int serviceTime))
                    {
                        Console.WriteLine("Rejected 0");
                        continue;
                    }

                    string customerName = parts[1];
                    string customerType = parts[3];

                    if (string.IsNullOrWhiteSpace(customerName) ||
                        arrivalSequence <= 0 ||
                        serviceTime <= 0)
                    {
                        Console.WriteLine($"Rejected {ticketNumber}");
                        continue;
                    }

                    Customer customer = new Customer(
                        ticketNumber,
                        customerName,
                        arrivalSequence,
                        customerType,
                        serviceTime
                    );

                    if (service.AddCustomer(customer))
                    {
                        Console.WriteLine($"Added {ticketNumber}");
                    }
                    else
                    {
                        Console.WriteLine($"Rejected {ticketNumber}");
                    }

                    continue;
                }

                // Other commands use space-separated values.
                string[] commandParts = input.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries
                );

                string command = commandParts[0].ToUpperInvariant();

                switch (command)
                {
                    case "SERVE_NEXT":

                        if (commandParts.Length != 1)
                        {
                            break;
                        }

                        Customer? servedCustomer = service.ServeNext();

                        if (servedCustomer == null)
                        {
                            Console.WriteLine(
                                "No waiting customers available."
                            );
                        }
                        else
                        {
                            Console.WriteLine(
                                $"Served {servedCustomer.TicketNumber} " +
                                $"{servedCustomer.CustomerName} " +
                                $"{servedCustomer.CustomerType}"
                            );
                        }

                        break;

                    case "CANCEL":

                        if (commandParts.Length != 2 ||
                            !int.TryParse(commandParts[1], out int cancelTicket))
                        {
                            break;
                        }

                        if (service.CancelTicket(cancelTicket))
                        {
                            Console.WriteLine(
                                $"Ticket {cancelTicket} cancelled successfully."
                            );
                        }
                        else
                        {
                            Console.WriteLine(
                                $"Ticket {cancelTicket} could not be cancelled."
                            );
                        }

                        break;

                    case "FIND":

                        if (commandParts.Length != 2 ||
                            !int.TryParse(commandParts[1], out int findTicket))
                        {
                            break;
                        }

                        Customer? foundCustomer =
                            service.FindTicket(findTicket);

                        if (foundCustomer == null)
                        {
                            Console.WriteLine(
                                $"Ticket {findTicket} not found."
                            );
                        }
                        else
                        {
                            Console.WriteLine(
                                $"Found {foundCustomer.TicketNumber} " +
                                $"{foundCustomer.CustomerName} " +
                                $"{foundCustomer.CustomerType} " +
                                $"{foundCustomer.Status}"
                            );
                        }

                        break;

                    case "DISPLAY":

                        if (commandParts.Length != 1)
                        {
                            break;
                        }

                        List<Customer> waitingCustomers =
                            service.GetWaitingCustomers();

                        if (waitingCustomers.Count == 0)
                        {
                            Console.WriteLine(
                                "No waiting customers available."
                            );
                        }
                        else
                        {
                            Console.WriteLine("CUSTOMER WAITING LIST");

                            foreach (Customer customer in waitingCustomers)
                            {
                                Console.WriteLine(
                                    $"{customer.TicketNumber} " +
                                    $"{customer.CustomerName} " +
                                    $"{customer.CustomerType}"
                                );
                            }
                        }

                        break;
                }
            }
        }
    }
}
