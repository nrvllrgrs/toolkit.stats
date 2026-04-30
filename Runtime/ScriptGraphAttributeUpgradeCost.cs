using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using Unity.VisualScripting;
using ToolkitEngine.VisualScripting;

namespace ToolkitEngine.Stats
{
	[CreateAssetMenu(menuName = "Toolkit/Stats/Upgrade Cost/Script Graph", order = 413)]
    public class ScriptGraphAttributeUpgradeCost : AttributeUpgradeCost
    {
        #region Fields

        [SerializeField]
        [Tooltip("The Script Graph that implements the cost formula. " +
                 "This graph is shared across all attributes in the archetype.")]
        private ScriptGraphAsset m_script;

        [SerializeField]
        [Tooltip("The key used by the OnGraphCall node that computes the upgrade cost.")]
        private string m_costEventName = "GetUpgradeCost";

        [SerializeField, Min(1)]
        [Tooltip("Timeout in milliseconds before the graph call is abandoned.")]
        private int m_timeoutMilliseconds = 5000;

        #endregion

        #region Properties

        /// <summary>The Script Graph asset instantiated by <see cref="RuntimeArchetype"/>.</summary>
        public ScriptGraphAsset script => m_script;

        #endregion

        #region Methods

        public override async UniTask<int> GetCostAsync(
            int currentValue,
            int targetValue,
			ScriptMachine machine = null,
			CancellationToken cancellationToken = default)
        {
			using var bridge = new VisualScriptingBridge<int>();
			if (!bridge.CanRunGraph(machine, m_costEventName))
				return -1;

			var payload = new CostPayload(currentValue, targetValue);
			return await bridge.RunGraph(
				machine,
				m_costEventName,
				payload,
				cancellationToken,
				m_timeoutMilliseconds);
		}

        #endregion
    }

    /// <summary>
    /// Payload delivered to the OnGraphCall node in the cost formula graph.
    /// In your graph, cast the payload output to CostPayload to access these values.
    /// </summary>
    [Serializable]
    public class CostPayload
    {
        /// <summary>The attribute's current rank before the upgrade.</summary>
        public int currentValue;

        /// <summary>The rank being purchased (typically currentValue + 1).</summary>
        public int targetValue;

        public CostPayload(int currentValue, int targetValue)
        {
            this.currentValue = currentValue;
            this.targetValue = targetValue;
        }
    }
}
