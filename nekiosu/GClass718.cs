using System;

// Token: 0x020006CD RID: 1741
public sealed class GClass718 : GClass717
{
	// Token: 0x060033A9 RID: 13225 RVA: 0x00154BF0 File Offset: 0x00152DF0
	internal GClass718(GClass1405 gclass1405_1) : base(gclass1405_1)
	{
		GStruct84 gstruct84_ = new GStruct84((float)(GClass651.smethod_20() ? 56 : 53), 211f);
		this.gclass1368_0.gstruct84_1 = (this.gclass1368_1.gstruct84_1 = (this.gclass1368_0.gstruct84_0 = gstruct84_));
		this.gclass1368_0.gstruct84_5 = (this.gclass1368_1.gstruct84_5 = GStruct84.Zero);
		if (GClass651.smethod_20())
		{
			this.gclass1368_0.bool_24 = true;
		}
		GClass1357 gclass1368_ = this.gclass1368_0;
		GClass1357 gclass1368_2 = this.gclass1368_1;
		float float_ = 0.8f;
		float float_2 = 0.8f;
		gclass1368_2.float_2 = float_;
		gclass1368_.float_2 = float_2;
		this.gclass1368_0.genum275_0 = GEnum275.BottomCentre;
	}

	// Token: 0x060033AA RID: 13226 RVA: 0x0002676D File Offset: 0x0002496D
	protected override string FormatCombo()
	{
		return this.int_0.ToString();
	}

	// Token: 0x060033AB RID: 13227 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Show()
	{
	}

	// Token: 0x060033AC RID: 13228 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Hide()
	{
	}

	// Token: 0x060033AD RID: 13229 RVA: 0x00154CA8 File Offset: 0x00152EA8
	protected override void AnimateComboIncrement(bool bool_1)
	{
		this.gclass1368_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass718.GClass946.instance.method_0));
		this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(1f, 1.4f), new GStruct84(1f, 1f), GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1,
			byte_0 = 1
		});
	}

	// Token: 0x020006CE RID: 1742
	[Serializable]
	public sealed class GClass946
	{
		// Token: 0x060033AE RID: 13230 RVA: 0x0001E859 File Offset: 0x0001CA59
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 1;
		}

		// Token: 0x04002699 RID: 9881
		public static readonly GClass718.GClass946 instance = new GClass718.GClass946();

		// Token: 0x0400269A RID: 9882
		public static Predicate<GClass1413> predicate;
	}
}
