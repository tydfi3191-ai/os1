using System;

// Token: 0x020007B4 RID: 1972
public sealed class GClass720 : GClass717
{
	// Token: 0x06003980 RID: 14720 RVA: 0x00029B70 File Offset: 0x00027D70
	internal GClass720(GClass1405 gclass1405_1) : base(gclass1405_1)
	{
	}

	// Token: 0x06003981 RID: 14721 RVA: 0x0002676D File Offset: 0x0002496D
	protected override string FormatCombo()
	{
		return this.int_0.ToString();
	}

	// Token: 0x06003982 RID: 14722 RVA: 0x0017FA8C File Offset: 0x0017DC8C
	protected override void CreateSprites()
	{
		GClass646 gclass646_ = GClass651.gclass646_0;
		GStruct84 gstruct84_ = new GStruct84(2f, 240f);
		this.gclass1368_0 = new GClass1368(this.FormatCombo(), gclass646_.FontCombo, (float)gclass646_.FontComboOverlap, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_, 0.9f, true, GStruct88.TransparentWhite, true, (GEnum199)7);
		this.gclass1368_1 = new GClass1368(string.Empty, gclass646_.FontCombo, (float)gclass646_.FontComboOverlap, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_, 0.91f, true, GStruct88.TransparentWhite, true, (GEnum199)7);
		this.gclass1368_1.bool_7 = true;
		this.gclass1405_0.method_11(this.gclass1368_0);
		this.gclass1405_0.method_11(this.gclass1368_1);
	}

	// Token: 0x06003983 RID: 14723 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Show()
	{
	}

	// Token: 0x06003984 RID: 14724 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Hide()
	{
	}

	// Token: 0x06003985 RID: 14725 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void UpdateVisibility()
	{
	}

	// Token: 0x06003986 RID: 14726 RVA: 0x00029B79 File Offset: 0x00027D79
	internal void method_3(float float_0)
	{
		base.UpdateDisplay();
		this.gclass1368_0.gstruct84_1.X = float_0;
		this.gclass1368_1.gstruct84_1.X = float_0;
	}

	// Token: 0x06003987 RID: 14727 RVA: 0x00029BA3 File Offset: 0x00027DA3
	protected override void OnDisplayedComboDecreased()
	{
		this.gclass1368_0.method_15(100, (GEnum264)0, 0);
	}

	// Token: 0x06003988 RID: 14728 RVA: 0x0017FB3C File Offset: 0x0017DD3C
	protected override void AnimateComboIncrement(bool bool_1)
	{
		this.gclass1368_0.list_0.Clear();
		this.gclass1368_1.list_0.Clear();
		this.gclass1368_0.float_3 = 1f;
		this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1,
			byte_0 = 1
		});
		this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 1000, GClass1187.int_2 + 1300, (GEnum264)0)
		{
			byte_0 = 1
		});
		this.gclass1368_1.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 2.4f, GClass1187.int_2, GClass1187.int_2 + 400, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1,
			byte_0 = 1
		});
		this.gclass1368_1.list_0.Add(new GClass1413(GEnum201.Fade, 0.7f, 0f, GClass1187.int_2, GClass1187.int_2 + 400, (GEnum264)0)
		{
			byte_0 = 1
		});
	}

	// Token: 0x06003989 RID: 14729 RVA: 0x00029BB4 File Offset: 0x00027DB4
	internal void method_4(GStruct88 gstruct88_0)
	{
		this.gclass1368_1.method_39(gstruct88_0, 300);
	}
}
