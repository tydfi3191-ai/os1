using System;

// Token: 0x020007CE RID: 1998
public sealed class GClass1075 : GClass1072
{
	// Token: 0x06003A2B RID: 14891 RVA: 0x00182D90 File Offset: 0x00180F90
	public GClass1075(GClass1095 gclass1095_1, GStruct84 gstruct84_3, int int_17, bool bool_11, GEnum223 genum223_1, string string_2) : base(gclass1095_1, gstruct84_3, int_17, bool_11, genum223_1, "drop")
	{
		GClass1075.GClass1036 gclass = new GClass1075.GClass1036();
		this.list_1.ForEach(delegate(GClass1360 gclass1360_0)
		{
			gclass1360_0.float_2 *= 0.4f;
		});
		gclass.gclass1413_0 = new GClass1413(GEnum201.Rotation, 0f, 0f, this.int_0 - this.gclass1095_0.int_0, this.int_0 + 2000, (GEnum264)0);
		gclass.gclass1413_0.float_1 = (float)gclass.gclass1413_0.method_0() / 200f;
		this.list_1.ForEach(new Action<GClass1360>(gclass.method_0));
	}

	// Token: 0x06003A2C RID: 14892 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool BreaksComboOnMiss()
	{
		return false;
	}

	// Token: 0x06003A2D RID: 14893 RVA: 0x0002A1AA File Offset: 0x000283AA
	internal override void PlayHitSound()
	{
		GClass1519.smethod_28(GClass1519.smethod_47("slidertick", false, false, GClass1519.bool_1 ? ((GEnum199)3) : ((GEnum199)7)), 100, 0f, false, 1f, true);
	}

	// Token: 0x06003A2E RID: 14894 RVA: 0x0002A1D7 File Offset: 0x000283D7
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		this.genum162_0 = (this.bool_9 ? ((GEnum162)16) : ((GEnum162)32));
		this.ApplyJudgementAnimation(this.genum162_0 > (GEnum162)0);
		return this.genum162_0;
	}

	// Token: 0x020007CF RID: 1999
	[Serializable]
	public sealed class GClass1035
	{
		// Token: 0x04002AE7 RID: 10983
		public static readonly GClass1075.GClass1035 instance = new GClass1075.GClass1035();

		// Token: 0x04002AE8 RID: 10984
		public static Action<GClass1360> action;
	}

	// Token: 0x020007D0 RID: 2000
	public sealed class GClass1036
	{
		// Token: 0x06003A31 RID: 14897 RVA: 0x0002A215 File Offset: 0x00028415
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.Add(this.gclass1413_0);
		}

		// Token: 0x04002AE9 RID: 10985
		public GClass1413 gclass1413_0;
	}
}
