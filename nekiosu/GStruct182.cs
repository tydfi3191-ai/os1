using System;
using System.Drawing;
using System.Globalization;

// Token: 0x02000C6C RID: 3180
[Serializable]
public struct GStruct182
{
	// Token: 0x060054D5 RID: 21717 RVA: 0x0003A2CA File Offset: 0x000384CA
	public GStruct182(float float_0, float float_1, float float_2, float float_3)
	{
		this.X = float_0;
		this.Y = float_1;
		this.Width = float_2;
		this.Height = float_3;
	}

	// Token: 0x060054D6 RID: 21718 RVA: 0x0003A2E9 File Offset: 0x000384E9
	public GStruct182(PointF pointF_0, SizeF sizeF_0)
	{
		this.X = pointF_0.X;
		this.Y = pointF_0.Y;
		this.Width = sizeF_0.Width;
		this.Height = sizeF_0.Height;
	}

	// Token: 0x060054D8 RID: 21720 RVA: 0x0003A32C File Offset: 0x0003852C
	public static GStruct182 smethod_0(float float_0, float float_1, float float_2, float float_3)
	{
		return new GStruct182(float_0, float_1, float_2 - float_0, float_3 - float_1);
	}

	// Token: 0x060054D9 RID: 21721 RVA: 0x0003A33B File Offset: 0x0003853B
	public float method_0()
	{
		return this.X;
	}

	// Token: 0x060054DA RID: 21722 RVA: 0x0003A343 File Offset: 0x00038543
	public float method_1()
	{
		return this.Y;
	}

	// Token: 0x060054DB RID: 21723 RVA: 0x0003A34B File Offset: 0x0003854B
	public float method_2()
	{
		return this.X + this.Width;
	}

	// Token: 0x060054DC RID: 21724 RVA: 0x0003A35A File Offset: 0x0003855A
	public float method_3()
	{
		return this.Y + this.Height;
	}

	// Token: 0x060054DD RID: 21725 RVA: 0x002143F0 File Offset: 0x002125F0
	public override bool Equals(object obj)
	{
		if (obj is GStruct182)
		{
			GStruct182 gstruct = (GStruct182)obj;
			return gstruct.X == this.X && gstruct.Y == this.Y && gstruct.Width == this.Width && gstruct.Height == this.Height;
		}
		return false;
	}

	// Token: 0x060054DE RID: 21726 RVA: 0x0003A369 File Offset: 0x00038569
	public static bool operator ==(GStruct182 gstruct182_0, GStruct182 gstruct182_1)
	{
		return gstruct182_0.X == gstruct182_1.X && gstruct182_0.Y == gstruct182_1.Y && gstruct182_0.Width == gstruct182_1.Width && gstruct182_0.Height == gstruct182_1.Height;
	}

	// Token: 0x060054DF RID: 21727 RVA: 0x0003A3A5 File Offset: 0x000385A5
	public static bool operator !=(GStruct182 gstruct182_0, GStruct182 gstruct182_1)
	{
		return !(gstruct182_0 == gstruct182_1);
	}

	// Token: 0x060054E0 RID: 21728 RVA: 0x0003A3B1 File Offset: 0x000385B1
	public static GStruct182 operator *(GStruct182 gstruct182_0, float float_0)
	{
		return new GStruct182(gstruct182_0.X * float_0, gstruct182_0.Y * float_0, gstruct182_0.Width * float_0, gstruct182_0.Height * float_0);
	}

	// Token: 0x060054E1 RID: 21729 RVA: 0x0003A3D8 File Offset: 0x000385D8
	public static GStruct182 operator /(GStruct182 gstruct182_0, float float_0)
	{
		return new GStruct182(gstruct182_0.X / float_0, gstruct182_0.Y / float_0, gstruct182_0.Width / float_0, gstruct182_0.Height / float_0);
	}

	// Token: 0x060054E2 RID: 21730 RVA: 0x0003A3FF File Offset: 0x000385FF
	public bool method_4(float float_0, float float_1)
	{
		return this.X <= float_0 && float_0 < this.X + this.Width && this.Y <= float_1 && float_1 < this.Y + this.Height;
	}

	// Token: 0x060054E3 RID: 21731 RVA: 0x0003A435 File Offset: 0x00038635
	public bool method_5(GStruct84 gstruct84_0)
	{
		return this.method_4(gstruct84_0.X, gstruct84_0.Y);
	}

	// Token: 0x060054E4 RID: 21732 RVA: 0x0003A449 File Offset: 0x00038649
	public bool method_6(PointF pointF_0)
	{
		return this.method_4(pointF_0.X, pointF_0.Y);
	}

	// Token: 0x060054E5 RID: 21733 RVA: 0x0003A45F File Offset: 0x0003865F
	public bool method_7(GStruct82 gstruct82_0)
	{
		return this.method_4((float)gstruct82_0.X, (float)gstruct82_0.Y);
	}

	// Token: 0x060054E6 RID: 21734 RVA: 0x00214448 File Offset: 0x00212648
	public bool method_8(GStruct182 gstruct182_0)
	{
		return this.X <= gstruct182_0.X && gstruct182_0.X + gstruct182_0.Width <= this.X + this.Width && this.Y <= gstruct182_0.Y && gstruct182_0.Y + gstruct182_0.Height <= this.Y + this.Height;
	}

	// Token: 0x060054E7 RID: 21735 RVA: 0x002144B0 File Offset: 0x002126B0
	public bool method_9(GStruct84 gstruct84_0, GStruct84 gstruct84_1, float float_0)
	{
		if (float_0 == 0f)
		{
			return this.method_5(gstruct84_0);
		}
		GStruct78 gstruct78_ = GStruct78.CreateRotationZ(0f - float_0);
		GStruct84 gstruct = GStruct84.Transform(gstruct84_0 - gstruct84_1, gstruct78_) + gstruct84_1;
		return this.method_4(gstruct.X, gstruct.Y);
	}

	// Token: 0x060054E8 RID: 21736 RVA: 0x00214500 File Offset: 0x00212700
	public void method_10(GStruct84 gstruct84_0, float float_0, out GStruct84 gstruct84_1, out GStruct84 gstruct84_2, out GStruct84 gstruct84_3, out GStruct84 gstruct84_4)
	{
		GStruct78 gstruct78_ = GStruct78.CreateRotationZ(float_0);
		gstruct84_1 = GStruct84.Transform(new GStruct84(this.method_0(), this.method_1()) - gstruct84_0, gstruct78_) + gstruct84_0;
		gstruct84_2 = GStruct84.Transform(new GStruct84(this.method_2(), this.method_1()) - gstruct84_0, gstruct78_) + gstruct84_0;
		gstruct84_3 = GStruct84.Transform(new GStruct84(this.method_0(), this.method_3()) - gstruct84_0, gstruct78_) + gstruct84_0;
		gstruct84_4 = GStruct84.Transform(new GStruct84(this.method_2(), this.method_3()) - gstruct84_0, gstruct78_) + gstruct84_0;
	}

	// Token: 0x060054E9 RID: 21737 RVA: 0x002145BC File Offset: 0x002127BC
	public override int GetHashCode()
	{
		return (int)((uint)this.X ^ ((uint)this.Y << 13 | (uint)this.Y >> 19) ^ ((uint)this.Width << 26 | (uint)this.Width >> 6) ^ ((uint)this.Height << 7 | (uint)this.Height >> 25));
	}

	// Token: 0x060054EA RID: 21738 RVA: 0x00214610 File Offset: 0x00212810
	public void method_11(float float_0, float float_1)
	{
		this.X -= float_0;
		this.Y -= float_1;
		this.Width += 2f * float_0;
		this.Height += 2f * float_1;
	}

	// Token: 0x060054EB RID: 21739 RVA: 0x0003A475 File Offset: 0x00038675
	public void method_12(SizeF sizeF_0)
	{
		this.method_11(sizeF_0.Width, sizeF_0.Height);
	}

	// Token: 0x060054EC RID: 21740 RVA: 0x00214664 File Offset: 0x00212864
	public static GStruct182 smethod_1(GStruct182 gstruct182_0, float float_0, float float_1)
	{
		GStruct182 result = gstruct182_0;
		result.method_11(float_0, float_1);
		return result;
	}

	// Token: 0x060054ED RID: 21741 RVA: 0x00214680 File Offset: 0x00212880
	public static GStruct182 smethod_2(GStruct182 gstruct182_0, GStruct182 gstruct182_1)
	{
		float num = Math.Min(gstruct182_0.X, gstruct182_1.X);
		float num2 = Math.Max(gstruct182_0.X + gstruct182_0.Width, gstruct182_1.X + gstruct182_1.Width);
		float num3 = Math.Min(gstruct182_0.Y, gstruct182_1.Y);
		float num4 = Math.Max(gstruct182_0.Y + gstruct182_0.Height, gstruct182_1.Y + gstruct182_1.Height);
		return new GStruct182(num, num3, num2 - num, num4 - num3);
	}

	// Token: 0x060054EE RID: 21742 RVA: 0x0003A48B File Offset: 0x0003868B
	public void Offset(PointF pointF_0)
	{
		this.Offset(pointF_0.X, pointF_0.Y);
	}

	// Token: 0x060054EF RID: 21743 RVA: 0x0003A4A1 File Offset: 0x000386A1
	public void Offset(float float_0, float float_1)
	{
		this.X += float_0;
		this.Y += float_1;
	}

	// Token: 0x060054F0 RID: 21744 RVA: 0x0003A4BF File Offset: 0x000386BF
	public static implicit operator GStruct182(Rectangle rectangle_0)
	{
		return new GStruct182((float)rectangle_0.X, (float)rectangle_0.Y, (float)rectangle_0.Width, (float)rectangle_0.Height);
	}

	// Token: 0x060054F1 RID: 21745 RVA: 0x00214700 File Offset: 0x00212900
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"{X=",
			this.X.ToString(CultureInfo.CurrentCulture),
			",Y=",
			this.Y.ToString(CultureInfo.CurrentCulture),
			",Width=",
			this.Width.ToString(CultureInfo.CurrentCulture),
			",Height=",
			this.Height.ToString(CultureInfo.CurrentCulture),
			"}"
		});
	}

	// Token: 0x060054F2 RID: 21746 RVA: 0x00214790 File Offset: 0x00212990
	public static bool smethod_3(double double_0, GStruct182 gstruct182_0, GStruct182 gstruct182_1, GStruct84 gstruct84_0)
	{
		double num2;
		double num;
		double num4;
		double num3;
		double num6;
		double num5;
		double num8;
		double num7;
		if (double_0 == 0.0)
		{
			num = (num2 = (double)gstruct182_0.X) + (double)gstruct182_0.Width;
			num3 = (num4 = (double)gstruct182_0.Y) + (double)gstruct182_0.Height;
			num5 = (num6 = (double)gstruct182_1.X) + (double)gstruct182_1.Width;
			num7 = (num8 = (double)gstruct182_1.Y) + (double)gstruct182_1.Height;
			return num2 <= num5 && num6 <= num && num4 <= num7 && num8 <= num3;
		}
		double num9 = Math.Cos(double_0);
		double num10 = Math.Sin(double_0);
		bool flag = num9 > 0.0;
		bool flag2 = num10 > 0.0;
		double num11 = 0.5 * (double)gstruct182_0.Width;
		double num12 = 0.5 * (double)gstruct182_0.Height;
		double num13 = (double)(gstruct182_0.X + gstruct84_0.X);
		double num14 = (double)(gstruct182_0.Y + gstruct84_0.Y);
		double num15 = num9 * num11;
		double num16 = num10 * num11;
		double num17 = num9 * num12;
		double num18 = num10 * num12;
		num5 = (num6 = (double)gstruct182_1.X - num13) + (double)gstruct182_1.Width;
		num7 = (num8 = (double)gstruct182_1.Y - num14) + (double)gstruct182_1.Height;
		if (flag)
		{
			if (flag2)
			{
				num2 = 0.0 - (num = num15 + num18);
				num4 = 0.0 - (num3 = num17 + num16);
			}
			else
			{
				num2 = 0.0 - (num = num15 - num18);
				num4 = 0.0 - (num3 = num17 - num16);
			}
		}
		else if (flag2)
		{
			num = 0.0 - (num2 = num15 - num18);
			num3 = 0.0 - (num4 = num17 - num16);
		}
		else
		{
			num = 0.0 - (num2 = num15 + num18);
			num3 = 0.0 - (num4 = num17 + num16);
		}
		if (num2 > num5 || num6 > num || num4 > num7 || num8 > num3)
		{
			return false;
		}
		if (flag)
		{
			if (flag2)
			{
				return num9 * num5 + num10 * num7 >= 0.0 - num11 && num9 * num6 + num10 * num8 <= num11 && num9 * num7 - num10 * num6 >= 0.0 - num12 && num9 * num8 - num10 * num5 <= num12;
			}
			return num9 * num5 + num10 * num8 >= 0.0 - num11 && num9 * num6 + num10 * num7 <= num11 && num9 * num7 - num10 * num5 >= 0.0 - num12 && num9 * num8 - num10 * num6 <= num12;
		}
		else
		{
			if (flag2)
			{
				return num9 * num6 + num10 * num7 >= 0.0 - num11 && num9 * num5 + num10 * num8 <= num11 && num9 * num8 - num10 * num6 >= 0.0 - num12 && num9 * num7 - num10 * num5 <= num12;
			}
			return num9 * num6 + num10 * num8 >= 0.0 - num11 && num9 * num5 + num10 * num7 <= num11 && num9 * num8 - num10 * num5 >= 0.0 - num12 && num9 * num7 - num10 * num6 <= num12;
		}
	}

	// Token: 0x04004323 RID: 17187
	public static readonly GStruct182 rectangleF3 = default(GStruct182);

	// Token: 0x04004324 RID: 17188
	public float X;

	// Token: 0x04004325 RID: 17189
	public float Y;

	// Token: 0x04004326 RID: 17190
	public float Width;

	// Token: 0x04004327 RID: 17191
	public float Height;
}
