using System;

// Token: 0x02000818 RID: 2072
[Attribute2]
public class GClass1106 : GClass1105
{
	// Token: 0x06003C45 RID: 15429 RVA: 0x0002B3B7 File Offset: 0x000295B7
	public GClass1106(GClass1056 gclass1056_1) : base(gclass1056_1)
	{
	}

	// Token: 0x06003C46 RID: 15430 RVA: 0x0002B3C0 File Offset: 0x000295C0
	public virtual GStruct84 GetPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x06003C47 RID: 15431 RVA: 0x0002B3C8 File Offset: 0x000295C8
	public virtual void SetPosition(GStruct84 gstruct84_1)
	{
		this.gstruct84_0 = gstruct84_1;
	}

	// Token: 0x04002C7A RID: 11386
	private GStruct84 gstruct84_0;
}
