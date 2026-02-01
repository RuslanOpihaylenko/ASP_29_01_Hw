using ASP_29_01_HW.Models;
using ASP_29_01_HW.Services;
using Microsoft.AspNetCore.Mvc;

namespace ASP_29_01_HW.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class BooksController(BookService _bookService) : ControllerBase
    {
    
        [HttpGet]
        public ICollection<Book> GetBooks()
        {
            return _bookService.GetAll();
        }
        [HttpGet]
        [Route("{id:int:min(1)}")]
        public string GetBookById([FromRoute] int id)
        {
            Book? book = _bookService.GetAll().FirstOrDefault(book => book.Id == id);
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
                Book? book = _bookService.GetAll().FirstOrDefault(b =>
                    b.Title.CompareTo(title) == 0 &&
                    b.Author.CompareTo(author) == 0);

                if (book == null)
                    return Results.NotFound("Book not found");

                return Results.Ok(book);
            }
            else {
                Book? bookByTitle = _bookService.GetAll().FirstOrDefault(b =>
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

            int newId = _bookService.GetAll().Any() ? _bookService.GetAll().Max(b => b.Id) + 1 : 1;
            Console.WriteLine(newId);
            book.Id = newId;
            _bookService.Add(book);
            Console.WriteLine(_bookService.GetAll().Count);

            
            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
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
            Book? book = _bookService.GetAll().FirstOrDefault(b => b.Id == id);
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
            Book? book = _bookService.GetAll().FirstOrDefault(b=>b.Id == id);
            if(book == null)
            {
                return NotFound($"Book with id: {id} not found");
            }
            _bookService.GetAll().Remove(book);
            return NoContent();
        }
    }
}
