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
    public class UpdateLoanCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<ILoanRepository> _loanRepositoryMock;
        private UpdateLoanCommandHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loanRepositoryMock = new Mock<ILoanRepository>();
            _unitOfWorkMock.Setup(u => u.LoansRepository).Returns(_loanRepositoryMock.Object);
            _handler = new UpdateLoanCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ExistingLoan_UpdatesAndReturnsId()
        {
            // Arrange
            var existingLoan = new Loan
            {
                Id = 1,
                MemberId = 1,
                LoanItems = new List<LoanItem>()
            };

            var command = new UpdateLoanCommand
            {
                Id = 1,
                MemberId = 2,
                LoanItems = new List<LoanItemRequestModel>
                {
                    new LoanItemRequestModel { BookId = 5, Quantity = 3 }
                }
            };

            _loanRepositoryMock.Setup(r => r.GetLoanWithBooksAsync(1))
                .ReturnsAsync(existingLoan);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result, Is.EqualTo(1));
            Assert.That(existingLoan.MemberId, Is.EqualTo(2));
            _loanRepositoryMock.Verify(r => r.Update(existingLoan), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public void Handle_NonExistingLoan_ThrowsException()
        {
            // Arrange
            var command = new UpdateLoanCommand { Id = 999, MemberId = 1, LoanItems = new List<LoanItemRequestModel>() };
            _loanRepositoryMock.Setup(r => r.GetLoanWithBooksAsync(999)).ReturnsAsync((Loan)null);

            // Act & Assert
            Assert.ThrowsAsync<Exception>(async () => await _handler.Handle(command, CancellationToken.None));
        }
    }
}
