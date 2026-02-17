using System.Diagnostics.Contracts;

namespace AbstractAnimalClass
{
    internal class Program
    {
        abstract class Animal
        {
            // Property
            public abstract string Name { get; set; }
            // Methods
            public abstract string Describe();
            public string whatAmI()
            {
                return "I am an animal";
            }
        }
        class Birb : Animal
        {
            public override string Name { get; set; }
            public string Species { get; set; }
            public int Speed { get; set; }
            public double Weight { get; set; }

            public Birb()
            {
                Name = string.Empty;
                Species = string.Empty;
                Speed = 0;
                Weight = 0;
            }
            public Birb(string name, string species, int speed, double weight)
            {
                Name = name;
                Species = species;
                Speed = speed;
                Weight = weight;
            }
            public override string Describe()
            {
                return $"\nName: {Name} \nSpecies: {Species} \nSpeed: {Speed} \nWeight: {Weight}";
            }

        }
        static void Main(string[] args)
        {
            Birb Polly = new Birb();
            Polly.Name = "Polly";
            Polly.Species = "Parrot";
            Polly.Speed = 56;
            Polly.Weight = 8.8;
            Console.WriteLine(Polly.Describe());


            Birb Hedwig = new Birb("Hedwig", "Snowy Owl", 60, 4);
            Console.WriteLine(Hedwig.Describe());


        }
    }
}
