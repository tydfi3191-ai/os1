using System;
using System.Collections.Generic;

// Token: 0x020007CC RID: 1996
public sealed class GClass1087 : GClass1083
{
	// Token: 0x06003A12 RID: 14866 RVA: 0x0002A04C File Offset: 0x0002824C
	public GClass1087(GClass1095 gclass1095_1) : base(gclass1095_1)
	{
		this.gclass1543_0.method_0(1337);
	}

	// Token: 0x06003A13 RID: 14867 RVA: 0x0002A075 File Offset: 0x00028275
	internal override void ResetState()
	{
		this.float_0 = 0f;
		this.int_0 = 0;
		this.int_1 = 0;
		this.gclass1543_0.method_0(1337);
	}

	// Token: 0x06003A14 RID: 14868 RVA: 0x00182738 File Offset: 0x00180938
	internal override GClass1067 CreateCircle(GStruct84 gstruct84_0, int int_2, bool bool_0, GEnum223 genum223_0, int int_3, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_4, string string_2)
	{
		this.method_0(ref gstruct84_0, int_2);
		GClass1100 gclass = this.gclass1095_0 as GClass1100;
		if (gclass != null)
		{
			gclass.method_58(gstruct84_0.X);
		}
		GClass1072 gclass2 = new GClass1072(this.gclass1095_0, gstruct84_0, int_2, bool_0, genum223_0, this.method_1());
		gclass2.genum225_0 = genum225_0;
		gclass2.genum225_1 = genum225_1;
		gclass2.genum224_0 = genum224_0;
		gclass2.int_12 = int_4;
		if (gclass != null)
		{
			gclass.method_60();
		}
		gclass2.genum165_0 |= GEnum165.NewCombo;
		gclass2.method_5(string_2);
		return gclass2;
	}

	// Token: 0x06003A15 RID: 14869 RVA: 0x001827C0 File Offset: 0x001809C0
	private void method_0(ref GStruct84 gstruct84_0, int int_2)
	{
		if ((this.gclass1095_0.gclass615_0 & GEnum148.HardRock) <= GEnum148.None)
		{
			return;
		}
		if (this.float_0 == 0f)
		{
			this.float_0 = gstruct84_0.X;
			this.int_0 = int_2;
			return;
		}
		float num = this.float_0 - gstruct84_0.X;
		int num2 = int_2 - this.int_0;
		if (num2 > 1000)
		{
			this.float_0 = gstruct84_0.X;
			this.int_0 = int_2;
			return;
		}
		if (num != 0f)
		{
			if (Math.Abs(num) < (float)(num2 / 3))
			{
				if (num > 0f)
				{
					if (gstruct84_0.X - num > 0f)
					{
						gstruct84_0.X -= num;
					}
				}
				else if (gstruct84_0.X - num < 512f)
				{
					gstruct84_0.X -= num;
				}
			}
			this.float_0 = gstruct84_0.X;
			this.int_0 = int_2;
			return;
		}
		bool flag = this.gclass1543_0.method_4();
		float num3 = (float)Math.Min(20, this.gclass1543_0.Next(0, num2 / 4));
		if (flag)
		{
			if (gstruct84_0.X + num3 <= 512f)
			{
				gstruct84_0.X += num3;
				return;
			}
			gstruct84_0.X -= num3;
			return;
		}
		else
		{
			if (gstruct84_0.X - num3 >= 0f)
			{
				gstruct84_0.X -= num3;
				return;
			}
			gstruct84_0.X += num3;
			return;
		}
	}

	// Token: 0x06003A16 RID: 14870 RVA: 0x0002A0A0 File Offset: 0x000282A0
	private string method_1()
	{
		string result = GClass1087.string_0[this.int_1];
		this.int_1 = (this.int_1 + 1) % GClass1087.string_0.Length;
		return result;
	}

	// Token: 0x06003A17 RID: 14871 RVA: 0x0002A0C4 File Offset: 0x000282C4
	internal string method_2()
	{
		return GClass1087.string_1[this.gclass1543_0.Next(0, GClass1087.string_1.Length)];
	}

	// Token: 0x06003A18 RID: 14872 RVA: 0x00182910 File Offset: 0x00180B10
	internal override GClass1057 CreateSlider(GStruct84 gstruct84_0, int int_2, bool bool_0, GEnum223 genum223_0, GEnum167 genum167_0, int int_3, double double_0, List<GStruct84> list_0, List<GEnum223> list_1, int int_4, GEnum225 genum225_0, GEnum225 genum225_1, List<GEnum225> list_2, List<GEnum225> list_3, GEnum224 genum224_0, int int_5, string string_2)
	{
		GClass1061 gclass = new GClass1061(this.gclass1095_0, gstruct84_0, int_2, bool_0, genum223_0, genum167_0, int_3, double_0, list_0, list_1, this.method_1())
		{
			genum225_0 = genum225_0,
			genum225_1 = genum225_1,
			list_11 = list_2,
			list_12 = list_3,
			genum224_0 = genum224_0,
			int_12 = int_5
		};
		gclass.method_5(string_2);
		this.float_0 = list_0[list_0.Count - 1].X;
		this.int_0 = gclass.int_1;
		return gclass;
	}

	// Token: 0x06003A19 RID: 14873 RVA: 0x0002A0DF File Offset: 0x000282DF
	internal override GClass1062 CreateSpinner(int int_2, int int_3, GEnum223 genum223_0, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_4, string string_2)
	{
		GClass1100 gclass = this.gclass1095_0 as GClass1100;
		if (gclass != null)
		{
			gclass.method_60();
		}
		return new GClass1066(this.gclass1095_0, int_2, int_3, genum223_0);
	}

	// Token: 0x06003A1A RID: 14874 RVA: 0x0000798A File Offset: 0x00005B8A
	internal override GClass1067 CreateHold(GStruct84 gstruct84_0, int int_2, int int_3, bool bool_0, GEnum223 genum223_0, int int_4, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_5, string string_2)
	{
		return null;
	}

	// Token: 0x04002ADE RID: 10974
	private float float_0;

	// Token: 0x04002ADF RID: 10975
	private int int_0;

	// Token: 0x04002AE0 RID: 10976
	private int int_1;

	// Token: 0x04002AE1 RID: 10977
	private static readonly string[] string_0 = new string[]
	{
		"pear",
		"grapes",
		"apple",
		"orange"
	};

	// Token: 0x04002AE2 RID: 10978
	private static readonly string[] string_1 = new string[]
	{
		"bananas"
	};

	// Token: 0x04002AE3 RID: 10979
	internal GClass1543 gclass1543_0 = new GClass1543(1337);
}
