using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeWork8
{
    internal class TicketHandlers
    {
        public static void SendETicket(ConcertTicket ticket)
        {
            Console.WriteLine(
                $"E-ticket: електронний квиток для {ticket.Name} надіслано на пошту.");
        }

        public static void NotifyOrganizers(ConcertTicket ticket)
        {
            if (ticket.Sector == "VIP")
            {
                Console.WriteLine(
                    $"Organizers: продано VIP-квиток для {ticket.Name}!");
            }
        }

        public static int CompareByPrice(ConcertTicket a, ConcertTicket b)
        {
            return a.BasePrice.CompareTo(b.BasePrice);
        }
    }
}
