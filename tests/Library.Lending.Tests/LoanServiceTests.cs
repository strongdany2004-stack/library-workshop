using Library.Lending;
using Moq;
using Xunit;

namespace Library.Lending.Tests;

public sealed class LoanServiceTests
{
    private static readonly DateOnly Date = new(2026, 12, 1);

    [Theory]
    [InlineData(ReaderCategory.General, 2, 14)]
    [InlineData(ReaderCategory.Student, 4, 21)]
    public void IssuesLoanOneBelowLimit(ReaderCategory category, int activeLoans, int expectedDays)
    {
        var store = new Mock<ILoanStore>(MockBehavior.Strict);
        store.Setup(repository => repository.IsOnLoan(7)).Returns(false);
        store.Setup(repository => repository.CountActiveLoans(1)).Returns(activeLoans);
        store.Setup(repository => repository.Add(It.IsAny<Loan>()));
        var service = new LoanService(store.Object);

        var loan = service.Issue(1, 7, category, Date);

        Assert.Equal(new Loan(1, 7, Date, Date.AddDays(expectedDays)), loan);
        store.Verify(repository => repository.Add(loan), Times.Once);
    }

    [Fact]
    public void RefusesCopyAlreadyOnLoan()
    {
        var store = new Mock<ILoanStore>(MockBehavior.Strict);
        store.Setup(repository => repository.IsOnLoan(7)).Returns(true);
        var service = new LoanService(store.Object);

        var error = Assert.Throws<InvalidOperationException>(
            () => service.Issue(1, 7, ReaderCategory.General, Date));

        Assert.Equal("Экземпляр уже выдан.", error.Message);
        store.Verify(repository => repository.Add(It.IsAny<Loan>()), Times.Never);
    }

    [Theory]
    [InlineData(ReaderCategory.General, 3)]
    [InlineData(ReaderCategory.Student, 5)]
    public void RefusesReaderAtLimit(ReaderCategory category, int activeLoans)
    {
        var store = new Mock<ILoanStore>(MockBehavior.Strict);
        store.Setup(repository => repository.IsOnLoan(7)).Returns(false);
        store.Setup(repository => repository.CountActiveLoans(1)).Returns(activeLoans);
        var service = new LoanService(store.Object);

        var error = Assert.Throws<InvalidOperationException>(
            () => service.Issue(1, 7, category, Date));

        Assert.Equal("Достигнут лимит активных выдач.", error.Message);
        store.Verify(repository => repository.Add(It.IsAny<Loan>()), Times.Never);
    }

    [Theory]
    [InlineData(0, 7, "readerId")]
    [InlineData(1, -1, "copyId")]
    public void ValidatesIdentifiersBeforeAccessingStore(int readerId, int copyId, string parameter)
    {
        var store = new Mock<ILoanStore>(MockBehavior.Strict);
        var service = new LoanService(store.Object);

        var error = Assert.Throws<ArgumentOutOfRangeException>(
            () => service.Issue(readerId, copyId, ReaderCategory.General, Date));

        Assert.Equal(parameter, error.ParamName);
        store.VerifyNoOtherCalls();
    }

    [Fact]
    public void RefusesUndefinedReaderCategory()
    {
        var store = new Mock<ILoanStore>(MockBehavior.Strict);
        store.Setup(repository => repository.IsOnLoan(7)).Returns(false);
        var service = new LoanService(store.Object);

        var error = Assert.Throws<ArgumentOutOfRangeException>(
            () => service.Issue(1, 7, (ReaderCategory)99, Date));

        Assert.Equal("category", error.ParamName);
        store.Verify(repository => repository.Add(It.IsAny<Loan>()), Times.Never);
    }
}
