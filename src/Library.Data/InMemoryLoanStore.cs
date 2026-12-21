using Library.Lending;

namespace Library.Data;

// An in-memory adapter for the project structure demonstration.
public sealed class InMemoryLoanStore : ILoanStore
{
    private readonly List<Loan> loans = [];

    public bool IsOnLoan(int copyId) => loans.Exists(loan => loan.CopyId == copyId);

    public int CountActiveLoans(int readerId) => loans.Count(loan => loan.ReaderId == readerId);

    public void Add(Loan loan) => loans.Add(loan);
}
