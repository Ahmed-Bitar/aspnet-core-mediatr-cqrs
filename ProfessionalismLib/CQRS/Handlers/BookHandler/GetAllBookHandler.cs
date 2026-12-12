using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ProfessionalismLib.CQRS.Commands;
using ProfessionalismLib.Data.Model;
using ProfessionalismLib.Repo;

namespace ProfessionalismLib.CQRS.Handlers.BookHandler
{
    public class GetAllBookHandler : IRequestHandler<GetAllBookQueries, List<Book>>
    {
        private readonly IBaseRepo<Book> _repo;
 
        public GetAllBookHandler(IBaseRepo<Book> repo)
        {
            _repo = repo;
        }

        public Task<List<Book>> Handle(GetAllBookQueries request, CancellationToken cancellationToken)
        {
            var books = _repo.GetAllItems();
            return Task.FromResult(books);
        }
    }
}
