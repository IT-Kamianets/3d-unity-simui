using UnityEngine;

namespace ITKamianets.Engine.SimUi
{
	/// <summary>The colours of a program. Letters on Primary and Danger are white, so both have to be dark enough.</summary>
	public sealed class CrmTheme
	{
		/// <summary>What is chosen, and the main button.</summary>
		public Color Primary = Hex(0x1F5C4D), PrimaryDark = Hex(0x173F36), Pale = Hex(0xE3F0EB);
		/// <summary>Behind the white cards, and cards on cards.</summary>
		public Color Back = Hex(0xF5F6F6), Soft = Hex(0xFAFBFB), Border = Hex(0xE2E6E6), Off = Hex(0xEDF0F0);
		public Color Ink = Hex(0x1B2224), Muted = Hex(0x667075);
		public Color Danger = Hex(0xC62828), DangerPale = Hex(0xFDECEA);

		public static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);
	}

	/// <summary>What a program of the business shows of itself on every device.</summary>
	public interface IProgramLook
	{
		string Name { get; }
		/// <summary>A square picture in <c>Resources</c>; null for none.</summary>
		string Logo { get; }
		CrmTheme Theme { get; }
	}

	sealed class ProgramLook : IProgramLook
	{
		public static readonly ProgramLook None = new ProgramLook();
		public string Name => "";
		public string Logo => null;
		public CrmTheme Theme { get; } = new CrmTheme();
	}
}
