using System;
using System.Collections.Generic;

// Token: 0x02000584 RID: 1412
public sealed class GClass787 : IComparer<GClass787>, IComparable<GClass787>
{
	// Token: 0x06002BB4 RID: 11188 RVA: 0x00021433 File Offset: 0x0001F633
	internal GClass787()
	{
	}

	// Token: 0x06002BB5 RID: 11189 RVA: 0x00021460 File Offset: 0x0001F660
	public int Compare(GClass787 x, GClass787 y)
	{
		return y.CompareTo(x);
	}

	// Token: 0x06002BB6 RID: 11190 RVA: 0x0010CD58 File Offset: 0x0010AF58
	public int CompareTo(GClass787 other)
	{
		if (other.int_0 < this.int_0)
		{
			return 1;
		}
		if (other.int_0 > this.int_0)
		{
			return -1;
		}
		if (other.double_0 < this.double_0)
		{
			return 1;
		}
		if (other.double_0 > this.double_0)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x06002BB7 RID: 11191 RVA: 0x0010CDA8 File Offset: 0x0010AFA8
	public GClass787 Clone()
	{
		return new GClass787
		{
			double_3 = this.double_3,
			double_2 = this.double_2,
			bool_0 = this.bool_0,
			double_0 = this.double_0,
			int_0 = this.int_0,
			double_1 = this.double_1
		};
	}

	// Token: 0x04001FFF RID: 8191
	internal int int_0;

	// Token: 0x04002000 RID: 8192
	internal double double_0;

	// Token: 0x04002001 RID: 8193
	internal double double_1;

	// Token: 0x04002002 RID: 8194
	internal double double_2 = -1.0;

	// Token: 0x04002003 RID: 8195
	internal bool bool_0 = true;

	// Token: 0x04002004 RID: 8196
	internal double double_3 = 1.0;
}
