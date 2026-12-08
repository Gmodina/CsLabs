
namespace sem_1_lab_12_game_world;

public static class World
{
    public static int Width { get; private set; }
    public static int Height { get; private set; }

    private static GameObject?[,] _objects;
    public static Player Player { get; private set; }
    
    public static void Load(string path)
    {
        var lines = File.ReadAllLines(path);

        var firstLine = lines[0].Split('|');
        Width = int.Parse(firstLine[0]);
        Height = int.Parse(firstLine[1]);
        if (Height != lines.Length - 1 || Width != lines[1].Length)
            throw new ArgumentException("Incorrect map measurements");
        
        //TODO: не забыть, что width и Height в файле сценария зеркально отличаются
        var tempObjects = new GameObject[Width, Height];
        
        for (int h = 1; h < lines.Length; h++)
        {
            for (int w = 0; w < lines[h].Length; w++)
            {
                var symbol = lines[h][w];

                switch (symbol)
                {
                    case '#':
                        tempObjects[w, h-1] = new Wall(w,h-1);
                        break;
                    case 'P':
                        Player = new Player(w,h-1);
                        break;
                    case 'C':
                        tempObjects[w, h-1] = new Chest(w,h-1);
                        break;
                    case 'M':
                        tempObjects[w, h-1] = new Monster(w,h-1);
                        break;
                    case 'F':
                        tempObjects[w, h-1] = new Campfire(w,h-1);
                        break;
                    case 'T':
                        tempObjects[w, h-1] = new Trap(w,h-1);
                        break; 
                }
            }
        }
        _objects = tempObjects;
    }

    public static GameObject? FindAt(int x, int y)
    {
        GameObject? gameObject;
        try
        {
            gameObject = _objects[x, y];
        }
        catch
        {
            return null;
        }
        return gameObject;
    }
}