using System;

// Token: 0x02000246 RID: 582
public sealed class GClass324 : GClass304
{
	// Token: 0x060011E7 RID: 4583 RVA: 0x00011CD7 File Offset: 0x0000FED7
	public GClass324() : base(7)
	{
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x00011CE0 File Offset: 0x0000FEE0
	public object GetValue0650_1133()
	{
		return this.value2;
	}

	// Token: 0x060011E9 RID: 4585 RVA: 0x00011CE8 File Offset: 0x0000FEE8
	public void SetValue0650_1134(object object_0)
	{
		this.value2 = object_0;
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x00011CF1 File Offset: 0x0000FEF1
	public override object Method1135()
	{
		return this.GetValue0650_1133();
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x00011CF9 File Offset: 0x0000FEF9
	public override void Method1136(object object_0)
	{
		this.SetValue0650_1134(object_0);
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x00011D02 File Offset: 0x0000FF02
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		this.SetValue0650_1134(gclass304_0.Method1135());
		return this;
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x00011D1D File Offset: 0x0000FF1D
	public override GClass304 Method1138()
	{
		GClass324 gclass = new GClass324();
		gclass.SetValue0650_1134(this.value2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x040008C7 RID: 2247
	private object value2;
}
