 namespace Feladatok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 1. Filmek hosszát tároló lista
             * - hozz létre egy filmek hosszát (percben) tároló listát az alábbi film hosszakkal:
             *      89, 125, 215, 102, 378, 101, 101, 86, 97, 187
             * - írd ki konzolra az összes filmhosszat a listából
             */

            List<int> filmekhossza = new List<int>() { 89, 125, 215, 102, 378, 101, 101, 86, 97, 187 };

            foreach (int filmek in filmekhossza)
            {
                Console.WriteLine(filmekhossza);
            }

            //2. írd ki, hogy hány 'film' van a lsitában

            int counter = filmekhossza.Count;
            Console.WriteLine(counter);

            //3. írd ki, hogy van-e 101 hosszú film a listában

            Console.WriteLine(filmekhossza.Contains(101));

            //4. töröld ki a 101 hosszú filmet a listából és ezután írd ki újra a lista tartalmát és hogy jelenleg hány film van a listában

            Console.WriteLine("\n remove 101");
            filmekhossza.Remove(101);

            foreach ( int filmek in filmekhossza)
            {
                Console.WriteLine(filmek);
            }

            //5. illeszd be a 2. helyre a '123' számot

            Console.WriteLine("insert 123");
            filmekhossza.Insert(3, 123);

            foreach (int filmek in filmekhossza)
            {
                Console.WriteLine(filmek);
            }

            //6. keresd meg a '123' hosszú film indexét a listában és irasd ki a konzolra

            Console.WriteLine("indexof 123");
            int index10 = filmekhossza.IndexOf(123);

            foreach (int filmek in filmekhossza)
            {
                Console.WriteLine(filmek);
            }


            //7. amit a 6-os feladatban kaptál indexet: töröld ki a számot ezen az indexen

            int index123 = filmekhossza.IndexOf(123);
            filmekhossza.RemoveAt(index123);

            //8. irasd ki a listában lévő elemeket

            foreach (int filmek in filmekhossza)
            {
                Console.WriteLine(filmek);
            }

            //9. fordítsd meg a listában lévő elemek sorrendjét és írasd ki a konzolra újra a lista elemeit

            filmekhossza.Reverse();
            foreach (int filmek in filmekhossza)
            {
                Console.WriteLine(filmek);
            }

            //10. rendezd növekvő sorrendbe a lsta elemeit, és írd ki őkat a konzolra

            filmekhossza.Sort();
            foreach (int filmek in filmekhossza)
            {
                Console.WriteLine(filmek);
            }
        }
    }
}
