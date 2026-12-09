using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using translator.Exceptions;
using translator.Models;
using translator.Services;

namespace translator.Levels
{

    //yvela levelis saerto logika - memkvidreoba da polimorfizmi
    public abstract class Level
    {
        public const int Rounds = 5;
        public const int FastSeconds = 20;

        protected readonly GameData Data;
        protected readonly User Player;
        protected readonly Random Rng;
        protected readonly MistakeLog Mistakes;

        protected string[]? LastWord;

        public int Number { get; }

        public string Name => Texts.LevelLabel(Number, Player);


        //inaxavs levelistvis sawiro monacemebs
        protected Level(int number, GameData data, User player)
        {
            Number = number;
            Data = data;
            Player = player;
            Rng = data.Rng;
            Mistakes = new MistakeLog(player);
        }

        //gansazghvravs gamoiyeneba tu ara sichqaris bonusi
        protected virtual bool UsesSpeedBonus => false;

        public abstract bool Round(int roundNumber);

        //martavs levelebis tamashebs
        public bool Play(bool practice)
        {
            ConsoleUi.Title(Name);

            if (practice)
            {
                ConsoleUi.Info("(practice mode — no points are added)");
            }

            int correct = 0;

            for (int i = 1; i <= Rounds; i++)
            {
                Console.WriteLine();
                ConsoleUi.Info($"--- Question {i}/{Rounds} ---");

                LastWord = null;
                Stopwatch timer = Stopwatch.StartNew();
                bool ok;

                try
                {
                    ok = Round(i);
                }
                catch (NotEnoughWordsException ex)
                {
                    ConsoleUi.Bad(ex.Message);
                    return false;
                }

                timer.Stop();

                if (!practice)
                {
                    Data.Statistics.Record(Number, ok);
                }

                if (!ok)
                {
                    continue;
                }

                correct++;
                int gained = Number * 10;
                if (UsesSpeedBonus && timer.Elapsed.TotalSeconds <= FastSeconds)
                {
                    gained += Number * 5;
                    ConsoleUi.Good("Fast answer! Bonus points");
                }
                if (!practice)
                {
                    Player.Points += gained;
                    ConsoleUi.Good($"+{gained} points");
                }
            }

            Console.WriteLine();
            ConsoleUi.Info($"Result: {correct}/{Rounds}");
            if (correct != Rounds)
            {
                ConsoleUi.Bad("Level not passed. You need 5/5 to move on — try again!");
                return false;
            }
            if (practice)
            {
                ConsoleUi.Good("Excellent! (practice mode)");
                return true;
            }

            //gamodis levelis warmatebit dasrulebis shemtxvevashi
            int bonus = Number * 50;
            Player.Points += bonus;
            Player.Level = Math.Max(Player.Level, Math.Min(Number + 1, User.MaxLevel + 1));
            Player.Nickname = Texts.Get("nick" + Number, Player.Learning);
            ConsoleUi.Good($"Congratulations! Level {Number} completed! Bonus: +{bonus} points");
            ConsoleUi.Highlight($"New nickname: {Player.Nickname}");
            ConsoleUi.Highlight($"Total points: {Player.Points}");
            return true;
        }

        //abrunebs sityvebis wyvilebs saswavl da mshobliur enaze
        protected List<string[]> WordPairs()
        {
            return Data.Dictionary.Pairs(Player.Learning, Player.Native)
                .Where(p => TextTools.IsSingleWord(p[0]) && TextTools.IsSingleWord(p[1]))
                .ToList();
        }

        protected List<string[]> LetterWords()
        {
            return WordPairs()
                .Where(p => p[0].All(char.IsLetter) && p[0].Length >= 4)
                .ToList();
        }

        //archevs ert elements siidan da sicarielis shemtxvevashi agdebs errors
        protected string[] Pick(List<string[]> list)
        {
            if (list.Count == 0)
            {
                throw new NotEnoughWordsException();
            }

            return list[Rng.Next(list.Count)];
        }

        //irchevs sityvas da inaxavs LastWord-shi, rom araswori pasuxis shemtxvevashi shecdomebshi chaweros
        protected string[] PickWord(List<string[]> source)
        {
            LastWord = Pick(source);
            return LastWord;
        }

        protected string[] PickWord()
        {
            return PickWord(WordPairs());
        }

        //irchevs sityvebs wyvilebis ganmeorebis gareshe
        protected List<string[]> PickDistinct(int count, List<string[]> source)
        {
            List<string[]> result = new List<string[]>();
            foreach (string[] candidate in source.OrderBy(_ => Rng.Next()))
            {
                bool duplicate = result.Any(r =>
                    TextTools.Normalize(r[0]) == TextTools.Normalize(candidate[0]) ||
                    TextTools.Normalize(r[1]) == TextTools.Normalize(candidate[1]));
                if (!duplicate)
                {
                    result.Add(candidate);
                }
                if (result.Count == count)
                {
                    break;
                }
            }

            if (result.Count < count)
            {
                throw new NotEnoughWordsException();
            }
            return result;
        }

        protected List<string[]> PickDistinct(int count)
        {
            return PickDistinct(count, WordPairs());
        }

        protected string ShuffleLetters(string word)
        {
            char[] letters = word.ToCharArray();
            for (int attempt = 0; attempt < 10; attempt++)
            {
                for (int i = letters.Length - 1; i > 0; i--)
                {
                    int j = Rng.Next(i + 1);
                    char temp = letters[i];
                    letters[i] = letters[j];
                    letters[j] = temp;
                }
                if (new string(letters) != word)
                {
                    break;
                }
            }
            return new string(letters);
        }

        //qmnis otxamde savaraudo pasuxs
        protected bool MultipleChoice(string question, string correct, List<string> pool)
        {
            List<string> options = new List<string> { correct };
            foreach (string candidate in pool.OrderBy(_ => Rng.Next()))
            {
                if (options.Count == 4)
                {
                    break;
                }
                if (!options.Any(o => TextTools.Normalize(o) == TextTools.Normalize(candidate)))
                {
                    options.Add(candidate);
                }
            }
            string[] shuffled = options.OrderBy(_ => Rng.Next()).ToArray();
            Console.WriteLine(question);
            int index = ConsoleUi.AskChoice(shuffled);
            return shuffled[index] == correct;
        }

        //amowmebs momxmareblis mier sheyvanil pasuxs
        protected bool TypedAnswer(string question, string correct)
        {
            Console.WriteLine(question);
            string answer = ConsoleUi.Ask("> ");
            return TextTools.Normalize(answer) == TextTools.Normalize(correct);
        }

        //amowmebs swor pasuxs da achvenebs shedegs
        protected bool Judge(bool ok, string correctAnswer, string nativeText)
        {
            ShowVerdict(ok);
            if (!ok)
            {
                ConsoleUi.Bad("  Correct answer: " + correctAnswer);
                if (LastWord != null)
                {
                    Mistakes.Add(LastWord);
                }
            }
            ConsoleUi.Info($"  {LangInfo.Name(Player.Native)}: {nativeText}");
            return ok;
        }

        //amowmebs ramdenime pasuxis saerto shedegs
        protected bool JudgeMany(bool ok, string summary)
        {
            ShowVerdict(ok);
            ConsoleUi.Info("  " + summary);
            return ok;
        }

        //achvenebs swori an araswori pasuxis nishans mshobliur da saswavlo enaze
        protected void ShowVerdict(bool ok)
        {
            if (ok)
            {
                ConsoleUi.Good("✓ " + Texts.Get("correct", Player.Learning) + " / " + Texts.Get("correct", Player.Native));
            }
            else
            {
                ConsoleUi.Bad("✗ " + Texts.Get("wrong", Player.Learning) + " / " + Texts.Get("wrong", Player.Native));
            }
        }
    }
}