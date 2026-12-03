using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace translator.Services
{
    //pasuxismgebelia failebidan monacemebis wakitxvasa da chaweraze
    public static class FileStorage
    {
        //abrunebs data folderis misamarts
        public static string DataDir => Path.Combine(AppContext.BaseDirectory, "Data");

        //kitxulobs failshi myofi monacemebis yovel xazs
        public static string[] ReadLines(string path)
        {
            if (!File.Exists(path))
            {
                return Array.Empty<string>();
            }
            return File.ReadAllLines(path, Encoding.UTF8);
        }

        //wers monacemebs failshi UTF-8 kodirebit
        public static void WriteLines(string path, IEnumerable<string> lines)
        {
            EnsureDirectory(path);
            File.WriteAllLines(path, lines, new UTF8Encoding(false));
        }

        public static void AppendLine(string path, string line)
        {
            EnsureDirectory(path);
            File.AppendAllText(path, line + Environment.NewLine, new UTF8Encoding(false));
        }

        public static void Delete(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        //gadaaqvs faili sxva misamartze
        public static void Move(string from, string to)
        {
            if (!File.Exists(from) || File.Exists(to))
            {
                return;
            }

            EnsureDirectory(to);
            File.Move(from, to);
        }

        private static void EnsureDirectory(string path)
        {
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}