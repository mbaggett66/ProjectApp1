using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Models;
using MvcMovies.Data;
    using System;
using System.Linq;

namespace MvcMovie.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new MvcMovies1Context(serviceProvider.GetRequiredService<DbContextOptions<MvcMovies1Context>>()))
            {
                //Look for movies
                //if (context.Movie.Any())
                // {
                    //return; //DB has been seeded.
                //}
                context.Movie.AddRange(new Movie { }
                    , new Movie { Title = "When Harry Met Sally", ReleaseDate = DateTime.Parse("1989"), Genre = "Romantic Comedy", Price = 5.99M}
                    , new Movie { Title = "Ghostbusters"        , ReleaseDate = DateTime.Parse("1984"), Genre = "Comedy", Price = 6.99M}
                    , new Movie { Title = "Ghostbusters2"       , ReleaseDate = DateTime.Parse("1986"), Genre = "Comedy", Price = 7.99M}
                    , new Movie { Title = "Rio Bravo"           , ReleaseDate = DateTime.Parse("1959"), Genre = "Western", Price = 8.99M }
                    , new Movie { Title = "Inception"           , ReleaseDate = DateTime.Parse("2010"), Genre = "Thriller", Price = 9.99M }
                    );
                context.SaveChanges();
            }
            }
        }
    }

