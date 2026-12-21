namespace Library.Lending;

public sealed class LoanService(ILoanStore store)
{
    public Loan Issue(int readerId, int copyId, ReaderCategory category, DateOnly date)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(readerId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(copyId);

        if (store.IsOnLoan(copyId))
            throw new InvalidOperationException("Экземпляр уже выдан.");

        var terms = LendingPolicy.For(category);
        if (store.CountActiveLoans(readerId) >= terms.MaxActive)
            throw new InvalidOperationException("Достигнут лимит активных выдач.");

        var loan = new Loan(readerId, copyId, date, date.AddDays(terms.DurationDays));
        store.Add(loan);
        return loan;
    }
}
