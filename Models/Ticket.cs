namespace LotteryGame.Models
{
	internal class Ticket
	{
		public int Id { get; set; }
		public int PlayerId { get; set; }

		public Ticket(int id, int playerId)
		{
			Id = id;
			PlayerId = playerId;
		}
	}
}
