using System.Diagnostics;
using System.Globalization;
using Library.Lending;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const int runs = 5;
const int operations = 100_000;
var service = new LoanService(new BenchStore());
var date = new DateOnly(2026, 12, 1);

RunBatch(10_000);
var samples = new double[runs];
int checksum = 0;
for (int index = 0; index < runs; index++)
{
    var timer = Stopwatch.StartNew();
    checksum = RunBatch(operations);
    timer.Stop();
    samples[index] = timer.Elapsed.TotalMilliseconds;
}
Array.Sort(samples);
Console.WriteLine($"Duration for {operations:N0} Issue operations, {runs} runs");
Console.WriteLine($"Samples, ms: {string.Join(", ", samples.Select(ms => ms.ToString("F2")))}");
Console.WriteLine($"Median, ms: {samples[runs / 2]:F2}; checksum: {checksum}");

int RunBatch(int count)
{
    int sum = 0;
    for (int i = 0; i < count; i++)
    {
        var loan = service.Issue(1, i + 1, ReaderCategory.General, date);
        sum += loan.DueOn.Day;
    }
    return sum;
}

file sealed class BenchStore : ILoanStore
{
    public bool IsOnLoan(int copyId) => false;
    public int CountActiveLoans(int readerId) => 0;
    public void Add(Loan loan) { }
}
