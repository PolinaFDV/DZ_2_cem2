using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_2
{
    internal class TakenEvent : IJournalEntry
    {
        public string Shelf;
        public int Slot;
        public string Item;

        public TakenEvent(string shelf, int slot, string item)
        {
            Shelf = shelf;
            Slot = slot;
            Item = item;
        }

        public string ToLogLine()
        {
            return Shelf + ";" + Slot + ";" + Item;
        }

        public string ToScreenLine()
        {
            return "Изъятие | " + Shelf + ":" + Slot + " | " + Item;
        }

        public static TakenEvent FromLogLine(string line)
        {
            string[] p = line.Split(';');
            return new TakenEvent(p[0], int.Parse(p[1]), p[2]);
        }
    }
}
