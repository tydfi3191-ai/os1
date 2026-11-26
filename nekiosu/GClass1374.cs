using System;

// Token: 0x02000B1E RID: 2846
public sealed class GClass1374 : GClass1360
{
	// Token: 0x06004EF2 RID: 20210 RVA: 0x001FA4F8 File Offset: 0x001F86F8
	internal GClass1374(string string_1, GEnum199 genum199_0, GEnum263 genum263_1, int int_11 = 0) : base(null, (GEnum196)4, GEnum275.Centre, genum263_1, GStruct84.Zero, 0.1f, true, GStruct88.White, null)
	{
		this.gclass1432_0 = new GClass1432(string_1, genum199_0, genum263_1);
		this.method_49(((genum263_1 == (GEnum263)0) ? GClass1187.int_2 : 0) + int_11);
		this.int_8 = this.method_48() + this.gclass1432_0.int_1;
		this.int_7 = (this.int_3 = this.gclass1432_0.method_5());
		this.int_6 = (this.int_2 = this.gclass1432_0.method_6());
		this.gstruct84_5 = new GStruct84((float)(this.gclass1432_0.method_5() / 2), (float)(this.gclass1432_0.method_6() / 2));
	}

	// Token: 0x06004EF3 RID: 20211 RVA: 0x0003700A File Offset: 0x0003520A
	internal GClass1374(string string_1, int int_11) : this(string_1, (GEnum199)4, (GEnum263)1, int_11)
	{
	}

	// Token: 0x06004EF4 RID: 20212 RVA: 0x00037016 File Offset: 0x00035216
	internal int method_48()
	{
		return this.int_10;
	}

	// Token: 0x06004EF5 RID: 20213 RVA: 0x0003701E File Offset: 0x0003521E
	internal void method_49(int int_11)
	{
		this.int_10 = int_11;
		this.gclass1432_0.int_6 = int_11;
	}

	// Token: 0x06004EF6 RID: 20214 RVA: 0x00037033 File Offset: 0x00035233
	private int method_50()
	{
		return ((this.genum263_0 == (GEnum263)0) ? GClass1187.int_2 : GClass1519.int_5) - this.method_48();
	}

	// Token: 0x06004EF7 RID: 20215 RVA: 0x00037050 File Offset: 0x00035250
	internal GEnum274 method_51()
	{
		if (this.gclass1432_0 == null)
		{
			return (GEnum274)2;
		}
		if (this.method_50() - this.int_9 > 1000)
		{
			return (GEnum274)0;
		}
		return this.gclass1432_0.method_0();
	}

	// Token: 0x06004EF8 RID: 20216 RVA: 0x0003707D File Offset: 0x0003527D
	internal override GClass1380 GetTexture()
	{
		return this.gclass1432_0.method_4();
	}

	// Token: 0x06004EF9 RID: 20217 RVA: 0x001FA5B8 File Offset: 0x001F87B8
	private void method_52()
	{
		if (this.bool_17)
		{
			int num = this.method_48() + this.method_50();
			if (num >= this.int_8 && this.method_51() == (GEnum274)0)
			{
				this.method_49(num);
				this.int_8 = this.method_48() + this.gclass1432_0.int_1;
				this.method_55(true);
			}
		}
	}

	// Token: 0x06004EFA RID: 20218 RVA: 0x0003708A File Offset: 0x0003528A
	internal void method_53()
	{
		this.method_52();
		this.gclass1432_0.method_8();
		this.int_9 = this.method_50();
	}

	// Token: 0x06004EFB RID: 20219 RVA: 0x000370AA File Offset: 0x000352AA
	internal void method_54(bool bool_18)
	{
		this.method_52();
		this.method_55(bool_18);
	}

	// Token: 0x06004EFC RID: 20220 RVA: 0x001FA614 File Offset: 0x001F8814
	private void method_55(bool bool_18)
	{
		int num = this.method_50();
		if (num < 0)
		{
			num = 0;
		}
		this.gclass1432_0.method_9(num, bool_18);
	}

	// Token: 0x06004EFD RID: 20221 RVA: 0x000370B9 File Offset: 0x000352B9
	internal override void ReleaseResources(bool bool_18)
	{
		if (this.gclass1432_0 != null)
		{
			this.gclass1432_0.Dispose();
		}
		this.gclass1432_0 = null;
		base.ReleaseResources(bool_18);
	}

	// Token: 0x04003AEA RID: 15082
	internal int int_8;

	// Token: 0x04003AEB RID: 15083
	private int int_9;

	// Token: 0x04003AEC RID: 15084
	internal bool bool_17;

	// Token: 0x04003AED RID: 15085
	internal GClass1432 gclass1432_0;

	// Token: 0x04003AEE RID: 15086
	private int int_10;
}
