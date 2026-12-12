using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.CQRS.Queries.BookQueries;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Handlers.BookHandler
{
    public class GetBookByIdQuerireHandler : IRequestHandler<GetBookByIdQuery, Book>
    {
        private readonly AppDbContext _context;

        public GetBookByIdQuerireHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Book> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            var book = await _context.Books.Where(b => b.Id == request.Id).FirstOrDefaultAsync(cancellationToken);


            return book;
        }
    } 
}
