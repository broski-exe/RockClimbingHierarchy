using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace RockClimbingHierarchy
{
    internal abstract class RockClimbing
    {
        public string Name { get; set; }
        public string LocationSetting { get; set; }

        public string Safety = "safety";

        public string Physicality = "physicality";
        public string Technique = "technique";

        public string Grip = "strong grip";

        public int LengthofClimb;


        public void Introduce()
        {
            Console.WriteLine($"{Name} requires {Safety},{Physicality},{Technique},and {Grip}!\n");

        }

        public virtual void RockClimbingSetting()
        {
            Console.WriteLine($"This kind of climbing can be done indoor or outdoor!\n");

        }

        public virtual void Length()
        {
            Console.WriteLine("The length of a climbing is highly dependent on the chosen route.");
        }
        public virtual void RockClimbingStyle()
        {
            Console.WriteLine("The style of a climbing is highly dependent on the person's choice.");
        }
        public virtual void RockType()
        {
            Console.WriteLine("The type of rock offers different challenges to the climber.");
        }
        public virtual void Skills()
        {
            Console.WriteLine("These all reuqire specific skills.");
        }
    }
}
