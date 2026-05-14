using LibrarySystem.Application.Models.Fine;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Queries.Handlers
{
    public class GetAllFinesQueryHandler : IRequestHandler<GetAllFinesQuery, IEnumerable<FineResponseModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetAllFinesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<FineResponseModel>> Handle(GetAllFinesQuery request, CancellationToken cancellationToken)
        {
            var dbFines = await _unitOfWork.FineRepository.GetAllAsync();

            return dbFines.Select(f => new FineResponseModel
            {
                Id = f.Id,
                Amount = f.Amount,
                IsSuccessful = f.IsSuccessful,
                PaymentMethod = f.PaymentMethod,
                MemberId = f.MemberId
            });
        }
    }
}
