using System;

// Token: 0x0200083B RID: 2107
internal struct Struct15
{
	// Token: 0x06003D2D RID: 15661 RVA: 0x0002BD9D File Offset: 0x00029F9D
	public Struct15(int int_1)
	{
		this.int_0 = int_1;
		this.nullable_0 = null;
	}

	// Token: 0x06003D2E RID: 15662 RVA: 0x0002BDB2 File Offset: 0x00029FB2
	public Struct15(Struct14 struct14_0)
	{
		this.int_0 = struct14_0.int_0;
		this.nullable_0 = new Struct14?(struct14_0);
	}

	// Token: 0x06003D2F RID: 15663 RVA: 0x0002BDCC File Offset: 0x00029FCC
	public bool method_0(int int_1)
	{
		return this.nullable_0 == null && this.int_0 == int_1;
	}

	// Token: 0x06003D30 RID: 15664 RVA: 0x00194C9C File Offset: 0x00192E9C
	public bool method_1(Struct14 struct14_0)
	{
		return this.nullable_0 != null && this.nullable_0.Value.Equals(struct14_0);
	}

	// Token: 0x04002D14 RID: 11540
	public readonly int int_0;

	// Token: 0x04002D15 RID: 11541
	public readonly Struct14? nullable_0;
}
