using System;
using System.Threading;

// Token: 0x02000A6F RID: 2671
public sealed class GClass1362 : GClass1360
{
	// Token: 0x06004A0A RID: 18954 RVA: 0x001DFE68 File Offset: 0x001DE068
	internal GClass1362(GClass1380[] gclass1380_2, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_9, float float_9, bool bool_21, GStruct88 gstruct88_2) : this(gclass1380_2, genum196_1, genum275_1, genum263_1, gstruct84_9, float_9, bool_21, gstruct88_2, null)
	{
	}

	// Token: 0x06004A0B RID: 18955 RVA: 0x001DFE8C File Offset: 0x001DE08C
	internal GClass1362(GClass1380[] gclass1380_2, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_9, float float_9, bool bool_21, GStruct88 gstruct88_2, object object_1) : base((gclass1380_2 == null || gclass1380_2.Length == 0) ? null : gclass1380_2[0], genum196_1, genum275_1, genum263_1, gstruct84_9, float_9, bool_21, gstruct88_2, object_1)
	{
		if (gclass1380_2 != null)
		{
			this.method_54(gclass1380_2);
		}
	}

	// Token: 0x06004A0C RID: 18956 RVA: 0x001DFEE4 File Offset: 0x001DE0E4
	internal void method_48(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = this.gdelegate130_1;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004A0D RID: 18957 RVA: 0x001DFF1C File Offset: 0x001DE11C
	internal override void SetIsReversed(bool bool_21)
	{
		if (base.GetIsReversed() == bool_21)
		{
			return;
		}
		if (!this.bool_19 && this.double_0 > 0.0)
		{
			double num = (double)GClass1405.smethod_0(this);
			if (this.double_1 < num)
			{
				int num2 = this.method_50() + 1;
				double num3 = (num - this.double_1) / this.double_0;
				double num4 = Math.Floor(num3 / (double)num2) * (double)num2;
				double num5 = (double)this.method_50() - (num3 - num4);
				this.double_1 = num - (num4 + num5) * this.double_0;
			}
		}
		base.SetIsReversed(bool_21);
	}

	// Token: 0x06004A0E RID: 18958 RVA: 0x001DFFAC File Offset: 0x001DE1AC
	internal void method_49(int int_12)
	{
		if (int_12 < 0)
		{
			int_12 = 0;
		}
		this.int_9 = ((this.genum204_0 == GEnum204.LoopOnce) ? Math.Min(int_12, this.method_50()) : (int_12 % (this.method_50() + 1)));
		double num = (double)GClass1405.smethod_0(this);
		int num2 = this.GetIsReversed() ? (int_12 - this.int_9 + (this.method_50() - this.int_9)) : int_12;
		this.double_1 = num - (double)num2 * this.double_0;
		this.bool_19 = false;
	}

	// Token: 0x06004A0F RID: 18959 RVA: 0x00033CC9 File Offset: 0x00031EC9
	public int method_50()
	{
		if (this.method_57())
		{
			return this.method_55().Length - 1;
		}
		return this.int_8 - 1;
	}

	// Token: 0x06004A10 RID: 18960 RVA: 0x00033CE6 File Offset: 0x00031EE6
	internal double method_51()
	{
		return this.double_0;
	}

	// Token: 0x06004A11 RID: 18961 RVA: 0x001E002C File Offset: 0x001DE22C
	internal void method_52(double double_2)
	{
		if (this.double_0 == double_2)
		{
			return;
		}
		if (!this.bool_19 && this.double_0 > 0.0)
		{
			double num = (double)GClass1405.smethod_0(this);
			if (this.double_1 < num)
			{
				double num2 = (num - this.double_1) / this.double_0;
				this.double_1 = ((this.genum204_0 != GEnum204.LoopOnce || num2 <= (double)this.method_50()) ? (num - num2 * double_2) : (this.double_1 + (double)this.method_50() * this.double_0 - (double)this.method_50() * double_2));
			}
		}
		this.double_0 = double_2;
	}

	// Token: 0x06004A12 RID: 18962 RVA: 0x00033CEE File Offset: 0x00031EEE
	internal GClass1380[] method_53()
	{
		return this.gclass1380_1;
	}

	// Token: 0x06004A13 RID: 18963 RVA: 0x001E00C4 File Offset: 0x001DE2C4
	internal void method_54(GClass1380[] gclass1380_2)
	{
		if (gclass1380_2 == this.gclass1380_1)
		{
			return;
		}
		this.gclass1380_1 = gclass1380_2;
		if (this.gclass1380_1 != null)
		{
			this.int_8 = this.gclass1380_1.Length;
			if (this.int_8 > 0)
			{
				base.SetTexture(this.gclass1380_1[0]);
			}
			else
			{
				base.SetTexture(null);
			}
		}
		else
		{
			this.int_8 = 0;
		}
		this.int_10 = 0;
		this.method_58();
	}

	// Token: 0x06004A14 RID: 18964 RVA: 0x00033CF6 File Offset: 0x00031EF6
	internal int[] method_55()
	{
		return this.int_11;
	}

	// Token: 0x06004A15 RID: 18965 RVA: 0x00033CFE File Offset: 0x00031EFE
	internal void method_56(int[] int_12)
	{
		if (this.int_11 != int_12)
		{
			this.int_11 = int_12;
			this.method_58();
		}
	}

	// Token: 0x06004A16 RID: 18966 RVA: 0x00033D16 File Offset: 0x00031F16
	public bool method_57()
	{
		return this.method_55() != null;
	}

	// Token: 0x06004A17 RID: 18967 RVA: 0x00033D21 File Offset: 0x00031F21
	internal override GClass1380 GetTexture()
	{
		if (this.method_53() != null && this.int_8 != 0)
		{
			return this.gclass1380_0;
		}
		return null;
	}

	// Token: 0x06004A18 RID: 18968 RVA: 0x00033D3B File Offset: 0x00031F3B
	internal void method_58()
	{
		this.bool_19 = true;
		this.bool_20 = false;
		this.int_9 = (this.GetIsReversed() ? this.method_50() : 0);
	}

	// Token: 0x06004A19 RID: 18969 RVA: 0x001E0130 File Offset: 0x001DE330
	public override GEnum273 Update()
	{
		GEnum273 genum = base.Update();
		if (genum != (GEnum273)0)
		{
			return genum;
		}
		this.method_59();
		return (GEnum273)0;
	}

	// Token: 0x06004A1A RID: 18970 RVA: 0x001E0150 File Offset: 0x001DE350
	internal void method_59()
	{
		if (this.int_8 < 2)
		{
			return;
		}
		if (this.bool_18 && this.double_0 > 0.0)
		{
			double num = (double)GClass1405.smethod_0(this);
			if (!this.bool_19 && num < this.double_1)
			{
				this.method_58();
			}
			if (this.bool_19)
			{
				this.double_1 = ((this.list_0.Count > 0) ? ((double)this.list_0[0].int_0) : num);
				this.bool_19 = false;
			}
			int num2 = (int)Math.Floor((num - this.double_1) / this.double_0);
			if (num2 < 0)
			{
				num2 = 0;
			}
			bool flag = false;
			if (this.genum204_0 == GEnum204.LoopOnce)
			{
				if (num2 > this.method_50())
				{
					num2 = this.method_50();
					if (!this.bool_20)
					{
						this.bool_20 = true;
						flag = true;
					}
				}
				else
				{
					this.bool_20 = false;
				}
			}
			else
			{
				num2 %= this.method_50() + 1;
				this.bool_20 = false;
			}
			this.int_9 = (this.GetIsReversed() ? (this.method_50() - num2) : num2);
			if (flag && this.gdelegate130_1 != null)
			{
				this.gdelegate130_1();
			}
		}
		else
		{
			this.method_49(GClass1614.smethod_17(this.int_9, 0, this.method_50()));
		}
		if (this.int_10 == this.int_9)
		{
			return;
		}
		this.gclass1380_0 = (this.method_57() ? this.method_53()[Math.Min(this.method_53().Length - 1, this.method_55()[this.int_9])] : this.method_53()[this.int_9]);
		if (this.GetTexture() != null)
		{
			if (!this.bool_17)
			{
				this.ResetSourceRectangle();
			}
			if (this.genum275_0 != GEnum275.TopLeft)
			{
				this.UpdateOriginOffset();
			}
		}
		this.int_10 = this.int_9;
	}

	// Token: 0x06004A1B RID: 18971 RVA: 0x001E030C File Offset: 0x001DE50C
	internal void method_60()
	{
		if (GClass651.gclass646_0 != null && this.gclass1380_1 != null)
		{
			if (GClass651.gclass646_0.AnimationFramerate > 0)
			{
				this.method_52((double)(1000f / (float)GClass651.gclass646_0.AnimationFramerate));
				return;
			}
			this.method_52((double)(1000f / (float)this.method_53().Length));
		}
	}

	// Token: 0x06004A1C RID: 18972 RVA: 0x001E0364 File Offset: 0x001DE564
	public override GClass1360 Clone()
	{
		GClass1362 gclass = new GClass1362(this.method_53(), this.genum196_0, this.genum275_0, this.genum263_0, this.gstruct84_0, this.float_0, this.bool_0, this.gstruct88_0, this.object_0);
		gclass.method_52(this.method_51());
		gclass.genum204_0 = this.genum204_0;
		foreach (GClass1413 gclass2 in this.list_0)
		{
			gclass.list_0.Add(gclass2.Clone());
		}
		return gclass;
	}

	// Token: 0x04003721 RID: 14113
	public bool bool_17;

	// Token: 0x04003722 RID: 14114
	public GEnum204 genum204_0;

	// Token: 0x04003723 RID: 14115
	internal bool bool_18 = true;

	// Token: 0x04003724 RID: 14116
	internal int int_8;

	// Token: 0x04003725 RID: 14117
	private int int_9;

	// Token: 0x04003726 RID: 14118
	private int int_10;

	// Token: 0x04003727 RID: 14119
	private double double_0 = 16.666666666666668;

	// Token: 0x04003728 RID: 14120
	private double double_1;

	// Token: 0x04003729 RID: 14121
	private bool bool_19 = true;

	// Token: 0x0400372A RID: 14122
	private bool bool_20;

	// Token: 0x0400372B RID: 14123
	private GClass1380[] gclass1380_1;

	// Token: 0x0400372C RID: 14124
	private int[] int_11;

	// Token: 0x0400372D RID: 14125
	private GDelegate130 gdelegate130_1;
}
