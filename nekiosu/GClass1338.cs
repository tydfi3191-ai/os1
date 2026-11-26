using System;
using System.Collections.Generic;

// Token: 0x02000A5A RID: 2650
public static class GClass1338
{
	// Token: 0x0600492E RID: 18734 RVA: 0x0003370A File Offset: 0x0003190A
	public static void smethod_0(GEnum189 genum189_0, GEnum104 genum104_3)
	{
		GClass1338.smethod_3(genum189_0, genum104_3);
		GClass1338.smethod_11();
	}

	// Token: 0x0600492F RID: 18735 RVA: 0x001DC684 File Offset: 0x001DA884
	private static GEnum190 smethod_1(GEnum189 genum189_0)
	{
		int num = (int)genum189_0;
		while (num-- > 1)
		{
			GEnum189 genum = (GEnum189)num;
			string text = genum.ToString();
			if (text[0] == '_')
			{
				if (genum == GEnum189._ExtraModsSettings)
				{
					return GEnum190.Universal;
				}
				for (int i = 4; i > 0; i--)
				{
					string a = text.Substring(1);
					GEnum190 genum2 = (GEnum190)i;
					if (a == genum2.ToString())
					{
						return (GEnum190)i;
					}
				}
			}
		}
		return GEnum190.Universal;
	}

	// Token: 0x06004930 RID: 18736 RVA: 0x00033718 File Offset: 0x00031918
	private static Dictionary<GEnum104, GEnum189> smethod_2(GEnum190 genum190_0)
	{
		return GClass1338.dictionary_1[genum190_0];
	}

	// Token: 0x06004931 RID: 18737 RVA: 0x001DC6F0 File Offset: 0x001DA8F0
	private static void smethod_3(GEnum189 genum189_0, GEnum104 genum104_3)
	{
		Dictionary<GEnum104, GEnum189> dictionary = GClass1338.smethod_2(GClass1338.smethod_1(genum189_0));
		GEnum104 genum;
		if (GClass1338.dictionary_0.TryGetValue(genum189_0, out genum) && genum104_3 == genum)
		{
			return;
		}
		if (GClass1338.dictionary_0.TryGetValue(genum189_0, out genum) && genum != GEnum104.None)
		{
			bool flag = false;
			foreach (KeyValuePair<GEnum189, GEnum104> keyValuePair in GClass1338.dictionary_0)
			{
				if (keyValuePair.Key != genum189_0 && keyValuePair.Value == genum)
				{
					dictionary[genum] = keyValuePair.Key;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				dictionary.Remove(genum);
			}
		}
		GClass1338.dictionary_0[genum189_0] = genum104_3;
		dictionary[genum104_3] = genum189_0;
	}

	// Token: 0x06004932 RID: 18738 RVA: 0x00033725 File Offset: 0x00031925
	internal static bool smethod_4(GEnum104 genum104_3)
	{
		return genum104_3 == GEnum104.LeftControl || genum104_3 == GEnum104.RightControl || genum104_3 == GEnum104.LeftAlt || genum104_3 == GEnum104.RightAlt || genum104_3 == GEnum104.LeftShift || genum104_3 == GEnum104.RightShift;
	}

	// Token: 0x06004933 RID: 18739 RVA: 0x001DC7B8 File Offset: 0x001DA9B8
	internal static GEnum104 smethod_5(GEnum104 genum104_3)
	{
		if (!GClass1338.smethod_4(genum104_3) && (genum104_3 & (GEnum104)458752) == GEnum104.None)
		{
			int num = (GClass1595.bool_0 ? 65536 : 0) | (GClass1595.bool_1 ? 131072 : 0) | (GClass1595.bool_2 ? 262144 : 0);
			return genum104_3 | (GEnum104)num;
		}
		return genum104_3;
	}

	// Token: 0x06004934 RID: 18740 RVA: 0x00033759 File Offset: 0x00031959
	internal static bool smethod_6(GEnum189 genum189_0)
	{
		return genum189_0 > GEnum189._ExtraModsSettings && genum189_0 < GEnum189._Practice;
	}

	// Token: 0x06004935 RID: 18741 RVA: 0x00033767 File Offset: 0x00031967
	public static GEnum104 smethod_7(GEnum189 genum189_0)
	{
		return GClass1338.dictionary_0[genum189_0];
	}

	// Token: 0x06004936 RID: 18742 RVA: 0x001DC80C File Offset: 0x001DAA0C
	public static GEnum189 smethod_8(GEnum104 genum104_3, GEnum190 genum190_0)
	{
		if (genum104_3 == GEnum104.None)
		{
			return GEnum189.None;
		}
		GEnum104 genum = GClass1338.smethod_5(genum104_3);
		GEnum189 result;
		if (genum != genum104_3 && GClass1338.dictionary_1[genum190_0].TryGetValue(genum, out result))
		{
			return result;
		}
		GEnum189 result2;
		if (!GClass1338.dictionary_1[genum190_0].TryGetValue(genum104_3, out result2))
		{
			return GEnum189.None;
		}
		return result2;
	}

	// Token: 0x06004937 RID: 18743 RVA: 0x00033774 File Offset: 0x00031974
	public static string smethod_9(GEnum189 genum189_0)
	{
		return GClass1338.smethod_10(GClass1338.dictionary_0[genum189_0]);
	}

	// Token: 0x06004938 RID: 18744 RVA: 0x001DC858 File Offset: 0x001DAA58
	public static string smethod_10(GEnum104 genum104_3)
	{
		int num = (int)(genum104_3 & (GEnum104)458752);
		if (num != 0)
		{
			return (((num & 65536) != 0) ? "Ctrl+" : string.Empty) + (((num & 131072) != 0) ? "Alt+" : string.Empty) + (((num & 262144) != 0) ? "Shift+" : string.Empty) + GClass1338.smethod_10(genum104_3 & (GEnum104)(-458753));
		}
		string text = genum104_3.ToString().Replace("Oem", string.Empty);
		if (text.Length == 2 && text[0] == 'D')
		{
			text = text.Substring(1);
		}
		if (genum104_3 >= (GEnum104)300)
		{
			GEnum251 genum = (GEnum251)genum104_3;
			text = genum.ToString();
			if (genum104_3 >= (GEnum104)340 && genum104_3 < (GEnum104)362)
			{
				text = text.Replace("Min", "-").Replace("Max", "+");
			}
			return text;
		}
		if (genum104_3 <= GEnum104.RightAlt)
		{
			if (genum104_3 != GEnum104.Space)
			{
				switch (genum104_3)
				{
				case GEnum104.LeftShift:
					text = "LSft";
					break;
				case GEnum104.RightShift:
					text = "RSft";
					break;
				case GEnum104.LeftControl:
					text = "LCon";
					break;
				case GEnum104.RightControl:
					text = "RCon";
					break;
				case GEnum104.LeftAlt:
					text = "LAlt";
					break;
				case GEnum104.RightAlt:
					text = "RAlt";
					break;
				}
			}
			else
			{
				text = "Spc";
			}
		}
		else
		{
			switch (genum104_3)
			{
			case GEnum104.OemSemicolon:
				text = ";";
				break;
			case GEnum104.OemPlus:
			case GEnum104.OemMinus:
				break;
			case GEnum104.OemComma:
				text = ",";
				break;
			case GEnum104.OemPeriod:
				text = ".";
				break;
			case GEnum104.OemQuestion:
				text = "/";
				break;
			default:
				switch (genum104_3)
				{
				case GEnum104.OemOpenBrackets:
					text = "[";
					break;
				case GEnum104.OemPipe:
					text = "\\";
					break;
				case GEnum104.OemCloseBrackets:
					text = "]";
					break;
				case GEnum104.OemQuotes:
					text = "'";
					break;
				}
				break;
			}
		}
		return text;
	}

	// Token: 0x06004939 RID: 18745 RVA: 0x001DCA48 File Offset: 0x001DAC48
	public static void smethod_11()
	{
		List<GEnum104> list = new List<GEnum104>();
		list.Add(GClass1338.smethod_7(GEnum189.TaikoInnerLeft));
		if (list.Contains(GClass1338.smethod_7(GEnum189.TaikoInnerRight)))
		{
			GClass1338.smethod_3(GEnum189.TaikoInnerRight, GEnum104.None);
		}
		else
		{
			list.Add(GClass1338.smethod_7(GEnum189.TaikoInnerRight));
		}
		if (list.Contains(GClass1338.smethod_7(GEnum189.TaikoOuterLeft)))
		{
			GClass1338.smethod_3(GEnum189.TaikoOuterLeft, GEnum104.None);
		}
		else
		{
			list.Add(GClass1338.smethod_7(GEnum189.TaikoOuterLeft));
		}
		if (list.Contains(GClass1338.smethod_7(GEnum189.TaikoOuterRight)))
		{
			GClass1338.smethod_3(GEnum189.TaikoOuterRight, GEnum104.None);
		}
		else
		{
			list.Add(GClass1338.smethod_7(GEnum189.TaikoOuterRight));
		}
		if (GClass1338.dictionary_0[GEnum189.OsuLeft] == GClass1338.dictionary_0[GEnum189.OsuRight])
		{
			GClass1338.smethod_3(GEnum189.OsuRight, GEnum104.None);
		}
	}

	// Token: 0x0600493A RID: 18746 RVA: 0x001DCAF4 File Offset: 0x001DACF4
	public static GEnum104 smethod_12(GEnum191 genum191_0)
	{
		GEnum149 genum = GClass567.smethod_0();
		if (genum != GEnum149.Osu)
		{
			if (genum == GEnum149.Taiko)
			{
				switch (genum191_0)
				{
				case (GEnum191)0:
					return GClass1338.dictionary_0[GEnum189.TaikoInnerLeft];
				case (GEnum191)1:
					return GClass1338.dictionary_0[GEnum189.TaikoInnerRight];
				case (GEnum191)2:
					return GClass1338.dictionary_0[GEnum189.TaikoOuterLeft];
				case (GEnum191)3:
					return GClass1338.dictionary_0[GEnum189.TaikoOuterRight];
				}
			}
			return GEnum104.None;
		}
		if (genum191_0 != (GEnum191)0)
		{
			if (genum191_0 != (GEnum191)1)
			{
				return GClass1338.dictionary_0[GEnum189.OsuRight];
			}
		}
		return GClass1338.dictionary_0[GEnum189.OsuLeft];
	}

	// Token: 0x0600493B RID: 18747 RVA: 0x001DCB7C File Offset: 0x001DAD7C
	public static void smethod_13(bool bool_0)
	{
		GClass1338.dictionary_0 = new Dictionary<GEnum189, GEnum104>();
		GClass1338.dictionary_1 = new Dictionary<GEnum190, Dictionary<GEnum104, GEnum189>>();
		foreach (object obj in Enum.GetValues(typeof(GEnum190)))
		{
			GEnum190 key = (GEnum190)obj;
			GClass1338.dictionary_1[key] = new Dictionary<GEnum104, GEnum189>();
		}
		GClass1338.smethod_3(GEnum189.OsuLeft, GEnum104.Z);
		GClass1338.smethod_3(GEnum189.OsuRight, GEnum104.X);
		GClass1338.smethod_3(GEnum189.OsuSmoke, GEnum104.C);
		GClass1338.smethod_3(GEnum189.FruitsDash, GEnum104.LeftShift);
		GClass1338.smethod_3(GEnum189.FruitsLeft, GEnum104.Left);
		GClass1338.smethod_3(GEnum189.FruitsRight, GEnum104.Right);
		GClass1338.smethod_3(GEnum189.TaikoInnerLeft, GEnum104.X);
		GClass1338.smethod_3(GEnum189.TaikoInnerRight, GEnum104.C);
		GClass1338.smethod_3(GEnum189.TaikoOuterLeft, GEnum104.Z);
		GClass1338.smethod_3(GEnum189.TaikoOuterRight, GEnum104.V);
		GClass1338.smethod_3(GEnum189.Pause, GEnum104.Escape);
		GClass1338.smethod_3(GEnum189.Skip, GEnum104.Space);
		GClass1338.smethod_3(GEnum189.ToggleScoreboard, GEnum104.Tab);
		GClass1338.smethod_3(GEnum189.ShowPlays, GEnum104.F8);
		GClass1338.smethod_3(GEnum189.ShowProfileSettings, GEnum104.F9);
		GClass1338.smethod_3(GEnum189.Screenshot, GEnum104.F12);
		GClass1338.smethod_3(GEnum189.IncreaseAudioOffset, GEnum104.OemPlus);
		GClass1338.smethod_3(GEnum189.DecreaseAudioOffset, GEnum104.OemMinus);
		GClass1338.smethod_3(GEnum189.QuickRetry, GEnum104.OemTilde);
		GClass1338.smethod_3(GEnum189.IncreaseSpeed, GEnum104.F4);
		GClass1338.smethod_3(GEnum189.DecreaseSpeed, GEnum104.F3);
		GClass1338.smethod_3(GEnum189.ToggleFrameLimiter, GEnum104.F7);
		GClass1338.smethod_3(GEnum189.VolumeIncrease, GEnum104.Up);
		GClass1338.smethod_3(GEnum189.VolumeDecrease, GEnum104.Down);
		GClass1338.smethod_3(GEnum189.DisableMouseButtons, GEnum104.F10);
		GClass1338.smethod_3(GEnum189.BossKey, GEnum104.Insert);
		GClass1338.smethod_3(GEnum189.NewRandomSeed, (GEnum104)131154);
		GClass1338.smethod_3(GEnum189.SpeedUp, (GEnum104)65574);
		GClass1338.smethod_3(GEnum189.SpeedDown, (GEnum104)65576);
		GClass1338.smethod_3(GEnum189.SelectTool, GEnum104.D1);
		GClass1338.smethod_3(GEnum189.NormalTool, GEnum104.D2);
		GClass1338.smethod_3(GEnum189.SliderTool, GEnum104.D3);
		GClass1338.smethod_3(GEnum189.SpinnerTool, GEnum104.D4);
		GClass1338.smethod_3(GEnum189.NewComboToggle, GEnum104.Q);
		GClass1338.smethod_3(GEnum189.WhistleToggle, GEnum104.W);
		GClass1338.smethod_3(GEnum189.FinishToggle, GEnum104.E);
		GClass1338.smethod_3(GEnum189.ClapToggle, GEnum104.R);
		GClass1338.smethod_3(GEnum189.GridSnapToggle, GEnum104.T);
		GClass1338.smethod_3(GEnum189.DistSnapToggle, GEnum104.Y);
		GClass1338.smethod_3(GEnum189.NoteLockToggle, GEnum104.L);
		GClass1338.smethod_3(GEnum189.NudgeLeft, GEnum104.J);
		GClass1338.smethod_3(GEnum189.NudgeRight, GEnum104.K);
		GClass1338.smethod_3(GEnum189.HelpToggle, GEnum104.H);
		GClass1338.smethod_3(GEnum189.JumpToBegin, GEnum104.Z);
		GClass1338.smethod_3(GEnum189.PlayFromBegin, GEnum104.X);
		GClass1338.smethod_3(GEnum189.AudioPause, GEnum104.C);
		GClass1338.smethod_3(GEnum189.JumpToEnd, GEnum104.V);
		GClass1338.smethod_3(GEnum189.GridChange, GEnum104.G);
		GClass1338.smethod_3(GEnum189.TimingSection, GEnum104.None);
		GClass1338.smethod_3(GEnum189.InheritingSection, GEnum104.None);
		GClass1338.smethod_3(GEnum189.RemoveSection, GEnum104.None);
		GClass1338.smethod_3(GEnum189.Easy, GEnum104.Q);
		GClass1338.smethod_3(GEnum189.NoFail, GEnum104.W);
		GClass1338.smethod_3(GEnum189.HalfTime, GEnum104.E);
		GClass1338.smethod_3(GEnum189.HardRock, GEnum104.A);
		GClass1338.smethod_3(GEnum189.SuddenDeath, GEnum104.S);
		GClass1338.smethod_3(GEnum189.DoubleTime, GEnum104.D);
		GClass1338.smethod_3(GEnum189.Hidden, GEnum104.F);
		GClass1338.smethod_3(GEnum189.Flashlight, GEnum104.G);
		GClass1338.smethod_3(GEnum189.Relax, GEnum104.Z);
		GClass1338.smethod_3(GEnum189.Autopilot, GEnum104.X);
		GClass1338.smethod_3(GEnum189.SpunOut, GEnum104.C);
		GClass1338.smethod_3(GEnum189.Auto, GEnum104.V);
		GClass1338.smethod_3(GEnum189.ScoreV2, GEnum104.B);
		GClass1338.smethod_3(GEnum189.ExtraDifficultyAdjust, GEnum104.Q);
		GClass1338.smethod_3(GEnum189.ExtraNoNotelock, GEnum104.W);
		GClass1338.smethod_3(GEnum189.ExtraMirror, GEnum104.E);
		GClass1338.smethod_3(GEnum189.ExtraRandom, GEnum104.R);
		GClass1338.smethod_3(GEnum189.ExtraAlternate, GEnum104.T);
		GClass1338.smethod_3(GEnum189.ExtraSingleTap, GEnum104.Y);
		GClass1338.smethod_3(GEnum189.ExtraPractice, GEnum104.Z);
		GClass1338.smethod_3(GEnum189.ExtraPitch, GEnum104.X);
		GClass1338.smethod_3(GEnum189.PracticeHold, GEnum104.RightShift);
		GClass1338.smethod_3(GEnum189.PracticePreviousCheckpoint, GEnum104.Left);
		GClass1338.smethod_3(GEnum189.PracticeNextCheckpoint, GEnum104.Right);
		GClass1338.smethod_3(GEnum189.PracticeLeaveSegment, GEnum104.Back);
		GClass1338.smethod_3(GEnum189.PracticeRename, GEnum104.F2);
		if (bool_0)
		{
			return;
		}
		GClass1486.dictionary_0.Remove("keyToggleChat");
		GClass1486.dictionary_0.Remove("keyToggleExtendedChat");
		GClass1486.dictionary_0.Remove("keyPracticeRetryCheckpoint");
		string[] names = Enum.GetNames(typeof(GEnum189));
		for (int i = 1; i < names.Length; i++)
		{
			string text = names[i];
			if (text[0] != '_')
			{
				try
				{
					object obj2;
					if (GClass1486.dictionary_0.TryGetValue("key" + text, out obj2))
					{
						GClass1338.smethod_0((GEnum189)i, (GEnum104)Enum.Parse(typeof(GEnum104), obj2.ToString(), true));
					}
				}
				catch
				{
				}
			}
		}
		foreach (GEnum189 genum in new GEnum189[]
		{
			GEnum189.ShowPlays,
			GEnum189.ShowProfileSettings
		})
		{
			GEnum104 genum2 = GClass1338.dictionary_0[genum];
			if (genum2 != GEnum104.None && GClass1338.smethod_8(genum2, GEnum190.Universal) != genum)
			{
				GClass1338.dictionary_0[genum] = GEnum104.None;
			}
		}
		GClass1338.smethod_11();
		GClass1002.smethod_0();
	}

	// Token: 0x0600493C RID: 18748 RVA: 0x001DCFD8 File Offset: 0x001DB1D8
	public static void smethod_14()
	{
		foreach (KeyValuePair<GEnum189, GEnum104> keyValuePair in GClass1338.dictionary_0)
		{
			GClass1486.dictionary_0["key" + keyValuePair.Key.ToString()] = keyValuePair.Value.ToString();
		}
		GClass1002.smethod_1();
	}

	// Token: 0x0600493D RID: 18749 RVA: 0x00033786 File Offset: 0x00031986
	public static GEnum189 smethod_15(GEnum104 genum104_3)
	{
		return GClass1338.smethod_8(genum104_3, GEnum190.Universal);
	}

	// Token: 0x0600493E RID: 18750 RVA: 0x0003378F File Offset: 0x0003198F
	public static bool smethod_16(GEnum104 genum104_3, GEnum189 genum189_0)
	{
		return GClass1338.smethod_7(genum189_0) == genum104_3;
	}

	// Token: 0x0600493F RID: 18751 RVA: 0x001DD068 File Offset: 0x001DB268
	internal static bool smethod_17(GEnum104 genum104_3, GEnum149 genum149_0)
	{
		switch (genum149_0)
		{
		case GEnum149.Osu:
			if (genum104_3 == GClass1338.smethod_7(GEnum189.OsuLeft))
			{
				return true;
			}
			if (genum104_3 == GClass1338.smethod_7(GEnum189.OsuRight))
			{
				return true;
			}
			break;
		case GEnum149.Taiko:
			if (genum104_3 == GClass1338.smethod_7(GEnum189.TaikoInnerLeft))
			{
				return true;
			}
			if (genum104_3 == GClass1338.smethod_7(GEnum189.TaikoInnerRight))
			{
				return true;
			}
			if (genum104_3 == GClass1338.smethod_7(GEnum189.TaikoOuterLeft))
			{
				return true;
			}
			if (genum104_3 == GClass1338.smethod_7(GEnum189.TaikoOuterRight))
			{
				return true;
			}
			break;
		case GEnum149.CatchTheBeat:
			if (genum104_3 == GClass1338.smethod_7(GEnum189.FruitsLeft))
			{
				return true;
			}
			if (genum104_3 == GClass1338.smethod_7(GEnum189.FruitsRight))
			{
				return true;
			}
			if (genum104_3 == GClass1338.smethod_7(GEnum189.FruitsDash))
			{
				return true;
			}
			break;
		}
		return false;
	}

	// Token: 0x040036A5 RID: 13989
	private static Dictionary<GEnum189, GEnum104> dictionary_0 = new Dictionary<GEnum189, GEnum104>();

	// Token: 0x040036A6 RID: 13990
	private static Dictionary<GEnum190, Dictionary<GEnum104, GEnum189>> dictionary_1 = new Dictionary<GEnum190, Dictionary<GEnum104, GEnum189>>();

	// Token: 0x040036A7 RID: 13991
	public static string[] string_0 = new string[]
	{
		"None",
		"_osu!",
		"Left Click",
		"Right Click",
		"Smoke",
		"_osu!taiko",
		"Drum Centre (Left)",
		"Drum Centre (Right)",
		"Drum Rim (Left)",
		"Drum Rim (Right)",
		"_osu!catch",
		"Move Left",
		"Move Right",
		"Dash! (2x movement speed)",
		"_osu!mania",
		"Increase Speed",
		"Decrease Speed",
		"_In-Game",
		"Game Pause",
		"Skip Cutscene",
		"Toggle Scoreboard",
		"Increase Local Song Offset",
		"Decrease Local Song Offset",
		"Quick Retry (hold briefly)",
		"_Universal",
		"Toggle Framerate Limit",
		"Show Plays List",
		"Profile Settings",
		"Save Screenshot",
		"Increase Volume",
		"Decrease Volume",
		"Disable mouse buttons",
		"Boss key",
		"_Editor",
		"Select Tool",
		"Normal Tool",
		"Slider Tool",
		"Spinner Tool",
		"New Combo Toggle",
		"Whistle Toggle",
		"Finish Toggle",
		"Clap Toggle",
		"Grid Snap Toggle",
		"Distance Snap Toggle",
		"Note Lock Toggle",
		"Nudge Left",
		"Nudge Right",
		"Help Toggle",
		"Jump To First Note",
		"Play From Beginning",
		"Audio Pause",
		"Jump To End",
		"Grid Size Change",
		"Add Timing Section",
		"Add Inheriting Section",
		"Remove Section",
		"_Mod Select",
		"Easy",
		"No Fail",
		"Half Time",
		"Hard Rock",
		"Sudden Death",
		"Double Time",
		"Hidden",
		"Flashlight",
		"Relax",
		"Autopilot",
		"Spun Out",
		"Auto",
		"Score v2",
		"_Extra Mods",
		"Difficulty Adjust",
		"No Notelock",
		"Mirror",
		"Random",
		"Alternate",
		"Single Tap",
		"Practice",
		"Pitch",
		"_Extra Mods - Extra Settings",
		"New random seed",
		"Speed up",
		"Speed down",
		"_Practice",
		"Seek bar",
		"Previous checkpoint or segment",
		"Next checkpoint or segment",
		"Leave the segment",
		"Rename"
	};

	// Token: 0x040036A8 RID: 13992
	public static readonly int[] int_0 = new int[]
	{
		4,
		13
	};

	// Token: 0x040036A9 RID: 13993
	public static readonly GEnum104[] genum104_0 = new GEnum104[]
	{
		GEnum104.A,
		GEnum104.S,
		GEnum104.D,
		GEnum104.F,
		GEnum104.Space,
		GEnum104.J,
		GEnum104.K,
		GEnum104.L,
		GEnum104.OemSemicolon,
		GEnum104.Q,
		GEnum104.W,
		GEnum104.E,
		GEnum104.R,
		GEnum104.RightAlt,
		GEnum104.U,
		GEnum104.I,
		GEnum104.O,
		GEnum104.P
	};

	// Token: 0x040036AA RID: 13994
	public static readonly GEnum104[] genum104_1 = new GEnum104[]
	{
		GEnum104.LeftShift,
		GEnum104.RightShift
	};

	// Token: 0x040036AB RID: 13995
	public static readonly GEnum104[] genum104_2 = new GEnum104[]
	{
		GEnum104.LeftControl,
		GEnum104.RightControl
	};

	// Token: 0x040036AC RID: 13996
	public const int int_1 = 65536;

	// Token: 0x040036AD RID: 13997
	public const int int_2 = 131072;

	// Token: 0x040036AE RID: 13998
	public const int int_3 = 262144;

	// Token: 0x040036AF RID: 13999
	private const int int_4 = 458752;
}
