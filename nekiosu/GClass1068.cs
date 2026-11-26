using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x0200077E RID: 1918
public sealed class GClass1068 : GClass1067
{
	// Token: 0x06003846 RID: 14406 RVA: 0x001759E4 File Offset: 0x00173BE4
	public GClass1068(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_17, GEnum223 genum223_1, GEnum159 genum159_1, bool[] bool_11) : base(gclass1095_1)
	{
		this.list_3 = new List<GClass1069>();
		this.genum159_0 = genum159_1;
		this.bool_9 = bool_11;
		this.gstruct84_0 = gstruct84_2;
		this.gstruct84_1 = gstruct84_2;
		this.int_0 = int_17;
		this.genum223_0 = genum223_1;
		for (int i = 0; i < bool_11.Length; i++)
		{
			if (bool_11[i])
			{
				this.int_15++;
				this.int_16 = i;
			}
		}
	}

	// Token: 0x06003847 RID: 14407 RVA: 0x00175A5C File Offset: 0x00173C5C
	internal void method_8()
	{
		this.gclass1086_0 = (this.gclass1095_0.gclass1083_0 as GClass1086);
		if ((this.genum159_0 & (GEnum159)4) == (GEnum159)0)
		{
			if (this.genum223_0.smethod_1(GEnum223.Finish) && this.gclass1095_0.gclass1005_0.list_0.Count != 8)
			{
				this.genum159_0 |= (GEnum159)256;
			}
			else if (this.genum223_0.smethod_1(GEnum223.Clap))
			{
				this.genum159_0 |= (GEnum159)128;
			}
		}
		if ((this.genum159_0 & (GEnum159)8192) <= (GEnum159)0)
		{
			if (this.gclass1095_0.gclass1005_0.list_0.Count != 1)
			{
				if ((this.genum159_0 & (GEnum159)512) > (GEnum159)0 && this.int_15 > 0)
				{
					for (int i = this.gclass1095_0.gclass1005_0.method_42(); i < this.bool_9.Length; i++)
					{
						if (this.bool_9[i])
						{
							this.method_13(this.gclass1095_0.gclass1005_0.list_0.Count - i - 1 + this.gclass1095_0.gclass1005_0.method_42());
						}
					}
					this.method_14();
					return;
				}
				if ((this.genum159_0 & (GEnum159)1024) > (GEnum159)0 && this.int_15 == 1 && (this.gclass1095_0.gclass1005_0.list_0.Count != 8 || this.int_16 != 0) && (this.gclass1095_0.gclass1005_0.list_0.Count % 2 == 0 || this.int_16 != this.gclass1095_0.gclass1005_0.list_0.Count / 2))
				{
					this.int_16 = this.gclass1095_0.gclass1005_0.list_0.Count - this.int_16 - 1 + this.gclass1095_0.gclass1005_0.method_42();
					this.method_13(this.int_16);
					this.method_14();
					return;
				}
				if ((this.genum159_0 & (GEnum159)1) > (GEnum159)0 && this.int_15 > 0)
				{
					for (int j = this.gclass1095_0.gclass1005_0.method_42(); j < this.bool_9.Length; j++)
					{
						if (this.bool_9[j])
						{
							this.method_13(j);
						}
					}
					this.method_14();
					return;
				}
				if ((this.genum159_0 & (GEnum159)6144) > (GEnum159)0 && this.int_15 == 1)
				{
					if ((this.genum159_0 & (GEnum159)2048) > (GEnum159)0)
					{
						this.int_16++;
						if (this.int_16 == this.gclass1095_0.gclass1005_0.list_0.Count)
						{
							this.int_16 = this.gclass1095_0.gclass1005_0.method_42();
						}
					}
					else
					{
						this.int_16--;
						if (this.int_16 == this.gclass1095_0.gclass1005_0.method_42() - 1)
						{
							this.int_16 = this.gclass1095_0.gclass1005_0.list_0.Count - 1;
						}
					}
					this.method_13(this.int_16);
					this.method_14();
					return;
				}
				if ((this.genum159_0 & (GEnum159)4) > (GEnum159)0)
				{
					this.method_11(1);
					this.method_14();
					return;
				}
				if ((this.genum159_0 & (GEnum159)256) > (GEnum159)0)
				{
					if (this.gclass1095_0.gclass1051_0.method_27() > 6.5)
					{
						this.method_10(0.88f, 0.88f, 0.62f);
					}
					else if (this.gclass1095_0.gclass1051_0.method_27() > 4.0)
					{
						this.method_10(0.88f, 1f, 0.83f);
					}
					else
					{
						this.method_10(0.88f, 1f, 1f);
					}
				}
				else if (this.gclass1095_0.gclass1051_0.method_27() > 6.5)
				{
					if ((this.genum159_0 & (GEnum159)8) > (GEnum159)0)
					{
						this.method_9(1f, 1f, 0.58f, 0.22f);
					}
					else
					{
						this.method_9(1f, 1f, 0.38f, 0f);
					}
				}
				else if (this.gclass1095_0.gclass1051_0.method_27() > 4.0)
				{
					if ((this.genum159_0 & (GEnum159)8) > (GEnum159)0)
					{
						this.method_9(1f, 1f, 0.92f, 0.65f);
					}
					else
					{
						this.method_9(1f, 1f, 0.85f, 0.48f);
					}
				}
				else if (this.gclass1095_0.gclass1051_0.method_27() > 2.0)
				{
					if ((this.genum159_0 & (GEnum159)8) > (GEnum159)0)
					{
						this.method_9(1f, 1f, 1f, 0.82f);
					}
					else
					{
						this.method_9(1f, 1f, 1f, 0.55f);
					}
				}
				else
				{
					this.method_9(1f, 1f, 1f, 1f);
				}
				if (this.gclass1095_0.gclass1005_0.method_42() > 0 && this.genum223_0.smethod_1(GEnum223.Finish | GEnum223.Clap))
				{
					this.method_13(0);
				}
				this.method_14();
				return;
			}
		}
		this.method_13(this.gclass1095_0.gclass1005_0.method_48(this.gstruct84_0, false));
		this.method_14();
	}

	// Token: 0x06003848 RID: 14408 RVA: 0x00175FA4 File Offset: 0x001741A4
	private void method_9(float float_0, float float_1, float float_2, float float_3)
	{
		switch (this.gclass1095_0.gclass1005_0.list_0.Count)
		{
		case 2:
			float_0 = 1f;
			float_1 = 1f;
			float_2 = 1f;
			float_3 = 1f;
			break;
		case 3:
			float_0 = 1f;
			float_1 = 1f;
			float_2 = 1f;
			float_3 = Math.Max(float_3, 0.9f);
			break;
		case 4:
			float_0 = 1f;
			float_1 = 1f;
			float_2 = Math.Max(float_2, 0.96f);
			float_3 = Math.Max(float_3, 0.77f);
			break;
		case 5:
			float_0 = 1f;
			float_1 = Math.Max(float_1, 0.97f);
			float_2 = Math.Max(float_2, 0.85f);
			break;
		}
		if (this.genum223_0.smethod_1(GEnum223.Clap))
		{
			float_3 = 0f;
		}
		int int_ = this.gclass1086_0.method_0(float_3, float_2, float_1, float_0, 1f);
		this.method_11(int_);
	}

	// Token: 0x06003849 RID: 14409 RVA: 0x001760A8 File Offset: 0x001742A8
	private void method_10(float float_0, float float_1, float float_2)
	{
		if ((this.genum159_0 & (GEnum159)2) > (GEnum159)0)
		{
			this.method_9(float_1, (float_2 + float_1) / 2f, float_2, float_2 / 2f);
			return;
		}
		switch (this.gclass1095_0.gclass1005_0.list_0.Count)
		{
		case 2:
			float_2 = 1f;
			float_1 = 1f;
			float_0 = 1f;
			break;
		case 3:
			float_2 = 1f;
			float_1 = 1f;
			float_0 = Math.Max(0.97f, float_0);
			break;
		case 4:
			float_2 = Math.Max(0.8f, float_2 * 2f);
			float_1 = 1f;
			float_0 = 1f;
			break;
		case 5:
			float_1 = 1f;
			float_0 = Math.Max(0.97f, float_0);
			break;
		case 6:
			float_2 = Math.Max(0.5f, float_2 * 2f);
			float_1 = Math.Max(0.85f, float_1 * 2f);
			float_0 = 1f;
			break;
		}
		double num = this.gclass1086_0.gclass1543_0.method_2();
		bool flag = false;
		if (num > (double)float_0)
		{
			flag = true;
		}
		num = this.gclass1086_0.gclass1543_0.method_2();
		if (num >= (double)float_1)
		{
			this.method_12(3);
			flag = false;
		}
		else if (num >= (double)float_2)
		{
			this.method_12(2);
		}
		else
		{
			this.method_12(1);
		}
		if (flag && this.gclass1095_0.gclass1005_0.list_0.Count % 2 != 0)
		{
			this.method_13(this.gclass1095_0.gclass1005_0.list_0.Count / 2);
		}
	}

	// Token: 0x0600384A RID: 14410 RVA: 0x00176238 File Offset: 0x00174438
	private void method_11(int int_17)
	{
		if ((this.genum159_0 & (GEnum159)2) > (GEnum159)0)
		{
			int num = this.gclass1095_0.gclass1005_0.list_0.Count - this.gclass1095_0.gclass1005_0.method_42();
			for (int i = 0; i < this.gclass1095_0.gclass1005_0.list_0.Count; i++)
			{
				num -= ((this.bool_9[i] > false) ? 1 : 0);
			}
			if (int_17 > num)
			{
				int_17 = num;
			}
		}
		int num2 = this.gclass1095_0.gclass1005_0.method_48(this.gstruct84_0, true);
		bool[] array = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
		while (int_17 > 0)
		{
			for (;;)
			{
				if (!array[num2])
				{
					if (!this.bool_9[num2])
					{
						break;
					}
					if ((this.genum159_0 & (GEnum159)2) <= (GEnum159)0)
					{
						break;
					}
				}
				if ((this.genum159_0 & (GEnum159)128) > (GEnum159)0)
				{
					num2++;
					if (num2 == this.gclass1095_0.gclass1005_0.list_0.Count)
					{
						num2 = this.gclass1095_0.gclass1005_0.method_42();
					}
				}
				else
				{
					num2 = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), this.gclass1095_0.gclass1005_0.list_0.Count);
				}
			}
			IL_139:
			this.method_13(num2);
			array[num2] = true;
			int_17--;
			continue;
			goto IL_139;
		}
	}

	// Token: 0x0600384B RID: 14411 RVA: 0x00176394 File Offset: 0x00174594
	private void method_12(int int_17)
	{
		bool[] array = new bool[this.gclass1095_0.gclass1005_0.list_0.Count];
		int int_18 = (this.gclass1095_0.gclass1005_0.list_0.Count % 2 == 0) ? (this.gclass1095_0.gclass1005_0.list_0.Count / 2) : ((this.gclass1095_0.gclass1005_0.list_0.Count - 1) / 2);
		int num = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), int_18);
		for (int i = 0; i < int_17; i++)
		{
			while (array[num])
			{
				num = this.gclass1086_0.gclass1543_0.Next(this.gclass1095_0.gclass1005_0.method_42(), int_18);
			}
			array[num] = true;
			array[this.gclass1095_0.gclass1005_0.list_0.Count - num - 1 + this.gclass1095_0.gclass1005_0.method_42()] = true;
			this.method_13(num);
			this.method_13(this.gclass1095_0.gclass1005_0.list_0.Count - num - 1 + this.gclass1095_0.gclass1005_0.method_42());
		}
	}

	// Token: 0x0600384C RID: 14412 RVA: 0x001764C8 File Offset: 0x001746C8
	private void method_13(int int_17)
	{
		GClass1069 gclass = new GClass1069(this.gclass1095_0, int_17, this.int_0, this.genum223_0);
		gclass.genum225_0 = this.genum225_0;
		gclass.genum225_1 = this.genum225_1;
		gclass.genum224_0 = this.genum224_0;
		this.list_3.Add(gclass);
	}

	// Token: 0x0600384D RID: 14413 RVA: 0x00176520 File Offset: 0x00174720
	private void method_14()
	{
		GClass1068.GClass1014 CS_0024_003C_003E8__locals9 = new GClass1068.GClass1014();
		CS_0024_003C_003E8__locals9.int_1 = this.list_3.Count;
		if (CS_0024_003C_003E8__locals9.int_1 == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.int_0 = this.int_12;
		if ((this.genum159_0 & (GEnum159)8192) == (GEnum159)0)
		{
			if (this.int_12 != 0)
			{
				CS_0024_003C_003E8__locals9.int_0 = Math.Min(this.int_12, this.int_12 * 4 / 3 / CS_0024_003C_003E8__locals9.int_1);
			}
			else
			{
				GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)this.int_0);
				if (gclass != null)
				{
					CS_0024_003C_003E8__locals9.int_0 = Math.Min(gclass.int_0, gclass.int_0 * 4 / 3 / CS_0024_003C_003E8__locals9.int_1);
				}
			}
		}
		this.list_3.ForEach(delegate(GClass1069 gclass1069_0)
		{
			gclass1069_0.int_12 = CS_0024_003C_003E8__locals9.int_0;
			gclass1069_0.int_18 = CS_0024_003C_003E8__locals9.int_1;
		});
	}

	// Token: 0x0600384E RID: 14414 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool IsActive()
	{
		return true;
	}

	// Token: 0x0600384F RID: 14415 RVA: 0x000090C4 File Offset: 0x000072C4
	public override int GetComboNumber()
	{
		return 0;
	}

	// Token: 0x06003850 RID: 14416 RVA: 0x00006E54 File Offset: 0x00005054
	public override void SetComboNumber(int int_17)
	{
	}

	// Token: 0x06003851 RID: 14417 RVA: 0x00029418 File Offset: 0x00027618
	[CompilerGenerated]
	public override bool IsNewCombo()
	{
		return this.bool_10;
	}

	// Token: 0x06003852 RID: 14418 RVA: 0x00029420 File Offset: 0x00027620
	[CompilerGenerated]
	public override void SetNewCombo(bool bool_11)
	{
		this.bool_10 = bool_11;
	}

	// Token: 0x06003853 RID: 14419 RVA: 0x00026CDD File Offset: 0x00024EDD
	public override GStruct84 GetEndPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x06003854 RID: 14420 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetEndPosition(GStruct84 gstruct84_2)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003855 RID: 14421 RVA: 0x00029429 File Offset: 0x00027629
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		this.gstruct88_0 = gstruct88_1;
	}

	// Token: 0x06003856 RID: 14422 RVA: 0x00029432 File Offset: 0x00027632
	internal override GEnum162 GetOrCalculateJudgement()
	{
		return this.genum162_0;
	}

	// Token: 0x06003857 RID: 14423 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void ApplyJudgementAnimation(bool bool_11)
	{
	}

	// Token: 0x06003858 RID: 14424 RVA: 0x0001502D File Offset: 0x0001322D
	internal override GClass1056 Clone()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003859 RID: 14425 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnSelected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600385A RID: 14426 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnDeselected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600385B RID: 14427 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetStartTime(int int_17)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600385C RID: 14428 RVA: 0x00176618 File Offset: 0x00174818
	internal override void SetPosition(GStruct84 gstruct84_2, bool bool_11 = false)
	{
		GClass1068.GClass1013 gclass = new GClass1068.GClass1013();
		gclass.gstruct84_0 = gstruct84_2;
		base.SetPosition(gclass.gstruct84_0, bool_11);
		this.list_1.ForEach(new Action<GClass1360>(gclass.method_0));
	}

	// Token: 0x0600385D RID: 14429 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_2)
	{
		return (GEnum162)0;
	}

	// Token: 0x0600385E RID: 14430 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_17)
	{
		throw new NotImplementedException();
	}

	// Token: 0x040029A8 RID: 10664
	internal List<GClass1069> list_3;

	// Token: 0x040029A9 RID: 10665
	private GEnum159 genum159_0;

	// Token: 0x040029AA RID: 10666
	private bool[] bool_9;

	// Token: 0x040029AB RID: 10667
	private int int_15;

	// Token: 0x040029AC RID: 10668
	private int int_16;

	// Token: 0x040029AD RID: 10669
	private GClass1086 gclass1086_0;

	// Token: 0x040029AE RID: 10670
	private bool bool_10;

	// Token: 0x0200077F RID: 1919
	public sealed class GClass1013
	{
		// Token: 0x0600385F RID: 14431 RVA: 0x0002943A File Offset: 0x0002763A
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.gstruct84_1 = this.gstruct84_0;
		}

		// Token: 0x040029AF RID: 10671
		public GStruct84 gstruct84_0;
	}

	// Token: 0x02000780 RID: 1920
	public sealed class GClass1014
	{
		// Token: 0x040029B0 RID: 10672
		public int int_0;

		// Token: 0x040029B1 RID: 10673
		public int int_1;
	}
}
