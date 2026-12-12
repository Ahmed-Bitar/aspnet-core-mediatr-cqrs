using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.CQRS.Commands.MemberCommand;
using ProfessionalismLib.CQRS.Queries.BookQueries;
using ProfessionalismLib.CQRS.Queries.MemberQueries;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Data.ModelDto;

namespace ProfessionalismMediatoR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class MemberController : Controller
    {
        private readonly IMediator _mediator;
        public MemberController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllItems()
        {

            var result = await _mediator.Send(new GetAllMembersQueries());
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GeItemById(int id)
        {
            var result = await _mediator.Send(new GetMemberByIdQuerire(id));
            return Ok(result);
        }




        [HttpPost]
        public async Task<IActionResult> InsertItem([FromBody] MemberDto memberdto)
        {
            var newmember = new Member
            {
                Name = memberdto.Name,
                Email = memberdto.Email,
                PhoneNumber = memberdto.PhoneNumber,
                JoinDate = memberdto.JoinDate

            };


            var result = await _mediator.Send(new InsertMemberCommand(newmember));
  
            return Ok(result);

        }
        [HttpPut]

        public async Task<IActionResult> EditeItem([FromBody] MemberDto memberDto)
        {

            var updatemember = new Member
            {
                Name = memberDto.Name,
                Email = memberDto.Email,
                PhoneNumber = memberDto.PhoneNumber,
                JoinDate = memberDto.JoinDate
            };

            var result = await _mediator.Send(new UpdateMemerCommand(updatemember));

            return Ok(result);
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var memberdelet = new Member { Id = id };

            var result = await _mediator.Send(new DeleteMemerCommand(memberdelet));

            return Ok($"{id} deleted successfully.");
        }
    }
}
