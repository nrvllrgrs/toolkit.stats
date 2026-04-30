using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

namespace ToolkitEngine.Stats
{
	/// <summary>
	/// Flat cost per rank — identical cost regardless of current value.
	/// Example: D&D point-buy at costPerRank = 1.
	///
	///   Cost(2 → 3) = 1
	///   Cost(2 → 5) = 3   (3 ranks × 1)
	/// </summary>
	[CreateAssetMenu(menuName = "Toolkit/Stats/Upgrade Cost/Flat", order = 410)]
	public class FlatAttributeUpgradeCost : AttributeUpgradeCost
	{
		[SerializeField, Min(1)]
		[Tooltip("Currency spent per rank purchased, regardless of the attribute's current value.")]
		private int m_costPerRank = 1;

		public int costPerRank => m_costPerRank;

		public override UniTask<int> GetCostAsync(
			int currentValue,
			int targetValue,
			ScriptMachine machine = null,
			CancellationToken cancellationToken = default)
		{
			int ranks = Mathf.Max(0, targetValue - currentValue);
			return UniTask.FromResult(ranks * m_costPerRank);
		}
	}
}