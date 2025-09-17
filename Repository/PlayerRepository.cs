using LotteryGame.Models;

namespace LotteryGame.Repository
{
	internal class PlayerRepository : IPlayerRepository
	{
		private readonly List<Player> players = new();

		public List<Player> GetAllPlayers() => players;
		public void AddPlayer(Player player) => players.Add(player);
	}
}
