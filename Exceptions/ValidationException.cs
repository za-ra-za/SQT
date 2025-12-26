using System;
using System.Collections.Generic;

namespace TacticalSketcherApp.Exceptions;

/// <summary>
/// Исключение валидации данных
/// </summary>
public class ValidationException : TacticalSketcherException
{
    public IReadOnlyDictionary<string, List<string>> Errors { get; }

    public ValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, List<string>>();
    }

    public ValidationException(IReadOnlyDictionary<string, List<string>> errors)
        : base("Ошибка валидации данных")
    {
        Errors = errors;
    }

    public ValidationException(string message, IReadOnlyDictionary<string, List<string>> errors)
        : base(message)
    {
        Errors = errors;
    }

    public ValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
        Errors = new Dictionary<string, List<string>>();
    }
}


