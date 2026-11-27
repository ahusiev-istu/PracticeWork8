using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace PracticeWork8
{
    delegate bool TicketFilter(ConcertTicket ticket);
    delegate decimal TicketPrice(ConcertTicket ticket);
    internal class BoxOffice
    {
        private readonly List<ConcertTicket> tickets = [];
        public int Count => tickets.Count;
        public ConcertTicket this[int index] => tickets[index];
        public Action<ConcertTicket>? Sold { get; set; }
        public void Sell(ConcertTicket ticket) { 
            tickets.Add(ticket);
            Sold?.Invoke(ticket);
        }
        public List<ConcertTicket> Filter(TicketFilter filter)
        {
            List<ConcertTicket> result = [];
            foreach (ConcertTicket ticket in tickets)
            {
                if (filter(ticket))
                {
                    result.Add(ticket);
                }
            }
            return result;
        }
        public static bool IsVip(ConcertTicket ticket) => ticket.Sector == "VIP";
        public static bool IsStudent(ConcertTicket ticket) => ticket.IsStudent;
        public static TicketPrice PriceFor(bool earlyBird)
        {
            if (earlyBird)
            {
                return ticket => {
                    if (ticket.IsStudent)
                        return ticket.BasePrice * 0.6m;

                    return ticket.BasePrice * 0.7m;
                };
            }
            else
            {
                return ticket => {
                    if (ticket.IsStudent)
                        return ticket.BasePrice * 0.8m;

                    return ticket.BasePrice;
                };
            }
        }
        public void Sort(Comparison<ConcertTicket> comparison) => tickets.Sort(comparison);
        public static TicketFilter CheaperThan(decimal price)
        {
            return ticket => ticket.BasePrice < price;
        }

    }

}
