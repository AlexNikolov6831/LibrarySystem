using LibrarySystem.Application.Models.Fine;
using LibrarySystem.Domain.Interfaces;
using MediatR;

namespace LibrarySystem.Application.Queries.Handlers
{
    public class GetFineByIdQueryHandler : IRequestHandler<GetFineByIdQuery, FineResponseModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetFineByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FineResponseModel> Handle(GetFineByIdQuery request, CancellationToken cancellationToken)
        {
            var dbFine = await _unitOfWork.FineRepository.GetByIdAsync(request.Id);

            var result = new FineResponseModel();

            if (dbFine != null)
            {
                result.Id = dbFine.Id;
                result.Amount = dbFine.Amount;
                result.IsSuccessful = dbFine.IsSuccessful;
                result.PaymentMethod = dbFine.PaymentMethod;
                result.MemberId = dbFine.MemberId;
            }

            return result;
        }
    }
}
