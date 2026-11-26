using System;
using System.IO;

// Token: 0x02000877 RID: 2167
internal static class Class119
{
	// Token: 0x06003E8F RID: 16015 RVA: 0x00198508 File Offset: 0x00196708
	internal static bool smethod_0()
	{
		bool flag;
		if (GClass516.smethod_20(out flag))
		{
			if (flag)
			{
				GClass571.smethod_1(false);
			}
			return flag;
		}
		GClass1233.smethod_4("Local folder refresh could not finish. Please try again.", GStruct88.OrangeRed, 4000, null);
		return false;
	}

	// Token: 0x06003E90 RID: 16016 RVA: 0x0002CD9E File Offset: 0x0002AF9E
	internal static void smethod_1()
	{
		if (GClass1187.genum113_2 == GEnum113.BeatmapImport)
		{
			return;
		}
		if (Class119.smethod_0())
		{
			GClass571.smethod_1(false);
		}
	}

	// Token: 0x06003E91 RID: 16017 RVA: 0x0002CDB7 File Offset: 0x0002AFB7
	internal static void smethod_2(string string_0)
	{
		if (!GClass516.smethod_17(string_0))
		{
			Class119.smethod_5();
		}
	}

	// Token: 0x06003E92 RID: 16018 RVA: 0x0002CDC6 File Offset: 0x0002AFC6
	internal static void smethod_3(string string_0)
	{
		if (!GClass516.smethod_18(string_0))
		{
			Class119.smethod_5();
		}
	}

	// Token: 0x06003E93 RID: 16019 RVA: 0x0002CDD5 File Offset: 0x0002AFD5
	internal static void smethod_4(string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_1) && !string.IsNullOrEmpty(string_0) && !string_0.StartsWith("\\\\", StringComparison.Ordinal) && (Directory.Exists(string_0) || File.Exists(string_0)) && GClass516.smethod_16(string_0))
		{
			return;
		}
		Class119.smethod_5();
	}

	// Token: 0x06003E94 RID: 16020 RVA: 0x0002CE13 File Offset: 0x0002B013
	private static void smethod_5()
	{
		GClass1233.smethod_4("This location cannot be opened by the offline build.", GStruct88.OrangeRed, 4000, null);
	}

	// Token: 0x06003E95 RID: 16021 RVA: 0x00198540 File Offset: 0x00196740
	internal static void smethod_6()
	{
		if (GClass1507.list_0 != null && !GClass1187.smethod_15() && GClass1187.int_2 >= Class119.int_0)
		{
			Class119.int_0 = GClass1187.int_2 + 250;
			string text;
			if (GClass516.smethod_27(out text))
			{
				Class119.smethod_7(new string[]
				{
					text
				});
			}
			return;
		}
	}

	// Token: 0x06003E96 RID: 16022 RVA: 0x00198590 File Offset: 0x00196790
	internal static void smethod_7(string[] string_0)
	{
		if (string_0 == null)
		{
			return;
		}
		foreach (string text in string_0)
		{
			if (!string.IsNullOrEmpty(text) && File.Exists(text))
			{
				string a = Path.GetExtension(text).ToLowerInvariant();
				if (!(a != ".osu") || !(a != ".osz") || !(a != ".osk") || !(a != ".osr"))
				{
					GEnum113 genum = GClass1187.smethod_48(new string[]
					{
						text
					});
					if (genum != GEnum113.Unknown)
					{
						GClass1187.SetMode(genum, true);
					}
				}
			}
		}
	}

	// Token: 0x04002DC7 RID: 11719
	private static int int_0;
}
