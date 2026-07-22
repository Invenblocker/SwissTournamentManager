// See https://aka.ms/new-console-template for more information
using Data;
using Interfaces;

class Program
{
    public static void Main(string[] args)
    {
        StreamWriter writer = new StreamWriter("testFile.txt");
        writer.WriteLine("Hello World");
        writer.Close();
        Console.WriteLine("Welcome to the Swiss Tourney Manager, please input file path.");
        string? path = Console.ReadLine();
        while (!File.Exists(path))
        {
            Console.WriteLine("File not found at the given path, please enter a valid path.");
            path = Console.ReadLine();
        }
        TourneyLoader loader = new TourneyLoader(path);
        Console.WriteLine("\nThe entries in the tournament are:");
        for (int i = 0; i < loader.Tourney.Entries.Length; i++)
        {
            Console.Write(i + 1);
            Console.WriteLine(". " + loader.Tourney.Entries[i].Name);
        }

        Console.WriteLine("\n\nThe matchups in the tournament have been:");
        for (int a = 0; a < loader.Tourney.Matchups.Length; a++)
        {
            Console.WriteLine("Round " + (a+1).ToString() + ".");
            for (int b = 0; b < loader.Tourney.Matchups[a].Length; b++)
            {
                Console.Write(b + 1);
                IMatchup matchup = loader.Tourney.Matchups [a][b];
                Console.Write(". " + matchup.FirstEntry.Name + " vs. " + matchup.SecondEntry.Name + ": ");
                switch (matchup.Result)
                {
                    case MatchupResult.Pending:
                        Console.WriteLine("Result pendinng");
                        break;
                    case MatchupResult.FirstWins:
                        Console.WriteLine(matchup.FirstEntry.Name + " wins");
                        break;
                    case MatchupResult.SecondWins:
                        Console.WriteLine(matchup.SecondEntry.Name + " wins");
                        break;
                    case MatchupResult.Draw:
                        Console.WriteLine("Draw");
                        break;
                }
            }
            Console.WriteLine("\n");
        }
    }
}
