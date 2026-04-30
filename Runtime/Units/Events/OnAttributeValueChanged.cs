using System;
using ToolkitEngine.VisualScripting;
using Unity.VisualScripting;

namespace ToolkitEngine.Stats.VisualScripting
{
	[UnitCategory("Events/Stats")]
	[UnitTitle("On Attribute Changed")]
	public class OnAttributeValueChanged : FilteredTargetEventUnit<AttributeEventArgs, Attribute>
	{
		#region Ports

		[DoNotSerialize]
		public ValueOutput natural { get; set; }

		[DoNotSerialize]
		public ValueOutput modified { get; set; }

		#endregion

		#region Fields

		private RuntimeAttribute m_runtimeAttr;

		#endregion

		#region Properties

		protected override bool showEventArgs => false;
		public override Type MessageListenerType => typeof(OnAttributeValueChangedMessageListener);

		#endregion

		#region Methods

		protected override void Definition()
		{
			base.Definition();

			natural = ValueOutput(nameof(natural), (flow) =>
			{
				return m_runtimeAttr.naturalValue;
			});

			modified = ValueOutput(nameof(modified), (flow) =>
			{
				return m_runtimeAttr.modifiedValue;
			});
		}

		protected override void StartListeningToManager()
		{
			StatManager.AttributeChanged += InvokeTrigger;
		}

		protected override void StopListeningToManager()
		{
			StatManager.AttributeChanged -= InvokeTrigger;
		}

		protected override void AssignArguments(Flow flow, AttributeEventArgs args)
		{
			base.AssignArguments(flow, args);
			m_runtimeAttr = args.attribute;
		}

		protected override Attribute GetFilterValue(AttributeEventArgs args) => args.attribute.source;

		#endregion
	}
}