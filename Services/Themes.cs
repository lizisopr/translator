using System;
using System.Collections.Generic;
using System.Linq;
using translator.Models;

namespace translator.Services
{
    //inaxavs momxmareblis mier archeul dizainis themes
    public static class Themes
    {
        private static readonly Dictionary<string, string> Table = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Orange1"] = "#FFAF00",
            ["Olive"] = "#808000",
            ["NavyBlue"] = "#00005F",
            ["Wheat4"] = "#87875F",
            ["Red3_1"] = "#D70000",
            ["DeepSkyBlue4"] = "#005F5F"
        };

        public static string[] Names => Table.Keys.ToArray();

        public static string Hex(string name)
        {
            return Table.TryGetValue(name, out string? hex) ? hex : Table["Orange1"];
        }

        public static void Apply(User user)
        {
            ConsoleUi.Accent = Hex(user.Theme);
        }
    }
}