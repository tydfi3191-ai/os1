using System;

// Token: 0x02000706 RID: 1798
[Attribute2]
public sealed class GClass537 : GClass536
{
	// Token: 0x06003508 RID: 13576 RVA: 0x000274A7 File Offset: 0x000256A7
	public GClass537(GClass1186 gclass1186_1, GClass1095 gclass1095_1) : base(gclass1186_1, gclass1095_1)
	{
	}

	// Token: 0x06003509 RID: 13577 RVA: 0x0015E394 File Offset: 0x0015C594
	internal override void BuildLayout()
	{
		base.BuildLayout();
		this.GetBarCenter();
		float num = this.GetScaledHitWindow() / 2f;
		float scaledHitWindow = this.GetScaledHitWindow();
		GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.GetBarCenter(), 0.79f, true, GStruct88.Black, null);
		gclass.float_3 = 0.4f;
		gclass.gstruct84_2 = new GStruct84(scaledHitWindow, base.method_6() * 24f) * 1.6f;
		this.gclass1405_0.method_11(gclass);
		GClass1078 gclass2 = new GClass1078(this.gclass1095_0, new GStruct84(256f, 365f), 0, false, GEnum223.None, 0);
		gclass2.SetComboColour(GStruct88.Red);
		gclass2.list_1.ForEach(new Action<GClass1360>(GClass537.GClass970.resetSpriteCallbacks.method_0));
		this.gclass1405_0.method_13<GClass1360>(gclass2.list_1);
	}

	// Token: 0x0600350A RID: 13578 RVA: 0x0015E474 File Offset: 0x0015C674
	internal override void OnHitOffset(GClass1056 gclass1056_0, int? nullable_0)
	{
		GClass1078 gclass = gclass1056_0 as GClass1078;
		string str = "particle";
		int int_ = gclass1056_0.int_14;
		GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1(str + int_.ToString(), (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)2, new GStruct84(256f, 365f) + gclass.gstruct84_2, 1f, false, GStruct88.Black, null);
		gclass2.method_16(60000);
		this.gclass1405_0.method_11(gclass2);
		base.OnHitOffset(gclass1056_0, nullable_0);
	}

	// Token: 0x02000707 RID: 1799
	[Attribute2]
	[Serializable]
	public sealed class GClass970
	{
		// Token: 0x0600350B RID: 13579 RVA: 0x000274B1 File Offset: 0x000256B1
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.bool_0 = true;
			gclass1360_0.list_0.Clear();
			gclass1360_0.float_3 = 1f;
		}

		// Token: 0x0400274C RID: 10060
		public static readonly GClass537.GClass970 resetSpriteCallbacks = new GClass537.GClass970();

		// Token: 0x0400274D RID: 10061
		public static Action<GClass1360> action;
	}
}
