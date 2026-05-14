using LibrarySystem.Application.Commands;
using LibrarySystem.Application.Commands.Handlers;
using LibrarySystem.Application.Models.Loan;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using Moq;
using NUnit.Framework;

namespace LibrarySystem.Application.Tests.Commands.Handlers
{
    [TestFixture]
    public class CreateLoanCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<ILoanRepository> _loanRepositoryMock;
        private CreateLoanCommandHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loanRepositoryMock = new Mock<ILoanRepository>();
            _unitOfWorkMock.Setup(u => u.LoansRepository).Returns(_loanRepositoryMock.Object);
            _handler = new CreateLoanCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ValidCommand_ReturnsLoanId()
        {
            // Arrange
            var command = new CreateLoanCommand
            {
                MemberId = 1,
                LoanItems = new List<LoanItemRequestModel>
                {
                    new LoanItemRequestModel { BookId = 1, Quantity = 2 },
                    new LoanItemRequestModel { BookId = 2, Quantity = 1 }
                }
            };

            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result, Is.EqualTo(1));
            _loanRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Loan>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_ValidCommand_CreatesLoanWithCorrectProperties()
        {
            // Arrange
            var command = new CreateLoanCommand
            {
                MemberId = 5,
                LoanItems = new List<LoanItemRequestModel>
                {
                    new LoanItemRequestModel { BookId = 3, Quantity = 4 }
                }
            };

            Loan capturedLoan = null;
            _loanRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Loan>()))
                .Callback<Loan>(l => capturedLoan = l);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(capturedLoan, Is.Not.Null);
            Assert.That(capturedLoan.MemberId, Is.EqualTo(5));
            Assert.That(capturedLoan.LoanItems, Has.Count.EqualTo(1));
            Assert.That(capturedLoan.LoanItems.First().BookId, Is.EqualTo(3));
            Assert.That(capturedLoan.LoanItems.First().Quantity, Is.EqualTo(4));
        }
    }
}
