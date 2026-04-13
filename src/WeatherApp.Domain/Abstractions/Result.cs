namespace WeatherApp.Domain.Abstractions;

public sealed class Result<T>
{
    private readonly T? _value;

    private Result(bool isSuccess, T? value, WeatherError? error)
    {
        IsSuccess = isSuccess;
        _value = value;
        Error = error;
    }

    public bool IsSuccess { get; }
    public WeatherError? Error { get; }

    public T Value =>
        IsSuccess
            ? _value!
            : throw new InvalidOperationException("Cannot access Value on a failed Result.");

    public static Result<T> Ok(T value) => new(true, value, null);
    public static Result<T> Fail(WeatherError error) => new(false, default, error);

    public Result<U> Map<U>(Func<T, U> map) =>
        IsSuccess ? Result<U>.Ok(map(_value!)) : Result<U>.Fail(Error!.Value);

    public U Match<U>(Func<T, U> onSuccess, Func<WeatherError, U> onFailure) =>
        IsSuccess ? onSuccess(_value!) : onFailure(Error!.Value);
}
