namespace Library.Lending;

public enum ReaderCategory
{
    General,
    Student
}

public sealed record Loan(int ReaderId, int CopyId, DateOnly IssuedOn, DateOnly DueOn);

public interface ILoanStore
{
    bool IsOnLoan(int copyId);
    int CountActiveLoans(int readerId);
    void Add(Loan loan);
}
