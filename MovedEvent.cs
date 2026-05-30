using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_2
{
    internal class MovedEvent : IJournalEntry
    {
        public string FromShelf;
        public int FromSlot;
        public string ToShelf;
        public int ToSlot;
        public string Item;

        public MovedEvent(string fs, int fsl, string ts, int tsl, string item)
        {
            FromShelf = fs;
            FromSlot = fsl;
            ToShelf = ts;
            ToSlot = tsl;
            Item = item;
        }

        public string ToLogLine()
        {
            return FromShelf + ";" + FromSlot + ";" + ToShelf + ";" + ToSlot + ";" + Item;
        }

        public string ToScreenLine()
        {
            return "Перенос | " + FromShelf + ":" + FromSlot + " -> " + ToShelf + ":" + ToSlot + " | " + Item;
        }

        public static MovedEvent FromLogLine(string line)
        {
            string[] p = line.Split(';');
            return new MovedEvent(p[0], int.Parse(p[1]), p[2], int.Parse(p[3]), p[4]);
        }
    }
}
