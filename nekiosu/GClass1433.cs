using System;

// Token: 0x02000AE7 RID: 2791
public sealed class GClass1433
{
	// Token: 0x06004DD1 RID: 19921 RVA: 0x000363A9 File Offset: 0x000345A9
	internal GClass1433()
	{
		this.int_0 = 640;
		this.int_1 = 480;
		this.int_2 = 768;
	}

	// Token: 0x06004DD2 RID: 19922 RVA: 0x000363D2 File Offset: 0x000345D2
	internal int method_0()
	{
		return (int)Math.Ceiling((double)((float)this.int_0 / this.method_2()));
	}

	// Token: 0x06004DD3 RID: 19923 RVA: 0x000363E9 File Offset: 0x000345E9
	internal int method_1()
	{
		return (int)Math.Ceiling((double)((float)this.int_1 / this.method_2()));
	}

	// Token: 0x06004DD4 RID: 19924 RVA: 0x00036400 File Offset: 0x00034600
	internal float method_2()
	{
		return (float)this.int_1 / 480f;
	}

	// Token: 0x06004DD5 RID: 19925 RVA: 0x0003640F File Offset: 0x0003460F
	internal int method_3()
	{
		return Math.Max(0, (int)(((float)this.int_0 - (float)this.int_1 * 4f / 3f) / 2f));
	}

	// Token: 0x06004DD6 RID: 19926 RVA: 0x00036439 File Offset: 0x00034639
	internal float method_4()
	{
		return (float)this.method_3() / this.method_2();
	}

	// Token: 0x06004DD7 RID: 19927 RVA: 0x00036449 File Offset: 0x00034649
	internal float method_5()
	{
		return (float)this.method_0() / 640f;
	}

	// Token: 0x06004DD8 RID: 19928 RVA: 0x00036458 File Offset: 0x00034658
	internal bool method_6()
	{
		return this.method_3() > 0;
	}

	// Token: 0x06004DD9 RID: 19929 RVA: 0x00036463 File Offset: 0x00034663
	internal float method_7()
	{
		return 1f / this.method_2();
	}

	// Token: 0x06004DDA RID: 19930 RVA: 0x00036471 File Offset: 0x00034671
	internal float method_8()
	{
		return (float)this.int_1 / (float)this.int_2;
	}

	// Token: 0x06004DDB RID: 19931 RVA: 0x00036482 File Offset: 0x00034682
	internal GStruct84 method_9(GStruct84 gstruct84_0)
	{
		return gstruct84_0 * this.method_2() + new GStruct84((float)this.method_3(), 0f);
	}

	// Token: 0x04003A0D RID: 14861
	internal int int_0;

	// Token: 0x04003A0E RID: 14862
	internal int int_1;

	// Token: 0x04003A0F RID: 14863
	internal int int_2;
}
