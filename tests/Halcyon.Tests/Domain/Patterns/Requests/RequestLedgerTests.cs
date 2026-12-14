using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Tests.Domain.Patterns.Requests;

public class RequestLedgerTests
{
    [Fact]
    public void Begin_NumbersRequestsFromOne()
    {
        var ledger = new RequestLedger();

        Assert.Equal([1L, 2L, 3L], [ledger.Begin(), ledger.Begin(), ledger.Begin()]);
    }

    [Fact]
    public void Failed_IsSilentForAFirstRequestThatIsTheFirstFailure()
    {
        var ledger = new RequestLedger();

        Assert.Equal(string.Empty, ledger.Failed(ledger.Begin()));
        Assert.Equal(1, ledger.Failures);
    }

    [Fact]
    public void Failed_CountsEarlierFailuresNotSuccesses()
    {
        var ledger = new RequestLedger();
        ledger.Failed(ledger.Begin());
        ledger.Begin();

        Assert.Equal(" (request 3, after 1 earlier failure)", ledger.Failed(ledger.Begin()));
        Assert.Equal(2, ledger.Failures);
    }

    [Fact]
    public async Task Failed_NumbersConcurrentFailuresOnceEach()
    {
        var ledger = new RequestLedger();

        await Task.WhenAll(Enumerable.Range(0, 200).Select(_ => Task.Run(() => ledger.Failed(ledger.Begin()))));

        Assert.Equal(200, ledger.Failures);
    }
}
