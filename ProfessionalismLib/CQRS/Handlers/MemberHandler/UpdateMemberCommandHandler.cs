using MediatR;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.CQRS.Commands.MemberCommand;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Repo;
using System.Threading;
using System.Threading.Tasks;

namespace ProfessionalismLib.CQRS.Handlers.BookHandler
{
    public class UpdateMemberCommandHandler : IRequestHandler<UpdateMemerCommand, Member>
    {
        private readonly IBaseRepo<Member> _repo;

        public UpdateMemberCommandHandler(IBaseRepo<Member> repo)
        {
            _repo = repo;
        }

      
        

        public async Task<Member> Handle(UpdateMemerCommand request, CancellationToken cancellationToken)
        {
            var UpdateMember = await _repo.UpdateItem(request.Member);
            return UpdateMember;
                
                }
    }
}
