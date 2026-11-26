using System;

// Token: 0x02000843 RID: 2115
public sealed class GClass1123
{
	// Token: 0x06003D65 RID: 15717 RVA: 0x0002C005 File Offset: 0x0002A205
	public GClass1123(double double_0, bool bool_0)
	{
		this.Rate = double_0;
		this.AdjustPitch = bool_0;
	}

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x06003D66 RID: 15718 RVA: 0x0002C01B File Offset: 0x0002A21B
	public double Rate { get; }

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x06003D67 RID: 15719 RVA: 0x0002C023 File Offset: 0x0002A223
	public bool AdjustPitch { get; }

	// Token: 0x06003D68 RID: 15720 RVA: 0x0002C02B File Offset: 0x0002A22B
	public string method_0()
	{
		return GClass1124.smethod_21(this.Rate);
	}
}
