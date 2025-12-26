using System;

namespace TacticalSketcherApp.Exceptions;

/// <summary>
/// Базовое исключение для приложения Tactical Sketcher
/// </summary>
public class TacticalSketcherException : Exception
{
    public TacticalSketcherException() : base() { }

    public TacticalSketcherException(string message) : base(message) { }

    public TacticalSketcherException(string message, Exception innerException)
        : base(message, innerException) { }
}


