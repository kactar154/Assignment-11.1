using Assignment_11._1.Data;
using Assignment_11._1.Models;


namespace Assignment_11._1.Services
{
    public class CRUD : ICRUD
    {
        private BookContext context;
    
        public CRUD(BookContext _context)
        {
            context = _context;
        }
        // Implement CRUD methods here
        
        public void AddBook(Book book)
        {
            context.Books.Add(book);
            context.SaveChanges();
        }   
        public List<Book> GetAllBooks()
        {
            return context.Books.ToList();
        }

        public Book GetBookByIsbn(string isbn)
        {
            return context.Books.Find(isbn);
        }
        public void UpdateBook(Book book)
        {
            context.Books.Update(book);
            context.SaveChanges();
        }
        public void DeleteBook(string isbn)
        {
            var book = context.Books.Find(isbn);
            if (book != null)
            {
                context.Books.Remove(book);
                context.SaveChanges();
            }
        }
        public IEnumerable<Book> GetBooks()
        {
            return context.Books.ToList();
        }


    }
}
