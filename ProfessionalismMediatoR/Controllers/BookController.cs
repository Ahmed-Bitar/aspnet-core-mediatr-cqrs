using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.CQRS.Queries.BookQueries;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Data.ModelDto;

namespace ProfessionalismMediatoR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class BookController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BookController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllItems()
        {

            var result = await _mediator.Send(new GetAllBookQueries());
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GeItemById(int id)
        {
            var result = await _mediator.Send(new GetBookByIdQuery(id));
            return Ok(result);
        }
   
        


        [HttpPost]
        public async Task<IActionResult> InsertItem([FromBody] BookDto book)
        {
            var newBook = new Book
            {
                Name = book.Name,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate
            };


            var result = await _mediator.Send(new InsertBookCommand(newBook));

            return Ok(result);

        }
        [HttpPut]

        public async Task<IActionResult> EditeItem([FromBody] BookDto book)
        {

            var updatedBook = new Book
            {
                Id = book.Id,
                Name = book.Name,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate
            };

            var result = await _mediator.Send(new UpdateBookCommand(updatedBook));

            return Ok(result);
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var bookToDelete = new Book { Id = id };

            var result = await _mediator.Send(new DeleteBookCommand(bookToDelete));

            return Ok($"{id} deleted successfully.");
        } 



    }
}
