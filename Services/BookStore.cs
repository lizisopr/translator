using System;
using System.Collections.Generic;
using translator.Models;
using System.IO;
using System.Linq;

namespace translator.Services
{

    //pasuxismgebelia failebis wakitxvasa da book obieqtebad gardaqmnashi
    public class BookStore
    {
        public List<Book> Books { get; } = new();


        //kitxulobs monacemebs wignebis failebidan 
        public BookStore(string directory)
        {
            if (!Directory.Exists(directory))
            {
                return;
            }

            string[] files = Directory.GetFiles(directory, "*.txt");
            Array.Sort(files);

            foreach (string file in files)
            {
                Book? book = Parse(FileStorage.ReadLines(file));
                if (book != null)
                {
                    Books.Add(book);
                }
            }
        }

        //failis xazebs amushavebs da qmnis book obieqtebs
        private static Book? Parse(string[] lines)
        {
            string[]? title = null;
            List<string[]> paragraphs = new List<string[]>();

            foreach (string raw in lines)
            {
                string line = raw.Trim();

                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                string[] parts = line.Split('|').Select(p => p.Trim()).ToArray();

                //monacemebi tu mxolod sam enazea amatebs meotxe enis cariel mnishvnelobas
                if (parts.Length == 3)
                {
                    parts = parts.Append("-").ToArray();
                }

                //amowmebs sheicavs tu ara monacemi otxive enas
                if (parts.Length != 4)
                {
                    continue;
                }

                if (title == null)
                {
                    title = parts;
                }

                else
                {
                    paragraphs.Add(parts);
                }
            }
            return title == null ? null : new Book(title, paragraphs);
        }
    }
}