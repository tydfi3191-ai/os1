using System;

// Token: 0x02000762 RID: 1890
public sealed class GClass731 : GClass729
{
	// Token: 0x06003782 RID: 14210 RVA: 0x00171F54 File Offset: 0x00170154
	internal GClass731(GClass1005 gclass1005_0) : base(gclass1005_0.gclass1405_1)
	{
		this.gclass1360_1.method_8(true);
		this.gclass1360_0.float_1 = -1.5707964f;
		this.gclass1362_0.float_1 = -1.5707964f;
		this.gclass1360_0.float_2 = 0.7f;
		this.gclass1362_0.float_2 = 0.7f;
		this.gclass1360_0.gstruct84_2 = new GStruct84(1f, gclass1005_0.method_36());
		this.gclass1362_0.gstruct84_2 = new GStruct84(1f, gclass1005_0.method_36());
		this.gclass1360_0.gstruct84_1 = new GStruct84(gclass1005_0.method_27() + gclass1005_0.float_0 + 1f, gclass1005_0.method_25() + gclass1005_0.method_23());
		if (this.bool_2)
		{
			this.gclass1362_0.gstruct84_1 = new GStruct84(gclass1005_0.method_27() + gclass1005_0.float_0 + 6.6f, gclass1005_0.method_25() + 474.8f * gclass1005_0.method_36());
		}
		else
		{
			this.gclass1362_0.gstruct84_1 = new GStruct84(gclass1005_0.method_27() + gclass1005_0.float_0 + 8f, gclass1005_0.method_25() + 478f * gclass1005_0.method_36());
		}
		this.bool_0 = false;
		this.gclass1405_0.method_13<GClass1360>(this.list_0);
	}

	// Token: 0x06003783 RID: 14211 RVA: 0x000267DF File Offset: 0x000249DF
	protected override GClass1380[] GetFrames(string string_0)
	{
		return GClass1422.smethod_4(string_0, (GEnum199)3, true);
	}

	// Token: 0x06003784 RID: 14212 RVA: 0x000267D5 File Offset: 0x000249D5
	protected override GClass1380 GetTexture(string string_0)
	{
		return GClass1422.smethod_1(string_0, (GEnum199)3, null);
	}

	// Token: 0x06003785 RID: 14213 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Method3946()
	{
	}

	// Token: 0x06003786 RID: 14214 RVA: 0x001720B0 File Offset: 0x001702B0
	internal override void SetAlpha(float float_0)
	{
		GClass1357 gclass1360_ = this.gclass1360_0;
		this.gclass1362_0.float_3 = float_0;
		gclass1360_.float_3 = float_0;
	}

	// Token: 0x06003787 RID: 14215 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void UpdateMarkerPosition()
	{
	}

	// Token: 0x06003788 RID: 14216 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void AddMarkerBurst()
	{
	}

	// Token: 0x06003789 RID: 14217 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void PulseMarker()
	{
	}

	// Token: 0x0600378A RID: 14218 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void FadeMarkerColour(GStruct88 gstruct88_0)
	{
	}

	// Token: 0x0600378B RID: 14219 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Show()
	{
	}

	// Token: 0x0600378C RID: 14220 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Hide()
	{
	}

	// Token: 0x0600378D RID: 14221 RVA: 0x00028B3E File Offset: 0x00026D3E
	internal override void ResetToFull()
	{
		base.ResetToFull();
		this.SetHealth(200.0);
	}
}
