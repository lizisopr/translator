using System;

namespace translator.Services
{
    //inaxavs tamashebistavisatvis sawiro monacemebs da obieqtebs
    public class GameData
    {
        public DictionaryStore Dictionary { get; }
        public SentenceStore Sentences { get; }
        public StatisticsStore Statistics { get; }
        public Random Rng { get; } = new Random();

        //inaxavs leqsikonis winadadebebisa da statistikis monacemebs
        public GameData(DictionaryStore dictionary, SentenceStore sentences, StatisticsStore? statistics = null)
        {
            Dictionary = dictionary;
            Sentences = sentences;
            Statistics = statistics ?? new StatisticsStore(Path.Combine(FileStorage.DataDir, "statistics.txt"));
        }
    }
}