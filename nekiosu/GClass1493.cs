using System;

// Token: 0x02000B56 RID: 2902
public sealed class GClass1493 : GClass1492
{
	// Token: 0x06004FEE RID: 20462 RVA: 0x00037A07 File Offset: 0x00035C07
	public GClass1493(int int_0 = 0) : base((double)int_0)
	{
		this.double_4 = 1.0;
	}

	// Token: 0x06004FEF RID: 20463 RVA: 0x00037A20 File Offset: 0x00035C20
	public int method_5()
	{
		return (int)base.GetValue();
	}

	// Token: 0x06004FF0 RID: 20464 RVA: 0x00037A29 File Offset: 0x00035C29
	public void method_6(int int_0)
	{
		base.SetValue((double)int_0);
	}

	// Token: 0x06004FF1 RID: 20465 RVA: 0x00037A33 File Offset: 0x00035C33
	public int method_7()
	{
		return (int)this.double_3;
	}

	// Token: 0x06004FF2 RID: 20466 RVA: 0x00037A3C File Offset: 0x00035C3C
	public void method_8(int int_0)
	{
		this.double_3 = (double)int_0;
	}

	// Token: 0x06004FF3 RID: 20467 RVA: 0x00037A46 File Offset: 0x00035C46
	public static implicit operator int(GClass1493 gclass1493_0)
	{
		return gclass1493_0.method_5();
	}

	// Token: 0x06004FF4 RID: 20468 RVA: 0x00037A4E File Offset: 0x00035C4E
	public static implicit operator GClass1493(int int_0)
	{
		return new GClass1493(int_0);
	}

	// Token: 0x06004FF5 RID: 20469 RVA: 0x001FF6FC File Offset: 0x001FD8FC
	public override string ToString()
	{
		return this.method_5().ToString(GClass1187.numberFormatInfo_0);
	}

	// Token: 0x06004FF6 RID: 20470 RVA: 0x00037A56 File Offset: 0x00035C56
	internal void method_9()
	{
		this.method_6(this.method_7());
	}
}
