using System.Collections.Generic;

namespace ITKamianets.Engine.SimUi
{
	/// <summary>The few texts of this package.</summary>
	public static class SimUiTexts
	{
		public static readonly IReadOnlyDictionary<string, string> Ukrainian = new Dictionary<string, string>
		{
			["Put away"] = "Сховати",
			["{0} s"] = "{0} с",
			["{0} min"] = "{0} хв",
			["{0} h {1} min"] = "{0} год {1} хв",
			["{0} d {1} h"] = "{0} д {1} год",
		};
	}
}
