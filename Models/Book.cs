using System.Collections.Generic;

namespace translator.Models
{

    //inaxavs wignis sataurebs da yovel abzacebs otxive enaze
    public class Book
    {
        public string[] Title { get; }
        public List<string[]> Paragraphs { get; }

        //qmnis wignis obieqts satauris da abzacebis chatvlit
        public Book(string[] title, List<string[]> paragraphs)
        {
            Title = title;
            Paragraphs = paragraphs;
        }
    }
}