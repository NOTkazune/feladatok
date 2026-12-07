using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheatre
{
    internal class cinema
    {
        public string Name { get; private set; }
        public int NrOfRoom
        {
            get
            {
                return NrOfRoom;
            }
            set
            {
                if (value < 0)
                {
                    NrOfRoom = value;
                }
            }
        }
        public List<Movie> Movie { get; set; }

        public cinema(string name, int nrofroom)
        {
            Name = name;
            NrOfRoom = nrofroom;
            Movie = new List<Movie>();
            Screenings = new Dictionary<int, Movie>();
        }

        public cinema(string name, int nrofroom, List<Movie> movie)
        {
            Name = name;
            NrOfRoom = nrofroom;
            Movie = movie;
            Movie = new List<Movie>();
            Screenings = new Dictionary<int, Movie>();
        }
        public Dictionary<int, Movie> Screenings { get; set; }
        public void AddMovie(Movie movie)
        {
            Movie.Add(movie);
        }
    }
}
