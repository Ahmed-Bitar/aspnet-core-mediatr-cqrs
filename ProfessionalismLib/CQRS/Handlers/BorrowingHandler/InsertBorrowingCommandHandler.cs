using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.CQRS.Commands.BorrowingCommand;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.CQRS.Handlers.BorrowingHandler
{
    public class InsertBorrowingCommandHandler : IRequestHandler<InsertBorrowingCommand, Borrowing>
    {
        public IBaseRepo<Borrowing> _baseRepo { get; }

        public InsertBorrowingCommandHandler(IBaseRepo<Borrowing> _baseRepo)
        {
            this._baseRepo = _baseRepo;
        }

        public async Task<Borrowing> Handle(InsertBorrowingCommand request, CancellationToken cancellationToken)
        {
            await _baseRepo.InsertItem(request.Borrowing);
            return await Task.FromResult(request.Borrowing);
        }
    }
}
