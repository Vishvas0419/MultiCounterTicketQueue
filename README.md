# Multi-Counter Ticket Queue

## 1. Project Overview

This project is an in-memory C# console application for managing
customer requests at a service centre with three service counters.

The application reads one command per line from standard input,
processes the request, and writes the result to standard output. It
supports adding customers, serving the next customer, cancelling a
waiting ticket, displaying the waiting list, and finding a ticket by
number.

No database or third-party package is required.

## 2. Requirements

Each customer record contains:

-   Ticket number (unique)
-   Customer name
-   Arrival sequence number
-   Customer type: `VIP`, `Senior`, or `Normal` (case-insensitive)
-   Estimated service time in minutes
-   Status: `Waiting`, `Served`, or `Cancelled`
-   Assigned counter number

The application must handle up to 100 customer requests.

## 3. Project Structure

``` text
MultiCounterTicketQueue/
├── Models/
│   └── Customer.cs
├── Services/
│   └── TicketQueueService.cs
├── Program.cs
└── README.md
```

### Responsibilities

-   **Customer.cs:** Defines the customer data and initial status.
-   **TicketQueueService.cs:** Contains the queue operations and
    business rules.
-   **Program.cs:** Reads commands, parses input, calls the service
    methods, and prints the required output.
-   **README.md:** Documents the design, business rules, and
    implementation decisions.

## 4. Supported Commands

Commands are entered one per line.

### Add a customer

``` text
ADD <ticket>, <name>, <arrival>, <VIP|Senior|Normal>, <minutes>
```

Example:

``` text
ADD 101, Rahul Sharma, 1, VIP, 10
```

The application accepts the customer if the ticket number is unique, the
customer type is valid, and the supplied details pass validation.

### Display the waiting list

``` text
DISPLAY
```

Displays waiting customers in their current service order.

### Find a ticket

``` text
FIND <ticket>
```

Example:

``` text
FIND 101
```

Displays the customer's details and current status.

### Cancel a waiting ticket

``` text
CANCEL <ticket>
```

Example:

``` text
CANCEL 101
```

Only a customer whose status is `Waiting` can be cancelled.

### Serve the next customer

``` text
SERVE_NEXT
```

Selects the next eligible customer according to priority, arrival order,
and the fairness rule.

## 5. Queue Ordering and Priority

Customers are served according to the following priority:

1.  VIP
2.  Senior
3.  Normal

Customers with the same priority are served in ascending
arrival-sequence order (FIFO). Ticket number is not used to decide
service order.

The expected queue-based design uses three separate queues:

-   `Queue<Customer>` for VIP customers
-   `Queue<Customer>` for Senior customers
-   `Queue<Customer>` for Normal customers

The service operation checks the queues in priority order, subject to
the fairness rule.

**Arrival-order requirement:** A FIFO queue preserves the order in which
items are enqueued. Therefore, customers must be enqueued in
arrival-sequence order. If ADD commands are not guaranteed to arrive in
that order, the implementation must insert or reorder customers by
`ArrivalSequence` before serving or displaying them. Ticket number must
never be used as a substitute for arrival sequence.

## 6. Ticket Lookup

A dictionary is used to find customers by ticket number:

``` csharp
Dictionary<int, Customer>
```

The ticket number is the dictionary key and the customer object is the
value.

This provides **O(1) average-time lookup** for FIND and makes it
possible to retain a customer's record after they have been served or
cancelled.

The dictionary should retain all accepted customer records so that FIND
can report `Waiting`, `Served`, or `Cancelled`.

## 7. Cancellation and Its Time Complexity

A standard `Queue<T>` supports efficient insertion at the rear and
removal from the front. It does not provide direct removal of an
arbitrary item from the middle.

To cancel a waiting ticket, the service can:

1.  Find the customer using the dictionary.
2.  Check that the customer's status is `Waiting`.
3.  Change the status to `Cancelled`.
4.  Skip cancelled entries when they reach the front of a queue and when
    building the displayed waiting list.

This is commonly called **lazy cancellation**. It avoids rebuilding a
queue for every cancellation and preserves the customer record for FIND.

A dictionary lookup is O(1) on average, but arbitrary removal from a
standard queue is not O(1). If physical removal is required, the queue
must be traversed and rebuilt, which takes O(n) time in the worst case.

## 8. Fairness Rule

The fairness rule prevents Normal customers from waiting indefinitely
while VIP or Senior customers continue to arrive.

Maintain a counter for consecutive higher-priority services:

-   Increase the counter whenever a VIP or Senior customer is served
    while at least one Normal customer is waiting.
-   Reset the counter when a Normal customer is served.
-   Reset the counter when no Normal customer is waiting.
-   When the counter reaches five, the oldest waiting Normal customer
    must be selected for the next service.
-   After that Normal customer is served, normal priority selection
    resumes.

The fairness counter must be updated based on the customers still
waiting at the time of service.

## 9. Three-Counter and Service-Time Simulation

The application has three counters and must simulate their assignment
and service time in memory. It must not use `Thread.Sleep`, real-time
delays, or timers.

A suitable deterministic simulation stores an availability time for each
counter. When a customer is assigned:

1.  Select an available counter according to the chosen scheduling rule.
2.  Determine the simulated service start time.
3.  Calculate the completion time using the customer's estimated service
    duration.
4.  Update that counter's next available time.
5.  Record the assigned counter on the customer.

For example:

``` text
Completion time = Service start time + Service time
```

The implementation should document how simulated time advances when all
three counters are busy. Counter assignment and service-time simulation
should be implemented in `TicketQueueService`, not in the console
input/output layer.

**Implementation check before submission:** Confirm that
`TicketQueueService.cs` actually tracks counter availability and uses
`ServiceTime` to calculate simulated completion times. Merely assigning
counter numbers in round-robin order while storing but not using
`ServiceTime` does not fully implement this requirement.

## 10. Empty-Queue and Error Handling

The application must handle operations safely when no customers are
waiting.

-   `SERVE_NEXT` prints `No waiting customers available.` when there is
    nobody to serve.
-   `DISPLAY` prints `No waiting customers available.` when the waiting
    list is empty.
-   `FIND` prints the not-found message when the ticket does not exist.
-   `CANCEL` prints the could-not-be-cancelled message when the ticket
    does not exist or is not waiting.
-   Invalid numeric input should be checked with `int.TryParse` rather
    than relying on `int.Parse` and allowing an exception to terminate
    the application.

## 11. Demonstration

The application can be demonstrated manually using the assessment's
public scenarios:

1.  Add a mixture of VIP, Senior, and Normal customers, then display and
    serve them to demonstrate priority ordering.
2.  Add multiple VIP customers, cancel a waiting ticket in the middle of
    the queue, and find that ticket to demonstrate FIFO and cancelled
    status.
3.  Add seven VIP customers and two Normal customers, then serve nine
    times to demonstrate that a Normal customer is selected after five
    consecutive higher-priority services.
4.  Run `SERVE_NEXT`, `CANCEL`, `FIND`, and `DISPLAY` before adding any
    customers to demonstrate safe empty-queue handling.

Compare the console output with the expected output supplied in the
assessment instructions.

## 12. Complexity Summary

Let `n` be the number of customers in the relevant queue or collection.

  -------------------------------------------------------------------------
  Operation                      Expected complexity Explanation
  --------------------- ---------------------------- ----------------------
  Dictionary ticket                     O(1) average Direct lookup by
  lookup                                             ticket number

  Queue enqueue                                 O(1) Add to the rear of a
                                                     queue

  Queue dequeue                                 O(1) Remove from the front

  Arbitrary queue         O(n) if physically removed Requires
  cancellation                                       traversal/rebuilding

  Lazy cancellation        O(1) average after lookup Update the customer's
  status update                                      status

  Display waiting                               O(n) Visit waiting entries
  customers                                          to produce the ordered
                                                     list
  -------------------------------------------------------------------------

## 13. Build and Submission

Requirements:

-   Keep all application data in memory.
-   Do not use third-party packages.
-   Include the source code and this README.
-   Demonstrate the required scenarios manually.
-   Build and run the application before submission.
-   Remove generated `bin` and `obj` folders before creating the
    submission archive.
-   Submit the required archive in the format and size limit specified
    by the assessment.
