using Halcyon.Application.Failures;

namespace Halcyon.Tests.Application.Failures;

public class FailureMessageTests
{
    [Fact]
    public void From_CarriesTheExceptionMessage()
    {
        var message = FailureMessage.From(new InvalidOperationException("boom"));

        Assert.Equal("boom", message.Text);
        Assert.Equal("boom", message.ToString());
    }

    [Fact]
    public void From_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => FailureMessage.From(null!));

    [Fact]
    public void Messages_AreComparedByText() =>
        Assert.Equal(FailureMessage.From(new Exception("same")), FailureMessage.From(new ArgumentException("same")));

    [Fact]
    public void FailureLayout_FormatsThroughTheMessage() =>
        Assert.Equal("error: boom", FailureLayout.Error.Format(new Exception("boom")));

    [Fact]
    public void From_ADoubleFailure_WordsBothCauses()
    {
        var doubled = new DoubleFailureException(new InvalidOperationException("run broke"), new IOException("report broke"));

        Assert.Equal("run broke (and handling it failed: report broke)", FailureMessage.From(doubled).Text);
    }
}
