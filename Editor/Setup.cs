using System;
using System.Collections.Generic;
using UnityEditor;
using ToolkitEngine.Stats;

namespace ToolkitEditor.Stats
{
	[InitializeOnLoad]
	public static class Setup
	{
		static Setup()
		{
			var types = new List<Type>()
			{
				typeof(StatManager),
				typeof(Archetype),
				typeof(RuntimeArchetype),
				typeof(ToolkitEngine.Stats.Attribute),
				typeof(CostPayload),
			};

			VisualScripting.Setup.Initialize("ToolkitEngine.Stats", types);
		}
	}
}