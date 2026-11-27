using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeWork8
{
    internal class SalesTotal
    {
        public decimal Total { get; private set; }

        public void AddTicket(ConcertTicket ticket)
        {
            Total += ticket.BasePrice;

            Console.WriteLine(
                $"SalesTotal: додано квиток на суму {ticket.BasePrice} грн");
        }
    }
}
