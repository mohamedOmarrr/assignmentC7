namespace Assignment6;

public struct SeatLocation
{
    public char Row { get; set; }
    public int Number { get; set; }
    
    public SeatLocation(char row, int number)
    {
        Row = row;
        Number = number;
    }
}

public class Ticket
{
    private string _movieName;
    private double _price;
    private static int _ticketCounter = 0;
    
    public int TicketId { get; }

    public string MovieName
    {
        get => _movieName;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _movieName = value;
        }
    }
    
    public TicketType Type { get; set; }

    public SeatLocation Seat { get; set; }

    public double Price
    {
        get => _price;
        set
        {
            if (value > 0)
                _price = value;
        }
    }

    public double PriceAfterTax
    {
        get => Price * 1.14;
    }

    public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
    {
        _ticketCounter++;
        TicketId = _ticketCounter;

        MovieName = _movieName;
        Type = type;
        Seat = seat;
        Price = price;
    }

    public static int GetTotalTicketsSold()
    {
        return _ticketCounter;
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | {Type} | Seat: {Seat} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
    }
}