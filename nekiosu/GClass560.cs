using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000AB3 RID: 2739
public class GClass560 : GClass531
{
	// Token: 0x06004C00 RID: 19456 RVA: 0x00035235 File Offset: 0x00033435
	internal GClass560(GStruct83 gstruct83_0, GStruct84 gstruct84_6, bool bool_11, float float_6 = 0f, GEnum192 genum192_1 = GEnum192.Default) : this(new GStruct182((float)gstruct83_0.X, (float)gstruct83_0.Y, (float)gstruct83_0.Width, (float)gstruct83_0.Height), gstruct84_6, bool_11, float_6, genum192_1)
	{
	}

	// Token: 0x06004C01 RID: 19457 RVA: 0x001E994C File Offset: 0x001E7B4C
	internal GClass560(GStruct182 gstruct182_1, GStruct84 gstruct84_6, bool bool_11, float float_6 = 0f, GEnum192 genum192_1 = GEnum192.Default) : base(GClass1187.gclass1187_0)
	{
		this.genum192_0 = genum192_1;
		this.method_14();
		this.gclass1405_0 = new GClass1405(bool_11);
		this.gclass1405_1 = new GClass1405(bool_11);
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 1.1f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.YellowGreen, 0, 0);
		this.gclass1360_0.bool_13 = true;
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1405_0.method_11(this.gclass1360_0);
		this.method_2(float_6);
		this.method_16(gstruct84_6);
		this.method_18(gstruct182_1);
	}

	// Token: 0x06004C02 RID: 19458 RVA: 0x00035264 File Offset: 0x00033464
	internal bool method_0()
	{
		return this.method_5() > 0f && this.method_5() < 1f;
	}

	// Token: 0x06004C03 RID: 19459 RVA: 0x00035282 File Offset: 0x00033482
	internal float method_1()
	{
		return this.float_1;
	}

	// Token: 0x06004C04 RID: 19460 RVA: 0x0003528A File Offset: 0x0003348A
	internal void method_2(float float_6)
	{
		this.float_1 = float_6;
		this.method_17();
	}

	// Token: 0x06004C05 RID: 19461 RVA: 0x00035299 File Offset: 0x00033499
	internal float method_3()
	{
		return this.gstruct182_0.Height - this.float_1;
	}

	// Token: 0x06004C06 RID: 19462 RVA: 0x000352AD File Offset: 0x000334AD
	internal bool method_4()
	{
		return this.method_5() >= 0.01f;
	}

	// Token: 0x06004C07 RID: 19463 RVA: 0x000352BF File Offset: 0x000334BF
	internal float method_5()
	{
		return this.gclass1405_0.float_0;
	}

	// Token: 0x06004C08 RID: 19464 RVA: 0x001E9A7C File Offset: 0x001E7C7C
	internal void method_6(float float_6)
	{
		GClass560.GClass1392 gclass = new GClass560.GClass1392();
		gclass.float_0 = float_6;
		this.gclass1405_0.float_0 = gclass.float_0;
		this.gclass1405_1.float_0 = gclass.float_0;
		this.list_0.ForEach(new Action<GClass1405>(gclass.method_0));
	}

	// Token: 0x06004C09 RID: 19465 RVA: 0x000352CC File Offset: 0x000334CC
	internal bool method_7()
	{
		return this.gclass1405_0.bool_15;
	}

	// Token: 0x06004C0A RID: 19466 RVA: 0x000352D9 File Offset: 0x000334D9
	internal void method_8(bool bool_11)
	{
		this.gclass1405_0.bool_15 = bool_11;
		this.gclass1405_1.bool_15 = bool_11;
	}

	// Token: 0x06004C0B RID: 19467 RVA: 0x000352F3 File Offset: 0x000334F3
	internal void method_9(bool bool_11)
	{
		this.gclass1405_0.bool_6 = bool_11;
		this.gclass1405_1.bool_6 = bool_11;
	}

	// Token: 0x06004C0C RID: 19468 RVA: 0x0003530D File Offset: 0x0003350D
	internal virtual bool IsScrolling()
	{
		return Math.Abs(this.float_3) > 0.01f || this.bool_4;
	}

	// Token: 0x06004C0D RID: 19469 RVA: 0x001E9AD0 File Offset: 0x001E7CD0
	internal void method_10(GDelegate130 gdelegate130_2)
	{
		GDelegate130 gdelegate = this.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_2);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref this.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004C0E RID: 19470 RVA: 0x001E9B08 File Offset: 0x001E7D08
	internal void method_11(GDelegate130 gdelegate130_2)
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

	// Token: 0x06004C0F RID: 19471 RVA: 0x00035329 File Offset: 0x00033529
	internal bool method_12()
	{
		return this.method_4() && this.gclass1405_0.gstruct182_3.method_4((float)GClass1340.smethod_16().X, (float)GClass1340.smethod_16().Y);
	}

	// Token: 0x06004C10 RID: 19472 RVA: 0x0003535B File Offset: 0x0003355B
	internal void method_13()
	{
		this.method_14();
	}

	// Token: 0x06004C11 RID: 19473 RVA: 0x001E9B40 File Offset: 0x001E7D40
	private void method_14()
	{
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.OnPointerPressed), this.genum192_0, this.genum193_0);
		GClass1328.smethod_39((GEnum249)6, new GDelegate134(this.OnPointerReleased), this.genum192_0, this.genum193_0);
		GClass1328.smethod_39((GEnum249)3, new GDelegate134(this.OnDrag), this.genum192_0, this.genum193_0);
		GClass1328.smethod_39((GEnum249)2, new GDelegate134(this.OnDragEnd), this.genum192_0, this.genum193_0);
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.OnWheelUp), this.genum192_0, this.genum193_0);
		GClass1328.smethod_39((GEnum249)0, new GDelegate134(this.OnWheelDown), this.genum192_0, this.genum193_0);
	}

	// Token: 0x06004C12 RID: 19474 RVA: 0x001E9C08 File Offset: 0x001E7E08
	private void method_15()
	{
		GClass1328.smethod_40((GEnum249)8, new GDelegate134(this.OnPointerPressed), this.genum192_0);
		GClass1328.smethod_40((GEnum249)6, new GDelegate134(this.OnPointerReleased), this.genum192_0);
		GClass1328.smethod_40((GEnum249)3, new GDelegate134(this.OnDrag), this.genum192_0);
		GClass1328.smethod_40((GEnum249)2, new GDelegate134(this.OnDragEnd), this.genum192_0);
		GClass1328.smethod_40((GEnum249)1, new GDelegate134(this.OnWheelUp), this.genum192_0);
		GClass1328.smethod_40((GEnum249)0, new GDelegate134(this.OnWheelDown), this.genum192_0);
	}

	// Token: 0x06004C13 RID: 19475 RVA: 0x00035363 File Offset: 0x00033563
	protected virtual bool OnPointerPressed(object object_0, EventArgs eventArgs_0)
	{
		this.bool_6 = (this.method_12() && (!this.bool_7 || (this.gclass1405_0.gclass1360_1 == GClass1405.gclass1360_0 && GClass1405.gclass1360_0 != null)));
		return false;
	}

	// Token: 0x06004C14 RID: 19476 RVA: 0x0003539F File Offset: 0x0003359F
	protected virtual bool OnPointerReleased(object object_0, EventArgs eventArgs_0)
	{
		this.bool_6 = false;
		return false;
	}

	// Token: 0x06004C15 RID: 19477 RVA: 0x001E9CAC File Offset: 0x001E7EAC
	protected virtual bool OnWheelDown(object object_0, EventArgs eventArgs_0)
	{
		if (this.method_4() && this.method_12() && GClass1405.gclass1360_0 == null)
		{
			if (this.float_3 < 0f)
			{
				this.float_3 = 0f;
			}
			this.method_26(100f * this.float_4, 0f);
			return true;
		}
		return false;
	}

	// Token: 0x06004C16 RID: 19478 RVA: 0x001E9D04 File Offset: 0x001E7F04
	protected virtual bool OnWheelUp(object object_0, EventArgs eventArgs_0)
	{
		if (this.method_4() && this.method_12() && GClass1405.gclass1360_0 == null)
		{
			if (this.float_3 > 0f)
			{
				this.float_3 = 0f;
			}
			this.method_26(-100f * this.float_4, 0f);
			return true;
		}
		return false;
	}

	// Token: 0x06004C17 RID: 19479 RVA: 0x001E9D5C File Offset: 0x001E7F5C
	protected virtual bool OnDrag(object object_0, EventArgs eventArgs_0)
	{
		if (!this.method_4() || this.bool_9)
		{
			return false;
		}
		if (GClass1328.bool_29)
		{
			return false;
		}
		if (!this.bool_4)
		{
			if (!this.bool_6 || (!this.gclass1360_0.IsHovered() && (!this.bool_3 || !this.method_12())))
			{
				this.bool_9 = true;
				return false;
			}
			this.bool_4 = true;
			this.double_0 = 0.0;
			this.bool_5 = !this.gclass1360_0.IsHovered();
			this.gstruct84_0 = GClass1340.smethod_20() * GClass1187.gclass1433_0.method_7();
			this.gstruct84_1 = this.gstruct84_3 + new GStruct84(0f, this.gstruct84_3.Y - this.method_21().Y);
		}
		if (this.bool_4)
		{
			this.bool_6 = false;
			if (float.IsNaN(this.float_3) || float.IsInfinity(this.float_3))
			{
				this.float_3 = 0f;
			}
			this.float_5 = ((this.float_3 == 0f) ? 0.5f : (0f - (float)Math.Max(0.5, 0.9959999918937683 - 0.002 / (double)Math.Abs(this.float_3))));
			GStruct84 gstruct = GClass1340.smethod_20() * GClass1187.gclass1433_0.method_7();
			if (this.gstruct84_4 != GStruct84.Zero && GClass1187.double_8 > 0.0)
			{
				this.double_0 += GClass1187.double_8;
				float num = (float)((double)(this.gstruct84_4.Y - gstruct.Y) / this.double_0);
				float num2 = (float)Math.Pow((Math.Sign(num) == -Math.Sign(this.float_3) || Math.Abs(num) > Math.Abs(this.float_3)) ? 0.9 : 0.95, this.double_0);
				if (num != 0f)
				{
					this.double_0 = 0.0;
					this.float_3 = this.float_3 * num2 + (1f - num2) * num;
				}
			}
			this.gstruct84_4 = gstruct;
			if (this.bool_5)
			{
				this.method_19(this.gstruct84_1 + (this.gstruct84_0 - GClass1340.smethod_20() * GClass1187.gclass1433_0.method_7()), 0.5f);
			}
			else
			{
				this.method_19(this.gstruct84_1 + (GClass1340.smethod_20() * GClass1187.gclass1433_0.method_7() - this.gstruct84_0) * (this.gstruct84_2.Y - this.method_3()) / (this.method_3() - this.gclass1360_0.gstruct84_2.Y - 4f), 1f);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06004C18 RID: 19480 RVA: 0x001EA060 File Offset: 0x001E8260
	protected virtual bool OnDragEnd(object object_0, EventArgs eventArgs_0)
	{
		this.bool_9 = false;
		this.bool_6 = false;
		if (this.bool_4)
		{
			if (this.bool_5)
			{
				this.gstruct84_4 = GStruct84.Zero;
			}
			this.float_3 *= (float)Math.Pow(0.95, Math.Max(0.0, this.double_0 - 66.0));
			this.double_0 = 0.0;
			this.bool_4 = false;
			GDelegate130 gdelegate = this.gdelegate130_0;
			if (gdelegate != null)
			{
				gdelegate();
			}
		}
		return false;
	}

	// Token: 0x06004C19 RID: 19481 RVA: 0x000353A9 File Offset: 0x000335A9
	internal void method_16(GStruct84 gstruct84_6)
	{
		this.gstruct84_2 = gstruct84_6;
		this.method_19(this.gstruct84_3, 0f);
	}

	// Token: 0x06004C1A RID: 19482 RVA: 0x001EA0F8 File Offset: 0x001E82F8
	private void method_17()
	{
		this.bool_8 = (this.bool_0 && this.gstruct84_2.Y > this.method_3());
		this.gclass1360_0.bool_1 = this.bool_8;
		if (this.bool_8)
		{
			this.gclass1360_0.gstruct84_2 = new GStruct84(6f, Math.Max(14f, this.method_3() / this.gstruct84_2.Y * this.method_3() - 4f));
			this.gclass1360_0.gstruct84_1 = new GStruct84(this.bool_1 ? (2f + this.float_0) : (this.gstruct182_0.Width - 8f - this.float_0), this.method_1() + 2f + this.gstruct84_3.Y / (this.gstruct84_2.Y - this.method_3()) * (this.method_3() - this.gclass1360_0.gstruct84_2.Y - 4f));
		}
	}

	// Token: 0x06004C1B RID: 19483 RVA: 0x001EA20C File Offset: 0x001E840C
	internal void method_18(GStruct182 gstruct182_1)
	{
		GClass560.GClass1394 gclass = new GClass560.GClass1394();
		gclass.gstruct182_0 = gstruct182_1;
		this.gstruct182_0 = gclass.gstruct182_0;
		GClass560.GClass1394 gclass2 = gclass;
		gclass2.gstruct182_0.Width = gclass2.gstruct182_0.Width + this.gstruct84_5.X;
		GClass560.GClass1394 gclass3 = gclass;
		gclass3.gstruct182_0.Height = gclass3.gstruct182_0.Height + this.gstruct84_5.Y;
		this.gclass1405_0.method_25(gclass.gstruct182_0);
		this.gclass1405_1.method_25(gclass.gstruct182_0);
		this.list_0.ForEach(new Action<GClass1405>(gclass.method_0));
		this.method_16(this.gstruct84_2);
	}

	// Token: 0x06004C1C RID: 19484 RVA: 0x001EA2AC File Offset: 0x001E84AC
	internal void method_19(GStruct84 gstruct84_6, float float_6)
	{
		this.gstruct84_3 = new GStruct84((float)((!this.bool_1 || !this.bool_0 || !this.bool_2) ? 0 : -8), GClass1614.smethod_18(gstruct84_6.Y, this.float_2, Math.Max(this.float_2, this.gstruct84_2.Y - this.method_3())) * float_6 + gstruct84_6.Y * (1f - float_6));
		if (float.IsNaN(this.gstruct84_3.X))
		{
			this.gstruct84_3.X = 0f;
		}
		if (float.IsNaN(this.gstruct84_3.Y))
		{
			this.gstruct84_3.Y = this.float_2;
		}
		this.gclass1405_0.gstruct84_0 = this.gstruct84_3;
		this.gclass1405_1.gstruct84_0 = this.gstruct84_3;
		this.list_0.ForEach(delegate(GClass1405 gclass1405_2)
		{
			gclass1405_2.gstruct84_1 = this.gstruct84_3;
		});
		this.method_17();
	}

	// Token: 0x06004C1D RID: 19485 RVA: 0x000353C3 File Offset: 0x000335C3
	internal void Show()
	{
		this.method_6(1f);
	}

	// Token: 0x06004C1E RID: 19486 RVA: 0x000353D0 File Offset: 0x000335D0
	internal void Hide()
	{
		this.method_6(0f);
	}

	// Token: 0x06004C1F RID: 19487 RVA: 0x001EA3A8 File Offset: 0x001E85A8
	public void method_20()
	{
		if (this.method_4())
		{
			this.gclass1405_1.method_21();
			for (int i = this.list_0.Count - 1; i >= 0; i--)
			{
				if (!this.hashSet_0.Contains(this.list_0[i]))
				{
					this.list_0[i].method_21();
				}
			}
			this.gclass1405_0.method_21();
			for (int j = this.list_0.Count - 1; j >= 0; j--)
			{
				if (this.hashSet_0.Contains(this.list_0[j]))
				{
					this.list_0[j].method_21();
				}
			}
		}
	}

	// Token: 0x06004C20 RID: 19488 RVA: 0x001EA460 File Offset: 0x001E8660
	protected override void Dispose(bool bool_11)
	{
		this.method_15();
		this.gclass1405_0.Dispose();
		this.gclass1405_1.Dispose();
		this.list_0.ForEach(delegate(GClass1405 gclass1405_0)
		{
			gclass1405_0.Dispose();
		});
		base.Dispose(bool_11);
	}

	// Token: 0x06004C21 RID: 19489 RVA: 0x00006E54 File Offset: 0x00005054
	public override void Initialize()
	{
	}

	// Token: 0x06004C22 RID: 19490 RVA: 0x000353DD File Offset: 0x000335DD
	private GStruct84 method_21()
	{
		return new GStruct84(0f, GClass1614.smethod_18(this.gstruct84_3.Y, this.float_2, Math.Max(this.float_2, this.gstruct84_2.Y - this.method_3())));
	}

	// Token: 0x06004C23 RID: 19491 RVA: 0x0003541C File Offset: 0x0003361C
	internal bool method_22()
	{
		return this.bool_10;
	}

	// Token: 0x06004C24 RID: 19492 RVA: 0x001EA4BC File Offset: 0x001E86BC
	internal void method_23(bool bool_11)
	{
		if (this.bool_10 != bool_11)
		{
			this.bool_10 = bool_11;
			if (this.bool_10)
			{
				this.gclass1360_0.FadeIn(50, (GEnum264)0, 0);
			}
			else
			{
				this.gclass1360_0.method_15(50, (GEnum264)0, 0);
			}
			if (this.gdelegate130_1 != null)
			{
				this.gdelegate130_1();
			}
		}
	}

	// Token: 0x06004C25 RID: 19493 RVA: 0x001EA514 File Offset: 0x001E8714
	public override void Update()
	{
		if (this.method_4())
		{
			this.method_23(this.bool_8 && (this.method_12() || this.IsScrolling()));
			if (!this.method_0())
			{
				this.method_9(true);
			}
		}
		else
		{
			this.method_23(false);
			this.method_9(false);
		}
		if (Math.Abs(this.float_3) > 0.01f || !(this.method_21() == this.gstruct84_3))
		{
			this.int_0 = GClass1187.int_2;
			float num = this.method_29();
			this.method_19(new GStruct84(this.gstruct84_3.X, this.gstruct84_3.Y + num * (float)GClass1187.double_8), 0f);
			if (Math.Abs(num) <= 0.01f && !this.IsScrolling() && this.method_21() == this.gstruct84_3 && this.gdelegate130_0 != null)
			{
				this.gdelegate130_0();
			}
		}
	}

	// Token: 0x06004C26 RID: 19494 RVA: 0x001EA60C File Offset: 0x001E880C
	internal void method_24(float float_6, float float_7)
	{
		this.float_5 = float_7;
		if (this.float_5 == 0f)
		{
			this.float_5 = -0.98f;
		}
		float num = float_6 - this.gstruct84_3.Y;
		if (this.float_5 < 0f)
		{
			this.float_3 = (float)Math.Sign(num) * 0.01f - num * (float)Math.Log((double)(0f - this.float_5));
			return;
		}
		this.float_3 = (float)Math.Sign(num) * (float)Math.Sqrt((double)Math.Abs(num * this.float_5 * 2f));
	}

	// Token: 0x06004C27 RID: 19495 RVA: 0x001EA6A8 File Offset: 0x001E88A8
	internal float method_25()
	{
		if (float.IsNaN(this.float_3) || float.IsInfinity(this.float_3))
		{
			this.float_3 = 0f;
		}
		if (this.float_5 == 0f)
		{
			return 0f;
		}
		float num = (this.float_5 >= 0f) ? (this.gstruct84_3.Y + this.float_3 / this.float_5 * (this.float_3 / 2f) * (float)Math.Sign(this.float_3)) : (this.gstruct84_3.Y + ((float)Math.Sign(this.float_3) * 0.01f - this.float_3) / (float)Math.Log((double)(0f - this.float_5)));
		if (float.IsNaN(num))
		{
			throw new Exception(string.Concat(new string[]
			{
				"NaN in TargetHeight. ",
				this.gstruct84_3.Y.ToString(),
				" ",
				this.float_3.ToString(),
				" ",
				this.float_5.ToString()
			}));
		}
		return num;
	}

	// Token: 0x06004C28 RID: 19496 RVA: 0x001EA7CC File Offset: 0x001E89CC
	internal void method_26(float float_6, float float_7)
	{
		float num = this.method_25();
		this.method_24(num + float_6, float_7);
	}

	// Token: 0x06004C29 RID: 19497 RVA: 0x001EA7EC File Offset: 0x001E89EC
	internal void method_27(float float_6)
	{
		float float_7 = Math.Max(this.float_2, this.gstruct84_2.Y - this.method_3());
		this.method_24(float_7, float_6);
	}

	// Token: 0x06004C2A RID: 19498 RVA: 0x00035424 File Offset: 0x00033624
	internal void method_28()
	{
		this.float_3 = 0f;
		this.float_5 = -0.98f;
	}

	// Token: 0x06004C2B RID: 19499 RVA: 0x001EA820 File Offset: 0x001E8A20
	private float method_29()
	{
		if (this.bool_4)
		{
			return 0f;
		}
		float num = this.float_3;
		float num2 = this.method_21().Y - this.gstruct84_3.Y;
		if (num2 != 0f && !this.bool_4)
		{
			double num3 = 1.0 - 0.2 * this.double_1;
			if (Math.Sign(this.float_3) != Math.Sign(num2))
			{
				this.float_3 *= (float)Math.Pow(num3, GClass1187.double_0);
			}
			num = ((this.float_3 == num || GClass1187.double_0 <= 0.0) ? this.float_3 : ((this.float_3 - num) / (float)(GClass1187.double_0 * Math.Log(num3))));
		}
		else if (this.float_5 < 0f)
		{
			float num4 = (float)Math.Min((double)((Math.Abs(this.float_3) <= 0.01f) ? 0f : ((float)Math.Log((double)(0.01f / Math.Abs(this.float_3)), (double)(0f - this.float_5)))), GClass1187.double_8);
			this.float_3 *= (float)Math.Pow((double)(0f - this.float_5), (double)num4);
			float num5;
			if (num4 > 0f)
			{
				if (this.float_3 != num)
				{
					num5 = (this.float_3 - num) / (float)((double)num4 * Math.Log((double)(0f - this.float_5)));
					goto IL_17E;
				}
			}
			num5 = this.float_3;
			IL_17E:
			num = num5;
			num *= num4 / (float)GClass1187.double_8;
		}
		else if (this.float_5 > 0f)
		{
			float num6 = Math.Abs(this.float_3) / this.float_5;
			if (this.float_3 > 0f)
			{
				this.float_3 = Math.Max(0f, this.float_3 - this.float_5 * (float)GClass1187.double_8);
			}
			else if (this.float_3 < 0f)
			{
				this.float_3 = Math.Min(0f, this.float_3 + this.float_5 * (float)GClass1187.double_8);
			}
			num = (num + this.float_3) * Math.Min(num6 / (float)GClass1187.double_8, 1f) / 2f;
		}
		if (Math.Abs(num) <= 0.01f && Math.Abs(this.float_3) <= 0.01f && (double)Math.Abs(num2) < 0.5)
		{
			this.method_19(this.method_21(), 0f);
			num = 0f;
			this.float_3 = 0f;
			this.float_5 = -0.98f;
		}
		else if (GClass1187.double_8 > 0.0)
		{
			float num7 = num2 - num2 * (float)Math.Pow(1.0 - 0.005 * this.double_1, GClass1187.double_8);
			num += num7 / (float)GClass1187.double_8;
		}
		return num;
	}

	// Token: 0x06004C2C RID: 19500 RVA: 0x001EAB10 File Offset: 0x001E8D10
	public void method_30(bool bool_11, bool bool_12)
	{
		GClass560.GClass1395 gclass = new GClass560.GClass1395();
		gclass.bool_0 = bool_12;
		this.gclass1405_0.method_14(gclass.bool_0);
		this.gclass1405_1.method_14(gclass.bool_0);
		this.gclass1405_0.method_11(this.gclass1360_0);
		if (bool_11)
		{
			this.method_16(GStruct84.Zero);
		}
		this.list_0.ForEach(new Action<GClass1405>(gclass.method_0));
	}

	// Token: 0x06004C2D RID: 19501 RVA: 0x0003543C File Offset: 0x0003363C
	internal void method_31(GClass1405 gclass1405_2)
	{
		gclass1405_2.method_25(this.gstruct182_0);
		gclass1405_2.bool_15 = this.method_7();
		this.list_0.Add(gclass1405_2);
	}

	// Token: 0x06004C2E RID: 19502 RVA: 0x00035462 File Offset: 0x00033662
	internal void method_32(GClass1405 gclass1405_2)
	{
		this.method_31(gclass1405_2);
		this.hashSet_0.Add(gclass1405_2);
	}

	// Token: 0x04003890 RID: 14480
	private GEnum192 genum192_0;

	// Token: 0x04003891 RID: 14481
	private GEnum193 genum193_0 = (GEnum193)2;

	// Token: 0x04003892 RID: 14482
	internal bool bool_0 = true;

	// Token: 0x04003893 RID: 14483
	internal bool bool_1;

	// Token: 0x04003894 RID: 14484
	internal float float_0;

	// Token: 0x04003895 RID: 14485
	private readonly GClass1360 gclass1360_0;

	// Token: 0x04003896 RID: 14486
	internal bool bool_2 = true;

	// Token: 0x04003897 RID: 14487
	internal bool bool_3 = true;

	// Token: 0x04003898 RID: 14488
	internal bool bool_4;

	// Token: 0x04003899 RID: 14489
	private bool bool_5;

	// Token: 0x0400389A RID: 14490
	private GStruct84 gstruct84_0;

	// Token: 0x0400389B RID: 14491
	private GStruct84 gstruct84_1;

	// Token: 0x0400389C RID: 14492
	internal GStruct182 gstruct182_0;

	// Token: 0x0400389D RID: 14493
	private float float_1;

	// Token: 0x0400389E RID: 14494
	internal GStruct84 gstruct84_2;

	// Token: 0x0400389F RID: 14495
	internal float float_2;

	// Token: 0x040038A0 RID: 14496
	internal int int_0;

	// Token: 0x040038A1 RID: 14497
	internal GStruct84 gstruct84_3;

	// Token: 0x040038A2 RID: 14498
	internal float float_3;

	// Token: 0x040038A3 RID: 14499
	internal GClass1405 gclass1405_0;

	// Token: 0x040038A4 RID: 14500
	internal GClass1405 gclass1405_1;

	// Token: 0x040038A5 RID: 14501
	internal List<GClass1405> list_0 = new List<GClass1405>();

	// Token: 0x040038A6 RID: 14502
	private readonly HashSet<GClass1405> hashSet_0 = new HashSet<GClass1405>();

	// Token: 0x040038A7 RID: 14503
	protected bool bool_6;

	// Token: 0x040038A8 RID: 14504
	private GDelegate130 gdelegate130_0;

	// Token: 0x040038A9 RID: 14505
	private GDelegate130 gdelegate130_1;

	// Token: 0x040038AA RID: 14506
	internal bool bool_7;

	// Token: 0x040038AB RID: 14507
	private bool bool_8;

	// Token: 0x040038AC RID: 14508
	public float float_4 = 1f;

	// Token: 0x040038AD RID: 14509
	private GStruct84 gstruct84_4;

	// Token: 0x040038AE RID: 14510
	protected bool bool_9;

	// Token: 0x040038AF RID: 14511
	private double double_0;

	// Token: 0x040038B0 RID: 14512
	internal GStruct84 gstruct84_5 = GStruct84.Zero;

	// Token: 0x040038B1 RID: 14513
	private bool bool_10;

	// Token: 0x040038B2 RID: 14514
	private float float_5 = -0.98f;

	// Token: 0x040038B3 RID: 14515
	internal double double_1 = 2.0;

	// Token: 0x02000AB4 RID: 2740
	public sealed class GClass1392
	{
		// Token: 0x06004C30 RID: 19504 RVA: 0x00035486 File Offset: 0x00033686
		internal void method_0(GClass1405 gclass1405_0)
		{
			gclass1405_0.float_0 = this.float_0;
		}

		// Token: 0x040038B4 RID: 14516
		public float float_0;
	}

	// Token: 0x02000AB5 RID: 2741
	[Serializable]
	public sealed class GClass1393
	{
		// Token: 0x040038B5 RID: 14517
		public static readonly GClass560.GClass1393 instance = new GClass560.GClass1393();

		// Token: 0x040038B6 RID: 14518
		public static Action<GClass1405> action;
	}

	// Token: 0x02000AB6 RID: 2742
	public sealed class GClass1394
	{
		// Token: 0x06004C34 RID: 19508 RVA: 0x000354A0 File Offset: 0x000336A0
		internal void method_0(GClass1405 gclass1405_0)
		{
			gclass1405_0.method_25(this.gstruct182_0);
		}

		// Token: 0x040038B7 RID: 14519
		public GStruct182 gstruct182_0;
	}

	// Token: 0x02000AB7 RID: 2743
	public sealed class GClass1395
	{
		// Token: 0x06004C36 RID: 19510 RVA: 0x000354AE File Offset: 0x000336AE
		internal void method_0(GClass1405 gclass1405_0)
		{
			gclass1405_0.method_14(this.bool_0);
		}

		// Token: 0x040038B8 RID: 14520
		public bool bool_0;
	}
}
