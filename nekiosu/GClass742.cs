using System;

// Token: 0x0200054F RID: 1359
[Attribute2]
public class GClass742
{
	// Token: 0x060029B4 RID: 10676 RVA: 0x000200FA File Offset: 0x0001E2FA
	internal GClass742(GClass1405 gclass1405_1) : this(gclass1405_1, new GStruct84(6f, 0f), true, 0.96f, true, true)
	{
	}

	// Token: 0x060029B5 RID: 10677 RVA: 0x000F75EC File Offset: 0x000F57EC
	internal GClass742(GClass1405 gclass1405_1, GStruct84 gstruct84_2, bool bool_0, float float_1, bool bool_1, bool bool_2)
	{
		this.gclass1405_0 = gclass1405_1;
		this.float_0 = float_1;
		if (GClass1187.bool_6)
		{
			float_1 *= 1.4f;
		}
		float num = gstruct84_2.Y;
		this.gstruct84_1 = GStruct84.Zero;
		if (bool_1)
		{
			this.gclass1368_0 = new GClass1368("00000000", GClass651.HudSkin.FontScore, (float)GClass651.HudSkin.FontScoreOverlap, bool_0 ? ((GEnum196)8) : ((GEnum196)6), bool_0 ? GEnum275.TopRight : GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 0f), 0.95f, true, GStruct88.White, true, (GEnum199)7);
			this.gclass1368_0.bool_24 = true;
			this.gstruct84_1 = this.gclass1368_0.GetTextSize() * 0.625f * float_1;
			this.gclass1368_0.gstruct84_1 = new GStruct84(gstruct84_2.X, num);
			this.gclass1368_0.float_2 = float_1;
			num += this.gstruct84_1.Y;
		}
		if (GClass651.smethod_20())
		{
			num += 3f;
		}
		if (bool_2)
		{
			this.gclass1368_1 = new GClass1368("00.00%", GClass651.HudSkin.FontScore, (float)GClass651.HudSkin.FontScoreOverlap, bool_0 ? ((GEnum196)8) : ((GEnum196)6), bool_0 ? GEnum275.TopRight : GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 0f), 0.95f, true, GStruct88.White, true, (GEnum199)7);
			this.gclass1368_1.float_2 = float_1 * (bool_1 ? 0.6f : 1f);
			this.gclass1368_1.bool_24 = true;
			this.gclass1368_1.gstruct84_1 = new GStruct84(gstruct84_2.X, num);
			this.gstruct84_0 = this.gclass1368_1.gstruct84_1 + new GStruct84(this.gclass1368_1.GetTextSize().X * 0.625f * this.gclass1368_1.float_2 + 24f, this.gclass1368_1.GetTextSize().Y * 0.625f * this.gclass1368_1.float_2 / 2f);
		}
		gclass1405_1.method_11(this.gclass1368_0);
		gclass1405_1.method_11(this.gclass1368_1);
	}

	// Token: 0x060029B6 RID: 10678 RVA: 0x000F7814 File Offset: 0x000F5A14
	internal bool method_0(out GStruct84 gstruct84_2, out float float_1)
	{
		gstruct84_2 = GStruct84.Zero;
		float_1 = 1f;
		if (this.gclass1368_1 == null)
		{
			return false;
		}
		float_1 = this.gclass1368_1.float_2;
		gstruct84_2 = new GStruct84(this.gclass1368_1.gstruct84_1.X, this.gclass1368_1.gstruct84_1.Y + this.gclass1368_1.GetTextSize().Y * 0.625f * this.gclass1368_1.float_2 + 2f);
		return true;
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x060029B7 RID: 10679 RVA: 0x0002011A File Offset: 0x0001E31A
	internal GClass1360 ScoreSprite
	{
		get
		{
			return this.gclass1368_0;
		}
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x060029B8 RID: 10680 RVA: 0x00020122 File Offset: 0x0001E322
	internal GClass1360 AccuracySprite
	{
		get
		{
			return this.gclass1368_1;
		}
	}

	// Token: 0x060029B9 RID: 10681 RVA: 0x0002012A File Offset: 0x0001E32A
	internal float method_1()
	{
		if (this.gclass1368_0 != null)
		{
			return (float)this.gclass1368_0.int_2 / 1.6f;
		}
		return 0f;
	}

	// Token: 0x060029BA RID: 10682 RVA: 0x000F78A0 File Offset: 0x000F5AA0
	internal void method_2()
	{
		if (this.gclass1368_1 != null && this.double_1 != this.double_2)
		{
			if (Math.Abs(this.double_1 - this.double_2) < 0.005)
			{
				this.double_1 = this.double_2;
			}
			else if (GClass1187.double_0 > 0.0)
			{
				this.double_1 = this.double_2 + (this.double_1 - this.double_2) * Math.Pow(0.5, GClass1187.double_0);
			}
			this.gclass1368_1.SetText(string.Format("{0:00.00}%", this.double_1));
		}
		if (this.gclass1368_0 != null && this.double_0 != (double)this.int_0)
		{
			int num = (int)Math.Round(this.double_0);
			if (Math.Abs(this.double_0 - (double)this.int_0) < 0.5)
			{
				this.double_0 = (double)this.int_0;
			}
			else if (GClass1187.double_0 > 0.0)
			{
				this.double_0 = (double)this.int_0 + (this.double_0 - (double)this.int_0) * Math.Pow(0.75, GClass1187.double_0);
			}
			int num2 = (int)Math.Round(this.double_0);
			if (num != num2)
			{
				this.gclass1368_0.SetText(string.Format("{0:00000000}", num2));
			}
		}
	}

	// Token: 0x060029BB RID: 10683 RVA: 0x0002014C File Offset: 0x0001E34C
	internal virtual void SetScore(int int_1)
	{
		this.int_0 = int_1;
	}

	// Token: 0x060029BC RID: 10684 RVA: 0x00020155 File Offset: 0x0001E355
	internal void method_3(float float_1)
	{
		this.double_2 = Math.Round((double)float_1, 2);
	}

	// Token: 0x060029BD RID: 10685 RVA: 0x00020165 File Offset: 0x0001E365
	internal void Hide()
	{
		if (this.gclass1368_0 != null)
		{
			this.gclass1368_0.method_15(0, (GEnum264)0, 0);
		}
		if (this.gclass1368_1 != null)
		{
			this.gclass1368_1.method_15(0, (GEnum264)0, 0);
		}
	}

	// Token: 0x04001E52 RID: 7762
	protected readonly GClass1405 gclass1405_0;

	// Token: 0x04001E53 RID: 7763
	protected readonly GClass1368 gclass1368_0;

	// Token: 0x04001E54 RID: 7764
	protected readonly GClass1368 gclass1368_1;

	// Token: 0x04001E55 RID: 7765
	private double double_0;

	// Token: 0x04001E56 RID: 7766
	private double double_1;

	// Token: 0x04001E57 RID: 7767
	internal int int_0;

	// Token: 0x04001E58 RID: 7768
	internal double double_2;

	// Token: 0x04001E59 RID: 7769
	internal GStruct84 gstruct84_0;

	// Token: 0x04001E5A RID: 7770
	protected GStruct84 gstruct84_1;

	// Token: 0x04001E5B RID: 7771
	protected float float_0;
}
