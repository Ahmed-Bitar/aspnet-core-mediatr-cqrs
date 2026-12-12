using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Queries.BookQueries;
using ProfessionalismLib.CQRS.Queries.BorrowingQueries;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Handlers.BorrowingHandler
{
    internal class GetBorrowingByIdCommandHandler : IRequestHandler<GetByIdBorrowingQueries, Borrowing>
    {
        private AppDbContext _context;

        public GetBorrowingByIdCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Borrowing> Handle(GetByIdBorrowingQueries request, CancellationToken cancellationToken)
        {
            var broowning = await _context.Borrowings.Where(b => b.Id == request.Id).FirstOrDefaultAsync(cancellationToken);


            return broowning;
        }
    }
}
