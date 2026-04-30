using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

namespace ToolkitEngine.Stats
{
	public abstract class AttributeUpgradeCost : ScriptableObject
	{
		public abstract UniTask<int> GetCostAsync(
			int currentValue,
			int targetValue,
			ScriptMachine machine = null,
			CancellationToken cancellationToken = default);

		public UniTask<int> GetCostAsync(
			int currentValue,
			ScriptMachine machine = null,
			CancellationToken cancellationToken = default)
		{
			return GetCostAsync(currentValue, currentValue + 1, machine, cancellationToken);
		}
	}
}