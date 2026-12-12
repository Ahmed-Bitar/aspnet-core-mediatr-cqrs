using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.CQRS.Commands.BorrowingCommand;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Handlers.BorrowingHandler
{
    public class DeleteBorrowingCommandHandler : IRequestHandler<DeleteBorrowingCommand, Borrowing>
    {
        private readonly AppDbContext _context;

        public DeleteBorrowingCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Borrowing> Handle(DeleteBorrowingCommand request, CancellationToken cancellationToken)
        {
            var borrowings = await _context.Borrowings.FirstOrDefaultAsync(b => b.Id == request.Borrowing.Id, cancellationToken);
            _context.Borrowings.Remove(borrowings);
            await _context.SaveChangesAsync(cancellationToken);

            return borrowings;
        }
    }
}
