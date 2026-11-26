using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000AC0 RID: 2752
internal static class Class155
{
	// Token: 0x06004C5C RID: 19548 RVA: 0x001EB410 File Offset: 0x001E9610
	internal static void Apply(GClass1405 gclass1405_0, GClass1051 gclass1051_0)
	{
		if (gclass1405_0 == null)
		{
			return;
		}
		object obj = Class155.object_0;
		lock (obj)
		{
			if (Class155.gclass1418_0 == null)
			{
				Class155.gclass1418_0 = new GClass1418(2048, 2048);
			}
			List<GClass1357> list_ = gclass1405_0.list_2;
			List<GClass1357> list;
			lock (list_)
			{
				list = new List<GClass1357>(gclass1405_0.list_2);
			}
			foreach (GClass1357 gclass in list)
			{
				GClass1368 gclass2 = gclass as GClass1368;
				if (gclass2 == null)
				{
					GClass1362 gclass3 = gclass as GClass1362;
					if (gclass3 == null)
					{
						if (!(gclass is GClass1367))
						{
							GClass1360 gclass4 = gclass as GClass1360;
							if (gclass4 != null)
							{
								GClass1380 texture = gclass4.GetTexture();
								GClass1380 gclass5 = Class155.smethod_0(texture, gclass1051_0);
								if (gclass5 != texture)
								{
									int int_ = gclass4.int_4;
									int int_2 = gclass4.int_5;
									int int_3 = gclass4.int_3;
									int int_4 = gclass4.int_2;
									gclass4.SetTexture(gclass5);
									gclass4.int_4 = int_;
									gclass4.int_5 = int_2;
									gclass4.int_3 = int_3;
									gclass4.int_2 = int_4;
								}
							}
						}
					}
					else
					{
						GClass1380[] array = gclass3.method_53();
						if (array != null && array.Length != 0)
						{
							GClass1380[] array2 = new GClass1380[array.Length];
							for (int i = 0; i < array.Length; i++)
							{
								array2[i] = Class155.smethod_0(array[i], gclass1051_0);
							}
							gclass3.method_54(array2);
						}
					}
				}
				else
				{
					gclass2.GetTextSize();
					for (int j = 0; j < gclass2.list_5.Count; j++)
					{
						gclass2.list_5[j] = Class155.smethod_0(gclass2.list_5[j], gclass1051_0);
					}
				}
			}
		}
	}

	// Token: 0x06004C5D RID: 19549 RVA: 0x001EB644 File Offset: 0x001E9844
	private static GClass1380 smethod_0(GClass1380 gclass1380_0, GClass1051 gclass1051_0)
	{
		if (gclass1380_0 == null || gclass1380_0.method_4() || string.IsNullOrEmpty(gclass1380_0.string_0) || gclass1380_0.method_0() > 1024 || gclass1380_0.method_1() > 1024)
		{
			return gclass1380_0;
		}
		GClass1380 gclass;
		if (Class155.dictionary_0.TryGetValue(gclass1380_0, out gclass) && gclass != null && !gclass.method_4())
		{
			return gclass;
		}
		GClass1380 gclass2 = null;
		try
		{
			switch (gclass1380_0.genum199_0)
			{
			case (GEnum199)1:
				gclass2 = (File.Exists(gclass1380_0.string_0) ? GClass1380.smethod_3(gclass1380_0.string_0, Class155.gclass1418_0) : GClass1380.smethod_1(gclass1380_0.string_0, Class155.gclass1418_0));
				break;
			case (GEnum199)2:
				gclass2 = GClass1380.smethod_3(gclass1380_0.string_0, Class155.gclass1418_0);
				break;
			case (GEnum199)4:
				using (Stream stream = (gclass1051_0 != null) ? gclass1051_0.method_46(gclass1380_0.string_0) : null)
				{
					gclass2 = GClass1380.smethod_4(stream, Class155.gclass1418_0);
				}
				break;
			}
		}
		catch
		{
			gclass2 = null;
		}
		if (gclass2 != null && gclass2.method_0() == gclass1380_0.method_0())
		{
			if (gclass2.method_1() == gclass1380_0.method_1())
			{
				gclass2.resolutionScale = gclass1380_0.resolutionScale;
				gclass2.string_1 = gclass1380_0.string_1;
				gclass2.genum199_0 = gclass1380_0.genum199_0;
				gclass2.string_0 = gclass1380_0.string_0;
				gclass2.method_9();
				Class155.dictionary_0[gclass1380_0] = gclass2;
				return gclass2;
			}
		}
		Class155.dictionary_0[gclass1380_0] = gclass1380_0;
		return gclass1380_0;
	}

	// Token: 0x040038D1 RID: 14545
	private const int int_0 = 2048;

	// Token: 0x040038D2 RID: 14546
	private const int int_1 = 1024;

	// Token: 0x040038D3 RID: 14547
	private static readonly object object_0 = new object();

	// Token: 0x040038D4 RID: 14548
	private static readonly Dictionary<GClass1380, GClass1380> dictionary_0 = new Dictionary<GClass1380, GClass1380>();

	// Token: 0x040038D5 RID: 14549
	private static GClass1418 gclass1418_0;
}
