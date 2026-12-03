using GameCollectionApp.Interfaces;
using GameCollectionApp.Models;
using GameCollectionApp.Repositories.AdoNet;
using GameCollectionApp.Repositories.EfCore;
using Microsoft.Extensions.Configuration;

namespace GameCollectionApp;

/// <summary>
/// Консольное приложение для управления коллекцией видеоигр.
/// Поддерживает два режима работы: ADO.NET и Entity Framework Core.
/// </summary>
public class Program
{
    private static IGameRepository _repository = null!;
    private static string _mode = string.Empty;

    /// <summary>
    /// Загружает конфигурацию, инициализирует репозиторий и запускает главное меню.
    /// </summary>
    public static async Task Main()
    {
        // Загрузка конфигурации из appsettings.json
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        // Получение строки подключения из конфигурации
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Строка подключения не найдена в appsettings.json");

        Console.WriteLine("Консольная утилита для работы с GameCollection\n");
        Console.WriteLine("Выберите режим работы:");
        Console.WriteLine("1. ADO.NET (прямой SQL)");
        Console.WriteLine("2. Entity Framework Core (ORM)");
        Console.Write("\nВаш выбор (1/2): ");

        var choice = Console.ReadLine()?.Trim();
        _mode = choice switch
        {
            "1" => "ADO.NET",
            "2" => "Entity Framework Core",
            _ => "ADO.NET"
        };

        // Инициализация репозитория в зависимости от выбранного режима
        _repository = choice == "2"
            ? new GameRepositoryEf(connectionString)
            : new GameRepositoryAdo(connectionString);

        Console.WriteLine($"\n Режим работы: {_mode}");
        Console.WriteLine($" Строка подключения: {connectionString}\n");

        // Главный цикл приложения
        bool exit = false;
        while (!exit)
        {
            ShowMainMenu();
            var menuChoice = Console.ReadLine()?.Trim();

            try
            {
                // Обработка выбора пользователя
                switch (menuChoice)
                {
                    case "1": await ShowAllGames(); break;
                    case "2": await FindGameById(); break;
                    case "3": await SearchGamesByTitle(); break;
                    case "4": await FindGamesByDeveloper(); break;
                    case "5": await CreateGame(); break;
                    case "6": await UpdateGame(); break;
                    case "7": await DeleteGame(); break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Всео хорошего!:3");
                        break;
                    default:
                        Console.WriteLine(" Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
            catch (Exception ex)
            {
                // Обработка непредвиденных ошибок
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ Ошибка: {ex.Message}");
                Console.ResetColor();
            }

            if (!exit)
            {
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey(true);
                Console.Clear();
            }
        }
    }

    /// <summary>
    /// Отображает главное меню приложения.
    /// </summary>
    private static void ShowMainMenu()
    {
        Console.WriteLine("Главное меню");
        Console.WriteLine("1. Показать все игры");
        Console.WriteLine("2. Найти игру по ID (по <<Обычному>> GUID)");
        Console.WriteLine("3. Найти игру по названию (частичный поиск)");
        Console.WriteLine("4. Найти игры по разработчику");
        Console.WriteLine("5. Добавить новую игру");
        Console.WriteLine("6. Обновить игру");
        Console.WriteLine("7. Удалить игру");
        Console.WriteLine("0. Выход");
        Console.Write("\nВыбор: ");
    }

    /// <summary>
    /// Отображает все игры из коллекции в табличном формате.
    /// Игры отсортированы по DisplayId (от меньшего к большему).
    /// </summary>
    private static async Task ShowAllGames()
    {
        Console.WriteLine("\n Все игры:");
        var games = (await _repository.GetAllGamesAsync()).ToList();

        if (games.Count == 0)
        {
            Console.WriteLine("Коллекция пуста.");
            return;
        }

        // Заголовок таблицы с выравниванием колонок
        Console.WriteLine($"{"№",-6} {"Название",-45} {"Рейтинг",10} {"Цена",12} {"Пройдена",12}   {"GUID"}");
        Console.WriteLine(new string('─', 150));

        foreach (var game in games)
        {
            Console.WriteLine(
                $"[{game.DisplayId,-2}] " +
                $"{game.Title,-45} " +
                $"{game.Rating,10:F2} " +
                $"{game.Price,12:C} " +
                $"{(game.IsCompleted ? "Да" : "Нет"),12}   " +
                $"{game.GameId}");
        }

        Console.WriteLine($"\nВсего игр: {games.Count}");
    }

    /// <summary>
    /// Ищет игры по частичному совпадению названия.
    /// Поиск регистронезависимый.
    /// </summary>
    private static async Task SearchGamesByTitle()
    {
        Console.Write("\n Введите часть названия игры (например: Witcher, Zelda, Half): ");
        var search = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(search))
        {
            Console.WriteLine(" Пустой запрос.");
            return;
        }

        var games = (await _repository.SearchGamesByTitleAsync(search)).ToList();

        if (games.Count == 0)
        {
            Console.WriteLine($" Ничего не найдено по запросу '{search}'.");
            return;
        }

        Console.WriteLine($"\n Найдено игр по запросу '{search}': {games.Count}");
        foreach (var game in games)
        {
            Console.WriteLine($"  [{game.DisplayId}] {game.Title} | Рейтинг: {game.Rating:F2} | Цена: {game.Price:C}");
        }
    }

    /// <summary>
    /// Находит игру по DisplayId или GUID.
    /// </summary>
    private static async Task FindGameById()
    {
        Console.WriteLine("\nВведите ID игры (можно Id от 1 до n, или GUID): ");
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine(" Пустой ввод.");
            return;
        }

        Game? game = null;

        if (int.TryParse(input, out var displayId))
        {
            game = await _repository.GetGameByDisplayIdAsync(displayId);
        }
        else if (Guid.TryParse(input, out var guid))
        {
            game = await _repository.GetGameByIdAsync(guid);
        }
        else
        {
            Console.WriteLine(" Неверный формат ID.");
            return;
        }

        if (game == null)
        {
            Console.WriteLine(" Игра не найдена.");
            return;
        }

        // Вывод полной информации об игре
        Console.WriteLine($"\n Найдена игра:");
        Console.WriteLine($"  DisplayId: {game.DisplayId}");
        Console.WriteLine($"  GUID: {game.GameId}");
        Console.WriteLine($"  Название: {game.Title}");
        Console.WriteLine($"  ID разработчика: {game.DeveloperId}");
        Console.WriteLine($"  Дата релиза: {game.ReleaseDate:dd.MM.yyyy}");
        Console.WriteLine($"  Цена: {game.Price:C}");
        Console.WriteLine($"  Рейтинг: {game.Rating:F2}");
        Console.WriteLine($"  Пройдена: {(game.IsCompleted ? "Да" : "Нет")}");
        Console.WriteLine($"  Заметки: {game.Notes ?? "нет"}");
    }

    /// <summary>
    /// Находит все игры указанного разработчика.
    /// </summary>
    private static async Task FindGamesByDeveloper()
    {
        Console.Write("\nВведите ID разработчика: ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out var developerId))
        {
            Console.WriteLine(" Неверный формат ID.");
            return;
        }

        var games = (await _repository.GetGamesByDeveloperAsync(developerId)).ToList();
        Console.WriteLine($"\n Игры разработчика #{developerId}:");

        if (games.Count == 0)
        {
            Console.WriteLine("Игры не найдены.");
            return;
        }

        foreach (var game in games)
        {
            Console.WriteLine($"  [{game.DisplayId}] {game.Title} | Рейтинг: {game.Rating:F2} | Цена: {game.Price:C}");
        }
        Console.WriteLine($"\nВсего игр у разработчика: {games.Count}");
    }

    /// <summary>
    /// Добавляет новую игру в коллекцию.
    /// Запрашивает все необходимые данные у пользователя.
    /// </summary>
    private static async Task CreateGame()
    {
        Console.WriteLine("\n Добавление новой игры:");

        Console.Write("Название: ");
        var title = Console.ReadLine()?.Trim() ?? "";

        Console.Write("ID разработчика (1-CD Projekt Red, 2-Rockstar, 3-Nintendo, 4-Valve, 5-Atari): ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out var developerId))
        {
            Console.WriteLine(" Неверный ID разработчика.");
            return;
        }

        Console.Write("Дата релиза (ГГГГ-ММ-ДД): ");
        if (!DateTime.TryParse(Console.ReadLine()?.Trim(), out var releaseDate))
        {
            Console.WriteLine(" Неверный формат даты.");
            return;
        }

        Console.Write("Цена: ");
        if (!decimal.TryParse(Console.ReadLine()?.Trim(), out var price))
        {
            Console.WriteLine(" Неверная цена.");
            return;
        }

        Console.Write("Рейтинг (0-10): ");
        var ratingInput = Console.ReadLine()?.Trim();
        decimal? rating = decimal.TryParse(ratingInput, out var r) ? r : null;

        Console.Write("Пройдена? (1- да, 0- нет): ");
        var isCompleted = Console.ReadLine()?.Trim() == "1";

        Console.Write("Заметки (можно пропустить): ");
        var notes = Console.ReadLine()?.Trim();

        var game = new Game
        {
            Title = title,
            DeveloperId = developerId,
            ReleaseDate = releaseDate,
            Price = price,
            Rating = rating,
            IsCompleted = isCompleted,
            Notes = string.IsNullOrEmpty(notes) ? null : notes
        };

        var newId = await _repository.CreateGameAsync(game);
        Console.WriteLine($"\n Игра добавлена! GUID: {newId}");
    }

    /// <summary>
    /// Обновляет существующую игру в коллекции.
    /// Позволяет изменить название, цену и рейтинг.
    /// </summary>
    private static async Task UpdateGame()
    {
        Console.Write("\n Введите DisplayId игры для обновления: ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var displayId))
        {
            Console.WriteLine(" Введите число (DisplayId).");
            return;
        }

        var existing = await _repository.GetGameByDisplayIdAsync(displayId);
        if (existing == null)
        {
            Console.WriteLine(" Игра не найдена.");
            return;
        }

        Console.WriteLine($"\nТекущие данные: {existing.Title} | Рейтинг: {existing.Rating:F2} | Цена: {existing.Price:C}");
        
        Console.Write("Новое название (Enter- оставить): ");
        var newTitle = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(newTitle)) existing.Title = newTitle;

        Console.Write($"Новая цена (текущая: {existing.Price:C}, Enter- оставить): ");
        var priceInput = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(priceInput) && decimal.TryParse(priceInput, out var newPrice))
            existing.Price = newPrice;

        Console.Write($"Новый рейтинг (текущий: {existing.Rating:F2}, Enter- оставить): ");
        var ratingInput = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(ratingInput) && decimal.TryParse(ratingInput, out var newRating))
            existing.Rating = newRating;

        var updated = await _repository.UpdateGameAsync(existing);
        Console.WriteLine(updated ? " Игра обновлена!" : " Ошибка при обновлении.");
    }

    /// <summary>
    /// Удаляет игру из коллекции по DisplayId.
    /// Запрашивает подтверждение перед удалением.
    /// </summary>
    private static async Task DeleteGame()
    {
        Console.Write("\n Введите DisplayId игры для удаления: ");
        var input = Console.ReadLine()?.Trim();

        if (!int.TryParse(input, out var displayId))
        {
            Console.WriteLine(" Введите число (DisplayId).");
            return;
        }

        var existing = await _repository.GetGameByDisplayIdAsync(displayId);
        if (existing == null)
        {
            Console.WriteLine(" Игра не найдена.");
            return;
        }

        Console.Write($"Вы уверены, что хотите удалить '{existing.Title}'? (y/n): ");
        if (Console.ReadLine()?.Trim().ToLower() != "y")
        {
            Console.WriteLine("Удаление отменено.");
            return;
        }

        var deleted = await _repository.DeleteGameAsync(existing.GameId);
        Console.WriteLine(deleted ? " Игра удалена!" : " Ошибка при удалении.");
    }
}