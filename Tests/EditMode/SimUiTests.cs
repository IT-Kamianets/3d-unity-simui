using System;
using ITKamianets.Engine.Language;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace ITKamianets.Engine.SimUi.Tests
{
	public sealed class SimUiTests
	{
		sealed class Program : IProgramLook
		{
			public string Name => "Rooms";
			public string Logo => null;
			public CrmTheme Theme { get; } = new CrmTheme { Primary = Color.blue };
		}

		GameObject _root;

		[SetUp]
		public void SetUp()
		{
			Say.Begin("simui-test", SimUiTexts.Ukrainian);
			_root = new GameObject("Root", typeof(RectTransform));
		}

		[TearDown]
		public void TearDown()
		{
			UnityEngine.Object.DestroyImmediate(_root);
			UiKit.Currency = "₴";
			Say.Use((ITKamianets.Engine.Language.Language)0);
		}

		[Test]
		public void Money_HasTheSignOfTheGame()
		{
			Assert.AreEqual("₴1 250", UiKit.Money(1249.6));
			Assert.AreEqual("-₴5", UiKit.Money(-5));
			UiKit.Currency = "€";
			Assert.AreEqual("+€7", UiKit.Signed(7));
		}

		[Test]
		public void Time_IsWritten()
		{
			Assert.AreEqual("08:30", UiKit.Clock(8.5));
			Assert.AreEqual("2 h 5 min", UiKit.Duration(TimeSpan.FromMinutes(125)));
			Say.Use((ITKamianets.Engine.Language.Language)1);
			Assert.AreEqual("2 год 5 хв", UiKit.Duration(TimeSpan.FromMinutes(125)));
		}

		[Test]
		public void Cards_TakeTheColoursOfTheProgram()
		{
			var kit = new UiKit { Program = () => new Program() };
			Assert.AreEqual(UiKit.Colours.Brand, kit.Card("Card", _root.transform, 0, 0, 10, 10, UiKit.Colours.Brand).GetComponent<Image>().color);
			RectTransform card = null;
			kit.Crm(true, () => card = kit.Card("Card", _root.transform, 0, 0, 10, 10, UiKit.Colours.Brand));
			Assert.AreEqual(Color.blue, card.GetComponent<Image>().color);
			Assert.IsFalse(kit.IsCrm);
		}

		[Test]
		public void Tablet_ShowsItsAppsAndBadges()
		{
			var kit = new UiKit { Program = () => new Program() };
			CrmLook.AddIcon("Rooms", new float[] { 4, 4, 20, 20 });
			var tablet = new Tablet(kit, _root.transform, "Receptionist", "Small hotel", 2, new Vector2(700, 900));
			tablet.AddApp("Rooms", true, "3", () => { });
			tablet.AddApp("Guests", false, "", () => { });
			Assert.IsNotNull(tablet.Body.Find("Screen/App Rooms/Icon"));
			Assert.IsTrue(tablet.Body.Find("Screen/App Rooms/Badge").gameObject.activeSelf);
			Assert.IsFalse(tablet.Body.Find("Screen/App Guests/Badge").gameObject.activeSelf);
			tablet.ShowBadge("Rooms", "");
			Assert.IsFalse(tablet.Body.Find("Screen/App Rooms/Badge").gameObject.activeSelf);
			Assert.AreEqual(new Vector2(700, 900), tablet.PageSize);
		}
	}
}
