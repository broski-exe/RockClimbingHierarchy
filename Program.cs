using System;
using System.Collections.Generic;
using System.Text;

namespace RockClimbingHierarchy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bouldering bouldering  = new Bouldering();
            bouldering.Name = "Bouldering";
            bouldering.LengthofClimb = 20;
            bouldering.Introduce();
            bouldering.Skills();
            bouldering.Length();
            bouldering.RockClimbingSetting();
            bouldering.Vgrades();
            
        

            Console.WriteLine("\n");

            TradClimbing trad = new TradClimbing();
            trad.Name = "Tradational climbing";
            trad.LengthofClimb =200;
            trad.Introduce();
            trad.Equip();
            trad.RockClimbingSetting();
            trad.Length();
            trad.Grade();
            
        }
    }
}
