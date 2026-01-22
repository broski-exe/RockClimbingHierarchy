using System;
using System.Collections.Generic;
using System.Text;

namespace RockClimbingHierarchy
{

    internal class TradClimbing : RockClimbing
    {
        public string LocationSetting = "outdoor";

        List<string> Equipment = ["cams", "helmet", "hanress", "shoes", "ropes", "chalk", "nuts", "bolts"];



        public override void RockClimbingSetting()
        {
            Console.WriteLine($"This kind of climbing can only be done {LocationSetting}.\n");
        }


        public override void Length()
        {
            Console.WriteLine($"These climbs can go upwards of {LengthofClimb} feet.\n");
        }

        public void Equip()
        {
            Console.WriteLine($"This discpline requires equipment such as:");
            for (int i = 0; i < Equipment.Count; i++)
            {
                Console.Write($"{Equipment[i]},");
            }

        }
        public void Grade()
        {
            Console.WriteLine($"This discpline grades climbs in British- E grade or Yosemite Decimal System.\n");
        }
    }
}
