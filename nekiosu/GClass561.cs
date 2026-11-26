using System;
using System.Collections.Generic;

// Token: 0x020005C1 RID: 1473
public sealed class GClass561 : GClass560
{
	// Token: 0x06002D9D RID: 11677 RVA: 0x0011DA64 File Offset: 0x0011BC64
	internal GClass561() : base(new GStruct83(GClass1187.gclass1433_0.method_0() - 66, 80, 66, 290), GStruct84.Zero, true, 0f, GEnum192.Default)
	{
		this.bool_3 = false;
	}

	// Token: 0x06002D9E RID: 11678 RVA: 0x00022AD6 File Offset: 0x00020CD6
	private GClass572 method_33()
	{
		return GClass572.gclass572_0;
	}

	// Token: 0x06002D9F RID: 11679 RVA: 0x00022ADD File Offset: 0x00020CDD
	private GClass812 method_34()
	{
		return this.method_33().gclass812_0;
	}

	// Token: 0x06002DA0 RID: 11680 RVA: 0x00022AEA File Offset: 0x00020CEA
	private GClass1405 method_35()
	{
		return this.gclass1405_0;
	}

	// Token: 0x06002DA1 RID: 11681 RVA: 0x00022AF2 File Offset: 0x00020CF2
	private GClass635 method_36()
	{
		return this.method_33().gclass635_0;
	}

	// Token: 0x06002DA2 RID: 11682 RVA: 0x0011DAB8 File Offset: 0x0011BCB8
	private void method_37(GClass1367 gclass1367_1)
	{
		if (this.gclass1367_0 != null)
		{
			GClass1367 gclass = this.gclass1367_0;
			this.gclass1367_0.bool_22 = false;
			gclass.method_53(false);
		}
		if (gclass1367_1 != null)
		{
			gclass1367_1.bool_22 = true;
			gclass1367_1.method_53(true);
		}
		this.gclass1367_0 = gclass1367_1;
	}

	// Token: 0x06002DA3 RID: 11683 RVA: 0x0011DB00 File Offset: 0x0011BD00
	private bool method_38()
	{
		GClass1360 gclass = this.method_35().gclass1360_1;
		return gclass != null && gclass.int_0 == 2;
	}

	// Token: 0x06002DA4 RID: 11684 RVA: 0x0011DB28 File Offset: 0x0011BD28
	protected override bool OnPointerPressed(object object_0, EventArgs eventArgs_0)
	{
		int num;
		if (!base.OnPointerPressed(object_0, eventArgs_0))
		{
			GClass1360 gclass = this.method_35().gclass1360_1;
			num = ((gclass == null || gclass.int_0 <= 0) ? 0 : 1);
		}
		else
		{
			num = 1;
		}
		bool result = (byte)num > 0;
		this.bool_12 = ((byte)num > 0);
		return result;
	}

	// Token: 0x06002DA5 RID: 11685 RVA: 0x00022AFF File Offset: 0x00020CFF
	protected override bool OnPointerReleased(object object_0, EventArgs eventArgs_0)
	{
		return base.OnPointerReleased(object_0, eventArgs_0) || this.bool_12;
	}

	// Token: 0x06002DA6 RID: 11686 RVA: 0x0011DB70 File Offset: 0x0011BD70
	protected override bool OnDrag(object object_0, EventArgs eventArgs_0)
	{
		if (this.gclass1360_1 != null)
		{
			return true;
		}
		if (!this.bool_4 && !this.bool_9 && this.bool_6 && this.method_38())
		{
			this.gclass1360_1 = this.method_35().gclass1360_1;
			this.gclass1360_1.float_0 = 1f;
			this.method_35().method_12();
			this.gstruct84_6 = GClass1340.smethod_20();
			return true;
		}
		return base.OnDrag(object_0, eventArgs_0);
	}

	// Token: 0x06002DA7 RID: 11687 RVA: 0x0011DBE8 File Offset: 0x0011BDE8
	protected override bool OnDragEnd(object object_0, EventArgs eventArgs_0)
	{
		bool result = base.OnDragEnd(object_0, eventArgs_0);
		if (this.gclass1360_1 == null)
		{
			return result;
		}
		this.gclass1360_1.gstruct84_5 = GStruct84.Zero;
		int num = 0;
		int num2 = 0;
		foreach (GClass1357 gclass in this.method_35().list_2.FindAll(new Predicate<GClass1357>(GClass561.GClass824.numericTagPredicates.method_0)))
		{
			if (gclass.list_0.Count > 0)
			{
				gclass.gstruct84_1 = gclass.list_0[0].gstruct84_1;
				gclass.list_0.Clear();
			}
			if (gclass.gstruct84_0 == gclass.gstruct84_1)
			{
				if (gclass.int_0 == 1)
				{
					num++;
					num2 = 0;
				}
				else
				{
					num2++;
				}
			}
		}
		GClass629 gclass629_ = (GClass629)this.gclass1360_1.object_0;
		this.method_34().method_22(gclass629_, (GEnum120)(num - 1), num2);
		this.gclass1360_1 = null;
		this.bool_11 = true;
		return result;
	}

	// Token: 0x06002DA8 RID: 11688 RVA: 0x0011DD08 File Offset: 0x0011BF08
	internal void method_39(GClass629 gclass629_0)
	{
		if (gclass629_0 == null)
		{
			this.method_37(null);
			return;
		}
		GClass1367 gclass1367_;
		this.dictionary_0.TryGetValue(gclass629_0, out gclass1367_);
		this.method_37(gclass1367_);
	}

	// Token: 0x06002DA9 RID: 11689 RVA: 0x00022B13 File Offset: 0x00020D13
	internal void method_40()
	{
		base.Update();
		this.method_41();
		this.method_42();
	}

	// Token: 0x06002DAA RID: 11690 RVA: 0x0011DD38 File Offset: 0x0011BF38
	private void method_41()
	{
		if (this.gclass1360_1 == null)
		{
			return;
		}
		this.gclass1360_1.gstruct84_1 = this.gclass1360_1.gstruct84_0 + (GClass1340.smethod_20() - this.gstruct84_6) / GClass1187.gclass1433_0.method_2();
		foreach (GClass1357 gclass in this.method_35().list_2.FindAll((GClass1357 gclass1357_0) => gclass1357_0.int_0 > 0))
		{
			GClass1367 gclass2 = gclass as GClass1367;
			if (this.gclass1360_1 != gclass && !(((gclass2 != null) ? gclass2.GetText() : null) == "Background"))
			{
				if (gclass.gstruct84_0.Y > this.gclass1360_1.gstruct84_1.Y - this.float_6 / 2f)
				{
					if (gclass.gstruct84_1 == gclass.gstruct84_0)
					{
						gclass.method_17(gclass.gstruct84_0 + new GStruct84(0f, this.float_6), 80);
					}
				}
				else if (gclass.gstruct84_0.Y < this.gclass1360_1.gstruct84_1.Y && gclass.gstruct84_1 != gclass.gstruct84_0)
				{
					gclass.method_17(gclass.gstruct84_0, 80);
				}
			}
		}
	}

	// Token: 0x06002DAB RID: 11691 RVA: 0x0011DEC8 File Offset: 0x0011C0C8
	private void method_42()
	{
		if (!this.bool_11)
		{
			return;
		}
		base.method_30(true, true);
		this.dictionary_0.Clear();
		float num = 0f;
		float num2 = 0.5f;
		List<GClass629>[] list_ = this.method_36().list_3;
		bool[] bool_ = this.method_36().bool_9;
		float num3 = GClass804.smethod_0(GClass1187.smethod_0(), false) / 96f;
		for (int i = 0; i < list_.Length; i++)
		{
			List<GClass629> list = list_[i];
			bool flag = bool_[i];
			GClass1367 gclass = this.method_43((GEnum120)i, num3, num2, num, flag);
			if (this.float_6 == 0f)
			{
				this.float_6 = (gclass.GetTextSize().Y + 4f * num3) / GClass1187.gclass1433_0.method_2();
			}
			num += this.float_6;
			num2 += 0.0001f;
			this.method_35().method_11(gclass);
			if (flag)
			{
				foreach (GClass629 gclass2 in list)
				{
					if (gclass2.gclass1360_0 != null)
					{
						GClass1367 gclass3 = this.method_44(gclass2, num3, num2, num);
						if (gclass2 == this.method_34().gclass629_1)
						{
							this.method_37(gclass3);
						}
						num += (gclass3.GetTextSize().Y + 4f * num3) / GClass1187.gclass1433_0.method_2();
						num2 += 0.0001f;
						this.method_35().method_11(gclass3);
						this.dictionary_0.Add(gclass2, gclass3);
					}
				}
			}
		}
		base.method_16(new GStruct84(66f, num));
		this.bool_11 = false;
	}

	// Token: 0x06002DAC RID: 11692 RVA: 0x0011E084 File Offset: 0x0011C284
	private GClass1367 method_43(GEnum120 genum120_0, float float_7, float float_8, float float_9, bool bool_13)
	{
		GClass561.GClass823 gclass = new GClass561.GClass823();
		gclass.gclass561_0 = this;
		gclass.genum120_0 = genum120_0;
		GClass1367 gclass2 = new GClass1367(gclass.genum120_0.ToString(), 8f * float_7, new GStruct84(0f, float_9), float_8, true, bool_13 ? GStruct88.Orange : GStruct88.LightGray);
		gclass2.bool_20 = false;
		gclass2.bool_17 = false;
		gclass2.method_62(true);
		gclass2.int_0 = 1;
		gclass2.bool_1 = true;
		gclass.gclass1367_0 = gclass2;
		gclass.gclass1367_0.method_34(new EventHandler(gclass.method_0));
		gclass.gclass1367_0.method_36(new EventHandler(gclass.method_1));
		gclass.gclass1367_0.method_2(new EventHandler(gclass.method_2));
		return gclass.gclass1367_0;
	}

	// Token: 0x06002DAD RID: 11693 RVA: 0x0011E158 File Offset: 0x0011C358
	private GClass1367 method_44(GClass629 gclass629_0, float float_7, float float_8, float float_9)
	{
		GClass561.GClass822 eventRowHandlers = new GClass561.GClass822();
		eventRowHandlers.gclass561_0 = this;
		eventRowHandlers.gclass629_0 = gclass629_0;
		GClass1367 gclass = new GClass1367((eventRowHandlers.gclass629_0.string_0.Length >= 4) ? eventRowHandlers.gclass629_0.string_0.Remove(eventRowHandlers.gclass629_0.string_0.Length - 4) : (eventRowHandlers.gclass629_0.string_0 + " "), 8f * float_7, new GStruct84(2f, float_9), float_8, true, GStruct88.White);
		gclass.bool_20 = false;
		gclass.bool_17 = false;
		gclass.method_62(true);
		gclass.object_0 = eventRowHandlers.gclass629_0;
		gclass.int_0 = 2;
		gclass.bool_1 = true;
		eventRowHandlers.gclass1367_0 = gclass;
		eventRowHandlers.gclass1367_0.method_34(delegate(object sender, EventArgs e)
		{
			eventRowHandlers.gclass1367_0.method_57(new GStruct88(92, 92, 92));
			eventRowHandlers.gclass1367_0.bool_21 = true;
		});
		eventRowHandlers.gclass1367_0.method_36(new EventHandler(eventRowHandlers.method_0));
		eventRowHandlers.gclass1367_0.method_2(new EventHandler(eventRowHandlers.method_1));
		return eventRowHandlers.gclass1367_0;
	}

	// Token: 0x04002181 RID: 8577
	private readonly Dictionary<GClass629, GClass1367> dictionary_0 = new Dictionary<GClass629, GClass1367>();

	// Token: 0x04002182 RID: 8578
	private GClass1360 gclass1360_1;

	// Token: 0x04002183 RID: 8579
	private GClass1367 gclass1367_0;

	// Token: 0x04002184 RID: 8580
	private float float_6;

	// Token: 0x04002185 RID: 8581
	private GStruct84 gstruct84_6;

	// Token: 0x04002186 RID: 8582
	internal bool bool_11 = true;

	// Token: 0x04002187 RID: 8583
	private bool bool_12;

	// Token: 0x020005C2 RID: 1474
	public sealed class GClass822
	{
		// Token: 0x06002DAE RID: 11694 RVA: 0x00022B27 File Offset: 0x00020D27
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass1367_0.method_57(GStruct88.TransparentWhite);
			this.gclass1367_0.bool_21 = true;
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x0011E2B8 File Offset: 0x0011C4B8
		internal void method_1(object sender, EventArgs e)
		{
			this.gclass561_0.method_37(this.gclass1367_0);
			if ((!this.gclass629_0.gclass1360_0.bool_3 || GClass1340.bool_0) && this.gclass629_0.gclass1360_0.list_0.Count > 0)
			{
				GClass1519.smethod_3(this.gclass629_0.gclass1360_0.list_0[0].int_0, false, false);
			}
			this.gclass561_0.method_34().method_26(this.gclass629_0, false);
		}

		// Token: 0x04002188 RID: 8584
		public GClass1367 gclass1367_0;

		// Token: 0x04002189 RID: 8585
		public GClass561 gclass561_0;

		// Token: 0x0400218A RID: 8586
		public GClass629 gclass629_0;
	}

	// Token: 0x020005C3 RID: 1475
	public sealed class GClass823
	{
		// Token: 0x06002DB1 RID: 11697 RVA: 0x00022B45 File Offset: 0x00020D45
		internal void method_0(object sender, EventArgs e)
		{
			if (this.gclass561_0.method_34().gclass629_1 != null)
			{
				this.gclass1367_0.method_53(true);
				this.gclass1367_0.bool_21 = true;
			}
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x00022B71 File Offset: 0x00020D71
		internal void method_1(object sender, EventArgs e)
		{
			this.gclass1367_0.method_53(false);
			this.gclass1367_0.bool_21 = true;
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x0011E340 File Offset: 0x0011C540
		internal void method_2(object sender, EventArgs e)
		{
			if (this.gclass561_0.method_34().gclass629_1 != null)
			{
				this.gclass561_0.method_34().method_22(this.gclass561_0.method_34().gclass629_1, this.genum120_0, -1);
				return;
			}
			this.gclass561_0.method_34().method_5(this.genum120_0);
		}

		// Token: 0x0400218B RID: 8587
		public GClass561 gclass561_0;

		// Token: 0x0400218C RID: 8588
		public GClass1367 gclass1367_0;

		// Token: 0x0400218D RID: 8589
		public GEnum120 genum120_0;
	}

	// Token: 0x020005C4 RID: 1476
	[Serializable]
	public sealed class GClass824
	{
		// Token: 0x06002DB5 RID: 11701 RVA: 0x00022B8B File Offset: 0x00020D8B
		internal bool method_0(GClass1357 gclass1357_0)
		{
			return gclass1357_0.int_0 > 0;
		}

		// Token: 0x0400218E RID: 8590
		public static readonly GClass561.GClass824 numericTagPredicates = new GClass561.GClass824();

		// Token: 0x0400218F RID: 8591
		public static Predicate<GClass1357> predicate;

		// Token: 0x04002190 RID: 8592
		public static Predicate<GClass1357> predicate2;
	}
}
