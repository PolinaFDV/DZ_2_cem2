using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_2
{
    internal class PlacedEvent : IJournalEntry
    {
        public string Shelf;
        public int Slot;
        public string Item;

        public PlacedEvent(string shelf, int slot, string item)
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
            return "Размещение | " + Shelf + ":" + Slot + " | " + Item;
        }

        public static PlacedEvent FromLogLine(string line)
        {
            string[] p = line.Split(';');
            return new PlacedEvent(p[0], int.Parse(p[1]), p[2]);
        }
    }
}
