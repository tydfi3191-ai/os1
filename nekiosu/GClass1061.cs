using System;
using System.Collections.Generic;

// Token: 0x020007CD RID: 1997
public sealed class GClass1061 : GClass1058
{
	// Token: 0x06003A1C RID: 14876 RVA: 0x001829A0 File Offset: 0x00180BA0
	internal GClass1061(GClass1095 gclass1095_1, GStruct84 gstruct84_6, int int_23, bool bool_19, GEnum223 genum223_1, GEnum167 genum167_2, int int_24, double double_7, List<GStruct84> list_14, List<GEnum223> list_15, string string_3) : base(gclass1095_1, gstruct84_6, int_23, bool_19, genum223_1, genum167_2, int_24, double_7, list_14, list_15, 0)
	{
		this.string_2 = string_3;
		this.gclass1405_0 = null;
	}

	// Token: 0x06003A1D RID: 14877 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void GenerateSliderEvents()
	{
	}

	// Token: 0x06003A1E RID: 14878 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool IsHeadJudged()
	{
		return true;
	}

	// Token: 0x06003A1F RID: 14879 RVA: 0x00026CE5 File Offset: 0x00024EE5
	public override int GetComboNumber()
	{
		return -1;
	}

	// Token: 0x06003A20 RID: 14880 RVA: 0x00026CE8 File Offset: 0x00024EE8
	public override void SetComboNumber(int int_23)
	{
		base.SetComboNumber(-1);
	}

	// Token: 0x06003A21 RID: 14881 RVA: 0x0002A145 File Offset: 0x00028345
	internal override bool HitTest(GStruct84 gstruct84_6, bool bool_19, float float_1)
	{
		return this.int_0 <= GClass1519.int_4 && this.int_1 >= GClass1519.int_4 && !this.bool_1;
	}

	// Token: 0x06003A22 RID: 14882 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override GEnum162 JudgeHead()
	{
		return (GEnum162)0;
	}

	// Token: 0x06003A23 RID: 14883 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
	}

	// Token: 0x06003A24 RID: 14884 RVA: 0x0002A16C File Offset: 0x0002836C
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		return (GEnum162)0;
	}

	// Token: 0x06003A25 RID: 14885 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void PrepareRendering()
	{
	}

	// Token: 0x06003A26 RID: 14886 RVA: 0x0002A176 File Offset: 0x00028376
	internal override void Update()
	{
		this.RebuildPathAndTiming(false);
		base.Update();
		this.gclass1362_0.method_44(false);
		this.gclass1362_0.method_42(false);
	}

	// Token: 0x06003A27 RID: 14887 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Shake()
	{
	}

	// Token: 0x06003A28 RID: 14888 RVA: 0x001829E0 File Offset: 0x00180BE0
	internal override void RebuildPathAndTiming(bool bool_19 = true)
	{
		base.RebuildPathAndTiming(bool_19);
		if (base.GetDuration() > 60000)
		{
			throw new ArgumentOutOfRangeException("Slider is too long. (Over 1 minute!)");
		}
		bool flag = this.gclass1095_0.gclass1051_0.method_2() != GEnum149.CatchTheBeat || this.gclass1095_0.gclass1051_0.int_6 >= 14;
		this.list_13.Clear();
		GClass1100 gclass = this.gclass1095_0 as GClass1100;
		if (gclass != null)
		{
			gclass.method_59(this);
		}
		GClass1072 gclass2 = new GClass1072(this.gclass1095_0, this.gstruct84_0, this.int_0, this.IsNewCombo(), this.bool_14 ? this.genum223_0 : this.list_10[0], this.string_2);
		if (flag)
		{
			this.method_45(gclass2, 0);
		}
		else
		{
			gclass2.genum225_1 = ((this.list_12.Count <= 0 || this.list_12[0] == GEnum225.None) ? this.genum225_1 : this.list_12[0]);
		}
		gclass2.genum165_0 |= GEnum165.NewCombo;
		this.list_13.Add(gclass2);
		int num = this.int_0;
		GClass1087 gclass3 = this.gclass1095_0.gclass1083_0 as GClass1087;
		int num2 = 1;
		for (int i = 0; i < this.list_9.Count; i++)
		{
			int num3 = this.list_9[i];
			if (num3 - this.int_0 > 60000)
			{
				break;
			}
			if (num3 - num > 80)
			{
				float num4;
				for (num4 = (float)(num3 - num); num4 > 100f; num4 /= 2f)
				{
				}
				for (float num5 = (float)num + num4; num5 < (float)num3; num5 += num4)
				{
					GClass1075 item = new GClass1075(this.gclass1095_0, this.GetPositionAtTime((int)num5) + new GStruct84((float)gclass3.gclass1543_0.Next(-20, 20), 0f), (int)num5, false, this.genum223_0, this.string_2);
					this.list_13.Add(item);
				}
			}
			num = num3;
			if (i < this.list_9.Count - 1)
			{
				int num6 = this.list_8.BinarySearch(num3);
				if (num6 >= 0)
				{
					GClass1072 gclass4 = new GClass1072(this.gclass1095_0, (num6 % 2 == 1) ? this.gstruct84_0 : this.GetCurrentPosition(), num3, false, this.bool_14 ? this.genum223_0 : this.list_10[num6 + 1], this.string_2);
					if (flag)
					{
						this.method_45(gclass4, num2);
					}
					this.list_13.Add(gclass4);
					num2++;
				}
				else
				{
					GClass1074 item2 = new GClass1074(this.gclass1095_0, this.GetPositionAtTime(num3), num3, false, this.genum223_0, this.string_2);
					this.list_13.Add(item2);
				}
			}
		}
		GClass1072 gclass5 = new GClass1072(this.gclass1095_0, this.GetEndPosition(), this.int_1, false, this.bool_14 ? this.genum223_0 : this.list_10[this.list_10.Count - 1], this.string_2);
		if (flag)
		{
			this.method_45(gclass5, this.list_12.Count - 1);
		}
		else
		{
			gclass5.genum225_1 = ((this.list_12.Count <= 0 || this.list_12[1] == GEnum225.None) ? this.genum225_1 : this.list_12[1]);
		}
		this.list_13.Add(gclass5);
		if (gclass != null)
		{
			gclass.method_60();
		}
	}

	// Token: 0x06003A29 RID: 14889 RVA: 0x00182D60 File Offset: 0x00180F60
	internal void method_45(GClass1072 gclass1072_0, int int_23)
	{
		GStruct146 gstruct = base.method_38(int_23);
		gclass1072_0.genum225_0 = gstruct.genum225_0;
		gclass1072_0.genum225_1 = gstruct.genum225_1;
	}

	// Token: 0x06003A2A RID: 14890 RVA: 0x0002A19D File Offset: 0x0002839D
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_6)
	{
		if (this.bool_1)
		{
			return (GEnum162)0;
		}
		return (GEnum162)0;
	}

	// Token: 0x04002AE4 RID: 10980
	private readonly string string_2;

	// Token: 0x04002AE5 RID: 10981
	internal List<GClass1072> list_13 = new List<GClass1072>();

	// Token: 0x04002AE6 RID: 10982
	internal GClass1100.Class106 class106_0;
}
