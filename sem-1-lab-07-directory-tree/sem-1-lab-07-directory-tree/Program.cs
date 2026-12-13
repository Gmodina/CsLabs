using System.Text;

namespace sem_1_lab_07_directory_tree;

using System;
using System.IO;

public static class Program
{
    private static void Main()
    {
        string[]  lines = File.ReadAllLines("tree.txt");
        var printer = new TreeBuilder(lines);
        Console.WriteLine(printer.BuildTree());
    }
}

    //добавлен класс для тестирования и улучшения читаемости 
  public class TreeBuilder(string[] lines)
{
    // Current line in file
    private int _lineIndex;

    private readonly StringBuilder _result = new();

    public string BuildTree()
    {
        if (lines.Length == 0)
            return "Неправильный формат файла";

        _result.AppendLine(lines[0].Trim());
        _lineIndex = 1;

        while (_lineIndex < lines.Length)
        {
            var line = lines[_lineIndex].Trim();

            if (line == "")
            {
                _lineIndex++;
                continue;
            }

            if (line == "END")
            {
                _lineIndex++;
                break;
            }

            if (!line.StartsWith("BEGIN "))
                return "Неправильный формат файла";

            if (!ParseChild(""))
                return "Неправильный формат файла";
        }
        
        for (; _lineIndex < lines.Length; _lineIndex++)
            if (lines[_lineIndex].Trim() != "")
                return "Неправильный формат файла";

        return _result.ToString();
    }
    
    private bool ParseChild(string ancestorPrefix)
    {
        var isLast = !HasSiblingAfterCurrentSubtree();
        var name = lines[_lineIndex].Trim().Substring(6).Trim();
        _lineIndex++;

        _result.AppendLine(ancestorPrefix + (isLast ? "└─ " : "├─ ") + name);

        var childPrefix = ancestorPrefix + (isLast ? "  " : "│ ");

        while (_lineIndex < lines.Length)
        {
            var inner = lines[_lineIndex].Trim();

            if (inner == "")
            {
                _lineIndex++;
                continue;
            }

            if (inner == "END")
            {
                _lineIndex++;
                return true;
            }

            if (!inner.StartsWith("BEGIN "))
                return false;

            if (!ParseChild(childPrefix))
                return false;
        }

        return false;
    }
    
    private bool HasSiblingAfterCurrentSubtree()
    {
        var depth = 0;

        for (var i = _lineIndex + 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line == "") continue;

            if (line == "END")
            {
                depth--;
                if (depth < 0)
                {
                    for (var j = i + 1; j < lines.Length; j++)
                    {
                        var next = lines[j].Trim();
                        if (next == "") continue;
                        return next.StartsWith("BEGIN ");
                    }
                    return false;
                }
            }
            else if (line.StartsWith("BEGIN "))
            {
                depth++;
            }
            else
            {
                return false;
            }
        }

        return false;
    }
}