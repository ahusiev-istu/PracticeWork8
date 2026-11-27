using PracticeWork8;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Text;

internal static class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("uk-UA");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("uk-UA");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Оберіть завдання:");
            Console.WriteLine("1 - Завдання 1");
            Console.WriteLine("2 - Завдання 2");
            Console.WriteLine("3 - Завдання 3");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    RunTask1();
                    break;

                case "2":
                    RunTask2();
                    break;

                case "3":
                    RunTask3();
                    break;

                case "0":
                    Console.WriteLine("Програму завершено.");
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    static void RunTask1()
    {
        BoxOffice boxOffice = new BoxOffice();

        boxOffice.Sell(new ConcertTicket("Іван", "VIP", 1000, true));
        boxOffice.Sell(new ConcertTicket("Олена", "Партер", 800, false));
        boxOffice.Sell(new ConcertTicket("Петро", "Фан-зона", 500, true));
        boxOffice.Sell(new ConcertTicket("Марія", "VIP", 1200, false));

        Console.WriteLine($"Кількість квитків: {boxOffice.Count}");

        Console.WriteLine("\nVIP-квитки:");

        foreach (ConcertTicket ticket in boxOffice.Filter(BoxOffice.IsVip))
        {
            Console.WriteLine(ticket);
        }

        Console.WriteLine("\nСтудентські квитки:");

        foreach (ConcertTicket ticket in boxOffice.Filter(BoxOffice.IsStudent))
        {
            Console.WriteLine(ticket);
        }

        TicketPrice normalPrice = BoxOffice.PriceFor(false);

        Console.WriteLine("\nЦіни при звичайному продажу:");

        for (int i = 0; i < boxOffice.Count; i++)
        {
            ConcertTicket ticket = boxOffice[i];

            Console.WriteLine(
                $"{ticket.Name}: {normalPrice(ticket)} грн");
        }

        TicketPrice earlyPrice = BoxOffice.PriceFor(true);

        Console.WriteLine("\nЦіни при ранньому продажу:");

        for (int i = 0; i < boxOffice.Count; i++)
        {
            ConcertTicket ticket = boxOffice[i];

            Console.WriteLine(
                $"{ticket.Name}: {earlyPrice(ticket)} грн");
        }
    }

    static void RunTask2()
    {
        BoxOffice boxOffice = new BoxOffice();
        SalesTotal salesTotal = new SalesTotal();

        boxOffice.Sold += TicketHandlers.SendETicket;
        boxOffice.Sold += salesTotal.AddTicket;
        boxOffice.Sold += TicketHandlers.NotifyOrganizers;

        Console.WriteLine("Кількість обробників до видалення: " + boxOffice.Sold.GetInvocationList().Length);

        boxOffice.Sell(new ConcertTicket(
            "Іван", "VIP", 2000m, false));

        boxOffice.Sell(new ConcertTicket(
            "Олена", "Standard", 1000m, true));

        boxOffice.Sold -= TicketHandlers.SendETicket;

        Console.WriteLine("\nКількість обробників після видалення: " + boxOffice.Sold.GetInvocationList().Length);

        boxOffice.Sell(new ConcertTicket(
            "Андрій", "VIP", 3000m, false));

        boxOffice.Sell(new ConcertTicket(
            "Марія", "Standard", 1500m, true));

        Console.WriteLine("\nЗагальна сума продажів: " +
            salesTotal.Total + " грн");

        boxOffice.Sort(TicketHandlers.CompareByPrice);

        for (int i = 0; i < boxOffice.Count; i++)
        {
            Console.WriteLine(boxOffice[i]);
        }
    }

    static void RunTask3()
    {
        BoxOffice boxOffice = new BoxOffice();

        boxOffice.Sell(new ConcertTicket("Іван", "VIP", 2000m, false));
        boxOffice.Sell(new ConcertTicket("Олена", "Партер", 800m, true));
        boxOffice.Sell(new ConcertTicket("Петро", "Фан-зона", 500m, true));
        boxOffice.Sell(new ConcertTicket("Марія", "VIP", 1200m, false));
        boxOffice.Sell(new ConcertTicket("Андрій", "Фан-зона", 600m, false));
        boxOffice.Sell(new ConcertTicket("Катерина", "Партер", 900m, true));

        TicketFilter cheaperThan1000 = BoxOffice.CheaperThan(1000m);

        Console.WriteLine("\nКвитки дешевші за 1000 грн:");

        foreach (ConcertTicket ticket in boxOffice.Filter(cheaperThan1000))
        {
            Console.WriteLine(ticket);
        }

        TicketFilter cheaperThan1500 = BoxOffice.CheaperThan(1500m);

        Console.WriteLine("\nКвитки дешевші за 1500 грн:");

        foreach (ConcertTicket ticket in boxOffice.Filter(cheaperThan1500))
        {
            Console.WriteLine(ticket);
        }

        Console.WriteLine("\nКвитки у фан-зону:");

        foreach (ConcertTicket ticket in boxOffice.Filter(
            ticket => ticket.Sector == "Фан-зона"))
        {
            Console.WriteLine(ticket);
        }

        int studentCount = 0;

        boxOffice.Sold += ticket =>
        {
            if (ticket.IsStudent)
            {
                studentCount++;
            }
        };

        boxOffice.Sell(new ConcertTicket("Дмитро", "Партер", 700m, true));
        boxOffice.Sell(new ConcertTicket("Софія", "VIP", 1800m, false));

        Console.WriteLine("\nКількість проданих студентських квитків: " + studentCount);

        boxOffice.Sort((a, b) => a.Name.CompareTo(b.Name));

        Console.WriteLine("\nКвитки, упорядковані за ім'ям покупця:");

        for (int i = 0; i < boxOffice.Count; i++)
        {
            Console.WriteLine(boxOffice[i]);
        }
    }
}
