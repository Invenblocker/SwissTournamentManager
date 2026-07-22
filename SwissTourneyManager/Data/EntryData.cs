using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    internal class EntryData : IEntry
    {
        public string Name { get; set; }
        public double Score { get; set; }
        public double BuchholzScore { get; set; }

        public int CompareTo(IEntry? other)
        {
            if (other == null)
            {
                return 1;
            }
            else
            {
                if (Score == other.Score)
                {
                    if (BuchholzScore == other.BuchholzScore)
                    {
                        return Name.CompareTo(other.Name);
                    }
                    else
                    {
                        return BuchholzScore.CompareTo(other.BuchholzScore);
                    }
                }
                else
                {
                    return Score.CompareTo(other.Score);
                }
            }
        }
    }
}
