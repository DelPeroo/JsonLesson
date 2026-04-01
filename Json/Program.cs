using System;
using System.IO; // Нужно для работы с файлами
using System.Text.Json; // Нужно для JSON

public class GGameSave
{
    public string PlayerName { get; set; }
    public int Level { get; set; }
    public DateTime LastSaveTime { get; set; }
}

class Program
{
    static void Main()
    {
        string fileName = "savegame.json";

        // 1. Создаем данные для сохранения
        GGameSave mySave = new GGameSave
        {
            PlayerName = "DragonSlayer",
            Level = 42,
            LastSaveTime = DateTime.Now
        };

        // 2. СЕРИАЛИЗАЦИЯ: превращаем в строку
        // Добавим настройку WriteIndented, чтобы JSON был "красивым" (с отступами)
        var options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(mySave, options);

        // 3. ЗАПИСЬ В ФАЙЛ
        File.WriteAllText(fileName, jsonString);
        Console.WriteLine("Игра сохранена в файл savegame.json!");

        // --- Представим, что программа перезапустилась ---

        // 4. ЧТЕНИЕ ИЗ ФАЙЛА
        string loadedJson = File.ReadAllText(fileName);

        // 5. ДЕСЕРИАЛИЗАЦИЯ: превращаем строку обратно в объект
        GGameSave loadedSave = JsonSerializer.Deserialize<GGameSave>(loadedJson);

        Console.WriteLine("\nДанные успешно загружены:");
        Console.WriteLine($"Игрок: {loadedSave.PlayerName}");
        Console.WriteLine($"Уровень: {loadedSave.Level}");
        Console.WriteLine($"Время сохранения: {loadedSave.LastSaveTime}");
    }
}