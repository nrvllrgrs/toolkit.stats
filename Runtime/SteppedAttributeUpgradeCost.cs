using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

namespace ToolkitEngine.Stats
{
	/// <summary>
	/// Cost changes at defined rank thresholds — cheap early ranks, expensive later ones.
	///
	/// Configure thresholds sorted by minRank ascending; the highest matching tier wins.
	///   minRank 1, costPerRank 1   → ranks 1–4 cost 1 each
	///   minRank 5, costPerRank 3   → ranks 5+ cost 3 each
	/// </summary>
	[CreateAssetMenu(menuName = "Toolkit/Stats/Upgrade Cost/Stepped", order = 412)]
	public class SteppedAttributeUpgradeCost : AttributeUpgradeCost
	{
		[Serializable]
		public class Threshold
		{
			[Tooltip("This cost-per-rank applies at this rank and above (inclusive).")]
			public int minRank = 1;

			[Min(1)]
			public int costPerRank = 1;
		}

		[SerializeField]
		[Tooltip("Cost tiers sorted by minRank ascending. Highest matching threshold wins.")]
		private Threshold[] m_thresholds = { new Threshold() };

		public override UniTask<int> GetCostAsync(
			int currentValue,
			int targetValue,
			ScriptMachine machine = null,
			CancellationToken cancellationToken = default)
		{
			int total = 0;
			for (int rank = currentValue; rank < targetValue; ++rank)
			{
				total += GetCostForRank(rank);
			}
			return UniTask.FromResult(total);
		}

		private int GetCostForRank(int rank)
		{
			for (int i = m_thresholds.Length - 1; i >= 0; i--)
			{
				if (rank >= m_thresholds[i].minRank)
					return m_thresholds[i].costPerRank;
			}
			return 1;
		}
	}
}