using System;
using System.Collections.Generic;
using System.Text;

namespace translator.Exceptions
{
    //errori gamodis rodesac leqsikonshi arasakmarisi sityvebia
    public class NotEnoughWordsException : LinguaException
    {
        public NotEnoughWordsException()
                  : base("There are not enough words in the dictionary for this level yet.")
        {
        }
    }
}