using System;
using System.Collections.Generic;

// Token: 0x02000782 RID: 1922
public sealed class GClass1060 : GClass1058
{
	// Token: 0x06003864 RID: 14436 RVA: 0x00176658 File Offset: 0x00174858
	internal GClass1060(GClass1095 gclass1095_1, GStruct84 gstruct84_6, int int_25, GEnum223 genum223_1, int int_26, double double_7, List<GStruct84> list_14, List<GEnum223> list_15, GEnum159 genum159_1, bool[] bool_20) : base(gclass1095_1, gstruct84_6, int_25, false, genum223_1, GEnum167.Bezier, int_26, double_7, list_14, list_15, 0)
	{
		this.gclass1086_0 = (this.gclass1095_0.gclass1083_0 as GClass1086);
		this.list_13 = new List<GClass1069>();
		this.int_1 = base.method_24();
		this.genum159_0 = genum159_1;
		this.int_23 = base.GetDuration() / int_26;
		this.gclass1095_0.gclass1005_0.method_48(gstruct84_6, false);
		this.bool_19 = bool_20;
		for (int i = 0; i < bool_20.Length; i++)
		{
			if (bool_20[i])
			{
				this.int_24++;
			}
		}
	}

	// Token: 0x06003865 RID: 14437 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void GenerateSliderEvents()
	{
	}

	// Token: 0x06003866 RID: 14438 RVA: 0x00176700 File Offset: 0x00174900
	internal void method_45()
	{
		int int_ = this.gclass1095_0.gclass1005_0.method_48(this.gstruct84_0, false);
		int int_2 = this.int_2;
		if ((this.genum159_0 & (GEnum159)8192) <= (GEnum159)0)
		{
			if (this.gclass1095_0.gclass1005_0.list_0.Count != 1)
			{
				if (int_2 > 1)
				{
					if (this.int_23 <= 90)
					{
						this.method_52(1, this.int_0, this.int_1 - this.int_0);
						return;
					}
					if (this.int_23 <= 120)
					{
						this.genum159_0 |= (GEnum159)2;
						this.method_54(this.int_0, this.int_23, int_2);
						return;
					}
					if (this.int_23 <= 160)
					{
						this.method_53(this.int_0, this.int_23, int_2);
						return;
					}
					if (this.int_23 <= 200 && this.gclass1095_0.gclass1051_0.method_27() > 3.0)
					{
						this.method_55(this.int_0, this.int_23, int_2);
						return;
					}
					int num = this.int_1 - this.int_0;
					if (num >= 4000)
					{
						this.method_46(this.int_0, num, 1f, 1f, 0.77f);
						return;
					}
					if (this.int_23 > 400 && num < 4000 && int_2 < this.gclass1095_0.gclass1005_0.list_0.Count - 1 - this.gclass1095_0.gclass1005_0.method_42())
					{
						this.method_51(int_2, this.int_0, this.int_23);
						return;
					}
					this.method_56(this.int_0, this.int_23, int_2);
					return;
				}
				else
				{
					if (this.int_23 <= 110)
					{
						if (this.int_24 < this.gclass1095_0.gclass1005_0.list_0.Count)
						{
							this.genum159_0 |= (GEnum159)2;
						}
						else
						{
							this.genum159_0 &= (GEnum159)(-3);
						}
						this.method_54(this.int_0, this.int_23, (this.int_23 >= 80) ? 1 : 0);
						return;
					}
					if (this.gclass1095_0.gclass1051_0.method_27() > 6.5)
					{
						if ((this.genum159_0 & (GEnum159)8) > (GEnum159)0)
						{
							this.method_46(this.int_0, this.int_1 - this.int_0, 1f, 0.7f, 0.22f);
							return;
						}
						this.method_46(this.int_0, this.int_1 - this.int_0, 0.97f, 0.64f, 0.15f);
						return;
					}
					else if (this.gclass1095_0.gclass1051_0.method_27() > 4.0)
					{
						if ((this.genum159_0 & (GEnum159)8) > (GEnum159)0)
						{
							this.method_46(this.int_0, this.int_1 - this.int_0, 1f, 0.92f, 0.57f);
							return;
						}
						this.method_46(this.int_0, this.int_1 - this.int_0, 1f, 0.82f, 0.44f);
						return;
					}
					else if (this.gclass1095_0.gclass1051_0.method_27() > 2.5)
					{
						if ((this.genum159_0 & (GEnum159)8) > (GEnum159)0)
						{
							this.method_46(this.int_0, this.int_1 - this.int_0, 1f, 1f, 0.7f);
							return;
						}
						this.method_46(this.int_0, this.int_1 - this.int_0, 1f, 0.92f, 0.63f);
						return;
					}
					else
					{
						if ((this.genum159_0 & (GEnum159)8) > (GEnum159)0)
						{
							this.method_46(this.int_0, this.int_1 - this.int_0, 1f, 1f, 0.83f);
							return;
						}
						this.method_46(this.int_0, this.int_1 - this.int_0, 1f, 1f, 0.73f);
						return;
					}
				}
			}
		}
		this.method_50(int_, this.int_0, this.int_1, 1, 0);
	}

	// Token: 0x06003867 RID: 14439 RVA: 0x00176AEC File Offset: 0x00174CEC
	private void method_46(int int_25, int int_26, float float_1, float float_2, float float_3)
	{
		switch (this.gclass1095_0.gclass1005_0.list_0.Count)
		{
		case 2:
			float_1 = 1f;
			float_2 = 1f;
			float_3 = 1f;
			break;
		case 3:
			float_1 = 1f;
			float_2 = 1f;
			float_3 = Math.Max(float_3, 0.9f);
			break;
		case 4:
			float_1 = 1f;
			float_2 = Math.Max(float_2, 0.96f);
			float_3 = Math.Max(float_3, 0.7f);
			break;
		case 5:
			float_1 = Math.Max(float_1, 0.97f);
			float_2 = Math.Max(float_2, 0.9f);
			float_3 = Math.Max(float_3, 0.66f);
			break;
		}
		if ((this.genum159_0 & (GEnum159)8) == (GEnum159)0 && (this.genum223_0.smethod_1(GEnum223.Finish | GEnum223.Clap) || this.method_47(int_25).smethod_1(GEnum223.Finish | GEnum223.Clap)))
		{
			float_3 = 0f;
		}
		this.method_52(this.gclass1086_0.method_0(float_3, float_2, float_1, 1f, 1f), int_25, int_26);
	}

	// Token: 0x06003868 RID: 14440 RVA: 0x00176C04 File Offset: 0x00174E04
	private GEnum223 method_47(int int_25)
	{
		if (this.bool_14)
		{
			return this.genum223_0;
		}
		int num = (this.int_23 != 0) ? ((int_25 - this.int_0) / this.int_23) : 0;
		if (num < this.list_10.Count)
		{
			return this.list_10[num];
		}
		return this.list_10[this.list_10.Count - 1];
	}

	// Token: 0x06003869 RID: 14441 RVA: 0x00176C70 File Offset: 0x00174E70
	private GEnum225 method_48(int int_25)
	{
		if (this.bool_14 || (this.genum159_0 & (GEnum159)8192) > (GEnum159)0)
		{
			return this.genum225_0;
		}
		int num = (this.int_23 != 0) ? ((int_25 - this.int_0) / this.int_23) : 0;
		if (num >= this.list_11.Count)
		{
			return this.list_11[this.list_11.Count - 1];
		}
		return this.list_11[num];
	}

	// Token: 0x0600386A RID: 14442 RVA: 0x00176CEC File Offset: 0x00174EEC
	private GEnum225 method_49(int int_25)
	{
		if (this.bool_14 || (this.genum159_0 & (GEnum159)8192) > (GEnum159)0)
		{
			return this.genum225_1;
		}
		int num = (this.int_23 != 0) ? ((int_25 - this.int_0) / this.int_23) : 0;
		if (num >= this.list_12.Count)
		{
			return this.list_12[this.list_12.Count - 1];
		}
		return this.list_12[num];
	}

	// Token: 0x0600386B RID: 14443 RVA: 0x00176D68 File Offset: 0x00174F68
	private void method_50(int int_25, int int_26, int int_27, int int_28, int int_29)
	{
		if (int_29 == 0)
		{
			int_29 = int_28;
		}
		int int_30 = this.int_12;
		if ((this.genum159_0 & (GEnum159)8192) == (GEnum159)0)
		{
			if (this.int_12 != 0)
			{
				int_30 = Math.Min(this.int_12, this.int_12 * 4 / 3 / int_29);
			}
			else
			{
				GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)this.int_0);
				if (gclass != null)
				{
					int_30 = Math.Min(gclass.int_0, gclass.int_0 * 4 / 3 / int_29);
				}
			}
		}
		if (int_26 == int_27)
		{
			GClass1069 gclass2 = new GClass1069(this.gclass1095_0, int_25, int_26, this.method_47(int_26));
			gclass2.genum225_0 = this.method_48(int_26);
			gclass2.genum225_1 = this.method_49(int_26);
			gclass2.genum224_0 = this.genum224_0;
			gclass2.int_12 = int_30;
			gclass2.int_18 = int_28;
			this.list_13.Add(gclass2);
			return;
		}
		GClass1070 gclass3 = new GClass1070(this.gclass1095_0, int_25, int_26, int_27, this.genum223_0);
		gclass3.genum223_2 = this.method_47(int_26);
		gclass3.genum223_1 = this.method_47(int_27);
		gclass3.genum225_0 = this.method_48(int_26);
		gclass3.genum225_1 = this.method_49(int_26);
		gclass3.genum225_2 = this.method_48(int_27);
		gclass3.genum225_3 = this.method_49(int_27);
		gclass3.genum225_4 = this.genum225_0;
		gclass3.genum225_5 = this.genum225_1;
		gclass3.genum224_0 = this.genum224_0;
		gclass3.int_12 = int_30;
		gclass3.int_18 = int_28;
		this.list_13.Add(gclass3);
	}

	// Token: 0x0600386C RID: 14444 RVA: 0x00176EE8 File Offset: 0x001750E8
	private void method_51(int int_25, int int_26, int int_27)
	{
		int num = int_26;
		int int_28 = int_26 + int_27 * int_25;
		int i = Math.Min(int_25, this.gclass1095_0.gclass1005_0.list_0.Count);
		bool[] array = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
		int num2 = this.gclass1095_0.gclass1005_0.method_48(this.gstruct84_0, true);
		if ((this.genum159_0 & (GEnum159)2) > (GEnum159)0 && this.int_24 < this.gclass1095_0.gclass1005_0.list_0.Count)
		{
			while (this.bool_19[num2])
			{
				num2 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			}
		}
		while (i > 0)
		{
			while (array[num2])
			{
				num2 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			}
			this.method_50(num2, num, int_28, int_25, 0);
			array[num2] = true;
			num += int_27;
			i--;
		}
	}

	// Token: 0x0600386D RID: 14445 RVA: 0x0017701C File Offset: 0x0017521C
	private void method_52(int int_25, int int_26, int int_27)
	{
		int num = this.gclass1095_0.gclass1005_0.list_0.Count - this.gclass1095_0.gclass1005_0.method_42() - this.int_24;
		if (num >= int_25)
		{
			bool[] array = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
			int num2 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			for (int i = 0; i < int_25; i++)
			{
				while (array[num2] || this.bool_19[num2])
				{
					num2 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
				}
				this.method_50(num2, int_26, int_26 + int_27, int_25, 0);
				array[num2] = true;
			}
			return;
		}
		int num3 = int_25;
		bool[] array2 = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
		int num4 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
		for (int j = 0; j < num; j++)
		{
			while (array2[num4] || this.bool_19[num4])
			{
				num4 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			}
			this.method_50(num4, int_26, int_26 + int_27, int_25, 0);
			array2[num4] = true;
			num3--;
		}
		for (int k = 0; k < num3; k++)
		{
			while (array2[num4])
			{
				num4 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			}
			this.method_50(num4, int_26, int_26 + int_27, int_25, 0);
			array2[num4] = true;
		}
	}

	// Token: 0x0600386E RID: 14446 RVA: 0x00177244 File Offset: 0x00175444
	private void method_53(int int_25, int int_26, int int_27)
	{
		int num = this.gclass1095_0.gclass1005_0.method_48(this.gstruct84_0, true);
		bool flag = this.gclass1086_0.gclass1543_0.method_2() > 0.5;
		while (int_27 >= 0)
		{
			int_27--;
			this.method_50(num, int_25, int_25, 1, 0);
			int_25 += int_26;
			if (flag)
			{
				if (num >= this.gclass1095_0.gclass1005_0.list_0.Count - 1)
				{
					flag = false;
					num--;
				}
				else
				{
					num++;
				}
			}
			else if (num <= this.gclass1095_0.gclass1005_0.method_42())
			{
				flag = true;
				num++;
			}
			else
			{
				num--;
			}
		}
	}

	// Token: 0x0600386F RID: 14447 RVA: 0x001772EC File Offset: 0x001754EC
	private void method_54(int int_25, int int_26, int int_27)
	{
		int num = this.gclass1095_0.gclass1005_0.method_48(this.gstruct84_0, true);
		if ((this.genum159_0 & (GEnum159)2) > (GEnum159)0 && this.int_24 < this.gclass1095_0.gclass1005_0.list_0.Count)
		{
			while (this.bool_19[num])
			{
				num = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			}
		}
		int num2 = num;
		while (int_27 >= 0)
		{
			this.method_50(num, int_25, int_25, 1, 0);
			while (num == num2)
			{
				num = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			}
			num2 = num;
			int_25 += int_26;
			int_27--;
		}
	}

	// Token: 0x06003870 RID: 14448 RVA: 0x001773D8 File Offset: 0x001755D8
	private void method_55(int int_25, int int_26, int int_27)
	{
		bool flag = this.gclass1095_0.gclass1005_0.list_0.Count >= 4 && this.gclass1095_0.gclass1005_0.list_0.Count <= 8;
		int num = this.gclass1086_0.gclass1543_0.Next(1, this.gclass1095_0.gclass1005_0.list_0.Count - ((flag > false) ? 1 : 0));
		int num2 = this.gclass1095_0.gclass1005_0.method_48(this.gstruct84_0, true);
		while (int_27 >= 0)
		{
			this.method_50(num2, int_25, int_25, 2, 0);
			num2 += num;
			if (num2 >= this.gclass1095_0.gclass1005_0.list_0.Count - this.gclass1095_0.gclass1005_0.method_42())
			{
				num2 = num2 - this.gclass1095_0.gclass1005_0.list_0.Count - this.gclass1095_0.gclass1005_0.method_42() + ((flag > false) ? 1 : 0);
			}
			num2 += this.gclass1095_0.gclass1005_0.method_42();
			if (this.gclass1095_0.gclass1005_0.list_0.Count > 2)
			{
				this.method_50(num2, int_25, int_25, 2, 0);
			}
			num2 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			int_25 += int_26;
			int_27--;
		}
	}

	// Token: 0x06003871 RID: 14449 RVA: 0x00177548 File Offset: 0x00175748
	private void method_56(int int_25, int int_26, int int_27)
	{
		int num = this.gclass1095_0.gclass1005_0.method_48(this.gstruct84_0, true);
		if ((this.genum159_0 & (GEnum159)2) > (GEnum159)0 && this.int_24 < this.gclass1095_0.gclass1005_0.list_0.Count)
		{
			while (this.bool_19[num])
			{
				num = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
			}
		}
		this.method_50(num, int_25, this.int_1, 1, 0);
		bool[] array = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
		int num2 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
		int num3 = (this.gclass1095_0.gclass1051_0.method_27() > 6.5) ? this.gclass1086_0.method_0(0.37f, 1f, 1f, 1f, 1f) : ((this.gclass1095_0.gclass1051_0.method_27() > 4.0) ? this.gclass1086_0.method_0((this.gclass1095_0.gclass1005_0.list_0.Count < 6) ? 0.88f : 0.55f, 1f, 1f, 1f, 1f) : ((this.gclass1095_0.gclass1051_0.method_27() > 2.5) ? this.gclass1086_0.method_0((this.gclass1095_0.gclass1005_0.list_0.Count < 6) ? 1f : 0.76f, 1f, 1f, 1f, 1f) : 0));
		num3 = Math.Min(num3, this.gclass1095_0.gclass1005_0.list_0.Count - 1);
		bool flag = this.method_47(int_25) <= GEnum223.Normal;
		while (int_27 >= 0)
		{
			if (!flag || int_25 != this.int_0)
			{
				for (int i = 0; i < num3; i++)
				{
					while (array[num2] || num2 == num)
					{
						num2 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
					}
					int int_28 = num3 + 1;
					int int_29 = num3 + ((int_27 == this.int_2 || int_27 == 0) ? 1 : 0);
					this.method_50(num2, int_25, int_25, int_28, int_29);
					array[num2] = true;
				}
			}
			int_25 += int_26;
			array = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
			int_27--;
		}
	}

	// Token: 0x040029B3 RID: 10675
	internal List<GClass1069> list_13;

	// Token: 0x040029B4 RID: 10676
	private GEnum159 genum159_0;

	// Token: 0x040029B5 RID: 10677
	private int int_23;

	// Token: 0x040029B6 RID: 10678
	private bool[] bool_19;

	// Token: 0x040029B7 RID: 10679
	private int int_24;

	// Token: 0x040029B8 RID: 10680
	private GClass1086 gclass1086_0;
}
