using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment_11._1.Models;
using System.Collections;





namespace Assignment_11._1.Services
{
    public interface ICRUD
    {
        void AddBook(Book book);

        List<Book> GetAllBooks();

        Book GetBookByIsbn(string isbn);

        void UpdateBook(Book book);

        void DeleteBook(string isbn);

        IEnumerable<Book> GetBooks();
    }
}
