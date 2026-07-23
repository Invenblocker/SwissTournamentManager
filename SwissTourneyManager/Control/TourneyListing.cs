using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control
{
    public class TourneyListing : ITourneyListing
    {
        protected Entry[] entries;
        protected Matchup[][] matchups;

        public IEntry[] Entries
        { get 
            {
                IEntry[] entries = new IEntry[this.entries.Length];
                for (int i = 0; i < this.entries.Length; i++)
                {
                    entries[i] = this.entries[i];
                }
                return entries;
            }
        }
        public IMatchup[][] Matchups 
        {
            get
            {
                IMatchup[][] matchups = new IMatchup[this.matchups.Length][];
                for (int a = 0; a < this.matchups.Length; a++)
                {
                    IMatchup[] round = new IMatchup[this.matchups[a].Length];
                    for (int b = 0; b < this.matchups[a].Length; b++)
                    {
                        round[b] = this.matchups[a][b];
                    }
                    matchups[a] = round;
                }
                return matchups;
            }
        }

        public TourneyListing(Entry[] entries, Matchup[][] matchups = null)
        {
            this.entries = entries;
            if (matchups != null)
            {
                this.matchups = new Matchup[0][];
            }
            else
            {
                this.matchups = matchups;
            }    
        }

        public TourneyListing(ITourneyListing data)
        {
            IEntry[] entryData = data.Entries;
            IMatchup[][] matchupData = data.Matchups;
            entries = new Entry[entryData.Length];
            Dictionary<IEntry, Entry> entryMap = new Dictionary<IEntry, Entry>();

            for (int i = 0; i < entries.Length; i++)
            {
                entries[i] = new Entry(entryData[i]);
                entryMap.Add(entryData[i], entries[i]);
            }

            matchups = new Matchup[matchupData.Length][];

            for (int a = 0; a < matchups.Length; a++)
            {
                matchups[a] = new Matchup[matchupData[a].Length];
                for (int b = 0; b < matchups[a].Length; b++)
                {
                    IMatchup matchup = matchupData[a][b];
                    matchups[a][b] = new Matchup(entryMap[matchup.FirstEntry], entryMap[matchup.SecondEntry], matchup.Result);
                }
            }
        }


        public IEntry[] GenerateRanking()
        {
            foreach (Entry entry in this.entries)
            {
                entry.Score = 0;
                entry.BuchholzScore = 0;
            }

            foreach (Matchup[] round in matchups)
            {
                foreach (Matchup matchup in round)
                {
                    switch (matchup.Result)
                    {
                        case MatchupResult.FirstWins:
                            matchup.FirstEntry.Score += 1;
                            break;
                        case MatchupResult.SecondWins:
                            matchup.SecondEntry.Score += 1;
                            break;
                        case MatchupResult.Draw:
                            matchup.FirstEntry.Score += 0.5;
                            matchup.SecondEntry.Score += 0.5;
                            break;
                    }
                }
            }

            foreach (Matchup[] round in matchups)
            {
                foreach (Matchup matchup in round)
                {
                    switch (matchup.Result)
                    {
                        case MatchupResult.FirstWins:
                            matchup.FirstEntry.BuchholzScore += matchup.SecondEntry.Score;
                            break;
                        case MatchupResult.SecondWins:
                            matchup.SecondEntry.BuchholzScore += matchup.FirstEntry.Score;
                            break;
                        case MatchupResult.Draw:
                            matchup.FirstEntry.BuchholzScore += matchup.SecondEntry.Score / 2;
                            matchup.SecondEntry.BuchholzScore += matchup.FirstEntry.Score / 2;
                            break;
                    }
                }
            }

            Entry[] entries = new Entry[Entries.Length];
            this.entries.CopyTo(entries, 0);

            Array.Sort(entries);
            Array.Reverse(entries);

            return entries;
        }

        public bool ReadyForNewRound()
        {
            if (matchups.Length <= 0) return true;

            Matchup[] lastRound = matchups[matchups.Length - 1];
            foreach (Matchup matchup in lastRound)
            {
                if (matchup.Result == MatchupResult.Pending) return false;
            }

            return true;
        }

        public IMatchup[] GenerateRound()
        {
            if (ReadyForNewRound())
            {
                Entry[] entries = new Entry[this.entries.Length];
                for (int i = 0; i < this.entries.Length; i++)
                {
                    entries[i] = this.entries[i];
                }

                int roundCount = matchups.Length;

                Dictionary<Entry, Entry[]> pastMatches = new Dictionary<Entry, Entry[]>();

                foreach (Entry entry in entries)
                {
                    pastMatches.Add(entry, new Entry[matchups.Length]);
                    entry.Score = 0;
                    entry.BuchholzScore = 0;
                }

                int roundNumber = 0;
                foreach (Matchup[] round in matchups)
                {
                    foreach (Matchup matchup in round)
                    {
                        pastMatches[matchup.firstEntry][roundNumber] = matchup.secondEntry;
                        pastMatches[matchup.secondEntry][roundNumber] = matchup.firstEntry;
                        switch (matchup.Result)
                        {
                            case MatchupResult.FirstWins:
                                matchup.FirstEntry.Score += 1;
                                break;
                            case MatchupResult.SecondWins:
                                matchup.SecondEntry.Score += 1;
                                break;
                            case MatchupResult.Draw:
                                matchup.FirstEntry.Score += 0.5;
                                matchup.SecondEntry.Score += 0.5;
                                break;
                        }
                    }
                    roundNumber++;
                }

                foreach (Matchup[] round in matchups)
                {
                    foreach (Matchup matchup in round)
                    {
                        switch (matchup.Result)
                        {
                            case MatchupResult.FirstWins:
                                matchup.FirstEntry.BuchholzScore += matchup.SecondEntry.Score;
                                break;
                            case MatchupResult.SecondWins:
                                matchup.SecondEntry.BuchholzScore += matchup.FirstEntry.Score;
                                break;
                            case MatchupResult.Draw:
                                matchup.FirstEntry.BuchholzScore += matchup.SecondEntry.Score / 2;
                                matchup.SecondEntry.BuchholzScore += matchup.FirstEntry.Score / 2;
                                break;
                        }
                    }
                }

                Array.Sort(entries);
                Array.Reverse(entries);
                
                List<Pairing> pairings = new List<Pairing>();

                bool IndexAvailable(int index)
                {
                    foreach (Pairing pairing in pairings)
                    {
                        if (pairing.Contains(index))
                        {
                            return false;
                        }
                    }
                    return true;
                }

                int matchupCount = entries.Length / 2;
                int rivalIndex = 1;
                while (pairings.Count < matchupCount)
                {
                    int firstIndex;
                    if (pairings.Count > 0)
                    {
                        firstIndex = pairings[pairings.Count - 1].firstIndex + 1;
                        while (!IndexAvailable(firstIndex))
                        {
                            firstIndex++;
                        }
                    }
                    else
                    {
                        firstIndex = 0;
                    }

                    Entry firstEntry = entries[firstIndex];
                    Entry secondEntry = null;
                    for (int i = rivalIndex; (i < entries.Length) && secondEntry == null; i++)
                    {
                        if ((!pastMatches[firstEntry].Contains(entries[i])) && (i > firstIndex) && (IndexAvailable(i)))
                        {
                            secondEntry = entries[i];
                            rivalIndex = i;
                        }
                    }

                    if (secondEntry != null)
                    {
                        //A Matchup was made, add it to the pairings.
                        pairings.Add(new Pairing(firstIndex, rivalIndex, firstEntry, secondEntry));
                        rivalIndex = firstIndex + 2;
                    }
                    else
                    {
                        //No matchup was made, remove the latest matchup and start the search for its second entry at one index greater than the previous one.
                        Pairing invalid = pairings[pairings.Count - 1];
                        pairings.Remove(invalid);
                        rivalIndex = invalid.secondIndex + 1;
                    }
                }

                Matchup[] newRound = new Matchup[pairings.Count];
                IMatchup[] output = new IMatchup[pairings.Count];
                for (int i = 0; i < pairings.Count; i++)
                {
                    newRound[i] = new Matchup(pairings[pairings.Count - i - 1].firstEntry, pairings[pairings.Count - i - 1].secondEntry);
                    output[i] = newRound[i];
                }

                Matchup[][] newMatchups = new Matchup[this.matchups.Length + 1][];
                for (int i = 0; i < this.matchups.Length; i++)
                {
                    newMatchups[i] = this.matchups[i];
                }
                newMatchups[matchups.Length] = newRound;
                matchups = newMatchups;

                return output;
            }
            else
            {
                return matchups[matchups.Length - 1];
            }
        }

        internal class Pairing
        {
            internal int firstIndex, secondIndex;
            internal Entry firstEntry, secondEntry;

            internal bool Contains(Entry entry)
            {
                return ((firstEntry == entry) || (secondEntry == entry));
            }

            internal bool Contains (int index)
            {
                return ((firstIndex == index) || (secondIndex == index));
            }

            internal Pairing(int firstIndex, int secondIndex, Entry firstEntry, Entry secondEntry)
            {
                this.firstIndex = firstIndex;
                this.secondIndex = secondIndex;
                this.firstEntry = firstEntry;
                this.secondEntry = secondEntry;
            }
        }
    }

    
}