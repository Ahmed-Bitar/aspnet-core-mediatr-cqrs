using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Commands.MemberCommand;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Handlers.MemberHandler
{
    public class InsertMemberCommandHandler : IRequestHandler<InsertMemberCommand, Member>
    {
        private AppDbContext _context;
        public InsertMemberCommandHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Member> Handle(InsertMemberCommand request, CancellationToken cancellationToken)
        {
            await _context.Members.AddAsync(request.member);
            return await Task.FromResult(request.member);
        }
    }
}
