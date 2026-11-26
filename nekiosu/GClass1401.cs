using System;
using System.Collections.Generic;

// Token: 0x02000AC1 RID: 2753
public sealed class GClass1401 : IDisposable
{
	// Token: 0x06004C5F RID: 19551 RVA: 0x001EB7D8 File Offset: 0x001E99D8
	internal GClass1401(GClass1405 gclass1405_0, double double_6, double double_7, double double_8, GStruct84 gstruct84_1, int int_1)
	{
		GClass1401.GClass1402 sliderControlClosure = new GClass1401.GClass1402
		{
			int_0 = int_1
		};
		sliderControlClosure.gclass1401_0 = this;
		this.double_3 = double_6;
		this.double_2 = double_7;
		this.double_1 = (this.double_0 = GClass1614.smethod_19(double_8, this.double_3, this.double_2));
		this.int_0 = sliderControlClosure.int_0;
		this.gstruct88_0 = GClass651.gstruct88_1;
		this.gclass1360_1 = new GClass1401.GClass1372(GClass1187.gclass1380_0, gstruct84_1, 0.992f, this.gstruct88_0, (float)sliderControlClosure.int_0);
		this.gclass1360_1.bool_1 = true;
		this.gclass1360_1.nullable_2 = new bool?(true);
		this.gclass1360_1.gstruct84_2 = new GStruct84((float)sliderControlClosure.int_0 * 1.6f, 1.5f);
		this.gclass1360_2 = new GClass1360(GClass1187.gclass1380_0, gstruct84_1, 0.991f, true, this.gstruct88_0);
		this.gclass1360_2.nullable_2 = new bool?(true);
		this.gclass1360_2.bool_1 = true;
		this.gclass1360_2.float_3 = 0.5f;
		this.gclass1360_2.gstruct84_2 = new GStruct84((float)sliderControlClosure.int_0 * 1.6f, 1.5f);
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("circle-empty", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, this.method_10(), 0.99f, true, this.gstruct88_0, null);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.method_28(delegate
		{
			float num = sliderControlClosure.gclass1401_0.gclass1360_0.gstruct182_0.X - sliderControlClosure.gclass1401_0.gclass1360_1.gstruct182_0.X;
			float num2 = (float)sliderControlClosure.gclass1401_0.gclass1360_0.int_3 / 1.6f / 2f;
			sliderControlClosure.gclass1401_0.gclass1360_1.gstruct84_2.X = Math.Max(0f, num / GClass1187.gclass1433_0.method_8());
			sliderControlClosure.gclass1401_0.gclass1360_2.gstruct84_2.X = Math.Max(0f, (float)sliderControlClosure.int_0 * 1.6f - (num + (float)sliderControlClosure.gclass1401_0.gclass1360_0.int_3) / GClass1187.gclass1433_0.method_8());
			sliderControlClosure.gclass1401_0.gclass1360_2.gstruct84_1.X = sliderControlClosure.gclass1401_0.gclass1360_0.gstruct84_1.X + num2;
		});
		this.list_0.Add(this.gclass1360_0);
		this.list_0.Add(this.gclass1360_1);
		this.list_0.Add(this.gclass1360_2);
		this.gclass1360_1.method_34(delegate(object sender, EventArgs e)
		{
			if (this.method_2() && !this.method_0() && this.method_5())
			{
				this.method_14(true);
				this.method_12(true);
			}
		});
		this.gclass1360_1.method_36(new EventHandler(this.method_15));
		if (gclass1405_0 != null)
		{
			gclass1405_0.method_11(this.gclass1360_0);
			gclass1405_0.method_11(this.gclass1360_1);
			gclass1405_0.method_11(this.gclass1360_2);
		}
		this.method_27();
	}

	// Token: 0x06004C60 RID: 19552 RVA: 0x00035662 File Offset: 0x00033862
	public bool method_0()
	{
		return this.bool_0;
	}

	// Token: 0x06004C61 RID: 19553 RVA: 0x0003566A File Offset: 0x0003386A
	public void method_1(bool bool_7)
	{
		this.bool_0 = bool_7;
	}

	// Token: 0x06004C62 RID: 19554 RVA: 0x00035673 File Offset: 0x00033873
	internal bool method_2()
	{
		return this.bool_1;
	}

	// Token: 0x06004C63 RID: 19555 RVA: 0x0003567B File Offset: 0x0003387B
	internal GStruct84 method_3()
	{
		return this.gclass1360_1.gstruct84_1;
	}

	// Token: 0x06004C64 RID: 19556 RVA: 0x00035688 File Offset: 0x00033888
	internal bool method_4()
	{
		return this.bool_2;
	}

	// Token: 0x06004C65 RID: 19557 RVA: 0x00035690 File Offset: 0x00033890
	internal bool method_5()
	{
		return this.bool_4 && this.gclass1360_0.bool_3;
	}

	// Token: 0x06004C66 RID: 19558 RVA: 0x001EBA44 File Offset: 0x001E9C44
	internal void method_6(bool bool_7)
	{
		if (this.bool_4 != bool_7)
		{
			this.bool_4 = bool_7;
			if (this.bool_4)
			{
				this.gclass1360_0.FadeIn(100, (GEnum264)0, 0);
				this.gclass1360_1.FadeIn(100, (GEnum264)0, 0);
				this.gclass1360_2.FadeIn(100, (GEnum264)0, 0);
				return;
			}
			this.gclass1360_0.method_15(100, (GEnum264)0, 0);
			this.gclass1360_1.method_15(100, (GEnum264)0, 0);
			this.gclass1360_2.method_15(100, (GEnum264)0, 0);
			this.method_20();
		}
	}

	// Token: 0x06004C67 RID: 19559 RVA: 0x001EBACC File Offset: 0x001E9CCC
	internal void method_7(string string_0)
	{
		GClass1360 gclass = this.gclass1360_1;
		GClass1360 gclass2 = this.gclass1360_2;
		this.gclass1360_0.string_0 = string_0;
		gclass2.string_0 = string_0;
		gclass.string_0 = string_0;
	}

	// Token: 0x06004C68 RID: 19560 RVA: 0x001EBB04 File Offset: 0x001E9D04
	private GStruct182 method_8()
	{
		return new GStruct182(this.gclass1360_1.gstruct182_0.X, this.gclass1360_1.gstruct182_0.Y - this.gclass1360_0.gstruct182_0.Height / 2f, (float)this.int_0 * GClass1187.gclass1433_0.method_2(), this.gclass1360_0.gstruct182_0.Height);
	}

	// Token: 0x06004C69 RID: 19561 RVA: 0x000356A7 File Offset: 0x000338A7
	private float method_9()
	{
		return (float)((this.double_1 - this.double_3) / (this.double_2 - this.double_3));
	}

	// Token: 0x06004C6A RID: 19562 RVA: 0x000356C5 File Offset: 0x000338C5
	private GStruct84 method_10()
	{
		return this.method_3() + new GStruct84((float)this.int_0, 0f) * this.method_9();
	}

	// Token: 0x06004C6B RID: 19563 RVA: 0x001EBB70 File Offset: 0x001E9D70
	private double method_11()
	{
		GStruct182 gstruct = this.method_8();
		return (double)(GClass1340.smethod_20().X - gstruct.X) / (double)gstruct.Width * (this.double_2 - this.double_3);
	}

	// Token: 0x06004C6C RID: 19564 RVA: 0x001EBBAC File Offset: 0x001E9DAC
	private void method_12(bool bool_7)
	{
		if (bool_7 == this.bool_5)
		{
			return;
		}
		this.bool_5 = bool_7;
		if (this.bool_5)
		{
			GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.method_16), GEnum192.Highest, (GEnum193)2);
			GClass1328.smethod_39((GEnum249)6, new GDelegate134(this.method_18), GEnum192.Highest, (GEnum193)2);
			GClass1328.smethod_39((GEnum249)3, new GDelegate134(this.method_17), GEnum192.Highest, (GEnum193)2);
			GClass1595.smethod_4(new GClass1595.GDelegate114(this.method_19));
			return;
		}
		this.method_18(null, null);
		GClass1328.smethod_40((GEnum249)8, new GDelegate134(this.method_16), GEnum192.Highest);
		GClass1328.smethod_40((GEnum249)6, new GDelegate134(this.method_18), GEnum192.Highest);
		GClass1328.smethod_40((GEnum249)3, new GDelegate134(this.method_17), GEnum192.Highest);
		GClass1595.smethod_5(new GClass1595.GDelegate114(this.method_19));
	}

	// Token: 0x06004C6D RID: 19565 RVA: 0x000356EE File Offset: 0x000338EE
	internal bool method_13()
	{
		return this.bool_6;
	}

	// Token: 0x06004C6E RID: 19566 RVA: 0x000356F6 File Offset: 0x000338F6
	private void method_14(bool bool_7)
	{
		this.bool_6 = bool_7;
	}

	// Token: 0x06004C6F RID: 19567 RVA: 0x000356FF File Offset: 0x000338FF
	private void method_15(object sender, EventArgs e)
	{
		this.method_14(false);
		if (!this.bool_2)
		{
			this.method_12(false);
		}
	}

	// Token: 0x06004C70 RID: 19568 RVA: 0x00035717 File Offset: 0x00033917
	private bool method_16(object object_0, EventArgs eventArgs_0)
	{
		this.gstruct84_0 = GClass1340.smethod_20();
		return false;
	}

	// Token: 0x06004C71 RID: 19569 RVA: 0x001EBC74 File Offset: 0x001E9E74
	private bool method_17(object object_0, EventArgs eventArgs_0)
	{
		if (!this.bool_2)
		{
			GStruct84 gstruct = (GClass1340.smethod_20() - this.gstruct84_0) * GClass1187.gclass1433_0.method_7();
			if (Math.Abs(gstruct.Y) >= 5f)
			{
				this.gstruct84_0.Y = float.NegativeInfinity;
				return false;
			}
			if ((double)Math.Abs(gstruct.X) <= 2.5 || Math.Abs(gstruct.Y) >= 5f)
			{
				return false;
			}
			this.bool_2 = true;
		}
		this.method_23();
		return true;
	}

	// Token: 0x06004C72 RID: 19570 RVA: 0x001EBD08 File Offset: 0x001E9F08
	private bool method_18(object object_0, EventArgs eventArgs_0)
	{
		GStruct84 gstruct = (GClass1340.smethod_20() - this.gstruct84_0) * GClass1187.gclass1433_0.method_7();
		if (this.bool_2 || Math.Abs(gstruct.Y) < 5f)
		{
			this.bool_2 = false;
			this.gstruct84_0.Y = float.NegativeInfinity;
			this.method_23();
			if (this.gdelegate116_0 != null)
			{
				this.gdelegate116_0(true);
			}
		}
		if (!this.gclass1360_1.IsHovered())
		{
			this.method_12(false);
		}
		return false;
	}

	// Token: 0x06004C73 RID: 19571 RVA: 0x001EBD98 File Offset: 0x001E9F98
	private bool method_19(object object_0, GEnum104 genum104_0, bool bool_7)
	{
		if (!this.bool_3)
		{
			return false;
		}
		if (this.method_4())
		{
			return true;
		}
		if (genum104_0 == GEnum104.Left)
		{
			this.method_22(this.double_1 - this.double_4, false, true);
			return true;
		}
		if (genum104_0 != GEnum104.Right)
		{
			return false;
		}
		this.method_22(this.double_1 + this.double_4, false, true);
		return true;
	}

	// Token: 0x06004C74 RID: 19572 RVA: 0x00035725 File Offset: 0x00033925
	public void Dispose()
	{
		this.method_20();
	}

	// Token: 0x06004C75 RID: 19573 RVA: 0x0003572D File Offset: 0x0003392D
	internal void method_20()
	{
		this.bool_2 = false;
		this.method_12(false);
	}

	// Token: 0x06004C76 RID: 19574 RVA: 0x0003573D File Offset: 0x0003393D
	internal void method_21(double double_6, double double_7, double double_8)
	{
		this.double_3 = double_6;
		this.double_2 = double_7;
		this.method_22(double_8, true, false);
	}

	// Token: 0x06004C77 RID: 19575 RVA: 0x001EBDF4 File Offset: 0x001E9FF4
	internal void method_22(double double_6, bool bool_7, bool bool_8)
	{
		double_6 = GClass1614.smethod_19(double_6, this.double_3, this.double_2);
		if (this.double_1 != double_6)
		{
			this.double_1 = double_6;
			if (!bool_7)
			{
				if (this.gdelegate116_0 != null)
				{
					this.gdelegate116_0(bool_8);
				}
				if (this.method_4() || bool_8)
				{
					GClass1519.smethod_19(null, "sliderbar", 1f + this.method_9() * 0.2f, false);
				}
			}
		}
		this.method_27();
	}

	// Token: 0x06004C78 RID: 19576 RVA: 0x00035756 File Offset: 0x00033956
	private void method_23()
	{
		if (this.method_5())
		{
			this.method_22(this.double_3 + this.method_11(), false, false);
		}
	}

	// Token: 0x06004C79 RID: 19577 RVA: 0x001EBE74 File Offset: 0x001EA074
	internal bool method_24()
	{
		GStruct182 gstruct = this.method_8();
		gstruct.Y -= gstruct.Height / 2f;
		gstruct.Height *= 2f;
		return this.method_5() && gstruct.method_5(GClass1340.smethod_20());
	}

	// Token: 0x06004C7A RID: 19578 RVA: 0x001EBEC8 File Offset: 0x001EA0C8
	internal bool method_25(int int_1)
	{
		if (this.double_5 > 0.0 && !this.bool_0 && this.bool_1 && this.method_24())
		{
			this.method_22(Math.Round((this.double_1 + (double)int_1 * this.double_5) / this.double_5) * this.double_5, false, true);
			return true;
		}
		return false;
	}

	// Token: 0x06004C7B RID: 19579 RVA: 0x00035775 File Offset: 0x00033975
	internal void method_26()
	{
		this.method_23();
	}

	// Token: 0x06004C7C RID: 19580 RVA: 0x001EBF2C File Offset: 0x001EA12C
	private void method_27()
	{
		int int_ = this.gclass1360_0.bool_3 ? 100 : 0;
		this.gclass1360_0.gstruct84_0 = this.method_10() + (this.gclass1360_1.gstruct84_0 - this.gclass1360_1.gstruct84_1);
		this.gclass1360_0.method_18(this.method_10(), int_, (GEnum264)1);
	}

	// Token: 0x040038D6 RID: 14550
	private bool bool_0;

	// Token: 0x040038D7 RID: 14551
	private bool bool_1 = true;

	// Token: 0x040038D8 RID: 14552
	internal int int_0;

	// Token: 0x040038D9 RID: 14553
	private bool bool_2;

	// Token: 0x040038DA RID: 14554
	private GStruct84 gstruct84_0;

	// Token: 0x040038DB RID: 14555
	internal readonly double double_0;

	// Token: 0x040038DC RID: 14556
	internal double double_1;

	// Token: 0x040038DD RID: 14557
	internal double double_2;

	// Token: 0x040038DE RID: 14558
	internal double double_3;

	// Token: 0x040038DF RID: 14559
	internal bool bool_3;

	// Token: 0x040038E0 RID: 14560
	internal double double_4 = 1.0;

	// Token: 0x040038E1 RID: 14561
	private bool bool_4 = true;

	// Token: 0x040038E2 RID: 14562
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x040038E3 RID: 14563
	internal GClass1360 gclass1360_0;

	// Token: 0x040038E4 RID: 14564
	private GStruct88 gstruct88_0;

	// Token: 0x040038E5 RID: 14565
	private GClass1360 gclass1360_1;

	// Token: 0x040038E6 RID: 14566
	private GClass1360 gclass1360_2;

	// Token: 0x040038E7 RID: 14567
	internal GClass1401.GDelegate116 gdelegate116_0;

	// Token: 0x040038E8 RID: 14568
	private bool bool_5;

	// Token: 0x040038E9 RID: 14569
	private bool bool_6;

	// Token: 0x040038EA RID: 14570
	internal double double_5;

	// Token: 0x02000AC2 RID: 2754
	// (Invoke) Token: 0x06004C7F RID: 19583
	public delegate void GDelegate116(bool bool_0);

	// Token: 0x02000AC3 RID: 2755
	public sealed class GClass1402
	{
		// Token: 0x040038EB RID: 14571
		public GClass1401 gclass1401_0;

		// Token: 0x040038EC RID: 14572
		public int int_0;
	}

	// Token: 0x02000AC4 RID: 2756
	public sealed class GClass1372 : GClass1360
	{
		// Token: 0x06004C83 RID: 19587 RVA: 0x000357A5 File Offset: 0x000339A5
		internal GClass1372(GClass1380 gclass1380_1, GStruct84 gstruct84_9, float float_10, GStruct88 gstruct88_2, float float_11) : base(gclass1380_1, gstruct84_9, float_10, true, gstruct88_2)
		{
			this.float_9 = float_11;
		}

		// Token: 0x06004C84 RID: 19588 RVA: 0x001EBF94 File Offset: 0x001EA194
		internal override bool ContainsPoint(GStruct84 gstruct84_9, int int_8 = 0)
		{
			float height = this.gstruct182_0.Height;
			GStruct182 gstruct182_ = this.gstruct182_0;
			gstruct182_.Y -= height * 7f;
			gstruct182_.Height += height * 14f;
			gstruct182_.Width = this.float_9 * GClass1187.gclass1433_0.method_2();
			return gstruct182_.method_5(gstruct84_9);
		}

		// Token: 0x040038ED RID: 14573
		private float float_9;
	}
}
