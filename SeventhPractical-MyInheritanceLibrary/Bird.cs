using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeventhPractical_MyInheritanceLibrary
{
    public class Bird : Animal
    {
        // Private Fields
        private double wingspan;

        // Get/Set Constructors
        public double Wingspan
        {
            get { return wingspan; }
            set { wingspan = value; }
        }

        // Constructors for Bird object
        public Bird()
        {
            this.Wingspan = 0;
        }

        public Bird(string animalName, int animalAge, int animalNumberOfLegs, double birdWingspan)
        {
            this.Name = animalName;
            this.Age = animalAge;
            this.NumberOfLegs = animalNumberOfLegs;
            this.Wingspan = birdWingspan;
        }

        // Methods
        public override void Speak()
        {
            Console.WriteLine("Ca-Caw!");
        }
    }
}
