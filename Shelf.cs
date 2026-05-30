using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_2
{
    internal class Shelf
    {
        private string[] slots;

        public Shelf(int size)
        {
            slots = new string[size];
        }

        public bool IsValid(int i)
        {
            return i >= 0 && i < slots.Length;
        }

        public bool IsEmpty(int i)
        {
            return slots[i] == null;
        }

        public void Place(int i, string item)
        {
            slots[i] = item;
        }

        public string Take(int i)
        {
            string item = slots[i];
            slots[i] = null;
            return item;
        }

        public override string ToString()
        {
            string s = "";
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null)
                    s += "[" + (i + 1) + "] пусто ";
                else
                    s += "[" + (i + 1) + "] " + slots[i] + " ";
            }
            return s;
        }
    }
}
