namespace SeventhPractical_MyInheritanceLibrary
{
    public class Animal
    {
        // Private Fields
        private string name;
        private int age;
        private int numberOfLegs;

        // Get/Set Constructors
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public int NumberOfLegs
        {
            get { return numberOfLegs; }
            set { numberOfLegs = value; }
        }

        // Constructors for Animal object
        public Animal()
        {
            this.Name = "";
            this.Age = 0;
            this.NumberOfLegs = 0;
        }

        public Animal(string animalName, int animalAge, int animalNumberOfLegs)
        {
            this.Name = animalName;
            this.Age = animalAge;
            this.NumberOfLegs = animalNumberOfLegs;
        }

        // Methods
        public virtual void Speak()
        {
            Console.WriteLine("Hello");
        }
    }
}
