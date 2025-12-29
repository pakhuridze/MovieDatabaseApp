using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        using (var context = new AppDbContext())
        {
            var movie = new Movie
            {
                Title = "Inception",
                Director = "Christopher Nolan",
                ReleaseYear = 2010,
                Price = 15.50m
            };

            context.Movies.Add(movie);
            context.SaveChanges();

            var allMovies = context.Movies.ToList();

            foreach (var m in allMovies)
            {
                Console.WriteLine($"ID: {m.Id} | Title: {m.Title} | Director: {m.Director}");
            }
        }
    }
}