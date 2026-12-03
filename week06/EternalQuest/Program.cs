// EXCEEDING REQUIREMENTS:
// 1. Added a NegativeGoal class that subtracts points for bad habits.
// 2. Added a Level System where every 1000 points increases the player's level.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.Clear();

            manager.DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");

            Console.Write("Select a choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;

                case "2":
                    manager.ListGoals();
                    Console.ReadLine();
                    break;

                case "3":
                    manager.ListGoals();

                    Console.Write("Which goal did you complete? ");

                    int goal =
                        int.Parse(Console.ReadLine()) - 1;

                    manager.RecordEvent(goal);

                    Console.ReadLine();
                    break;

                case "4":
                    Console.Write("Filename: ");
                    manager.SaveGoals(Console.ReadLine());
                    break;

                case "5":
                    Console.Write("Filename: ");
                    manager.LoadGoals(Console.ReadLine());
                    break;

                case "6":
                    running = false;
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("Goal Types:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.WriteLine("4. Negative Goal");

        int type = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Description: ");
        string description = Console.ReadLine();

        Console.Write("Points: ");
        int points = int.Parse(Console.ReadLine());

        switch (type)
        {
            case 1:
                manager.AddGoal(
                    new SimpleGoal(name, description, points));
                break;

            case 2:
                manager.AddGoal(
                    new EternalGoal(name, description, points));
                break;

            case 3:

                Console.Write("Target Count: ");
                int target = int.Parse(Console.ReadLine());

                Console.Write("Bonus: ");
                int bonus = int.Parse(Console.ReadLine());

                manager.AddGoal(
                    new ChecklistGoal(
                        name,
                        description,
                        points,
                        target,
                        bonus));

                break;

            case 4:

                manager.AddGoal(
                    new NegativeGoal(
                        name,
                        description,
                        points));

                break;
        }
    }
}
    
