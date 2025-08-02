using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_RAYMOND_PEDRINA.Models;
using System.Collections.Generic;
using System.Linq;

namespace PRELIM_A2_RAYMOND_PEDRINA.Controllers
{
    public class LibraryController : Controller
    {
        private static List<Author> authors = new()
        {
            new Author { Id = 1, Name = "Stephen King" },
            new Author { Id = 2, Name = "J.K. Rowling" },
            new Author { Id = 3, Name = "George R.R. Martin" },
            new Author { Id = 4, Name = "Isaac Asimov" },
            new Author { Id = 5, Name = "Agatha Christie" }
        };

        private static List<Genre> genres = new()
        {
            new Genre { Id = 1, Name = "Horror" },
            new Genre { Id = 2, Name = "Fantasy" },
            new Genre { Id = 3, Name = "Science Fiction" },
            new Genre { Id = 4, Name = "Mystery" },
            new Genre { Id = 5, Name = "Thriller" }
        };

        private static List<Book> books = new()
        {
            new Book { Id = 1, Title = "It", AuthorId = 1, Author = authors[0], GenreId = 1, Genre = genres[0], ISBN = "111", DatePublished = new DateTime(1986, 9, 15), IsAvailable = true },
            new Book { Id = 2, Title = "Harry Potter 1", AuthorId = 2, Author = authors[1], GenreId = 2, Genre = genres[1], ISBN = "222", DatePublished = new DateTime(1997, 6, 26), IsAvailable = false },
            new Book { Id = 3, Title = "Game of Thrones", AuthorId = 3, Author = authors[2], GenreId = 2, Genre = genres[1], ISBN = "333", DatePublished = new DateTime(1996, 8, 6), IsAvailable = true },
            new Book { Id = 4, Title = "Foundation", AuthorId = 4, Author = authors[3], GenreId = 3, Genre = genres[2], ISBN = "444", DatePublished = new DateTime(1951, 5, 1), IsAvailable = true },
            new Book { Id = 5, Title = "Murder on the Orient Express", AuthorId = 5, Author = authors[4], GenreId = 4, Genre = genres[3], ISBN = "555", DatePublished = new DateTime(1934, 1, 1), IsAvailable = false },
            new Book { Id = 6, Title = "The Shining", AuthorId = 1, Author = authors[0], GenreId = 1, Genre = genres[0], ISBN = "666", DatePublished = new DateTime(1977, 1, 28), IsAvailable = true },
            new Book { Id = 7, Title = "Harry Potter 2", AuthorId = 2, Author = authors[1], GenreId = 2, Genre = genres[1], ISBN = "777", DatePublished = new DateTime(1998, 7, 2), IsAvailable = true },
            new Book { Id = 8, Title = "A Clash of Kings", AuthorId = 3, Author = authors[2], GenreId = 2, Genre = genres[1], ISBN = "888", DatePublished = new DateTime(1998, 11, 16), IsAvailable = false },
            new Book { Id = 9, Title = "I, Robot", AuthorId = 4, Author = authors[3], GenreId = 3, Genre = genres[2], ISBN = "999", DatePublished = new DateTime(1950, 12, 2), IsAvailable = true },
            new Book { Id = 10, Title = "And Then There Were None", AuthorId = 5, Author = authors[4], GenreId = 4, Genre = genres[3], ISBN = "1010", DatePublished = new DateTime(1939, 11, 6), IsAvailable = true }
        };

        private static List<User> users = new()
        {
            new User { Id = 1, FullName = "Alice Doe" },
            new User { Id = 2, FullName = "Bob Smith" }
        };

        private static List<BorrowedBook> borrowedBooks = new()
        {
            new BorrowedBook { Id = 1, UserId = 1, User = users[0], BookId = 2, Book = books[1], BorrowedDate = DateTime.Now.AddDays(-3) },
            new BorrowedBook { Id = 2, UserId = 1, User = users[0], BookId = 8, Book = books[7], BorrowedDate = DateTime.Now.AddDays(-1) },
            new BorrowedBook { Id = 3, UserId = 2, User = users[1], BookId = 5, Book = books[4], BorrowedDate = DateTime.Now.AddDays(-10) }
        };

        public IActionResult Index()
        {
            return View(books);
        }

        public IActionResult User()
        {
            var viewModel = users.Select(u => new
            {
                u.FullName,
                Borrowed = borrowedBooks
                    .Where(b => b.UserId == u.Id)
                    .Select(b => new
                    {
                        Title = b.Book.Title,
                        BorrowedDate = b.BorrowedDate.ToShortDateString()
                    })
                    .ToList()
            });

            return View(viewModel);
        }
    }
}

