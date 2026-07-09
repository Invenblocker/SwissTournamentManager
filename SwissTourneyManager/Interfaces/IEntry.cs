namespace Interfaces
{
    public interface IEntry : IComparable<IEntry>
    {
        public string Name { get; }
        public double Score { get; set; }
        public double BuchholzScore { get; set; }
    }
}
