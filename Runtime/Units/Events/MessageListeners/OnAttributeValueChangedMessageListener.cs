using Unity.VisualScripting;
using UnityEngine;

namespace ToolkitEngine.Stats.VisualScripting
{
	[AddComponentMenu("")]
	public class OnAttributeValueChangedMessageListener : MessageListener
    {
		private void Awake()
		{
			var archetype = GetComponentInParent<Archetype>();
			if (archetype == null)
				return;

			archetype.onAttributeChanged.AddListener((e) =>
			{
				EventBus.Trigger(nameof(OnAttributeValueChanged), gameObject, e.attribute);
			});
        }
	}
}