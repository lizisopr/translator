using System;

namespace translator.Models
{
    //inaxavs doneebis statistikas administvis
    public class LevelStat
    {
        public int Level { get; }
        public int Attempts { get; private set; }
        public int Mistakes { get; private set; }

        //tvlis araswori pasuxebis procentul machvenebels
        public double MistakeRate => Attempts == 0 ? 0 : Mistakes * 100.0 / Attempts;

        //qmnis donis statistikis obieqts
        public LevelStat(int level, int attempts = 0, int mistakes = 0)
        {
            Level = level;
            Attempts = Math.Max(attempts, 0);
            Mistakes = Math.Clamp(mistakes, 0, Attempts);
        }

        //afiqsirebs axal mcdelobas da pasuxebis siswores
        public void Record(bool correct)
        {
            Attempts++;
            if (!correct)
            {
                Mistakes++;
            }
        }

        //statistikas failshi shesanax formatad gardaqmnis
        public string ToLine()
        {
            return $"{Level}|{Attempts}|{Mistakes}";
        }

        //failidan wakitxul xazs levelstat obieqtad gardaqmnis
        public static LevelStat? FromLine(string line)
        {
            string[] p = line.Split('|');

            if (p.Length != 3 || !int.TryParse(p[0], out int level) ||  !int.TryParse(p[1], out int attempts) || !int.TryParse(p[2], out int mistakes))
            {
                return null;
            }

            return new LevelStat(level, attempts, mistakes);
        }
    }
}