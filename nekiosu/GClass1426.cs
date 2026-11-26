using System;
using System.Collections.Generic;

// Token: 0x02000AE2 RID: 2786
public abstract class GClass1426<TItem> where TItem : struct, IEquatable<TItem>
{
	// Token: 0x06004DA6 RID: 19878 RVA: 0x000361D5 File Offset: 0x000343D5
	public GClass1426(int int_7, int int_8)
	{
		if (GClass1486.gclass1491_157)
		{
			int_8 = 1;
		}
		this.int_5 = int_7;
		this.int_6 = int_8;
	}

	// Token: 0x06004DA7 RID: 19879 RVA: 0x00036213 File Offset: 0x00034413
	public int method_0()
	{
		return this.int_5;
	}

	// Token: 0x06004DA8 RID: 19880 RVA: 0x0003621B File Offset: 0x0003441B
	private GClass1429<TItem> method_1()
	{
		return this.list_0[this.int_2];
	}

	// Token: 0x06004DA9 RID: 19881 RVA: 0x001F4620 File Offset: 0x001F2820
	~GClass1426()
	{
		this.method_3(false);
	}

	// Token: 0x06004DAA RID: 19882 RVA: 0x0003622E File Offset: 0x0003442E
	public void method_2()
	{
		GC.SuppressFinalize(this);
		this.method_3(true);
	}

	// Token: 0x06004DAB RID: 19883 RVA: 0x001F4650 File Offset: 0x001F2850
	protected void method_3(bool bool_0)
	{
		if (!bool_0)
		{
			return;
		}
		foreach (GClass1429<TItem> gclass in this.list_0)
		{
			gclass.Dispose();
		}
	}

	// Token: 0x06004DAC RID: 19884 RVA: 0x0003623D File Offset: 0x0003443D
	public void Reset()
	{
		this.int_0 = -1;
		this.int_2 = 0;
		this.int_3 = 0;
		this.int_4 = 0;
	}

	// Token: 0x06004DAD RID: 19885
	protected abstract GClass1429<TItem> CreateBuffer();

	// Token: 0x06004DAE RID: 19886 RVA: 0x001F46A8 File Offset: 0x001F28A8
	public void method_4(TItem gparam_0)
	{
		while (this.int_2 >= this.list_0.Count)
		{
			this.list_0.Add(this.CreateBuffer());
		}
		GClass1429<TItem> gclass = this.method_1();
		if (!gclass.gparam_0[this.int_3].Equals(gparam_0))
		{
			if (this.int_0 == -1)
			{
				this.int_0 = this.int_3;
			}
			this.int_1 = this.int_3 + 1;
		}
		gclass.gparam_0[this.int_3] = gparam_0;
		this.int_3++;
		if (this.int_3 >= gclass.gparam_0.Length)
		{
			this.method_5();
			this.int_3 = 0;
			this.int_4 = 0;
		}
	}

	// Token: 0x06004DAF RID: 19887 RVA: 0x001F476C File Offset: 0x001F296C
	public void method_5()
	{
		if (this.int_3 != this.int_4)
		{
			GClass1429<TItem> gclass = this.method_1();
			if (this.int_0 >= 0)
			{
				gclass.method_6(this.int_0, this.int_1);
			}
			gclass.method_4(this.int_4, this.int_3);
			this.int_2 = (this.int_2 + 1) % this.int_6;
			this.int_3 = 0;
			this.int_4 = this.int_3;
			this.int_0 = -1;
		}
	}

	// Token: 0x040039E8 RID: 14824
	internal List<GClass1429<TItem>> list_0 = new List<GClass1429<TItem>>();

	// Token: 0x040039E9 RID: 14825
	private int int_0 = -1;

	// Token: 0x040039EA RID: 14826
	private int int_1 = -1;

	// Token: 0x040039EB RID: 14827
	private int int_2;

	// Token: 0x040039EC RID: 14828
	private int int_3;

	// Token: 0x040039ED RID: 14829
	private int int_4;

	// Token: 0x040039EE RID: 14830
	private int int_5;

	// Token: 0x040039EF RID: 14831
	private int int_6;
}
