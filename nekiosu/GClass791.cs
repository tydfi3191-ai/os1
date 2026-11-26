using System;

// Token: 0x020005BF RID: 1471
public class GClass791 : GClass789
{
	// Token: 0x06002D9C RID: 11676 RVA: 0x0011DA0C File Offset: 0x0011BC0C
	public GClass791(GClass1055 gclass1055_2, GClass1055 gclass1055_3, GDelegate79 gdelegate79_1, GEnum137 genum137_1, string string_2, int int_1) : base((gclass1055_2.int_1 - gclass1055_3.int_0) / 2 + gclass1055_3.int_0, genum137_1, string_2, int_1, gdelegate79_1)
	{
		this.gclass1055_0 = gclass1055_2;
		this.gclass1055_1 = gclass1055_3;
		this.list_0.Add(gclass1055_2);
		this.list_0.Add(gclass1055_3);
	}

	// Token: 0x04002177 RID: 8567
	public readonly GClass1055 gclass1055_0;

	// Token: 0x04002178 RID: 8568
	public readonly GClass1055 gclass1055_1;
}
