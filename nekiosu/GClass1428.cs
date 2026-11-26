using System;
using OpenTK.Graphics.ES20;

// Token: 0x02000AA9 RID: 2729
public sealed class GClass1428<TItem> : GClass1426<TItem> where TItem : struct, IEquatable<TItem>
{
	// Token: 0x06004BCA RID: 19402 RVA: 0x00034F89 File Offset: 0x00033189
	public GClass1428(int int_7, int int_8, BeginMode beginMode_1) : base(int_7, int_8)
	{
		this.beginMode_0 = beginMode_1;
	}

	// Token: 0x06004BCB RID: 19403 RVA: 0x00034F9A File Offset: 0x0003319A
	protected override GClass1429<TItem> CreateBuffer()
	{
		return new GClass1431<TItem>(base.method_0(), this.beginMode_0, 35048);
	}

	// Token: 0x04003868 RID: 14440
	private BeginMode beginMode_0;
}
