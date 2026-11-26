using System;

// Token: 0x02000B6E RID: 2926
public sealed class GClass1505 : IComparable<GClass1505>
{
	// Token: 0x060050B9 RID: 20665 RVA: 0x00006D4B File Offset: 0x00004F4B
	internal GClass1505()
	{
	}

	// Token: 0x060050BA RID: 20666 RVA: 0x00038237 File Offset: 0x00036437
	public override string ToString()
	{
		return this.string_1;
	}

	// Token: 0x060050BB RID: 20667 RVA: 0x0003823F File Offset: 0x0003643F
	public int CompareTo(GClass1505 other)
	{
		return this.double_0.CompareTo(other.double_0);
	}

	// Token: 0x04003D3F RID: 15679
	internal GClass1051 gclass1051_0;

	// Token: 0x04003D40 RID: 15680
	internal string string_0;

	// Token: 0x04003D41 RID: 15681
	internal string string_1;

	// Token: 0x04003D42 RID: 15682
	internal double double_0;
}
