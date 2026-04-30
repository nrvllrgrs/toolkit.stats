using UnityEngine;
using UnityEditor;
using ToolkitEngine.Stats;

namespace ToolkitEditor.Stats
{
    [CustomEditor(typeof(Archetype))]
    public class ArchetypeEditor : BaseToolkitEditor
    {
		#region Fields

		protected Archetype m_source;

		protected SerializedProperty m_archetype;
		protected SerializedProperty m_initializeOnAwake;
		protected SerializedProperty m_onAttributeChanged;

		#endregion

		#region Methods

		private void OnEnable()
		{
			m_source = target as Archetype;
			m_archetype = serializedObject.FindProperty(nameof(m_archetype));
			m_initializeOnAwake = serializedObject.FindProperty(nameof(m_initializeOnAwake));
			m_onAttributeChanged = serializedObject.FindProperty(nameof(m_onAttributeChanged));
		}

		protected override void DrawProperties()
		{
			EditorGUILayout.PropertyField(m_archetype);
			EditorGUILayout.PropertyField(m_initializeOnAwake);

			if (m_archetype.objectReferenceValue != null)
			{
				if (EditorGUILayoutUtility.Foldout(m_archetype, "Attributes"))
				{
					if (Application.isPlaying && m_source != null)
					{
						foreach (var attr in m_source.attributes)
						{
							string modifier = string.Empty;
							if (attr.modifier != 0)
							{
								modifier = attr.modifier.ToString();
								if (attr.modifier > 0)
								{
									modifier = "+" + modifier;
								}
								modifier = $" ({modifier})";
							}

							EditorGUILayout.LabelField(
								attr.source.name,
								$"{attr.naturalValue}{modifier} / {attr.source.maxValue}");
						}
					}
				}
			}
		}

		protected override void DrawEvents()
		{
			if (EditorGUILayoutUtility.Foldout(m_onAttributeChanged, "Events"))
			{
				EditorGUILayout.PropertyField(m_onAttributeChanged);
			}
		}

		#endregion
	}
}