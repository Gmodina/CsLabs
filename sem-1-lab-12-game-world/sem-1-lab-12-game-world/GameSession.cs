using System.Text;
using GameReplay;

namespace sem_1_lab_12_game_world;

public sealed class GameSession : IReplaySession
{
    private readonly int[][] _scenario;
    private int _currentStep;
    private StringBuilder _log = new();
    private readonly Player _player;
    private readonly int _totalSteps;
    
    public GameSession(string scenarioPath, string mapPath)
    {
        World.Load(mapPath);
        _player = World.Player;
        _scenario = ParseScenario(scenarioPath);
        _totalSteps = _scenario.Length;
    }
    
    private int[][] ParseScenario(string scenarioPath)
    {
        var scenarioLines = File.ReadAllLines(scenarioPath);
        var scenario = new int[scenarioLines.Length][];
        
        int i = 0;
        foreach (var line in scenarioLines)
        {
            var coordinates = line.Split('|');
            scenario[i] = [int.Parse(coordinates[0]),int.Parse(coordinates[1])];
            i++;
        }
        return scenario;
    }
    
    private (int, int) GetCoordinates()
    {
        var coordinates = _scenario[_currentStep];
        int x = coordinates[0];
        int y = coordinates[1];
        return (x, y);
    }

    public void Step()
    {
        if (_currentStep > _totalSteps) return;
        
        var (x, y) = GetCoordinates();

        var currentTarget = World.FindAt(x, y);
        if (currentTarget is null or Wall)
        {
            _log.AppendGameEvent(_currentStep+1, x, y, 
                $"Невозможно взаимодействовать с ({currentTarget})", World.Player.Health);
        }
        else
        {
            _log.AppendGameEvent(_currentStep+1, x, y, currentTarget.Interact(_player), World.Player.Health);
        }
        _currentStep++;
        
        if (_currentStep == _totalSteps)
        {
            _log.AppendLine($"Итоговое здоровье ({World.Player.Health})");
            File.WriteAllText("game.log", _log.ToString());
        }
        
    }

    public ReplayFrame GetFrame()
    {
        var mapRows = GenerateMapRows();
        
        var (x, y) = GetCoordinates(); 
        
        var frame = new ReplayFrame(
            mapRows,
            World.Player.Health,
            _currentStep,
            _totalSteps,
            new ReplayCell(x, y),
            _log.ToString()
            );
        return frame;
    }

    private static IReadOnlyList<string> GenerateMapRows()
    {
        List<string> mapRows = [];
        int i = 0;
        int width = World.Width;
        var symbols = new char[width];

        for (int y = 0; y < World.Height; y++)
        {
            for (int x = 0; x < World.Width; x++)
            {
                var obj = World._objects[x, y];
                symbols[i] = obj?.MapSymbol ?? '.';
                if (x == World.Player.X && y == World.Player.Y) symbols[i] = 'P';
                i++;

                if (i == width)
                {
                    mapRows.Add(new string(symbols));
                    i = 0;
                }
            }
        }
        return mapRows;
    }
}