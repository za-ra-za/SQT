// Models/Slide.cs
using System.Collections.Generic;
using Avalonia;
using System.Text.Json.Serialization;

namespace TacticalSketcherApp.Models;

public class Slide
{
    public string Name { get; set; } = "Слайд 1";
    public string? BackgroundImagePath { get; set; }
    public List<SerializableElement> Elements { get; set; } = new();
    public double Scale { get; set; } = 1.0;
    public Point Translate { get; set; } = new Point(0, 0);
    public bool ShowGrid { get; set; } = false;

    // Для сериализации элементов
    public Slide()
    {
    }

    public Slide(string name)
    {
        Name = name;
    }

    public void ClearElements()
    {
        Elements.Clear();
    }
}
