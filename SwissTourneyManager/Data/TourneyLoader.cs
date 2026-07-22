using Interfaces;

namespace Data
{
    public class TourneyLoader
    {
        private TourneyData data;
        public ITourneyListing Tourney
        {
            get
            {
                return data;
            }
        }

        public TourneyLoader(string filePath)
        {
            using StreamReader reader = new StreamReader(filePath);
            if (reader.EndOfStream)
            {
                throw new InvalidDataException("The input file is empty.");
            }
            else
            {
                List<EntryData> entryData = new List<EntryData>();
                string? line = reader.ReadLine();
                while (line != null && line.Length > 0)
                {
                    EntryData entry = new EntryData();
                    entry.Name = line;
                    entryData.Add(entry);
                    line = reader.ReadLine();
                }
                IEntry[] entries = entryData.ToArray();
                data = new TourneyData();
                data.Entries = entries;
                if (reader.EndOfStream)
                {
                    data.Matchups = new IMatchup[0][];
                }
                else
                {
                    MatchupResult[] results = { MatchupResult.Pending, MatchupResult.FirstWins, MatchupResult.SecondWins, MatchupResult.Draw };
                    List<IMatchup[]> matchupsData = new List<IMatchup[]>();
                    line = reader.ReadLine();
                    while (line != null && line.Length > 0)
                    {
                        List<IMatchup> round = new List<IMatchup>();
                        while (line != null && line.Length > 0)
                        {
                            string[] lineData = line.Split(' ');
                            if (lineData.Length == 3)
                            {
                                int firstEntry;
                                int secondEntry;
                                int result;
                                if (int.TryParse(lineData[0], out firstEntry) && int.TryParse(lineData[1], out secondEntry) && int.TryParse(lineData[2], out result))
                                {
                                    MatchupData matchup = new MatchupData();
                                    matchup.FirstEntry = entries[firstEntry];
                                    matchup.SecondEntry = entries[secondEntry];
                                    matchup.Result = results[result];
                                    round.Add(matchup);
                                }
                                else
                                {
                                    throw new InvalidDataException("Non integer data found in matchup section of tournament file.");
                                }
                            }
                            else
                            {
                                throw new InvalidDataException("Line with invalid amount of spaces found in matchup section of tournament file.");
                            }
                            line = reader.ReadLine();
                        }
                        if (round.Count > 0)
                        {
                            matchupsData.Add(round.ToArray());
                        }
                        if (!reader.EndOfStream)
                        {
                            line = reader.ReadLine();
                        }
                    }
                    if (matchupsData.Count > 0)
                    {
                        data.Matchups = matchupsData.ToArray();
                    }
                    else
                    {
                        data.Matchups = new IMatchup[0][];
                    }
                }
            }
            reader.Close();
        }
    }
}
