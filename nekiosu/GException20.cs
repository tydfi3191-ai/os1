using System;

// Token: 0x020007F4 RID: 2036
[Attribute2]
public sealed class GException20 : Exception
{
	// Token: 0x06003AEA RID: 15082 RVA: 0x0002A911 File Offset: 0x00028B11
	public GException20(int int_1, Exception exception_1)
	{
		this.int_0 = int_1;
		this.exception_0 = exception_1;
	}

	// Token: 0x04002BB0 RID: 11184
	internal readonly int int_0;

	// Token: 0x04002BB1 RID: 11185
	internal readonly Exception exception_0;
}
