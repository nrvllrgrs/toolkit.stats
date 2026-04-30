using System;
using NaughtyAttributes;
using UnityEngine;
using Unity.VisualScripting;

#if USE_SAVE_TOOLKIT
using ToolkitEngine.SaveManagement;
using System.Collections.Generic;
#endif

#if USE_UNITY_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace ToolkitEngine.Stats
{
	[CreateAssetMenu(menuName = "Toolkit/Stats/Attribute", order = 402)]
    public class Attribute : ScriptableObject
    {
		#region Fields

		[SerializeField, ReadOnly]
		private string m_id = Guid.NewGuid().ToString();

#if USE_UNITY_LOCALIZATION
		[SerializeField]
		private LocalizedString m_localizedName;

		[SerializeField]
		private LocalizedString m_localizedAcronym;

		[SerializeField]
		private LocalizedString m_localizedDescription;
#else
		[SerializeField]
		private string m_name;

		[SerializeField]
		private string m_acronym;

		[SerializeField]
		private string m_description;
#endif

		[SerializeField, Min(0)]
		private int m_defaultValue = 1;

		[SerializeField, Min(0)]
		private int m_maxValue = 1;

		[SerializeField]
		private Sprite m_icon;

		[SerializeField]
		private Color m_color = Color.white;

		[SerializeField]
		private ScriptGraphAsset m_script;

#if USE_SAVE_TOOLKIT
		[SerializeField]
		private SaveInt m_saveValue;
#endif
		#endregion

		#region Properties

		public string id => m_id;

		/// <summary>
		/// Name of asset
		/// </summary>
		public string assetName
		{
			get => base.name;
			set => base.name = value;
		}

		public new string name
		{
			get
			{
#if USE_UNITY_LOCALIZATION
				if (m_localizedName != null && !m_localizedName.IsEmpty)
				{
					try
					{
						return m_localizedName.GetLocalizedString();
					}
					catch (KeyNotFoundException)
					{
						Debug.LogWarning($"Localization key not found for {base.name} name, falling back to asset name");
						return base.name;
					}
				}
				return base.name;
#else
                return m_name;
#endif
			}
#if UNITY_EDITOR && !USE_UNITY_LOCALIZATION
            set => m_name = value;
#endif
		}

		public string acronym
		{
			get
			{
#if USE_UNITY_LOCALIZATION
				if (m_localizedAcronym != null && !m_localizedAcronym.IsEmpty)
				{
					try
					{
						return m_localizedAcronym.GetLocalizedString();
					}
					catch (KeyNotFoundException)
					{
						Debug.LogWarning($"Localization key not found for {base.name} acronym");
						return string.Empty;
					}
				}
				return string.Empty;
#else
                return m_acronym;
#endif
			}
#if UNITY_EDITOR && !USE_UNITY_LOCALIZATION
            set => m_acronym = value;
#endif
		}

		public string description
		{
			get
			{
#if USE_UNITY_LOCALIZATION
				if (m_localizedDescription != null && !m_localizedDescription.IsEmpty)
				{
					try
					{
						return m_localizedDescription.GetLocalizedString();
					}
					catch (KeyNotFoundException)
					{
						Debug.LogWarning($"Localization key not found for {base.name} description");
						return string.Empty;
					}
				}
				return string.Empty;
#else
                return m_description;
#endif
			}
#if UNITY_EDITOR && !USE_UNITY_LOCALIZATION
            set => m_description = value;
#endif
		}

#if USE_UNITY_LOCALIZATION
		public LocalizedString localizedName { get => m_localizedName; set => m_localizedName = value; }
		public LocalizedString localizedAcronym { get => m_localizedAcronym; set => m_localizedAcronym = value; }
		public LocalizedString localizedDescription { get => m_localizedDescription; set => m_localizedDescription = value; }
#endif
		public int defaultValue
		{
			get
			{
#if USE_SAVE_TOOLKIT
				if (m_saveValue.isDefined)
				{
					return m_saveValue.value;
				}
#endif
				return m_defaultValue;
			}
		}

		public int maxValue => m_maxValue;

		public Sprite icon
		{
			get => m_icon;

#if UNITY_EDITOR
			set => m_icon = value;
#endif
		}

		public Color color => m_color;

		public ScriptGraphAsset script => m_script;

		#endregion

		#region Methods

#if USE_SAVE_TOOLKIT
		public void ResetSaveValue()
		{
			SaveManager.ResetValue(m_saveValue);
		}
#endif
		#endregion
	}

	[Serializable]
	public class RuntimeAttribute
	{
		#region Fields

		private Attribute m_source;
		private int m_naturalValue;
		private int m_modifier;

		#endregion

		#region Events

		public Action<RuntimeAttribute> ValueChanged;

		#endregion

		#region Properties

		public Attribute source => m_source;

		/// <summary>
		/// Unmodified attribute value
		/// </summary>
		public int naturalValue
		{
			get => m_naturalValue;
			set
			{
				value = Mathf.Clamp(value, 0, m_source.maxValue);

				// No change, skip
				if (m_naturalValue == value)
					return;

				m_naturalValue = value;
				ValueChanged?.Invoke(this);
			}
		}

		/// <summary>
		/// Modifier applied on top of the natural value (e.g. from equipment or effects)
		/// </summary>
		public int modifier
		{
			get => m_modifier;
			set
			{
				// No change, skip
				if (m_modifier == value)
					return;

				m_modifier = value;
				ValueChanged?.Invoke(this);
			}
		}

		/// <summary>
		/// Effective attribute value after applying the modifier
		/// </summary>
		public int modifiedValue => Mathf.Clamp(m_naturalValue + m_modifier, 0, m_source.maxValue);

		/// <summary>
		/// Indicates whether naturual value is at the attribute maximum
		/// </summary>
		public bool isNaturalMaximum => m_naturalValue == m_source.maxValue;

		/// <summary>
		/// Indicates whether modified value is at the attribute maximum
		/// </summary>
		public bool isModifiedMaximum => naturalValue == m_source.maxValue;

		#endregion

		#region Constructors

		public RuntimeAttribute(Attribute source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			m_source = source;
		}

		#endregion
	}
}