using System;

// Token: 0x02000AF7 RID: 2807
public sealed class GClass1370 : GClass1367
{
	// Token: 0x06004E1C RID: 19996 RVA: 0x001F6454 File Offset: 0x001F4654
	internal GClass1370(string string_2, float float_10, GStruct84 gstruct84_12, GStruct84 gstruct84_13, float float_11, bool bool_27, GStruct88 gstruct88_5, bool bool_28 = true) : base(string_2, float_10, gstruct84_12, gstruct84_13, float_11, bool_27, gstruct88_5, bool_28)
	{
		this.genum275_0 = GEnum275.TopLeft;
		this.float_3 = 0f;
		this.gstruct86_0 = new GStruct86(4f, 4f, 4f, 4f);
		this.genum196_0 = (GEnum196)6;
		base.method_57(new GStruct88(10, 10, 10, 230));
		base.method_59(new GStruct88(80, 80, 80, byte.MaxValue));
	}

	// Token: 0x06004E1D RID: 19997 RVA: 0x0003678E File Offset: 0x0003498E
	internal bool method_72()
	{
		return this.bool_25;
	}

	// Token: 0x06004E1E RID: 19998 RVA: 0x00036796 File Offset: 0x00034996
	private void method_73(bool bool_27)
	{
		this.bool_25 = bool_27;
	}

	// Token: 0x06004E1F RID: 19999 RVA: 0x0003679F File Offset: 0x0003499F
	internal override string GetText()
	{
		return base.GetText();
	}

	// Token: 0x06004E20 RID: 20000 RVA: 0x001F6504 File Offset: 0x001F4704
	internal override void SetText(string string_2)
	{
		this.bool_24 = (!string.IsNullOrEmpty(string_2) && (GClass1340.bool_7 || GClass1340.bool_5));
		if (string.IsNullOrEmpty(string_2) && this.float_3 > 0f)
		{
			this.bool_26 = true;
			return;
		}
		if (this.GetText() != string_2)
		{
			this.bool_26 = false;
			base.SetText(string_2);
			this.gstruct84_9 = GStruct84.Zero;
			if (this.GetTextSize().X > 400f)
			{
				this.gstruct84_9 = new GStruct84(400f, 0f);
			}
		}
	}

	// Token: 0x06004E21 RID: 20001 RVA: 0x000367A7 File Offset: 0x000349A7
	public override bool Draw()
	{
		return base.Draw();
	}

	// Token: 0x06004E22 RID: 20002 RVA: 0x000367AF File Offset: 0x000349AF
	internal void method_74()
	{
		if (this.genum102_0 != (GEnum102)1)
		{
			base.FadeIn(this.int_10, (GEnum264)0, 0);
			this.genum102_0 = (GEnum102)1;
			this.method_73(true);
		}
	}

	// Token: 0x06004E23 RID: 20003 RVA: 0x000367D6 File Offset: 0x000349D6
	internal void method_75()
	{
		if (this.genum102_0 != (GEnum102)0)
		{
			base.method_15(this.int_11, (GEnum264)0, 0);
			this.genum102_0 = (GEnum102)0;
			this.method_73(false);
		}
	}

	// Token: 0x06004E24 RID: 20004 RVA: 0x001F659C File Offset: 0x001F479C
	public override GEnum273 Update()
	{
		if (this.float_3 <= 0f && !this.bool_24)
		{
			if (this.bool_26 && this.float_3 == 0f)
			{
				this.SetText(null);
			}
			this.double_0 = 0.0;
		}
		else
		{
			base.method_65(9f - (float)(GClass1187.gclass1433_0.int_1 - 1024) / 256f);
			GStruct84 gstruct = this.GetTextSize() * GClass1187.gclass1433_0.method_2();
			GStruct84 gstruct2 = GClass1340.smethod_20() + gstruct - new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1) + GClass1370.gstruct84_11 * GClass1187.gclass1433_0.method_2() * 2f;
			GStruct84 gstruct3 = (GClass1340.smethod_20() + GClass1370.gstruct84_11) / GClass1187.gclass1433_0.method_2();
			if (gstruct3.X > (float)(GClass1187.gclass1433_0.int_0 - 120) && gstruct.X < (float)(GClass1187.gclass1433_0.int_0 - 120))
			{
				gstruct3.X -= (gstruct.X + 20f) / GClass1187.gclass1433_0.method_2();
			}
			else if (gstruct2.X > 0f)
			{
				gstruct3.X -= gstruct2.X / GClass1187.gclass1433_0.method_2();
			}
			if (gstruct3.Y > (float)(GClass1187.gclass1433_0.int_1 - 80) && gstruct.Y < (float)(GClass1187.gclass1433_0.int_1 - 80))
			{
				gstruct3.Y -= (gstruct.Y + 20f) / GClass1187.gclass1433_0.method_2();
			}
			else if (gstruct2.Y > 0f)
			{
				gstruct3.Y -= gstruct2.Y / GClass1187.gclass1433_0.method_2();
			}
			this.gstruct84_1 = gstruct3;
		}
		if (this.bool_24 && !this.method_72())
		{
			this.double_0 += GClass1187.double_8;
			if (this.double_0 > this.double_1)
			{
				this.method_74();
			}
		}
		else if (!this.bool_24 && this.method_72())
		{
			this.method_75();
		}
		return base.Update();
	}

	// Token: 0x04003A42 RID: 14914
	internal bool bool_24;

	// Token: 0x04003A43 RID: 14915
	private bool bool_25;

	// Token: 0x04003A44 RID: 14916
	private double double_0;

	// Token: 0x04003A45 RID: 14917
	private static readonly GStruct84 gstruct84_11 = new GStruct84(10f, 10f);

	// Token: 0x04003A46 RID: 14918
	internal int int_10 = 200;

	// Token: 0x04003A47 RID: 14919
	internal int int_11 = 200;

	// Token: 0x04003A48 RID: 14920
	private GEnum102 genum102_0 = (GEnum102)2;

	// Token: 0x04003A49 RID: 14921
	internal double double_1 = 120.0;

	// Token: 0x04003A4A RID: 14922
	private bool bool_26;
}
