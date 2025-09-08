using ConsoleApp34.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34.Context
{
    class quizcontext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server =.;database=quizeentity;trusted_connection=true;Trust server certificate=true");


        }     
  protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<member> members { get; set; }
        public DbSet<member> movies { get; set; }
        public DbSet<supplier> suppliers { get; set; }
        public DbSet<tapedvd> tapedvds { get; set; }
        public DbSet<rent> rents { get; set; }




    }
}
