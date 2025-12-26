using System;

namespace TacticalSketcherApp.Exceptions;

/// <summary>
/// Исключение операций с файлами
/// </summary>
public class FileOperationException : TacticalSketcherException
{
    public string FilePath { get; }
    public string Operation { get; }

    public FileOperationException(string operation, string filePath)
        : base($"Ошибка {operation} файла: {filePath}")
    {
        Operation = operation;
        FilePath = filePath;
    }

    public FileOperationException(string operation, string filePath, string message)
        : base(message)
    {
        Operation = operation;
        FilePath = filePath;
    }

    public FileOperationException(string operation, string filePath, string message, Exception innerException)
        : base(message, innerException)
    {
        Operation = operation;
        FilePath = filePath;
    }
}


