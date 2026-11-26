using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000AC6 RID: 2758
public class GClass1360 : GClass1357
{
	// Token: 0x06004C87 RID: 19591 RVA: 0x001EC120 File Offset: 0x001EA320
	internal GClass1360(string string_1, GStruct84 gstruct84_9, GEnum199 genum199_0 = (GEnum199)7, GEnum275 genum275_1 = GEnum275.Centre, GEnum196 genum196_1 = (GEnum196)6) : this(GClass1422.smethod_1(string_1, genum199_0, null), genum196_1, genum275_1, (GEnum263)0, gstruct84_9, 1f, true, GStruct88.White, null)
	{
	}

	// Token: 0x06004C88 RID: 19592 RVA: 0x001EC150 File Offset: 0x001EA350
	internal GClass1360(GClass1380 gclass1380_1, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_9) : this(gclass1380_1, genum196_1, genum275_1, genum263_1, gstruct84_9, 1f, false, GStruct88.White, null)
	{
	}

	// Token: 0x06004C89 RID: 19593 RVA: 0x001EC178 File Offset: 0x001EA378
	internal GClass1360(GClass1380 gclass1380_1, GEnum275 genum275_1, GStruct84 gstruct84_9, float float_9, bool bool_17, GStruct88 gstruct88_2) : this(gclass1380_1, (GEnum196)6, genum275_1, (GEnum263)0, gstruct84_9, float_9, bool_17, gstruct88_2, null)
	{
	}

	// Token: 0x06004C8A RID: 19594 RVA: 0x001EC198 File Offset: 0x001EA398
	internal GClass1360(GClass1380 gclass1380_1, GStruct84 gstruct84_9, float float_9, bool bool_17, GStruct88 gstruct88_2) : this(gclass1380_1, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_9, float_9, bool_17, gstruct88_2, null)
	{
	}

	// Token: 0x06004C8B RID: 19595 RVA: 0x001EC1B8 File Offset: 0x001EA3B8
	internal GClass1360(GClass1380 gclass1380_1, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_9, float float_9, bool bool_17, GStruct88 gstruct88_2, object object_1 = null) : base(bool_17)
	{
		this.gclass1380_0 = gclass1380_1;
		this.genum275_0 = genum275_1;
		this.ResetSourceRectangle();
		this.UpdateOriginOffset();
		this.genum263_0 = genum263_1;
		this.gstruct84_1 = gstruct84_9;
		this.gstruct84_0 = this.gstruct84_1;
		this.float_2 = 1f;
		this.float_0 = float_9;
		this.float_4 = 0f - this.float_0;
		this.genum196_0 = genum196_1;
		this.float_3 = (float)gstruct88_2.A / 255f;
		this.gstruct88_0 = gstruct88_2;
		this.object_0 = object_1;
	}

	// Token: 0x06004C8C RID: 19596 RVA: 0x000357BB File Offset: 0x000339BB
	internal GStruct84 method_26()
	{
		if (this.genum196_0 == (GEnum196)8)
		{
			return new GStruct84((float)GClass1187.gclass1433_0.method_0() - this.gstruct84_1.X, this.gstruct84_1.Y);
		}
		return this.gstruct84_1;
	}

	// Token: 0x06004C8D RID: 19597 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CanBatch()
	{
		return true;
	}

	// Token: 0x06004C8E RID: 19598 RVA: 0x001EC25C File Offset: 0x001EA45C
	internal int method_27()
	{
		int val = (int)(853.3333f * GClass1187.gclass1387_0.float_2 * (480f * GClass1187.gclass1387_0.float_2));
		return Math.Min((int)(this.gstruct182_0.Width * this.gstruct182_0.Height / (GClass1187.gclass1433_0.method_2() * GClass1187.gclass1433_0.method_2())), val);
	}

	// Token: 0x06004C8F RID: 19599 RVA: 0x000357F4 File Offset: 0x000339F4
	internal virtual bool GetIsReversed()
	{
		return this.bool_11;
	}

	// Token: 0x06004C90 RID: 19600 RVA: 0x000357FC File Offset: 0x000339FC
	internal virtual void SetIsReversed(bool bool_17)
	{
		this.bool_11 = bool_17;
	}

	// Token: 0x06004C91 RID: 19601 RVA: 0x001EC2C0 File Offset: 0x001EA4C0
	internal void method_28(GDelegate130 gdelegate130_1)
	{
		GDelegate130 gdelegate = this.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_1);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004C92 RID: 19602 RVA: 0x001EC2F8 File Offset: 0x001EA4F8
	public override GEnum273 Update()
	{
		GEnum273 genum = base.Update();
		if (genum != (GEnum273)0)
		{
			return genum;
		}
		genum = this.method_29(true);
		if (genum != (GEnum273)0)
		{
			return genum;
		}
		GStruct84 gstruct84_ = this.gstruct84_3;
		GClass1405 gclass1405_ = GClass1405.gclass1405_0;
		Class49 @class = this.class49_0 ?? gclass1405_.class49_0;
		GStruct84 gstruct = this.gstruct84_1;
		float num = 1f;
		float num2 = 1f;
		bool flag = false;
		bool flag2 = false;
		this.float_7 = 0f;
		if (@class != null)
		{
			if (!@class.bool_1)
			{
				if (!Class49.bool_0)
				{
					this.bool_3 = false;
					return (GEnum273)1;
				}
				num2 = 0.3f;
			}
			num2 *= @class.float_2;
			if (Class49.smethod_8(this.genum196_0))
			{
				float num3 = gclass1405_.bool_7 ? gclass1405_.gstruct182_2.Width : ((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2());
				float num4 = gclass1405_.bool_7 ? gclass1405_.gstruct182_2.Height : ((float)GClass1187.gclass1433_0.int_1 / GClass1187.gclass1433_0.method_2());
				gstruct = @class.method_23(this.gstruct84_1, this.genum196_0, num3, num4);
				num = @class.float_0;
				flag = @class.bool_3;
				flag2 = @class.bool_4;
				this.float_7 = (float)((double)@class.float_1 * 3.141592653589793 / 180.0);
			}
		}
		this.bool_16 = (flag != flag2);
		float num5 = (@class != null) ? @class.method_0(gclass1405_) : gclass1405_.float_0;
		bool flag3;
		if ((flag3 = ((double)this.float_3 > 0.001 && num5 > 0f)) && this.genum196_0 == (GEnum196)6 && !this.bool_13)
		{
			float num6 = gclass1405_.gstruct84_0.Y - gclass1405_.gstruct84_2.Y + gclass1405_.gstruct84_1.Y - gstruct.Y;
			float num7 = gclass1405_.gstruct84_0.X - gclass1405_.gstruct84_2.X + gclass1405_.gstruct84_1.X - gstruct.X;
			float num8 = gstruct.Y - (gclass1405_.gstruct84_0.Y - gclass1405_.gstruct84_2.Y + gclass1405_.gstruct84_1.Y + gclass1405_.gstruct182_2.Height / gclass1405_.float_3);
			float num9 = gstruct.X - (gclass1405_.gstruct84_0.X - gclass1405_.gstruct84_2.X + gclass1405_.gstruct84_1.X + gclass1405_.gstruct182_2.Width / gclass1405_.float_3);
			if ((num6 > 0f || num8 > 0f || num7 > 0f || num9 > 0f) && this.float_1 == 0f && this.float_7 == 0f && !flag && !flag2)
			{
				float num10 = Math.Abs((float)this.int_2 * this.gstruct84_2.Y * this.float_2);
				float num11 = Math.Abs((float)this.int_3 * this.gstruct84_2.X * this.float_2);
				if (!this.bool_15)
				{
					num11 /= GClass1187.gclass1433_0.method_2();
					num10 /= GClass1187.gclass1433_0.method_2();
				}
				else
				{
					num11 /= 1.6f;
					num10 /= 1.6f;
				}
				switch (this.genum275_0)
				{
				case GEnum275.TopLeft:
					if (num8 > 0f || num6 > num10 || num9 > 0f || num7 > num11)
					{
						flag3 = false;
					}
					break;
				case GEnum275.Centre:
					if (num8 > num10 / 2f || num6 > num10 / 2f || num9 > num11 / 2f || num7 > num11 / 2f)
					{
						flag3 = false;
					}
					break;
				case GEnum275.CentreLeft:
					if (num8 > num10 / 2f || num6 > num10 / 2f || num9 > 0f || num7 > num11)
					{
						flag3 = false;
					}
					break;
				case GEnum275.TopRight:
					if (num8 > 0f || num6 > num10 || num9 > num11 || num7 > 0f)
					{
						flag3 = false;
					}
					break;
				case GEnum275.BottomCentre:
					if (num8 > num10 || num6 > 0f || num9 > num11 / 2f || num7 > num11 / 2f)
					{
						flag3 = false;
					}
					break;
				case GEnum275.TopCentre:
					if (num8 > 0f || num6 > num10 || num9 > num11 / 2f || num7 > num11 / 2f)
					{
						flag3 = false;
					}
					break;
				case GEnum275.CentreRight:
					if (num8 > num10 / 2f || num6 > num10 / 2f || num9 > num11 || num7 > 0f)
					{
						flag3 = false;
					}
					break;
				case GEnum275.BottomLeft:
					if (num8 > num10 || num6 > 0f || num9 > 0f || num7 > num11)
					{
						flag3 = false;
					}
					break;
				case GEnum275.BottomRight:
					if (num8 > num10 || num6 > 0f || num9 > num11 || num7 > 0f)
					{
						flag3 = false;
					}
					break;
				}
			}
		}
		if (!flag3 && !gclass1405_.bool_10)
		{
			this.bool_3 = false;
			return (GEnum273)1;
		}
		this.gstruct84_3 = gstruct;
		this.gstruct84_6 = this.gstruct84_5;
		this.float_6 = Math.Max(this.float_2, 0f) * ((this.float_8 > 0f) ? (num / this.float_8) : num);
		if (gclass1405_.bool_7 && (!this.bool_13 || this.float_5 > 0f))
		{
			GStruct84 gstruct2 = gclass1405_.gstruct84_1 - gclass1405_.gstruct84_2;
			switch (this.genum196_0)
			{
			case (GEnum196)8:
			case (GEnum196)11:
			case (GEnum196)17:
				gstruct2 += new GStruct84(0f - gclass1405_.gstruct84_0.X, gclass1405_.gstruct84_0.Y);
				break;
			default:
				gstruct2 += gclass1405_.gstruct84_0;
				break;
			case (GEnum196)12:
			case (GEnum196)13:
			case (GEnum196)19:
				gstruct2 += new GStruct84(gclass1405_.gstruct84_0.X, 0f - gclass1405_.gstruct84_0.Y);
				break;
			case (GEnum196)14:
			case (GEnum196)18:
				gstruct2 -= gclass1405_.gstruct84_0;
				break;
			}
			if (this.float_5 > 0f)
			{
				gstruct2.Y = Math.Max(0f, Math.Min(this.float_5, gstruct2.Y));
			}
			this.gstruct84_3 -= gstruct2;
		}
		bool flag4 = true;
		float num12 = gclass1405_.bool_7 ? (gclass1405_.gstruct182_2.Width * GClass1187.gclass1433_0.method_2()) : ((float)GClass1187.gclass1433_0.int_0);
		float num13 = gclass1405_.bool_7 ? (gclass1405_.gstruct182_2.Height * GClass1187.gclass1433_0.method_2()) : ((float)GClass1187.gclass1433_0.int_1);
		GEnum196 genum2 = this.genum196_0;
		switch (genum2)
		{
		case (GEnum196)1:
		case (GEnum196)2:
			this.float_6 *= gclass1405_.float_4;
			break;
		case (GEnum196)3:
		case (GEnum196)4:
			this.float_6 *= GClass1187.gclass1387_0.method_8();
			break;
		case (GEnum196)5:
			break;
		default:
			switch (genum2)
			{
			case (GEnum196)15:
				this.float_6 *= GClass1187.gclass1433_0.method_2() * GClass1187.gclass1387_0.method_9();
				goto IL_7BF;
			case (GEnum196)17:
			case (GEnum196)19:
				goto IL_7BF;
			}
			if (this.bool_15)
			{
				this.float_6 *= GClass1187.gclass1433_0.method_8();
			}
			break;
		}
		IL_7BF:
		switch (this.genum196_0)
		{
		case (GEnum196)1:
			GClass1187.gclass1387_0.method_17(ref this.gstruct84_3);
			flag4 = false;
			goto IL_CDF;
		case (GEnum196)2:
			GClass1187.gclass1387_0.method_18(ref this.gstruct84_3);
			flag4 = false;
			goto IL_CDF;
		case (GEnum196)3:
			this.gstruct84_3 = this.gstruct84_3 * GClass1187.gclass1433_0.method_2() * GClass1187.gclass1387_0.float_2;
			this.gstruct84_3.X = this.gstruct84_3.X + (num12 + (float)((!gclass1405_.bool_8) ? (GClass1187.gclass1433_0.method_3() * 2) : 0)) * ((1f - GClass1187.gclass1387_0.float_2) * 0.5f);
			this.gstruct84_3.Y = this.gstruct84_3.Y + num13 * ((1f - GClass1187.gclass1387_0.float_2) * 0.75f);
			goto IL_CDF;
		case (GEnum196)4:
			this.gstruct84_3 += new GStruct84((float)((gclass1405_.bool_8 ? 640 : GClass1187.gclass1433_0.method_0()) / 2), 240f);
			this.gstruct84_3 = this.gstruct84_3 * GClass1187.gclass1433_0.method_2() * GClass1187.gclass1387_0.float_2;
			this.gstruct84_3.X = this.gstruct84_3.X + (num12 + (float)((!gclass1405_.bool_8) ? (GClass1187.gclass1433_0.method_3() * 2) : 0)) * ((1f - GClass1187.gclass1387_0.float_2) * 0.5f);
			this.gstruct84_3.Y = this.gstruct84_3.Y + num13 * ((1f - GClass1187.gclass1387_0.float_2) * 0.75f);
			goto IL_CDF;
		case (GEnum196)6:
			this.gstruct84_3 *= GClass1187.gclass1433_0.method_2();
			goto IL_CDF;
		case (GEnum196)7:
			this.gstruct84_3 *= GClass1187.gclass1433_0.method_2();
			this.gstruct84_3.X = this.gstruct84_3.X + num12 / 2f;
			goto IL_CDF;
		case (GEnum196)8:
			this.gstruct84_3 *= GClass1187.gclass1433_0.method_2();
			this.gstruct84_3.X = num12 - this.gstruct84_3.X;
			goto IL_CDF;
		case (GEnum196)9:
			this.gstruct84_3.X = this.gstruct84_3.X * GClass1187.gclass1433_0.method_2();
			this.gstruct84_3.Y = num13 / 2f + this.gstruct84_3.Y * GClass1187.gclass1433_0.method_2();
			goto IL_CDF;
		case (GEnum196)10:
			this.gstruct84_3.X = num12 / 2f + this.gstruct84_3.X * GClass1187.gclass1433_0.method_2();
			this.gstruct84_3.Y = num13 / 2f + this.gstruct84_3.Y * GClass1187.gclass1433_0.method_2();
			goto IL_CDF;
		case (GEnum196)11:
			this.gstruct84_3.X = num12 - this.gstruct84_3.X * GClass1187.gclass1433_0.method_2();
			this.gstruct84_3.Y = num13 / 2f + this.gstruct84_3.Y * GClass1187.gclass1433_0.method_2();
			goto IL_CDF;
		case (GEnum196)12:
			this.gstruct84_3 *= GClass1187.gclass1433_0.method_2();
			this.gstruct84_3.Y = num13 - this.gstruct84_3.Y;
			goto IL_CDF;
		case (GEnum196)13:
			this.gstruct84_3 *= GClass1187.gclass1433_0.method_2();
			this.gstruct84_3.X = num12 / 2f + this.gstruct84_3.X;
			this.gstruct84_3.Y = num13 - this.gstruct84_3.Y;
			goto IL_CDF;
		case (GEnum196)14:
			this.gstruct84_3 *= GClass1187.gclass1433_0.method_2();
			this.gstruct84_3.X = num12 - this.gstruct84_3.X;
			this.gstruct84_3.Y = num13 - this.gstruct84_3.Y;
			goto IL_CDF;
		case (GEnum196)15:
			this.gstruct84_3 = GClass1187.gclass1433_0.method_2() * this.gstruct84_3;
			goto IL_CDF;
		case (GEnum196)16:
			flag4 = false;
			goto IL_CDF;
		case (GEnum196)17:
			this.gstruct84_3.X = num12 - this.gstruct84_3.X;
			flag4 = false;
			goto IL_CDF;
		case (GEnum196)18:
			this.gstruct84_3.X = num12 - this.gstruct84_3.X;
			this.gstruct84_3.Y = num13 - this.gstruct84_3.Y;
			flag4 = false;
			goto IL_CDF;
		case (GEnum196)19:
			this.gstruct84_3.X = num12 / 2f + this.gstruct84_3.X;
			this.gstruct84_3.Y = num13 - this.gstruct84_3.Y;
			flag4 = false;
			goto IL_CDF;
		}
		flag4 = false;
		IL_CDF:
		byte b = (byte)(this.float_3 * num5 * num2 * 255f);
		byte a = this.gstruct88_0.A;
		if (a > 0 && a < 255)
		{
			b = (byte)((float)b * ((float)a / 255f));
		}
		if (gclass1405_.float_1 == 0f)
		{
			this.gstruct88_1 = new GStruct88(this.gstruct88_0.R, this.gstruct88_0.G, this.gstruct88_0.B, b);
		}
		else
		{
			this.gstruct88_1 = new GStruct88((byte)Math.Max(0f, Math.Min(255f, 255f * gclass1405_.float_2 * gclass1405_.float_1 + (float)this.gstruct88_0.R * (1f - gclass1405_.float_1))), (byte)Math.Max(0f, Math.Min(255f, 255f * gclass1405_.float_2 * gclass1405_.float_1 + (float)this.gstruct88_0.G * (1f - gclass1405_.float_1))), (byte)Math.Max(0f, Math.Min(255f, 255f * gclass1405_.float_2 * gclass1405_.float_1 + (float)this.gstruct88_0.B * (1f - gclass1405_.float_1))), b);
		}
		if (@class != null && @class.gstruct88_0 != GStruct88.White)
		{
			GStruct88 gstruct88_ = @class.gstruct88_0;
			this.gstruct88_1 = new GStruct88(this.gstruct88_1.R * gstruct88_.R / byte.MaxValue, this.gstruct88_1.G * gstruct88_.G / byte.MaxValue, this.gstruct88_1.B * gstruct88_.B / byte.MaxValue, this.gstruct88_1.A);
		}
		this.gstruct84_7 = this.gstruct84_2 * this.float_6;
		if (flag)
		{
			this.gstruct84_7.X = -this.gstruct84_7.X;
		}
		if (flag2)
		{
			this.gstruct84_7.Y = -this.gstruct84_7.Y;
		}
		if (gclass1405_.float_3 != 1f && !this.bool_13)
		{
			if (!(this is GClass1367))
			{
				this.gstruct84_7 *= gclass1405_.float_3;
			}
			this.gstruct84_3 *= gclass1405_.float_3;
		}
		if (flag4)
		{
			this.gstruct84_3.X = this.gstruct84_3.X + gclass1405_.gstruct182_3.X;
			this.gstruct84_3.Y = this.gstruct84_3.Y + gclass1405_.gstruct182_3.Y;
		}
		this.bool_9 = false;
		if (this.nullable_2 != null)
		{
			this.bool_9 = this.nullable_2.Value;
		}
		else if (this.gstruct84_7.X == 1f && this.gstruct84_7.Y == 1f && GStruct84.DistanceSquared(gstruct84_, this.gstruct84_3) < 1E-45f)
		{
			this.bool_9 = true;
		}
		this.gstruct84_8 = new GStruct84(this.gstruct84_6.X * Math.Abs(this.gstruct84_7.X), this.gstruct84_6.Y * Math.Abs(this.gstruct84_7.Y));
		GStruct84 gstruct3 = this.gstruct84_3 - this.gstruct84_8;
		if (this.bool_9)
		{
			gstruct3.X = (float)Math.Round((double)gstruct3.X);
			gstruct3.Y = (float)Math.Round((double)gstruct3.Y);
		}
		this.gstruct182_0 = new GStruct182(gstruct3.X, gstruct3.Y, (float)this.int_3 * Math.Abs(this.gstruct84_7.X), (float)this.int_2 * Math.Abs(this.gstruct84_7.Y));
		if (gclass1405_.bool_7 && this.float_1 == 0f && this.float_7 == 0f && this.genum196_0 != (GEnum196)16 && (this.genum196_0 != (GEnum196)8 || !gclass1405_.bool_8) && !GStruct182.smethod_3((double)this.float_1, this.gstruct182_0, gclass1405_.gstruct182_3, this.gstruct84_8))
		{
			this.bool_3 = false;
			if (this.IsHovered())
			{
				this.SetHovered(false);
			}
			return (GEnum273)1;
		}
		this.gstruct83_0 = new GStruct83(this.int_4, this.int_5, Math.Min(this.int_7, Math.Max(0, this.int_3)), Math.Min(this.int_6, Math.Max(0, this.int_2)));
		if (this.gdelegate130_0 != null)
		{
			this.gdelegate130_0();
		}
		this.bool_3 = flag3;
		if (!this.bool_3)
		{
			return (GEnum273)1;
		}
		return (GEnum273)0;
	}

	// Token: 0x06004C93 RID: 19603 RVA: 0x001ED4A0 File Offset: 0x001EB6A0
	private GEnum273 method_29(bool bool_17)
	{
		int num = this.list_0.Count;
		if (num == 0)
		{
			if (!this.bool_0)
			{
				return (GEnum273)2;
			}
			return (GEnum273)0;
		}
		else
		{
			bool flag = this.bool_0;
			int num2 = base.method_9();
			bool flag2 = false;
			bool flag3 = false;
			bool? flag4 = null;
			bool? flag5 = null;
			bool? flag6 = null;
			bool flag7 = false;
			bool flag8 = false;
			bool flag9 = false;
			bool flag10 = false;
			bool flag11 = false;
			bool flag12 = false;
			bool flag13 = false;
			bool flag14 = false;
			bool flag15 = false;
			bool flag16 = false;
			bool flag17 = false;
			bool flag18 = false;
			foreach (GClass1413 gclass in this.list_0)
			{
				if (gclass.int_0 >= num2 || gclass.int_1 > num2)
				{
					flag2 = true;
					if (gclass.bool_0 && gclass.int_4 > 0 && !GClass1405.gclass1405_0.bool_4)
					{
						flag15 = true;
					}
					if (gclass.int_0 > num2)
					{
						continue;
					}
				}
				if (gclass.int_1 <= num2)
				{
					flag3 = true;
					if (gclass.bool_0 && (gclass.int_3 == 0 || gclass.int_4 < gclass.int_3 - 1))
					{
						flag15 = true;
					}
					if (gclass.int_1 < num2)
					{
						continue;
					}
				}
				flag = true;
				GEnum201 genum201_ = gclass.genum201_0;
				if (genum201_ <= GEnum201.MovementX)
				{
					if (genum201_ <= GEnum201.Colour)
					{
						switch (genum201_)
						{
						case GEnum201.Movement:
							if (!flag11)
							{
								this.gstruct84_1 = GClass1614.smethod_11(gclass.gstruct84_0, gclass.gstruct84_1, (double)num2, (double)gclass.int_0, (float)gclass.int_1, gclass.genum264_0);
								if (this.bool_12)
								{
									GStruct84 gstruct = gclass.gstruct84_1 - gclass.gstruct84_0;
									this.float_1 = (float)Math.Atan2((double)gstruct.Y, (double)gstruct.X);
									if (this.GetIsReversed())
									{
										this.float_1 -= 3.1415927f;
									}
								}
								flag11 = true;
							}
							break;
						case GEnum201.Fade:
							if (!flag9)
							{
								this.float_3 = GClass1614.smethod_10(gclass.float_0, gclass.float_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
								flag9 = true;
							}
							break;
						case GEnum201.Movement | GEnum201.Fade:
							break;
						case GEnum201.Scale:
							if (!flag8)
							{
								this.float_2 = GClass1614.smethod_10(gclass.float_0, gclass.float_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
								flag8 = true;
							}
							break;
						default:
							if (genum201_ != GEnum201.Rotation)
							{
								if (genum201_ == GEnum201.Colour)
								{
									if (!flag14)
									{
										this.gstruct88_0 = GClass1614.smethod_9(gclass.gstruct88_0, gclass.gstruct88_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
										flag14 = true;
									}
								}
							}
							else if (!flag7)
							{
								this.float_1 = GClass1614.smethod_10(gclass.float_0, gclass.float_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
								flag7 = true;
							}
							break;
						}
					}
					else if (genum201_ != GEnum201.ParameterFlipHorizontal)
					{
						if (genum201_ != GEnum201.ParameterFlipVertical)
						{
							if (genum201_ == GEnum201.MovementX)
							{
								if (!flag12)
								{
									this.gstruct84_1.X = GClass1614.smethod_10(gclass.float_0, gclass.float_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
									flag12 = true;
								}
							}
						}
						else
						{
							this.method_42(true);
							flag5 = new bool?(true);
						}
					}
					else
					{
						this.method_44(true);
						flag4 = new bool?(true);
					}
				}
				else if (genum201_ <= GEnum201.ParameterAdditive)
				{
					if (genum201_ != GEnum201.MovementY)
					{
						if (genum201_ != GEnum201.VectorScale)
						{
							if (genum201_ == GEnum201.ParameterAdditive)
							{
								this.bool_7 = true;
								flag6 = new bool?(true);
							}
						}
						else if (!flag8)
						{
							this.gstruct84_2 = GClass1614.smethod_11(gclass.gstruct84_0, gclass.gstruct84_1, (double)num2, (double)gclass.int_0, (float)gclass.int_1, gclass.genum264_0);
							if (flag4.GetValueOrDefault())
							{
								this.gstruct84_2.X = 0f - this.gstruct84_2.X;
							}
							if (flag5.GetValueOrDefault())
							{
								this.gstruct84_2.Y = 0f - this.gstruct84_2.Y;
							}
							flag8 = true;
						}
					}
					else if (!flag13)
					{
						this.gstruct84_1.Y = GClass1614.smethod_10(gclass.float_0, gclass.float_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
						flag13 = true;
					}
				}
				else if (genum201_ <= GEnum201.ClippingHeight)
				{
					if (genum201_ != GEnum201.ClippingWidth)
					{
						if (genum201_ == GEnum201.ClippingHeight)
						{
							if (!flag17)
							{
								this.int_2 = (int)GClass1614.smethod_10(gclass.float_0, gclass.float_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
								flag17 = true;
							}
						}
					}
					else if (!flag16)
					{
						this.int_3 = (int)GClass1614.smethod_10(gclass.float_0, gclass.float_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
						flag16 = true;
					}
				}
				else if (genum201_ != GEnum201.ClipRectangle)
				{
					if (genum201_ == GEnum201.Blur)
					{
						if (!flag10)
						{
							this.int_1 = (int)GClass1614.smethod_10(gclass.float_0, gclass.float_1, num2, gclass.int_0, gclass.int_1, gclass.genum264_0);
							flag10 = true;
						}
					}
				}
				else if (!flag18)
				{
					base.method_5(new GStruct182?(GClass1614.smethod_12(gclass.gstruct182_0, gclass.gstruct182_1, (double)num2, (double)gclass.int_0, (float)gclass.int_1, gclass.genum264_0)));
					flag18 = true;
				}
			}
			if (flag15 && bool_17)
			{
				bool flag19 = this.bool_0 || flag2;
				bool flag20 = false;
				bool flag21 = true;
				for (int i = num - 1; i >= 0; i--)
				{
					GClass1413 gclass2 = this.list_0[i];
					if (gclass2.bool_0 && (gclass2.int_3 != 0 || flag19))
					{
						int num3 = 0;
						int num4 = gclass2.method_0();
						int num5 = num4 + gclass2.int_2;
						if (gclass2.int_1 <= num2)
						{
							int num6 = gclass2.int_3 - gclass2.int_4 - 1;
							if (gclass2.int_3 > 0 && num6 < 1)
							{
								goto IL_741;
							}
							num3 = ((num5 != 0) ? ((num2 - gclass2.int_0) / num5) : 0);
							if (gclass2.int_3 > 0)
							{
								num3 = Math.Min(num3, num6);
							}
						}
						else if (!GClass1405.gclass1405_0.bool_4 && gclass2.int_0 > num2)
						{
							int num7 = gclass2.int_4;
							if (num7 < 1)
							{
								goto IL_741;
							}
							num3 = (num2 - gclass2.int_1 - gclass2.int_2) / num5;
							num3 = Math.Max(-num7, num3);
						}
						if (num3 != 0)
						{
							if (!flag20)
							{
								flag21 = GClass15.IsSorted<GClass1413>(this.list_0, true);
							}
							gclass2.int_0 += num5 * num3;
							gclass2.int_1 = gclass2.int_0 + num4;
							gclass2.int_4 += num3;
							if (flag21)
							{
								this.list_0.RemoveAt(i);
								if (this.list_0.Method11157(gclass2) < i)
								{
									i++;
								}
							}
							flag20 = true;
						}
					}
					IL_741:;
				}
				if (flag20)
				{
					if (!flag21)
					{
						this.list_0.Sort();
					}
					return this.method_29(false);
				}
			}
			if (!flag2 && !flag && !flag15 && (this.genum263_0 == (GEnum263)0 || GClass1405.gclass1405_0.bool_4))
			{
				this.bool_3 = false;
				return (GEnum273)2;
			}
			if ((!flag2 || !flag3) && !flag)
			{
				this.bool_3 = false;
				if (this.genum263_0 == (GEnum263)2)
				{
					return (GEnum273)2;
				}
				return (GEnum273)1;
			}
			else
			{
				for (int j = num - 1; j >= 0; j--)
				{
					GClass1413 gclass3 = this.list_0[j];
					if (gclass3.int_1 < num2)
					{
						flag = true;
						GEnum201 genum201_ = gclass3.genum201_0;
						if (genum201_ <= GEnum201.MovementX)
						{
							if (genum201_ <= GEnum201.Colour)
							{
								switch (genum201_)
								{
								case GEnum201.Movement:
									if (!flag11 && !flag12 && !flag13)
									{
										this.gstruct84_1 = gclass3.gstruct84_1;
										flag11 = true;
									}
									break;
								case GEnum201.Fade:
									if (!flag9)
									{
										this.float_3 = gclass3.float_1;
										flag9 = true;
									}
									break;
								case GEnum201.Movement | GEnum201.Fade:
									break;
								case GEnum201.Scale:
									if (!flag8)
									{
										this.float_2 = gclass3.float_1;
										flag8 = true;
									}
									break;
								default:
									if (genum201_ != GEnum201.Rotation)
									{
										if (genum201_ == GEnum201.Colour)
										{
											if (!flag14)
											{
												this.gstruct88_0 = gclass3.gstruct88_1;
												flag14 = true;
											}
										}
									}
									else if (!flag7)
									{
										this.float_1 = gclass3.float_1;
										flag7 = true;
									}
									break;
								}
							}
							else if (genum201_ != GEnum201.ParameterFlipHorizontal)
							{
								if (genum201_ != GEnum201.ParameterFlipVertical)
								{
									if (genum201_ == GEnum201.MovementX)
									{
										if (!flag12)
										{
											this.gstruct84_1.X = gclass3.float_1;
											flag12 = true;
										}
									}
								}
								else if (flag5 == null)
								{
									bool flag22 = gclass3.method_0() == 0;
									bool value;
									this.method_42(value = flag22);
									flag5 = new bool?(value);
								}
							}
							else if (flag4 == null)
							{
								bool flag23 = gclass3.method_0() == 0;
								bool value2;
								this.method_44(value2 = flag23);
								flag4 = new bool?(value2);
							}
						}
						else if (genum201_ <= GEnum201.ParameterAdditive)
						{
							if (genum201_ != GEnum201.MovementY)
							{
								if (genum201_ != GEnum201.VectorScale)
								{
									if (genum201_ == GEnum201.ParameterAdditive)
									{
										if (flag6 == null)
										{
											bool flag24 = gclass3.method_0() == 0;
											flag6 = new bool?(this.bool_7 = flag24);
										}
									}
								}
								else if (!flag8)
								{
									this.gstruct84_2 = gclass3.gstruct84_1;
									if (flag4.GetValueOrDefault())
									{
										this.gstruct84_2.X = 0f - this.gstruct84_2.X;
									}
									if (flag5.GetValueOrDefault())
									{
										this.gstruct84_2.Y = 0f - this.gstruct84_2.Y;
									}
									flag8 = true;
								}
							}
							else if (!flag13)
							{
								this.gstruct84_1.Y = gclass3.float_1;
								flag13 = true;
							}
						}
						else if (genum201_ <= GEnum201.ClippingHeight)
						{
							if (genum201_ != GEnum201.ClippingWidth)
							{
								if (genum201_ == GEnum201.ClippingHeight)
								{
									if (!flag17)
									{
										this.int_2 = (int)gclass3.float_1;
										flag17 = true;
									}
								}
							}
							else if (!flag16)
							{
								this.int_3 = (int)gclass3.float_1;
								flag16 = true;
							}
						}
						else if (genum201_ != GEnum201.ClipRectangle)
						{
							if (genum201_ == GEnum201.Blur)
							{
								if (!flag10)
								{
									this.int_1 = (int)gclass3.float_1;
									flag10 = true;
								}
							}
						}
						else if (!flag18)
						{
							base.method_5(new GStruct182?(gclass3.gstruct182_1));
							flag18 = true;
						}
						if (this.genum263_0 == (GEnum263)0 && !gclass3.bool_0 && this.bool_0)
						{
							this.list_0.RemoveAt(j);
							num--;
						}
					}
				}
				if (flag2 && this.genum263_0 != (GEnum263)0)
				{
					for (int k = 0; k < num; k++)
					{
						GClass1413 gclass4 = this.list_0[k];
						if (gclass4.int_0 >= num2)
						{
							GEnum201 genum201_ = gclass4.genum201_0;
							if (genum201_ <= GEnum201.Colour)
							{
								switch (genum201_)
								{
								case GEnum201.Movement:
									if (!flag11 && !flag12 && !flag13)
									{
										this.gstruct84_1 = gclass4.gstruct84_0;
										flag11 = true;
									}
									break;
								case GEnum201.Fade:
									if (!flag9)
									{
										this.float_3 = gclass4.float_0;
										flag9 = true;
									}
									break;
								case GEnum201.Movement | GEnum201.Fade:
									break;
								case GEnum201.Scale:
									if (!flag8)
									{
										this.float_2 = gclass4.float_0;
										flag8 = true;
									}
									break;
								default:
									if (genum201_ != GEnum201.Rotation)
									{
										if (genum201_ == GEnum201.Colour)
										{
											if (!flag14)
											{
												this.gstruct88_0 = gclass4.gstruct88_0;
												flag14 = true;
											}
										}
									}
									else if (!flag7)
									{
										this.float_1 = gclass4.float_0;
										flag7 = true;
									}
									break;
								}
							}
							else if (genum201_ != GEnum201.MovementX)
							{
								if (genum201_ != GEnum201.MovementY)
								{
									if (genum201_ == GEnum201.VectorScale)
									{
										if (!flag8)
										{
											this.gstruct84_2 = gclass4.gstruct84_0;
											if (flag4.GetValueOrDefault())
											{
												this.gstruct84_2.X = 0f - this.gstruct84_2.X;
											}
											if (flag5.GetValueOrDefault())
											{
												this.gstruct84_2.Y = 0f - this.gstruct84_2.Y;
											}
											flag8 = true;
										}
									}
								}
								else if (!flag13)
								{
									flag13 = true;
									this.gstruct84_1.Y = gclass4.float_0;
								}
							}
							else if (!flag12)
							{
								flag12 = true;
								this.gstruct84_1.X = gclass4.float_0;
							}
						}
					}
				}
				if (!flag)
				{
					return (GEnum273)1;
				}
				return (GEnum273)0;
			}
		}
	}

	// Token: 0x06004C94 RID: 19604 RVA: 0x001EE194 File Offset: 0x001EC394
	public override bool Draw()
	{
		if (!base.Draw())
		{
			return false;
		}
		GClass1405.gclass1405_0.method_29(this.bool_7);
		GClass1380 texture = this.GetTexture();
		if (texture != null && !texture.method_4())
		{
			if (texture.resolutionScale != 1)
			{
				this.gstruct84_7 *= 1f / (float)texture.resolutionScale;
				this.gstruct83_0.Width = this.gstruct83_0.Width * texture.resolutionScale;
				this.gstruct83_0.Height = this.gstruct83_0.Height * texture.resolutionScale;
				this.gstruct83_0.X = this.gstruct83_0.X * texture.resolutionScale;
				this.gstruct83_0.Y = this.gstruct83_0.Y * texture.resolutionScale;
				this.gstruct84_6 *= (float)texture.resolutionScale;
			}
			GStruct84 gstruct84_ = new GStruct84(this.gstruct182_0.X + this.gstruct84_8.X, this.gstruct182_0.Y + this.gstruct84_8.Y);
			if (texture.gpuTexture != null)
			{
				texture.gpuTexture.textureWrapMode_0 = (this.bool_8 ? 10497 : 33071);
				GClass1380 gclass = texture;
				if (this.int_1 > 0)
				{
					gclass = GClass1347.smethod_1(texture, this.int_1, this.genum268_0);
				}
				gclass.gpuTexture.Draw(gstruct84_, this.gstruct84_6, this.gstruct88_1, this.gstruct84_7, this.method_30(), new GStruct83?(this.gstruct83_0), GClass1405.gclass1405_0.method_28());
			}
			if (GClass1405.gclass1405_0.bool_2)
			{
				GClass1405.gclass1405_0.int_3 += this.method_27();
			}
			return true;
		}
		return true;
	}

	// Token: 0x06004C95 RID: 19605 RVA: 0x00035805 File Offset: 0x00033A05
	internal float method_30()
	{
		return (this.bool_16 ? (-this.float_1) : this.float_1) + this.float_7;
	}

	// Token: 0x06004C96 RID: 19606 RVA: 0x001EE344 File Offset: 0x001EC544
	internal void method_31(GStruct88 gstruct88_2, int int_8)
	{
		GStruct84 gstruct84_;
		GStruct84 gstruct84_2;
		GStruct84 gstruct84_3;
		GStruct84 gstruct84_4;
		this.method_47(int_8).method_10(this.gstruct84_3, this.float_1, out gstruct84_, out gstruct84_2, out gstruct84_3, out gstruct84_4);
		GClass1187.gclass1382_0.method_1();
		GClass1187.gclass1382_0.method_2(gstruct84_, gstruct88_2);
		GClass1187.gclass1382_0.method_2(gstruct84_3, gstruct88_2);
		GClass1187.gclass1382_0.method_2(gstruct84_3, gstruct88_2);
		GClass1187.gclass1382_0.method_2(gstruct84_4, gstruct88_2);
		GClass1187.gclass1382_0.method_2(gstruct84_4, gstruct88_2);
		GClass1187.gclass1382_0.method_2(gstruct84_2, gstruct88_2);
		GClass1187.gclass1382_0.method_2(gstruct84_2, gstruct88_2);
		GClass1187.gclass1382_0.method_2(gstruct84_, gstruct88_2);
		GClass1187.gclass1382_0.method_3();
	}

	// Token: 0x06004C97 RID: 19607 RVA: 0x001EE3EC File Offset: 0x001EC5EC
	public override string ToString()
	{
		if (this.gclass1380_0 != null)
		{
			return string.Concat(new string[]
			{
				this.gclass1380_0.string_1,
				" @",
				this.gstruct84_1.X.ToString(),
				",",
				this.gstruct84_1.Y.ToString(),
				") a:",
				Math.Round((double)this.float_3, 2).ToString(),
				" depth:",
				this.float_0.ToString()
			});
		}
		return base.ToString();
	}

	// Token: 0x06004C98 RID: 19608 RVA: 0x00035825 File Offset: 0x00033A25
	internal virtual GClass1380 GetTexture()
	{
		return this.gclass1380_0;
	}

	// Token: 0x06004C99 RID: 19609 RVA: 0x0003582D File Offset: 0x00033A2D
	internal virtual void SetTexture(GClass1380 gclass1380_1)
	{
		if (gclass1380_1 != this.gclass1380_0)
		{
			if (this.gclass1380_0 != null && this.bool_6)
			{
				this.gclass1380_0.Dispose();
			}
			this.gclass1380_0 = gclass1380_1;
			this.ResetSourceRectangle();
			this.UpdateOriginOffset();
		}
	}

	// Token: 0x06004C9A RID: 19610 RVA: 0x00035866 File Offset: 0x00033A66
	internal override bool IsHovered()
	{
		return base.IsHovered();
	}

	// Token: 0x06004C9B RID: 19611 RVA: 0x001EE494 File Offset: 0x001EC694
	internal override void SetHovered(bool bool_17)
	{
		if (bool_17 == this.bool_4)
		{
			return;
		}
		base.SetHovered(bool_17);
		if (this.bool_4)
		{
			this.method_32();
			if (this.eventHandler_1 != null)
			{
				this.eventHandler_1(this, null);
				return;
			}
		}
		else if (!this.bool_4)
		{
			this.method_33();
			if (this.eventHandler_2 != null)
			{
				this.eventHandler_2(this, null);
			}
		}
	}

	// Token: 0x06004C9C RID: 19612 RVA: 0x001EE4FC File Offset: 0x001EC6FC
	private void method_32()
	{
		int num = GClass1405.smethod_0(this);
		object object_;
		if (this.gclass1413_1 != null)
		{
			object_ = GClass1405.object_0;
			lock (object_)
			{
				this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1360.GClass1403.spriteCallbacks.method_0));
			}
			GClass1413 gclass = this.gclass1413_1.Clone();
			gclass.gstruct84_0 = this.gstruct84_1;
			GEnum201 genum201_ = this.gclass1413_1.genum201_0;
			if (genum201_ != GEnum201.Fade)
			{
				if (genum201_ != GEnum201.Scale)
				{
					if (genum201_ == GEnum201.Rotation)
					{
						gclass.float_0 = this.float_1;
					}
				}
				else
				{
					gclass.float_0 = this.float_2;
				}
			}
			else
			{
				gclass.float_0 = this.float_3;
			}
			gclass.gstruct88_0 = this.gstruct88_0;
			int num2 = this.gclass1413_1.method_0();
			gclass.int_0 = num;
			gclass.int_1 = num + num2;
			gclass.byte_0 = 1;
			this.list_0.Add(gclass);
		}
		if (this.list_2 == null)
		{
			return;
		}
		object_ = GClass1405.object_0;
		lock (object_)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1360.GClass1403.spriteCallbacks.method_1));
		}
		bool flag2 = true;
		foreach (GClass1413 gclass2 in this.list_2)
		{
			GClass1360.GClass1404 applyHoverTransformationsClosure = new GClass1360.GClass1404();
			applyHoverTransformationsClosure.gclass1413_0 = gclass2.Clone();
			if (flag2)
			{
				this.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == applyHoverTransformationsClosure.gclass1413_0.genum201_0);
				applyHoverTransformationsClosure.gclass1413_0.gstruct84_0 = this.gstruct84_1;
				GEnum201 genum201_ = applyHoverTransformationsClosure.gclass1413_0.genum201_0;
				if (genum201_ != GEnum201.Fade)
				{
					if (genum201_ != GEnum201.Scale)
					{
						if (genum201_ == GEnum201.Rotation)
						{
							applyHoverTransformationsClosure.gclass1413_0.float_0 = this.float_1;
						}
					}
					else
					{
						applyHoverTransformationsClosure.gclass1413_0.float_0 = this.float_2;
					}
				}
				else
				{
					applyHoverTransformationsClosure.gclass1413_0.float_0 = this.float_3;
				}
				applyHoverTransformationsClosure.gclass1413_0.gstruct88_0 = this.gstruct88_0;
				flag2 = false;
			}
			applyHoverTransformationsClosure.gclass1413_0.int_0 += num;
			applyHoverTransformationsClosure.gclass1413_0.int_1 += num;
			applyHoverTransformationsClosure.gclass1413_0.byte_0 = 1;
			this.list_0.Add(applyHoverTransformationsClosure.gclass1413_0);
		}
	}

	// Token: 0x06004C9D RID: 19613 RVA: 0x001EE7FC File Offset: 0x001EC9FC
	private void method_33()
	{
		int num = GClass1405.smethod_0(this);
		object object_;
		if (this.gclass1413_1 != null)
		{
			object_ = GClass1405.object_0;
			lock (object_)
			{
				this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1360.GClass1403.spriteCallbacks.method_2));
			}
			GClass1413 gclass = this.gclass1413_1.method_1();
			gclass.gstruct84_0 = this.gstruct84_1;
			GEnum201 genum201_ = this.gclass1413_1.genum201_0;
			if (genum201_ != GEnum201.Fade)
			{
				if (genum201_ != GEnum201.Scale)
				{
					if (genum201_ == GEnum201.Rotation)
					{
						gclass.float_0 = this.float_1;
					}
				}
				else
				{
					gclass.float_0 = this.float_2;
				}
			}
			else
			{
				gclass.float_0 = this.float_3;
			}
			gclass.gstruct88_0 = this.gstruct88_0;
			int num2 = this.gclass1413_1.method_0();
			gclass.int_0 = num;
			gclass.int_1 = num + num2;
			gclass.byte_0 = 1;
			this.list_0.Add(gclass);
		}
		if (this.list_3 == null)
		{
			return;
		}
		object_ = GClass1405.object_0;
		lock (object_)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1360.GClass1403.spriteCallbacks.method_3));
		}
		bool flag2 = true;
		foreach (GClass1413 gclass2 in this.list_3)
		{
			GClass1413 gclass3 = gclass2.Clone();
			if (flag2)
			{
				gclass3.gstruct84_0 = this.gstruct84_1;
				GEnum201 genum201_ = gclass3.genum201_0;
				if (genum201_ != GEnum201.Fade)
				{
					if (genum201_ != GEnum201.Scale)
					{
						if (genum201_ == GEnum201.Rotation)
						{
							gclass3.float_0 = this.float_1;
						}
					}
					else
					{
						gclass3.float_0 = this.float_2;
					}
				}
				else
				{
					gclass3.float_0 = this.float_3;
				}
				gclass3.gstruct88_0 = this.gstruct88_0;
				flag2 = false;
			}
			gclass3.int_0 += num;
			gclass3.int_1 += num;
			gclass3.byte_0 = 1;
			this.list_0.Add(gclass3);
		}
	}

	// Token: 0x06004C9E RID: 19614 RVA: 0x001EEA38 File Offset: 0x001ECC38
	internal virtual void ResetSourceRectangle()
	{
		if (this.gclass1380_0 != null && !this.gclass1380_0.method_4())
		{
			this.int_7 = this.gclass1380_0.method_2();
			this.int_6 = this.gclass1380_0.method_3();
		}
		this.int_3 = this.int_7;
		this.int_2 = this.int_6;
		this.int_5 = 0;
		this.int_4 = 0;
	}

	// Token: 0x06004C9F RID: 19615 RVA: 0x001EEAA4 File Offset: 0x001ECCA4
	internal virtual void UpdateOriginOffset()
	{
		switch (this.genum275_0)
		{
		case GEnum275.TopLeft:
			this.gstruct84_5 = GStruct84.Zero;
			return;
		case GEnum275.Centre:
			this.gstruct84_5 = new GStruct84((float)this.int_7 / 2f, (float)this.int_6 / 2f);
			return;
		case GEnum275.CentreLeft:
			this.gstruct84_5 = new GStruct84(0f, (float)this.int_6 / 2f);
			return;
		case GEnum275.TopRight:
			this.gstruct84_5 = new GStruct84((float)this.int_7, 0f);
			break;
		case GEnum275.BottomCentre:
			this.gstruct84_5 = new GStruct84((float)this.int_7 / 2f, (float)this.int_6);
			return;
		case GEnum275.TopCentre:
			this.gstruct84_5 = new GStruct84((float)this.int_7 / 2f, 0f);
			return;
		case GEnum275.Custom:
			break;
		case GEnum275.CentreRight:
			this.gstruct84_5 = new GStruct84((float)this.int_7, (float)this.int_6 / 2f);
			return;
		case GEnum275.BottomLeft:
			this.gstruct84_5 = new GStruct84(0f, (float)this.int_6);
			return;
		case GEnum275.BottomRight:
			this.gstruct84_5 = new GStruct84((float)this.int_7, (float)this.int_6);
			return;
		default:
			return;
		}
	}

	// Token: 0x06004CA0 RID: 19616 RVA: 0x001EEBE0 File Offset: 0x001ECDE0
	internal void method_34(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_1;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004CA1 RID: 19617 RVA: 0x001EEC18 File Offset: 0x001ECE18
	internal void method_35(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_1;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004CA2 RID: 19618 RVA: 0x001EEC50 File Offset: 0x001ECE50
	internal void method_36(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_2;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_2, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004CA3 RID: 19619 RVA: 0x001EEC88 File Offset: 0x001ECE88
	internal void method_37(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_2;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_2, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004CA4 RID: 19620 RVA: 0x001EECC0 File Offset: 0x001ECEC0
	internal GClass1413 method_38(GStruct88 gstruct88_2, int int_8, bool bool_17, GEnum264 genum264_0)
	{
		if (!bool_17 && this.gstruct88_0 == gstruct88_2 && this.list_0.Count == 0)
		{
			return null;
		}
		object object_ = GClass1405.object_0;
		lock (object_)
		{
			this.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Colour);
		}
		if (int_8 == 0)
		{
			this.gstruct88_0 = gstruct88_2;
			return null;
		}
		GClass1413 gclass = new GClass1413(this.gstruct88_0, gstruct88_2, GClass1187.smethod_28(this.genum263_0) - (int)GClass1187.double_8, GClass1187.smethod_28(this.genum263_0) + int_8)
		{
			genum264_0 = genum264_0
		};
		this.list_0.Add(gclass);
		return gclass;
	}

	// Token: 0x06004CA5 RID: 19621 RVA: 0x001EED94 File Offset: 0x001ECF94
	internal void method_39(GStruct88 gstruct88_2, int int_8)
	{
		if (this.gstruct88_0 == gstruct88_2)
		{
			return;
		}
		GStruct88 gstruct88_3 = this.gstruct88_0;
		object object_ = GClass1405.object_0;
		lock (object_)
		{
			GClass1413 gclass = this.list_0.Find((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Colour);
			if (gclass != null && gclass.byte_0 != 51)
			{
				return;
			}
			if (gclass != null)
			{
				gstruct88_3 = gclass.gstruct88_1;
			}
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1360.GClass1403.spriteCallbacks.method_4));
		}
		GClass1413 gclass2 = new GClass1413(gstruct88_2, gstruct88_3, GClass1187.smethod_28(this.genum263_0) - (int)GClass1187.double_8, GClass1187.smethod_28(this.genum263_0) + int_8);
		gclass2.byte_0 = 51;
		this.list_0.Add(gclass2);
	}

	// Token: 0x06004CA6 RID: 19622 RVA: 0x001EEE84 File Offset: 0x001ED084
	internal override void ReleaseResources(bool bool_17)
	{
		if (this.bool_6 && !this.bool_14)
		{
			base.method_1();
			this.eventHandler_1 = null;
			this.eventHandler_2 = null;
		}
		if (this.eventHandler_3 != null)
		{
			this.eventHandler_3(this.bool_6, null);
		}
		if (this.bool_6 && this.gclass1380_0 != null)
		{
			this.gclass1380_0.Dispose();
			this.gclass1380_0 = null;
		}
		this.gdelegate130_0 = null;
	}

	// Token: 0x06004CA7 RID: 19623 RVA: 0x001EEF00 File Offset: 0x001ED100
	public virtual GClass1360 Clone()
	{
		GClass1360 gclass = new GClass1360(this.GetTexture(), this.genum196_0, this.genum275_0, this.genum263_0, this.gstruct84_0, this.float_0, this.bool_0, this.gstruct88_0, this.object_0)
		{
			gstruct84_5 = this.gstruct84_5,
			gstruct84_1 = this.gstruct84_1,
			int_4 = this.int_4,
			int_5 = this.int_5,
			int_3 = this.int_3,
			int_2 = this.int_2,
			gstruct84_2 = this.gstruct84_2,
			bool_7 = this.bool_7,
			gclass1380_0 = this.gclass1380_0,
			bool_3 = this.bool_3,
			float_2 = this.float_2,
			float_3 = this.float_3
		};
		foreach (GClass1413 gclass2 in this.list_0)
		{
			if (!gclass2.bool_1)
			{
				gclass.list_0.Add(gclass2.Clone());
			}
		}
		if (this.list_1 != null)
		{
			gclass.list_1 = new List<GClass1423>(this.list_1.Count);
			foreach (GClass1423 gclass3 in this.list_1)
			{
				gclass.list_1.Add(gclass3.Clone());
			}
		}
		return gclass;
	}

	// Token: 0x06004CA8 RID: 19624 RVA: 0x001EF0A0 File Offset: 0x001ED2A0
	public void method_40(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_3;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_3, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004CA9 RID: 19625 RVA: 0x0003586E File Offset: 0x00033A6E
	public bool method_41()
	{
		return this.gstruct84_2.Y < 0f;
	}

	// Token: 0x06004CAA RID: 19626 RVA: 0x00035882 File Offset: 0x00033A82
	public void method_42(bool bool_17)
	{
		if (this.method_41() != bool_17)
		{
			this.gstruct84_2.Y = 0f - this.gstruct84_2.Y;
		}
	}

	// Token: 0x06004CAB RID: 19627 RVA: 0x000358A9 File Offset: 0x00033AA9
	public bool method_43()
	{
		return this.gstruct84_2.X < 0f;
	}

	// Token: 0x06004CAC RID: 19628 RVA: 0x000358BD File Offset: 0x00033ABD
	public void method_44(bool bool_17)
	{
		if (this.method_43() != bool_17)
		{
			this.gstruct84_2.X = 0f - this.gstruct84_2.X;
		}
	}

	// Token: 0x06004CAD RID: 19629 RVA: 0x001EF0D8 File Offset: 0x001ED2D8
	internal void method_45(bool bool_17, bool bool_18)
	{
		float num = (float)GClass1187.gclass1433_0.method_1() / (float)this.int_6;
		float num2 = (float)GClass1187.gclass1433_0.method_0() / (float)this.int_7;
		if (num > num2 && !bool_18)
		{
			num2 = num;
		}
		if (this.genum196_0 != (GEnum196)3 && this.genum196_0 != (GEnum196)4)
		{
			num2 *= 1.6f;
			num *= 1.6f;
		}
		if ((float)this.int_7 / (float)this.int_6 > 1.34f)
		{
			this.float_2 = num2;
			return;
		}
		switch (GClass1486.gclass1494_12.GetValue())
		{
		case GEnum211.Letterbox:
			this.float_2 = num;
			return;
		case GEnum211.WidescreenConservative:
			this.float_2 = (bool_17 ? num2 : num);
			return;
		case GEnum211.WidescreenAlways:
			this.float_2 = num2;
			return;
		default:
			return;
		}
	}

	// Token: 0x06004CAE RID: 19630 RVA: 0x001EF194 File Offset: 0x001ED394
	public void method_46(int int_8, int int_9, GEnum264 genum264_0)
	{
		if (this.list_0.Count == 1)
		{
			GClass1413 gclass = this.list_0[0];
			if (gclass.genum201_0 == GEnum201.ClippingWidth && gclass.float_1 == (float)int_8 && gclass.int_1 - gclass.int_0 == int_9)
			{
				return;
			}
		}
		object object_ = GClass1405.object_0;
		lock (object_)
		{
			this.list_0.RemoveAll(new Predicate<GClass1413>(GClass1360.GClass1403.spriteCallbacks.method_5));
		}
		if (this.int_3 != int_8)
		{
			GClass1413 gclass2 = new GClass1413(GEnum201.ClippingWidth, (float)this.int_3, (float)int_8, GClass1187.smethod_28(this.genum263_0) - (int)GClass1187.double_8, GClass1187.smethod_28(this.genum263_0) + int_9, (GEnum264)0);
			gclass2.genum264_0 = genum264_0;
			this.list_0.Add(gclass2);
		}
	}

	// Token: 0x06004CAF RID: 19631 RVA: 0x001EF27C File Offset: 0x001ED47C
	internal virtual bool ContainsPoint(GStruct84 gstruct84_9, int int_8)
	{
		return this.method_47(int_8).method_9(gstruct84_9, this.gstruct84_3, this.float_1);
	}

	// Token: 0x06004CB0 RID: 19632 RVA: 0x001EF2A8 File Offset: 0x001ED4A8
	private GStruct182 method_47(int int_8)
	{
		if (int_8 == 0)
		{
			return this.gstruct182_0;
		}
		return GStruct182.smethod_1(this.gstruct182_0, Math.Max(0f, ((float)int_8 - this.gstruct182_0.Width) * 0.5f), Math.Max(0f, ((float)int_8 - this.gstruct182_0.Height) * 0.5f));
	}

	// Token: 0x040038EF RID: 14575
	internal bool bool_7;

	// Token: 0x040038F0 RID: 14576
	internal bool bool_8;

	// Token: 0x040038F1 RID: 14577
	internal GStruct88 gstruct88_1;

	// Token: 0x040038F2 RID: 14578
	internal GStruct84 gstruct84_3;

	// Token: 0x040038F3 RID: 14579
	private bool bool_9;

	// Token: 0x040038F4 RID: 14580
	internal bool bool_10;

	// Token: 0x040038F5 RID: 14581
	internal int int_2;

	// Token: 0x040038F6 RID: 14582
	internal int int_3;

	// Token: 0x040038F7 RID: 14583
	internal int int_4;

	// Token: 0x040038F8 RID: 14584
	internal int int_5;

	// Token: 0x040038F9 RID: 14585
	internal int int_6;

	// Token: 0x040038FA RID: 14586
	internal int int_7;

	// Token: 0x040038FB RID: 14587
	internal bool? nullable_2;

	// Token: 0x040038FC RID: 14588
	internal GEnum196 genum196_0;

	// Token: 0x040038FD RID: 14589
	internal GClass1413 gclass1413_1;

	// Token: 0x040038FE RID: 14590
	internal List<GClass1413> list_2;

	// Token: 0x040038FF RID: 14591
	internal List<GClass1413> list_3;

	// Token: 0x04003900 RID: 14592
	internal float float_4;

	// Token: 0x04003901 RID: 14593
	internal GStruct84 gstruct84_4;

	// Token: 0x04003902 RID: 14594
	internal GClass1380 gclass1380_0;

	// Token: 0x04003903 RID: 14595
	internal GStruct84 gstruct84_5;

	// Token: 0x04003904 RID: 14596
	internal GEnum275 genum275_0;

	// Token: 0x04003905 RID: 14597
	internal GStruct182 gstruct182_0;

	// Token: 0x04003906 RID: 14598
	private bool bool_11;

	// Token: 0x04003907 RID: 14599
	internal string string_0;

	// Token: 0x04003908 RID: 14600
	internal bool bool_12;

	// Token: 0x04003909 RID: 14601
	internal bool bool_13;

	// Token: 0x0400390A RID: 14602
	internal float float_5;

	// Token: 0x0400390B RID: 14603
	private GDelegate130 gdelegate130_0;

	// Token: 0x0400390C RID: 14604
	private EventHandler eventHandler_1;

	// Token: 0x0400390D RID: 14605
	private EventHandler eventHandler_2;

	// Token: 0x0400390E RID: 14606
	internal bool bool_14;

	// Token: 0x0400390F RID: 14607
	private EventHandler eventHandler_3;

	// Token: 0x04003910 RID: 14608
	protected GStruct84 gstruct84_6;

	// Token: 0x04003911 RID: 14609
	protected GStruct84 gstruct84_7;

	// Token: 0x04003912 RID: 14610
	protected float float_6;

	// Token: 0x04003913 RID: 14611
	protected GStruct84 gstruct84_8;

	// Token: 0x04003914 RID: 14612
	private GStruct83 gstruct83_0;

	// Token: 0x04003915 RID: 14613
	internal bool bool_15 = true;

	// Token: 0x04003916 RID: 14614
	internal float float_7;

	// Token: 0x04003917 RID: 14615
	internal bool bool_16;

	// Token: 0x04003918 RID: 14616
	internal float float_8;

	// Token: 0x02000AC7 RID: 2759
	[Serializable]
	public sealed class GClass1403
	{
		// Token: 0x06004CB1 RID: 19633 RVA: 0x0001E859 File Offset: 0x0001CA59
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 1;
		}

		// Token: 0x06004CB2 RID: 19634 RVA: 0x0001E859 File Offset: 0x0001CA59
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 1;
		}

		// Token: 0x06004CB3 RID: 19635 RVA: 0x0001E859 File Offset: 0x0001CA59
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 1;
		}

		// Token: 0x06004CB4 RID: 19636 RVA: 0x0001E859 File Offset: 0x0001CA59
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 1;
		}

		// Token: 0x06004CB5 RID: 19637 RVA: 0x0001F088 File Offset: 0x0001D288
		internal bool method_4(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Colour;
		}

		// Token: 0x06004CB6 RID: 19638 RVA: 0x000358E4 File Offset: 0x00033AE4
		internal bool method_5(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.ClippingWidth;
		}

		// Token: 0x04003919 RID: 14617
		public static readonly GClass1360.GClass1403 spriteCallbacks = new GClass1360.GClass1403();

		// Token: 0x0400391A RID: 14618
		public static Predicate<GClass1413> predicate;

		// Token: 0x0400391B RID: 14619
		public static Predicate<GClass1413> predicate2;

		// Token: 0x0400391C RID: 14620
		public static Predicate<GClass1413> predicate3;

		// Token: 0x0400391D RID: 14621
		public static Predicate<GClass1413> predicate4;

		// Token: 0x0400391E RID: 14622
		public static Predicate<GClass1413> predicate5;

		// Token: 0x0400391F RID: 14623
		public static Predicate<GClass1413> predicate6;

		// Token: 0x04003920 RID: 14624
		public static Predicate<GClass1413> predicate7;

		// Token: 0x04003921 RID: 14625
		public static Predicate<GClass1413> predicate8;

		// Token: 0x04003922 RID: 14626
		public static Predicate<GClass1413> predicate9;
	}

	// Token: 0x02000AC8 RID: 2760
	public sealed class GClass1404
	{
		// Token: 0x04003923 RID: 14627
		public GClass1413 gclass1413_0;
	}
}
