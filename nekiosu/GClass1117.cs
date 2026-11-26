using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000833 RID: 2099
public static class GClass1117
{
	// Token: 0x06003CEA RID: 15594 RVA: 0x0002B9EB File Offset: 0x00029BEB
	public static bool smethod_0(float float_2)
	{
		return float_2 < -100.05f;
	}

	// Token: 0x06003CEB RID: 15595 RVA: 0x0002B9F5 File Offset: 0x00029BF5
	public static string smethod_1(GEnum170 genum170_0, float float_2)
	{
		if (genum170_0 == GEnum170.ApproachRate && GClass1117.smethod_0(float_2))
		{
			return "-inf";
		}
		return float_2.ToString("0.0", CultureInfo.InvariantCulture);
	}

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x06003CEC RID: 15596 RVA: 0x0019439C File Offset: 0x0019259C
	// (remove) Token: 0x06003CED RID: 15597 RVA: 0x001943D0 File Offset: 0x001925D0
	public static event Action Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = GClass1117.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass1117.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GClass1117.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass1117.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06003CEE RID: 15598 RVA: 0x0002BA1A File Offset: 0x00029C1A
	static GClass1117()
	{
		GClass1494<string> gclass1494_ = GClass1486.gclass1494_8;
		GClass1117.smethod_24((gclass1494_ != null) ? gclass1494_.GetValue() : null);
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x06003CEF RID: 15599 RVA: 0x0002BA3C File Offset: 0x00029C3C
	public static bool Enabled
	{
		get
		{
			return GClass1117.bool_0;
		}
	}

	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x0002BA43 File Offset: 0x00029C43
	public static bool ExtendedLimits
	{
		get
		{
			return GClass1117.bool_1;
		}
	}

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x06003CF1 RID: 15601 RVA: 0x0002BA4A File Offset: 0x00029C4A
	public static bool NoLimits
	{
		get
		{
			return GClass1117.bool_2;
		}
	}

	// Token: 0x06003CF2 RID: 15602 RVA: 0x00194404 File Offset: 0x00192604
	public static GClass1118 smethod_2(GEnum149 genum149_0)
	{
		if (!GClass1117.bool_0)
		{
			return null;
		}
		Dictionary<GEnum170, float> dictionary = new Dictionary<GEnum170, float>();
		foreach (GEnum170 genum in GClass1117.smethod_13(genum149_0))
		{
			float? num = GClass1117.smethod_10(genum);
			if (num != null)
			{
				dictionary[genum] = GClass1117.smethod_21(genum, num.Value, genum149_0);
			}
		}
		return new GClass1118(dictionary, GClass1117.bool_1 || GClass1117.bool_2);
	}

	// Token: 0x06003CF3 RID: 15603 RVA: 0x00194474 File Offset: 0x00192674
	public static float smethod_3(GEnum170 genum170_0, float float_2)
	{
		float? num = (!GClass1117.bool_0 || Array.IndexOf<GEnum170>(GClass1117.smethod_13(GClass1116.SelectedPlayMode), genum170_0) < 0) ? null : GClass1117.smethod_10(genum170_0);
		if (num == null)
		{
			return float_2;
		}
		return GClass1117.smethod_21(genum170_0, num.Value, GClass1116.SelectedPlayMode);
	}

	// Token: 0x06003CF4 RID: 15604 RVA: 0x001944CC File Offset: 0x001926CC
	public static float smethod_4(GEnum170 genum170_0, float float_2)
	{
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (gclass934_ == null)
		{
			return GClass1117.smethod_3(genum170_0, float_2);
		}
		GClass1118 gclass1118_ = gclass934_.gclass1118_0;
		if (gclass1118_ == null)
		{
			return float_2;
		}
		return gclass1118_.Apply(genum170_0, float_2);
	}

	// Token: 0x06003CF5 RID: 15605 RVA: 0x0002BA51 File Offset: 0x00029C51
	public static void smethod_5(bool bool_3)
	{
		if (GClass1117.bool_0 == bool_3)
		{
			return;
		}
		GClass1117.bool_0 = bool_3;
		if (GClass1117.bool_0)
		{
			GClass942.genum148_0 &= ~(GEnum148.Easy | GEnum148.HardRock);
		}
		else
		{
			GClass1117.dictionary_0.Clear();
		}
		GClass1117.smethod_23();
	}

	// Token: 0x06003CF6 RID: 15606 RVA: 0x00194500 File Offset: 0x00192700
	public static void smethod_6(bool bool_3)
	{
		if (GClass1117.bool_1 == bool_3)
		{
			return;
		}
		GClass1117.bool_1 = bool_3;
		if (!bool_3)
		{
			foreach (GEnum170 genum in GClass1117.dictionary_0.Keys.ToList<GEnum170>())
			{
				if (GClass1117.dictionary_0[genum] != null)
				{
					GClass1117.dictionary_0[genum] = new float?(GClass1117.smethod_20(genum, GClass1117.dictionary_0[genum].Value));
				}
			}
		}
		GClass1117.smethod_23();
	}

	// Token: 0x06003CF7 RID: 15607 RVA: 0x001945AC File Offset: 0x001927AC
	public static void smethod_7(bool bool_3)
	{
		if (GClass1117.bool_2 == bool_3)
		{
			return;
		}
		GClass1117.bool_2 = bool_3;
		if (!bool_3)
		{
			foreach (GEnum170 genum in GClass1117.dictionary_0.Keys.ToList<GEnum170>())
			{
				if (GClass1117.dictionary_0[genum] != null)
				{
					GClass1117.dictionary_0[genum] = new float?(GClass1117.smethod_20(genum, GClass1117.dictionary_0[genum].Value));
				}
			}
		}
		GClass1117.smethod_23();
	}

	// Token: 0x06003CF8 RID: 15608 RVA: 0x00194658 File Offset: 0x00192858
	public static bool smethod_8(GEnum170 genum170_0, float float_2)
	{
		return float_2 < GClass1117.smethod_18(genum170_0, true, false, null) - 0.05f || float_2 > GClass1117.smethod_19(genum170_0, true, false, null) + 0.05f;
	}

	// Token: 0x06003CF9 RID: 15609 RVA: 0x0002BA87 File Offset: 0x00029C87
	public static bool smethod_9(GEnum149 genum149_0)
	{
		if (GClass1117.bool_0)
		{
			return GClass1117.smethod_13(genum149_0).Any((GEnum170 genum170_0) => GClass1117.smethod_10(genum170_0) != null && GClass1117.smethod_8(genum170_0, GClass1117.smethod_10(genum170_0).Value));
		}
		return false;
	}

	// Token: 0x06003CFA RID: 15610 RVA: 0x0019469C File Offset: 0x0019289C
	public static float? smethod_10(GEnum170 genum170_0)
	{
		float? result;
		if (!GClass1117.dictionary_0.TryGetValue(genum170_0, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x06003CFB RID: 15611 RVA: 0x001946C4 File Offset: 0x001928C4
	public static void smethod_11(GEnum170 genum170_0, float? nullable_0)
	{
		if (nullable_0 != null && (float.IsNaN(nullable_0.Value) || float.IsInfinity(nullable_0.Value)))
		{
			return;
		}
		if (nullable_0 != null)
		{
			float float_ = (genum170_0 != GEnum170.ApproachRate || !GClass1117.smethod_0(nullable_0.Value)) ? ((float)Math.Round((double)(nullable_0.Value / 0.1f)) * 0.1f) : -101f;
			nullable_0 = new float?(GClass1117.smethod_20(genum170_0, float_));
		}
		float? num = GClass1117.smethod_10(genum170_0);
		float? num2 = nullable_0;
		if (num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null))
		{
			return;
		}
		GClass1117.dictionary_0[genum170_0] = nullable_0;
		GClass1117.smethod_23();
	}

	// Token: 0x06003CFC RID: 15612 RVA: 0x0002BABC File Offset: 0x00029CBC
	public static void smethod_12()
	{
		GClass1117.dictionary_0.Clear();
		GClass1117.smethod_23();
	}

	// Token: 0x06003CFD RID: 15613 RVA: 0x0002BACD File Offset: 0x00029CCD
	public static GEnum170[] smethod_13(GEnum149 genum149_0)
	{
		if (genum149_0 != GEnum149.Taiko)
		{
			if (genum149_0 != GEnum149.OsuMania)
			{
				return new GEnum170[]
				{
					GEnum170.CircleSize,
					GEnum170.DrainRate,
					GEnum170.OverallDifficulty,
					GEnum170.ApproachRate
				};
			}
		}
		return new GEnum170[]
		{
			GEnum170.DrainRate,
			GEnum170.OverallDifficulty
		};
	}

	// Token: 0x06003CFE RID: 15614 RVA: 0x0002BAF9 File Offset: 0x00029CF9
	public static string smethod_14(GEnum170 genum170_0)
	{
		switch (genum170_0)
		{
		case GEnum170.CircleSize:
			return "Circle Size";
		case GEnum170.DrainRate:
			return "HP Drain";
		case GEnum170.OverallDifficulty:
			return "Accuracy";
		default:
			return "Approach Rate";
		}
	}

	// Token: 0x06003CFF RID: 15615 RVA: 0x0002BB24 File Offset: 0x00029D24
	public static string smethod_15(GEnum170 genum170_0)
	{
		switch (genum170_0)
		{
		case GEnum170.CircleSize:
			return "CS";
		case GEnum170.DrainRate:
			return "HP";
		case GEnum170.OverallDifficulty:
			return "OD";
		default:
			return "AR";
		}
	}

	// Token: 0x06003D00 RID: 15616 RVA: 0x00194780 File Offset: 0x00192980
	public static float smethod_16(GEnum170 genum170_0)
	{
		return GClass1117.smethod_18(genum170_0, GClass1117.bool_1, GClass1117.bool_2, null);
	}

	// Token: 0x06003D01 RID: 15617 RVA: 0x001947A8 File Offset: 0x001929A8
	public static float smethod_17(GEnum170 genum170_0)
	{
		return GClass1117.smethod_19(genum170_0, GClass1117.bool_1, GClass1117.bool_2, null);
	}

	// Token: 0x06003D02 RID: 15618 RVA: 0x001947D0 File Offset: 0x001929D0
	private static float smethod_18(GEnum170 genum170_0, bool bool_3, bool bool_4, GEnum149? nullable_0 = null)
	{
		GEnum149 genum = nullable_0 ?? GClass1116.SelectedPlayMode;
		if (bool_4)
		{
			switch (genum170_0)
			{
			case GEnum170.CircleSize:
				return -30f;
			case GEnum170.DrainRate:
				return 0f;
			case GEnum170.ApproachRate:
				if (genum != GEnum149.Osu)
				{
					return -100f;
				}
				return -101f;
			}
			return -100f;
		}
		if (!bool_3 && !bool_4)
		{
			return 0f;
		}
		if (genum170_0 == GEnum170.ApproachRate && genum == GEnum149.Osu)
		{
			return -10f;
		}
		if (genum170_0 == GEnum170.OverallDifficulty && genum == GEnum149.OsuMania)
		{
			return -15f;
		}
		return 0f;
	}

	// Token: 0x06003D03 RID: 15619 RVA: 0x00194860 File Offset: 0x00192A60
	private static float smethod_19(GEnum170 genum170_0, bool bool_3, bool bool_4, GEnum149? nullable_0 = null)
	{
		GEnum149 genum = nullable_0 ?? GClass1116.SelectedPlayMode;
		if (genum170_0 == GEnum170.OverallDifficulty && genum == GEnum149.OsuMania && (bool_3 || bool_4))
		{
			return 15f;
		}
		if (bool_4)
		{
			switch (genum170_0)
			{
			case GEnum170.CircleSize:
			case GEnum170.ApproachRate:
				return 12f;
			default:
				return 15f;
			case GEnum170.OverallDifficulty:
				if (genum != GEnum149.Taiko)
				{
					return 13f;
				}
				return 15f;
			}
		}
		else
		{
			if (!bool_3)
			{
				return 10f;
			}
			return 11f;
		}
	}

	// Token: 0x06003D04 RID: 15620 RVA: 0x0002BB4F File Offset: 0x00029D4F
	private static float smethod_20(GEnum170 genum170_0, float float_2)
	{
		return Math.Max(GClass1117.smethod_16(genum170_0), Math.Min(GClass1117.smethod_17(genum170_0), float_2));
	}

	// Token: 0x06003D05 RID: 15621 RVA: 0x0002BB68 File Offset: 0x00029D68
	private static float smethod_21(GEnum170 genum170_0, float float_2, GEnum149 genum149_0)
	{
		return Math.Max(GClass1117.smethod_18(genum170_0, GClass1117.bool_1, GClass1117.bool_2, new GEnum149?(genum149_0)), Math.Min(GClass1117.smethod_19(genum170_0, GClass1117.bool_1, GClass1117.bool_2, new GEnum149?(genum149_0)), float_2));
	}

	// Token: 0x06003D06 RID: 15622 RVA: 0x001948E0 File Offset: 0x00192AE0
	public static string smethod_22(GEnum149 genum149_0)
	{
		return string.Join(", ", from genum170_0 in GClass1117.smethod_13(genum149_0)
		where GClass1117.smethod_10(genum170_0) != null
		select GClass1117.smethod_15(genum170_0) + " " + GClass1117.smethod_1(genum170_0, GClass1117.smethod_10(genum170_0).Value));
	}

	// Token: 0x06003D07 RID: 15623 RVA: 0x0002BBA1 File Offset: 0x00029DA1
	private static void smethod_23()
	{
		GClass1494<string> gclass1494_ = GClass1486.gclass1494_8;
		if (gclass1494_ != null)
		{
			gclass1494_.SetValue(GClass1117.Save());
		}
		Action action = GClass1117.action_0;
		if (action != null)
		{
			action();
		}
		GClass942.smethod_2();
	}

	// Token: 0x06003D08 RID: 15624 RVA: 0x00194948 File Offset: 0x00192B48
	private static string Save()
	{
		IEnumerable<string> first = Enum.GetValues(typeof(GEnum170)).Cast<GEnum170>().Select(delegate(GEnum170 genum170_0)
		{
			string str = GClass1117.smethod_15(genum170_0).ToLowerInvariant();
			string str2 = "=";
			string str3;
			if (GClass1117.smethod_10(genum170_0) != null)
			{
				float? num;
				if ((str3 = num.GetValueOrDefault().ToString("0.0", CultureInfo.InvariantCulture)) != null)
				{
					goto IL_45;
				}
			}
			str3 = string.Empty;
			IL_45:
			return str + str2 + str3;
		});
		return string.Join(";", first.Concat(new string[]
		{
			"ext=" + (GClass1117.bool_1 ? "1" : "0"),
			"nl=" + (GClass1117.bool_2 ? "1" : "0")
		}));
	}

	// Token: 0x06003D09 RID: 15625 RVA: 0x001949E4 File Offset: 0x00192BE4
	private static void smethod_24(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		string[] array = string_0.Split(new char[]
		{
			';'
		});
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new char[]
			{
				'='
			});
			if (array2.Length == 2)
			{
				if (array2[0] == "ext")
				{
					GClass1117.bool_1 = (array2[1] == "1");
				}
				else if (array2[0] == "nl")
				{
					GClass1117.bool_2 = (array2[1] == "1");
				}
			}
		}
	}

	// Token: 0x04002CFA RID: 11514
	public const float float_0 = 0.1f;

	// Token: 0x04002CFB RID: 11515
	public const float float_1 = -101f;

	// Token: 0x04002CFC RID: 11516
	private static readonly Dictionary<GEnum170, float?> dictionary_0 = new Dictionary<GEnum170, float?>();

	// Token: 0x04002CFD RID: 11517
	private static bool bool_0;

	// Token: 0x04002CFE RID: 11518
	private static bool bool_1;

	// Token: 0x04002CFF RID: 11519
	private static bool bool_2;

	// Token: 0x04002D00 RID: 11520
	[CompilerGenerated]
	private static Action action_0;
}
