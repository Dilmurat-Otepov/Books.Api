
using Books.Api.Models;
using Books.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // Barcha kitoblarni olish
        [HttpGet("GetAll")]
        public ActionResult<List<Book>> GetAll()
        {
            return Ok(_bookService.GetAll());
        }

        // ID orqali kitob olish
        [HttpGet("GetById")]
        public ActionResult<Book> GetById(Guid id)
        {
            var book = _bookService.GetById(id);

            if (book == null)
            {
                return NotFound("Book not found");
            }

            return Ok(book);
        }

        // Yangi kitob qo'shish
        [HttpPost("Create")]
        public ActionResult<Guid> Create(Book book)
        {
            Guid id = _bookService.Add(book);

            return Ok(id);
        }

        // Kitobni yangilash
        [HttpPut("Update")]
        public IActionResult Update(Guid id, Book book)
        {
            var existingBook = _bookService.GetById(id);

            if (existingBook == null)
            {
                return NotFound("Book not found");
            }

            _bookService.Update(id, book);

            return Ok("Book updated successfully");
        }

        // Kitobni o'chirish
        [HttpDelete("Delete")]
        public IActionResult Delete(Guid id)
        {
            var book = _bookService.GetById(id);

            if (book == null)
            {
                return NotFound("Book not found");
            }

            _bookService.Delete(id);

            return Ok("Book deleted successfully");
        }
    }
}

