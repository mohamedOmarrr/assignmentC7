namespace Assignment6;

public class BookingHelper
{

    private static int _referenceCounter = 0;

    public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
    {
        double total = numberOfTickets * pricePerTicket;

        if (numberOfTickets >= 5)
            return total * 0.9;

        return total;
    }

    public static string GenerateBookingReference()
    {
        _referenceCounter++;
        return $"BK-{_referenceCounter}";
    }

}