namespace LotteryGame.Models
{
	internal class PrizeTier
	{
		public string Name { get; }
		public double PercentageTickets { get; }
		public double PercentageRevenue { get; }
		public PrizeTier(string name, double pctTickets, double pctRevenue)
		{
			Name = name;
			PercentageTickets = pctTickets;
			PercentageRevenue = pctRevenue;
		}
	}
}
