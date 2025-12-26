using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Avalonia.Media;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.ViewModels;
using TacticalSketcherApp.Constants;
using TacticalSketcherApp.Exceptions;

namespace TacticalSketcherApp.ViewModels;

/// <summary>
/// ViewModel для управления ростером команды
/// </summary>
public class RosterViewModel : ViewModelBase, INotifyDataErrorInfo
{
    private RosterData _rosterData;
    private Player? _selectedPlayer;
    private Squad? _selectedSquad;
    private readonly Dictionary<string, List<string>> _errors = new();
    private bool _isColorPickerVisible;
    private Color _selectedColor = Colors.LightGray;
    private string _errorMessage = string.Empty;

    public RosterData RosterData
    {
        get => _rosterData;
        set => SetProperty(ref _rosterData, value);
    }

    public ObservableCollection<Player> Players => _rosterData.Players;
    public ObservableCollection<Squad> Squads => _rosterData.Squads;

    private bool _isOperationInProgress;
    public bool IsOperationInProgress
    {
        get => _isOperationInProgress;
        private set => SetProperty(ref _isOperationInProgress, value);
    }

    public Player? SelectedPlayer
    {
        get => _selectedPlayer;
        set
        {
            if (SetProperty(ref _selectedPlayer, value))
            {
                // Очищаем ошибки при смене выбранного игрока
                ClearErrors();
            }
        }
    }

    public Squad? SelectedSquad
    {
        get => _selectedSquad;
        set
        {
            if (SetProperty(ref _selectedSquad, value))
            {
                // Очищаем ошибки при смене выбранного отряда
                ClearErrors();
            }
        }
    }

    public bool IsColorPickerVisible
    {
        get => _isColorPickerVisible;
        set => SetProperty(ref _isColorPickerVisible, value);
    }

    public Color SelectedColor
    {
        get => _selectedColor;
        set => SetProperty(ref _selectedColor, value);
    }

    public Squad? ColorPickerTarget { get; set; }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    // Команды
    public RelayCommand AddPlayerCommand { get; private set; } = null!;
    public RelayCommand<Player> RemovePlayerCommand { get; private set; } = null!;
    public RelayCommand<Player> EditPlayerCommand { get; private set; } = null!;
    public RelayCommand AddSquadCommand { get; private set; } = null!;
    public RelayCommand<Squad> RemoveSquadCommand { get; private set; } = null!;
    public RelayCommand<Squad> ChangeSquadColorCommand { get; private set; } = null!;
    public RelayCommand<Color> SelectColorCommand { get; private set; } = null!;
    public RelayCommand CloseColorPickerCommand { get; private set; } = null!;

    // Свойства для перетаскивания
    private Squad? _draggedSquad;
    private double _dragOffsetX;
    private double _dragOffsetY;

    public Squad? DraggedSquad
    {
        get => _draggedSquad;
        set => SetProperty(ref _draggedSquad, value);
    }

    // Список доступных цветов
    public Color[] AvailableColors { get; } = new[]
    {
        Colors.Red, Colors.Blue, Colors.Green, Colors.Yellow,
        Colors.Purple, Colors.Orange, Colors.Pink, Colors.Cyan,
        Colors.LightGray, Colors.DarkGray, Colors.Black, Colors.White
    };

    public RosterViewModel()
    {
        _rosterData = new RosterData();
        InitializeCommands();
        CreateSampleData();
    }

    private void InitializeCommands()
    {
        AddPlayerCommand = new RelayCommand(() =>
        {
            Console.WriteLine("👤 AddPlayerCommand вызвана в RosterViewModel");
            try
            {
                AddNewPlayer();
                Console.WriteLine($"✅ Игрок добавлен, всего игроков: {Players.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка добавления игрока: {ex.Message}");
            }
        }, () => true); // Добавляем CanExecute для диагностики

        RemovePlayerCommand = new RelayCommand<Player>(player =>
        {
            if (player != null)
            {
                Console.WriteLine($"🗑️ RemovePlayerCommand: удаление игрока {player.Name}");
                Players.Remove(player);
                Console.WriteLine($"✅ Игрок удален, осталось игроков: {Players.Count}");
            }
        });

        EditPlayerCommand = new RelayCommand<Player>(player =>
        {
            Console.WriteLine($"✏️ EditPlayerCommand: редактирование игрока {player?.Name}");
            SelectedPlayer = player;
        });

        AddSquadCommand = new RelayCommand(() =>
        {
            Console.WriteLine("🏁 AddSquadCommand вызвана в RosterViewModel");
            try
            {
                AddNewSquad();
                Console.WriteLine($"✅ Отряд добавлен, всего отрядов: {Squads.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка добавления отряда: {ex.Message}");
            }
        });
        RemoveSquadCommand = new RelayCommand<Squad>(squad =>
        {
            if (squad != null)
                Squads.Remove(squad);
        });
        ChangeSquadColorCommand = new RelayCommand<Squad>(squad =>
        {
            if (squad != null)
            {
                ColorPickerTarget = squad;
                IsColorPickerVisible = true;
            }
        });

        SelectColorCommand = new RelayCommand<Color>(color =>
        {
            if (ColorPickerTarget != null)
            {
                ColorPickerTarget.BorderColor = color;
                IsColorPickerVisible = false;
                ColorPickerTarget = null;
            }
        });

        CloseColorPickerCommand = new RelayCommand(() =>
        {
            IsColorPickerVisible = false;
            ColorPickerTarget = null;
        });
    }

    private void AddNewPlayer()
    {
        try
        {
            var player = new Player
            {
                Name = GenerateUniquePlayerName(),
                SquadName = Squads.FirstOrDefault()?.Name ?? "Без отряда",
                Role = PlayerRole.Damage,
                SquadColor = Squads.FirstOrDefault()?.BorderColor ?? Colors.LightGray
            };

            // Валидируем перед добавлением
            var errors = new List<string>();
            ValidatePlayerName(player.Name, errors);
            ValidateSquadNameForPlayer(player.SquadName, errors);

            if (errors.Any())
            {
                // TODO: Показать пользователю ошибки валидации
                Console.WriteLine($"Ошибки валидации игрока: {string.Join(", ", errors)}");
                return;
            }

            Players.Add(player);
            SelectedPlayer = player;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка добавления игрока: {ex.Message}");
        }
    }

    private void AddNewSquad()
    {
        try
        {
            var squad = new Squad
            {
                Name = GenerateUniqueSquadName(),
                BorderColor = Colors.LightGray,
                X = 100 + (Squads.Count * 50), // Располагаем блоки с отступом
                Y = 100 + (Squads.Count * 50)
            };

            // Валидируем перед добавлением
            var errors = new List<string>();
            ValidateSquadName(squad.Name, errors);

            if (errors.Any())
            {
                Console.WriteLine($"Ошибки валидации отряда: {string.Join(", ", errors)}");
                return;
            }

            Squads.Add(squad);
            SelectedSquad = squad;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка добавления отряда: {ex.Message}");
        }
    }

    private string GenerateUniquePlayerName()
    {
        var baseName = "Игрок";
        var counter = 1;
        var name = $"{baseName} {counter}";

        while (Players.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            counter++;
            name = $"{baseName} {counter}";
        }

        return name;
    }

    private string GenerateUniqueSquadName()
    {
        var baseName = "Отряд";
        var counter = 1;
        var name = $"{baseName} {counter}";

        while (Squads.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            counter++;
            name = $"{baseName} {counter}";
        }

        return name;
    }

    private void CreateSampleData()
    {
        // Создаем примерных игроков
        var player1 = new Player
        {
            Name = "ShadowStrike",
            SquadName = "Alpha",
            Role = PlayerRole.Captain,
            SquadColor = Colors.Red
        };

        var player2 = new Player
        {
            Name = "FireBlaze",
            SquadName = "Alpha",
            Role = PlayerRole.Damage,
            SquadColor = Colors.Red
        };

        var player3 = new Player
        {
            Name = "IceShield",
            SquadName = "Bravo",
            Role = PlayerRole.Tank,
            SquadColor = Colors.Blue
        };

        Players.Add(player1);
        Players.Add(player2);
        Players.Add(player3);

        // Создаем отряды
        var squad1 = new Squad
        {
            Name = "Alpha",
            BorderColor = Colors.Red,
            X = 100,
            Y = 100
        };
        squad1.Players.Add(player1);
        squad1.Players.Add(player2);

        var squad2 = new Squad
        {
            Name = "Bravo",
            BorderColor = Colors.Blue,
            X = 300,
            Y = 100
        };
        squad2.Players.Add(player3);

        Squads.Add(squad1);
        Squads.Add(squad2);
    }

    /// <summary>
    /// Синхронизировать цвета отрядов с цветами игроков
    /// </summary>
    public void SyncSquadColors()
    {
        foreach (var squad in Squads)
        {
            var firstPlayer = squad.Players.FirstOrDefault();
            if (firstPlayer != null)
            {
                squad.BorderColor = firstPlayer.SquadColor;
            }
        }
    }

    /// <summary>
    /// Начать перетаскивание отряда
    /// </summary>
    public void StartDrag(Squad squad, double mouseX, double mouseY)
    {
        DraggedSquad = squad;
        _dragOffsetX = mouseX - squad.X;
        _dragOffsetY = mouseY - squad.Y;
    }

    /// <summary>
    /// Обновить позицию при перетаскивании
    /// </summary>
    public void UpdateDragPosition(double mouseX, double mouseY)
    {
        if (DraggedSquad != null)
        {
            DraggedSquad.X = mouseX - _dragOffsetX;
            DraggedSquad.Y = mouseY - _dragOffsetY;
        }
    }

    /// <summary>
    /// Завершить перетаскивание
    /// </summary>
    public void EndDrag()
    {
        DraggedSquad = null;
    }

    #region INotifyDataErrorInfo Implementation

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public bool HasErrors => _errors.Any();

    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
        {
            return _errors.Values.SelectMany(errors => errors);
        }

        return _errors.TryGetValue(propertyName, out var errors) ? errors : Enumerable.Empty<string>();
    }

    private void ValidateProperty(string propertyName, object value)
    {
        var errors = new List<string>();

        switch (propertyName)
        {
            case "Player.Name":
                ValidatePlayerName(value as string, errors);
                break;
            case "Squad.Name":
                ValidateSquadName(value as string, errors);
                break;
            case "Player.SquadName":
                ValidateSquadNameForPlayer(value as string, errors);
                break;
        }

        SetErrors(propertyName, errors);
    }

    public void ValidateAll()
    {
        // Валидируем всех игроков
        foreach (var player in Players)
        {
            ValidatePlayer(player);
        }

        // Валидируем все отряды
        foreach (var squad in Squads)
        {
            ValidateSquad(squad);
        }
    }

    private void ValidatePlayer(Player player)
    {
        var nameErrors = new List<string>();
        ValidatePlayerName(player.Name, nameErrors);
        SetErrors($"{nameof(Player)}_{player.Id}_{nameof(Player.Name)}", nameErrors);

        var squadErrors = new List<string>();
        ValidateSquadNameForPlayer(player.SquadName, squadErrors);
        SetErrors($"{nameof(Player)}_{player.Id}_{nameof(Player.SquadName)}", squadErrors);
    }

    private void ValidateSquad(Squad squad)
    {
        var errors = new List<string>();
        ValidateSquadName(squad.Name, errors);
        SetErrors($"{nameof(Squad)}_{squad.Id}_{nameof(Squad.Name)}", errors);
    }

    private void ValidateSquadNameForPlayer(string? squadName, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(squadName))
        {
            errors.Add("Необходимо указать отряд для игрока");
        }
        else if (!Squads.Any(s => s.Name.Equals(squadName, StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add("Указанный отряд не существует");
        }
    }

    private void ValidatePlayerName(string? name, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("Имя игрока не может быть пустым");
        }
        else if (name.Length > RosterConstants.MaxPlayerNameLength)
        {
            errors.Add($"Имя игрока не может превышать {RosterConstants.MaxPlayerNameLength} символов");
        }
        else if (Players.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && p != SelectedPlayer))
        {
            errors.Add("Игрок с таким именем уже существует");
        }
    }

    private void ValidateSquadName(string? name, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("Название отряда не может быть пустым");
        }
        else if (name.Length > RosterConstants.MaxSquadNameLength)
        {
            errors.Add($"Название отряда не может превышать {RosterConstants.MaxSquadNameLength} символов");
        }
    }

    private void SetErrors(string propertyName, List<string> errors)
    {
        if (errors.Any())
        {
            _errors[propertyName] = errors;
        }
        else
        {
            _errors.Remove(propertyName);
        }

        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    }

    private void ClearErrors()
    {
        var propertyNames = _errors.Keys.ToList();
        _errors.Clear();
        ErrorMessage = string.Empty;

        foreach (var propertyName in propertyNames)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }
    }

    private void ShowError(string message)
    {
        ErrorMessage = message;
        // TODO: В будущем можно добавить показ диалогового окна с ошибкой
        Console.WriteLine($"Ошибка ростера: {message}");
    }

    private void ShowValidationErrors()
    {
        if (!HasErrors) return;

        var allErrors = GetErrors(null).Cast<string>().ToList();
        if (allErrors.Any())
        {
            ErrorMessage = $"Найдены ошибки валидации: {string.Join("; ", allErrors)}";
        }
    }

    public void TryAddPlayer()
    {
        try
        {
            ClearErrors();
            AddNewPlayer();
        }
        catch (ValidationException ex)
        {
            ShowError($"Ошибка валидации: {ex.Message}");
        }
        catch (Exception ex)
        {
            ShowError($"Неожиданная ошибка при добавлении игрока: {ex.Message}");
        }
    }

    public void TryAddSquad()
    {
        try
        {
            ClearErrors();
            AddNewSquad();
        }
        catch (ValidationException ex)
        {
            ShowError($"Ошибка валидации: {ex.Message}");
        }
        catch (Exception ex)
        {
            ShowError($"Неожиданная ошибка при добавлении отряда: {ex.Message}");
        }
    }


    #endregion
}
