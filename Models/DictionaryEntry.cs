using System;

namespace translator.Models
{

    //inaxeba otxive enis sityvebis targmani da
    //amowmebs useris mier sheyvanil konkretul sityvas aqvs tu ara mititebul enaze targmani

    public class DictionaryEntry
    {
        public const string Missing = "-";

        private readonly string[] forms = new string[4];

        //qmnis sityvebis chanawers otxive enaze
        public DictionaryEntry(string ka, string en, string ru, string fr)
        {
            forms[0] = Clean(ka);
            forms[1] = Clean(en);
            forms[2] = Clean(ru);
            forms[3] = Clean(fr);

        }

        public DictionaryEntry(string ka, string en, string ru) : this(ka, en, ru, Missing) { }

        public string this[Lang lang]
        {
            get => forms[(int)lang];
            set => forms[(int)lang] = Clean(value);
        }

        //amowmebs aqvs tu ara mititebul sityvas targmani
        public bool Has(Lang lang)
        {
            return forms[(int)lang] != Missing;
        }

        //gardaqmnis sityvis monacemebs failshi shesanax formaTad
        public string ToLine()
        {
            return string.Join("|", forms);
        }

        //failidan wakitxuli xazidan qmnis dixtionaryentrys obieqts
        public static DictionaryEntry? FromLine(string line)
        {
            string[] parts = line.Split('|');

            if (parts.Length == 3)
            { 
              return new DictionaryEntry(parts[0], parts[1], parts[2], Missing);
            }

            if (parts.Length == 4)
            {
                return new DictionaryEntry(parts[0], parts[1], parts[2], parts[3]);
            }

            return null;

        }

        //amushavebs sheyvanil teqsts da cariel mnishvnelobas missingit cvlis
        private static string Clean(string? text)
        {
            string value = (text ?? "").Replace('|', ' ').Trim();
            return value.Length == 0 ? Missing : value;
        }
    }
}