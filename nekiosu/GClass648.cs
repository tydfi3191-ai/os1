using System;

// Token: 0x020007BA RID: 1978
[Serializable]
public sealed class GClass648 : GClass645
{
	// Token: 0x060039BA RID: 14778 RVA: 0x00029DF6 File Offset: 0x00027FF6
	public GClass648()
	{
	}

	// Token: 0x060039BB RID: 14779 RVA: 0x00029E09 File Offset: 0x00028009
	public GClass648(GClass648 gclass648_0) : this()
	{
	}

	// Token: 0x060039BC RID: 14780 RVA: 0x00181A0C File Offset: 0x0017FC0C
	internal GStruct88 method_13()
	{
		GStruct88? gstruct = this.colourHyperDashAfterImage;
		if (gstruct == null)
		{
			return this.ColourHyperDash;
		}
		return gstruct.GetValueOrDefault();
	}

	// Token: 0x060039BD RID: 14781 RVA: 0x00181A38 File Offset: 0x0017FC38
	internal GStruct88 method_14()
	{
		GStruct88? gstruct = this.colourHyperDashFruit;
		if (gstruct == null)
		{
			return this.ColourHyperDash;
		}
		return gstruct.GetValueOrDefault();
	}

	// Token: 0x060039BE RID: 14782 RVA: 0x00181A64 File Offset: 0x0017FC64
	protected override void ReadSettings()
	{
		base.method_4("CatchTheBeat");
		base.method_5<GStruct88>("HyperDash", ref this.ColourHyperDash);
		base.method_5<GStruct88?>("HyperDashAfterImage", ref this.colourHyperDashAfterImage);
		base.method_5<GStruct88?>("HyperDashFruit", ref this.colourHyperDashFruit);
	}

	// Token: 0x060039BF RID: 14783 RVA: 0x00181AB4 File Offset: 0x0017FCB4
	protected override void WriteSettings()
	{
		base.method_4("CatchTheBeat");
		base.method_10("HyperDash", "ColourHyperDash", false);
		base.method_9<GStruct88>("HyperDashAfterImage", this.method_13(), this.ColourHyperDash, false);
		base.method_9<GStruct88>("HyperDashFruit", this.method_14(), this.ColourHyperDash, false);
	}

	// Token: 0x04002ABD RID: 10941
	internal GStruct88 ColourHyperDash = GStruct88.Red;

	// Token: 0x04002ABE RID: 10942
	private GStruct88? colourHyperDashAfterImage;

	// Token: 0x04002ABF RID: 10943
	private GStruct88? colourHyperDashFruit;
}
