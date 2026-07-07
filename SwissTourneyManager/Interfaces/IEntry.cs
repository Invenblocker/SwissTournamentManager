namespace Interfaces
{
    public interface IEntry : IComparable<IEntry>
    {
        public string Name { get; }
        public int Score { get; }
        public int BuchholzScore { get; }
        public IMatchup[] Matcups { get; }
    }
}
