using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace DZ_2
{
    internal class Journal<T> where T : IJournalEntry
    {
        private List<T> list = new List<T>();

        public void Add(T e)
        {
            list.Add(e);
        }

        public List<T> GetAll()
        {
            return list;
        }

        public void SaveToFile(string path)
        {
            List<string> lines = new List<string>();

            foreach (var e in list)
                lines.Add(e.ToLogLine());

            File.WriteAllLines(path, lines);
        }
    }
}

