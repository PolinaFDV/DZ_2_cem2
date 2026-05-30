using DZ_2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_2
{
    internal class FailedAttemptEvent : IJournalEntry
    {
        public string Operation;
        public string Shelf;
        public int Slot;
        public string Reason;

        public FailedAttemptEvent(string op, string shelf, int slot, string reason)
        {
            Operation = op;
            Shelf = shelf;
            Slot = slot;
            Reason = reason;
        }

        public string ToLogLine()
        {
            return Operation + ";" + Shelf + ";" + Slot + ";" + Reason;
        }

        public string ToScreenLine()
        {
            return "Ошибка | " + Operation + " | " + Shelf + ":" + Slot + " | " + Reason;
        }

        public static FailedAttemptEvent FromLogLine(string line)
        {
            string[] p = line.Split(';');
            return new FailedAttemptEvent(p[0], p[1], int.Parse(p[2]), p[3]);
        }
    }
}
