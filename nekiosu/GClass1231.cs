using System;
using System.Collections.Generic;

// Token: 0x020008D2 RID: 2258
public sealed class GClass1231
{
	// Token: 0x060040B0 RID: 16560 RVA: 0x001A20C0 File Offset: 0x001A02C0
	internal GClass1231(string string_0, int int_0, GEnum197 genum197_1)
	{
		this.genum197_0 = genum197_1;
		int int_ = GClass1187.int_2;
		int num = int_ + int_0;
		this.gclass1367_0 = new GClass1367(string_0, 18f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2(), 0f), 1f, false, GStruct88.White, false);
		this.gclass1367_0.genum275_0 = GEnum275.TopCentre;
		this.gclass1367_0.genum270_0 = (GEnum270)2;
		this.gclass1367_0.method_63(true);
		this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, int_, int_ + 100, (GEnum264)0));
		this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num, num + 150, (GEnum264)0));
		float num2 = this.gclass1367_0.GetTextSize().Y;
		GClass1367 gclass = this.gclass1367_0;
		gclass.gstruct84_1.Y = gclass.gstruct84_1.Y - num2 / 2f;
		this.list_0.Add(this.gclass1367_0);
		num2 *= 1.5f;
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, new GStruct84(0f, 240f - num2 / 2f), 0.999f, false, new GStruct88(0, 0, 0, 180));
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.genum275_0 = GEnum275.TopLeft;
		this.gclass1360_0.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.method_0(), num2);
		this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84((float)GClass1187.gclass1433_0.method_0(), 0f), this.gclass1360_0.gstruct84_2, int_, int_ + 300, (GEnum264)30));
		this.gclass1360_0.list_0.Add(new GClass1413(new GStruct84(0f, 240f), this.gclass1360_0.gstruct84_0, int_, int_ + 300, (GEnum264)30));
		this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 0.7058824f, 0f, num, num + 150, (GEnum264)0));
		this.list_0.Add(this.gclass1360_0);
		if (genum197_1 != (GEnum197)1)
		{
			if (genum197_1 == (GEnum197)2)
			{
				this.gclass1360_0.gstruct88_0 = GStruct88.Red;
				return;
			}
		}
		else
		{
			this.gclass1367_0.method_59(new GStruct88(146, 82, 0));
			this.gclass1360_0.gstruct88_0 = new GStruct88(byte.MaxValue, 186, 0);
			GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("test-build-overlay", (GEnum199)1, null), GEnum275.BottomLeft, new GStruct84(0f, 240f - num2 / 2f), 0.9991f, false, GStruct88.White);
			gclass2.float_2 = 1.5f;
			gclass2.method_14(300);
			gclass2.method_19(-100f, int_0, (GEnum264)0);
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num, num + 150, (GEnum264)0));
			this.list_0.Add(gclass2);
			gclass2 = new GClass1360(GClass1422.smethod_1("test-build-overlay", (GEnum199)1, null), new GStruct84(-100f, 240f + num2 / 2f), 0.9991f, false, GStruct88.White);
			gclass2.method_42(true);
			gclass2.method_19(0f, int_0, (GEnum264)0);
			gclass2.float_2 = 1.5f;
			gclass2.method_14(300);
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num, num + 150, (GEnum264)0));
			this.list_0.Add(gclass2);
		}
	}

	// Token: 0x060040B1 RID: 16561 RVA: 0x0002E415 File Offset: 0x0002C615
	internal bool method_0()
	{
		return this.list_0.Find(new Predicate<GClass1360>(GClass1231.GClass1232.instance.method_0)) != null;
	}

	// Token: 0x060040B2 RID: 16562 RVA: 0x0002E435 File Offset: 0x0002C635
	internal void method_1()
	{
		this.list_0.ForEach(new Action<GClass1360>(GClass1231.GClass1232.instance.method_1));
		this.list_0.Clear();
	}

	// Token: 0x04002F48 RID: 12104
	internal GEnum197 genum197_0;

	// Token: 0x04002F49 RID: 12105
	private GClass1360 gclass1360_0;

	// Token: 0x04002F4A RID: 12106
	private GClass1367 gclass1367_0;

	// Token: 0x04002F4B RID: 12107
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x020008D3 RID: 2259
	[Serializable]
	public sealed class GClass1232
	{
		// Token: 0x060040B3 RID: 16563 RVA: 0x0002E45D File Offset: 0x0002C65D
		internal bool method_0(GClass1360 gclass1360_0)
		{
			return gclass1360_0.float_3 > 0.01f;
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x0002E46C File Offset: 0x0002C66C
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(300, (GEnum264)0, 0);
			gclass1360_0.method_21(new GStruct84(0f, 15f), 600, (GEnum264)2);
			gclass1360_0.bool_1 = false;
		}

		// Token: 0x04002F4C RID: 12108
		public static readonly GClass1231.GClass1232 instance = new GClass1231.GClass1232();

		// Token: 0x04002F4D RID: 12109
		public static Predicate<GClass1360> isSpriteVisiblePredicate;

		// Token: 0x04002F4E RID: 12110
		public static Action<GClass1360> fadeOutAndSlideAction;
	}
}
