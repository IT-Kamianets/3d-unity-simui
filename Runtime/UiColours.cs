using UnityEngine;

namespace ITKamianets.Engine.SimUi
{
	/// <summary>The colours of the screens of a game. Letters on Brand and Danger are Cream, on Amber they are Ink. No two may be equal: <see cref="CrmLook"/> tells them apart by their value.</summary>
	public sealed class UiColours
	{
		public Color Brand = CrmTheme.Hex(0x1F5C4D), BrandDark = CrmTheme.Hex(0x173F36), Amber = CrmTheme.Hex(0xF2B134);
		public Color Cream = CrmTheme.Hex(0xFFF8EC), Oat = CrmTheme.Hex(0xF1E2C8), Line = CrmTheme.Hex(0xE4D6BD);
		public Color Ink = CrmTheme.Hex(0x2B2A2E), Muted = CrmTheme.Hex(0x6E675C), Disabled = CrmTheme.Hex(0xCFC6B6);
		public Color Danger = CrmTheme.Hex(0xB9472E), Good = CrmTheme.Hex(0x2E7D5B);
	}
}
