using System;
using System.Collections.Generic;
using OpenTK;

// Token: 0x02000A78 RID: 2680
public static class GClass1347
{
	// Token: 0x06004A41 RID: 19009 RVA: 0x001E1C78 File Offset: 0x001DFE78
	internal static bool smethod_0()
	{
		if (!GClass1486.gclass1491_49)
		{
			return true;
		}
		try
		{
			if (GClass1347.gclass1399_0 != null)
			{
				GClass1347.gclass1399_0.Dispose();
			}
			GClass1347.gclass1399_0 = GClass1398.smethod_5(GEnum202.Texture2D, GEnum266.BlurVertical, false);
			if (GClass1347.gclass1399_1 != null)
			{
				GClass1347.gclass1399_1.Dispose();
			}
			GClass1347.gclass1399_1 = GClass1398.smethod_5(GEnum202.Texture2D, GEnum266.BlurHorizontal, false);
		}
		catch
		{
			GClass1486.gclass1491_49 = false;
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.BlurRenderer_InitializationFailed));
		}
		return true;
	}

	// Token: 0x06004A42 RID: 19010 RVA: 0x001E1D00 File Offset: 0x001DFF00
	internal static GClass1380 smethod_1(GClass1380 gclass1380_0, int int_0, GEnum268 genum268_0)
	{
		GClass1347.GClass1348 gclass = new GClass1347.GClass1348();
		gclass.int_0 = int_0;
		gclass.genum268_0 = genum268_0;
		if (!GClass1486.gclass1491_49 || gclass.int_0 == 0 || gclass1380_0.gpuTexture.bool_0)
		{
			return gclass1380_0;
		}
		List<GStruct138> list = null;
		if (!GClass1347.dictionary_0.TryGetValue(gclass1380_0, out list))
		{
			list = new List<GStruct138>();
		}
		int num = list.FindIndex(new Predicate<GStruct138>(gclass.method_0));
		if (num != -1)
		{
			return list[num].gclass1380_0;
		}
		if (GClass1347.gclass1399_0 == null || GClass1347.gclass1399_1 == null)
		{
			GClass1347.smethod_0();
		}
		GClass608 gclass608_ = GClass1347.gclass1399_0.gclass608_0;
		string string_ = "texSize";
		object value = GClass1347.gclass1399_1.gclass608_0["texSize"] = new Vector2((float)gclass1380_0.method_0(), (float)gclass1380_0.method_1());
		gclass608_[string_] = value;
		GClass1391 gclass2 = new GClass1391(gclass1380_0.method_0(), gclass1380_0.method_1(), null);
		GClass1380 result;
		try
		{
			gclass2.method_5();
			gclass1380_0.gpuTexture.Draw(GStruct84.Zero, GStruct84.Zero, GStruct88.White, new GStruct84(1f, -1f), 0f, null, null);
			for (int i = 0; i < (int)gclass.genum268_0; i++)
			{
				GClass1347.gclass1399_1.method_2();
				GClass1347.gclass1399_1.gclass608_0["radius"] = gclass.int_0;
				gclass2.method_0().Draw(GStruct84.Zero, GStruct84.Zero, GStruct88.White, new GStruct84(1f, -1f), 0f, null, null);
				GClass1347.gclass1399_1.method_3();
				GClass1347.gclass1399_0.method_2();
				GClass1347.gclass1399_0.gclass608_0["radius"] = gclass.int_0;
				gclass2.method_0().Draw(GStruct84.Zero, GStruct84.Zero, GStruct88.White, new GStruct84(1f, -1f), 0f, null, null);
				GClass1347.gclass1399_0.method_3();
			}
			gclass2.method_6();
			gclass2.method_0().textureWrapMode_0 = gclass1380_0.gpuTexture.textureWrapMode_0;
			GClass1380 gclass3 = new GClass1380(gclass2.method_0(), null);
			list.Add(new GStruct138
			{
				genum268_0 = gclass.genum268_0,
				int_0 = gclass.int_0,
				gclass1380_0 = gclass3
			});
			GClass1347.dictionary_0[gclass1380_0] = list;
			result = gclass3;
		}
		finally
		{
			((IDisposable)gclass2).Dispose();
		}
		return result;
	}

	// Token: 0x0400375B RID: 14171
	private static Dictionary<GClass1380, List<GStruct138>> dictionary_0 = new Dictionary<GClass1380, List<GStruct138>>();

	// Token: 0x0400375C RID: 14172
	private static GClass1399 gclass1399_0;

	// Token: 0x0400375D RID: 14173
	private static GClass1399 gclass1399_1;

	// Token: 0x02000A79 RID: 2681
	public sealed class GClass1348
	{
		// Token: 0x06004A44 RID: 19012 RVA: 0x00033E94 File Offset: 0x00032094
		internal bool method_0(GStruct138 gstruct138_0)
		{
			return gstruct138_0.int_0 == this.int_0 && gstruct138_0.genum268_0 == this.genum268_0;
		}

		// Token: 0x0400375E RID: 14174
		public int int_0;

		// Token: 0x0400375F RID: 14175
		public GEnum268 genum268_0;
	}
}
