using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IMatchup
    {
        public IEntry FirstEntry { get; }
        public IEntry SecondEntry { get; }
        public MatchupResult Result { get; }
    }
}
