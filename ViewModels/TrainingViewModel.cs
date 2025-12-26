using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Media;
using TacticalSketcherApp.Models;
using TacticalSketcherApp.ViewModels;

namespace TacticalSketcherApp.ViewModels;

/// <summary>
/// ViewModel для управления тренировками
/// </summary>
public class TrainingViewModel : ViewModelBase
{
    private readonly RosterData _rosterData;
    private readonly Random _random = new Random();
    private Training? _selectedTraining;
    private bool _isExpanded = false;
    private string _newMessageText = "";
    private string _currentUserName = "Тренер"; // Имя текущего пользователя/тренера

    public RosterData RosterData
    {
        get => _rosterData;
        set => SetProperty(ref _rosterData, value);
    }

    public ObservableCollection<Training> Trainings => _rosterData.Trainings;

    public Training? SelectedTraining
    {
        get => _selectedTraining;
        set => SetProperty(ref _selectedTraining, value);
    }

    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetProperty(ref _isExpanded, value);
    }

    public string NewMessageText
    {
        get => _newMessageText;
        set => SetProperty(ref _newMessageText, value);
    }

    // Команды
    public RelayCommand ToggleExpandedCommand { get; private set; } = null!;
    public RelayCommand AddTrainingCommand { get; private set; } = null!;
    public RelayCommand<Training> SelectTrainingCommand { get; private set; } = null!;
    public RelayCommand SendMessageCommand { get; private set; } = null!;

    public TrainingViewModel(RosterData rosterData)
    {
        _rosterData = rosterData;
        InitializeCommands();
        CreateSampleTrainings();
    }

    private void InitializeCommands()
    {
        ToggleExpandedCommand = new RelayCommand(() =>
        {
            IsExpanded = !IsExpanded;
            Console.WriteLine($"📖 ToggleExpandedCommand: IsExpanded = {IsExpanded}");
        });

        AddTrainingCommand = new RelayCommand(() =>
        {
            Console.WriteLine("📚 AddTrainingCommand вызвана в TrainingViewModel");
            try
            {
                AddNewTraining();
                Console.WriteLine($"✅ Тренировка добавлена, всего тренировок: {Trainings.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка добавления тренировки: {ex.Message}");
            }
        });

        SelectTrainingCommand = new RelayCommand<Training>(training =>
        {
            SelectedTraining = training;
            Console.WriteLine($"📋 SelectTrainingCommand: выбрана тренировка {training?.Title}");
        });

        SendMessageCommand = new RelayCommand(() =>
        {
            Console.WriteLine($"💬 SendMessageCommand: попытка отправки сообщения '{NewMessageText}'");
            if (!string.IsNullOrWhiteSpace(NewMessageText) && SelectedTraining != null)
            {
                SendMessage(NewMessageText);
                NewMessageText = "";
                Console.WriteLine($"✅ Сообщение отправлено, всего сообщений: {SelectedTraining.Messages.Count}");
            }
            else
            {
                Console.WriteLine("❌ Невозможно отправить сообщение: пустой текст или нет выбранной тренировки");
            }
        });
    }

    private void AddNewTraining()
    {
        try
        {
            if (_rosterData == null)
            {
                Console.WriteLine("TrainingViewModel: RosterData не инициализирован");
                return;
            }

            var training = new Training
            {
                Title = $"Тренировка {Trainings.Count + 1}",
                Date = DateTime.Now.AddDays(Trainings.Count),
                Duration = TimeSpan.FromHours(2),
                Participants = new ObservableCollection<Player>(_rosterData.Players.Take(5)) // Добавляем первых 5 игроков
            };

            // Добавляем приветственное сообщение
            training.Messages.Add(new TrainingMessage
            {
                Author = "Система",
                Content = $"Создана тренировка '{training.Title}' на {training.Date:dd.MM.yyyy HH:mm}",
                Timestamp = DateTime.Now,
                AuthorColor = Colors.Gray
            });

            Trainings.Add(training);
            SelectedTraining = training;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"TrainingViewModel: Ошибка при создании тренировки: {ex.Message}");
        }
    }

    private void SendMessage(string content)
    {
        try
        {
            if (SelectedTraining == null)
            {
                Console.WriteLine("TrainingViewModel: Нет выбранной тренировки для отправки сообщения");
                return;
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                Console.WriteLine("TrainingViewModel: Невозможно отправить пустое сообщение");
                return;
            }

            // Отправляем сообщение от текущего пользователя (тренера)
            var message = new TrainingMessage
            {
                Author = _currentUserName,
                Content = content.Trim(),
                Timestamp = DateTime.Now,
                AuthorColor = Colors.Green // Цвет тренера
            };

            SelectedTraining.Messages.Add(message);

            // Имитируем ответ от случайного участника для демонстрации
            SimulateResponse();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"TrainingViewModel: Ошибка при отправке сообщения: {ex.Message}");
        }
    }

    private void SimulateResponse()
    {
        try
        {
            if (SelectedTraining == null) return;

            var participants = SelectedTraining.Participants.ToList();
            if (participants.Count == 0)
            {
                Console.WriteLine("TrainingViewModel: Нет участников для симуляции ответа");
                return;
            }

            // Небольшая задержка перед ответом
            Task.Delay(1000 + _random.Next(2000)).ContinueWith(_ =>
            {
                try
                {
                    Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        try
                        {
                            if (SelectedTraining != null && SelectedTraining.Participants.Count > 0)
                            {
                                var currentParticipants = SelectedTraining.Participants.ToList();
                                if (currentParticipants.Count > 0)
                                {
                                    var responder = currentParticipants[_random.Next(currentParticipants.Count)];
                                    var responses = new[] { "Понял!", "Хорошо, тренер!", "Будет сделано.", "Вопросов нет.", "Готов выполнить." };
                                    var responseContent = responses[_random.Next(responses.Length)];

                                    var responseMessage = new TrainingMessage
                                    {
                                        Author = responder.Name,
                                        Content = responseContent,
                                        Timestamp = DateTime.Now,
                                        AuthorColor = responder.SquadColor
                                    };

                                    SelectedTraining.Messages.Add(responseMessage);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"TrainingViewModel: Ошибка в UI потоке при симуляции ответа: {ex.Message}");
                        }
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"TrainingViewModel: Ошибка при симуляции ответа: {ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"TrainingViewModel: Ошибка при запуске симуляции ответа: {ex.Message}");
        }
    }

    private void CreateSampleTrainings()
    {
        try
        {
            if (_rosterData?.Players == null)
            {
                Console.WriteLine("TrainingViewModel: RosterData или Players не инициализированы");
                return;
            }

            // Создаем примерные тренировки
            var training1 = new Training
            {
                Title = "Тактическая тренировка #1",
                Date = DateTime.Now.AddDays(-2),
                Duration = TimeSpan.FromHours(2.5),
                Participants = new ObservableCollection<Player>(_rosterData.Players)
            };

            training1.Messages.Add(new TrainingMessage
            {
                Author = "Coach",
                Content = "Сегодня тренируемся в захвате точек. Основной фокус на координации команд.",
                Timestamp = training1.Date,
                AuthorColor = Colors.Green
            });

            training1.Messages.Add(new TrainingMessage
            {
                Author = "ShadowStrike",
                Content = "Понял, капитан. Будем работать над позиционированием.",
                Timestamp = training1.Date.AddMinutes(5),
                AuthorColor = Colors.Red
            });

            var training2 = new Training
            {
                Title = "Практика стрельбы",
                Date = DateTime.Now.AddDays(1),
                Duration = TimeSpan.FromHours(1.5),
                Participants = new ObservableCollection<Player>(_rosterData.Players.Skip(1).Take(3))
            };

            training2.Messages.Add(new TrainingMessage
            {
                Author = "Система",
                Content = "Запланирована тренировка по стрельбе на завтра.",
                Timestamp = DateTime.Now,
                AuthorColor = Colors.Gray
            });

            Trainings.Add(training1);
            Trainings.Add(training2);
            SelectedTraining = training1;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"TrainingViewModel: Ошибка при создании примерных тренировок: {ex.Message}");
        }
    }

    /// <summary>
    /// Сохранить черновик текущего сообщения
    /// </summary>
    public void SaveDraft()
    {
        // TODO: Реализовать сохранение черновика
        Console.WriteLine($"💾 Сохранение черновика: '{NewMessageText}'");
    }

    /// <summary>
    /// Указывает, выполняется ли операция в данный момент
    /// </summary>
    public bool IsOperationInProgress { get; private set; }
}
