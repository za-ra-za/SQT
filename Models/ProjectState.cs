using System.Collections.Generic;
using System.Linq;

namespace TacticalSketcherApp.Models;

public class SerializableElement
{
    public string Type { get; set; } = "Rectangle";
    public string Layer { get; set; } = "Default";
    public double Left { get; set; }
    public double Top { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public string? Fill { get; set; }
    public string? Stroke { get; set; }
    public double StrokeThickness { get; set; } = 1;
    public string? Text { get; set; }
    public string? SourcePath { get; set; }
    public double Rotation { get; set; }
    public double ScaleX { get; set; } = 1;
    public double ScaleY { get; set; } = 1;
    public List<double>? Points { get; set; } // для кривых линий (x1,y1,x2,y2,...)
    public bool HasArrow { get; set; } // для кривых со стрелкой
    public double? FontSize { get; set; } // для текста
}

// Устаревший формат для совместимости
public class ProjectState
{
    public string? BackgroundPath { get; set; }
    public double TranslateX { get; set; }
    public double TranslateY { get; set; }
    public double Scale { get; set; } = 1;
    public List<SerializableElement> Elements { get; set; } = new();
}

// Новый формат с поддержкой слайдов
public class SlideProjectState
{
    public string Name { get; set; } = "Новый проект";
    public string ProjectName { get; set; } = "Новый проект"; // Для обратной совместимости
    public List<SlideData> Slides { get; set; } = new();
    public int CurrentSlideIndex { get; set; } = 0;
    public string? SharedBackgroundPath { get; set; } // общая карта для всех слайдов

    /// <summary>
    /// Создает глубокую копию проекта (для паттерна Memento)
    /// </summary>
    public SlideProjectState Clone()
    {
        return new SlideProjectState
        {
            Name = Name,
            ProjectName = ProjectName,
            Slides = Slides.Select(s => s.Clone()).ToList(),
            CurrentSlideIndex = CurrentSlideIndex,
            SharedBackgroundPath = SharedBackgroundPath
        };
    }
}

public class SlideData
{
    public string Name { get; set; } = "Слайд";
    public string? BackgroundImagePath { get; set; } // индивидуальная карта для слайда
    public string? ThumbnailPath { get; set; } // путь к миниатюре
    public double Scale { get; set; } = 1.0;
    public double TranslateX { get; set; } = 0;
    public double TranslateY { get; set; } = 0;
    public bool ShowGrid { get; set; } = false;
    public List<SerializableElement> Elements { get; set; } = new();
    public System.Collections.ObjectModel.ObservableCollection<CanvasElement> CanvasElements { get; set; } = new();

    /// <summary>
    /// Создает глубокую копию слайда (для паттерна Memento)
    /// </summary>
    public SlideData Clone()
    {
        return new SlideData
        {
            Name = Name,
            BackgroundImagePath = BackgroundImagePath,
            ThumbnailPath = ThumbnailPath,
            Scale = Scale,
            TranslateX = TranslateX,
            TranslateY = TranslateY,
            ShowGrid = ShowGrid,
            Elements = new List<SerializableElement>(Elements),
            CanvasElements = new System.Collections.ObjectModel.ObservableCollection<CanvasElement>(
                CanvasElements.Select(e => e.Clone()))
        };
    }
}

