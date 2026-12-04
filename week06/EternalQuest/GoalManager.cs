using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Current Score: {_score}");

        int level = (_score / 1000) + 1;

        Console.WriteLine($"Level: {level}");
    }

    public void ListGoals()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetStatus()}");
        }
    }

    public void RecordEvent(int index)
    {
        int points = _goals[index].RecordEvent();

        _score += points;

        Console.WriteLine($"You earned {points} points!");
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter output = new StreamWriter(filename))
        {
            output.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                output.WriteLine(goal.GetStringRepresentation());
            }
        }
    }

    public void LoadGoals(string filename)
    {
        Console.WriteLine($"Looking for file at:");
        Console.WriteLine(Path.GetFullPath(filename));
        _goals.Clear();

        string[] lines = File.ReadAllLines(filename);

        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            switch (parts[0])
            {
                case "SimpleGoal":

                    SimpleGoal sg =
                        new SimpleGoal(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3]));

                    sg.SetComplete(bool.Parse(parts[4]));

                    _goals.Add(sg);

                    break;

                case "EternalGoal":

                    _goals.Add(
                        new EternalGoal(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3])));

                    break;

                case "ChecklistGoal":

                    ChecklistGoal cg =
                        new ChecklistGoal(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3]),
                            int.Parse(parts[5]),
                            int.Parse(parts[6]));

                    cg.SetProgress(int.Parse(parts[4]));

                    _goals.Add(cg);

                    break;

                case "NegativeGoal":

                    _goals.Add(
                        new NegativeGoal(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3])));

                    break;
            }
        }
    }

    public int GoalCount()
    {
        return _goals.Count;
    }
}