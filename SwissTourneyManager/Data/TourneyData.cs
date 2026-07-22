using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    internal class TourneyData : ITourneyListing
    {
        public IEntry[] Entries { get; set; }
        public IMatchup[][] Matchups { get; set; }

        public IEntry[] GenerateRanking()
        {
            throw new NotImplementedException();
        }

        public IMatchup[] GenerateRound()
        {
            throw new NotImplementedException();
        }
    }
}
