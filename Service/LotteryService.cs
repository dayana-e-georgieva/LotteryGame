using LotteryGame.Models;
using LotteryGame.Repository;

namespace LotteryGame.Service
{
	internal class LotteryService : ILotteryService
	{
		private readonly IPlayerRepository playerRepo;
		private readonly ITicketRepository ticketRepo;
		private readonly IPrizeStrategy prizeStrategy;

		public LotteryService(IPlayerRepository playerRepo, ITicketRepository ticketRepo, IPrizeStrategy prizeStrategy)
		{
			this.playerRepo = playerRepo;
			this.ticketRepo = ticketRepo;
			this.prizeStrategy = prizeStrategy;
		}

		public void RunLotteryGame()
		{
			Console.WriteLine("=== Lottery Game ===");

			int totalPlayers = PromptPlayerCount();

			Player player1 = CreateHumanPlayer();
			playerRepo.AddPlayer(player1);

			AddCpuPlayers(totalPlayers);

			var allTickets = ticketRepo.GetAllTickets();
			int totalRevenue = CalculateRevenue(allTickets.Count);

			var usedTicketIds = new HashSet<int>();
			var winners = new Dictionary<int, (int winTickets, double winnings)>();
			double houseProfit = totalRevenue;

			AwardGrandPrize(allTickets, usedTicketIds, winners, ref houseProfit, totalRevenue);

			AwardTierPrizes(allTickets, usedTicketIds, winners, ref houseProfit, totalRevenue);

			PrintResults(winners, houseProfit);
		}

		private int PromptPlayerCount()
		{
			return PromptInt($"Enter total players ({Constants.MinPlayers}-{Constants.MaxPlayers}): ", Constants.MinPlayers, Constants.MaxPlayers);
		}

		private Player CreateHumanPlayer()
		{
			int p1Tickets = PromptInt($"Player 1: How many tickets ({Constants.MinTickets}-{Constants.MaxTickets})? ", Constants.MinTickets, Constants.MaxTickets);
			var player1 = new Player(1, "Player 1", Constants.StartBalance);

			AddTicketsForPlayer(player1, p1Tickets);
			return player1;
		}

		private void AddCpuPlayers(int totalPlayers)
		{
			var rnd = new Random();

			for (int i = 2; i <= totalPlayers; i++)
			{
				int cpuTickets = rnd.Next(Constants.MinTickets, Constants.MaxTickets + 1);
				var cpu = new Player(i, $"Player {i}", Constants.StartBalance);

				AddTicketsForPlayer(cpu, cpuTickets);
				playerRepo.AddPlayer(cpu);
			}
		}

		private static int CalculateRevenue(int ticketCount)
		{
			return ticketCount * Constants.TicketCost;
		}

		private void AwardGrandPrize(List<Ticket> allTickets, HashSet<int> usedTicketIds,
			Dictionary<int, (int winTickets, double winnings)> winners, ref double houseProfit, int totalRevenue)
		{
			var rnd = new Random();
			double grandPrizeValue = Math.Floor(totalRevenue * 0.5);

			var availableTickets = allTickets.Where(t => !usedTicketIds.Contains(t.Id)).ToList();
			var grandWinner = availableTickets[rnd.Next(availableTickets.Count)];

			usedTicketIds.Add(grandWinner.Id);
			winners[grandWinner.PlayerId] = (1, grandPrizeValue);
			houseProfit -= grandPrizeValue;
		}

		private void AwardTierPrizes(List<Ticket> allTickets, HashSet<int> usedTicketIds,
			Dictionary<int, (int winTickets, double winnings)> winners, ref double houseProfit, int totalRevenue)
		{
			var rnd = new Random();
			var tiers = prizeStrategy.GetPrizeTiers();

			foreach (var tier in tiers.Skip(1))
			{
				var availableTickets = allTickets.Where(t => !usedTicketIds.Contains(t.Id)).ToList();

				int ticketsToAward = (int)Math.Floor(tier.PercentageTickets * allTickets.Count);
				double tierPrizeValue = Math.Floor(totalRevenue * tier.PercentageRevenue);

				var tierWinners = availableTickets.OrderBy(_ => rnd.Next()).Take(ticketsToAward).ToList();
				if (ticketsToAward == 0 || tierWinners.Count == 0)
					continue;

				double perTicketPrize = Math.Floor(tierPrizeValue / tierWinners.Count);
				double allocatedPrize = perTicketPrize * tierWinners.Count;
				houseProfit -= allocatedPrize;

				foreach (var t in tierWinners)
				{
					usedTicketIds.Add(t.Id);

					if (!winners.ContainsKey(t.PlayerId))
						winners[t.PlayerId] = (0, 0);

					winners[t.PlayerId] = (
						winners[t.PlayerId].winTickets + 1,
						winners[t.PlayerId].winnings + perTicketPrize
					);
				}
			}
		}

		private void PrintResults(Dictionary<int, (int winTickets, double winnings)> winners, double houseProfit)
		{
			Console.WriteLine("=== Results ===");

			var sortedWinners = winners
				.OrderByDescending(kvp => kvp.Value.winnings)
				.ThenByDescending(kvp => kvp.Value.winTickets);

			foreach (var kvp in sortedWinners)
			{
				var player = playerRepo.GetAllPlayers().First(p => p.Id == kvp.Key);
				Console.WriteLine($"{player.Name} ({kvp.Value.winTickets}): ${kvp.Value.winnings}");
			}

			Console.WriteLine($"House Profit: ${houseProfit}");
		}

		private void AddTicketsForPlayer(Player player, int count)
		{
			for (int i = 0; i < count; i++)
			{
				var ticket = new Ticket(ticketRepo.GetAllTickets().Count + 1, player.Id);
				player.Tickets.Add(ticket);
				ticketRepo.AddTicket(ticket);
				player.Balance -= Constants.TicketCost;
			}
		}

		private static int PromptInt(string msg, int min, int max)
		{
			int value;
			do
			{
				Console.Write(msg);
				var raw = Console.ReadLine();
				if (!int.TryParse(raw, out value) || value < min || value > max)
				{
					Console.WriteLine("Try again.");
				}

			} while (value < min || value > max);

			return value;
		}
	}
}