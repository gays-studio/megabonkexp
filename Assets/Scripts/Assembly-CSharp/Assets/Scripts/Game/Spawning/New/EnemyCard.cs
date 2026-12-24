using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Menu.Shop;

namespace Assets.Scripts.Game.Spawning.New
{
	public class EnemyCard
	{
		private float costInfluenceOnWeight = 0.6f;

		public EnemyData enemy;

		public bool isElite;

		public float cost = 1f;

		public float weight = 1f;

		public EnemyCard(EnemyData enemy, bool isElite)
		{
			this.isElite = isElite;
			this.enemy = enemy;
			RefreshWeightAndCost();
		}

		public void RefreshWeightAndCost()
		{
			cost = enemy.creditCost;
			weight = 1f;
			if (isElite)
			{
				float num = PlayerStats.HasStats() ? (PlayerStats.GetStat(EStat.EliteSpawnIncrease) * 0.04f) : 0.04f;
				cost *= 2f;
				weight *= num;
			}
		}

		public new string ToString()
		{
			string text = EnumUtility.EnumToReadable(enemy.ToString());
			if (isElite)
			{
				text = "Elite " + text;
			}
			return string.Format("{0} |Cost: {1} | Weight: {2}", text, cost, weight);
		}
	}
}
