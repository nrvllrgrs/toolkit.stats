using Unity.VisualScripting;

namespace ToolkitEngine.Stats.VisualScripting
{
	[UnitCategory("Stats")]
	[UnitTitle("Get Attribute Value")]
	public class GetAttributeValue : Unit
    {
		#region Ports

		[DoNotSerialize, PortLabelHidden]
		public ControlInput enter { get; set; }

		[DoNotSerialize, PortLabelHidden]
		public ControlOutput exit { get; set; }

		[DoNotSerialize, PortLabelHidden]
		public ValueInput runtimeArchetype { get; set; }

		[DoNotSerialize, PortLabelHidden]
		public ValueInput attribute { get; set; }

		[DoNotSerialize]
		public ValueOutput natural { get; set; }

		[DoNotSerialize]
		public ValueOutput modified { get; set; }

		#endregion

		#region Methods

		protected override void Definition()
		{
			enter = ControlInput(nameof(enter), Trigger);
			exit = ControlOutput(nameof(exit));
			Succession(enter, exit);

			runtimeArchetype = ValueInput<RuntimeArchetype>(nameof(runtimeArchetype));
			attribute = ValueInput<Attribute>(nameof(attribute), null);
			Requirement(attribute, enter);

			natural = ValueOutput<int>(nameof(natural), (flow) =>
			{
				return TryGetRuntimeAttribute(flow, out var runtimeAttr)
					? runtimeAttr.naturalValue
					: -1;
			});

			modified = ValueOutput<int>(nameof(modified), (flow) =>
			{
				return TryGetRuntimeAttribute(flow, out var runtimeAttr)
					? runtimeAttr.modifiedValue
					: -1;
			});
		}

		private bool TryGetRuntimeAttribute(Flow flow, out RuntimeAttribute runtimeAttr)
		{
			var _runtimeArchetype = flow.GetValue<RuntimeArchetype>(runtimeArchetype);
			return _runtimeArchetype.TryGetRuntimeAttribute(flow.GetValue<Attribute>(attribute), out runtimeAttr);
		}

		protected ControlOutput Trigger(Flow flow) => exit;

		#endregion
	}
}