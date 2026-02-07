using BookManager.DataBase;
using BookManager.Model.RequestTypes;
using BookManager.Model.ResponsesType;
using Microsoft.AspNetCore.Mvc;

namespace BookManager.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BookController : ControllerBase
    {



        [HttpPost]
        [Route("create")]
        [ProducesResponseType(typeof(BookResponseType), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateBook([FromBody] BookRequestType book)
        {
            var checkIfBookExists = DB.BooksDb.Find(x => x.Title == book.Title);
            if(checkIfBookExists != null)
            {
                return Conflict("A book with the same Title already exists.");
            }

            if (book != null) {
                var response = new Book
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = book.Title,
                    Author = book.Author,
                    BookGenre = book.BookGenre,
                    Price = book.Price,
                    Stock = book.Stock
                };

                DB.BooksDb.Add(response);

                return Created(String.Empty, response);
            }

                return BadRequest("Book name must be at least 3 characters long and author must not be null.");
        }

            
        

        [HttpGet]
        [Route("api/books")]
        [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public IActionResult GetAllBooks()
        {
            if(DB.BooksDb.Count == 0)
            {
                return NotFound("No books found in the database.");
            }

            return Ok(DB.BooksDb);
        }


        [HttpGet]
        [Route("api/books/{id}")]
        [ProducesResponseType(typeof(BookResponseType), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public IActionResult GetBookById([FromRoute] string id)
        {
            if(id != null)
            {
                var element = DB.BooksDb.Find(x => x.Id == id);

                return Ok(element);
            }

            return NotFound("Resource not found");
        }


        [HttpPut]
        [Route("api/books/{id}")]
        [ProducesResponseType(typeof(BookResponseType), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public IActionResult UpdateBookById([FromRoute] string id, [FromBody] BookRequestType book)
        {
            var element = DB.BooksDb.Find(x => x.Id == id);

            if(element == null)
            {
                return NotFound("Book with the specified ID was not found.");
            }

            element.Title = book.Title;
            element.Author = book.Author;
            element.Price = book.Price;
            element.BookGenre = book.BookGenre;
            element.Stock = book.Stock;

            return Ok();
        }

        [HttpDelete]
        [Route("api/books/{id}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public IActionResult DeleteBookById(string id)
        {

            if(id != null)
            {
               var element = DB.BooksDb.Find(x => x.Id == id);

                if(element != null)
                
                DB.BooksDb.Remove(element);

                return Content($"Delte user with id {id}");
            }



            return NotFound("Book with the specified ID was not found.");
        }


    }
}
 