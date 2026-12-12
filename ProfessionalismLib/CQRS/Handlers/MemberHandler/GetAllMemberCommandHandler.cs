using System;
using MediatR;
using ProfessionalismLib.CQRS.Queries.MemberQueries;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.CQRS.Handlers.MemberHandler
{
    public class GetAllMemberCommandHandler : IRequestHandler<GetAllMembersQueries, List<Member>>
    {
        private readonly IBaseRepo<Member> _repo;

        public GetAllMemberCommandHandler(IBaseRepo<Member> repo)
        {
            _repo = repo;
        }

        public Task<List<Member>> Handle(GetAllMembersQueries request, CancellationToken cancellationToken)
        {
            var members = _repo.GetAllItems();
            return Task.FromResult(members);
        }
    }
}
