using System;
using System.Runtime.InteropServices;

// Token: 0x02000B92 RID: 2962
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass1518
{
	// Token: 0x06005129 RID: 20777 RVA: 0x000384FC File Offset: 0x000366FC
	public GClass1518()
	{
		this.float_0 = 44100f;
		this.float_1 = 2f;
		this.float_2 = 200f;
		this.genum0_0 = (GEnum0)(-1);
	}

	// Token: 0x0600512A RID: 20778 RVA: 0x00207588 File Offset: 0x00205788
	public GClass1518(float float_3, float float_4, float float_5)
	{
		this.float_0 = 44100f;
		this.float_1 = 2f;
		this.float_2 = 200f;
		this.genum0_0 = (GEnum0)(-1);
		this.float_0 = float_3;
		this.float_1 = float_4;
		this.float_2 = float_5;
	}

	// Token: 0x0600512B RID: 20779 RVA: 0x002075D8 File Offset: 0x002057D8
	public GClass1518(float float_3, float float_4, float float_5, GEnum0 genum0_1)
	{
		this.float_0 = 44100f;
		this.float_1 = 2f;
		this.float_2 = 200f;
		this.genum0_0 = (GEnum0)(-1);
		this.float_0 = float_3;
		this.float_1 = float_4;
		this.float_2 = float_5;
		this.genum0_0 = genum0_1;
	}

	// Token: 0x04003DC4 RID: 15812
	public float float_0;

	// Token: 0x04003DC5 RID: 15813
	public float float_1;

	// Token: 0x04003DC6 RID: 15814
	public float float_2;

	// Token: 0x04003DC7 RID: 15815
	public GEnum0 genum0_0;
}
