using System;
using System.Collections.Generic;

namespace MovieStoreApp
{
    class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int YearOfRelease { get; set; }
        public string Genre { get; set; }
    }

    class Program
    {
        static List<Movie> movies = new List<Movie>();
        const int MAX = 5;

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to movie store developed by : Shivakumar");

            int choice;

            do
            {
                Console.WriteLine("\n1. Add new Movie");
                Console.WriteLine("2. Display All Movies");
                Console.WriteLine("3. Find Movie by ID");
                Console.WriteLine("4. Remove Movie by ID");
                Console.WriteLine("5. Clear All Movies");
                Console.WriteLine("6. Exit");

                Console.Write("Enter your choice: ");
                
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Enter number only.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddMovie();
                        break;

                    case 2:
                        DisplayMovies();
                        break;

                    case 3:
                        FindMovie();
                        break;

                    case 4:
                        RemoveMovie();
                        break;

                    case 5:
                        ClearMovies();
                        break;

                    case 6:
                        Console.WriteLine("Exiting application...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 6);
        }

        static void AddMovie()
        {
            if (movies.Count >= MAX)
            {
                Console.WriteLine("Movie store is full! Max 5 movies allowed.");
                return;
            }

            Movie m = new Movie();

            Console.Write("Enter Movie ID: ");
            m.Id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Movie Name: ");
            m.Name = Console.ReadLine();

            Console.Write("Enter Year of Release: ");
            m.YearOfRelease = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Genre: ");
            m.Genre = Console.ReadLine();

            movies.Add(m);
            Console.WriteLine("Movie added successfully!");
        }

        static void DisplayMovies()
        {
            if (movies.Count == 0)
            {
                Console.WriteLine("No movies available.");
                return;
            }

            Console.WriteLine("\n--- Movie List ---");

            foreach (Movie m in movies)
            {
                Console.WriteLine($"ID: {m.Id}");
                Console.WriteLine($"Name: {m.Name}");
                Console.WriteLine($"Year: {m.YearOfRelease}");
                Console.WriteLine($"Genre: {m.Genre}");
                Console.WriteLine("----------------------");
            }
        }

        static void FindMovie()
        {
            Console.Write("Enter Movie ID to search: ");
            int id = Convert.ToInt32(Console.ReadLine());

            foreach (Movie m in movies)
            {
                if (m.Id == id)
                {
                    Console.WriteLine("\nMovie Found:");
                    Console.WriteLine($"Name: {m.Name}");
                    Console.WriteLine($"Year: {m.YearOfRelease}");
                    Console.WriteLine($"Genre: {m.Genre}");
                    return;
                }
            }

            Console.WriteLine("Movie not found!");
        }

        static void RemoveMovie()
        {
            Console.Write("Enter Movie ID to remove: ");
            int id = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < movies.Count; i++)
            {
                if (movies[i].Id == id)
                {
                    movies.RemoveAt(i);
                    Console.WriteLine("Movie removed successfully!");
                    return;
                }
            }

            Console.WriteLine("Movie not found!");
        }

        static void ClearMovies()
        {
            movies.Clear();
            Console.WriteLine("All movies cleared successfully!");
        }
    }
}
