using UnityEngine;
using UnityEditor;
using ToolkitEngine.Stats;
using Unity.VisualScripting;

#if USE_SAVE_TOOLKIT
using ToolkitEngine.SaveManagement;
#endif

namespace ToolkitEditor.Stats
{
    [CustomEditor(typeof(Attribute))]
    public class AttributeEditor : BaseToolkitEditor
    {
		#region Fields

		protected Attribute m_attribute;

		protected SerializedProperty m_id;

#if USE_UNITY_LOCALIZATION
		protected SerializedProperty m_localizedName;
		protected SerializedProperty m_localizedAcronym;
		protected SerializedProperty m_localizedDescription;
#else
        protected SerializedProperty m_name;
		protected SerializedProperty m_acronym;
        protected SerializedProperty m_description;
#endif

		protected SerializedProperty m_defaultValue;
		protected SerializedProperty m_maxValue;

		protected SerializedProperty m_icon;
		protected SerializedProperty m_color;

		protected SerializedProperty m_script;

#if USE_SAVE_TOOLKIT
		protected SerializedProperty m_saveValue;
#endif
		#endregion

		#region Methods

		protected void OnEnable()
		{
			m_attribute = target as Attribute;

			m_id = serializedObject.FindProperty(nameof(m_id));

#if USE_UNITY_LOCALIZATION
			m_localizedName = serializedObject.FindProperty(nameof(m_localizedName));
			m_localizedAcronym = serializedObject.FindProperty(nameof(m_localizedAcronym));
			m_localizedDescription = serializedObject.FindProperty(nameof(m_localizedDescription));
#else
            m_name = serializedObject.FindProperty(nameof(m_name));
			m_acronym = serializedObject.FindProperty(nameof(m_acronym));
            m_description = serializedObject.FindProperty(nameof(m_description));
#endif

			m_defaultValue = serializedObject.FindProperty(nameof(m_defaultValue));
			m_maxValue = serializedObject.FindProperty(nameof(m_maxValue));

			m_icon = serializedObject.FindProperty(nameof(m_icon));
			m_color = serializedObject.FindProperty(nameof(m_color));

			m_script = serializedObject.FindProperty(nameof(m_script));

#if USE_SAVE_TOOLKIT
			m_saveValue = serializedObject.FindProperty(nameof(m_saveValue));
#endif
	}

	protected override void DrawProperties()
		{
			EditorGUI.BeginDisabledGroup(true);
			{
				EditorGUILayout.PropertyField(m_id, new GUIContent("ID"));
			}
			EditorGUI.EndDisabledGroup();

#if USE_UNITY_LOCALIZATION
			EditorGUILayout.PropertyField(m_localizedName, new GUIContent("Name"));
			EditorGUILayout.PropertyField(m_localizedAcronym, new GUIContent("Acronym"));
			EditorGUILayout.PropertyField(m_localizedDescription, new GUIContent("Description"));
#else
            EditorGUILayout.PropertyField(m_name);
			EditorGUILayout.PropertyField(m_acronym);
			EditorGUILayout.PropertyField(m_description);
#endif
			EditorGUILayout.ObjectField(m_icon, typeof(Sprite), GUILayout.Height(64), GUILayout.Width(64 + EditorGUIUtility.labelWidth));
			EditorGUILayout.PropertyField(m_color);

			EditorGUILayout.Separator();

#if USE_SAVE_TOOLKIT
			EditorGUILayout.PropertyField(m_saveValue, new GUIContent("Default Value"));
			if (m_saveValue.boxedValue != null
				&& m_saveValue.boxedValue is SaveVariable saveVar
				&& !saveVar.isDefined)
			{
				++EditorGUI.indentLevel;
				{
					EditorGUILayout.PropertyField(m_defaultValue, new GUIContent(" "));
				}
				--EditorGUI.indentLevel;
			}
#else
			EditorGUILayout.PropertyField(m_defaultValue);
#endif
			EditorGUILayout.PropertyField(m_maxValue);

			EditorGUILayout.Separator();

			EditorGUILayoutUtility.ScriptableObjectField<ScriptGraphAsset>(m_script, m_attribute);
		}

		#endregion
	}
}