using System;
using System.Collections.Generic;
using translator.Models;

namespace translator.Services
{
    //itvlis momxmareblis mier mopovebul medlebs qulebisa da progresis mixedvit
    public static class Medals
    {
        public static List<string> Earned(User user, int totalBooks)
        {
            List<string> medals = new List<string>();

            if (user.Points >= 1000) medals.Add("Bronze (1000 points)");
            if (user.Points >= 3000) medals.Add("Silver (3000 points)");
            if (user.Points >= 6000) medals.Add("Gold (6000 points)");
            if (user.Level > 5) medals.Add("Explorer (5 levels passed)");
            if (user.Level > 10) medals.Add("Veteran (10 levels passed)");
            if (user.Completed) medals.Add("Champion (all 15 levels)");
            if (totalBooks > 0 && user.ReadBooks.Count >= totalBooks) medals.Add("Bookworm (all books read)");

            return medals;
        }
    }
}