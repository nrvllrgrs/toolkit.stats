using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

namespace ToolkitEngine.Stats
{
	/// <summary>
	/// Cost scales with the rank being purchased — each rank costs (newRank × multiplier).
	/// Example: World of Darkness at multiplier = 4.
	///
	///   Cost(2 → 3) = 3 × 4 = 12
	///   Cost(2 → 5) = (3×4) + (4×4) + (5×4) = 48
	/// </summary>
	[CreateAssetMenu(menuName = "Toolkit/Stats/Upgrade Cost/Multiplier", order = 411)]
	public class MultiplierAttributeUpgradeCost : AttributeUpgradeCost
	{
		[SerializeField, Min(1)]
		[Tooltip("Each rank costs (new rank value × this multiplier). Classic WoD uses 4.")]
		private int m_multiplier = 4;

		public int multiplier => m_multiplier;

		public override UniTask<int> GetCostAsync(
			int currentValue,
			int targetValue,
			ScriptMachine machine = null,
			CancellationToken cancellationToken = default)
		{
			int total = 0;
			for (int rank = currentValue; rank < targetValue; ++rank)
			{
				total += rank * m_multiplier;
			}
			return UniTask.FromResult(total);
		}
	}
}