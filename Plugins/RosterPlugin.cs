using System;
using System.Collections.ObjectModel;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.ViewModels;
using Avalonia.Controls;
using Avalonia.Layout;

namespace TacticalSketcherApp.Plugins;

/// <summary>
/// Демо-плагин для управления ростером команды
/// </summary>
public class RosterPlugin : IPlugin
{
    public string Id => "RosterPlugin";
    public string Name => "Управление ростером";
    public string Version => "1.0.0";
    public string Description => "Плагин для управления составом команды и отрядами";

    private RosterViewModel? _rosterViewModel;
    private UserControl? _rosterView;

    public void Initialize(IPluginContext context)
    {
        // Создаем ViewModel для ростера
        _rosterViewModel = new RosterViewModel();

        // Создаем простое представление (в реальном приложении использовался бы RosterView.axaml)
        _rosterView = CreateSimpleRosterView();

        Console.WriteLine($"Плагин {Name} v{Version} инициализирован");
    }

    public void Shutdown()
    {
        _rosterViewModel = null;
        _rosterView = null;
        Console.WriteLine($"Плагин {Name} выгружен");
    }

    public RosterViewModel? GetRosterViewModel() => _rosterViewModel;
    public UserControl? GetRosterView() => _rosterView;

    private UserControl CreateSimpleRosterView()
    {
        var view = new UserControl();
        var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(10) };

        // Заголовок
        var title = new TextBlock
        {
            Text = "Ростер команды",
            FontSize = 18,
            FontWeight = Avalonia.Media.FontWeight.Bold,
            Margin = new Avalonia.Thickness(0, 0, 0, 10)
        };
        stackPanel.Children.Add(title);

        // Кнопки управления
        var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Avalonia.Thickness(0, 0, 0, 10) };

        var addPlayerButton = new Button { Content = "Добавить игрока", Margin = new Avalonia.Thickness(0, 0, 5, 0) };
        addPlayerButton.Click += (s, e) => _rosterViewModel?.TryAddPlayer();
        buttonPanel.Children.Add(addPlayerButton);

        var addSquadButton = new Button { Content = "Добавить отряд" };
        addSquadButton.Click += (s, e) => _rosterViewModel?.TryAddSquad();
        buttonPanel.Children.Add(addSquadButton);

        stackPanel.Children.Add(buttonPanel);

        // Список игроков (упрощенное представление)
        var playersList = new ListBox { Height = 200 };
        if (_rosterViewModel != null)
        {
            playersList.ItemsSource = _rosterViewModel.Players;
            // TODO: Добавить шаблон для отображения игроков
        }
        stackPanel.Children.Add(playersList);

        // Сообщение об ошибках
        if (_rosterViewModel != null)
        {
            var errorText = new TextBlock
            {
                Text = _rosterViewModel.ErrorMessage,
                Foreground = Avalonia.Media.Brushes.Red,
                Margin = new Avalonia.Thickness(0, 10, 0, 0)
            };

            // Привязка к изменению ErrorMessage
            _rosterViewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(RosterViewModel.ErrorMessage))
                {
                    errorText.Text = _rosterViewModel.ErrorMessage;
                }
            };

            stackPanel.Children.Add(errorText);
        }

        var scrollViewer = new ScrollViewer { Content = stackPanel };
        view.Content = scrollViewer;

        return view;
    }

}
