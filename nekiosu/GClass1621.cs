using System;
using System.Runtime.InteropServices;

// Token: 0x02000C79 RID: 3193
[ComVisible(false)]
public sealed class GClass1621
{
	// Token: 0x0600553F RID: 21823 RVA: 0x002162F8 File Offset: 0x002144F8
	public override string ToString()
	{
		return string.Format("{0}, {1}Hz, {2}, {3}bit", new object[]
		{
			GClass1625.smethod_0(this.genum110_0),
			this.int_1,
			GClass1625.smethod_1(this.int_0),
			(this.int_2 == 0) ? 16 : this.int_2
		});
	}

	// Token: 0x0400434A RID: 17226
	internal GStruct183 gstruct183_0;

	// Token: 0x0400434B RID: 17227
	public int int_0;

	// Token: 0x0400434C RID: 17228
	public GEnum110 genum110_0;

	// Token: 0x0400434D RID: 17229
	public string string_0 = string.Empty;

	// Token: 0x0400434E RID: 17230
	public GEnum286 genum286_0;

	// Token: 0x0400434F RID: 17231
	public int int_1;

	// Token: 0x04004350 RID: 17232
	public int int_2;

	// Token: 0x04004351 RID: 17233
	public int int_3;

	// Token: 0x04004352 RID: 17234
	public int int_4;
}
