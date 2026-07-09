namespace Interfaces
{
	public interface ITourneyListing
	{
		public IEntry[] Entries { get; } 
        public IMatchup[][] Matchups { get; }

		public IMatchup[] GenerateRound();
		public IEntry[] GenerateRanking();
	}
}