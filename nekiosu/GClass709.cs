using System;

// Token: 0x020004EB RID: 1259
[Attribute2]
public sealed class GClass709 : IComparable<GClass709>
{
	// Token: 0x06002688 RID: 9864 RVA: 0x0001E26C File Offset: 0x0001C46C
	internal GClass709(int int_1, GEnum126 genum126_1, string string_2, string string_3)
	{
		this.int_0 = int_1;
		this.genum126_0 = genum126_1;
		this.string_0 = string_2;
		this.string_1 = string_3;
	}

	// Token: 0x06002689 RID: 9865 RVA: 0x0001E291 File Offset: 0x0001C491
	internal int method_0()
	{
		return 4000 + Math.Min(5000, this.string_1.Length * 60);
	}

	// Token: 0x0600268A RID: 9866 RVA: 0x0001E2B1 File Offset: 0x0001C4B1
	public int CompareTo(GClass709 other)
	{
		return this.int_0.CompareTo(other.int_0);
	}

	// Token: 0x04001B8C RID: 7052
	internal int int_0;

	// Token: 0x04001B8D RID: 7053
	internal GEnum126 genum126_0;

	// Token: 0x04001B8E RID: 7054
	internal string string_0;

	// Token: 0x04001B8F RID: 7055
	internal string string_1;
}
