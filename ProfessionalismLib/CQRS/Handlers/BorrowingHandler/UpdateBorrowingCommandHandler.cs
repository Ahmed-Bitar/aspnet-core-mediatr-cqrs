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
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.CQRS.Handlers.BorrowingHandler
{
    public class UpdateBorrowingCommandHandler : IRequestHandler<UpdateBorrowingCommand, Borrowing>
    {
        private readonly IBaseRepo<Borrowing> _repo;

        public UpdateBorrowingCommandHandler(IBaseRepo<Borrowing> repo)
        {
            _repo = repo;
        }
        public async Task<Borrowing> Handle(UpdateBorrowingCommand request, CancellationToken cancellationToken)
        {
            var updatBroowing = await _repo.UpdateItem(request.Borrowing);
            return updatBroowing;
        }
    }
}
