//Part1
//Q1
//(a) Public Fields (Owner and Balance)
// The fields are declared as public, which allows external code to modify them directly without any control or validation.
//     For example:
// Copy code
//
// account.Balance = -1000;
// This breaks the principle of data hiding and allows invalid states.
//     No Validation in Withdraw Method
//     The Withdraw method does not check


//(b)
// Make the fields private.
// 2️⃣ Use public properties to provide controlled access.
// 3️⃣ Add validation logic inside methods like Withdraw.
//
// private string owner;
// private double balance;
//
// public void Withdraw(double amount)
// {
//     if (amount <= 0)
//         throw new ArgumentException("Withdraw amount must be greater than zero.");
//
//     if (amount > balance)
//         throw new InvalidOperationException("Insufficient balance.");
//
//     balance -= amount;
// }

//(c)
// It breaks encapsulation because internal data becomes directly accessible.
// 2️⃣ It allows invalid or inconsistent object states.
// 3️⃣ It removes control over how data is modified.
// 4️⃣ It makes future changes harder (e.g., adding validation, logging, or business rules).


//Part1
//Q2
// A field is a variable declared inside a class to store data directly.
// It usually represents the internal state of an object.
// It is typically marked as private.
// It does not contain logic by itself.
//
// property is a member that provides controlled access to a field.
// It uses get and/or set.
// It can contain validation or logic.
// It supports encapsulation.
    
    //ex property has logic
// private double balance;
//
// public double Balance
// {
//     get { return balance; }
//     set
//     {
//         if (value < 0)
//             throw new ArgumentException("Balance cannot be negative.");
//
//         balance = value;
//     }
// }



// read-only property has only a get and no set.
//
// public class Rectangle
// {
//     public double Width { get; set; }
//     public double Height { get; set; }
//
//     public double Area
//     {
//         get { return Width * Height; }
//     }
// }


//Part1
//Q3
    // this[int index] is called an Indexer.
    //     🔹 Purpose:
    // An indexer allows an object to be accessed like an array.
    //     It will throw:
    // IndexOutOfRangeException
    //     Because index 10 does not exist in the array.
    // public string this[int index]
    // {
    //     get
    //     {
    //         if (index < 0 || index >= names.Length)
    //             throw new IndexOutOfRangeException("Invalid index.");
    //
    //         return names[index];
    //     }
    //     set
    //     {
    //         if (index < 0 || index >= names.Length)
    //             throw new IndexOutOfRangeException("Invalid index.");
    //
    //         names[index] = value;
    //     }
    // }
    //
    //
    // A class can have multiple indexers as long as their parameters are different.
    //
    //
    // public class StudentRegister
    // {
    //     private Dictionary<int, string> studentsById = new Dictionary<int, string>();
    //     private Dictionary<string, int> studentsByName = new Dictionary<string, int>();
    //
    //     public string this[int id]
    //     {
    //         get { return studentsById[id]; }
    //         set { studentsById[id] = value; }
    //     }
    //
    //     public int this[string name]
    //     {
    //         get { return studentsByName[name]; }
    //         set { studentsByName[name] = value; }
    //     }
    // }



//Part1
//Q4
//(a)
// The static keyword means that TotalOrders belongs to the class itself,
// not to individual instances of the class.
//     
// Only one copy of TotalOrders exists in memory.
// It is shared among all instances of the Order class.

//(b)
    // No, a static method cannot access the Item field directly.
    //     This is because:
    // A static method belongs to the class itself.
    // It does not operate on a specific instance.
    //
    //     To access Item, the static method must receive an Order object as a parameter, for example:
    // Csharp
    //     Copy code
    // public static void PrintItem(Order order)
    // {
    //     Console.WriteLine(order.Item);
    // }


// Part02

using System;
using Assignment6;


Cinema cinema = new Cinema();

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"\nEnter data for Ticket {i + 1}");

    Console.Write("Movie Name: ");
    string name = Console.ReadLine();

    Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
    TicketType type = (TicketType)int.Parse(Console.ReadLine());

    Console.Write("Seat Row: (A:Z)");
    char row = char.Parse(Console.ReadLine());

    Console.Write("Seat Number: ");
    int number = int.Parse(Console.ReadLine());

    Console.Write("Price: ");
    double price = double.Parse(Console.ReadLine());

    Ticket ticket = new Ticket(name, type, new SeatLocation(row, number), price);

    cinema.AddTicket(ticket);
}

Console.WriteLine("\n--- All Tickets ---");

for (int i = 0; i < 3; i++)
{
    Console.WriteLine(cinema[i]);
}

Console.Write("\nEnter movie name to search: ");
string searchName = Console.ReadLine();

Ticket found = cinema.GetMovieByName(searchName);

if (found != null)
    Console.WriteLine("Found: " + found);
else
    Console.WriteLine("Movie not found.");

Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");

Console.WriteLine("\nBooking References:");
Console.WriteLine(BookingHelper.GenerateBookingReference());
Console.WriteLine(BookingHelper.GenerateBookingReference());

double discountTotal = BookingHelper.CalcGroupDiscount(5, 80);
Console.WriteLine($"\nGroup Discount for 5 tickets at 80 EGP each: {discountTotal} EGP");
