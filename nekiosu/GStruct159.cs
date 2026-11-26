using System;

// Token: 0x02000C06 RID: 3078
public struct GStruct159
{
	// Token: 0x060053CD RID: 21453 RVA: 0x00039E4F File Offset: 0x0003804F
	internal GStruct159(int int_0, int int_1, int int_2, int int_3)
	{
		this = new GStruct159((short)int_0, (short)int_1, (short)int_2, (short)int_3);
	}

	// Token: 0x060053CE RID: 21454 RVA: 0x00039E60 File Offset: 0x00038060
	internal GStruct159(short short_4, short short_5, short short_6, short short_7)
	{
		this.short_0 = short_5;
		this.short_1 = short_4;
		this.short_2 = short_5 + short_7;
		this.short_3 = short_4 + short_6;
	}

	// Token: 0x060053CF RID: 21455 RVA: 0x00039E85 File Offset: 0x00038085
	internal short method_0()
	{
		return this.short_1;
	}

	// Token: 0x060053D0 RID: 21456 RVA: 0x00039E8D File Offset: 0x0003808D
	internal short method_1()
	{
		return this.short_0;
	}

	// Token: 0x060053D1 RID: 21457 RVA: 0x00039E95 File Offset: 0x00038095
	internal short method_2()
	{
		return this.short_3 - this.short_1;
	}

	// Token: 0x060053D2 RID: 21458 RVA: 0x00039EA5 File Offset: 0x000380A5
	internal short method_3()
	{
		return this.short_2 - this.short_0;
	}

	// Token: 0x060053D3 RID: 21459 RVA: 0x0020FA80 File Offset: 0x0020DC80
	public override string ToString()
	{
		return string.Format("Rect: [{0}, {1}, {2}, {3}]", new object[]
		{
			this.method_0(),
			this.method_1(),
			this.method_2(),
			this.method_3()
		});
	}

	// Token: 0x04003F92 RID: 16274
	private short short_0;

	// Token: 0x04003F93 RID: 16275
	private short short_1;

	// Token: 0x04003F94 RID: 16276
	private short short_2;

	// Token: 0x04003F95 RID: 16277
	private short short_3;
}
