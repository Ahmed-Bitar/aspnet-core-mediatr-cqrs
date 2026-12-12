using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Queries.BorrowingQueries
{
    public class GetByIdBorrowingQueries : IRequest<Borrowing>
    {
        public int Id { get; }

        public GetByIdBorrowingQueries(int id)
        {
            Id = id;
        }
    }
}
