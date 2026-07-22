using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control
{
    public class Matchup : IMatchup
    {
        internal Entry firstEntry, secondEntry;
        public IEntry FirstEntry {  get { return firstEntry; } }
        public IEntry SecondEntry { get { return secondEntry; } }
        public MatchupResult Result { get; set; }

        public Matchup (Entry firstEntry, Entry secondEntry, MatchupResult result = MatchupResult.Pending)
        {
            this.firstEntry = firstEntry;
            this.secondEntry = secondEntry;
            this.Result = result;
        }
    }
}
