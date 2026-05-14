using LibrarySystem.Application.Commands;
using LibrarySystem.Application.Commands.Handlers;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Interfaces;
using Moq;
using NUnit.Framework;

namespace LibrarySystem.Application.Tests.Commands.Handlers
{
    [TestFixture]
    public class DeleteLoanCommandHandlerTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<ILoanRepository> _loanRepositoryMock;
        private DeleteLoanCommandHandler _handler;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loanRepositoryMock = new Mock<ILoanRepository>();
            _unitOfWorkMock.Setup(u => u.LoansRepository).Returns(_loanRepositoryMock.Object);
            _handler = new DeleteLoanCommandHandler(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task Handle_ExistingLoan_DeletesAndReturnsTrue()
        {
            // Arrange
            var existingLoan = new Loan { Id = 1, MemberId = 1 };
            var command = new DeleteLoanCommand(1);

            _loanRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingLoan);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result, Is.True);
            _loanRepositoryMock.Verify(r => r.Delete(existingLoan), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_NonExistingLoan_ReturnsFalse()
        {
            // Arrange
            var command = new DeleteLoanCommand(999);
            _loanRepositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Loan)null);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.That(result, Is.False);
            _loanRepositoryMock.Verify(r => r.Delete(It.IsAny<Loan>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Never);
        }
    }
}
