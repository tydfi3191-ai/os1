using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using OpenTK.Graphics.ES20;

// Token: 0x02000715 RID: 1813
[Attribute2]
public class GClass1058 : GClass1057
{
	// Token: 0x0600356A RID: 13674 RVA: 0x00161734 File Offset: 0x0015F934
	internal GClass1058(GClass1095 gclass1095_1, GStruct84 gstruct84_6, int int_23, bool bool_19, GEnum223 genum223_1, GEnum167 genum167_2, int int_24, double double_7, List<GStruct84> list_13, List<GEnum223> list_14, int int_25 = 0) : base(gclass1095_1)
	{
		this.genum167_0 = genum167_2;
		this.genum167_1 = genum167_2;
		this.int_4 = int_25;
		this.gclass1405_0 = this.gclass1095_0.gclass1405_0;
		this.int_0 = int_23;
		this.int_1 = int_23;
		this.gstruct84_0 = gstruct84_6;
		this.gstruct84_1 = gstruct84_6;
		this.SetEndPosition(gstruct84_6);
		this.genum223_0 = genum223_1;
		this.method_21(int_24);
		if (list_13 == null)
		{
			this.list_5 = new List<GStruct84>();
			this.list_5.Add(this.gstruct84_0);
		}
		else
		{
			this.list_5 = list_13;
			if (this.list_5.Count > 0)
			{
				if (this.list_5[0] != this.gstruct84_0)
				{
					this.list_5.Insert(0, this.gstruct84_0);
				}
			}
			else
			{
				this.list_5.Add(this.gstruct84_0);
			}
		}
		this.int_2 = Math.Max(1, int_24);
		this.bool_14 = (list_14 == null || list_14.Count == 0);
		if (!this.bool_14)
		{
			this.list_10 = list_14;
			this.list_11 = new List<GEnum225>(int_24 + 1);
			this.list_12 = new List<GEnum225>(int_24 + 1);
		}
		this.double_0 = double_7;
		this.bool_6 = true;
		this.list_4 = new List<GClass1081>();
		this.genum165_0 = GEnum165.Slider;
		if (bool_19)
		{
			this.genum165_0 |= GEnum165.NewCombo;
		}
		if (this.gclass1405_0 != null)
		{
			this.CreateHeadCircle();
			this.gclass1362_1 = new GClass1362(GClass1422.smethod_4("sliderfollowcircle", (GEnum199)7, true), (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, 0.99f, false, GStruct88.TransparentWhite, this);
			this.gclass1362_1.method_60();
			GClass1380[] array = GClass1422.smethod_4("sliderb", (GEnum199)7, false);
			bool flag = array[0].genum199_0 == (GEnum199)1;
			this.gclass1362_0 = new GClass1362(array, (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, 0.99f, false, flag ? GClass651.smethod_18("SliderBall", true) : GStruct88.White, this);
			this.gclass1362_0.bool_12 = true;
			if (flag)
			{
				this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("sliderb-spec", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, 1f, false, GStruct88.White, null)
				{
					bool_7 = true
				};
				this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("sliderb-nd", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, 0.98f, false, new GStruct88(5, 5, 5), null);
			}
			this.gclass1360_2 = new GClass1360(null, (GEnum196)5, GEnum275.TopLeft, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)(this.int_1 + 10)), false, GStruct88.White, null)
			{
				bool_6 = false
			};
		}
	}

	// Token: 0x0600356B RID: 13675 RVA: 0x00161A40 File Offset: 0x0015FC40
	static GClass1058()
	{
		for (int i = 0; i < 8; i++)
		{
			GClass1058.smethod_1();
		}
		GClass1187.smethod_59(new GDelegate130(GClass1058.GClass973.Instance.method_3));
	}

	// Token: 0x0600356C RID: 13676 RVA: 0x000277F0 File Offset: 0x000259F0
	internal override void SetEndTime(int int_23)
	{
		this.int_1 = int_23;
	}

	// Token: 0x0600356D RID: 13677 RVA: 0x00161A80 File Offset: 0x0015FC80
	internal override List<GClass1360> CreateLightingSprites()
	{
		List<GClass1360> list_ = this.list_2;
		if (list_ != null)
		{
			list_.ForEach(new Action<GClass1360>(GClass1058.GClass973.Instance.method_0));
		}
		List<GClass1360> list = new List<GClass1360>();
		list.Add(this.gclass1360_2.Clone());
		List<GClass1360> result = list;
		this.list_2 = list;
		return result;
	}

	// Token: 0x0600356E RID: 13678 RVA: 0x000277F9 File Offset: 0x000259F9
	internal override void ResetJudgementState()
	{
		base.ResetJudgementState();
		this.StopHitSounds();
		this.gclass1076_0.ResetJudgementState();
		this.int_21 = 0;
	}

	// Token: 0x0600356F RID: 13679 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Shake()
	{
	}

	// Token: 0x06003570 RID: 13680 RVA: 0x00161AD0 File Offset: 0x0015FCD0
	protected virtual void CreateHeadCircle()
	{
		this.gclass1076_0 = new GClass1080(this.gclass1095_0, new GStruct84((float)((int)this.gstruct84_0.X), (float)((int)this.gstruct84_0.Y)), this.int_0, this.IsNewCombo(), this.bool_14 ? this.genum223_0 : this.list_10[0], this.int_4);
	}

	// Token: 0x06003571 RID: 13681 RVA: 0x00161B3C File Offset: 0x0015FD3C
	internal override GClass1056 Clone()
	{
		List<GEnum223> list = null;
		if (this.list_10 != null)
		{
			list = new List<GEnum223>();
			list.AddRange(this.list_10);
		}
		List<GStruct84> list2 = new List<GStruct84>();
		list2.AddRange(this.list_5);
		GClass1058 gclass = new GClass1058(this.gclass1095_0, this.gstruct84_0, this.int_0, this.genum165_0.smethod_0(GEnum165.NewCombo), this.genum223_0, this.genum167_0, this.int_2, this.double_0, list2, list, this.int_4);
		gclass.gstruct84_1 = this.gstruct84_1;
		gclass.SetComboNumber(this.GetComboNumber());
		gclass.list_8 = new List<int>(this.list_8);
		gclass.int_1 = this.int_1;
		gclass.SetEndPosition(this.GetEndPosition());
		gclass.method_3(base.method_2());
		gclass.method_11(this.method_10());
		gclass.int_5 = this.int_5;
		gclass.genum167_1 = this.genum167_1;
		gclass.genum225_0 = this.genum225_0;
		gclass.genum225_1 = this.genum225_1;
		gclass.int_12 = this.int_12;
		gclass.int_11 = this.int_11;
		gclass.string_1 = this.string_1;
		gclass.SetCurrentPosition(this.GetCurrentPosition());
		gclass.SetComboColour(this.gstruct88_0);
		if (this.list_11 != null)
		{
			gclass.list_11 = new List<GEnum225>(this.list_11);
		}
		if (this.list_12 != null)
		{
			gclass.list_12 = new List<GEnum225>(this.list_12);
		}
		return gclass;
	}

	// Token: 0x06003572 RID: 13682 RVA: 0x00027819 File Offset: 0x00025A19
	protected override void Dispose(bool bool_19)
	{
		if (bool_19)
		{
			this.method_32();
			this.method_31();
			if (this.gclass1360_2 != null)
			{
				this.gclass1360_2.bool_6 = true;
				this.gclass1360_2.Dispose();
			}
		}
		base.Dispose(bool_19);
	}

	// Token: 0x06003573 RID: 13683 RVA: 0x00161CB4 File Offset: 0x0015FEB4
	internal List<GClass1076> method_8()
	{
		List<GClass1076> list = new List<GClass1076>();
		list.Add(this.gclass1076_0);
		this.list_4.ForEach(new Action<GClass1081>(list.Add));
		return list;
	}

	// Token: 0x06003574 RID: 13684 RVA: 0x00027850 File Offset: 0x00025A50
	[CompilerGenerated]
	public override GStruct84 GetEndPosition()
	{
		return this.gstruct84_2;
	}

	// Token: 0x06003575 RID: 13685 RVA: 0x00027858 File Offset: 0x00025A58
	[CompilerGenerated]
	public override void SetEndPosition(GStruct84 gstruct84_6)
	{
		this.gstruct84_2 = gstruct84_6;
	}

	// Token: 0x06003576 RID: 13686 RVA: 0x00027861 File Offset: 0x00025A61
	public override int GetComboNumber()
	{
		return this.gclass1076_0.GetComboNumber();
	}

	// Token: 0x06003577 RID: 13687 RVA: 0x0002786E File Offset: 0x00025A6E
	public override void SetComboNumber(int int_23)
	{
		this.gclass1076_0.SetComboNumber(int_23);
	}

	// Token: 0x06003578 RID: 13688 RVA: 0x0002787C File Offset: 0x00025A7C
	internal override bool IsActive()
	{
		return GClass1519.int_4 >= this.int_0 - this.gclass1095_0.int_0 && GClass1519.int_4 <= this.int_1 + GClass1095.int_7;
	}

	// Token: 0x06003579 RID: 13689 RVA: 0x00161CEC File Offset: 0x0015FEEC
	internal override void Update()
	{
		base.Update();
		if (GClass1187.genum113_1 == GEnum113.Edit || this.bool_11)
		{
			this.RebuildPathAndTiming(false);
		}
		if (this.list_9.Count > 0)
		{
			int num = this.list_9.Count / this.int_2;
			this.gclass1362_0.SetIsReversed(((this.int_21 + num + 1) / num & 1) == 0);
			this.gclass1362_0.method_44((this.int_21 + num + 1) / num % 2 == 0 && GClass651.gclass646_0.SliderBallFlip);
			this.gclass1362_0.method_52(Math.Max(150.0 / this.double_4 * 16.666666666666668, 16.666666666666668));
		}
		int num2 = -1;
		int num3 = 0;
		while (num3 < this.list_9.Count - 1 && this.list_9[num3] <= GClass1519.int_4)
		{
			num2 = num3;
			num3++;
		}
		if (GClass1519.int_4 < this.int_0 || GClass1519.int_4 > this.int_1 || GClass1519.genum277_0 != (GEnum277)1)
		{
			this.int_21 = -1;
			return;
		}
		if (!this.bool_16)
		{
			this.StopHitSounds();
			this.int_21 = num2;
			return;
		}
		this.method_39();
		if (num2 <= this.int_21)
		{
			return;
		}
		this.int_21 = num2;
		if ((this.int_21 + 1) % (this.list_9.Count / this.int_2) > 0)
		{
			this.method_37(true, this.int_21);
		}
		else
		{
			this.method_37(false, (this.int_21 + 1) / (this.list_9.Count / this.int_2));
		}
		GClass1360 gclass = this.list_1.Find((GClass1360 gclass1360_3) => gclass1360_3.int_0 == this.list_9[this.int_21]);
		if (gclass != null && gclass.list_0.Count > 1)
		{
			GClass1413 gclass2 = gclass.list_0.Find(new Predicate<GClass1413>(GClass1058.GClass973.Instance.method_2));
			if (gclass2 != null)
			{
				gclass2.int_0 = this.list_9[this.int_21];
				gclass2.int_1 = this.list_9[this.int_21];
			}
		}
		this.int_21 = num2;
	}

	// Token: 0x0600357A RID: 13690 RVA: 0x00161F14 File Offset: 0x00160114
	internal virtual void RebuildPathAndTiming(bool bool_19)
	{
		bool_19 |= (this.double_0 == 0.0 || this.list_6 == null || this.bool_11);
		if (!bool_19)
		{
			return;
		}
		int num = -1;
		if (base.GetDuration() >= this.gclass1095_0.int_4)
		{
			num = base.GetDuration();
		}
		this.method_32();
		if (!this.bool_9)
		{
			this.double_4 = this.gclass1095_0.GetSliderVelocityAt(this.int_0);
		}
		List<GClass1612> list = new List<GClass1612>();
		if (this.bool_11)
		{
			if (this.list_5.Contains(this.gstruct84_4))
			{
				this.bool_11 = false;
			}
			else
			{
				this.list_5.Add(this.gstruct84_4);
			}
		}
		switch (this.genum167_0)
		{
		case GEnum167.Catmull:
			for (int i = 0; i < this.list_5.Count - 1; i++)
			{
				GStruct84 gstruct = (i - 1 >= 0) ? this.list_5[i - 1] : this.list_5[i];
				GStruct84 gstruct2 = this.list_5[i];
				GStruct84 gstruct84_ = (i + 1 < this.list_5.Count) ? this.list_5[i + 1] : (gstruct2 + (gstruct2 - gstruct));
				GStruct84 gstruct3 = (i + 2 < this.list_5.Count) ? this.list_5[i + 2] : (gstruct84_ + (gstruct84_ - gstruct2));
				for (int j = 0; j < 50; j++)
				{
					list.Add(new GClass1612(GStruct84.CatmullRom(gstruct, gstruct2, gstruct84_, gstruct3, (float)j / 50f), GStruct84.CatmullRom(gstruct, gstruct2, gstruct84_, gstruct3, (float)(j + 1) / 50f)));
				}
				list[list.Count - 1].bool_0 = true;
			}
			this.genum167_1 = GEnum167.Catmull;
			goto IL_8AD;
		case GEnum167.Bezier:
			break;
		case GEnum167.Linear:
			goto IL_7B5;
		case GEnum167.PerfectCurve:
			if (this.list_5.Count < 3)
			{
				goto IL_7B5;
			}
			if (this.list_5.Count <= 3)
			{
				GStruct84 gstruct4 = this.list_5[0];
				GStruct84 gstruct84_2 = this.list_5[1];
				GStruct84 gstruct5 = this.list_5[2];
				if (!GClass1614.smethod_2(gstruct4, gstruct84_2, gstruct5))
				{
					GStruct84 gstruct84_3;
					float num2;
					double num3;
					double num4;
					GClass1614.smethod_4(gstruct4, gstruct84_2, gstruct5, out gstruct84_3, out num2, out num3, out num4);
					if (GClass1187.genum113_1 == GEnum113.Edit)
					{
						GClass1608 gclass = new GClass1608(new GStruct84[]
						{
							GClass1614.smethod_6(gstruct84_3, num2, num3),
							GClass1614.smethod_6(gstruct84_3, num2, num4)
						});
						double num5 = Math.Min(num3, num4);
						double num6 = Math.Max(num3, num4);
						int num7 = (int)(num5 * 2.0 / 3.141592653589793 + 1.0);
						while ((double)((float)num7 * 0.5f) * 3.141592653589793 < num6)
						{
							gclass.method_2(GClass1614.smethod_6(gstruct84_3, num2, (double)((float)num7 * 0.5f) * 3.141592653589793));
							num7++;
						}
						if ((this.bool_11 && (gclass.method_0().Value > 512f || gclass.method_1().Value > 384f)) || gclass.method_0().Value > 640f || gclass.method_1().Value > 640f)
						{
							break;
						}
					}
					this.double_3 = Math.Abs((num4 - num3) * (double)num2);
					int num8 = (int)(this.double_3 * 0.125);
					GStruct84 gstruct6 = gstruct4;
					for (int k = 1; k < num8; k++)
					{
						double num9 = (double)k / (double)num8;
						double double_ = num4 * num9 + num3 * (1.0 - num9);
						GStruct84 gstruct7 = GClass1614.smethod_6(gstruct84_3, num2, double_);
						list.Add(new GClass1612(gstruct6, gstruct7));
						gstruct6 = gstruct7;
					}
					list.Add(new GClass1612(gstruct6, gstruct5));
					this.genum167_1 = GEnum167.PerfectCurve;
					goto IL_8AD;
				}
				this.genum167_1 = GEnum167.PerfectCurve;
				goto IL_7B5;
			}
			break;
		default:
			goto IL_8AD;
		}
		int num10 = 0;
		for (int l = 0; l < this.list_5.Count; l++)
		{
			if (this.gclass1095_0.gclass1051_0.int_6 > 8)
			{
				bool flag;
				if ((flag = (l < this.list_5.Count - 2 && this.list_5[l] == this.list_5[l + 1])) || l == this.list_5.Count - 1)
				{
					List<GStruct84> range = this.list_5.GetRange(num10, l - num10 + 1);
					if (range.Count == 2)
					{
						GClass1612 gclass2 = new GClass1612(range[0], range[1]);
						int num11 = 1;
						for (int m = 0; m < num11; m++)
						{
							list.Add(new GClass1612(gclass2.gstruct84_0 + (gclass2.gstruct84_1 - gclass2.gstruct84_0) * ((float)m / (float)num11), gclass2.gstruct84_0 + (gclass2.gstruct84_1 - gclass2.gstruct84_0) * ((float)(m + 1) / (float)num11))
							{
								bool_1 = true
							});
						}
					}
					else if (this.gclass1095_0.gclass1051_0.int_6 < 10)
					{
						List<GStruct84> list2 = GClass1614.smethod_1(range);
						for (int n = 1; n < list2.Count; n++)
						{
							list.Add(new GClass1612(list2[n - 1], list2[n]));
						}
					}
					else
					{
						List<GStruct84> list3 = GClass1614.smethod_0(range);
						for (int num12 = 1; num12 < list3.Count; num12++)
						{
							list.Add(new GClass1612(list3[num12 - 1], list3[num12]));
						}
					}
					list[list.Count - 1].bool_0 = true;
					if (flag)
					{
						l++;
					}
					num10 = l;
				}
			}
			else if (this.gclass1095_0.gclass1051_0.int_6 > 6)
			{
				bool flag2;
				if ((flag2 = (l < this.list_5.Count - 2 && this.list_5[l] == this.list_5[l + 1])) || l == this.list_5.Count - 1)
				{
					List<GStruct84> list4 = GClass1614.smethod_0(this.list_5.GetRange(num10, l - num10 + 1));
					for (int num13 = 1; num13 < list4.Count; num13++)
					{
						list.Add(new GClass1612(list4[num13 - 1], list4[num13]));
					}
					list[list.Count - 1].bool_0 = true;
					if (flag2)
					{
						l++;
					}
					num10 = l;
				}
			}
			else if ((l > 0 && this.list_5[l] == this.list_5[l - 1]) || l == this.list_5.Count - 1)
			{
				List<GStruct84> list5 = GClass1614.smethod_0(this.list_5.GetRange(num10, l - num10 + 1));
				for (int num14 = 1; num14 < list5.Count; num14++)
				{
					list.Add(new GClass1612(list5[num14 - 1], list5[num14]));
				}
				list[list.Count - 1].bool_0 = true;
				num10 = l;
			}
		}
		this.genum167_1 = GEnum167.Bezier;
		goto IL_8AD;
		IL_7B5:
		for (int num15 = 1; num15 < this.list_5.Count; num15++)
		{
			GClass1612 gclass3 = new GClass1612(this.list_5[num15 - 1], this.list_5[num15]);
			int num16 = 1;
			for (int num17 = 0; num17 < num16; num17++)
			{
				list.Add(new GClass1612(gclass3.gstruct84_0 + (gclass3.gstruct84_1 - gclass3.gstruct84_0) * ((float)num17 / (float)num16), gclass3.gstruct84_0 + (gclass3.gstruct84_1 - gclass3.gstruct84_0) * ((float)(num17 + 1) / (float)num16))
				{
					bool_1 = true
				});
			}
			list[list.Count - 1].bool_0 = true;
		}
		if (this.genum167_0 == GEnum167.Linear || this.list_5.Count < 3)
		{
			this.genum167_1 = GEnum167.Linear;
		}
		IL_8AD:
		double num18 = 0.0;
		int count = list.Count;
		for (int num19 = 0; num19 < count; num19++)
		{
			num18 += (double)list[num19].method_0();
		}
		this.double_3 = num18;
		int num20 = 0;
		double num21 = (this.gclass1095_0.gclass1051_0.int_6 < 8) ? this.gclass1095_0.double_0 : (this.gclass1095_0.double_0 / (double)this.gclass1095_0.gclass1051_0.method_88((double)this.int_0));
		if (num18 > 0.0)
		{
			if (this.bool_11 || this.double_0 == 0.0)
			{
				if (GClass572.gclass572_0 != null && GClass572.smethod_0())
				{
					double num22 = num21 * this.gclass1095_0.gclass1051_0.double_1 / (double)GClass572.gclass572_0.method_87();
					num20 = (int)Math.Max(0.0, (num18 + 1.0) / num22);
					this.double_0 = (double)num20 * num22;
				}
				else
				{
					num20 = (int)(num18 / num21);
					this.double_0 = num18;
				}
			}
			if (num21 > this.double_0)
			{
				num21 = this.double_0;
			}
			if (this.bool_13)
			{
				this.int_18 = num20;
				this.bool_13 = false;
			}
			double num23 = num18 - this.double_0;
			while (list.Count > 0)
			{
				GClass1612 gclass4 = list[list.Count - 1];
				float num24 = GStruct84.Distance(gclass4.gstruct84_0, gclass4.gstruct84_1);
				if ((double)num24 <= num23 + 0.0001)
				{
					list.Remove(gclass4);
					num23 -= (double)num24;
				}
				else
				{
					if (gclass4.gstruct84_1 != gclass4.gstruct84_0)
					{
						gclass4.gstruct84_1 = gclass4.gstruct84_0 + GStruct84.Normalize(gclass4.gstruct84_1 - gclass4.gstruct84_0) * (gclass4.method_0() - (float)num23);
						break;
					}
					break;
				}
			}
		}
		if (this.bool_11)
		{
			if (num20 == this.int_18 && num20 != 0)
			{
				this.list_5.RemoveAt(this.list_5.Count - 1);
				this.bool_12 = false;
			}
			else
			{
				this.bool_12 = true;
			}
			this.bool_11 = false;
		}
		count = list.Count;
		if (count > 0)
		{
			this.list_6 = list;
			if (this.list_7 == null)
			{
				this.list_7 = new List<double>(count);
			}
			else
			{
				this.list_7.Clear();
			}
			num18 = 0.0;
			foreach (GClass1612 gclass5 in list)
			{
				num18 += (double)gclass5.method_0();
				this.list_7.Add(num18);
			}
		}
		if (this.gclass1405_0 != null)
		{
			if (this.list_1.Count > 0)
			{
				this.gclass1405_0.method_19<GClass1360>(this.list_1);
			}
			this.gclass1362_1.list_0.Clear();
			this.gclass1362_0.list_0.Clear();
			if (this.gclass1360_0 != null)
			{
				this.gclass1360_0.list_0.Clear();
			}
			if (this.gclass1360_1 != null)
			{
				this.gclass1360_1.list_0.Clear();
			}
			this.list_9.Clear();
			this.list_4.Clear();
		}
		if (count < 1)
		{
			return;
		}
		if (this.gclass1405_0 != null)
		{
			this.list_1.Clear();
			this.list_0.Clear();
			for (int num25 = 0; num25 < this.gclass1076_0.list_1.Count; num25++)
			{
				GClass1360 gclass6 = this.gclass1076_0.list_1[num25];
				gclass6.object_0 = this;
				this.list_1.Add(gclass6);
			}
			this.list_0.AddRange(this.gclass1076_0.list_0);
			this.list_1.Add(this.gclass1362_1);
			if (this.gclass1360_0 != null)
			{
				this.list_1.Add(this.gclass1360_0);
			}
			if (this.gclass1360_1 != null)
			{
				this.list_1.Add(this.gclass1360_1);
			}
			this.list_1.Add(this.gclass1362_0);
			if (list.Count > 2)
			{
				float num26 = (float)Math.Atan2((double)(list[0].gstruct84_0.Y - list[0].gstruct84_1.Y), (double)(list[0].gstruct84_0.X - list[0].gstruct84_1.X));
				this.gclass1362_0.method_42((double)num26 >= -1.5707963267948966 && (double)num26 <= 1.5707963267948966);
			}
		}
		bool flag3 = true;
		double num27 = 0.0;
		double num28 = (double)this.int_0;
		GStruct84 gstruct8 = default(GStruct84);
		GStruct84 gstruct9 = default(GStruct84);
		double num29 = 0.0;
		this.SetCurrentPosition(list[count - 1].gstruct84_1);
		bool flag4 = GClass1119.smethod_2(this.gclass1095_0.gclass615_0 & GEnum148.Hidden);
		for (int num30 = 0; num30 < this.int_2; num30++)
		{
			double num31 = num18;
			bool flag5 = false;
			int num32 = (int)num28;
			List<GClass1360> list6 = new List<GClass1360>();
			double num33 = 0.01 * this.double_4;
			bool flag6;
			int num34 = (flag6 = (num30 % 2 == 1)) ? (count - 1) : 0;
			int num35 = flag6 ? -1 : count;
			int num36 = (!flag6) ? 1 : -1;
			for (int num37 = num34; num37 != num35; num37 += num36)
			{
				GClass1612 gclass7 = list[num37];
				float num38 = (float)(this.list_7[num37] - ((num37 == 0) ? 0.0 : this.list_7[num37 - 1]));
				if (flag6)
				{
					gstruct9 = gclass7.gstruct84_1;
					gstruct8 = gclass7.gstruct84_0;
				}
				else
				{
					gstruct9 = gclass7.gstruct84_0;
					gstruct8 = gclass7.gstruct84_1;
				}
				double num39 = (double)(1000f * num38) / this.double_4;
				if (this.gclass1405_0 != null)
				{
					GClass1413 item = new GClass1413(gstruct9, gstruct8, (int)num28, (int)(num28 + num39), (GEnum264)0);
					this.gclass1362_1.list_0.Add(item);
					this.gclass1362_0.list_0.Add(item);
					if (this.gclass1360_0 != null)
					{
						this.gclass1360_0.list_0.Add(item);
					}
					if (this.gclass1360_1 != null)
					{
						this.gclass1360_1.list_0.Add(item);
					}
				}
				num28 += num39;
				num29 += (double)num38;
				while (num29 >= num21 && !flag5)
				{
					num27 += num21;
					num29 -= num21;
					num31 -= num21;
					if (flag5 = (num31 <= num33))
					{
						break;
					}
					int num40 = this.method_27((float)num27);
					this.list_9.Add(num40);
					if (this.gclass1405_0 != null)
					{
						float num41 = 1f - (float)(num29 / (double)GStruct84.Distance(gstruct9, gstruct8));
						GStruct84 gstruct10 = gstruct9 + (gstruct8 - gstruct9) * num41;
						GClass1360 gclass8 = new GClass1360(GClass1422.smethod_1("sliderscorepoint", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, gstruct10, GClass1405.smethod_4((float)(this.int_0 - 5)), false, GStruct88.White, this);
						if (gclass8.GetTexture().genum199_0 == (GEnum199)1)
						{
							gclass8.bool_7 = true;
						}
						if (flag3)
						{
							int num42 = (num40 - this.int_0) / 2 + this.int_0 - this.gclass1095_0.int_14;
							int num43 = num42 + 150;
							gclass8.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num42, num43, (GEnum264)0));
							if (flag4)
							{
								gclass8.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, Math.Max(num43, num40 - 1000), num40, (GEnum264)0));
							}
							gclass8.list_0.Add(new GClass1413(GEnum201.Scale, 0.5f, 1.2f, num42, num43, (GEnum264)0));
							gclass8.list_0.Add(new GClass1413(GEnum201.Scale, 1.2f, 1f, num43, num43 + 150, (GEnum264)1));
						}
						else
						{
							int num44 = num32 + (num40 - num32) / 2;
							gclass8.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num44 - 200, num44, (GEnum264)0));
							if (flag4)
							{
								gclass8.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, Math.Max(num44, num40 - 1000), num40, (GEnum264)0));
							}
							gclass8.list_0.Add(new GClass1413(GEnum201.Scale, 0.5f, 1.2f, num44 - 200, num44 - 50, (GEnum264)0));
							gclass8.list_0.Add(new GClass1413(GEnum201.Scale, 1.2f, 1f, num44 - 50, num44 + 150, (GEnum264)1));
						}
						float num45 = this.gclass1095_0.float_0 * this.gclass1095_0.float_0;
						if (GClass1187.genum113_1 != GEnum113.Play || (GStruct84.DistanceSquared(gstruct10, this.GetCurrentPosition()) >= num45 && GStruct84.DistanceSquared(gstruct10, this.gstruct84_0) >= num45))
						{
							this.list_1.Add(gclass8);
							list6.Add(gclass8);
						}
						gclass8.int_0 = num40;
					}
				}
			}
			num27 += num29;
			this.list_9.Add(this.method_27((float)num27));
			if (flag5)
			{
				num29 = 0.0;
			}
			else
			{
				num27 -= num21 - num29;
				num29 = num21 - num29;
			}
			if (this.gclass1405_0 != null)
			{
				foreach (GClass1360 gclass9 in list6)
				{
					gclass9.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0f, (int)num28, (int)num28, (GEnum264)0));
				}
			}
			float num46 = (float)Math.Atan2((double)(gstruct9.Y - gstruct8.Y), (double)(gstruct9.X - gstruct8.X));
			int num47 = flag3 ? (this.int_0 - (GClass1058.smethod_3() ? this.gclass1095_0.int_14 : this.gclass1095_0.int_0)) : (num32 - (int)(num28 - (double)num32));
			if (this.gclass1405_0 != null)
			{
				GClass1081 gclass10 = new GClass1081(this.gclass1095_0, gstruct8, (int)num28, num47, flag3, num30 < this.int_2 - 1, num46, this);
				gclass10.SetComboColour(this.gclass1076_0.gclass1360_1.gstruct88_0);
				this.list_4.Add(gclass10);
				if (flag3)
				{
					this.list_0.AddRange(gclass10.list_0);
				}
				this.list_1.AddRange(gclass10.list_1);
			}
			flag3 = false;
		}
		if (base.method_2() && this.list_4.Count > 0)
		{
			this.list_4[0].OnSelected();
		}
		this.SetEndPosition(gstruct8);
		this.int_1 = (int)num28;
		if (this.gclass1405_0 != null)
		{
			this.gclass1360_2.float_0 = GClass1405.smethod_4((float)(this.int_1 + 10));
			this.gclass1360_2.list_0.Clear();
			this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 - this.gclass1095_0.int_0, this.int_0 - this.gclass1095_0.int_0 + GClass1095.int_6, (GEnum264)0));
			this.gclass1360_2.list_0.Add(flag4 ? new GClass1413(GEnum201.Fade, 1f, 0f, this.int_0 - this.gclass1095_0.HiddenPreemptTime + GClass1095.int_6, this.int_1, (GEnum264)1) : new GClass1413(GEnum201.Fade, 1f, 0f, this.int_1, this.int_1 + GClass1095.int_7, (GEnum264)0));
			this.list_1.Add(this.gclass1360_2);
			this.list_0.Add(this.gclass1360_2);
		}
		if (this.list_9.Count > 0)
		{
			this.list_9[this.list_9.Count - 1] = Math.Max(this.int_0 + base.GetDuration() / 2, this.list_9[this.list_9.Count - 1] - 36);
		}
		this.bool_17 = new bool[this.list_9.Count];
		this.list_8.Clear();
		int num48 = this.list_9.Count / this.int_2;
		if (num48 > 0)
		{
			for (int num49 = 0; num49 < this.list_9.Count - 1; num49++)
			{
				if ((num49 + 1) % num48 == 0)
				{
					this.list_8.Add(this.list_9[num49]);
				}
			}
		}
		if (this.bool_16)
		{
			this.method_44();
		}
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.method_13<GClass1360>(this.list_1);
		}
		this.ApplyComboColourFade();
		if (!this.gclass1095_0.list_3.Contains(this))
		{
			return;
		}
		if (num < 0)
		{
			this.gclass1095_0.method_17(this, true);
			return;
		}
		if (base.GetDuration() < this.gclass1095_0.int_4)
		{
			this.gclass1095_0.int_5--;
			if (this.gclass1095_0.int_5 == 0)
			{
				this.gclass1095_0.method_16();
				return;
			}
		}
		else if (base.GetDuration() > num)
		{
			this.gclass1095_0.method_17(this, true);
		}
	}

	// Token: 0x0600357B RID: 13691 RVA: 0x000278AF File Offset: 0x00025AAF
	internal bool method_9()
	{
		return this.method_8().Find(new Predicate<GClass1076>(GClass1058.GClass973.Instance.method_1)) != null;
	}

	// Token: 0x0600357C RID: 13692 RVA: 0x000278CF File Offset: 0x00025ACF
	internal bool method_10()
	{
		return this.bool_15;
	}

	// Token: 0x0600357D RID: 13693 RVA: 0x000278D7 File Offset: 0x00025AD7
	internal void method_11(bool bool_19)
	{
		if (bool_19 != this.bool_15)
		{
			this.bool_15 = bool_19;
			this.method_32();
		}
	}

	// Token: 0x0600357E RID: 13694 RVA: 0x00163548 File Offset: 0x00161748
	internal override void OnSelected()
	{
		this.method_32();
		if (!this.gclass1076_0.method_2())
		{
			this.gclass1076_0.gclass1360_3.gstruct88_0 = GStruct88.White;
			this.gclass1076_0.OnSelected();
		}
		if (this.list_4.Count > 0 && !this.list_4[0].method_2())
		{
			this.list_4[0].gclass1360_3.gstruct88_0 = GStruct88.White;
			this.list_4[0].OnSelected();
		}
	}

	// Token: 0x0600357F RID: 13695 RVA: 0x000278EF File Offset: 0x00025AEF
	internal override void OnDeselected()
	{
		this.bool_15 = false;
		this.method_32();
		this.method_8().ForEach(new Action<GClass1076>(GClass1058.GClass973.Instance.method_4));
	}

	// Token: 0x06003580 RID: 13696 RVA: 0x00027919 File Offset: 0x00025B19
	internal override void SetStartTime(int int_23)
	{
		this.method_12(int_23, true);
	}

	// Token: 0x06003581 RID: 13697 RVA: 0x00027923 File Offset: 0x00025B23
	internal void method_12(int int_23, bool bool_19)
	{
		this.gclass1076_0.SetStartTime(int_23);
		this.int_0 = int_23;
		if (bool_19)
		{
			this.RebuildPathAndTiming(true);
			return;
		}
		this.int_1 = int_23;
	}

	// Token: 0x06003582 RID: 13698 RVA: 0x001635D8 File Offset: 0x001617D8
	internal override void SetPosition(GStruct84 gstruct84_6, bool bool_19 = false)
	{
		GClass1058.GClass974 gclass = new GClass1058.GClass974();
		gclass.gstruct84_0 = gstruct84_6 - this.gstruct84_0;
		base.SetPosition(gstruct84_6, bool_19);
		for (int i = 0; i < this.list_5.Count; i++)
		{
			List<GStruct84> list = this.list_5;
			int index = i;
			list[index] += gclass.gstruct84_0;
		}
		if (this.list_6 != null)
		{
			for (int j = 0; j < this.list_6.Count; j++)
			{
				this.list_6[j].gstruct84_0 += gclass.gstruct84_0;
				this.list_6[j].gstruct84_1 += gclass.gstruct84_0;
			}
		}
		foreach (GClass1360 gclass2 in this.list_1)
		{
			if (gclass2.genum196_0 == (GEnum196)1)
			{
				gclass2.gstruct84_0 += gclass.gstruct84_0;
				gclass2.gstruct84_1 += gclass.gstruct84_0;
			}
			else
			{
				gclass2.gstruct84_0 += gclass.gstruct84_0 * GClass1187.gclass1433_0.method_2() * GClass1187.gclass1387_0.method_9();
				gclass2.gstruct84_1 += gclass.gstruct84_0 * GClass1187.gclass1433_0.method_2() * GClass1187.gclass1387_0.method_9();
			}
		}
		if (this.gclass1362_0 != null)
		{
			foreach (GClass1413 gclass3 in this.gclass1362_0.list_0)
			{
				if (gclass3.genum201_0 == GEnum201.Movement)
				{
					gclass3.gstruct84_0 += gclass.gstruct84_0;
					gclass3.gstruct84_1 += gclass.gstruct84_0;
				}
			}
		}
		GClass1076 gclass4 = this.gclass1076_0;
		if (gclass4 != null)
		{
			gclass4.SetPosition(gstruct84_6, false);
		}
		this.list_4.ForEach(new Action<GClass1081>(gclass.method_0));
		this.SetCurrentPosition(this.GetCurrentPosition() + gclass.gstruct84_0);
		this.SetEndPosition(this.GetEndPosition() + gclass.gstruct84_0);
	}

	// Token: 0x06003583 RID: 13699 RVA: 0x00163874 File Offset: 0x00161A74
	internal void method_13(int int_23)
	{
		int spanDuration = base.GetSpanDuration();
		if (spanDuration != 0 && int_23 > this.int_0 && this.list_5.Count >= 2)
		{
			int num = 1;
			int i = this.int_0 + spanDuration;
			while (i < int_23)
			{
				i += spanDuration;
				num++;
			}
			if (this.int_2 != num)
			{
				this.int_2 = num;
				this.RebuildPathAndTiming(true);
			}
			this.method_41();
		}
	}

	// Token: 0x06003584 RID: 13700 RVA: 0x001638D8 File Offset: 0x00161AD8
	internal void method_14(int int_23)
	{
		int spanDuration = base.GetSpanDuration();
		if (spanDuration != 0 && int_23 > this.int_0)
		{
			int num = 1;
			int i = this.int_0 + (int)((double)spanDuration * 1.5);
			while (i < int_23)
			{
				i += spanDuration;
				num++;
			}
			if (this.int_2 != num)
			{
				this.int_2 = num;
				this.RebuildPathAndTiming(true);
			}
			this.method_42();
		}
	}

	// Token: 0x06003585 RID: 13701 RVA: 0x0016393C File Offset: 0x00161B3C
	internal void method_15(bool bool_19, bool bool_20)
	{
		GEnum167 genum = this.genum167_0;
		this.genum167_0 = GEnum167.PerfectCurve;
		if (this.list_5.Count > 1)
		{
			if (!this.bool_12 && !bool_19 && bool_20)
			{
				this.list_5.RemoveAt(this.list_5.Count - 1);
			}
			else if (this.bool_12 && this.list_6 != null)
			{
				this.bool_12 = false;
				this.bool_13 = true;
			}
			else if (!bool_20 && !this.bool_12 && this.list_5[this.list_5.Count - 1] != this.list_5[this.list_5.Count - 2])
			{
				this.list_5.Add(this.list_5[this.list_5.Count - 1]);
				this.bool_12 = false;
				this.bool_13 = true;
			}
		}
		if (bool_19)
		{
			this.genum167_0 = this.genum167_1;
		}
		this.bool_10 = !bool_19;
		int int_ = this.list_5.Count - 1;
		bool flag = this.bool_13;
		this.RebuildPathAndTiming(true);
		if (flag && this.double_0 > 0.0)
		{
			GClass572 gclass572_ = GClass572.gclass572_0;
			GClass902 gclass902_ = gclass572_.gclass902_0;
			gclass902_.method_14((GEnum142)0, (GEnum141)10, null);
			gclass902_.method_27(this, int_);
			gclass902_.method_28(genum);
			gclass572_.method_1(true);
		}
	}

	// Token: 0x06003586 RID: 13702 RVA: 0x00163AA4 File Offset: 0x00161CA4
	internal void method_16(GStruct84 gstruct84_6)
	{
		if (this.bool_10)
		{
			this.genum167_0 = GEnum167.PerfectCurve;
			if (this.bool_12 && this.list_5[this.list_5.Count - 1] == this.gstruct84_4)
			{
				this.list_5.RemoveAt(this.list_5.Count - 1);
			}
			this.gstruct84_4 = gstruct84_6;
			this.bool_12 = false;
			this.bool_11 = true;
		}
	}

	// Token: 0x06003587 RID: 13703 RVA: 0x00163B1C File Offset: 0x00161D1C
	internal void method_17(GStruct84 gstruct84_6, int int_23)
	{
		GStruct84 gstruct = this.list_5[int_23];
		if (int_23 < this.list_5.Count - 1 && this.list_5[int_23 + 1] == this.list_5[int_23])
		{
			this.list_5[int_23 + 1] = gstruct84_6;
		}
		this.list_5[int_23] = gstruct84_6;
		if (int_23 == 0)
		{
			this.gstruct84_1 = gstruct84_6;
			this.gstruct84_0 = gstruct84_6;
			this.gclass1076_0.SetPosition(gstruct84_6, false);
		}
		this.double_0 = 0.0;
		this.RebuildPathAndTiming(true);
		if (this.double_0 == 0.0)
		{
			this.list_5[int_23] = gstruct;
			if (int_23 == 0)
			{
				this.gstruct84_0 = (this.gstruct84_1 = gstruct);
				this.gclass1076_0.SetPosition(gstruct, false);
			}
			this.double_0 = 0.0;
			this.RebuildPathAndTiming(true);
		}
		if (int_23 >= 0 && this.list_4.Count > 0)
		{
			this.list_4[0].OnDeselected();
		}
	}

	// Token: 0x06003588 RID: 13704 RVA: 0x00163C30 File Offset: 0x00161E30
	internal void method_18(int int_23, GStruct84 gstruct84_6)
	{
		GEnum167 genum = this.genum167_0;
		this.genum167_0 = GEnum167.PerfectCurve;
		this.list_5.Insert(int_23, gstruct84_6);
		this.double_0 = 0.0;
		this.RebuildPathAndTiming(true);
		GClass572.gclass572_0.gclass902_0.method_14((GEnum142)0, (GEnum141)10, null);
		GClass572.gclass572_0.gclass902_0.method_27(this, int_23);
		GClass572.gclass572_0.gclass902_0.method_28(genum);
		GClass572.gclass572_0.method_1(true);
	}

	// Token: 0x06003589 RID: 13705 RVA: 0x00163CB8 File Offset: 0x00161EB8
	internal void method_19()
	{
		if (this.genum167_0 == GEnum167.PerfectCurve && this.list_5.Count == 3)
		{
			GStruct84 gstruct84_ = this.list_5[0];
			GStruct84 gstruct84_2 = this.list_5[1];
			GStruct84 gstruct = this.list_5[2];
			if (!GClass1614.smethod_2(gstruct84_, gstruct84_2, gstruct))
			{
				GStruct84 gstruct2;
				float num;
				double num2;
				double num3;
				GClass1614.smethod_4(gstruct84_, gstruct84_2, gstruct, out gstruct2, out num, out num2, out num3);
				bool flag = num2 > num3;
				for (num3 = GClass1614.smethod_5(this.GetCurrentPosition(), gstruct2); num3 < num2; num3 += 6.283185307179586)
				{
				}
				if (flag)
				{
					num3 -= 6.283185307179586;
				}
				GStruct84 value = GClass1614.smethod_6(gstruct2, num, num3);
				this.SetPosition(value, false);
				this.list_5[0] = value;
				this.list_5[1] = GClass1614.smethod_6(gstruct2, num, (num3 + num2) * 0.5);
				this.list_5[2] = GClass1614.smethod_6(gstruct2, num, num2);
				goto IL_165;
			}
		}
		List<GStruct84> list = new List<GStruct84>(this.list_5);
		list.Reverse();
		if (this.double_3 + 1.0 <= this.double_0 || this.double_3 - 1.0 >= this.double_0)
		{
			list[0] = this.GetCurrentPosition();
		}
		this.SetPosition(list[0], false);
		this.list_5 = list;
		IL_165:
		this.RebuildPathAndTiming(true);
	}

	// Token: 0x0600358A RID: 13706 RVA: 0x0002794A File Offset: 0x00025B4A
	public int method_20()
	{
		return this.int_15;
	}

	// Token: 0x0600358B RID: 13707 RVA: 0x00027952 File Offset: 0x00025B52
	public void method_21(int int_23)
	{
		this.int_15 = int_23;
	}

	// Token: 0x0600358C RID: 13708 RVA: 0x0002795B File Offset: 0x00025B5B
	public List<GClass1105> method_22()
	{
		return this.list_3;
	}

	// Token: 0x0600358D RID: 13709 RVA: 0x00027963 File Offset: 0x00025B63
	public void method_23(List<GClass1105> list_13)
	{
		this.list_3 = list_13;
	}

	// Token: 0x0600358E RID: 13710 RVA: 0x00163E34 File Offset: 0x00162034
	internal int method_24()
	{
		return (int)Math.Floor(this.double_0 * this.gclass1095_0.gclass1051_0.method_87((double)this.int_0, true) * (double)this.int_2 * 0.01 / this.gclass1095_0.gclass1051_0.double_0 + (double)this.int_0);
	}

	// Token: 0x0600358F RID: 13711 RVA: 0x00163E94 File Offset: 0x00162094
	internal int method_25(int int_23)
	{
		return (int)Math.Floor(this.double_0 * this.gclass1095_0.gclass1051_0.method_87((double)this.int_0, true) * (double)int_23 * 0.01 / this.gclass1095_0.gclass1051_0.double_0 + (double)this.int_0);
	}

	// Token: 0x06003590 RID: 13712 RVA: 0x00163EEC File Offset: 0x001620EC
	internal GStruct84 method_26(double double_7)
	{
		double num = GClass1614.smethod_19(double_7, 0.0, 1.0) * this.double_0;
		return this.method_28((float)num) - this.gstruct84_1;
	}

	// Token: 0x06003591 RID: 13713 RVA: 0x00163F2C File Offset: 0x0016212C
	internal virtual void GenerateSliderEvents()
	{
		double num = (this.gclass1095_0.gclass1051_0.int_6 < 8) ? this.gclass1095_0.double_0 : (this.gclass1095_0.double_0 / (double)this.gclass1095_0.gclass1051_0.method_88((double)this.int_0));
		double num2 = this.gclass1095_0.GetSliderVelocityAt(this.int_0) / 1000.0;
		double num3 = ((double)this.int_0 + (double)this.method_20() * this.double_0 / num2 - (double)this.int_0) / (double)this.method_20();
		foreach (GStruct125 gstruct in GClass1111.smethod_0((double)this.int_0, num3, num2, num, this.double_0, this.method_20()))
		{
			GStruct84 gstruct84_ = this.method_26(gstruct.double_2);
			switch (gstruct.genum166_0)
			{
			case (GEnum166)0:
			{
				List<GClass1105> list = this.method_22();
				GClass1110 gclass = new GClass1110(this);
				gclass.method_0(gstruct.int_0);
				gclass.method_1(gstruct.double_1);
				gclass.SetTime(gstruct.double_0);
				gclass.SetPosition(this.gstruct84_0 + gstruct84_);
				list.Add(gclass);
				break;
			}
			case (GEnum166)2:
			{
				List<GClass1105> list2 = this.method_22();
				GClass1107 gclass2 = new GClass1107(this);
				gclass2.SetTime(gstruct.double_0);
				gclass2.SetPosition(this.gstruct84_0);
				list2.Add(gclass2);
				break;
			}
			case (GEnum166)3:
			{
				List<GClass1105> list3 = this.method_22();
				GClass1109 gclass3 = new GClass1109(this);
				gclass3.method_0(gstruct.int_0);
				gclass3.SetTime(gstruct.double_0);
				gclass3.SetPosition(this.GetEndPosition());
				list3.Add(gclass3);
				break;
			}
			case (GEnum166)4:
			{
				List<GClass1105> list4 = this.method_22();
				GClass1108 gclass4 = new GClass1108(this);
				gclass4.method_0(gstruct.int_0);
				gclass4.SetTime((double)this.int_0 + (double)(gstruct.int_0 + 1) * num3);
				gclass4.SetPosition(this.gstruct84_0 + gstruct84_);
				list4.Add(gclass4);
				break;
			}
			}
		}
	}

	// Token: 0x06003592 RID: 13714 RVA: 0x0002796C File Offset: 0x00025B6C
	internal int method_27(float float_1)
	{
		return (int)((double)this.int_0 + (double)float_1 / this.double_4 * 1000.0);
	}

	// Token: 0x06003593 RID: 13715 RVA: 0x0016417C File Offset: 0x0016237C
	public override GStruct84 GetPositionAtTime(int int_23)
	{
		if (this.list_6 == null)
		{
			this.RebuildPathAndTiming(true);
		}
		if (int_23 >= this.int_0 && int_23 <= this.int_1)
		{
			float num = (float)(int_23 - this.int_0) / ((float)base.GetDuration() / (float)this.int_2);
			num = ((num % 2f < 1f) ? (num % 1f) : (1f - num % 1f));
			float float_ = (float)(this.double_0 * (double)num);
			return this.method_28(float_);
		}
		return base.GetPositionAtTime(int_23);
	}

	// Token: 0x06003594 RID: 13716 RVA: 0x00164204 File Offset: 0x00162404
	internal GStruct84 method_28(float float_1)
	{
		if (this.list_6 == null || this.list_7 == null)
		{
			this.RebuildPathAndTiming(true);
		}
		if (this.list_6 == null || this.list_7 == null || this.list_6.Count == 0 || this.list_7.Count == 0)
		{
			return this.gstruct84_0;
		}
		if (float_1 == 0f)
		{
			return this.list_6[0].gstruct84_0;
		}
		double num = this.list_7[this.list_7.Count - 1];
		if ((double)float_1 >= num)
		{
			return this.list_6[this.list_6.Count - 1].gstruct84_1;
		}
		int num2 = this.list_7.BinarySearch((double)float_1);
		if (num2 < 0)
		{
			num2 = Math.Min(~num2, this.list_7.Count - 1);
		}
		double num3 = this.list_7[num2];
		double num4 = (num2 == 0) ? 0.0 : this.list_7[num2 - 1];
		GStruct84 gstruct = this.list_6[num2].gstruct84_0;
		if (num3 != num4)
		{
			gstruct += (this.list_6[num2].gstruct84_1 - this.list_6[num2].gstruct84_0) * (float)(((double)float_1 - num4) / (num3 - num4));
		}
		return gstruct;
	}

	// Token: 0x06003595 RID: 13717 RVA: 0x00164364 File Offset: 0x00162564
	internal bool method_29()
	{
		GClass1058.GClass975 gclass = new GClass1058.GClass975();
		gclass.gclass1058_0 = this;
		if (this.list_6 != null && this.list_7 != null)
		{
			float num = this.gclass1095_0.float_0;
			gclass.float_0 = this.gclass1095_0.float_0 * 4f;
			gclass.int_0 = 0;
			while (gclass.int_0 < this.list_6.Count)
			{
				GStruct84 gstruct84_ = this.list_6[gclass.int_0].gstruct84_1;
				int num2 = this.list_7.FindLastIndex(new Predicate<double>(gclass.method_0));
				int num3 = Math.Max(0, num2);
				int num4 = gclass.int_0;
				while (num4 >= num3 && GStruct84.Distance(gstruct84_, this.list_6[num4].gstruct84_0) < num)
				{
					num4--;
				}
				if (num4 + 1 == num2)
				{
					return true;
				}
				gclass.int_0++;
			}
			return false;
		}
		return false;
	}

	// Token: 0x06003596 RID: 13718 RVA: 0x00164460 File Offset: 0x00162660
	internal override void PrepareRendering()
	{
		GClass1058.GClass976 gclass = new GClass1058.GClass976();
		gclass.gclass1058_0 = this;
		double num;
		double num2;
		bool flag = this.method_33(out num, out num2);
		if (GClass1187.bool_2 || (this.gclass1360_2 != null && this.gclass1360_2.GetTexture() != null && !GClass1187.bool_4 && !GClass1486.gclass1491_108.method_0() && !flag))
		{
			return;
		}
		if (!this.IsActive() || this.list_6 == null)
		{
			this.method_32();
			this.method_31();
			return;
		}
		float num3 = (!GClass1058.smethod_3() || this.bool_10 || base.method_2()) ? 1f : Math.Min(1f, (float)(GClass1519.int_4 - (this.int_0 - this.gclass1095_0.int_0)) / ((float)this.gclass1095_0.int_0 / 3f));
		bool flag2 = flag && num == this.double_5 && num2 == this.double_6;
		if (((!flag && this.double_6 < 0.0) || flag2) && this.float_0 == num3 && (this.gstruct84_0 == this.gstruct84_3 || !this.bool_8) && this.gclass1360_2 != null && this.gclass1360_2.GetTexture() != null && !this.gclass1360_2.GetTexture().method_4())
		{
			return;
		}
		if (flag2 && num2 <= num)
		{
			return;
		}
		this.double_5 = (flag ? num : -1.0);
		this.double_6 = (flag ? num2 : -1.0);
		this.gstruct84_3 = this.gstruct84_0;
		this.method_32();
		this.float_0 = num3;
		List<GClass1612> list = new List<GClass1612>();
		if (flag)
		{
			this.method_34(num, num2, list);
			this.int_16 = 0;
			if (list.Count == 0)
			{
				return;
			}
		}
		else
		{
			int num4 = 0;
			bool flag3 = false;
			gclass.double_0 = (double)num3 * this.double_0;
			int num5 = (num3 >= 1f) ? this.list_6.Count : (this.list_7.FindIndex(new Predicate<double>(gclass.method_0)) + 1);
			if (num5 == 0)
			{
				num5 = this.list_6.Count;
			}
			float num6 = (num3 >= 1f) ? 0f : ((float)gclass.double_0 - ((num5 == 1) ? 0f : ((float)this.list_7[num5 - 2])));
			GClass1187.gclass1387_0.method_16(this.gstruct84_0);
			GClass1187.gclass1387_0.method_16(this.GetCurrentPosition());
			int i = this.int_16;
			while (i < num5)
			{
				if (!flag3)
				{
					num4 = i;
				}
				bool flag4 = i == num5 - 1;
				int num7 = this.list_6[i].bool_1 ? 32 : 6;
				if (GStruct84.Distance(this.list_6[num4].gstruct84_0, this.list_6[i].gstruct84_1) > (float)num7 || flag4 || this.list_6[i].bool_0)
				{
					goto IL_2F7;
				}
				if (i == num5 - 2)
				{
					goto IL_2F7;
				}
				flag3 = true;
				IL_3EF:
				i++;
				continue;
				IL_2F7:
				if (flag4 && num6 > 0f)
				{
					GClass1612 gclass2 = new GClass1612(this.list_6[num4].gstruct84_0, this.list_6[i].gstruct84_1);
					gclass2.gstruct84_1 = gclass2.gstruct84_0 + GStruct84.Normalize(gclass2.gstruct84_1 - gclass2.gstruct84_0) * num6;
					GClass1187.gclass1387_0.method_19(ref gclass2);
					if (num3 >= 1f)
					{
					}
					list.Add(gclass2);
				}
				else if (num4 == i)
				{
					GClass1612 item = GClass1187.gclass1387_0.method_20(this.list_6[i]);
					list.Add(item);
				}
				else
				{
					GClass1612 item2 = GClass1187.gclass1387_0.method_20(new GClass1612(this.list_6[num4].gstruct84_0, this.list_6[i].gstruct84_1));
					list.Add(item2);
				}
				flag3 = false;
				goto IL_3EF;
			}
			this.int_16 = num5;
			if (num5 == 0)
			{
				return;
			}
		}
		int num8 = 0;
		int num9 = 0;
		float num10 = this.gclass1095_0.float_0 * GClass1187.gclass1387_0.method_8();
		int count = list.Count;
		int num11;
		int num12;
		if (count > 0)
		{
			GStruct84 gstruct84_ = list[0].gstruct84_0;
			GStruct84 gstruct84_2 = list[0].gstruct84_0;
			for (int j = 0; j < count; j++)
			{
				GClass1612 gclass3 = list[j];
				if (gclass3.gstruct84_1.X < gstruct84_.X)
				{
					gstruct84_.X = gclass3.gstruct84_1.X;
				}
				else if (gclass3.gstruct84_1.X > gstruct84_2.X)
				{
					gstruct84_2.X = gclass3.gstruct84_1.X;
				}
				if (gclass3.gstruct84_1.Y < gstruct84_.Y)
				{
					gstruct84_.Y = gclass3.gstruct84_1.Y;
				}
				else if (gclass3.gstruct84_1.Y > gstruct84_2.Y)
				{
					gstruct84_2.Y = gclass3.gstruct84_1.Y;
				}
			}
			num11 = (int)((double)(gstruct84_2.X - gstruct84_.X) + (double)num10 * 2.3);
			num12 = (int)((double)(gstruct84_2.Y - gstruct84_.Y) + (double)num10 * 2.3);
			num8 = (int)((double)gstruct84_.X - (double)num10 * 1.15);
			num9 = (int)((double)gstruct84_.Y - (double)num10 * 1.15);
		}
		else
		{
			num11 = (int)((double)num10 * 2.2);
			num12 = (int)((double)num10 * 2.2);
		}
		int num13 = num11;
		int num14 = num12;
		int num15 = num8;
		int num16 = num9;
		bool flag5 = GClass651.smethod_18("SliderTrackOverride", true).A > 0;
		GStruct88 gstruct88_ = (GClass1507.smethod_4().method_2() == GEnum149.Taiko) ? new GStruct88(252, 184, 6) : ((this.int_5 >= this.gclass1095_0.list_2.Count) ? new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue) : this.gclass1095_0.list_2[this.int_5]);
		int int_;
		if (flag5)
		{
			int_ = 0;
		}
		else if (this.gstruct88_0 == GStruct88.Gray && gstruct88_ != GStruct88.Gray)
		{
			gstruct88_ = GStruct88.Gray;
			int_ = -1;
		}
		else
		{
			int_ = this.int_5;
		}
		if (this.gclass1076_0.gclass1360_1.GetTexture() != null)
		{
			GClass1422.smethod_1(this.gclass1076_0.gclass1360_1.GetTexture().string_1 + "overlay", (GEnum199)7, null);
		}
		GClass1380 gclass4 = (this.list_4.Count > 0) ? this.list_4[0].gclass1360_1.GetTexture() : null;
		if (gclass4 != null)
		{
			GClass1422.smethod_1(gclass4.string_1 + "overlay", (GEnum199)7, null);
		}
		(float)(GClass1095.int_9 / 2) * GStruct84.One;
		new GStruct84(this.gclass1095_0.float_2, this.gclass1095_0.float_2);
		num13 = GClass1419.smethod_0(num13);
		num14 = GClass1419.smethod_0(num14);
		int num17 = Math.Max(-num16, 0);
		int num18 = Math.Max(-num15, 0);
		this.bool_8 = (num15 < 0 || num16 < 0);
		if (GClass1486.gclass1491_158)
		{
			return;
		}
		bool bool_ = GControl1.bool_6;
		GControl1.bool_6 = false;
		if (this.gclass1360_2.GetTexture() == null)
		{
			this.gclass1360_2.SetTexture((this.gclass1095_0.int_0 < 86400000 || GClass1058.bool_18) ? GClass1058.smethod_0() : this.method_30(num13, num14));
		}
		GClass1391 gclass5 = new GClass1391((GClass1420)this.gclass1360_2.GetTexture().gpuTexture, new RenderbufferInternalFormat?(33189));
		try
		{
			gclass5.method_5();
			Rectangle value = new Rectangle(num15 + num18, num16 + num14, num13, -(num14 - num17));
			GControl1.smethod_15(new Rectangle?(new Rectangle(0, 0, value.Width, -value.Height)));
			GControl1.smethod_16(new Rectangle?(value));
			if (base.method_2())
			{
				GClass651.ginterface50_0.DrawPath(list, null, this.gclass1095_0.float_0 * GClass1187.gclass1387_0.method_8(), int_, this.bool_15 ? new GStruct88(229, 44, 44) : new GStruct88(49, 151, byte.MaxValue));
			}
			else
			{
				GClass651.ginterface50_0.DrawPath(list, null, this.gclass1095_0.float_0 * GClass1187.gclass1387_0.method_8(), int_);
			}
			this.gclass1360_2.gstruct84_1 = new GStruct84((float)(num8 + num18), (float)(num9 + num17));
			List<GClass1360> list_ = this.list_2;
			if (list_ != null)
			{
				list_.ForEach(new Action<GClass1360>(gclass.method_1));
			}
		}
		finally
		{
			((IDisposable)gclass5).Dispose();
		}
		GControl1.bool_6 = bool_;
	}

	// Token: 0x06003597 RID: 13719 RVA: 0x00164D8C File Offset: 0x00162F8C
	private static GClass1380 smethod_0()
	{
		GClass1058.int_17++;
		Stack<GClass1380> obj = GClass1058.stack_0;
		GClass1380 result;
		lock (obj)
		{
			if (GClass1058.stack_0.Count == 0)
			{
				GClass1058.smethod_1();
			}
			result = GClass1058.stack_0.Pop();
		}
		return result;
	}

	// Token: 0x06003598 RID: 13720 RVA: 0x00164DF0 File Offset: 0x00162FF0
	private static void smethod_1()
	{
		GClass1380 gclass = new GClass1380(GClass1419.smethod_0(GClass1187.gclass1433_0.int_0), GClass1419.smethod_0(GClass1187.gclass1433_0.int_1))
		{
			string_1 = "sliderbody"
		};
		gclass.method_9();
		GClass1058.stack_0.Push(gclass);
	}

	// Token: 0x06003599 RID: 13721 RVA: 0x00164E40 File Offset: 0x00163040
	private static void smethod_2(GClass1380 gclass1380_1)
	{
		GClass1058.int_17--;
		if (gclass1380_1 == null)
		{
			return;
		}
		Stack<GClass1380> obj = GClass1058.stack_0;
		lock (obj)
		{
			GClass1058.stack_0.Push(gclass1380_1);
		}
	}

	// Token: 0x0600359A RID: 13722 RVA: 0x00164E94 File Offset: 0x00163094
	private GClass1380 method_30(int int_23, int int_24)
	{
		if (this.gclass1380_0 != null && (this.gclass1380_0.method_4() || this.gclass1380_0.method_0() != int_23 || this.gclass1380_0.method_1() != int_24))
		{
			this.method_31();
		}
		if (this.gclass1380_0 == null)
		{
			this.gclass1380_0 = new GClass1380(int_23, int_24)
			{
				string_1 = "sliderbody"
			};
		}
		return this.gclass1380_0;
	}

	// Token: 0x0600359B RID: 13723 RVA: 0x00164F00 File Offset: 0x00163100
	internal void method_31()
	{
		if (this.gclass1380_0 == null)
		{
			return;
		}
		if (this.gclass1360_2 != null && this.gclass1360_2.GetTexture() == this.gclass1380_0)
		{
			this.gclass1360_2.SetTexture(null);
		}
		this.gclass1380_0.Dispose();
		this.gclass1380_0 = null;
	}

	// Token: 0x0600359C RID: 13724 RVA: 0x00164F50 File Offset: 0x00163150
	internal void method_32()
	{
		if (this.gclass1360_2 != null && this.gclass1360_2.GetTexture() != null)
		{
			if (this.gclass1360_2.GetTexture() != this.gclass1380_0)
			{
				GClass1058.smethod_2(this.gclass1360_2.GetTexture());
			}
			this.gclass1360_2.SetTexture(null);
		}
		this.int_16 = 0;
		this.float_0 = 0f;
	}

	// Token: 0x0600359D RID: 13725 RVA: 0x00164FB4 File Offset: 0x001631B4
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		if (this.gclass1405_0 != null && gstruct88_1 != this.gstruct88_0)
		{
			this.gclass1076_0.SetComboColour(gstruct88_1);
			foreach (GClass1081 gclass in this.list_4)
			{
				gclass.SetComboColour(gstruct88_1);
			}
			this.method_32();
			this.gstruct88_0 = gstruct88_1;
			if ((this.gclass1362_0.GetTexture().genum199_0 == (GEnum199)1 || GClass651.gclass646_0.AllowSliderBallTint) && GClass1486.gclass1491_53)
			{
				this.gclass1362_0.gstruct88_0 = gstruct88_1;
			}
			base.SetComboColour(gstruct88_1);
			this.ApplyComboColourFade();
			return;
		}
	}

	// Token: 0x0600359E RID: 13726 RVA: 0x00165080 File Offset: 0x00163280
	private bool method_33(out double double_7, out double double_8)
	{
		double_7 = 0.0;
		double_8 = this.double_0;
		if (GClass1486.gclass1491_107.method_0() && GClass1187.genum113_1 != GEnum113.Edit && !this.bool_10 && !base.method_2())
		{
			GClass1051 gclass = GClass1507.smethod_4();
			if ((gclass == null || gclass.method_2() != GEnum149.Taiko) && this.int_2 > 0 && base.GetDuration() > 0)
			{
				int int_ = GClass1519.int_4;
				if (int_ < this.int_0)
				{
					return false;
				}
				if (int_ >= this.int_1)
				{
					double_8 = 0.0;
					return true;
				}
				double num = (double)(int_ - this.int_0) / ((double)base.GetDuration() / (double)this.int_2);
				int num2 = Math.Min(this.int_2 - 1, (int)Math.Floor(num));
				if (num2 < this.int_2 - 1)
				{
					return false;
				}
				double num3 = Math.Max(0.0, Math.Min(1.0, num - (double)num2));
				if (num2 % 2 == 0)
				{
					double_7 = num3 * this.double_0;
				}
				else
				{
					double_8 = (1.0 - num3) * this.double_0;
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600359F RID: 13727 RVA: 0x001651B0 File Offset: 0x001633B0
	private void method_34(double double_7, double double_8, List<GClass1612> list_13)
	{
		int num = 0;
		while (num < this.list_6.Count && num < this.list_7.Count)
		{
			double num2 = (num == 0) ? 0.0 : this.list_7[num - 1];
			double num3 = this.list_7[num];
			if (num3 > double_7 && num2 < double_8 && num3 > num2)
			{
				GStruct84 gstruct84_ = this.list_6[num].gstruct84_0;
				GStruct84 gstruct84_2 = this.list_6[num].gstruct84_1 - this.list_6[num].gstruct84_0;
				double num4 = num3 - num2;
				GClass1612 item = new GClass1612(gstruct84_ + gstruct84_2 * (float)(Math.Max(0.0, double_7 - num2) / num4), gstruct84_ + gstruct84_2 * (float)(Math.Min(num4, double_8 - num2) / num4));
				GClass1187.gclass1387_0.method_19(ref item);
				list_13.Add(item);
			}
			num++;
		}
	}

	// Token: 0x060035A0 RID: 13728 RVA: 0x0002798A File Offset: 0x00025B8A
	private static bool smethod_3()
	{
		return GClass1486.gclass1491_106 && (GClass1187.genum113_1 != GEnum113.Edit || GClass1486.gclass1491_66);
	}

	// Token: 0x060035A1 RID: 13729 RVA: 0x001652C4 File Offset: 0x001634C4
	internal override void SetHitSound(GEnum223 genum223_1, bool bool_19, bool bool_20)
	{
		if (bool_20)
		{
			if (this.method_9())
			{
				this.method_40();
				this.method_35(genum223_1, bool_19, true);
			}
			return;
		}
		if (this.method_10())
		{
			this.method_40();
		}
		else if (!this.bool_14)
		{
			this.method_35(genum223_1, bool_19, false);
		}
		base.SetHitSound(genum223_1, bool_19, false);
	}

	// Token: 0x060035A2 RID: 13730 RVA: 0x00165318 File Offset: 0x00163518
	private void method_35(GEnum223 genum223_1, bool bool_19, bool bool_20)
	{
		for (int i = 0; i < this.method_8().Count; i++)
		{
			if (this.method_8()[i].method_2() || !bool_20)
			{
				this.method_36(genum223_1, bool_19, i);
			}
		}
	}

	// Token: 0x060035A3 RID: 13731 RVA: 0x000279AE File Offset: 0x00025BAE
	private void method_36(GEnum223 genum223_1, bool bool_19, int int_23)
	{
		this.list_10[int_23] = (bool_19 ? (this.list_10[int_23] | genum223_1) : (this.list_10[int_23] ^ genum223_1));
	}

	// Token: 0x060035A4 RID: 13732 RVA: 0x000279DD File Offset: 0x00025BDD
	internal override void PlayHitSound()
	{
		this.method_37(false, (GClass1519.int_4 > this.int_0 + base.GetDuration() / 2) ? (this.list_10.Count - 1) : 0);
	}

	// Token: 0x060035A5 RID: 13733 RVA: 0x00027A0C File Offset: 0x00025C0C
	protected override float GetSamplePan()
	{
		return (this.gclass1362_0.gstruct84_1.X / 512f - 0.5f) * 0.8f;
	}

	// Token: 0x060035A6 RID: 13734 RVA: 0x0016535C File Offset: 0x0016355C
	internal void method_37(bool bool_19, int int_23)
	{
		if (GClass1519.int_4 <= this.int_1)
		{
			this.method_39();
		}
		if (bool_19)
		{
			GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)(this.list_9[int_23] + 2));
			GEnum225 genum = (this.genum225_0 == GEnum225.None) ? gclass.genum225_0 : this.genum225_0;
			GClass1519.smethod_32(new GStruct146(this.genum223_0, genum, gclass.genum224_0, gclass.int_0, (this.genum225_1 == GEnum225.None) ? genum : this.genum225_1), this.GetSamplePan());
			return;
		}
		GStruct146 gstruct146_ = this.method_38(int_23);
		GClass1095.smethod_9(gstruct146_);
		GClass1519.smethod_29(gstruct146_, this.GetSamplePan(), true);
	}

	// Token: 0x060035A7 RID: 13735 RVA: 0x00165404 File Offset: 0x00163604
	internal GStruct146 method_38(int int_23)
	{
		GClass1539 gclass;
		GEnum223 genum223_;
		GEnum225 genum;
		GEnum225 genum2;
		if (int_23 == 0)
		{
			gclass = this.gclass1095_0.gclass1051_0.method_89((double)(this.int_0 + 5));
			if (!this.bool_14)
			{
				genum223_ = ((this.list_10.Count != 0) ? this.list_10[0] : this.genum223_0);
				genum = ((this.list_11.Count == 0 || (this.gclass1095_0.gclass1051_0.int_6 < 14 && this.list_11[0] == GEnum225.None)) ? this.genum225_0 : this.list_11[0]);
				genum2 = ((this.list_12.Count != 0) ? this.list_12[0] : this.genum225_1);
			}
			else
			{
				genum223_ = this.genum223_0;
				genum = this.genum225_0;
				genum2 = this.genum225_1;
			}
		}
		else
		{
			GClass1539 gclass2;
			if (int_23 < this.int_2)
			{
				if (int_23 != -1)
				{
					gclass2 = this.gclass1095_0.gclass1051_0.method_89((double)(this.list_8[int_23 - 1] + 5));
					goto IL_11F;
				}
			}
			gclass2 = this.gclass1095_0.gclass1051_0.method_89((double)(this.int_1 + 5));
			IL_11F:
			gclass = gclass2;
			if (!this.bool_14)
			{
				genum223_ = ((int_23 < this.list_10.Count) ? this.list_10[int_23] : this.genum223_0);
				genum = ((int_23 < this.list_11.Count) ? this.list_11[int_23] : this.genum225_0);
				genum2 = ((int_23 < this.list_12.Count) ? this.list_12[int_23] : this.genum225_1);
			}
			else
			{
				genum223_ = this.genum223_0;
				genum = this.genum225_0;
				genum2 = this.genum225_1;
			}
		}
		GEnum224 genum224_;
		int int_24;
		if (gclass != null)
		{
			if (genum == GEnum225.None)
			{
				genum = gclass.genum225_0;
			}
			genum224_ = gclass.genum224_0;
			int_24 = gclass.int_0;
		}
		else
		{
			if (genum == GEnum225.None)
			{
				genum = GEnum225.Normal;
			}
			genum224_ = GEnum224.Default;
			int_24 = 100;
		}
		if (genum2 == GEnum225.None)
		{
			genum2 = genum;
		}
		return GStruct146.smethod_0(genum223_, genum, genum224_, int_24, genum2);
	}

	// Token: 0x060035A8 RID: 13736 RVA: 0x001655F8 File Offset: 0x001637F8
	internal void method_39()
	{
		GEnum225 genum225_ = GEnum225.None;
		GEnum225 genum225_2 = GEnum225.None;
		if (this.gclass1095_0.gclass1051_0.int_6 >= 14)
		{
			genum225_ = this.genum225_0;
			genum225_2 = this.genum225_1;
		}
		GClass1519.smethod_30(this.genum223_0, genum225_, genum225_2, GClass651.gclass646_0.LayeredHitSounds, new float?(this.GetSamplePan() * 0.4f));
	}

	// Token: 0x060035A9 RID: 13737 RVA: 0x00027A30 File Offset: 0x00025C30
	internal override void StopHitSounds()
	{
		GClass1519.smethod_33();
	}

	// Token: 0x060035AA RID: 13738 RVA: 0x00165654 File Offset: 0x00163854
	internal void method_40()
	{
		if (this.bool_14)
		{
			for (int i = 0; i < this.int_2 + 1; i++)
			{
				this.list_10.Add(this.genum223_0);
				this.list_11.Add(this.genum225_0);
				this.list_12.Add(this.genum225_1);
			}
			this.bool_14 = false;
		}
	}

	// Token: 0x060035AB RID: 13739 RVA: 0x00027A37 File Offset: 0x00025C37
	internal void method_41()
	{
		this.bool_14 = true;
		this.genum225_0 = GEnum225.None;
		this.genum225_1 = GEnum225.None;
		this.list_10.Clear();
		this.list_11.Clear();
		this.list_12.Clear();
	}

	// Token: 0x060035AC RID: 13740 RVA: 0x001656B8 File Offset: 0x001638B8
	internal void method_42()
	{
		if (this.bool_14)
		{
			return;
		}
		int num = this.method_8().Count - this.list_11.Count;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				this.list_10.Add(this.genum223_0);
				this.list_11.Add(this.genum225_0);
				this.list_12.Add(this.genum225_1);
			}
		}
		else if (num < 0)
		{
			num *= -1;
			for (int j = 0; j < num; j++)
			{
				this.list_10.RemoveAt(this.list_10.Count - 1);
				this.list_11.RemoveAt(this.list_11.Count - 1);
				this.list_12.RemoveAt(this.list_12.Count - 1);
			}
		}
		if (this.genum225_0 == GEnum225.None && this.genum225_1 == GEnum225.None)
		{
			int k = 0;
			while (k < this.list_11.Count)
			{
				if (this.list_10[k] == this.genum223_0 && this.list_11[k] == this.genum225_0)
				{
					if (this.list_12[k] == this.genum225_1)
					{
						k++;
						continue;
					}
				}
				return;
			}
			this.method_41();
			return;
		}
	}

	// Token: 0x060035AD RID: 13741 RVA: 0x00027A6F File Offset: 0x00025C6F
	[CompilerGenerated]
	internal override GStruct84 GetCurrentPosition()
	{
		return this.gstruct84_5;
	}

	// Token: 0x060035AE RID: 13742 RVA: 0x00027A77 File Offset: 0x00025C77
	[CompilerGenerated]
	internal override void SetCurrentPosition(GStruct84 gstruct84_6)
	{
		this.gstruct84_5 = gstruct84_6;
	}

	// Token: 0x060035AF RID: 13743 RVA: 0x00027A80 File Offset: 0x00025C80
	internal virtual bool IsHeadJudged()
	{
		return this.gclass1076_0.bool_1;
	}

	// Token: 0x060035B0 RID: 13744 RVA: 0x001657F4 File Offset: 0x001639F4
	internal virtual GEnum162 JudgeHead()
	{
		if (GClass1328.bool_8 || GClass1328.bool_23)
		{
			this.mouseButtons_0 = (GClass1328.bool_8 ? MouseButtons.Left : (GClass1328.bool_23 ? MouseButtons.Right : GClass1340.mouseButtons_2));
		}
		return this.gclass1076_0.GetOrCalculateJudgement();
	}

	// Token: 0x060035B1 RID: 13745 RVA: 0x00165844 File Offset: 0x00163A44
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		this.StopHitSounds();
		if (this.gclass1076_0.genum162_0 > (GEnum162)0)
		{
			this.int_19++;
		}
		double num = (double)this.int_19 / (double)(this.list_9.Count + 1);
		if (num > 0.0)
		{
			this.PlayHitSound();
		}
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null)
		{
			if (num == 1.0 && this.gclass1076_0.genum162_0 == (GEnum162)1024)
			{
				return (GEnum162)1024;
			}
			if (num >= 0.5 && this.gclass1076_0.genum162_0 >= (GEnum162)512)
			{
				return (GEnum162)512;
			}
			if (num > 0.0)
			{
				return (GEnum162)256;
			}
		}
		else
		{
			if (num == 1.0)
			{
				return (GEnum162)1024;
			}
			if (num >= 0.5)
			{
				return (GEnum162)512;
			}
			if (num > 0.0)
			{
				return (GEnum162)256;
			}
		}
		return (GEnum162)(-131072);
	}

	// Token: 0x060035B2 RID: 13746 RVA: 0x0016594C File Offset: 0x00163B4C
	internal void method_43()
	{
		this.int_20 = GClass1519.int_4;
		this.gclass1362_1.list_0.RemoveAll(new Predicate<GClass1413>(GClass1058.GClass973.Instance.method_5));
		int num = (GClass1187.genum113_1 != GEnum113.Edit) ? Math.Max(GClass1519.int_4, this.int_0) : this.int_0;
		this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num, Math.Min(this.int_1, num + 60), (GEnum264)0));
		this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Scale, 0.5f, 1f, num, Math.Min(this.int_1, num + 180), (GEnum264)1));
		this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_1, this.int_1 + 200, (GEnum264)2));
		this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 0.8f, this.int_1, this.int_1 + 200, (GEnum264)1));
		int count = this.list_9.Count;
		int num2 = 200;
		int num3 = (count > 1) ? Math.Min(num2, this.list_9[1] - this.list_9[0]) : num2;
		float float_ = 1.1f - (float)num3 / (float)num2 * 0.1f;
		if (count > 0)
		{
			foreach (int num4 in this.list_9.GetRange(0, count - 1))
			{
				this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Scale, 1.1f, float_, num4, Math.Min(this.int_1, num4 + num3), (GEnum264)0));
			}
		}
		this.list_4.ForEach(new Action<GClass1081>(GClass1058.GClass973.Instance.method_6));
		this.bool_16 = true;
	}

	// Token: 0x060035B3 RID: 13747 RVA: 0x00165B60 File Offset: 0x00163D60
	internal void method_44()
	{
		if (!this.bool_16)
		{
			return;
		}
		this.gclass1362_1.list_0.RemoveAll(new Predicate<GClass1413>(GClass1058.GClass973.Instance.method_7));
		int num = this.int_1;
		foreach (int num2 in this.list_9)
		{
			if (num2 > GClass1519.int_4)
			{
				num = num2;
				break;
			}
		}
		this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num - 100, num, (GEnum264)0));
		this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 2f, num - 100, num, (GEnum264)0));
		if (!this.bool_1)
		{
			this.list_4.ForEach(delegate(GClass1081 gclass1081_0)
			{
				gclass1081_0.ResetJudgementState();
			});
		}
		this.bool_16 = false;
	}

	// Token: 0x060035B4 RID: 13748 RVA: 0x00165C70 File Offset: 0x00163E70
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_6)
	{
		if (!this.bool_1 && GClass1519.int_4 >= this.int_0)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = GClass1340.bool_2 && (GClass1340.mouseButtons_0 != (MouseButtons.Left | MouseButtons.Right) || GClass1340.mouseButtons_1 != GClass1340.mouseButtons_2);
			if (GClass1340.bool_2)
			{
				if (this.mouseButtons_0 != MouseButtons.None && (GClass1340.mouseButtons_2 == (MouseButtons.Left | MouseButtons.Right) || !flag3))
				{
					if ((GClass1340.mouseButtons_2 & this.mouseButtons_0) > MouseButtons.None)
					{
						flag2 = true;
					}
				}
				else
				{
					this.mouseButtons_0 = (GClass1328.bool_8 ? MouseButtons.Left : (GClass1328.bool_23 ? MouseButtons.Right : GClass1340.mouseButtons_2));
					flag2 = true;
				}
			}
			else
			{
				this.mouseButtons_0 = MouseButtons.None;
			}
			if (flag2 | (flag3 | GClass567.bool_10))
			{
				GClass1058.GClass977 gclass = new GClass1058.GClass977();
				float num = this.bool_16 ? (this.gclass1095_0.float_0 * 2.4f) : this.gclass1095_0.float_0;
				gclass.int_0 = GClass1519.int_4 - ((!(GClass1328.ginterface60_0 is GClass1602) || GClass1328.smethod_24()) ? 0 : GClass1486.gclass1493_21);
				GClass1413 gclass2 = this.gclass1362_0.list_0.Find(new Predicate<GClass1413>(gclass.method_0));
				if (gclass2 == null && gclass.int_0 > this.gclass1362_0.list_0[this.gclass1362_0.list_0.Count - 1].int_1)
				{
					gclass2 = this.gclass1362_0.list_0[this.gclass1362_0.list_0.Count - 1];
				}
				if (GClass1328.ginterface60_0 is GClass1602 && !GClass1328.smethod_24() && gclass2 == null && gclass.int_0 < this.int_0 && GClass1519.int_4 >= this.int_0)
				{
					gclass2 = this.gclass1362_0.list_0[0];
				}
				if (gclass2 != null)
				{
					GStruct84 gstruct84_7 = (gclass2.int_1 != gclass2.int_0) ? (gclass2.gstruct84_0 + (gclass2.gstruct84_1 - gclass2.gstruct84_0) * (1f - (float)(gclass2.int_1 - gclass.int_0) / (float)(gclass2.int_1 - gclass2.int_0))) : gclass2.gstruct84_1;
					flag = (GStruct84.DistanceSquared(GClass1187.gclass1387_0.method_13(gstruct84_6), gstruct84_7) < num * num);
				}
			}
			if (flag && !this.bool_16)
			{
				this.method_43();
			}
			GEnum162 result = (GEnum162)0;
			int num2 = 0;
			while (num2 < this.list_9.Count && this.list_9[num2] <= GClass1519.int_4)
			{
				num2++;
			}
			if (this.int_19 + this.int_22 < num2)
			{
				int num3 = this.int_19 + this.int_22;
				if (flag && this.int_20 <= this.list_9[num3])
				{
					this.int_19++;
					this.bool_17[num3] = true;
					result = ((this.list_9.Count == num2) ? ((GEnum162)128) : ((num2 % (this.list_9.Count / this.int_2) != 0) ? ((GEnum162)8) : ((GEnum162)64)));
				}
				else
				{
					this.int_22++;
					this.bool_17[num3] = false;
					result = ((this.int_19 + this.int_22 != this.list_9.Count) ? ((GEnum162)(-262144)) : ((GEnum162)(-524288)));
				}
			}
			if (!flag && this.bool_16 && this.int_19 + this.int_22 < this.list_9.Count)
			{
				this.method_44();
			}
			return result;
		}
		return (GEnum162)0;
	}

	// Token: 0x040027A4 RID: 10148
	private int int_15;

	// Token: 0x040027A5 RID: 10149
	private List<GClass1105> list_3 = new List<GClass1105>();

	// Token: 0x040027A6 RID: 10150
	internal readonly GClass1362 gclass1362_0;

	// Token: 0x040027A7 RID: 10151
	internal readonly GClass1360 gclass1360_0;

	// Token: 0x040027A8 RID: 10152
	internal readonly GClass1360 gclass1360_1;

	// Token: 0x040027A9 RID: 10153
	internal readonly List<GClass1081> list_4;

	// Token: 0x040027AA RID: 10154
	internal readonly GClass1362 gclass1362_1;

	// Token: 0x040027AB RID: 10155
	protected GClass1405 gclass1405_0;

	// Token: 0x040027AC RID: 10156
	internal GEnum167 genum167_0;

	// Token: 0x040027AD RID: 10157
	private int int_16;

	// Token: 0x040027AE RID: 10158
	internal GClass1360 gclass1360_2;

	// Token: 0x040027AF RID: 10159
	internal List<GStruct84> list_5;

	// Token: 0x040027B0 RID: 10160
	internal List<GClass1612> list_6;

	// Token: 0x040027B1 RID: 10161
	internal double double_3;

	// Token: 0x040027B2 RID: 10162
	internal List<double> list_7;

	// Token: 0x040027B3 RID: 10163
	internal GClass1076 gclass1076_0;

	// Token: 0x040027B4 RID: 10164
	private GStruct84 gstruct84_2;

	// Token: 0x040027B5 RID: 10165
	private GStruct84 gstruct84_3;

	// Token: 0x040027B6 RID: 10166
	private bool bool_8;

	// Token: 0x040027B7 RID: 10167
	internal bool bool_9;

	// Token: 0x040027B8 RID: 10168
	internal GEnum167 genum167_1;

	// Token: 0x040027B9 RID: 10169
	private float float_0;

	// Token: 0x040027BA RID: 10170
	private static Stack<GClass1380> stack_0 = new Stack<GClass1380>();

	// Token: 0x040027BB RID: 10171
	private static int int_17;

	// Token: 0x040027BC RID: 10172
	internal bool bool_10;

	// Token: 0x040027BD RID: 10173
	private bool bool_11;

	// Token: 0x040027BE RID: 10174
	private GStruct84 gstruct84_4;

	// Token: 0x040027BF RID: 10175
	internal bool bool_12;

	// Token: 0x040027C0 RID: 10176
	private bool bool_13;

	// Token: 0x040027C1 RID: 10177
	private int int_18;

	// Token: 0x040027C2 RID: 10178
	internal bool bool_14 = true;

	// Token: 0x040027C3 RID: 10179
	private bool bool_15;

	// Token: 0x040027C4 RID: 10180
	private MouseButtons mouseButtons_0;

	// Token: 0x040027C5 RID: 10181
	internal int int_19;

	// Token: 0x040027C6 RID: 10182
	private int int_20;

	// Token: 0x040027C7 RID: 10183
	internal bool bool_16;

	// Token: 0x040027C8 RID: 10184
	private int int_21;

	// Token: 0x040027C9 RID: 10185
	internal int int_22;

	// Token: 0x040027CA RID: 10186
	internal bool[] bool_17;

	// Token: 0x040027CB RID: 10187
	internal List<int> list_8 = new List<int>();

	// Token: 0x040027CC RID: 10188
	internal List<int> list_9 = new List<int>();

	// Token: 0x040027CD RID: 10189
	public List<GEnum223> list_10 = new List<GEnum223>();

	// Token: 0x040027CE RID: 10190
	public List<GEnum225> list_11 = new List<GEnum225>();

	// Token: 0x040027CF RID: 10191
	public List<GEnum225> list_12 = new List<GEnum225>();

	// Token: 0x040027D0 RID: 10192
	internal double double_4;

	// Token: 0x040027D1 RID: 10193
	private GStruct84 gstruct84_5;

	// Token: 0x040027D2 RID: 10194
	private double double_5 = -1.0;

	// Token: 0x040027D3 RID: 10195
	private double double_6 = -1.0;

	// Token: 0x040027D4 RID: 10196
	internal static bool bool_18;

	// Token: 0x040027D5 RID: 10197
	private GClass1380 gclass1380_0;

	// Token: 0x02000716 RID: 1814
	[Attribute2]
	[Serializable]
	public sealed class GClass973
	{
		// Token: 0x060035B6 RID: 13750 RVA: 0x00026DAA File Offset: 0x00024FAA
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_12();
		}

		// Token: 0x060035B7 RID: 13751 RVA: 0x00020D2D File Offset: 0x0001EF2D
		internal bool method_1(GClass1076 gclass1076_0)
		{
			return gclass1076_0.method_2();
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x00027AA8 File Offset: 0x00025CA8
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade && gclass1413_0.float_1 == 0f;
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x00166010 File Offset: 0x00164210
		internal void method_3()
		{
			while (GClass1058.stack_0.Count > 0)
			{
				GClass1058.stack_0.Pop().Dispose();
			}
			GClass1058.stack_0.Clear();
			for (int i = 0; i < 8; i++)
			{
				GClass1058.smethod_1();
			}
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x00027AC2 File Offset: 0x00025CC2
		internal void method_4(GClass1076 gclass1076_0)
		{
			gclass1076_0.method_3(false);
			gclass1076_0.OnDeselected();
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x00027AD1 File Offset: 0x00025CD1
		internal bool method_5(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 != GEnum201.Movement;
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x00027ADF File Offset: 0x00025CDF
		internal void method_6(GClass1081 gclass1081_0)
		{
			gclass1081_0.ApplyJudgementAnimation(true);
		}

		// Token: 0x060035BD RID: 13757 RVA: 0x00027AD1 File Offset: 0x00025CD1
		internal bool method_7(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 != GEnum201.Movement;
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x00027AE8 File Offset: 0x00025CE8
		internal void method_8(GClass1081 gclass1081_0)
		{
			gclass1081_0.ResetJudgementState();
		}

		// Token: 0x040027D6 RID: 10198
		public static readonly GClass1058.GClass973 Instance = new GClass1058.GClass973();

		// Token: 0x040027D7 RID: 10199
		public static Action<GClass1360> action;

		// Token: 0x040027D8 RID: 10200
		public static Predicate<GClass1076> predicate;

		// Token: 0x040027D9 RID: 10201
		public static Predicate<GClass1413> predicate2;

		// Token: 0x040027DA RID: 10202
		public static Action<GClass1076> action2;

		// Token: 0x040027DB RID: 10203
		public static Predicate<GClass1413> predicate3;

		// Token: 0x040027DC RID: 10204
		public static Action<GClass1081> action3;

		// Token: 0x040027DD RID: 10205
		public static Predicate<GClass1413> predicate4;

		// Token: 0x040027DE RID: 10206
		public static Action<GClass1081> action4;
	}

	// Token: 0x02000717 RID: 1815
	[Attribute2]
	public sealed class GClass974
	{
		// Token: 0x060035C1 RID: 13761 RVA: 0x00027AFC File Offset: 0x00025CFC
		internal void method_0(GClass1081 gclass1081_0)
		{
			gclass1081_0.SetPosition(gclass1081_0.gstruct84_0 + this.gstruct84_0, false);
		}

		// Token: 0x040027DF RID: 10207
		public GStruct84 gstruct84_0;
	}

	// Token: 0x02000718 RID: 1816
	[Attribute2]
	public sealed class GClass975
	{
		// Token: 0x060035C3 RID: 13763 RVA: 0x00027B16 File Offset: 0x00025D16
		internal bool method_0(double double_0)
		{
			return double_0 < this.gclass1058_0.list_7[this.int_0] - (double)this.float_0;
		}

		// Token: 0x040027E0 RID: 10208
		public GClass1058 gclass1058_0;

		// Token: 0x040027E1 RID: 10209
		public float float_0;

		// Token: 0x040027E2 RID: 10210
		public int int_0;
	}

	// Token: 0x02000719 RID: 1817
	[Attribute2]
	public sealed class GClass976
	{
		// Token: 0x060035C5 RID: 13765 RVA: 0x00027B39 File Offset: 0x00025D39
		internal bool method_0(double double_1)
		{
			return double_1 > this.double_0;
		}

		// Token: 0x060035C6 RID: 13766 RVA: 0x00027B44 File Offset: 0x00025D44
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.gstruct84_1 = this.gclass1058_0.gclass1360_2.gstruct84_1;
			gclass1360_0.SetTexture(this.gclass1058_0.gclass1360_2.GetTexture());
		}

		// Token: 0x040027E3 RID: 10211
		public double double_0;

		// Token: 0x040027E4 RID: 10212
		public GClass1058 gclass1058_0;
	}

	// Token: 0x0200071A RID: 1818
	[Attribute2]
	public sealed class GClass977
	{
		// Token: 0x060035C8 RID: 13768 RVA: 0x00027B72 File Offset: 0x00025D72
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 <= this.int_0 && gclass1413_0.int_1 >= this.int_0;
		}

		// Token: 0x040027E5 RID: 10213
		public int int_0;
	}
}
