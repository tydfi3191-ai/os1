using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Threading;

// Token: 0x0200046F RID: 1135
public static class GClass651
{
	// Token: 0x060022A4 RID: 8868 RVA: 0x0001B873 File Offset: 0x00019A73
	internal static string smethod_0()
	{
		return Path.Combine(GClass527.smethod_3(), "Skins");
	}

	// Token: 0x060022A5 RID: 8869 RVA: 0x000B9828 File Offset: 0x000B7A28
	internal static void smethod_1(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = GClass651.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass651.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060022A6 RID: 8870 RVA: 0x000B985C File Offset: 0x000B7A5C
	internal static void smethod_2(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = GClass651.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Remove(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass651.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060022A7 RID: 8871 RVA: 0x000B9890 File Offset: 0x000B7A90
	internal static void smethod_3(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = GClass651.gdelegate130_1;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass651.gdelegate130_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060022A8 RID: 8872 RVA: 0x0001B884 File Offset: 0x00019A84
	internal static GClass646 smethod_4()
	{
		if (!GClass1486.gclass1491_112)
		{
			return GClass651.gclass646_0;
		}
		return GClass651.gclass646_1;
	}

	// Token: 0x060022A9 RID: 8873 RVA: 0x0001B89D File Offset: 0x00019A9D
	internal static GClass648 smethod_5()
	{
		return GClass651.gclass646_0.method_0();
	}

	// Token: 0x060022AA RID: 8874 RVA: 0x000B98C4 File Offset: 0x000B7AC4
	internal static void smethod_6()
	{
		Class119.smethod_0();
		GClass651.list_0 = new List<string>();
		foreach (string text in Directory.GetDirectories(GClass651.smethod_0()))
		{
			GClass651.list_0.Add(text.Replace(GClass651.smethod_0() + Path.DirectorySeparatorChar.ToString(), string.Empty));
		}
		GClass651.list_0.Sort();
		GClass651.list_0.Insert(0, "Default");
		GDelegate130 gdelegate = GClass651.gdelegate130_1;
		if (gdelegate == null)
		{
			return;
		}
		gdelegate();
	}

	// Token: 0x060022AB RID: 8875 RVA: 0x0001B8A9 File Offset: 0x00019AA9
	internal static void smethod_7()
	{
		if (!Directory.Exists(GClass651.smethod_0()))
		{
			Directory.CreateDirectory(GClass651.smethod_0());
		}
		GClass651.smethod_9(null, false);
	}

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x060022AC RID: 8876 RVA: 0x0001B8CA File Offset: 0x00019ACA
	internal static GClass646 HudSkin
	{
		get
		{
			if (!GClass651.bool_1)
			{
				return GClass651.gclass646_0;
			}
			GClass646 result;
			if ((result = GClass651.gclass646_2) == null)
			{
				GClass646 gclass = new GClass646();
				gclass.RawName = "Default";
				result = gclass;
				GClass651.gclass646_2 = gclass;
			}
			return result;
		}
	}

	// Token: 0x060022AD RID: 8877 RVA: 0x000B9954 File Offset: 0x000B7B54
	internal static bool smethod_8(string string_0)
	{
		return string_0.StartsWith("score-", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("scorebar-", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("scoreentry-", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("inputoverlay-", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("selection-mod-", StringComparison.OrdinalIgnoreCase) || string_0.StartsWith("ranking-", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x060022AE RID: 8878 RVA: 0x000B99B8 File Offset: 0x000B7BB8
	internal static bool smethod_9(string string_0, bool bool_2)
	{
		GClass651.GClass654 gclass = new GClass651.GClass654();
		gclass.string_0 = string_0;
		GClass651.smethod_21();
		bool result = true;
		if (gclass.string_0 == null || GClass651.list_0.Find(new Predicate<string>(gclass.method_0)) == null)
		{
			result = (gclass.string_0 == null);
			gclass.string_0 = GClass1486.gclass1494_22;
		}
		bool flag = false;
		if ((GClass1187.genum113_1 == GEnum113.Edit || GClass1187.bool_15) && GClass1486.gclass1491_65)
		{
			gclass.string_0 = "Default";
			flag = true;
		}
		if (!Directory.Exists(Path.Combine(GClass651.smethod_0(), gclass.string_0)))
		{
			flag = (gclass.string_0 == GClass1486.gclass1494_22);
			gclass.string_0 = "Default";
		}
		bool flag2 = false;
		if (bool_2 || GClass651.gclass646_0 == null || !gclass.string_0.Equals(GClass651.gclass646_0.RawName, StringComparison.CurrentCultureIgnoreCase))
		{
			GClass1422.smethod_11(true);
			GClass646 gclass2 = GClass651.smethod_14(gclass.string_0);
			if (gclass2 != null)
			{
				flag2 = true;
				GClass651.gclass646_0 = gclass2;
				if (gclass.string_0 == GClass1486.gclass1494_22)
				{
					GClass651.gclass646_1 = GClass651.gclass646_0;
				}
				GClass1519.smethod_57();
				if (GClass1187.genum113_1 == GEnum113.Play)
				{
					GClass1519.smethod_52();
				}
				else
				{
					GClass1519.smethod_53();
				}
			}
		}
		GClass651.dictionary_0.Clear();
		GClass651.smethod_17();
		if (GClass1486.gclass1491_112 && GClass651.gclass646_0 != GClass651.gclass646_1 && !flag)
		{
			GClass646 gclass3 = GClass651.gclass646_0;
			GClass651.gclass646_0 = GClass651.gclass646_1;
			GClass651.smethod_12(true);
			GClass651.gclass646_0 = gclass3;
		}
		else
		{
			GClass651.smethod_12(true);
		}
		if (flag2)
		{
			GDelegate130 gdelegate = GClass651.gdelegate130_0;
			if (gdelegate != null)
			{
				gdelegate();
			}
		}
		return result;
	}

	// Token: 0x060022AF RID: 8879 RVA: 0x0001B8F8 File Offset: 0x00019AF8
	internal static void smethod_10()
	{
		if (GClass651.gclass646_0 != null)
		{
			if (GClass651.smethod_19())
			{
				GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.OptionsSkin_CannotExportDefault));
				return;
			}
			GClass1187.smethod_49(GClass651.gclass646_0.method_14(), GClass651.gclass646_0.method_13());
		}
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x000B9B54 File Offset: 0x000B7D54
	internal static void smethod_11(GClass1095 gclass1095_1)
	{
		GClass651.GClass653 gclass = new GClass651.GClass653();
		if (gclass1095_1 != null)
		{
			GClass651.gclass1095_0 = gclass1095_1;
		}
		if (GClass651.gclass646_0 != null && GClass651.gclass1095_0 != null)
		{
			gclass.list_0 = new List<GStruct88>();
			if ((float)GClass651.smethod_18("SliderTrackOverride", true).A > 0f)
			{
				gclass.list_0.Add(GClass651.smethod_18("SliderTrackOverride", true));
			}
			else if (GClass1507.smethod_4() != null && GClass1507.smethod_4().method_2() != GEnum149.Taiko)
			{
				gclass.list_0.AddRange(GClass651.gclass1095_0.list_2);
			}
			else
			{
				gclass.list_0.Add(new GStruct88(252, 184, 6));
			}
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.Apply), false);
		}
	}

	// Token: 0x060022B1 RID: 8881 RVA: 0x000B9C20 File Offset: 0x000B7E20
	internal static void smethod_12(bool bool_2)
	{
		if ((!bool_2 && GClass1328.gclass1360_0 != null && GClass1328.gclass1360_0.GetTexture() != null && !GClass1328.gclass1360_0.GetTexture().method_4()) || GClass651.gclass646_0 == null)
		{
			return;
		}
		GClass1380 gclass = GClass1422.smethod_1("cursor", GClass1486.gclass1491_112 ? ((GEnum199)3) : ((GEnum199)7), null);
		GClass651.gclass1380_0 = GClass1422.smethod_1("cursortrail", GClass1486.gclass1491_112 ? ((GEnum199)3) : ((GEnum199)7), null);
		if (gclass != null && GClass651.gclass1380_0 != null)
		{
			GClass1328.bool_28 = GClass651.gclass646_0.CursorExpand;
			GClass1360 gclass2 = GClass1328.gclass1360_0;
			GClass1360 gclass3 = GClass1328.gclass1360_1;
			if (gclass2 == null)
			{
				GClass1360 gclass4 = new GClass1360(null, (GEnum196)16, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.999f, true, GStruct88.White, null);
				gclass4.float_3 = 0f;
				GClass1328.gclass1360_0 = gclass4;
				gclass2 = gclass4;
				GClass1187.gclass1405_1.method_11(gclass2);
				GClass1360 gclass5 = new GClass1360(null, (GEnum196)16, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 1f, true, GStruct88.White, null);
				gclass5.float_3 = 0f;
				GClass1328.gclass1360_1 = gclass5;
				gclass3 = gclass5;
				GClass1187.gclass1405_1.method_11(gclass3);
			}
			bool flag = false;
			for (int i = 0; i < gclass2.list_0.Count; i++)
			{
				if (gclass2.list_0[i].genum201_0 == GEnum201.Rotation)
				{
					flag = true;
					IL_140:
					if (!GClass651.gclass646_0.CursorRotate)
					{
						gclass2.list_0.Clear();
						gclass2.float_1 = 0f;
						gclass2.gstruct88_0 = GStruct88.White;
					}
					else if (!flag)
					{
						gclass2.list_0.Add(new GClass1413(GEnum201.Rotation, 0f, 6.2831855f, 0, 10000, (GEnum264)0)
						{
							bool_0 = true
						});
					}
					gclass2.genum275_0 = (gclass3.genum275_0 = (GClass651.gclass646_0.CursorCentre ? GEnum275.Centre : GEnum275.TopLeft));
					gclass2.float_2 = 1f;
					gclass2.SetTexture(gclass);
					gclass3.SetTexture(GClass1422.smethod_1("cursormiddle", gclass.genum199_0, null));
					GClass1328.smethod_28();
					return;
				}
			}
			goto IL_140;
		}
	}

	// Token: 0x060022B2 RID: 8882 RVA: 0x000B9E18 File Offset: 0x000B8018
	internal static Font smethod_13(float float_0, FontStyle fontStyle_0)
	{
		string text = Path.Combine(GClass651.gclass646_0.method_13(), "taiko.ttf");
		if (!GClass651.smethod_19() && File.Exists(text))
		{
			Font result;
			using (PrivateFontCollection privateFontCollection = new PrivateFontCollection())
			{
				privateFontCollection.AddFontFile(text);
				result = new Font(privateFontCollection.Families[0], 19f, fontStyle_0);
			}
			return result;
		}
		return null;
	}

	// Token: 0x060022B3 RID: 8883 RVA: 0x000B9E8C File Offset: 0x000B808C
	internal static GClass646 smethod_14(string string_0)
	{
		GClass646 gclass = new GClass646();
		gclass.RawName = string_0;
		string text = Path.Combine(gclass.method_13(), "skin.ini");
		bool flag = File.Exists(text);
		bool flag2;
		if ((flag2 = (string_0 == "Default")) || string_0 == "User" || !flag)
		{
			gclass.Version = 2.7;
		}
		GClass646 result;
		try
		{
			if (flag2)
			{
				gclass.SkinName = " osu!";
				gclass.SkinAuthor = "peppy";
			}
			else if (flag)
			{
				gclass.method_2(text);
			}
			return gclass;
		}
		catch (Exception ex)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.SkinManager_ErrorLoadingConfig), 5000, (GEnum197)0);
			if (flag2)
			{
				return gclass;
			}
			try
			{
				File.WriteAllText(Path.Combine(GClass651.smethod_0(), string_0, "error.txt"), ex.ToString());
			}
			catch
			{
			}
			result = GClass651.smethod_14("Default");
		}
		return result;
	}

	// Token: 0x060022B4 RID: 8884 RVA: 0x000B9F80 File Offset: 0x000B8180
	internal static void smethod_15()
	{
		if (GClass651.smethod_19())
		{
			GClass651.smethod_24();
		}
		FileStream fileStream = new FileStream(Path.Combine(GClass651.gclass646_0.method_13(), "skin.ini"), FileMode.Create);
		try
		{
			StreamWriter streamWriter = new StreamWriter(fileStream);
			try
			{
				GClass651.gclass646_0.method_3(streamWriter);
			}
			finally
			{
				((IDisposable)streamWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	// Token: 0x060022B5 RID: 8885 RVA: 0x000B9FF4 File Offset: 0x000B81F4
	internal static GClass647 smethod_16(int int_0, GEnum148 genum148_0)
	{
		GClass651.GClass652 gclass = new GClass651.GClass652();
		gclass.int_0 = int_0;
		GClass647 gclass2 = GClass651.gclass646_0.ManiaSkins.Find(new Predicate<GClass647>(gclass.method_0));
		if (gclass2 == null)
		{
			gclass2 = new GClass647(gclass.int_0);
			GClass651.gclass646_0.ManiaSkins.Add(gclass2);
		}
		if (gclass.int_0 <= 1)
		{
			gclass2.method_14(false);
			gclass2.SplitStagesFromSkin = null;
		}
		else
		{
			gclass2.method_14(gclass.int_0 >= 10 || (genum148_0 & GEnum148.KeyCoop) > GEnum148.None);
		}
		return gclass2;
	}

	// Token: 0x060022B6 RID: 8886 RVA: 0x000BA088 File Offset: 0x000B8288
	internal static void smethod_17()
	{
		GClass651.dictionary_1.Clear();
		foreach (KeyValuePair<string, GStruct88> keyValuePair in GClass651.gclass646_0.Colours)
		{
			GClass651.dictionary_1[keyValuePair.Key] = keyValuePair.Value;
		}
	}

	// Token: 0x060022B7 RID: 8887 RVA: 0x000BA0FC File Offset: 0x000B82FC
	internal static GStruct88 smethod_18(string string_0, bool bool_2)
	{
		GStruct88 gstruct;
		if (bool_2 && GClass651.dictionary_0.TryGetValue(string_0, out gstruct))
		{
			if (gstruct.A > 0)
			{
				return gstruct;
			}
			return GStruct88.TransparentWhite;
		}
		else
		{
			if (GClass651.dictionary_1.TryGetValue(string_0, out gstruct) && gstruct.A > 0)
			{
				return gstruct;
			}
			return GStruct88.TransparentWhite;
		}
	}

	// Token: 0x060022B8 RID: 8888 RVA: 0x0001B931 File Offset: 0x00019B31
	internal static bool smethod_19()
	{
		return GClass651.gclass646_0 != null && GClass651.gclass646_0.RawName == "Default";
	}

	// Token: 0x060022B9 RID: 8889 RVA: 0x000BA14C File Offset: 0x000B834C
	internal static bool smethod_20()
	{
		return GClass1187.bool_20 && (GClass651.bool_1 || GClass651.smethod_19() || GClass651.gclass646_0 == null || GClass651.gclass646_0.RawName == "User" || GClass651.gclass646_0.Version > 1.0);
	}

	// Token: 0x060022BA RID: 8890 RVA: 0x0001B950 File Offset: 0x00019B50
	internal static void smethod_21()
	{
		if (GClass651.list_0 == null)
		{
			GClass651.smethod_6();
		}
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x0001B95E File Offset: 0x00019B5E
	internal static void smethod_22()
	{
		GClass1390.smethod_2();
	}

	// Token: 0x060022BC RID: 8892 RVA: 0x0001B965 File Offset: 0x00019B65
	public static void smethod_23(GClass1380 gclass1380_1)
	{
		GClass651.list_1.Add(gclass1380_1);
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x000BA1A4 File Offset: 0x000B83A4
	internal static void smethod_24()
	{
		if (!GClass651.smethod_19())
		{
			return;
		}
		string path = Path.Combine(GClass651.smethod_0(), "User");
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		GClass1486.gclass1494_22.SetValue("User");
		if (GClass651.gclass646_0.RawName != "User")
		{
			GClass651.smethod_9(GClass1486.gclass1494_22, true);
			if (GClass1187.smethod_75())
			{
				GClass1187.SetMode(GClass1187.genum113_1, true);
			}
		}
	}

	// Token: 0x060022BE RID: 8894 RVA: 0x0001B972 File Offset: 0x00019B72
	internal static GStruct88 smethod_25()
	{
		return GClass651.gstruct88_0[GClass1545.smethod_1(0, 4)];
	}

	// Token: 0x04001804 RID: 6148
	private static GDelegate130 gdelegate130_0;

	// Token: 0x04001805 RID: 6149
	private static GDelegate130 gdelegate130_1;

	// Token: 0x04001806 RID: 6150
	internal static Dictionary<string, GStruct88> dictionary_0 = new Dictionary<string, GStruct88>();

	// Token: 0x04001807 RID: 6151
	internal static Dictionary<string, GStruct88> dictionary_1 = new Dictionary<string, GStruct88>();

	// Token: 0x04001808 RID: 6152
	internal static GClass646 gclass646_0;

	// Token: 0x04001809 RID: 6153
	internal static GClass646 gclass646_1;

	// Token: 0x0400180A RID: 6154
	internal static GStruct88[] gstruct88_0 = new GStruct88[]
	{
		new GStruct88(byte.MaxValue, 192, 0),
		new GStruct88(0, 202, 0),
		new GStruct88(18, 124, byte.MaxValue),
		new GStruct88(242, 24, 57),
		new GStruct88(0, 0, 0, 0),
		new GStruct88(0, 0, 0, 0),
		new GStruct88(0, 0, 0, 0),
		new GStruct88(0, 0, 0, 0)
	};

	// Token: 0x0400180B RID: 6155
	internal static List<string> list_0;

	// Token: 0x0400180C RID: 6156
	private static List<GClass1380> list_1 = new List<GClass1380>();

	// Token: 0x0400180D RID: 6157
	internal static GInterface50 ginterface50_0;

	// Token: 0x0400180E RID: 6158
	private static GClass1095 gclass1095_0;

	// Token: 0x0400180F RID: 6159
	internal static GClass1380 gclass1380_0;

	// Token: 0x04001810 RID: 6160
	public static bool bool_0;

	// Token: 0x04001811 RID: 6161
	public static GStruct88 gstruct88_1 = new GStruct88(236, 117, 140);

	// Token: 0x04001812 RID: 6162
	public static GStruct88 gstruct88_2 = new GStruct88(187, 17, 119);

	// Token: 0x04001813 RID: 6163
	public static GStruct88 gstruct88_3 = new GStruct88(34, 153, 187);

	// Token: 0x04001814 RID: 6164
	internal static bool bool_1;

	// Token: 0x04001815 RID: 6165
	private static GClass646 gclass646_2;

	// Token: 0x02000470 RID: 1136
	public sealed class GClass652
	{
		// Token: 0x060022C0 RID: 8896 RVA: 0x0001B985 File Offset: 0x00019B85
		internal bool method_0(GClass647 gclass647_0)
		{
			return gclass647_0.Columns == this.int_0;
		}

		// Token: 0x04001816 RID: 6166
		public int int_0;
	}

	// Token: 0x02000471 RID: 1137
	public sealed class GClass653
	{
		// Token: 0x060022C2 RID: 8898 RVA: 0x000BA32C File Offset: 0x000B852C
		internal void Apply()
		{
			if (GClass651.ginterface50_0 == null)
			{
				GClass651.ginterface50_0 = new GClass1104();
			}
			GClass651.ginterface50_0.SetColours(this.list_0, GClass651.ginterface50_0.GetFallbackColour(), GClass651.ginterface50_0.GetDefaultColour(), GClass651.smethod_18("SliderBorder", true), GClass651.gclass1095_0.float_0 * GClass1187.gclass1387_0.method_8());
		}

		// Token: 0x04001817 RID: 6167
		public List<GStruct88> list_0;
	}

	// Token: 0x02000472 RID: 1138
	public sealed class GClass654
	{
		// Token: 0x060022C4 RID: 8900 RVA: 0x0001B995 File Offset: 0x00019B95
		internal bool method_0(string string_1)
		{
			return string_1.Equals(this.string_0, StringComparison.CurrentCultureIgnoreCase);
		}

		// Token: 0x04001818 RID: 6168
		public string string_0;
	}
}
