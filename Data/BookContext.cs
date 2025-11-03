using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Assignment_11._1.Models;
using Assignment_11._1.Services;

namespace Assignment_11._1.Data
{
    public class BookContext : DbContext
    {

        public DbSet<Book> Books { get; set; }
        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(GetBooks());
            base.OnModelCreating(modelBuilder);
            // Additional configuration if needed
        }
        private Book[] GetBooks()
        {
            return new Book[]
            {
                new Book
                {
                    Isbn = "978-3-16-148410-0",
                    Name = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    Description = "A novel set in the Jazz Age that tells the story of Jay Gatsby's unrequited love for Daisy Buchanan."
                },
                new Book
                {
                    Isbn = "978-0-14-118263-6",
                    Name = "1984",
                    Author = "George Orwell",
                    Description = "A dystopian novel that explores the dangers of totalitarianism and extreme political ideology."
                },
                new Book
                {
                    Isbn = "978-0-452-28423-4",
                    Name = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    Description = "A novel about racial injustice in the Deep South, seen through the eyes of young Scout Finch."
                }
            };
        }

    }
}
