using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using ToolkitEngine.SceneManagement;
using ToolkitEngine.VisualScripting;
using System.Threading;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ToolkitEngine.Stats
{
	[CreateAssetMenu(menuName = "Toolkit/Stats/Archetype", order = 401)]
	public class ArchetypeType : ScriptableObject
	{
		#region Fields

		[SerializeField]
		private string m_name;

		[SerializeField]
		private string m_description;

		[SerializeField]
		private List<Attribute> m_attributes = new();

		[SerializeField]
		[Tooltip("Defines the formula used when upgrading any attribute in this archetype. " +
				 "Leave null if attributes cannot be upgraded.")]
		private AttributeUpgradeCost m_upgradeCost;

		#endregion

		#region Properties

		public new string name { get => m_name; set => m_name = value; }
		public string description => m_description;
		public List<Attribute> attributes => m_attributes;

		public AttributeUpgradeCost upgradeCost => m_upgradeCost;

		/// <summary>True if this archetype participates in the upgrade economy.</summary>
		public bool isUpgradeable => m_upgradeCost != null;

		#endregion
	}

	[Serializable]
	public class RuntimeArchetype
	{
		#region Fields

		private ArchetypeType m_source;
		//private List<RuntimeAttribute> m_attributes = new();
		private Dictionary<Attribute, RuntimeAttribute> m_attributeMap = new();
		private Dictionary<Attribute, ScriptMachine> m_attributeMachines = new();

		/// <summary>
		/// ScriptMachine for the archetype-level upgrade cost graph, if the
		/// cost formula is a <see cref="ScriptGraphAttributeUpgradeCost"/>.
		/// </summary>
		private ScriptMachine m_costMachine;

		#endregion

		#region Events

		public Action<AttributeEventArgs> AttributeChanged;

		#endregion

		#region Properties

		public ArchetypeType source => m_source;
		public IEnumerable<RuntimeAttribute> attributes => m_attributeMap.Values;

		#endregion

		#region Constructors

		public RuntimeArchetype(ArchetypeType source)
			: this(source, null)
		{ }

		public RuntimeArchetype(ArchetypeType source, Archetype archetype)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			m_source = source;

#if UNITY_EDITOR
			// This will be true during the transition from edit to play mode
			if (EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying)
			{
				EditorApplication.delayCall += () => Initialize(archetype);
				return;
			}

			if (!Application.isPlaying)
				return;
#endif

			Initialize(archetype);
		}

		private void Initialize(Archetype archetype)
		{
			if (archetype == null)
			{
				var obj = new GameObject(source.name);
				UnityEngine.Object.DontDestroyOnLoad(obj);
				archetype = obj.AddComponent<Archetype>();
				archetype.source = source;

				// Register to StatManager to create map between ArchetypeType and gameObject
				StatManager.Register(archetype);
			}

			// Initialize runtime attributes
			foreach (var attr in m_source.attributes)
			{
				var runtimeAttr = new RuntimeAttribute(attr);
				runtimeAttr.naturalValue = attr.defaultValue;
				runtimeAttr.ValueChanged += Attribute_ValueChanged;
				m_attributeMap.Add(attr, runtimeAttr);

				// Instantiate attribute scriptGraphs, if exists
				InstantiateScriptGraph(attr, archetype.gameObject);
			}

			// One cost formula machine for the whole archetype
			InstantiateCostScriptGraph(archetype.gameObject);

			// Assign AFTER attributes have been initialized so attributes exist
			archetype.runtimeArchetype = this;
		}

		private void InstantiateScriptGraph(Attribute attr, GameObject obj)
		{
			if (attr.script == null)
				return;

			var tracker = new GameObject($"{attr.name} Tracker");
			tracker.transform.SetParent(obj.transform, false);

			var machine = tracker.AddComponent<ScriptMachine>();
			machine.SetScriptGraph(attr.script);

			m_attributeMachines.Add(attr, machine);
		}

		private void InstantiateCostScriptGraph(GameObject obj)
		{
			if (m_source.upgradeCost is not ScriptGraphAttributeUpgradeCost graphCost)
				return;

			if (graphCost.script == null)
			{
				Debug.LogWarning(
					$"[{nameof(RuntimeArchetype)}] '{m_source.name}' has a " +
					$"{nameof(ScriptGraphAttributeUpgradeCost)} with no ScriptGraphAsset assigned.");
				return;
			}

			var tracker = new GameObject("Upgrade Cost Tracker");
			tracker.transform.SetParent(obj.transform, false);

			m_costMachine = tracker.AddComponent<ScriptMachine>();
			m_costMachine?.SetScriptGraph(graphCost.script);
		}

		#endregion

		#region Attribute Methods

		public bool HasRuntimeAttribute(Attribute attr) => m_attributeMap.ContainsKey(attr);

		public bool TryGetRuntimeAttribute(Attribute attr, out RuntimeAttribute runtimeAttr)
		{
			return m_attributeMap.TryGetValue(attr, out runtimeAttr);
		}

		public bool TryGetScriptMachine(Attribute attr, out ScriptMachine machine)
		{
			return m_attributeMachines.TryGetValue(attr, out machine);
		}

		public async void ForceAttributeNotification()
		{
			// All sorts of bad happens if invoking script graph before scene is finished loading
			await UniTask.WaitWhile(() => SceneManager.isLoading);

			foreach (var attr in attributes)
			{
				attr.ValueChanged?.Invoke(attr);
			}
		}

		private void Attribute_ValueChanged(RuntimeAttribute attr)
		{
			AttributeChanged?.Invoke(new AttributeEventArgs(this, attr));
		}

		#endregion

		#region Upgrade Methods

		public UniTask<int> GetUpgradeCost(Attribute attr, CancellationToken cancellationToken = default)
		{
			if (!m_source.isUpgradeable)
				return UniTask.FromResult(-1);

			if (!m_attributeMap.TryGetValue(attr, out var runtimeAttr))
				return UniTask.FromResult(-1);

			return m_source.upgradeCost.GetCostAsync(runtimeAttr.naturalValue, m_costMachine, cancellationToken);
		}

		public void Upgrade(Attribute attr)
		{
			if (!m_attributeMap.TryGetValue(attr, out var runtimeAttr))
				return;

			++runtimeAttr.naturalValue;
		}

		public void Downgrade(Attribute attr)
		{
			if (!m_attributeMap.TryGetValue(attr, out var runtimeAttr))
				return;

			--runtimeAttr.naturalValue;
		}

		#endregion
	}
}