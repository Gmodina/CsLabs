using Newtonsoft.Json;

namespace sem_1_lab_05_save_manager;

public class Program
{
    private static readonly string SavesDirectory = "saves";
    private static readonly string BackupDirectory = "backups";
    private static readonly string IndexPath = "index.json";
    private static readonly string LogPath = "manager_events.log";
    private static List<SaveEntry> _indexFile = LoadIndex(IndexPath);
    
    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        Formatting = Formatting.Indented,
        DateFormatString = "yyyy-MM-ddTHH:mm:ss"
    };
    
    public static void Main()
    {
        Directory.CreateDirectory(SavesDirectory);
        Directory.CreateDirectory(BackupDirectory);

        var loaded = LoadIndex(IndexPath);
        if (loaded is null)
        {
            Console.WriteLine("Запуск остановлен из-за ошибки индекса.");
            return;
        }
        _indexFile = loaded;

        while (true)
        {
            Console.Clear();
            PrintMenu(out var key);
            if (key == ConsoleKey.D7) break;

            try
            {
                HandlePressedKey(key, _indexFile, SavesDirectory, BackupDirectory, IndexPath);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Непредвиденная ошибка: {e.Message}");
            }

            Console.Write("Нажмите любую клавишу для выхода в меню...");
            Console.ReadKey();
        }
    }
    
    public class SaveData
    {
        public string Character { get; set; }
        public string Map { get; set; }
        public Position Position { get; set; }
        public int Health { get; set; }
        public List<string> Inventory { get; set; }
    }
    
    public struct Position
    {
        public int X;
        public int Y;
    }
    
    public class SaveEntry
    {
        public string Name { get; set; }
        public string File { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public static List<SaveEntry>? LoadIndex(string indexPath)
    {
        try
        {
            var file = File.ReadAllText(indexPath);
            return JsonConvert.DeserializeObject<List<SaveEntry>>(file) ?? [];
        }
        catch (Exception e)
        {
            Console.WriteLine($"Не удалось загрузить индекс {indexPath}: {e.Message}");
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        var pathToSave = Path.Combine(savesDirectory, entry.File);
        var file = File.ReadAllText(pathToSave);
        return JsonConvert.DeserializeObject<SaveData>(file)
               ?? throw new InvalidOperationException("Файл сохранения пуст или некорректен");
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        string name = entry.Name;
        string character = save.Character;
        string map = save.Map;
        string position = $"Y:{save.Position.Y.ToString()} X:{save.Position.X.ToString()}";
        string health = save.Health.ToString();
        string[] inventory = save.Inventory.ToArray();
        
        Console.WriteLine($"-|Сохранение {name}|-");
        Console.WriteLine($"Персонаж: {character}");
        Console.WriteLine($"Карта: {map}");
        Console.WriteLine($"Координаты: {position}");
        Console.WriteLine($"Здоровье: {health}");
        Console.WriteLine("Инвентарь:");
        foreach (string item in inventory)
        { 
            Console.WriteLine(item);
        }
    }

    public static SaveEntry FindByName(List<SaveEntry> saveEntries, string name)
    {
        SaveEntry save = new SaveEntry();
        bool flag = true;
        
        foreach (var entry in saveEntries)
        {
            if (entry.Name.ToLowerInvariant() == name.ToLowerInvariant())
            {
                save = entry;
                flag = false;
            }
        }
        if (flag) throw new FileNotFoundException();
        return save;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        var path = Path.Combine(savesDirectory, entry.File);
        var file = JsonConvert.SerializeObject(save, JsonSettings);
        File.WriteAllText(path, file);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        var file = JsonConvert.SerializeObject(entries, JsonSettings);
        File.WriteAllText(indexPath, file);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string pathToBackup = $"{backupsDirectory}\\{entry.File}";
        string pathToSave = $"{savesDirectory}\\{entry.File}";
        
        if (File.Exists(pathToSave))
        {
            File.Copy(pathToSave, pathToBackup, true);
            Console.WriteLine($"Бекап {entry.Name} успешно создан");
        }
        else
        {
            Console.WriteLine($"Не удалось найти файл по пути {pathToSave}");
            throw new ArgumentException("Can't access file");
        }
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string pathToBackup = $"{backupsDirectory}\\{entry.File}";
        string pathToSave = $"{savesDirectory}\\{entry.File}";
        
        if (File.Exists(pathToBackup))
        {
            File.Copy(pathToBackup,pathToSave, true);
            Console.WriteLine($"Бекап {entry.Name} успешно восстановлен");
        }
        else
        {
            Console.WriteLine($"Не удалось найти файл по пути {pathToBackup}");
        }
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string pathToSave = $"{savesDirectory}\\{entry.File}";
        
        if (File.Exists(pathToSave))
        {
            File.Delete(pathToSave);
            Console.WriteLine($"Файл сохранения {entry.Name} удалён");
        }
        else
        {
            Console.WriteLine($"Файл сохранения {entry.Name} не найден");
        }
        
        entries.Remove(entry);
        string newEntries = JsonConvert.SerializeObject(entries, JsonSettings);
        File.WriteAllText(indexPath, newEntries);
    }

    public static string ToCoolString(string str)
    {
        return $"================================|{str}|================================";
    }

    private static void PrintMenu(out ConsoleKey pressedKey)
    {
        Console.WriteLine("========================Меню========================");
        Console.WriteLine("1. Показать список сохранений.");
        Console.WriteLine("2. Посмотреть данные сохранения.");
        Console.WriteLine("3. Изменить данные персонажа и записать их обратно.");
        Console.WriteLine("4. Создать резервную копию.");
        Console.WriteLine("5. Восстановить резервную копию.");
        Console.WriteLine("6. Удалить сохранение.");
        Console.WriteLine("7. Выйти.");
        Console.WriteLine("====================================================");
        
        pressedKey = Console.ReadKey().Key;
    }

    private static string ReadSaveName()
    {
        Console.Clear();
        Console.WriteLine(ToCoolString("Выбор сохранения"));
        Console.Write("\nВведите имя сохранения: ");
        string saveName;
        while (true)
        {
            saveName = Console.ReadLine();
            if (saveName!=null) break;
        }
        return saveName;
    }
    
    private static void AddNewLogString(string saveName, string act, bool isSuccessfully)
    {
        DateTime now = DateTime.Now.ToLocalTime();
        string message =  $"\n[{now}] \"{act}\" сохранение: {saveName}. Удачно: {isSuccessfully}";
        File.AppendAllText(LogPath, message);
    }

    private static void HandlePressedKey(ConsoleKey key, List<SaveEntry> entries, string savesDirectory, string backupsDirectory, string indexPath)
    {
        switch (key)
        {
            case ConsoleKey.D1:
            {
                Console.Clear();
                Console.WriteLine(ToCoolString("Сохранения"));
                foreach (var entry in entries)
                {
                    Console.WriteLine(entry.Name);
                }

                File.AppendAllText(LogPath, $"\n[{DateTime.Now.ToLocalTime()}] \"Просмотрены все сохранения\". Удачно: true");
                break;
            }
            
            case ConsoleKey.D2:
            {
                Console.Clear();
                var saveName = ReadSaveName();
                Console.Clear();
                Console.WriteLine(ToCoolString("Просмотреть данные сохранения"));
                
                try
                {
                    var entry = FindByName(entries, saveName);
                    var save = LoadSave(savesDirectory, entry);
                    PrintSave(entry, save);
                    AddNewLogString(saveName, "Просмотр данных сохранения", true);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Не удалось показать сохранение: {e.Message}");
                    AddNewLogString(saveName, "Просмотр данных сохранения", false);
                }
                
                break;
            }
            
            case ConsoleKey.D3:
            {
                EditSave(entries, savesDirectory, indexPath);
                break;
            }
            
            case ConsoleKey.D4:
            {
                string saveName = ReadSaveName();
                try
                {
                    CreateBackup(savesDirectory, backupsDirectory, FindByName(entries, saveName));
                    AddNewLogString(saveName, "Создание бэкапа", true);
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.Message);
                    AddNewLogString(saveName, "Создание бэкапа", false);
                }
                
                break;
            }
            
            case ConsoleKey.D5:
            {
                string saveName = ReadSaveName();
                try
                {
                    RestoreBackup(savesDirectory, backupsDirectory, FindByName(entries, saveName));
                    AddNewLogString(saveName, "Восстановление бэкапа", true);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    AddNewLogString(saveName, "Восстановление бэкапа", false);
                }
                break;
            }
            
            case ConsoleKey.D6:
            {
                string saveName = ReadSaveName();

                try
                {
                    DeleteSave(savesDirectory, indexPath, entries, FindByName(entries, saveName));
                    AddNewLogString(saveName, "Удаление сохранения", true);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    AddNewLogString(saveName, "Удаление сохранения", false);
                }
                break;
            }
        }
    }
    
    private static void EditSave(List<SaveEntry> entries, string savesDirectory, string indexPath)
    {
        var saveName = ReadSaveName();

        SaveEntry saveEntry;
        SaveData saveData;
        try
        {
            saveEntry = FindByName(entries, saveName);
            saveData = LoadSave(savesDirectory, saveEntry);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Не удалось прочитать сохранение: {e.Message}");
            AddNewLogString(saveName, "Изменение хар-ик персонажа", false);
            return;
        }

        Console.Clear();
        Console.WriteLine(ToCoolString("Изменение хар-ик персонажа"));
        Console.WriteLine("Что вы хотите поменять?");
        Console.WriteLine("1. Карту\n" +
                          "2. Координаты\n" +
                          "3. Здоровье\n" +
                          "4. Предметы инвентаря\n");
        var pressedKey = Console.ReadKey().Key;
        Console.Clear();

        var success = ApplyEdit(saveData, pressedKey);

        if (!success)
        {
            AddNewLogString(saveName, "Изменение хар-ик персонажа", false);
            return;
        }

        try
        {
            saveEntry.UpdatedAt = DateTime.Now.ToLocalTime();
            SaveGame(savesDirectory, saveEntry, saveData);
            SaveIndex(indexPath, entries);
            AddNewLogString(saveName, "Изменение хар-ик персонажа", true);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Не удалось записать изменения: {e.Message}");
            AddNewLogString(saveName, "Изменение хар-ик персонажа", false);
        } 
    }

    private static bool ApplyEdit(SaveData saveData, ConsoleKey pressedKey)
    {
        switch (pressedKey)
        {
            case ConsoleKey.D1:
            {
                Console.Write("Введите новую карту: ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Пустой ввод — карта не изменена.");
                    return false;
                }
                saveData.Map = input;
                return true;
            }
            case ConsoleKey.D2:
            {
                Console.Write("Введите координаты X Y: ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Пустой ввод — координаты не изменены.");
                    return false;
                }
                var buff = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (buff.Length < 2 || !int.TryParse(buff[0], out var x) || !int.TryParse(buff[1], out var y))
                {
                    Console.WriteLine("Неверный ввод — координаты не изменены.");
                    return false;
                }
                saveData.Position = new Position { X = x, Y = y };
                return true;
            }
            case ConsoleKey.D3:
            {
                Console.Write("Введите новое здоровье: ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out var hp))
                {
                    Console.WriteLine("Неверный ввод — здоровье не изменено.");
                    return false;
                }
                saveData.Health = hp;
                return true;
            }
            case ConsoleKey.D4:
            {
                Console.Write("Введите предметы через запятую (I1,I2,...): ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Пустой ввод — инвентарь не изменён.");
                    return false;
                }
                var items = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(s => s.Trim())
                                 .Where(s => s.Length > 0)
                                 .ToList();
                if (items.Count == 0)
                {
                    Console.WriteLine("Пустой ввод — инвентарь не изменён.");
                    return false;
                }
                saveData.Inventory = items;
                return true;
            }
            default:
                Console.WriteLine("Неизвестный пункт меню.");
                return false;
        }
    }
}