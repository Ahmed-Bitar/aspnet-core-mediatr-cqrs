using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Queries.BorrowingQueries;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.CQRS.Handlers.BorrowingHandler
{
    public class GetAllBorrowingCommandHandler : IRequestHandler<GetAllBorrowingQueries, List<Borrowing>>
    {
        private readonly IBaseRepo<Borrowing> _repo;

        public GetAllBorrowingCommandHandler(IBaseRepo<Borrowing> repo)
        {
            _repo = repo;
        }

        public Task<List<Borrowing>> Handle(GetAllBorrowingQueries request, CancellationToken cancellationToken)
        {
            var books = _repo.GetAllItems();
            return Task.FromResult(books);
        }
    }
}
