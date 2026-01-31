using ASP_29_01_HW.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_29_01_HW.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class BooksController : ControllerBase
    {
        private List<Book> Books = new()
        {
            new Book(1, "Summer", "Leon", 2000),
            new Book(2, "Spring", "Nour", 2010),
            new Book(3, "Winter", "Krai", 2020),
            new Book(4, "Autumn", "Bober", 2030)
        };
        [HttpGet]
        public ICollection<Book> GetBooks()
        {
            return Books;
        }
        [HttpGet]
        [Route("{id:int:min(1)}")]
        public string GetBookById([FromRoute] int id)
        {
            Book? book = Books.FirstOrDefault(book => book.Id == id);
            if (book != null)
            {
                return $"Your book : {book.Title} {book.Author} {book.Year}";
            }
            else
                return "Book not found";
        }
        [HttpGet]
        [Route("search")]
        public IResult GetBookByTitle([FromQuery] string? title, [FromQuery] string? author)
        {
            if (title == null)
            {
                return Results.BadRequest("Fill title");
            }

            if (author != null)
            {
                Book? book = Books.FirstOrDefault(b =>
                    b.Title.CompareTo(title) == 0 &&
                    b.Author.CompareTo(author) == 0);

                if (book == null)
                    return Results.NotFound("Book not found");

                return Results.Ok(book);
            }
            else {
                Book? bookByTitle = Books.FirstOrDefault(b =>
                    b.Title.CompareTo(title) == 0);

                if (bookByTitle == null)
                {
                    return Results.NotFound("Book not found");
                }
                else
                {
                    return Results.Ok(bookByTitle);
                }
            }
        }
        [HttpPost]
        public ActionResult<Book> CreateBook([FromBody] Book book)
        {
            if (book == null)
            {
                return BadRequest("Fill the book");
            }
            if (book.Title == null || book.Author == null)
            {
                return BadRequest("Fill Title or Author");
            }
            if (book.Year < 1800)
            {
                return BadRequest("Write correct Year");
            }

            int newId = Books.Any() ? Books.Max(b => b.Id) + 1 : 1;
            Console.WriteLine(newId);
            book.Id = newId;
            Books.Add(book);
            Console.WriteLine(Books.Count);

            return Ok();
            //return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        }
        [HttpPut("{id:int}")]
        public ActionResult<Book> UpdateBook(int id, [FromBody] Book update_book) 
        {
            if (update_book == null)
            {
                return BadRequest("Unlike update");
            }
            if (update_book.Title == null || update_book.Author == null)
            {
                return BadRequest("Fill Title or Author");
            }
            if (update_book.Year < 1800)
            {
                return BadRequest("Write correct Year");
            }
            Book? book = Books.FirstOrDefault(b => b.Id == id);
            if (book == null) 
            {
                return NotFound($"Book with id: {id} not found");
            }
            book.Title = update_book.Title;
            book.Author = update_book.Author;
            book.Year = update_book.Year;
            return Ok(book);
        }
        [HttpDelete("{id:int}")]
        public ActionResult DeleteBook(int id) 
        {
            Book? book = Books.FirstOrDefault(b=>b.Id == id);
            if(book == null)
            {
                return NotFound($"Book with id: {id} not found");
            }
            Books.Remove(book);
            return NoContent();
        }
    }
}
