using System;
using System.Collections.Generic;

// Token: 0x020005CA RID: 1482
public sealed class GClass579 : GClass562
{
	// Token: 0x06002DC6 RID: 11718 RVA: 0x0011E99C File Offset: 0x0011CB9C
	internal GClass579(GClass1186 gclass1186_1, GClass572 gclass572_1) : base(gclass1186_1)
	{
		this.gclass572_0 = gclass572_1;
		this.gclass1538_0 = new GClass1538(GClass1519.smethod_47("metronomehigh", false, true, (GEnum199)1));
		this.gclass1538_1 = new GClass1538(GClass1519.smethod_47("metronomelow", false, true, (GEnum199)1));
		this.gclass578_0 = new GClass578(gclass1186_1, gclass572_1, new GStruct84(200f, 0f));
	}

	// Token: 0x06002DC7 RID: 11719 RVA: 0x00022BEB File Offset: 0x00020DEB
	internal void method_0(bool bool_1)
	{
		this.gclass578_0.gclass1405_0.bool_6 = bool_1;
	}

	// Token: 0x06002DC8 RID: 11720 RVA: 0x00022BFE File Offset: 0x00020DFE
	internal void method_1(float float_0)
	{
		this.gclass578_0.gclass1405_0.float_0 = float_0;
	}

	// Token: 0x06002DC9 RID: 11721 RVA: 0x0011EA40 File Offset: 0x0011CC40
	public override void Draw()
	{
		this.gclass578_0.Draw();
		List<GClass1612> list = new List<GClass1612>();
		GStruct84 gstruct = new GStruct84(330f, 360f);
		float float_ = this.gclass572_0.gclass1095_0.float_0;
		GClass1539 gclass = GClass1519.smethod_72();
		float num = (gclass != null) ? gclass.method_4() : 1f;
		float num2 = (float)(100.0 * GClass1507.smethod_4().double_0 / (double)num);
		float num3 = (float)((int)(300f / num2));
		if (num3 == 0f)
		{
			num3 = 0.5f;
		}
		float num4 = num3 * num2;
		GStruct84 gstruct2 = new GStruct84(num4 * 0.5f, 0f);
		list.Add(new GClass1612(GClass1187.gclass1433_0.method_9(gstruct - gstruct2), GClass1187.gclass1433_0.method_9(gstruct + gstruct2)));
		GClass1187.gclass1383_0.method_3(list, float_ * GClass1187.gclass1433_0.method_8(), this.gstruct88_0, 0f, "Standard", true, false, 15);
		list.Clear();
		GStruct84 gstruct84_ = new GStruct84((float)this.gclass572_0.gclass1095_0.double_0 / num, 0f);
		GStruct84 gstruct3 = gstruct - gstruct2;
		while (gstruct3.X <= gstruct.X + gstruct2.X + 1f)
		{
			list.Add(new GClass1612(GClass1187.gclass1433_0.method_9(gstruct3), GClass1187.gclass1433_0.method_9(gstruct3)));
			gstruct3 += gstruct84_;
		}
		gstruct3 = gstruct - gstruct2;
		GClass1187.gclass1383_0.method_3(list, float_ * 0.2f * this.gclass572_0.gclass1095_0.float_2, GStruct88.White, 0f, "Standard", true, false, 15);
		list.Clear();
		double num5 = GClass1519.smethod_86((double)GClass1519.int_4);
		double num6 = ((double)GClass1519.int_4 - num5) / GClass1519.smethod_87((double)GClass1519.int_4, false);
		num6 *= (double)num2;
		for (num6 %= (double)(num4 * 2f); num6 < 0.0; num6 += (double)num4)
		{
		}
		if (num6 >= (double)num4)
		{
			num6 = (double)(num4 * 2f) - num6;
		}
		gstruct3 += new GStruct84((float)num6, 0f);
		list.Add(new GClass1612(GClass1187.gclass1433_0.method_9(gstruct3), GClass1187.gclass1433_0.method_9(gstruct3)));
		GClass1187.gclass1383_0.method_3(list, float_ * GClass1187.gclass1433_0.method_8(), this.gstruct88_1, 0f, "Standard", true, false, 15);
	}

	// Token: 0x06002DCA RID: 11722 RVA: 0x00022C11 File Offset: 0x00020E11
	internal void method_2()
	{
		this.gclass578_0.method_3();
	}

	// Token: 0x06002DCB RID: 11723 RVA: 0x0011ECD0 File Offset: 0x0011CED0
	public override void Update()
	{
		if (!GClass1519.smethod_74())
		{
			return;
		}
		double num = GClass1519.smethod_63() / GClass1519.smethod_75();
		int num2 = (int)GClass1519.smethod_83();
		this.int_1 = (int)Math.Floor(num);
		this.int_0 = (int)num % num2;
		this.int_2 = this.int_1 / num2;
		int num3 = (int)(2.0 * num);
		int num4 = (int)(3.0 * num);
		bool flag = (this.gclass572_0.method_87() % 3 == 0) ? (num4 > this.int_5) : (num3 > this.int_4);
		if (GClass1519.smethod_63() < 0.0)
		{
			this.int_0 += 3;
			this.int_2--;
		}
		if (this.bool_0 && GClass1519.genum277_0 == (GEnum277)1)
		{
			if (this.int_3 != this.int_1 - 1 && this.int_3 <= this.int_1)
			{
				if (flag && GClass1595.bool_0)
				{
					this.gclass1538_1.Play(true, true);
					this.gclass1538_1.method_1(0.8f);
				}
			}
			else if (this.int_6 == 0)
			{
				if (GClass1519.smethod_83() == (GEnum226)4)
				{
					switch (this.int_0)
					{
					case 0:
						this.gclass1538_0.Play(true, true);
						break;
					case 1:
					case 3:
						this.gclass1538_1.Play(true, true);
						this.gclass1538_1.method_1(0.8f);
						break;
					case 2:
						this.gclass1538_1.Play(true, true);
						this.gclass1538_1.method_1(0.6f);
						break;
					}
				}
				else if (this.int_0 == 0)
				{
					this.gclass1538_0.Play(true, true);
				}
				else
				{
					this.gclass1538_1.Play(true, true);
					this.gclass1538_1.method_1(0.8f);
				}
			}
			else
			{
				this.int_6--;
			}
		}
		this.int_3 = this.int_1;
		this.int_4 = num3;
		this.int_5 = num4;
	}

	// Token: 0x04002197 RID: 8599
	private GClass572 gclass572_0;

	// Token: 0x04002198 RID: 8600
	private readonly GClass1538 gclass1538_0;

	// Token: 0x04002199 RID: 8601
	private readonly GClass1538 gclass1538_1;

	// Token: 0x0400219A RID: 8602
	private GStruct88 gstruct88_0 = new GStruct88(250, 250, 250, 140);

	// Token: 0x0400219B RID: 8603
	private GStruct88 gstruct88_1 = new GStruct88(50, 50, 50, 140);

	// Token: 0x0400219C RID: 8604
	internal GClass578 gclass578_0;

	// Token: 0x0400219D RID: 8605
	internal int int_0;

	// Token: 0x0400219E RID: 8606
	internal int int_1;

	// Token: 0x0400219F RID: 8607
	internal int int_2;

	// Token: 0x040021A0 RID: 8608
	private int int_3;

	// Token: 0x040021A1 RID: 8609
	private int int_4;

	// Token: 0x040021A2 RID: 8610
	private int int_5;

	// Token: 0x040021A3 RID: 8611
	internal bool bool_0 = true;

	// Token: 0x040021A4 RID: 8612
	internal int int_6;
}
