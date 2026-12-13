using System.Text;
using System.Diagnostics;

namespace sem_1_lab_10_game_server;

public class Program
{
    public static void Main()
    {
        var server = new Server();
        var sergey = new Player("Seryoga");
        var reader = new FileReader("players.csv");

        server.ConnectPlayer();
        server.ConnectPlayer();
        server.ConnectPlayer();
        server.ConnectPlayer(sergey);
        server.ConnectPlayers(reader.PlayersList as List<Player>);

        Console.WriteLine(server.GetAllPlayers());

        MeasureTheTime();

        server.CreateRoom();
        Console.WriteLine(server.RoomsToString());
        server.Rooms[0].ConnectPlayer(sergey);
        Console.WriteLine(server.Rooms[0].PlayersToString());
        server.CreateRoom();
        server.Rooms[1].ConnectPlayer(sergey);
        Console.WriteLine(server.RoomsToString());
        Console.WriteLine(sergey.CurrentRoom?.Id);
    }

    private static void MeasureTheTime()
    {
        var server = new Server();
        var path = Path.Combine(AppContext.BaseDirectory, "players.csv");
        var reader = new FileReader(path);
        server.ConnectPlayers(reader.PlayersList as List<Player>);

        var stopwatchList = Stopwatch.StartNew();
        for (var i = 0; i < 10_000; i++)
            _ = server.PlayersList.FirstOrDefault(p => p.Login == "OldMiner");
        stopwatchList.Stop();

        var stopwatchDict = Stopwatch.StartNew();
        for (var i = 0; i < 10_000; i++)
            _ = server.GetPlayer("OldMiner");
        stopwatchDict.Stop();

        Console.WriteLine($"Поиск по списку:  {stopwatchList.Elapsed.TotalMilliseconds} мс");
        Console.WriteLine($"Поиск по словарю: {stopwatchDict.Elapsed.TotalMilliseconds} мс");
    }
}

public class Player(string login, int level = 1, int health = 10, bool isOnline = false)
{
    public string Login { get; } = login;
    public int Level { get; private set; } = level;
    public int Health { get; private set; } = health;
    public bool IsOnline { get; private set; } = isOnline;
    public ServerRoom? CurrentRoom { get; private set; }

    public void ChangeHealth(int health)
    {
        Health = Math.Max(health+Health, 0);
    }
    
    public void ChangeLevel(int level)
    {
        Level = Math.Max(level+Level, 0);
    }
    
    public void ChangeOnlineStatus(bool online)
    {
        // if (online == IsOnline) throw new ArgumentException($"Player is already {(online ? "online":"offline")}");
        IsOnline = online;
    }

    public void ChangeRoom(ServerRoom? room)
    {
        CurrentRoom = room;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Player: {Login}");
        sb.AppendLine($"Level: {Level}");
        sb.AppendLine($"Health: {Health}");
        sb.AppendLine($"IsOnline: {IsOnline}");
        sb.AppendLine($"CurrentRoom: {CurrentRoom?.Id}");
        return sb.ToString();
    }
}

public class Server
{
    private readonly List<Player> _playersList = [];
    private readonly Dictionary<string, Player> _playersDict = [];
    private readonly List<ServerRoom> _rooms = [];

    public IReadOnlyList<Player> PlayersList => _playersList;
    public IReadOnlyDictionary<string, Player> PlayersDict => _playersDict;
    public IReadOnlyList<ServerRoom> Rooms => _rooms;
    
    private readonly Random _rnd = new();

    public void ConnectPlayer(Player player)
    {
        if (_playersDict.TryGetValue(player.Login, out var value))
        {
            value.ChangeOnlineStatus(true);
        }
        else
        {
            player.ChangeOnlineStatus(true);
            _playersList.Add(player);
            _playersDict.Add(player.Login, player);
        }
    }

    public void ConnectPlayer()
    {
        Player player;
        while (true)
        {
            player = new($"User{_rnd.Next(1, 10000):D5}", _rnd.Next(1, 101),
                _rnd.Next(10, 10000), true);
            if (!_playersDict.ContainsKey(player.Login))
            {
                break;
            }
        }
        
        _playersList.Add(player);
        _playersDict.Add(player.Login, player);
    }

    public void DisconnectPlayer(Player player) => DisconnectPlayer(player.Login);
    
    
    public void DisconnectPlayer(string login)
    {
        if (!_playersDict.TryGetValue(login, out var value)) 
            throw new ArgumentException($"Player {login} isn't connected");
        value.ChangeOnlineStatus(false);
    }

    public string GetAllPlayers()
    {
        var sb = new StringBuilder();
        _playersList.ForEach(x => sb.AppendLine(x.ToString()));
        return sb.ToString();
    }

    public Player GetPlayer(string login)
    {
        if (!_playersDict.TryGetValue(login, out var value)) 
            throw new ArgumentException($"Player {login} isn't exist");
        return value;
    }

    public enum CharacteristicType
    {
        Health, Level, IsOnline
    }

    public void ChangePlayerCharacteristic(string login, CharacteristicType characteristicType, int value)
    {
        var player = GetPlayer(login);
        switch (characteristicType)
        {
            case CharacteristicType.Health:
                player.ChangeHealth(value);
                break;
            case  CharacteristicType.Level:
                player.ChangeLevel(value);
                break;
            case CharacteristicType.IsOnline:
                player.ChangeOnlineStatus(value != 0);
                break;
            default:
                throw new ArgumentException($"Unknown char type: {characteristicType}");
        }
    }

    public string PlayerToString(string login) => GetPlayer(login).ToString();
    

    public void ConnectPlayers(List<Player> players)
    {
        foreach (var player in players)
        {
            if (_playersDict.ContainsKey(player.Login)) continue;
            _playersList.Add(player);
            _playersDict.Add(player.Login, player);
        }
    }

    public void CreateRoom()
    {
        var newRoom = new ServerRoom(this);
    }

    public void ConnectRoom(ServerRoom room)
    {
        try
        {
            _rooms.Add(room);
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public void MovePlayerToRoom(Player player, ServerRoom room)
    {
        try
        {
            player = _playersDict[player.Login];
            player.CurrentRoom?.DisconnectPlayer(player);
            room.ConnectPlayer(player);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    public string RoomsToString()
    {
        StringBuilder sb = new();
        foreach (var room in _rooms)
        {
            sb.AppendLine($"id: {room.Id}");
        }
        return sb.ToString();
    }
}

public class FileReader
{
    private readonly List<Player> _playersList = [];
    public IReadOnlyList<Player> PlayersList => _playersList;

    public FileReader(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            string[] split = line.Split('|');
            try
            {
                var player = new Player(split[0],
                    int.Parse(split[1]),
                    int.Parse(split[2]),
                    Convert.ToBoolean(split[3]));
                _playersList.Add(player);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}

public class ServerRoom
{
    private readonly List<Player> _playersList = [];
    private readonly Dictionary<string, Player> _playersDict = [];
    
    public IReadOnlyList<Player> PlayersList => _playersList;
    public IReadOnlyDictionary<string, Player> PlayersDict => _playersDict;
    
    public string Id { get; }
    public Server CurrentServer { get; }

    public ServerRoom(Server currentServer)
    {
        Id = Guid.NewGuid().ToString();
        CurrentServer = currentServer;
        CurrentServer.ConnectRoom(this);
    }
    
    public void ConnectPlayer(Player player)
    {
        if (CurrentServer.PlayersDict.TryGetValue(player.Login, out var value))
        {
            var currentRoom = player.CurrentRoom;
            if (currentRoom != null && currentRoom != this)
            {
                currentRoom.DisconnectPlayer(player);
            }
            
            if (_playersDict.TryAdd(player.Login, value))
            {
                _playersList.Add(value);
                value.ChangeRoom(this);
            }
            else
            {
                throw new InvalidOperationException($"Player {player.Login} is already connected to this ServerRoom");
            }
        }
        else
        {
            throw new InvalidOperationException($"Player {player.Login} isn't exist on server");
        }
    }

    public void DisconnectPlayer(Player player)
    {
        
        if (!_playersDict.ContainsKey(player.Login)) 
            throw new InvalidOperationException($"Player {player.Login} isn't connected to this ServerRoom");
        
        try
        {
            _playersDict.Remove(player.Login);
            _playersList.Remove(player);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        player.ChangeRoom(null);
    }
    
    public string PlayersToString()
    {
        StringBuilder sb = new();
        _playersList.ForEach(x => sb.AppendLine(x.ToString()));
        return sb.ToString();
    }
}