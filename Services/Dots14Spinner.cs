using Spectre.Console;
using System;
using System.Collections.Generic;

namespace translator.Services
{
    //qmnis Dot14 tipis animaciur spinners
    public sealed class Dots14Spinner : Spinner
    {
        private static readonly string[] FrameList =
       {
            "⠉⠉", "⠈⠙", "⠀⠹", "⠀⢸", "⠀⣰", "⢀⣠", "⣀⣀", "⣄⡀", "⣆⠀", "⡇⠀", "⠏⠀", "⠋⠁"
        };

        //gansazghvravs kadrebs shoris intervalis xangrdzlivobas
        public override TimeSpan Interval => TimeSpan.FromMilliseconds(80);

        //utitebs rom spinner unicodes symboloebs iyenebs
        public override bool IsUnicode => true;
        public override IReadOnlyList<string> Frames => FrameList;
    }
}