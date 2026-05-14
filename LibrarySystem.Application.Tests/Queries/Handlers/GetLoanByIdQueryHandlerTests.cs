using LibrarySystem.Application.Queries;
using LibrarySystem.Application.Queries.Handlers;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using Moq;
using NUnit.Framework;

namespace LibrarySystem.Application.Tests.Queries.Handlers
{
    [TestFixture]
    public class GetLoanByIdQueryHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<ILoanRepository> _loanRepositoryMock;
        private GetLoanByIdQueryHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loanRepositoryMock = new Mock<ILoanRepository>();
            _unitOfWorkMock.Setup(u => u.LoansRepository).Returns(_loanRepositoryMock.Object);
            _handler = new GetLoanByIdQueryHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ExistingLoan_ReturnsLoanResponseModel()
        {
            // Arrange
            var loan = new Loan
            {
                Id = 1,
                MemberId = 5,
                LoanItems = new List<LoanItem>
                {
                    new LoanItem
                    {
                        BookId = 10,
                        Quantity = 2,
                        Book = new Book { Id = 10, Title = "Dune", Price = 12.99m }
                    }
                }
            };

            var query = new GetLoanByIdQuery(1);
            _loanRepositoryMock.Setup(r => r.GetLoanWithBooksAsync(1)).ReturnsAsync(loan);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(1));
            Assert.That(result.MemberId, Is.EqualTo(5));
            Assert.That(result.Books, Has.Count.EqualTo(1));
            Assert.That(result.Books.First().Title, Is.EqualTo("Dune"));
        }

        [Test]
        public async Task Handle_NonExistingLoan_ReturnsEmptyModel()
        {
            // Arrange
            var query = new GetLoanByIdQuery(999);
            _loanRepositoryMock.Setup(r => r.GetLoanWithBooksAsync(999)).ReturnsAsync((Loan)null);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(0));
        }
    }
}
