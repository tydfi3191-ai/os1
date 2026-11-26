using System;
using System.Collections.Generic;

// Token: 0x02000783 RID: 1923
public sealed class GClass1065 : GClass1062
{
	// Token: 0x06003872 RID: 14450 RVA: 0x00177830 File Offset: 0x00175A30
	internal GClass1065(GClass1095 gclass1095_1, int int_16, int int_17, GEnum223 genum223_1, GEnum159 genum159_1, bool[] bool_9) : base(gclass1095_1, int_16, int_17, genum223_1)
	{
		this.bool_8 = bool_9;
		for (int i = 0; i < bool_9.Length; i++)
		{
			if (bool_9[i])
			{
				this.int_15++;
			}
		}
		this.genum159_0 = genum159_1;
		if (this.int_15 == this.gclass1095_0.gclass1005_0.list_0.Count)
		{
			this.genum159_0 &= (GEnum159)(-3);
		}
		this.list_3 = new List<GClass1069>();
	}

	// Token: 0x06003873 RID: 14451 RVA: 0x001778B4 File Offset: 0x00175AB4
	internal void method_8()
	{
		if ((this.genum159_0 & (GEnum159)8192) > (GEnum159)0)
		{
			this.method_9(0, this.int_0, this.int_1);
			return;
		}
		if (this.int_1 - this.int_0 < 100)
		{
			if (this.gclass1095_0.gclass1005_0.list_0.Count != 8)
			{
				this.method_9(this.method_10(0), this.int_0, this.int_0);
				return;
			}
			if (this.genum223_0.smethod_1(GEnum223.Finish) && this.int_1 - this.int_0 < 1000)
			{
				this.method_9(0, this.int_0, this.int_0);
				return;
			}
			this.method_9(this.method_10(this.gclass1095_0.gclass1005_0.method_42()), this.int_0, this.int_0);
			return;
		}
		else
		{
			if (this.gclass1095_0.gclass1005_0.list_0.Count != 8)
			{
				this.method_9(this.method_10(0), this.int_0, this.int_1);
				return;
			}
			if (this.genum223_0.smethod_1(GEnum223.Finish) && this.int_1 - this.int_0 < 1000)
			{
				this.method_9(0, this.int_0, this.int_1);
				return;
			}
			this.method_9(this.method_10(this.gclass1095_0.gclass1005_0.method_42()), this.int_0, this.int_1);
			return;
		}
	}

	// Token: 0x06003874 RID: 14452 RVA: 0x00177A1C File Offset: 0x00175C1C
	private void method_9(int int_16, int int_17, int int_18)
	{
		if (int_17 == int_18)
		{
			GClass1069 item = new GClass1069(this.gclass1095_0, int_16, int_17, this.genum223_0)
			{
				genum225_0 = this.genum225_0,
				genum225_1 = this.genum225_1,
				genum224_0 = this.genum224_0,
				int_12 = this.int_12,
				int_18 = 1
			};
			this.list_3.Add(item);
			return;
		}
		GClass1070 item2 = new GClass1070(this.gclass1095_0, int_16, int_17, int_18, GEnum223.Normal)
		{
			genum223_2 = GEnum223.Normal,
			genum223_1 = this.genum223_0,
			genum225_0 = this.genum225_0,
			genum225_1 = this.genum225_1,
			genum225_2 = this.genum225_0,
			genum225_3 = this.genum225_1,
			genum224_0 = this.genum224_0,
			int_12 = this.int_12,
			int_18 = 1
		};
		this.list_3.Add(item2);
	}

	// Token: 0x06003875 RID: 14453 RVA: 0x00177B04 File Offset: 0x00175D04
	private int method_10(int int_16)
	{
		GClass1086 gclass = this.gclass1095_0.gclass1083_0 as GClass1086;
		int num = gclass.gclass1543_0.Next(int_16, this.gclass1095_0.gclass1005_0.list_0.Count);
		if ((this.genum159_0 & (GEnum159)2) > (GEnum159)0)
		{
			while (this.bool_8[num])
			{
				num = gclass.gclass1543_0.Next(int_16, this.gclass1095_0.gclass1005_0.list_0.Count);
			}
		}
		return num;
	}

	// Token: 0x06003876 RID: 14454 RVA: 0x0001502D File Offset: 0x0001322D
	public override int GetComboNumber()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003877 RID: 14455 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetComboNumber(int int_16)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003878 RID: 14456 RVA: 0x0001502D File Offset: 0x0001322D
	public override GStruct84 GetEndPosition()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003879 RID: 14457 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetEndPosition(GStruct84 gstruct84_2)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600387A RID: 14458 RVA: 0x0001502D File Offset: 0x0001322D
	internal override bool IsActive()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600387B RID: 14459 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600387C RID: 14460 RVA: 0x0001502D File Offset: 0x0001322D
	internal override GEnum162 GetOrCalculateJudgement()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600387D RID: 14461 RVA: 0x0001502D File Offset: 0x0001322D
	internal override GClass1056 Clone()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600387E RID: 14462 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnSelected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600387F RID: 14463 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnDeselected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003880 RID: 14464 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetStartTime(int int_16)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003881 RID: 14465 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetPosition(GStruct84 gstruct84_2, bool bool_9 = false)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003882 RID: 14466 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_2)
	{
		return (GEnum162)0;
	}

	// Token: 0x06003883 RID: 14467 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_16)
	{
		throw new NotImplementedException();
	}

	// Token: 0x040029B9 RID: 10681
	internal List<GClass1069> list_3;

	// Token: 0x040029BA RID: 10682
	private bool[] bool_8;

	// Token: 0x040029BB RID: 10683
	private int int_15;

	// Token: 0x040029BC RID: 10684
	private GEnum159 genum159_0;
}
