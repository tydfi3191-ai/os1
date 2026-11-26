using System;
using System.Runtime.CompilerServices;

// Token: 0x02000A75 RID: 2677
public static class GClass1346
{
	// Token: 0x06004A3C RID: 19004 RVA: 0x001E1934 File Offset: 0x001DFB34
	internal static bool smethod_0()
	{
		if (!GClass1486.gclass1491_49)
		{
			return true;
		}
		try
		{
			if (GClass1346.gclass1391_0 != null)
			{
				GClass1346.gclass1391_0.Dispose();
			}
			GClass1346.gclass1391_0 = new GClass1391(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, null);
			if (GClass1346.gclass1399_0 != null)
			{
				GClass1346.gclass1399_0.Dispose();
			}
			GClass1346.gclass1399_0 = GClass1398.smethod_5(GEnum202.Texture2D, GEnum266.Bloom, false);
			GDelegate130 gdelegate130_;
			if ((gdelegate130_ = GClass1346.<>O.<0>__OnResized) == null)
			{
				gdelegate130_ = (GClass1346.<>O.<0>__OnResized = new GDelegate130(GClass1346.smethod_1));
			}
			GClass1187.smethod_60(gdelegate130_);
			GDelegate130 gdelegate130_2;
			if ((gdelegate130_2 = GClass1346.<>O.<0>__OnResized) == null)
			{
				gdelegate130_2 = (GClass1346.<>O.<0>__OnResized = new GDelegate130(GClass1346.smethod_1));
			}
			GClass1187.smethod_59(gdelegate130_2);
		}
		catch
		{
			GClass1486.gclass1491_50.method_1(false);
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.BloomRenderer_InitializationFailed));
		}
		return true;
	}

	// Token: 0x06004A3D RID: 19005 RVA: 0x00033E34 File Offset: 0x00032034
	private static void smethod_1()
	{
		GClass1346.smethod_0();
	}

	// Token: 0x06004A3E RID: 19006 RVA: 0x00033E3C File Offset: 0x0003203C
	internal static void smethod_2()
	{
		if (GClass1486.gclass1491_50 || GClass1346.bool_1)
		{
			if (GClass1346.gclass1391_0 == null)
			{
				GClass1346.smethod_0();
			}
			GClass1346.gclass1391_0.method_5();
		}
	}

	// Token: 0x06004A3F RID: 19007 RVA: 0x001E1A18 File Offset: 0x001DFC18
	internal static void smethod_3()
	{
		if (!GClass1486.gclass1491_50 && !GClass1346.bool_1)
		{
			return;
		}
		GClass1346.gclass1391_0.method_6();
		try
		{
			if (GControl1.bool_6)
			{
				GControl1.smethod_22(1, 0);
				GClass1346.gclass1391_0.method_0().Draw(GStruct84.Zero, GStruct84.Zero, GStruct88.White, new GStruct84(1f, -1f), 0f, null, null);
			}
			GControl1.smethod_22(770, 771);
			GClass1346.gclass1399_0.method_2();
			if (GClass1486.gclass1491_50)
			{
				GClass1346.gclass1399_0.gclass608_0["mag"] = 0.004f;
				GClass1346.gclass1399_0.gclass608_0["alpha"] = 0.15f;
				GClass1346.gclass1399_0.gclass608_0["hirange"] = false;
				GClass1346.gclass1399_0.gclass608_0["redtint"] = 0f;
				GClass1346.gclass1391_0.method_0().Draw(GStruct84.Zero, GStruct84.Zero, GStruct88.White, new GStruct84(1f, -1f), 0f, null, null);
			}
			if (GClass1346.bool_1)
			{
				GClass1346.gclass1399_0.gclass608_0["mag"] = GClass1346.float_1;
				GClass1346.gclass1399_0.gclass608_0["alpha"] = GClass1346.float_0;
				GClass1346.gclass1399_0.gclass608_0["hirange"] = GClass1346.bool_2;
				GClass1346.gclass1399_0.gclass608_0["redtint"] = GClass1346.float_2;
				if (GClass1346.bool_0)
				{
					GControl1.smethod_22(770, 1);
				}
				GClass1346.gclass1391_0.method_0().Draw(GStruct84.Zero, GStruct84.Zero, GStruct88.White, new GStruct84(1f, -1f), 0f, null, null);
				if (GClass1346.bool_0)
				{
					GControl1.smethod_22(770, 771);
				}
			}
			GClass1346.gclass1399_0.method_3();
		}
		catch
		{
		}
	}

	// Token: 0x0400374E RID: 14158
	internal static bool bool_0;

	// Token: 0x0400374F RID: 14159
	internal static float float_0 = 0.2f;

	// Token: 0x04003750 RID: 14160
	internal static GStruct88 gstruct88_0 = GStruct88.White;

	// Token: 0x04003751 RID: 14161
	internal static bool bool_1;

	// Token: 0x04003752 RID: 14162
	internal static bool bool_2;

	// Token: 0x04003753 RID: 14163
	internal static float float_1 = 0.004f;

	// Token: 0x04003754 RID: 14164
	internal static float float_2;

	// Token: 0x04003755 RID: 14165
	private static GClass1391 gclass1391_0;

	// Token: 0x04003756 RID: 14166
	private static GClass1399 gclass1399_0;

	// Token: 0x02000A76 RID: 2678
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003757 RID: 14167
		public static GDelegate130 <0>__OnResized;
	}
}
