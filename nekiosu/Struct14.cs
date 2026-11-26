using System;

// Token: 0x0200083A RID: 2106
internal struct Struct14 : IEquatable<Struct14>
{
	// Token: 0x06003D29 RID: 15657 RVA: 0x0002BD4C File Offset: 0x00029F4C
	public Struct14(int int_2, int int_3)
	{
		this.int_0 = Math.Min(int_2, int_3);
		this.int_1 = Math.Max(int_2, int_3);
	}

	// Token: 0x06003D2A RID: 15658 RVA: 0x0002BD68 File Offset: 0x00029F68
	public bool Equals(Struct14 other)
	{
		return this.int_0 == other.int_0 && this.int_1 == other.int_1;
	}

	// Token: 0x06003D2B RID: 15659 RVA: 0x00194C74 File Offset: 0x00192E74
	public override bool Equals(object obj)
	{
		if (obj is Struct14)
		{
			Struct14 other = (Struct14)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06003D2C RID: 15660 RVA: 0x0002BD88 File Offset: 0x00029F88
	public override int GetHashCode()
	{
		return this.int_0 * 397 ^ this.int_1;
	}

	// Token: 0x04002D12 RID: 11538
	public readonly int int_0;

	// Token: 0x04002D13 RID: 11539
	public readonly int int_1;
}
