using System.Threading;
using System.Threading.Tasks;
using CQRS_Lib.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.Data;
using ProfessionalismLib.Data.Model;

namespace ProfessionalismLib.CQRS.Handlers.BookHandler
{
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, Book>
    {
        private readonly AppDbContext _context;

        public DeleteBookCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Book> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == request.Book.Id, cancellationToken);
            _context.Books.Remove(book);
            await _context.SaveChangesAsync(cancellationToken);

            return book;
        }
    }
}
