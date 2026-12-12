using MediatR;
using ProfessionalismLib.CQRS.Commands.BookCommand;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Repo;
using System.Threading;
using System.Threading.Tasks;

namespace ProfessionalismLib.CQRS.Handlers.BookHandler
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, Book>
    {
        private readonly IBaseRepo<Book> _repo;

        public UpdateBookCommandHandler(IBaseRepo<Book> repo)
        {
            _repo = repo;
        }
          
        public async Task<Book> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var updatedBook = await _repo.UpdateItem(request.book);
            return updatedBook;
        }

    }
}
