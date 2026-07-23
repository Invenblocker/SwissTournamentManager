using Interfaces;

namespace Control
{
    public class Entry : IEntry
    {
        public string Name { get; set; }
        public double Score { get; set; }
        public double BuchholzScore {  get; set; }

        public int CompareTo(IEntry? other)
        {
            if (other == null)
            {
                return 1;
            }
            else
            {
                if (Score != other.Score)
                {
                    return (Score.CompareTo(other.Score));
                }
                else if (BuchholzScore != other.BuchholzScore)
                {
                    return (BuchholzScore.CompareTo(other.BuchholzScore));
                }
                else
                {
                    return (Name.CompareTo(other.Name));
                }
            }
        }

        public Entry(IEntry data)
        {
            this.Name = data.Name;
            this.Score = data.Score;
            this.BuchholzScore = data.BuchholzScore;
        }

        public override string ToString()
        {
            return Name + ", " + Score + " (" + BuchholzScore + ")";
        }
    }
}
