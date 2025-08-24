using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

namespace MvcMovies.Data
{
    public class MvcMovies1Context : DbContext
    {
        public MvcMovies1Context (DbContextOptions<MvcMovies1Context> options)
            : base(options)
        {
        }

        public DbSet<MvcFruit.Models.Movie> Movie { get; set; } = default!;
    }
}
