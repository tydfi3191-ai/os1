using System;
using System.Collections.Generic;

// Token: 0x02000A70 RID: 2672
public sealed class GClass1344
{
	// Token: 0x06004A1D RID: 18973 RVA: 0x001E0418 File Offset: 0x001DE618
	internal GClass1344(string string_1, int int_2, GStruct182 gstruct182_0)
	{
		this.int_0 = int_2;
		this.string_0 = string_1;
		this.list_0 = new List<GClass1360>(4);
		if (gstruct182_0.Width != 0f && gstruct182_0.Height != 0f)
		{
			GClass1360 item = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 0f), 0.9f, false, GStruct88.Black, null)
			{
				float_3 = 0.94f,
				gstruct84_2 = new GStruct84(gstruct182_0.X, 480f) * 1.6f
			};
			this.list_0.Add(item);
			item = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(gstruct182_0.X + gstruct182_0.Width, 0f), 0.9f, false, GStruct88.Black, null)
			{
				float_3 = 0.94f,
				gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.method_0() - gstruct182_0.X - gstruct182_0.Width, 480f) * 1.6f
			};
			this.list_0.Add(item);
			item = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(gstruct182_0.X, 0f), 0.9f, false, GStruct88.Black, null)
			{
				float_3 = 0.94f,
				gstruct84_2 = new GStruct84(gstruct182_0.Width, gstruct182_0.Y) * 1.6f
			};
			this.list_0.Add(item);
			item = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(gstruct182_0.X, gstruct182_0.Y + gstruct182_0.Height), 0.9f, false, GStruct88.Black, null)
			{
				float_3 = 0.94f,
				gstruct84_2 = new GStruct84(gstruct182_0.Width, 480f - gstruct182_0.Y - gstruct182_0.Height) * 1.6f
			};
			this.list_0.Add(item);
		}
	}

	// Token: 0x06004A1E RID: 18974 RVA: 0x001E061C File Offset: 0x001DE81C
	internal void method_0()
	{
		foreach (GClass1360 gclass in this.list_0)
		{
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.8f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)0));
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0.8f, 0f, GClass1187.int_2 + this.int_0, GClass1187.int_2 + this.int_0 + 150, (GEnum264)0));
		}
	}

	// Token: 0x0400372E RID: 14126
	internal List<GClass1360> list_0;

	// Token: 0x0400372F RID: 14127
	internal int int_0;

	// Token: 0x04003730 RID: 14128
	internal string string_0;

	// Token: 0x04003731 RID: 14129
	internal int int_1;
}
