using System;

// Token: 0x0200061A RID: 1562
public sealed class GClass871 : GClass861
{
	// Token: 0x06002F87 RID: 12167 RVA: 0x00023F39 File Offset: 0x00022139
	internal GClass871(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)33);
	}

	// Token: 0x06002F88 RID: 12168 RVA: 0x001279E0 File Offset: 0x00125BE0
	internal override bool CaptureBackup()
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		this.gstruct84_0 = gclass.gclass1360_0.gstruct84_1;
		this.float_0 = gclass.gclass1360_0.float_2;
		this.gstruct88_0 = gclass.gclass1360_0.gstruct88_0;
		return true;
	}

	// Token: 0x06002F89 RID: 12169 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002F8A RID: 12170 RVA: 0x00127A34 File Offset: 0x00125C34
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		gclass.gclass1360_0.gstruct84_1 = this.gstruct84_0;
		gclass.gclass1360_0.float_2 = this.float_0;
		gclass.gclass1360_0.gstruct88_0 = this.gstruct88_0;
		base.method_17(gclass);
	}

	// Token: 0x04002250 RID: 8784
	private GStruct84 gstruct84_0;

	// Token: 0x04002251 RID: 8785
	private float float_0;

	// Token: 0x04002252 RID: 8786
	private GStruct88 gstruct88_0;
}
