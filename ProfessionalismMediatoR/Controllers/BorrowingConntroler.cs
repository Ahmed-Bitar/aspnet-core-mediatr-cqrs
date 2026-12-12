using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProfessionalismLib.CQRS.Commands.BorrowingCommand;
using ProfessionalismLib.CQRS.Queries.BorrowingQueries;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Data.ModelDto;

namespace ProfessionalismMediatoR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BorrowingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/borrowing
        [HttpGet]
        public async Task<IActionResult> GetAllItems()
        {
            var result = await _mediator.Send(new GetAllBorrowingQueries());
            return Ok(result);
        }

        // GET: api/borrowing/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetItemById(int id)
        {
            var result = await _mediator.Send(new GetByIdBorrowingQueries(id));
            return Ok(result);
        }

        // POST: api/borrowing
        [HttpPost]
        public async Task<IActionResult> InsertItem([FromBody] BorrowingDto borrowing)
        {
            var newBorrowing = new Borrowing
            {
                MemberId = borrowing.MemberId,
                BookId = borrowing.BookId,
                BorrowDate = borrowing.BorrowDate,
                ReturnDate = borrowing.ReturnDate
            };

            var result = await _mediator.Send(new InsertBorrowingCommand(newBorrowing));
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> EditItem([FromBody] BorrowingDto borrowing)
        {
            var updatedBorrowing = new Borrowing
            {
                Id = borrowing.Id,
                MemberId = borrowing.MemberId,
                BookId = borrowing.BookId,
                BorrowDate = borrowing.BorrowDate,
                ReturnDate = borrowing.ReturnDate
            };

            var result = await _mediator.Send(new UpdateBorrowingCommand(updatedBorrowing));
            return Ok(result);
        }
        // DELETE: api/borrowing/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var borrowingToDelete = new Borrowing { Id = id };

            var result = await _mediator.Send(new DeleteBorrowingCommand(borrowingToDelete));
            return Ok($"{id} deleted successfully.");
        }
    }
}
