using System;

// Token: 0x02000C1D RID: 3101
public class GClass1585
{
	// Token: 0x0600542A RID: 21546 RVA: 0x00039F76 File Offset: 0x00038176
	public GClass1585(string string_1)
	{
		this.string_0 = string_1;
	}

	// Token: 0x0600542B RID: 21547 RVA: 0x00039F85 File Offset: 0x00038185
	public static implicit operator GClass1585(string string_1)
	{
		return new GClass1585(string_1);
	}

	// Token: 0x0600542C RID: 21548 RVA: 0x00039F8D File Offset: 0x0003818D
	public override string ToString()
	{
		return this.string_0;
	}

	// Token: 0x04004043 RID: 16451
	private readonly string string_0;
}
