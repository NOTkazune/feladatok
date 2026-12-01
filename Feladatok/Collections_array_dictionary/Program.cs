using System.Collections.Generic;

namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Gáspár!");

            int[] dailyvisitors = { 120, 180, 150, 240, 300 };


            for (int i = 0; i< dailyvisitors.Length; i++)
            {
                Console.Write(dailyvisitors[i]);
            }

            Console.WriteLine(dailyvisitors.Sum());
            Console.WriteLine(dailyvisitors.Average());

            Dinosaur[] dinosaurs = new Dinosaur[]
            {
                new Dinosaur("Rex", 12, 8000, true),
                new Dinosaur("Blue", 5, 150, true),
                new Dinosaur("Leafy", 20, 6000, false),
                new Dinosaur("Spike", 15, 4000, false),
                new Dinosaur("Tiny", 2, 3, true),
                new Dinosaur("Thunder", 30, 25000, false)
            };

            Console.WriteLine($"Total number of dinosaurs: {dinosaurs.Length}");
            Console.WriteLine($"First on the list: {dinosaurs[0].Name}");
            Console.WriteLine($"Last on the list: {dinosaurs[dinosaurs.Length-1].Name}");

            int carnivore = 0;

            foreach (Dinosaur dino in dinosaurs )
            {
                if (dino.IsCarnivore)
                {
                    carnivore++;
                }
            }

            Console.WriteLine($"Number of meat munchers: {carnivore}");

            Console.WriteLine("Dinos that weight more than 1000kg: ");

            foreach ( Dinosaur dino in dinosaurs )
            {
                if (dino.Weight > 1000)
                {
                    Console.WriteLine(dino.Name);
                }
            }

            Dinosaur fatso = dinosaurs[0];

            foreach (Dinosaur dino in dinosaurs)
            {
                if (dino.Weight > fatso.Weight)
                {
                    fatso = dino;   
                }
            }
            Console.WriteLine($"The heaviest dino amongts the bunch is.. *drumroll*..: {fatso.Name}, and their weight: {fatso.Weight}");

            Dictionary<int, int> visitorCounts = new Dictionary<int, int>
            {
                [101] = 350,
                [102] = 420,
                [103] = 280,
                [104] = 510,
                [105] = 650
            };

            foreach (KeyValuePair<int, int> kv in visitorCounts)
            {
                int kekey = kv.Key; 
                int valu = kv.Value;
                Console.WriteLine($"The key: {kekey}, Number of visitors at the selected area(?): {valu}");
            }

            visitorCounts.Add(106, 500);
            visitorCounts[102] =+ 100;

            int visitorsall = visitorCounts.Values.Sum();

            int maxkekey = 0;
            int maxvalu = 0;

            foreach (KeyValuePair<int, int> kv in visitorCounts)
            {
                if(kv.Value > maxvalu)
                {
                    maxvalu = kv.Value; 
                    maxkekey = kv.Key;
                }
            }
            Console.WriteLine($"The area with the highest number of visitors: {maxkekey}, with that 'highest' number being: {maxvalu}");

            bool isthere = visitorCounts.ContainsKey(106);

            if(isthere)
            {
                Console.WriteLine(visitorCounts[103]);
                visitorCounts.Remove(103);
            }


        }
    }
}
