namespace Mission10.Data
{
    public class Team
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;

        // Navigation
        public ICollection<Bowler> Bowlers { get; set; } = new List<Bowler>();
    }
}
