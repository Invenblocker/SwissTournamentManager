// See https://aka.ms/new-console-template for more information
using Control;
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
        TourneyListing tourney = new TourneyListing(loader.Tourney);
        Console.WriteLine("\nThe entries in the tournament are:");
        IEntry[] ranking = tourney.GenerateRanking();
        for (int i = 0; i < ranking.Length; i++)
        {
            Console.WriteLine((i + 1).ToString() + ". " + ranking[i].Name + ": " + ranking[i].Score + " (" + ranking[i].BuchholzScore + ")");
        }

        tourney.GenerateRound();

        Console.WriteLine("\n\nThe matchups in the tournament have been:");
        for (int a = 0; a < tourney.Matchups.Length; a++)
        {
            Console.WriteLine("Round " + (a+1).ToString() + ".");
            for (int b = 0; b < tourney.Matchups[a].Length; b++)
            {
                Console.Write(b + 1);
                IMatchup matchup = tourney.Matchups [a][b];
                Console.Write(". " + matchup.FirstEntry.Name + " vs. " + matchup.SecondEntry.Name + ": ");
                switch (matchup.Result)
                {
                    case MatchupResult.Pending:
                        Console.WriteLine("Result pending");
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
