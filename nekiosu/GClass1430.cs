using System;
using OpenTK.Graphics.ES20;

// Token: 0x02000AAD RID: 2733
public sealed class GClass1430<TItem> : GClass1429<TItem> where TItem : struct, IEquatable<TItem>
{
	// Token: 0x06004BD1 RID: 19409 RVA: 0x00034FFD File Offset: 0x000331FD
	public GClass1430(int int_3, BufferUsageHint bufferUsageHint_1) : base(int_3 * 4, bufferUsageHint_1)
	{
		GClass1389.smethod_0(int_3);
	}

	// Token: 0x06004BD2 RID: 19410 RVA: 0x0003500F File Offset: 0x0003320F
	public override void BindVertexBuffer(bool bool_1)
	{
		base.BindVertexBuffer(bool_1);
		if (bool_1)
		{
			GClass1389.smethod_0(this.gparam_0.Length / 4);
		}
	}

	// Token: 0x06004BD3 RID: 19411 RVA: 0x0003502A File Offset: 0x0003322A
	public override void UnbindVertexBuffer()
	{
		base.UnbindVertexBuffer();
	}

	// Token: 0x06004BD4 RID: 19412 RVA: 0x00035032 File Offset: 0x00033232
	protected override int GetIndexCount(int int_3)
	{
		return 3 * int_3 / 2;
	}

	// Token: 0x06004BD5 RID: 19413 RVA: 0x00035032 File Offset: 0x00033232
	protected override int GetIndexOffset(int int_3)
	{
		return 3 * int_3 / 2;
	}

	// Token: 0x06004BD6 RID: 19414 RVA: 0x0000835D File Offset: 0x0000655D
	protected override BeginMode GetBeginMode8401_10799()
	{
		return 4;
	}
}
