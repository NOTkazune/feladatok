using System;

namespace MovieTheatre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Sailor!");

            //ezek egyebkent ilyen kriminalisan rossz filmek, csak "ajanlani" tudom oket

            Movie oneeye = new Movie("One-Eyed Monster", 84, 2008);
            Movie grim = new Movie("Grimcutty", 101, 2022);
            Movie terra = new Movie("Terra Formars", 108, 2016);
            Movie velocipastor = new Movie("The VelociPastor", 75, 2018);
            Movie shark = new Movie("Sharknado", 86, 2013);

            cinema kereplo = new cinema("Kereplő", 314);
            kereplo.AddMovie(oneeye);
            kereplo.AddMovie(grim);
            kereplo.AddMovie(terra);
            kereplo.AddMovie(velocipastor);
            kereplo.AddMovie(shark);

            Console.WriteLine(kereplo.Movie.Count);
            Console.WriteLine(kereplo.Movie.Contains(oneeye));
            Console.WriteLine(kereplo.Movie[2].Title);
            Movie lava = new Movie("Lavantula", 83, 2015);
            Console.WriteLine(kereplo.Movie[2].Title);
            Console.WriteLine(kereplo.Movie[3].Title);
            Console.WriteLine();

            int length = 0;
            int longest = kereplo.Movie[0].Length;
            Movie longesti = kereplo.Movie[0];

            for (int i = 0; i < kereplo.Movie.Count; i++)
            {
                if(kereplo.Movie [i].Length > longest)
                {
                    longest = kereplo.Movie[i].Length;
                    longesti = kereplo.Movie[i];
                }

                int lengthact = kereplo.Movie[i].Length;
                length += lengthact;
            }
            kereplo.Movie.IndexOf(longesti);

            Console.WriteLine($"The longest movie length: {longest}mins,its index: {longesti}, and title: {kereplo.Movie[longest].Title}");
            Console.WriteLine($"The average movie length: {length}mins");

            kereplo.Screenings[1] = oneeye;
            kereplo.Screenings[2] = grim;
            kereplo.Screenings[3] = terra;
            kereplo.Screenings[4] = velocipastor;

            Console.WriteLine(kereplo.Screenings.Count);
            bool existRoom2 = kereplo.Screenings.ContainsKey(2);
            Console.WriteLine(existRoom2);
            Console.WriteLine();

            if (existRoom2)
            {
                Console.WriteLine(kereplo.Screenings[2].Title);
            }




        }
    }
}
