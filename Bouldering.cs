using System;
using System.Collections.Generic;
using System.Text;

namespace RockClimbingHierarchy
{


    internal class Bouldering : RockClimbing
    {
        public string power = "power";
        public string problemreading = "problem reading";

        List<int> outdoor = [1, 2, 3, 4, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17];
        List<int> indoor = [1, 2, 3, 4, 6, 7, 8, 9, 10];



        public override void Length()
        {
            Console.WriteLine($"Boulder routes are typically less than {LengthofClimb} feet.");
        }
        public override void Skills()
        {
            Console.WriteLine($"This discipline empahasizes {power} and {problemreading}.");
        }
        public void Vgrades()
        {
            Console.WriteLine($"Grades of climbs outside go from V-grade:");
            foreach (var x in outdoor)
            {
                {
                    Console.Write($"{x},");
                }
                
            }
            Console.WriteLine("\t");
            Console.WriteLine($"V-grades indoor go from:");
            foreach (var y in indoor)
            {
                {
                    Console.Write($"{y},");
                }   
            }
        }
    }
}

