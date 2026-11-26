using System;
using System.Runtime.InteropServices;

// Token: 0x02000C9B RID: 3227
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass1629
{
	// Token: 0x0600563A RID: 22074 RVA: 0x0003ABB6 File Offset: 0x00038DB6
	public GClass1629()
	{
		this.int_0 = 44100;
		this.float_0 = 1f;
		this.int_2 = 1;
		this.int_4 = 2;
		this.float_4 = 1f;
		this.genum298_0 = (GEnum298)1;
	}

	// Token: 0x0600563B RID: 22075 RVA: 0x00216C74 File Offset: 0x00214E74
	public GClass1629(int int_9, float float_5, float float_6, GEnum286 genum286_1, int int_10, int int_11, int int_12, int int_13, int int_14, GEnum278 genum278_1, float float_7, float float_8, int int_15, int int_16, float float_9, GEnum298 genum298_1, int int_17)
	{
		this.int_0 = 44100;
		this.float_0 = 1f;
		this.int_2 = 1;
		this.int_4 = 2;
		this.float_4 = 1f;
		this.genum298_0 = (GEnum298)1;
		this.int_0 = int_9;
		this.float_0 = float_5;
		this.float_1 = float_6;
		this.genum286_0 = genum286_1;
		this.int_1 = int_10;
		this.int_2 = int_11;
		this.int_3 = int_12;
		this.int_4 = int_13;
		this.int_5 = int_14;
		this.genum278_0 = genum278_1;
		this.float_2 = float_7;
		this.float_3 = float_8;
		this.int_6 = int_15;
		this.int_7 = int_16;
		this.float_4 = float_9;
		this.genum298_0 = genum298_1;
		this.int_8 = int_17;
	}

	// Token: 0x0600563C RID: 22076 RVA: 0x0003ABF4 File Offset: 0x00038DF4
	public override string ToString()
	{
		return string.Format("Frequency={0}, Volume={1}, Pan={2}", this.int_0, this.float_0, this.float_1);
	}

	// Token: 0x0400438F RID: 17295
	public int int_0;

	// Token: 0x04004390 RID: 17296
	public float float_0;

	// Token: 0x04004391 RID: 17297
	public float float_1;

	// Token: 0x04004392 RID: 17298
	public GEnum286 genum286_0;

	// Token: 0x04004393 RID: 17299
	public int int_1;

	// Token: 0x04004394 RID: 17300
	public int int_2;

	// Token: 0x04004395 RID: 17301
	public int int_3;

	// Token: 0x04004396 RID: 17302
	public int int_4;

	// Token: 0x04004397 RID: 17303
	public int int_5;

	// Token: 0x04004398 RID: 17304
	public GEnum278 genum278_0;

	// Token: 0x04004399 RID: 17305
	public float float_2;

	// Token: 0x0400439A RID: 17306
	public float float_3;

	// Token: 0x0400439B RID: 17307
	public int int_6;

	// Token: 0x0400439C RID: 17308
	public int int_7;

	// Token: 0x0400439D RID: 17309
	public float float_4;

	// Token: 0x0400439E RID: 17310
	public GEnum298 genum298_0;

	// Token: 0x0400439F RID: 17311
	public int int_8;
}
