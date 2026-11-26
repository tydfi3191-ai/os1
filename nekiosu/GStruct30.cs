using System;

// Token: 0x02000131 RID: 305
[GAttribute18(2)]
[GAttribute17(0)]
public struct GStruct30
{
	// Token: 0x06000ABF RID: 2751 RVA: 0x0000D0B3 File Offset: 0x0000B2B3
	public GStruct30(GInterface18<char> ginterface18_0, int int_0)
	{
		this = new GStruct30(GClass202.Method9987(ginterface18_0, int_0));
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x0000D0C2 File Offset: 0x0000B2C2
	[GAttribute18(1)]
	private GStruct30(char[] char_0)
	{
		this.charArray2 = char_0;
		this.number3 = 0;
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x0000D0D2 File Offset: 0x0000B2D2
	public int GetNumber3143_4041()
	{
		return this.number3;
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x0000D0DA File Offset: 0x0000B2DA
	public void SetNumber3143_4042(int int_0)
	{
		this.number3 = int_0;
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x0000D0E3 File Offset: 0x0000B2E3
	public bool Method4043()
	{
		return this.charArray2 == null;
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x0005B050 File Offset: 0x00059250
	public void Method4044(GInterface18<char> ginterface18_0, char char_0)
	{
		if (this.number3 == this.charArray2.Length)
		{
			this.Method4047(ginterface18_0, 1);
		}
		char[] array = this.charArray2;
		int num = this.number3;
		this.number3 = num + 1;
		array[num] = char_0;
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x0005B090 File Offset: 0x00059290
	[GAttribute18(1)]
	public void Method4044([GAttribute17(2)] GInterface18<char> ginterface18_0, char[] char_0, int int_0, int int_1)
	{
		if (this.number3 + int_1 >= this.charArray2.Length)
		{
			this.Method4047(ginterface18_0, int_1);
		}
		Array.Copy(char_0, int_0, this.charArray2, this.number3, int_1);
		this.number3 += int_1;
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x0000D0EE File Offset: 0x0000B2EE
	public void Method4046(GInterface18<char> ginterface18_0)
	{
		if (this.charArray2 != null)
		{
			GClass202.Method9988(ginterface18_0, this.charArray2);
			this.charArray2 = null;
		}
		this.number3 = 0;
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x0005B0E0 File Offset: 0x000592E0
	private void Method4047(GInterface18<char> ginterface18_0, int int_0)
	{
		char[] destinationArray = GClass202.Method9987(ginterface18_0, (this.number3 + int_0) * 2);
		if (this.charArray2 != null)
		{
			Array.Copy(this.charArray2, destinationArray, this.number3);
			GClass202.Method9988(ginterface18_0, this.charArray2);
		}
		this.charArray2 = destinationArray;
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0000D112 File Offset: 0x0000B312
	[GAttribute18(1)]
	public override string ToString()
	{
		return this.Method4048(0, this.number3);
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0000D121 File Offset: 0x0000B321
	[GAttribute18(1)]
	public string Method4048(int int_0, int int_1)
	{
		return new string(this.charArray2, int_0, int_1);
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x0000D130 File Offset: 0x0000B330
	public char[] GetCharArray3142_4049()
	{
		return this.charArray2;
	}

	// Token: 0x0400054E RID: 1358
	private char[] charArray2;

	// Token: 0x0400054F RID: 1359
	private int number3;
}
