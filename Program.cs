using System;

namespace MovieTicketBookingSystem
{
    enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }

    struct Seat
    {
        public char Row;
        public int Number;

        public Seat(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}{Number}";
        }
    }

    class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public Seat Seat;
        private double Price;

        public Ticket(string movieName, TicketType type, Seat seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public Ticket(string movieName)
            : this(movieName, TicketType.Standard, new Seat('A', 1), 50)
        {
        }

        public double CalcTotal(double taxPercent)
        {
            return Price + (Price * taxPercent / 100.0);
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }

        public void PrintTicket()
        {
            Console.WriteLine("Movie     : " + MovieName);
            Console.WriteLine("Type      : " + Type);
            Console.WriteLine("Seat      : " + Seat);
            Console.WriteLine("Price     : " + Price.ToString("F2"));
        }

        public double GetPrice()
        {
            return Price;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("Enter Movie Name: ");
            string movieName = Console.ReadLine();

            Console.Write("Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): ");
            int typeInput = int.Parse(Console.ReadLine());
            TicketType ticketType = (TicketType)typeInput;

            Console.Write("Enter Seat Row (A, B, C...): ");
            char row = char.Parse(Console.ReadLine().ToUpper());

            Console.Write("Enter Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter Discount Amount: ");
            double discountAmount = double.Parse(Console.ReadLine());

            Seat seat = new Seat(row, number);
            Ticket ticket = new Ticket(movieName, ticketType, seat, price);

            double taxPercent = 14; 
            double totalBeforeDiscount = ticket.CalcTotal(taxPercent);

            Console.WriteLine("\n===== Ticket Info =====");
            ticket.PrintTicket();
            Console.WriteLine("Total (" + taxPercent + "% tax) : " + totalBeforeDiscount.ToString("F2"));

            Console.WriteLine("\n===== After Discount =====");
            Console.WriteLine("Discount Before : " + discountAmount.ToString("F2"));
            ticket.ApplyDiscount(ref discountAmount);
            Console.WriteLine("Discount After  : " + discountAmount.ToString("F2"));
            ticket.PrintTicket();
            double totalAfterDiscount = ticket.CalcTotal(taxPercent);
            Console.WriteLine("Total (" + taxPercent + "% tax) : " + totalAfterDiscount.ToString("F2"));
        }
    }
}