using System;
using System.Collections.Generic;
using System.Linq;
using translator.Models;
using translator.Services;

namespace translator.Levels
{
    public class MatchPairsLevel : Level
    {
        private const int Count = 4;

        public MatchPairsLevel(GameData data, User player) : base(7, data, player)
        {
        }

        public override bool Round(int roundNumber)
        {
            List<string[]> chosen = PickDistinct(Count);
            LastWord = null;
            int[] order = Enumerable.Range(0, Count).OrderBy(_ => Rng.Next()).ToArray();

            for (int i = 0; i < Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {chosen[i][0]}");
            }
            Console.WriteLine();
            for (int k = 0; k < Count; k++)
            {
                Console.WriteLine($"  {(char)('A' + k)}. {chosen[order[k]][1]}");
            }

            string answer = ConsoleUi.Ask("Match them (e.g. 1A 2B 3C 4D): ")
                .Replace(" ", "").ToUpper();

            int correct = 0;
            for (int i = 0; i < Count; i++)
            {
                bool right = false;
                int at = answer.IndexOf((char)('1' + i));
                if (at >= 0 && at + 1 < answer.Length)
                {
                    int k = answer[at + 1] - 'A';
                    right = k >= 0 && k < Count && order[k] == i;
                }

                if (right)
                {
                    correct++;
                }
                else
                {
                    Mistakes.Add(chosen[i]);
                }
            }

            string summary = string.Join("; ", chosen.Select(p => p[0] + " = " + p[1]));
            return JudgeMany(correct == Count, summary);
        }
    }
}