using System;

////////////////////////////////////////////////////////////
//////////////////////// PART 01 ///////////////////////////
////////////////////////////////////////////////////////////

public class BankAccount
{
    public string Owner;
    public double Balance;

    public void Withdraw(double amount)
    {
        Balance -= amount;
    }
}

public class StudentRegister
{
    private string[] names = new string[5];

    public string this[int index]
    {
        get { return names[index]; }
        set { names[index] = value; }
    }
}

public class Order
{
    public static int TotalOrders = 0;
    public string Item;

    public Order(string item)
    {
        Item = item;
        TotalOrders++;
    }
}

////////////////////////////////////////////////////////////
//////////////////////// PART 02 ///////////////////////////
////////////////////////////////////////////////////////////

public enum TicketType
{
    Standard,
    VIP,
    IMAX
}

public struct SeatLocation
{
    public char Row { get; set; }
    public int Number { get; set; }

    public SeatLocation(char row, int number)
    {
        Row = row;
        Number = number;
    }

    public override string ToString()
    {
        return $"{Row}-{Number}";
    }
}

public class Ticket
{
    private string movieName;
    private double price;
    private static int ticketCounter = 0;

    public int TicketId { get; }

    public string MovieName
    {
        get { return movieName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                movieName = value;
        }
    }

    public TicketType Type { get; set; }

    public SeatLocation Seat { get; set; }

    public double Price
    {
        get { return price; }
        set
        {
            if (value > 0)
                price = value;
        }
    }

    public double PriceAfterTax
    {
        get { return price * 1.14; }
    }

    public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
    {
        TicketId = ++ticketCounter;
        MovieName = movieName;
        Type = type;
        Seat = seat;
        Price = price;
    }

    public static int GetTotalTicketsSold()
    {
        return ticketCounter;
    }
}

public class Cinema
{
    private Ticket[] tickets = new Ticket[20];

    public Ticket this[int index]
    {
        get
        {
            if (index >= 0 && index < tickets.Length)
                return tickets[index];
            return null;
        }
        set
        {
            if (index >= 0 && index < tickets.Length)
                tickets[index] = value;
        }
    }

    public bool AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                return true;
            }
        }
        return false;
    }

    public Ticket GetMovie(string movieName)
    {
        foreach (var t in tickets)
        {
            if (t != null && t.MovieName == movieName)
                return t;
        }
        return null;
    }
}

public static class BookingHelper
{
    private static int counter = 0;

    public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
    {
        double total = numberOfTickets * pricePerTicket;
        if (numberOfTickets >= 5)
            return total * 0.9;
        return total;
    }

    public static string GenerateBookingReference()
    {
        counter++;
        return "BK-" + counter;
    }
}

////////////////////////////////////////////////////////////
//////////////////////////// MAIN //////////////////////////
////////////////////////////////////////////////////////////

class Program
{
    static void Main()
    {
        RunPart01();
        Console.WriteLine("\n========================================\n");
        RunPart02();
    }

    static void RunPart01()
    {
        Console.WriteLine("PART 01 ANSWERS");
        Console.WriteLine("Q1: Problems → Public fields break encapsulation, no validation, negative balance allowed.");
        Console.WriteLine("Fix → Make fields private, use properties with validation.");
        Console.WriteLine("Public fields are bad practice because they break data hiding.");

        Console.WriteLine("\nQ2: Field stores data. Property controls access and can contain logic.");
        Console.WriteLine("Example: Read-only property can return calculated value.");

        Console.WriteLine("\nQ3: this[int index] is an Indexer.");
        Console.WriteLine("register[10] causes IndexOutOfRangeException.");
        Console.WriteLine("Make safer using bounds checking.");
        Console.WriteLine("Yes, multiple indexers are allowed (e.g., int and string).");

        Console.WriteLine("\nQ4: static means shared across all objects.");
        Console.WriteLine("Static method cannot access instance field directly.");
    }

    static void RunPart02()
    {
        Console.WriteLine("Ticket Booking");
        Cinema cinema = new Cinema();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nEnter data for Ticket {i + 1}:");

            Console.Write("Movie Name: ");
            string name = Console.ReadLine();

            Console.Write("Ticket Type (0-Standard, 1=VIP, 2=IMAX): ");
            int typeInput;
            if (!int.TryParse(Console.ReadLine(), out typeInput))
                typeInput = 0;

            TicketType type = (TicketType)typeInput;

            Console.Write("Seat Row (A-Z): ");
            char row = char.Parse(Console.ReadLine());

            Console.Write("Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            Ticket t = new Ticket(name, type, new SeatLocation(row, number), price);
            cinema.AddTicket(t);
        }

        Console.WriteLine("\nAll Tickets");
        for (int i = 0; i < 3; i++)
        {
            var t = cinema[i];
            if (t != null)
            {
                Console.WriteLine($"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat: {t.Seat} | Price: {t.Price} EGP | After Tax: {t.PriceAfterTax} EGP");
            }
        }

        Console.Write("\nEnter movie name to search: ");
        string search = Console.ReadLine();
        var found = cinema.GetMovie(search);

        if (found != null)
            Console.WriteLine($"Found: Ticket #{found.TicketId} | {found.MovieName} | {found.Type} | Seat: {found.Seat} | Price: {found.Price} EGP");
        else
            Console.WriteLine("Movie not found");

        Console.WriteLine("\nStatistics");
        Console.WriteLine("Total Tickets Sold: " + Ticket.GetTotalTicketsSold());

        Console.WriteLine("\nBooking");
        Console.WriteLine("Reference 1: " + BookingHelper.GenerateBookingReference());
        Console.WriteLine("Reference 2: " + BookingHelper.GenerateBookingReference());

        double group = BookingHelper.CalcGroupDiscount(5, 80);
        Console.WriteLine($"Group Discount (5 tickets x 80 EGP): {group} EGP (10% off applied)");
    }
}
