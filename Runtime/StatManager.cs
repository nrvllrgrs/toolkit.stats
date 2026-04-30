using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToolkitEngine.Stats
{
	public class AttributeEventArgs : EventArgs
	{
		#region Properties

		public RuntimeArchetype archetype { get; private set; }
		public RuntimeAttribute attribute { get; private set; }

		#endregion

		#region Constructors

		public AttributeEventArgs(RuntimeArchetype archetype, RuntimeAttribute attribute)
		{
			this.archetype = archetype;
			this.attribute = attribute;
		}

		#endregion
	}

	public class StatManager : Subsystem<StatManager>
	{
		#region Fields

		private Dictionary<ArchetypeType, Archetype> m_archetypeMap = new();

		#endregion

		#region Events

		public static event Action<AttributeEventArgs> AttributeChanged;

		#endregion

		#region Archetype Methods

		public static void Register(Archetype archetype)
		{
			if (archetype?.source == null)
				return;

			if (CastInstance.m_archetypeMap.ContainsKey(archetype.source))
			{
				Debug.LogError($"{archetype.source} already registered as Archetype. Cannot register!");
				return;
			}

			archetype.onAttributeChanged.AddListener(Archetype_AttributeChanged);
			CastInstance.m_archetypeMap.Add(archetype.source, archetype);
		}

		public static void Unregister(Archetype archetype)
		{
			if (archetype?.source == null)
				return;

			archetype.onAttributeChanged.RemoveListener(Archetype_AttributeChanged);
			CastInstance.m_archetypeMap.Remove(archetype.source);
		}

		public static bool TryGetArchetype(ArchetypeType archetypeType, out Archetype archetype)
		{
			return CastInstance.m_archetypeMap.TryGetValue(archetypeType, out archetype);
		}

		#endregion

		#region Callbacks

		private static void Archetype_AttributeChanged(AttributeEventArgs e)
		{
			AttributeChanged?.Invoke(e);
		}

		#endregion
	}
}