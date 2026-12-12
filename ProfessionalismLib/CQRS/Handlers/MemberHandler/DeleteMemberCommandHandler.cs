using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.CQRS.Commands.MemberCommand;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Handlers.MemberHandler
{
    public class DeleteMemberCommandHandler : IRequestHandler<DeleteMemerCommand, Member>
    {
        private readonly AppDbContext _context;

        public DeleteMemberCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Member> Handle(DeleteMemerCommand request, CancellationToken cancellationToken)
        {
            var member = await _context.Members.FirstOrDefaultAsync(b => b.Id == request.Member.Id, cancellationToken);
            _context.Members.Remove(member);
            await _context.SaveChangesAsync(cancellationToken);

            return member;
        }
    }
}
