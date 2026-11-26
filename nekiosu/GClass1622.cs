using System;
using System.Runtime.InteropServices;

// Token: 0x02000C7D RID: 3197
[ComVisible(false)]
public sealed class GClass1622
{
	// Token: 0x06005541 RID: 21825 RVA: 0x0003A97B File Offset: 0x00038B7B
	public override string ToString()
	{
		return this.string_1;
	}

	// Token: 0x06005542 RID: 21826 RVA: 0x0003A983 File Offset: 0x00038B83
	public bool method_0()
	{
		return (this.genum282_0 & (GEnum282)2) > (GEnum282)0;
	}

	// Token: 0x06005543 RID: 21827 RVA: 0x0003A990 File Offset: 0x00038B90
	public bool method_1()
	{
		return (this.genum282_0 & (GEnum282)1) > (GEnum282)0;
	}

	// Token: 0x06005544 RID: 21828 RVA: 0x0003A99D File Offset: 0x00038B9D
	public bool method_2()
	{
		return (this.genum282_0 & (GEnum282)4) > (GEnum282)0;
	}

	// Token: 0x0400435D RID: 17245
	internal GStruct184 gstruct184_0;

	// Token: 0x0400435E RID: 17246
	public string string_0 = string.Empty;

	// Token: 0x0400435F RID: 17247
	public GEnum282 genum282_0;

	// Token: 0x04004360 RID: 17248
	public string string_1 = string.Empty;
}
