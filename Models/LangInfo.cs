using System;
using System.Collections.Generic;
using System.Text;

namespace translator.Models
{

    //inaxavs enebis chamonatvals da titoeuli matganis saxelsa da kods

    public static class LangInfo
    {
        public static readonly Lang[] All = { Lang.Ka, Lang.En, Lang.Ru, Lang.Fr };

        public static string Name(Lang lang)
        {
            switch (lang)
            {
                case Lang.Ka: return "ქართული";
                case Lang.En: return "English";
                case Lang.Ru: return "Русский";
                case Lang.Fr: return "Français";
                default: return "?";
            }
        }

        public static string Code(Lang lang)
        {

            switch (lang)
            {
                case Lang.Ka: return "ka";
                case Lang.En: return "en";
                case Lang.Ru: return "ru";
                case Lang.Fr: return "fr";
                default: return "?";
            }
        }
    }
}