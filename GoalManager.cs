using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private int _level;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        UpdateLevel();
    }

    private void UpdateLevel()
    {
        _level = (_score / 1000) + 1;
    }

    private void AddPoints(int points)
    {
        _score += points;
        UpdateLevel();
        Console.WriteLine($"\n✨ You earned {points} points! Total score: {_score} | Level: {_level} ✨\n");
    }

    public void Start()
    {
        int option;
        do
        {
            Console.WriteLine("\n=== ETERNAL QUEST ===");
            Console.WriteLine($"Score: {_score}  |  Level: {_level}");
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Create new goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Save progress");
            Console.WriteLine("4. Load progress");
            Console.WriteLine("5. Record event (complete goal)");
            Console.WriteLine("6. Display player info");
            Console.WriteLine("7. Exit");
            Console.Write("Choose an option: ");
            option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1: CreateGoal(); break;
                case 2: ListGoalDetails(); break;
                case 3: SaveGoals(); break;
                case 4: LoadGoals(); break;
                case 5: RecordEvent(); break;
                case 6: DisplayPlayerInfo(); break;
                case 7: Console.WriteLine("See you next time, continue your journey!"); break;
                default: Console.WriteLine("Invalid option!"); break;
            }
        } while (option != 7);
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"\n🏆 SCORE: {_score} points");
        Console.WriteLine($"⭐ LEVEL: {_level}");
        Console.WriteLine($"🎯 Total goals: {_goals.Count}");
        int completed = _goals.Count(g => g.IsComplete());
        Console.WriteLine($"✅ Completed goals: {completed}\n");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("\nRegistered goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nNo goals registered yet.\n");
            return;
        }
        Console.WriteLine("\n--- GOAL LIST ---");
        foreach (var goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }
        Console.WriteLine();
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nGOAL TYPES:");
        Console.WriteLine("1. Simple (complete once)");
        Console.WriteLine("2. Eternal (earn points repeatedly)");
        Console.WriteLine("3. Checklist (complete X times)");
        Console.WriteLine("4. Negative (lose points - bad habit)");
        Console.Write("Which type? ");
        int type = int.Parse(Console.ReadLine());

        Console.Write("Goal name: ");
        string name = Console.ReadLine();
        Console.Write("Description: ");
        string desc = Console.ReadLine();

        Goal newGoal = null;

        if (type == 1)
        {
            Console.Write("Points upon completion: ");
            int pts = int.Parse(Console.ReadLine());
            newGoal = new SimpleGoal(name, desc, pts);
        }
        else if (type == 2)
        {
            Console.Write("Points per recording: ");
            int pts = int.Parse(Console.ReadLine());
            newGoal = new EternalGoal(name, desc, pts);
        }
        else if (type == 3)
        {
            Console.Write("Points per partial completion: ");
            int pts = int.Parse(Console.ReadLine());
            Console.Write("Number of times needed: ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("Bonus upon final completion: ");
            int bonus = int.Parse(Console.ReadLine());
            newGoal = new ChecklistGoal(name, desc, pts, target, bonus);
        }
        else if (type == 4)
        {
            Console.Write("Points to LOSE each occurrence: ");
            int pts = int.Parse(Console.ReadLine());
            newGoal = new NegativeGoal(name, desc, pts);
        }
        else
        {
            Console.WriteLine("Invalid type.");
            return;
        }

        _goals.Add(newGoal);
        Console.WriteLine("Goal created successfully!\n");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nNo goals to record. Create one first.\n");
            return;
        }

        ListGoalNames();
        Console.Write("Which goal did you accomplish? (number): ");
        int idx = int.Parse(Console.ReadLine()) - 1;
        if (idx < 0 || idx >= _goals.Count)
        {
            Console.WriteLine("Invalid index.");
            return;
        }

        Goal goal = _goals[idx];
        int pointsEarned = goal.RecordEvent();
        
        if (pointsEarned != 0)
        {
            AddPoints(pointsEarned);
            if (goal.IsComplete() && goal is ChecklistGoal)
            {
                Console.WriteLine($"🏅 CONGRATULATIONS! You completed the goal '{goal.GetName()}' and received the bonus! 🏅");
            }
        }
        else
        {
            Console.WriteLine($"Goal '{goal.GetName()}' is already completed (or cannot earn more points).");
        }
    }

    public void SaveGoals()
    {
        string filename = "eternalquest_save.txt";
        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine($"Progress saved to {filename}\n");
    }

    public void LoadGoals()
    {
        string filename = "eternalquest_save.txt";
        if (!File.Exists(filename))
        {
            Console.WriteLine("Save file not found.\n");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            _score = int.Parse(lines[0]);
            UpdateLevel();
            _goals.Clear();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                string type = parts[0];
                string name = parts[1];
                string desc = parts[2];
                int points = int.Parse(parts[3]);

                switch (type)
                {
                    case "SimpleGoal":
                        bool isComplete = bool.Parse(parts[4]);
                        _goals.Add(new SimpleGoal(name, desc, points, isComplete));
                        break;
                    case "EternalGoal":
                        _goals.Add(new EternalGoal(name, desc, points));
                        break;
                    case "ChecklistGoal":
                        int target = int.Parse(parts[4]);
                        int bonus = int.Parse(parts[5]);
                        int amount = int.Parse(parts[6]);
                        _goals.Add(new ChecklistGoal(name, desc, points, target, bonus, amount));
                        break;
                    case "NegativeGoal":
                        // points stored as positive, internally negative
                        _goals.Add(new NegativeGoal(name, desc, points));
                        break;
                    default:
                        Console.WriteLine($"Unknown type: {type}");
                        break;
                }
            }
            Console.WriteLine($"Progress loaded from {filename}. Score: {_score}, Level: {_level}\n");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error loading: {e.Message}\n");
        }
    }
}