using System;

// Token: 0x020004E2 RID: 1250
[Attribute2]
public class GClass534 : GClass533
{
	// Token: 0x06002654 RID: 9812 RVA: 0x0001E076 File Offset: 0x0001C276
	internal GClass534(GClass1186 gclass1186_1, GClass1095 gclass1095_1) : base(gclass1186_1, gclass1095_1)
	{
	}

	// Token: 0x06002655 RID: 9813 RVA: 0x0001E080 File Offset: 0x0001C280
	protected float method_6()
	{
		return 9f * this.GetMeterScale();
	}

	// Token: 0x06002656 RID: 9814 RVA: 0x000DBD90 File Offset: 0x000D9F90
	internal override void BuildLayout()
	{
		float num = (float)(GClass1187.gclass1433_0.method_0() / 3) * this.GetMeterScale();
		int num2 = (int)(num / (this.method_6() + 1f));
		float num3 = (num - (float)num2 * this.method_6() - (float)(num2 - 1)) * 1f / (float)(num2 - 1);
		if (GClass1187.bool_6)
		{
			num3 *= 3f;
		}
		int num4 = (int)Math.Round((double)base.method_3("count", 0f));
		if (num4 > 0)
		{
			num2 = num4;
			num3 = base.method_3("spacing", 2f) * 0.625f * this.GetMeterScale() - 1f;
			num = (float)num2 * this.method_6() + (float)(num2 - 1) * (1f + num3);
		}
		GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.BottomLeft, (GEnum263)1, new GStruct84(((float)GClass1187.gclass1433_0.method_0() - num) / 2f, 480f), 0.8f, true, GStruct88.Black, null);
		gclass.float_3 = 0.6f;
		gclass.gstruct84_2 = new GStruct84(num, this.method_6() + 1f) * 1.6f;
		this.gclass1405_0.method_11(gclass);
		bool flag = base.method_2("shape", "square") == "circle";
		this.gclass1360_0 = new GClass1360[num2];
		this.int_1 = 0;
		float num5 = ((float)GClass1187.gclass1433_0.method_0() - num) / 2f;
		for (int i = 0; i < num2; i++)
		{
			GClass1360 gclass2 = new GClass1360(flag ? Class51.Circle(64) : GClass1187.gclass1380_0, (GEnum196)6, GEnum275.BottomLeft, (GEnum263)1, new GStruct84(num5, 480f), 0.9f, true, GStruct88.Black, null);
			gclass2.gstruct84_2 = new GStruct84(this.method_6(), this.method_6()) * 1.6f / (flag ? 64f : 1f);
			this.gclass1405_0.method_11(gclass2);
			this.gclass1360_0[i] = gclass2;
			num5 += this.method_6() + 1f + num3;
		}
	}

	// Token: 0x06002657 RID: 9815 RVA: 0x000DBFAC File Offset: 0x000DA1AC
	internal void method_7()
	{
		GClass1360[] array = this.gclass1360_0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].float_3 -= 0.08f;
		}
	}

	// Token: 0x06002658 RID: 9816 RVA: 0x000DBFE4 File Offset: 0x000DA1E4
	internal override void OnJudged(GEnum162 genum162_0)
	{
		this.int_0 = GClass1519.int_4 + 4000;
		base.method_5();
		GStruct88 gstruct88_;
		if (genum162_0 < (GEnum162)0)
		{
			gstruct88_ = new GStruct88(byte.MaxValue, 9, 9);
		}
		else
		{
			GEnum162 genum = genum162_0 & (GEnum162)(-12648449);
			if (genum <= (GEnum162)32768)
			{
				if (genum <= (GEnum162)514)
				{
					if (genum == (GEnum162)16 || genum - (GEnum162)256 <= 1)
					{
						gstruct88_ = this.gstruct88_2;
						goto IL_157;
					}
					if (genum - (GEnum162)512 > 2)
					{
						return;
					}
				}
				else if (genum <= (GEnum162)1028)
				{
					if (genum - (GEnum162)1024 > 2 && genum != (GEnum162)1028)
					{
						return;
					}
					goto IL_D9;
				}
				else if (genum != (GEnum162)2048)
				{
					if (genum != (GEnum162)32768)
					{
						return;
					}
					goto IL_D9;
				}
				gstruct88_ = this.gstruct88_1;
				goto IL_157;
			}
			if (genum <= (GEnum162)16777216)
			{
				if (genum != (GEnum162)1048576 && genum != (GEnum162)2097152)
				{
					if (genum != (GEnum162)16777216)
					{
						return;
					}
					gstruct88_ = new GStruct88(109, 120, 135);
					goto IL_157;
				}
			}
			else if (genum <= (GEnum162)67108864)
			{
				if (genum == (GEnum162)33554432)
				{
					gstruct88_ = new GStruct88(31, 104, 198);
					goto IL_157;
				}
				if (genum != (GEnum162)67108864)
				{
					return;
				}
				gstruct88_ = new GStruct88(121, 208, 32);
				goto IL_157;
			}
			else
			{
				if (genum == (GEnum162)134217728)
				{
					gstruct88_ = new GStruct88(byte.MaxValue, 209, 55);
					goto IL_157;
				}
				if (genum != (GEnum162)268435456)
				{
					return;
				}
				gstruct88_ = new GStruct88(byte.MaxValue, 133, 0);
				goto IL_157;
			}
			IL_D9:
			gstruct88_ = this.gstruct88_0;
		}
		IL_157:
		if (this.int_1 >= this.gclass1360_0.Length)
		{
			this.int_1 = 0;
		}
		this.method_7();
		this.gclass1360_0[this.int_1].gstruct88_0 = gstruct88_;
		this.gclass1360_0[this.int_1].float_3 = 1f;
		this.int_1++;
	}

	// Token: 0x04001B3E RID: 6974
	protected GClass1360[] gclass1360_0;

	// Token: 0x04001B3F RID: 6975
	protected int int_1;
}
