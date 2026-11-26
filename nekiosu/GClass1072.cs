using System;
using System.Runtime.CompilerServices;

// Token: 0x020007C7 RID: 1991
public class GClass1072 : GClass1067
{
	// Token: 0x060039F6 RID: 14838 RVA: 0x001821DC File Offset: 0x001803DC
	public GClass1072(GClass1095 gclass1095_1, GStruct84 gstruct84_3, int int_17, bool bool_11, GEnum223 genum223_1, string string_2) : base(gclass1095_1)
	{
		GClass1100 gclass = gclass1095_1 as GClass1100;
		float num = GClass1614.smethod_18((gclass != null) ? gclass.method_61(gstruct84_3.X) : gstruct84_3.X, 0f, 512f);
		if (gclass1095_1.gclass1116_0 != null && gclass1095_1.gclass1116_0.nullable_0 != null && gclass1095_1 is GClass1100)
		{
			num = 512f - num;
		}
		this.gstruct84_0 = new GStruct84(num, 340f);
		this.gstruct84_1 = this.gstruct84_0;
		this.int_0 = int_17;
		this.int_1 = int_17;
		this.genum223_0 = genum223_1;
		this.SetNewCombo(bool_11);
		if (gclass1095_1.gclass1405_0 != null)
		{
			GClass1072.GClass1032 catchFruitClosure = new GClass1072.GClass1032();
			this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("fruit-" + string_2, (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)this.int_0), false, GStruct88.White, null);
			this.list_1.Add(this.gclass1360_0);
			this.list_0.Add(this.gclass1360_0);
			this.gclass1360_0.int_0 = 1;
			this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("fruit-" + string_2 + "-overlay", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)(this.int_0 - 1)), false, GStruct88.White, null);
			this.list_1.Add(this.gclass1360_1);
			this.list_0.Add(this.gclass1360_1);
			this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("fruit-" + string_2, (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)(this.int_0 + 1)), false, GStruct88.TransparentBlack, null);
			this.gclass1360_2.bool_7 = true;
			this.list_1.Add(this.gclass1360_2);
			this.list_0.Add(this.gclass1360_2);
			catchFruitClosure.gclass1413_0 = new GClass1413(new GStruct84(this.gstruct84_0.X, -100f), new GStruct84(this.gstruct84_0.X, 340f), this.int_0 - this.gclass1095_0.int_0, this.int_0, (GEnum264)0);
			GClass1413 gclass1413_ = catchFruitClosure.gclass1413_0;
			gclass1413_.gstruct84_1.Y = gclass1413_.gstruct84_1.Y + (catchFruitClosure.gclass1413_0.gstruct84_1.Y - catchFruitClosure.gclass1413_0.gstruct84_0.Y) * 0.2f;
			catchFruitClosure.gclass1413_0.int_1 += (int)((float)catchFruitClosure.gclass1413_0.method_0() * 0.2f);
			catchFruitClosure.float_0 = GClass1545.smethod_6(-0.2f, 0.2f);
			this.list_1.ForEach(delegate(GClass1360 gclass1360_0)
			{
				gclass1360_0.list_0.Add(catchFruitClosure.gclass1413_0);
				gclass1360_0.float_1 = catchFruitClosure.float_0;
			});
			if ((this.gclass1095_0.gclass615_0 & GEnum148.Hidden) > GEnum148.None)
			{
				GClass1072.GClass1034 @object = new GClass1072.GClass1034
				{
					gclass1413_0 = new GClass1413(GEnum201.Fade, 1f, 0f, int_17 - (int)((double)this.gclass1095_0.int_0 * 0.6), int_17 - (int)((double)this.gclass1095_0.int_0 * 0.44), (GEnum264)0)
				};
				this.list_1.ForEach(new Action<GClass1360>(@object.method_0));
			}
		}
	}

	// Token: 0x060039F7 RID: 14839 RVA: 0x00029FB5 File Offset: 0x000281B5
	public bool method_8()
	{
		return this.gclass1056_0 != null;
	}

	// Token: 0x060039F8 RID: 14840 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool BreaksComboOnMiss()
	{
		return true;
	}

	// Token: 0x060039F9 RID: 14841 RVA: 0x000090C4 File Offset: 0x000072C4
	public override int GetComboNumber()
	{
		return 0;
	}

	// Token: 0x060039FA RID: 14842 RVA: 0x00006E54 File Offset: 0x00005054
	public override void SetComboNumber(int int_17)
	{
	}

	// Token: 0x060039FB RID: 14843 RVA: 0x00029FC0 File Offset: 0x000281C0
	[CompilerGenerated]
	public override bool IsNewCombo()
	{
		return this.bool_10;
	}

	// Token: 0x060039FC RID: 14844 RVA: 0x00029FC8 File Offset: 0x000281C8
	[CompilerGenerated]
	public override void SetNewCombo(bool bool_11)
	{
		this.bool_10 = bool_11;
	}

	// Token: 0x060039FD RID: 14845 RVA: 0x00026CDD File Offset: 0x00024EDD
	public override GStruct84 GetEndPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x060039FE RID: 14846 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetEndPosition(GStruct84 gstruct84_3)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060039FF RID: 14847 RVA: 0x00029FD1 File Offset: 0x000281D1
	internal override bool IsActive()
	{
		return this.gclass1360_0.bool_3;
	}

	// Token: 0x06003A00 RID: 14848 RVA: 0x00029FDE File Offset: 0x000281DE
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		base.SetComboColour(gstruct88_1);
		if (this.gclass1360_0 != null)
		{
			this.gclass1360_0.gstruct88_0 = gstruct88_1;
		}
		this.gstruct88_0 = gstruct88_1;
	}

	// Token: 0x06003A01 RID: 14849 RVA: 0x00182564 File Offset: 0x00180764
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		if (this.bool_9)
		{
			this.genum162_0 = (GEnum162)1024;
			this.PlayHitSound();
		}
		else
		{
			this.genum162_0 = (this.BreaksComboOnMiss() ? ((GEnum162)(-131072)) : ((GEnum162)(-262144)));
		}
		this.ApplyJudgementAnimation(this.genum162_0 > (GEnum162)0);
		return this.genum162_0;
	}

	// Token: 0x06003A02 RID: 14850 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void ApplyJudgementAnimation(bool bool_11)
	{
	}

	// Token: 0x06003A03 RID: 14851 RVA: 0x0001502D File Offset: 0x0001322D
	internal override GClass1056 Clone()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003A04 RID: 14852 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnSelected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003A05 RID: 14853 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void OnDeselected()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003A06 RID: 14854 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetStartTime(int int_17)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003A07 RID: 14855 RVA: 0x001825C4 File Offset: 0x001807C4
	internal override void SetPosition(GStruct84 gstruct84_3, bool bool_11 = false)
	{
		GClass1072.GClass1033 gclass = new GClass1072.GClass1033();
		gclass.gstruct84_0 = gstruct84_3;
		base.SetPosition(gclass.gstruct84_0, bool_11);
		this.list_1.ForEach(new Action<GClass1360>(gclass.method_0));
	}

	// Token: 0x06003A08 RID: 14856 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_3)
	{
		return (GEnum162)0;
	}

	// Token: 0x06003A09 RID: 14857 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_17)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003A0A RID: 14858 RVA: 0x00182604 File Offset: 0x00180804
	internal void method_9(GClass1056 gclass1056_1)
	{
		if (this.method_8())
		{
			return;
		}
		this.float_0 = 0f;
		this.gclass1056_0 = gclass1056_1;
		if (this.gclass1095_0.gclass1405_0 != null)
		{
			this.gclass1360_2.gstruct88_0 = GClass651.smethod_5().method_14();
			GClass1413 gclass = new GClass1413(GEnum201.Scale, this.gclass1360_0.float_2 * 1.2f, this.gclass1360_0.float_2 * 1.3f, this.gclass1360_0.list_0[0].int_0, this.gclass1360_0.list_0[0].int_0 + 500, (GEnum264)0);
			gclass.bool_0 = true;
			this.gclass1360_2.list_0.Add(gclass);
			if ((this.gclass1095_0.gclass615_0 & GEnum148.Hidden) <= GEnum148.None)
			{
				gclass = new GClass1413(GEnum201.Fade, 1f, 0.5f, this.gclass1360_0.list_0[0].int_0, this.gclass1360_0.list_0[0].int_0 + 500, (GEnum264)0);
				gclass.bool_0 = true;
				this.gclass1360_2.list_0.Add(gclass);
			}
		}
	}

	// Token: 0x04002ACF RID: 10959
	private GClass1360 gclass1360_0;

	// Token: 0x04002AD0 RID: 10960
	private GClass1360 gclass1360_1;

	// Token: 0x04002AD1 RID: 10961
	public bool bool_9;

	// Token: 0x04002AD2 RID: 10962
	public GStruct84 gstruct84_2;

	// Token: 0x04002AD3 RID: 10963
	public GClass1056 gclass1056_0;

	// Token: 0x04002AD4 RID: 10964
	internal float float_0;

	// Token: 0x04002AD5 RID: 10965
	private GClass1360 gclass1360_2;

	// Token: 0x04002AD6 RID: 10966
	private bool bool_10;

	// Token: 0x04002AD7 RID: 10967
	internal int int_15 = int.MinValue;

	// Token: 0x04002AD8 RID: 10968
	internal int int_16 = int.MinValue;

	// Token: 0x020007C8 RID: 1992
	public sealed class GClass1032
	{
		// Token: 0x04002AD9 RID: 10969
		public GClass1413 gclass1413_0;

		// Token: 0x04002ADA RID: 10970
		public float float_0;
	}

	// Token: 0x020007C9 RID: 1993
	public sealed class GClass1033
	{
		// Token: 0x06003A0C RID: 14860 RVA: 0x0002A002 File Offset: 0x00028202
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.gstruct84_1 = this.gstruct84_0;
		}

		// Token: 0x04002ADB RID: 10971
		public GStruct84 gstruct84_0;
	}

	// Token: 0x020007CA RID: 1994
	public sealed class GClass1034
	{
		// Token: 0x06003A0E RID: 14862 RVA: 0x0002A010 File Offset: 0x00028210
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.Add(this.gclass1413_0);
		}

		// Token: 0x04002ADC RID: 10972
		public GClass1413 gclass1413_0;
	}
}
