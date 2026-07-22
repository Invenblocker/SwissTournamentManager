using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    internal class MatchupData : IMatchup
    {
        public IEntry FirstEntry { get; set; }
        public IEntry SecondEntry { get; set; }
        public MatchupResult Result { get; set; }
    }
}
