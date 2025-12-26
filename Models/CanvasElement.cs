// Models/CanvasElement.cs
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Controls.Shapes;

namespace TacticalSketcherApp.Models;

public enum ElementType
{
    Rectangle,
    Ellipse,
    Line,
    Curve,
    CurveArrow,
    Text,
    Image
}

public class CanvasElement
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public Control Visual { get; set; } // Сам визуальный элемент (Rectangle, Image и т.д.)
    public string Name { get; set; } // Удобное имя для отладки/логики
    public bool IsSelected { get; set; } = false; // Для выделения
    public bool IsVisible { get; set; } = true; // Видимость элемента
    public ElementType Type { get; set; } = ElementType.Rectangle;
    public string Layer { get; set; } = "Default";
    public string? SourcePath { get; set; } // Для изображений/маркерных иконок
    public string? TextContent { get; set; } // Для текстовых элементов
    public List<Point>? Points { get; set; } // Для кривых (и стрелок)
    public bool HasArrow { get; set; } = false;
    public double Rotation { get; set; } = 0;
    public double ScaleX { get; set; } = 1.0;
    public double ScaleY { get; set; } = 1.0;

    // Original stroke properties for selection highlighting
    public IBrush? OriginalStroke { get; set; }
    public double OriginalStrokeThickness { get; set; } = 1.0;

    public CanvasElement(Control visual, string name)
    {
        Visual = visual;
        Name = name;
    }

    // Метод для обновления визуального состояния, например, при выделении
    public void UpdateVisualState()
    {
        if (Visual is Shape shape)
        {
            // Store original properties if not already stored
            if (OriginalStroke == null)
            {
                OriginalStroke = shape.Stroke ?? new SolidColorBrush(Colors.Black);
                OriginalStrokeThickness = shape.StrokeThickness;
            }

            // Restore original properties
            shape.Stroke = OriginalStroke;
            shape.StrokeThickness = OriginalStrokeThickness;

            // Add selection highlight effect
            if (IsSelected)
            {
                // For lines/curves, temporarily increase thickness for selection indication
                if (Type == ElementType.Line || Type == ElementType.Curve)
                {
                    shape.StrokeThickness = Math.Max(OriginalStrokeThickness + 2, OriginalStrokeThickness * 1.5);
                }
                else
                {
                    // For other shapes, increase stroke thickness slightly for selection
                    shape.StrokeThickness = Math.Max(OriginalStrokeThickness + 1, 2);
                }
            }
            else
            {
                // Restore original thickness
                shape.StrokeThickness = OriginalStrokeThickness;
            }
        }
        else if (Visual is TextBlock textBlock)
        {
            textBlock.Foreground = IsSelected ? new SolidColorBrush(Color.FromRgb(0, 255, 255)) : Brushes.Black;
        }
        else if (Visual is TextBox textBox)
        {
            textBox.BorderBrush = IsSelected ? new SolidColorBrush(Color.FromRgb(0, 255, 255)) : Brushes.Transparent;
        }
        else if (Visual is Border border && border.Child is Avalonia.Controls.Image)
        {
            // Для изображений добавляем обводку через Border
            border.BorderBrush = IsSelected ? new SolidColorBrush(Color.FromRgb(0, 255, 255)) : Brushes.Transparent;
            border.BorderThickness = IsSelected ? new Thickness(2) : new Thickness(0);
        }
        else if (Visual is Avalonia.Controls.Image image)
        {
            // Для изображений без Border добавляем эффект выделения через Opacity
            image.Opacity = IsSelected ? 0.9 : 1.0;
        }
    }

    public void SetVisible(bool isVisible)
    {
        Visual.IsVisible = isVisible;
        IsVisible = isVisible;
    }

    // Свойства для позиционирования
    public Point Position
    {
        get => new Point(Canvas.GetLeft(Visual), Canvas.GetTop(Visual));
        set
        {
            Canvas.SetLeft(Visual, value.X);
            Canvas.SetTop(Visual, value.Y);
        }
    }

    public Size Size
    {
        get
        {
            if (Visual is Shape shape)
            {
                return new Size(shape.Width, shape.Height);
            }
            return new Size(Visual.Width, Visual.Height);
        }
        set
        {
            Visual.Width = value.Width;
            Visual.Height = value.Height;
        }
    }

    // Метод для проверки, содержит ли элемент точку
    public bool ContainsPoint(Point point)
    {
        var bounds = new Rect(Position, Size);
        return bounds.Contains(point);
    }

    /// <summary>
    /// Создает глубокую копию элемента (для паттерна Memento)
    /// </summary>
    public CanvasElement Clone()
    {
        return new CanvasElement(Visual, Name)
        {
            Id = Guid.NewGuid().ToString(), // Новый ID для клона
            Type = Type,
            Layer = Layer,
            Position = Position,
            Size = Size,
            IsSelected = false, // Клон не выделен
            IsVisible = IsVisible,
            Points = Points != null ? new List<Point>(Points) : null,
            HasArrow = HasArrow,
            Rotation = Rotation,
            ScaleX = ScaleX,
            ScaleY = ScaleY,
            OriginalStroke = OriginalStroke,
            OriginalStrokeThickness = OriginalStrokeThickness
        };
    }
}