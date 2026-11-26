using System;

// Token: 0x0200081A RID: 2074
[Attribute2]
public class GClass1105
{
	// Token: 0x06003C6A RID: 15466 RVA: 0x0002B53D File Offset: 0x0002973D
	public GClass1105(GClass1056 gclass1056_1)
	{
		this.gclass1056_0 = gclass1056_1;
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x0002B54C File Offset: 0x0002974C
	public virtual double GetTime()
	{
		return this.double_0;
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x0002B554 File Offset: 0x00029754
	public virtual void SetTime(double double_1)
	{
		this.double_0 = double_1;
	}

	// Token: 0x04002C8E RID: 11406
	private double double_0;

	// Token: 0x04002C8F RID: 11407
	internal GClass1056 gclass1056_0;
}
