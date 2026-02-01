using ASP_29_01_HW.Models;

namespace ASP_29_01_HW.Services
{
    public class BookService
    {
        private List<Book> _books = new()
        {
            new Book(1, "Summer", "Leon", 2000),
            new Book(2, "Spring", "Nour", 2010),
            new Book(3, "Winter", "Krai", 2020),
            new Book(4, "Autumn", "Bober", 2030)
        };
        public List<Book> GetAll() => _books;

        public void Add(Book book)
        {
            _books.Add(book);
        }
    }
}
