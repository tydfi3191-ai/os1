using System;

// Token: 0x020004C1 RID: 1217
public sealed class GClass700
{
	// Token: 0x060024F3 RID: 9459 RVA: 0x000CC4A0 File Offset: 0x000CA6A0
	public GClass700(string string_0, GStruct84 gstruct84_0, string string_1 = null, bool bool_1 = false, int int_1 = 0, GEnum275 genum275_0 = GEnum275.Centre)
	{
		int num = GClass651.smethod_20() ? -16 : -25;
		GClass1360 gclass = new GClass1360(GClass1422.smethod_6(string_0, (GEnum199)7, true), (GEnum196)6, genum275_0, (GEnum263)0, gstruct84_0, bool_1 ? 0.91f : 0.9f, true, GStruct88.TransparentWhite, null)
		{
			float_3 = 0f
		};
		GClass1413 item = new GClass1413(GEnum201.Scale, 1f, 0.5f, this.int_0 + int_1, this.int_0 + int_1 + 300, (GEnum264)0)
		{
			genum264_0 = (GEnum264)2
		};
		gclass.list_0.Add(item);
		item = new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 + int_1, this.int_0 + int_1 + 300, (GEnum264)0)
		{
			genum264_0 = (GEnum264)2
		};
		gclass.list_0.Add(item);
		this.gclass1360_0 = gclass;
		this.bool_0 = bool_1;
		if (string_1 != null)
		{
			this.method_0(string_1, new GStruct84(gstruct84_0.X + 40f, gstruct84_0.Y + (float)num));
		}
	}

	// Token: 0x060024F4 RID: 9460 RVA: 0x000CC5B4 File Offset: 0x000CA7B4
	internal void method_0(string string_0, GStruct84 gstruct84_0)
	{
		GStruct84 gstruct84_ = new GStruct84(40f, 0f);
		GClass1360 gclass = new GClass1368(string_0, GClass651.gclass646_0.FontScore, (float)GClass651.gclass646_0.FontScoreOverlap, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, 0.8f, true, GStruct88.TransparentWhite, true, (GEnum199)7);
		gclass.float_2 = 1.12f;
		GClass1413 gclass2 = new GClass1413(gclass.gstruct84_1 - gstruct84_, gclass.gstruct84_1, this.int_0 + 200, this.int_0 + 200 + 300, (GEnum264)0);
		gclass2.genum264_0 = (GEnum264)1;
		gclass.list_0.Add(gclass2);
		gclass2 = new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 + 200, this.int_0 + 200 + 300, (GEnum264)0);
		gclass2.genum264_0 = (GEnum264)1;
		gclass.list_0.Add(gclass2);
		this.gclass1360_1 = gclass;
	}

	// Token: 0x060024F5 RID: 9461 RVA: 0x0001D368 File Offset: 0x0001B568
	internal void method_1(float float_0)
	{
		if (this.gclass1360_0 != null)
		{
			this.gclass1360_0.float_1 = float_0;
		}
	}

	// Token: 0x060024F6 RID: 9462 RVA: 0x000CC6A0 File Offset: 0x000CA8A0
	internal void method_2(float float_0, float float_1)
	{
		if (this.gclass1360_0 != null)
		{
			GClass1413 gclass = this.gclass1360_0.list_0.Find(new Predicate<GClass1413>(GClass700.GClass701.instance.method_0));
			if (gclass != null)
			{
				gclass.float_0 = float_0;
				gclass.float_1 = float_1;
			}
		}
	}

	// Token: 0x040019EF RID: 6639
	internal GClass1360 gclass1360_0;

	// Token: 0x040019F0 RID: 6640
	internal GClass1360 gclass1360_1;

	// Token: 0x040019F1 RID: 6641
	internal bool bool_0;

	// Token: 0x040019F2 RID: 6642
	internal int int_0 = GClass1187.int_2 + 300;

	// Token: 0x020004C2 RID: 1218
	[Serializable]
	public sealed class GClass701
	{
		// Token: 0x060024F7 RID: 9463 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x040019F3 RID: 6643
		public static readonly GClass700.GClass701 instance = new GClass700.GClass701();

		// Token: 0x040019F4 RID: 6644
		public static Predicate<GClass1413> predicate;
	}
}
