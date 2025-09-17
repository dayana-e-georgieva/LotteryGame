namespace LotteryGame.Models
{
	internal class Player
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public decimal Balance { get; set; }
		public List<Ticket> Tickets { get; set; } = new();

		public Player(int id, string name, int balance = 10)
		{
			Id = id;
			Name = name;
			Balance = balance;
		}
	}
}
