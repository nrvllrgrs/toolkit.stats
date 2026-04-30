using NaughtyAttributes;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace ToolkitEngine.Stats
{
    public class Archetype : MonoBehaviour
    {
		#region Fields

		[SerializeField]
		private ArchetypeType m_archetype;

		[SerializeField]
		private bool m_initializeOnAwake = false;

		private RuntimeArchetype m_runtimeArchetype;

		#endregion

		#region Events

		public ArchetypeType source
		{
			get => m_archetype;
			internal set => m_archetype = value;
		}

		[SerializeField, Foldout("Event")]
		private UnityEvent<AttributeEventArgs> m_onAttributeChanged = new();

		#endregion

		#region Properties

		internal RuntimeArchetype runtimeArchetype
		{
			get => m_runtimeArchetype;
			set
			{
				// No change, skip
				if (m_runtimeArchetype == value)
					return;

				if (m_runtimeArchetype != null)
				{
					m_runtimeArchetype.AttributeChanged -= Archetype_AttributeChanged;
				}

				m_runtimeArchetype = value;

				if (m_runtimeArchetype != null)
				{
					m_archetype = m_runtimeArchetype.source;
					m_runtimeArchetype.AttributeChanged += Archetype_AttributeChanged;
					m_runtimeArchetype.ForceAttributeNotification();
				}
			}
		}

		public IEnumerable<RuntimeAttribute> attributes => runtimeArchetype?.attributes;

		public UnityEvent<AttributeEventArgs> onAttributeChanged => m_onAttributeChanged;

		#endregion

		#region Methods

		private void Awake()
		{
			if (m_initializeOnAwake)
			{
				runtimeArchetype = new RuntimeArchetype(m_archetype, this);
			}
		}

		public bool TryGetRuntimeAttribute(Attribute attr, out RuntimeAttribute runtimeAttr)
		{
			return m_runtimeArchetype.TryGetRuntimeAttribute(attr, out runtimeAttr);
		}

		public bool TryGetScriptMachine(Attribute attr, out ScriptMachine machine)
		{
			return m_runtimeArchetype.TryGetScriptMachine(attr, out machine);
		}

		#endregion

		#region Callbacks

		private void Archetype_AttributeChanged(AttributeEventArgs e)
		{
			m_onAttributeChanged?.Invoke(e);
		}

		#endregion
	}
}