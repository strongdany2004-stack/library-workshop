namespace Library.Lending;

internal readonly record struct LoanTerms(int MaxActive, int DurationDays);

internal static class LendingPolicy
{
    public static LoanTerms For(ReaderCategory category) => category switch
    {
        ReaderCategory.General => new LoanTerms(MaxActive: 3, DurationDays: 14),
        ReaderCategory.Student => new LoanTerms(MaxActive: 5, DurationDays: 21),
        _ => throw new ArgumentOutOfRangeException(nameof(category))
    };
}
