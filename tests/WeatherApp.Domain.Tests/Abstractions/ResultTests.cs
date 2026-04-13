using FluentAssertions;
using WeatherApp.Domain.Abstractions;
using Xunit;

namespace WeatherApp.Domain.Tests.Abstractions;

public class ResultTests
{
    [Fact]
    public void Ok_result_exposes_value_and_is_success()
    {
        var result = Result<int>.Ok(42);
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Fail_result_exposes_error_and_is_not_success()
    {
        var result = Result<int>.Fail(WeatherError.ServiceUnavailable);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(WeatherError.ServiceUnavailable);
    }

    [Fact]
    public void Accessing_value_on_failure_throws()
    {
        var result = Result<int>.Fail(WeatherError.NetworkError);
        var act = () => _ = result.Value;
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Map_transforms_value_on_success()
    {
        var mapped = Result<int>.Ok(21).Map(x => x * 2);
        mapped.IsSuccess.Should().BeTrue();
        mapped.Value.Should().Be(42);
    }

    [Fact]
    public void Map_propagates_error_without_invoking_function()
    {
        var invoked = false;
        var mapped = Result<int>.Fail(WeatherError.NetworkError)
            .Map<string>(_ => { invoked = true; return ""; });

        mapped.IsSuccess.Should().BeFalse();
        mapped.Error.Should().Be(WeatherError.NetworkError);
        invoked.Should().BeFalse();
    }

    [Fact]
    public void Match_invokes_onSuccess_branch_for_ok()
    {
        var output = Result<int>.Ok(7).Match(
            onSuccess: v => $"ok:{v}",
            onFailure: e => $"err:{e}");
        output.Should().Be("ok:7");
    }

    [Fact]
    public void Match_invokes_onFailure_branch_for_fail()
    {
        var output = Result<int>.Fail(WeatherError.InvalidResponse).Match(
            onSuccess: v => $"ok:{v}",
            onFailure: e => $"err:{e}");
        output.Should().Be("err:InvalidResponse");
    }
}
