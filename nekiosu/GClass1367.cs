using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;

// Token: 0x02000ADB RID: 2779
public class GClass1367 : GClass1366
{
	// Token: 0x06004D53 RID: 19795 RVA: 0x001F2A7C File Offset: 0x001F0C7C
	internal GClass1367(string string_2, float float_10, GStruct84 gstruct84_11, GStruct84 gstruct84_12, float float_11, bool bool_24, GStruct88 gstruct88_5, bool bool_25 = true) : base(null, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_11, float_11, bool_24, gstruct88_5)
	{
		this.SetText(string_2);
		this.bool_6 = true;
		this.method_61(GStruct88.White);
		this.method_62((gstruct88_5.R != 0 || gstruct88_5.G != 0 || gstruct88_5.B > 0) && bool_25);
		this.method_65(float_10);
		this.genum270_0 = (GEnum270)0;
		this.gstruct84_9 = gstruct84_12;
		this.bool_17 = true;
		if (float_10 * GClass1187.gclass1433_0.method_2() <= 15f)
		{
			this.nullable_2 = new bool?(true);
		}
		this.bool_15 = false;
		this.bool_20 = true;
	}

	// Token: 0x06004D54 RID: 19796 RVA: 0x001F2B44 File Offset: 0x001F0D44
	protected GClass1367(string string_2, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_11, float float_10, bool bool_24, GStruct88 gstruct88_5) : base(null, genum196_1, genum275_1, genum263_1, gstruct84_11)
	{
		this.float_0 = float_10;
		this.bool_0 = bool_24;
		this.gstruct88_0 = gstruct88_5;
		this.float_3 = (float)this.gstruct88_0.A / 255f;
	}

	// Token: 0x06004D55 RID: 19797 RVA: 0x001F2BAC File Offset: 0x001F0DAC
	public GClass1367(string string_2, float float_10, GStruct84 gstruct84_11, float float_11, bool bool_24, GStruct88 gstruct88_5) : this(string_2, float_10, gstruct84_11, GStruct84.Zero, float_11, bool_24, gstruct88_5, true)
	{
	}

	// Token: 0x06004D56 RID: 19798 RVA: 0x001F2BD0 File Offset: 0x001F0DD0
	internal void method_51(EventHandler eventHandler_5)
	{
		EventHandler eventHandler = this.eventHandler_4;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_5);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_4, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004D57 RID: 19799 RVA: 0x00035F2C File Offset: 0x0003412C
	internal bool method_52()
	{
		return this.bool_18;
	}

	// Token: 0x06004D58 RID: 19800 RVA: 0x00035F34 File Offset: 0x00034134
	internal void method_53(bool bool_24)
	{
		if (this.bool_18 != bool_24)
		{
			this.bool_18 = bool_24;
			this.bool_21 = true;
		}
	}

	// Token: 0x06004D59 RID: 19801 RVA: 0x00035F4D File Offset: 0x0003414D
	internal bool method_54()
	{
		return this.bool_19;
	}

	// Token: 0x06004D5A RID: 19802 RVA: 0x00035F55 File Offset: 0x00034155
	internal void method_55(bool bool_24)
	{
		if (this.bool_19 != bool_24)
		{
			this.bool_19 = bool_24;
			this.bool_21 = true;
		}
	}

	// Token: 0x06004D5B RID: 19803 RVA: 0x00035F6E File Offset: 0x0003416E
	internal GStruct88 method_56()
	{
		return this.gstruct88_2;
	}

	// Token: 0x06004D5C RID: 19804 RVA: 0x00035F76 File Offset: 0x00034176
	internal void method_57(GStruct88 gstruct88_5)
	{
		if (!(this.gstruct88_2 == gstruct88_5))
		{
			this.gstruct88_2 = gstruct88_5;
			this.bool_21 = true;
		}
	}

	// Token: 0x06004D5D RID: 19805 RVA: 0x00035F94 File Offset: 0x00034194
	internal GStruct88 method_58()
	{
		return this.gstruct88_3;
	}

	// Token: 0x06004D5E RID: 19806 RVA: 0x00035F9C File Offset: 0x0003419C
	internal void method_59(GStruct88 gstruct88_5)
	{
		if (!(this.gstruct88_3 == gstruct88_5))
		{
			this.gstruct88_3 = gstruct88_5;
			this.bool_21 = true;
		}
	}

	// Token: 0x06004D5F RID: 19807 RVA: 0x00035FBA File Offset: 0x000341BA
	internal GStruct88 method_60()
	{
		return this.gstruct88_4;
	}

	// Token: 0x06004D60 RID: 19808 RVA: 0x00035FC2 File Offset: 0x000341C2
	internal void method_61(GStruct88 gstruct88_5)
	{
		if (!(this.gstruct88_4 == gstruct88_5))
		{
			this.gstruct88_4 = gstruct88_5;
			this.bool_21 = true;
		}
	}

	// Token: 0x06004D61 RID: 19809 RVA: 0x00035FE0 File Offset: 0x000341E0
	internal void method_62(bool bool_24)
	{
		this.genum271_0 = (bool_24 ? ((GEnum271)1) : ((GEnum271)0));
	}

	// Token: 0x06004D62 RID: 19810 RVA: 0x00035FEF File Offset: 0x000341EF
	internal void method_63(bool bool_24)
	{
		this.genum271_0 = (bool_24 ? ((GEnum271)2) : ((GEnum271)0));
	}

	// Token: 0x06004D63 RID: 19811 RVA: 0x00035FFE File Offset: 0x000341FE
	internal virtual string GetText()
	{
		return this.string_1;
	}

	// Token: 0x06004D64 RID: 19812 RVA: 0x00036006 File Offset: 0x00034206
	internal virtual void SetText(string string_2)
	{
		if (!(this.string_1 == string_2))
		{
			this.bool_21 = true;
			this.string_1 = string_2;
		}
	}

	// Token: 0x06004D65 RID: 19813 RVA: 0x00036024 File Offset: 0x00034224
	internal float method_64()
	{
		return this.float_9;
	}

	// Token: 0x06004D66 RID: 19814 RVA: 0x0003602C File Offset: 0x0003422C
	internal void method_65(float float_10)
	{
		if (this.float_9 != float_10)
		{
			this.bool_21 = true;
			this.float_9 = float_10;
		}
	}

	// Token: 0x06004D67 RID: 19815 RVA: 0x00036045 File Offset: 0x00034245
	internal void method_66(GEnum272 genum272_1)
	{
		if (genum272_1 != this.genum272_0)
		{
			this.genum272_0 = genum272_1;
			this.bool_21 = true;
		}
	}

	// Token: 0x06004D68 RID: 19816 RVA: 0x0003605E File Offset: 0x0003425E
	internal void method_67(bool bool_24)
	{
		this.bool_23 = bool_24;
		if (base.GetTexture() != null)
		{
			base.GetTexture().bool_1 = true;
			GClass1390.smethod_1(this, true);
		}
	}

	// Token: 0x06004D69 RID: 19817 RVA: 0x001F2C08 File Offset: 0x001F0E08
	public override GClass1360 Clone()
	{
		return new GClass1367(this.GetText(), this.method_64(), this.gstruct84_1, this.float_0, this.bool_0, this.gstruct88_0)
		{
			genum270_0 = this.genum270_0,
			gclass1380_0 = this.gclass1380_0,
			gstruct84_5 = this.gstruct84_5,
			genum275_0 = this.genum275_0,
			gstruct84_1 = this.gstruct84_1,
			int_4 = this.int_4,
			int_5 = this.int_5,
			int_3 = this.int_3,
			int_2 = this.int_2
		};
	}

	// Token: 0x06004D6A RID: 19818 RVA: 0x001F2CAC File Offset: 0x001F0EAC
	internal override GClass1380 GetTexture()
	{
		if (string.IsNullOrEmpty(this.string_1) && this.method_56().A == 0)
		{
			return null;
		}
		if (this.gclass1380_0 != null && !this.gclass1380_0.method_4() && !this.bool_21 && GClass1187.gclass1433_0.int_1 == this.int_9)
		{
			return this.gclass1380_0;
		}
		return this.RegenerateTexture();
	}

	// Token: 0x06004D6B RID: 19819 RVA: 0x00006E76 File Offset: 0x00005076
	internal override void SetTexture(GClass1380 gclass1380_1)
	{
		throw new NotSupportedException();
	}

	// Token: 0x06004D6C RID: 19820 RVA: 0x001F2D14 File Offset: 0x001F0F14
	internal List<int> method_68(RectangleF[] rectangleF_0)
	{
		List<int> list = new List<int>();
		list.Add(0);
		if (this.GetText().Length == 0)
		{
			return list;
		}
		float y = rectangleF_0[0].Y;
		for (int i = 1; i < this.GetText().Length; i++)
		{
			if (rectangleF_0[i].Y > y)
			{
				list.Add(i);
				y = rectangleF_0[i].Y;
			}
		}
		return list;
	}

	// Token: 0x06004D6D RID: 19821 RVA: 0x001F2D84 File Offset: 0x001F0F84
	internal RectangleF[] method_69()
	{
		float float_ = (this.bool_20 ? ((float)GClass1187.gclass1433_0.int_1 / 768f) : 1f) * this.method_64();
		if (this.GetText().Length == 0)
		{
			return null;
		}
		GStruct84 gstruct84_ = (this.bool_20 ? GClass1187.gclass1433_0.method_2() : 1f) * this.gstruct84_9;
		GStruct84 gstruct;
		RectangleF[] array;
		GClass1417.smethod_5(this.GetText(), float_, gstruct84_, this.method_60(), this.genum271_0, this.method_52(), this.method_54(), this.bool_22, this.genum270_0, this.bool_17, out gstruct, out array, this.method_56(), this.method_58(), this.int_8, true, true, this.genum272_0, GStruct86.GetZero(), GStruct84.Zero, this.gclass1380_0, 0, -1);
		if (this.bool_20)
		{
			for (int i = 0; i < this.GetText().Length; i++)
			{
				RectangleF[] array2 = array;
				int num = i;
				array2[num].X = array2[num].X / GClass1187.gclass1433_0.method_2();
				RectangleF[] array3 = array;
				int num2 = i;
				array3[num2].Y = array3[num2].Y / GClass1187.gclass1433_0.method_2();
				RectangleF[] array4 = array;
				int num3 = i;
				array4[num3].Width = array4[num3].Width / GClass1187.gclass1433_0.method_2();
				RectangleF[] array5 = array;
				int num4 = i;
				array5[num4].Height = array5[num4].Height / GClass1187.gclass1433_0.method_2();
			}
			return array;
		}
		for (int j = 0; j < this.GetText().Length; j++)
		{
			RectangleF[] array6 = array;
			int num5 = j;
			array6[num5].X = array6[num5].X * 0.625f;
			RectangleF[] array7 = array;
			int num6 = j;
			array7[num6].Y = array7[num6].Y * 0.625f;
			RectangleF[] array8 = array;
			int num7 = j;
			array8[num7].Width = array8[num7].Width * 0.625f;
			RectangleF[] array9 = array;
			int num8 = j;
			array9[num8].Height = array9[num8].Height * 0.625f;
		}
		return array;
	}

	// Token: 0x06004D6E RID: 19822 RVA: 0x00036082 File Offset: 0x00034282
	internal GStruct84 method_70(int int_10, int int_11)
	{
		return this.method_71(int_10, int_11, GStruct84.Zero);
	}

	// Token: 0x06004D6F RID: 19823 RVA: 0x001F2F78 File Offset: 0x001F1178
	internal GStruct84 method_71(int int_10, int int_11, GStruct84 gstruct84_11)
	{
		float float_ = (this.bool_20 ? ((float)GClass1187.gclass1433_0.int_1 / 768f) : 1f) * this.method_64();
		if (this.GetText().Length == 0)
		{
			return GStruct84.Zero;
		}
		if (int_11 == 0)
		{
			return GStruct84.Zero;
		}
		GStruct84 gstruct84_12 = (this.bool_20 ? GClass1187.gclass1433_0.method_2() : 1f) * gstruct84_11;
		GStruct84 gstruct84_13;
		RectangleF[] array;
		GClass1417.smethod_5(this.GetText(), float_, gstruct84_12, this.method_60(), this.genum271_0, this.method_52(), this.method_54(), this.bool_22, this.genum270_0, this.bool_17, out gstruct84_13, out array, this.method_56(), this.method_58(), this.int_8, true, false, this.genum272_0, GStruct86.GetZero(), GStruct84.Zero, this.gclass1380_0, int_10, int_11);
		if (this.bool_20)
		{
			return gstruct84_13 / GClass1187.gclass1433_0.method_2();
		}
		return gstruct84_13 * 0.625f;
	}

	// Token: 0x06004D70 RID: 19824 RVA: 0x00036091 File Offset: 0x00034291
	internal virtual GStruct84 GetTextSize()
	{
		this.GetTexture();
		if (this.bool_20)
		{
			return this.gstruct84_4 / GClass1187.gclass1433_0.method_2();
		}
		return this.gstruct84_4 * 0.625f;
	}

	// Token: 0x06004D71 RID: 19825 RVA: 0x001F3078 File Offset: 0x001F1278
	public override GEnum273 Update()
	{
		GEnum273 genum = base.Update();
		if (genum != (GEnum273)0)
		{
			return genum;
		}
		if (string.IsNullOrEmpty(this.GetText()) && this.gstruct84_9 == GStruct84.Zero)
		{
			return (GEnum273)1;
		}
		if (this.bool_21)
		{
			this.RegenerateTexture();
			base.Update();
		}
		return genum;
	}

	// Token: 0x06004D72 RID: 19826 RVA: 0x001F30CC File Offset: 0x001F12CC
	protected virtual GClass1380 RegenerateTexture()
	{
		GClass1380 gclass1380_ = this.gclass1380_0;
		this.bool_21 = false;
		if (string.IsNullOrEmpty(this.GetText()) && this.gstruct84_9.X == 0f)
		{
			this.gstruct84_4 = this.gstruct84_9;
			return null;
		}
		this.int_9 = GClass1187.gclass1433_0.int_1;
		float float_ = (this.bool_20 ? ((float)GClass1187.gclass1433_0.int_1 / 768f) : 1f) * this.method_64();
		GStruct84 gstruct84_ = (this.bool_20 ? GClass1187.gclass1433_0.method_2() : 1f) * this.gstruct84_9;
		GStruct86 gstruct = this.gstruct86_0;
		GStruct84 gstruct2 = this.gstruct84_10;
		if (gstruct != GStruct86.GetZero() && this.bool_20)
		{
			gstruct *= (float)GClass1187.gclass1433_0.int_1 / 768f;
		}
		if (this.gstruct84_10 != GStruct84.Zero)
		{
			gstruct2 *= (float)GClass1187.gclass1433_0.int_1 / 768f;
		}
		float num = (float)this.int_8;
		if (num > 0f)
		{
			num *= (float)GClass1187.gclass1433_0.int_1 / 768f;
		}
		RectangleF[] array;
		this.gclass1380_0 = GClass1417.smethod_5(this.GetText(), float_, gstruct84_, this.method_60(), this.genum271_0, this.method_52(), this.method_54(), this.bool_22, this.genum270_0, this.bool_17, out this.gstruct84_4, out array, this.method_56(), this.method_58(), (int)Math.Round((double)num), false, false, this.genum272_0, gstruct, gstruct2, this.gclass1380_0, 0, -1);
		if (gclass1380_ != null && this.gclass1380_0 != gclass1380_)
		{
			gclass1380_.Dispose();
		}
		if (this.bool_23)
		{
			if (this.gclass1380_0 != null)
			{
				this.gclass1380_0.bool_1 = true;
			}
			if (gclass1380_ != this.gclass1380_0)
			{
				GClass1390.smethod_1(this, true);
			}
		}
		this.int_3 = (int)Math.Round((double)this.gstruct84_4.X);
		this.int_2 = (int)Math.Round((double)this.gstruct84_4.Y);
		this.ResetSourceRectangle();
		this.UpdateOriginOffset();
		if (this.eventHandler_4 != null)
		{
			this.eventHandler_4(this, null);
		}
		return this.gclass1380_0;
	}

	// Token: 0x06004D73 RID: 19827 RVA: 0x001F3304 File Offset: 0x001F1504
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"Text: ",
			this.GetText(),
			" (",
			this.gstruct84_1.X.ToString(),
			",",
			this.gstruct84_1.Y.ToString(),
			") @ ",
			this.float_9.ToString(),
			"pt ",
			Math.Round((double)(this.float_3 * 100f), 1).ToString(),
			"%"
		});
	}

	// Token: 0x06004D74 RID: 19828 RVA: 0x000360C8 File Offset: 0x000342C8
	internal override void ReleaseResources(bool bool_24)
	{
		if (this.bool_23)
		{
			GClass1390.smethod_0(this);
		}
		base.ReleaseResources(bool_24);
	}

	// Token: 0x040039A4 RID: 14756
	public int int_8 = 1;

	// Token: 0x040039A5 RID: 14757
	private int int_9 = GClass1187.gclass1433_0.int_1;

	// Token: 0x040039A6 RID: 14758
	internal bool bool_17;

	// Token: 0x040039A7 RID: 14759
	internal GEnum270 genum270_0;

	// Token: 0x040039A8 RID: 14760
	private EventHandler eventHandler_4;

	// Token: 0x040039A9 RID: 14761
	internal GStruct84 gstruct84_9;

	// Token: 0x040039AA RID: 14762
	public GStruct86 gstruct86_0;

	// Token: 0x040039AB RID: 14763
	public GStruct84 gstruct84_10;

	// Token: 0x040039AC RID: 14764
	private bool bool_18;

	// Token: 0x040039AD RID: 14765
	private bool bool_19;

	// Token: 0x040039AE RID: 14766
	private GStruct88 gstruct88_2;

	// Token: 0x040039AF RID: 14767
	private GStruct88 gstruct88_3;

	// Token: 0x040039B0 RID: 14768
	private GStruct88 gstruct88_4;

	// Token: 0x040039B1 RID: 14769
	internal bool bool_20;

	// Token: 0x040039B2 RID: 14770
	internal GEnum271 genum271_0;

	// Token: 0x040039B3 RID: 14771
	private string string_1;

	// Token: 0x040039B4 RID: 14772
	internal bool bool_21 = true;

	// Token: 0x040039B5 RID: 14773
	private float float_9;

	// Token: 0x040039B6 RID: 14774
	public bool bool_22;

	// Token: 0x040039B7 RID: 14775
	private bool bool_23;

	// Token: 0x040039B8 RID: 14776
	private GEnum272 genum272_0;
}
