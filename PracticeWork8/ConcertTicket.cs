using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeWork8
{
    internal class ConcertTicket
    {
        public string Name { get; private set; }
        public string Sector { get; private set; }
        public decimal BasePrice { get; private set; }
        public bool IsStudent { get; private set; }
        public override string ToString() => $"Name: {Name}, Sector: {Sector}, Base Price: {BasePrice}";
        public ConcertTicket(string name, string sector, decimal basePrice, bool isStudent)
        {
            Name = name;
            Sector = sector;
            BasePrice = basePrice;
            IsStudent = isStudent;
        }
    }

}
