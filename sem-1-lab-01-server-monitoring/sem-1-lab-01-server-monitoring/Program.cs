namespace sem_1_lab_01_server_monitoring;

class Program

{
    public static void Main()
    {
        List<PlayerStats> players = new List<PlayerStats>();
        
        Console.WriteLine("Инициализирую БД");
        PlayerStats pl1 = CreatePlayer();
        players.Add(pl1);
        PlayerStats pl2 = CreatePlayer();
        players.Add(pl2);
        PlayerStats pl3 = CreatePlayer();
        players.Add(pl3);
        
        CompareStats currentStats = GetComparedStats(players);
        
        Console.WriteLine("===========================|Информация о сервере|=========================== \n");
        
        Console.WriteLine(ToCoolStr("Игроки последний раз заходили"));
        foreach (var pl  in players)
        {
            LastTimeSeen(pl);
        }
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(ToCoolStr("Кол-во читеров"));
        Console.ResetColor();

        Console.WriteLine(currentStats.Cheaters);
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(ToCoolStr("Кол-во застрявших"));
        Console.ResetColor();

        Console.WriteLine(currentStats.Stuck);
        
        Console.WriteLine(ToCoolStr("Средняя репутация"));
        Console.WriteLine(currentStats.Reputation);
        
        Console.WriteLine(ToCoolStr("Общий вывод"));
        if ( (currentStats.Cheaters > 1) | ((currentStats.Stuck >= 2) & (currentStats.Reputation < 0.5)) )
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Серверу плохо, надо обработать");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Серверу нормально, можно работать");
            Console.ResetColor();
        }
        
        Console.WriteLine("===============================================");
        Console.WriteLine("Сравнение с предыдущим запуском");
        CompareStats previousStats = GetPreviousLogs();
        if (IsLogBetter(currentStats, previousStats))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Улучшение состояния");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ухудшение состояния");
            Console.ResetColor();
        }
        
        string log = $"{currentStats.Cheaters} {currentStats.Stuck} {currentStats.Reputation}";
        File.WriteAllText("log.txt", log);
    }
    
    public struct PlayerStats
    {
        public string Name;
        public byte Hp;
        public byte Mp;
        public bool IsPlayerStuck;
        public DateTime LastJoin;
        public float Reputation;
        public bool IsCheating;
    }
    
    public struct CompareStats
    {
        public int Cheaters;
        public int Stuck;
        public float Reputation;
    }

    /*
     * Создаёт строку по принципу: Случайное Имя + Случайная Фамилия
     */
    public static string PickRandomName()
    { 
        Random rand = new Random();
        string[] name = { "Georg", "Dmitriy", "Leon", "John", "Smit" };
        string[] surname = { "The Great", "The Swordmaster", "The Handwasher", "The Unbeaten" };
        return name[rand.Next(0, name.Length)] + " " +  surname[rand.Next(0, surname.Length)];
    }
    
    /*
     * Создаёт персонажа со случайными характеристиками
     */
    public static PlayerStats CreatePlayer()
    {
        Random rand = new Random();
        
        PlayerStats pl1 = new PlayerStats
        {
            Hp = (byte)rand.Next(0,256),
            Mp = (byte)rand.Next(0,256),
            Name = PickRandomName(),
            IsPlayerStuck = Convert.ToBoolean(rand.Next(0, 2)),
            LastJoin = new DateTime
                (
                rand.Next(2000,2027),
                rand.Next(1,13),
                rand.Next(1,30),
                rand.Next(0,24),
                rand.Next(0,60),
                rand.Next(0,60)
                ),
            Reputation = rand.NextSingle(),
            IsCheating = Convert.ToBoolean(rand.Next(0, 2))
        };

        // для отладки
        Console.WriteLine($"{pl1.Hp}, {pl1.Mp}, {pl1.Name}, {pl1.IsPlayerStuck}, {pl1.LastJoin.ToLongDateString()}, {pl1.Reputation}, {pl1.IsCheating}");
        
        return pl1;
    }

    /*
     * Преобразовывает скучную строку в крутую
     */
    public static string ToCoolStr(string s)
    {
        return $"-------|{s}|------";
    }

    /*
     * Выводит в консоль имя и время последнего захода игрока
     */
    private static void LastTimeSeen(PlayerStats pl)
    {
        DateTime now = DateTime.Now;

        Console.WriteLine
            (
                $"{pl.Name}:" +
                $" {Convert.ToInt16(now.Subtract(pl.LastJoin).TotalDays)} " +
                "дней назад"
            );
    }

    /*
     * Обрабатывает лист игроков, выводя сравнительные характеристики типа CompareStats
     */
    private static CompareStats GetComparedStats(List<PlayerStats> players)
    {
        int cht = 0;
        foreach (var pl in players)
        {
            if (pl.IsCheating) { cht++;}
        }
        
        int stk = 0;
        foreach (var pl in players)
        {
            if (pl.IsPlayerStuck) { stk++;}
        }
        
        float rep1 = 0f;
        foreach (var pl in players)
        {
            rep1 = rep1 + pl.Reputation; 
        }
        float rep = rep1/players.Count;

        CompareStats res = new CompareStats
        {
            Cheaters = cht,
            Stuck = stk,
            Reputation = rep
        };
        return res;
    }

    /*
     * Открывает предыдущий лог и выводит сравнительные характеристики типа CompareStats
     */
    private static CompareStats GetPreviousLogs()
    {
        string bDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string[] file = ["0", "0", "0,0"];
        string fileName = bDirectory + "log.txt";
        if ( File.Exists(fileName) ) {file = File.ReadAllText(fileName).Split(" ");}
        byte cht = Convert.ToByte(file[0]);
        byte stk = Convert.ToByte(file[1]);
        float rep = Convert.ToSingle(file[2]);
        CompareStats res = new CompareStats
        {
            Cheaters = cht,
            Stuck = stk,
            Reputation = rep
        };

        return res;
    }

    /*
     * Сравнивает 2 лога по сравнительным характеристикам типа CompareStats. Выводит true, если 1 лог лучше первого.
     * Лог считается лучше, если содержит меньше читеров, при этом меньше застрявших игроков либо лучше среднюю репутацию
     */
    private static bool IsLogBetter(CompareStats cmp1, CompareStats  cmp2)
    {
        
        int cht1 = cmp1.Cheaters; 
        int cht2 = cmp2.Cheaters;
        int stk1 = cmp1.Stuck;
        int stk2 = cmp2.Stuck;
        float rep1 = cmp1.Reputation;
        float rep2 = cmp2.Reputation;


        if (cht1 > cht2)
        {
            return false;
        }
        if (stk1 > stk2)
        {
            if (rep1 < rep2)
            {
                return false;
            }
        }
        return true;
    }
} 