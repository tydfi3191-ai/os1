using System;
using OpenTK.Graphics.ES20;

// Token: 0x02000B20 RID: 2848
public sealed class GClass1431<TItem> : GClass1429<TItem> where TItem : struct, IEquatable<TItem>
{
	// Token: 0x06004F01 RID: 20225 RVA: 0x000370DC File Offset: 0x000352DC
	public GClass1431(int int_3, BeginMode beginMode_1, BufferUsageHint bufferUsageHint_1) : base(int_3, bufferUsageHint_1)
	{
		this.beginMode_0 = beginMode_1;
		GClass1466.smethod_0(int_3);
	}

	// Token: 0x06004F02 RID: 20226 RVA: 0x000370F3 File Offset: 0x000352F3
	public override void BindVertexBuffer(bool bool_1)
	{
		base.BindVertexBuffer(bool_1);
		if (bool_1)
		{
			GClass1466.smethod_0(this.gparam_0.Length);
		}
	}

	// Token: 0x06004F03 RID: 20227 RVA: 0x0003502A File Offset: 0x0003322A
	public override void UnbindVertexBuffer()
	{
		base.UnbindVertexBuffer();
	}

	// Token: 0x06004F04 RID: 20228 RVA: 0x0003710C File Offset: 0x0003530C
	protected override BeginMode GetBeginMode8401_10799()
	{
		return this.beginMode_0;
	}

	// Token: 0x04003AFA RID: 15098
	private BeginMode beginMode_0;
}
