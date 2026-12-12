using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Queries.BookQueries;
using ProfessionalismLib.CQRS.Queries.MemberQueries;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Handlers.MemberHandler
{
    public class GetMemberByIdCommandHandler : IRequestHandler<GetMemberByIdQuerire, Member>
    {
        private readonly AppDbContext _context;

        public GetMemberByIdCommandHandler(AppDbContext context) 
        { 
        
            _context = context;
        }

        public async Task<Member> Handle(GetMemberByIdQuerire request, CancellationToken cancellationToken)
        {
            var member = await _context.Members.Where(b => b.Id == request.Id).FirstOrDefaultAsync(cancellationToken);
            return member;
        }
       
    }
}
