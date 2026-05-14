using LibrarySystem.Application.Queries;
using LibrarySystem.Application.Queries.Handlers;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using Moq;
using NUnit.Framework;

namespace LibrarySystem.Application.Tests.Queries.Handlers
{
    [TestFixture]
    public class GetAllLoansQueryHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<ILoanRepository> _loanRepositoryMock;
        private GetAllLoansQueryHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loanRepositoryMock = new Mock<ILoanRepository>();
            _unitOfWorkMock.Setup(u => u.LoansRepository).Returns(_loanRepositoryMock.Object);
            _handler = new GetAllLoansQueryHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ReturnsAllLoans()
        {
            // Arrange
            var loans = new List<Loan>
            {
                new Loan
                {
                    Id = 1,
                    MemberId = 1,
                    LoanItems = new List<LoanItem>
                    {
                        new LoanItem
                        {
                            BookId = 1,
                            Quantity = 2,
                            Book = new Book { Id = 1, Title = "The Hobbit", Price = 8.99m }
                        }
                    }
                },
                new Loan
                {
                    Id = 2,
                    MemberId = 2,
                    LoanItems = new List<LoanItem>()
                }
            };

            var query = new GetAllLoansQuery();
            _loanRepositoryMock.Setup(r => r.GetAllWithBooksAsync()).ReturnsAsync(loans);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count(), Is.EqualTo(2));
            Assert.That(result.First().Id, Is.EqualTo(1));
        }
    }
}
