using System;

// Token: 0x020001B3 RID: 435
[GAttribute17(0)]
[GAttribute13]
[GAttribute18(1)]
public struct GStruct33
{
	// Token: 0x170000C4 RID: 196
	public char this[int int_0]
	{
		get
		{
			return this.charArray2[int_0];
		}
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x0000F460 File Offset: 0x0000D660
	public GStruct33(char[] char_0, int int_0, int int_1)
	{
		this.charArray2 = char_0;
		this.number3 = int_0;
		this.number4 = int_1;
	}

	// Token: 0x06000E01 RID: 3585 RVA: 0x0000F477 File Offset: 0x0000D677
	public char[] GetCharArray9358_11931()
	{
		return this.charArray2;
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x0000F47F File Offset: 0x0000D67F
	public int GetNumber9359_11932()
	{
		return this.number3;
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x0000F487 File Offset: 0x0000D687
	public int GetNumber9360_11933()
	{
		return this.number4;
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x0000F48F File Offset: 0x0000D68F
	public override string ToString()
	{
		return new string(this.charArray2, this.number3, this.number4);
	}

	// Token: 0x040006D7 RID: 1751
	private readonly char[] charArray2;

	// Token: 0x040006D8 RID: 1752
	private readonly int number3;

	// Token: 0x040006D9 RID: 1753
	private readonly int number4;
}
