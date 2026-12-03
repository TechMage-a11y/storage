using System;

namespace storage.Models;

public class DbResult<T>
{
    public bool IsSuccess { get; init; }
    public List<T> Data { get; init; } = new();
    public string ErrorMessage { get; init; } = "";

    public static DbResult<T> Ok(List<T> data) => new()
    {
        IsSuccess = true,
        Data = data
    };

    public static DbResult<T> Fail(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorMessage = errorMessage
    };
}