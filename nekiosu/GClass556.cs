using System;

// Token: 0x02000923 RID: 2339
public sealed class GClass556 : GClass539
{
	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x06004286 RID: 17030 RVA: 0x0002FA6E File Offset: 0x0002DC6E
	internal static bool IsCapturingKey
	{
		get
		{
			return GClass556.gclass556_0 != null && GClass556.gclass556_0.bool_0 && GClass556.gclass556_0.genum189_0 > GEnum189.None;
		}
	}

	// Token: 0x06004287 RID: 17031 RVA: 0x001ADCC4 File Offset: 0x001ABEC4
	public GClass556() : base(GClass1311.smethod_0(GEnum116.Options_Input_KeyBindings), false)
	{
		this.gclass560_0 = new GClass560(new GStruct83(110, 30, 420, 420), GStruct84.Zero, false, 0f, GEnum192.Dialog);
	}

	// Token: 0x06004288 RID: 17032 RVA: 0x001ADD18 File Offset: 0x001ABF18
	internal override void Show()
	{
		this.gclass1405_0.bool_15 = true;
		this.gclass560_0.method_8(true);
		GClass1345 gclass = new GClass1345(new EventHandler(this.method_14), false, true);
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		this.gclass1367_2 = new GClass1367(string.Empty, 40f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 120f), 1f, true, GStruct88.Orange);
		this.gclass1367_2.method_62(true);
		this.gclass1367_2.method_53(true);
		this.gclass1367_2.gstruct84_9 = new GStruct84(1024f, 0f);
		this.gclass1367_2.genum270_0 = (GEnum270)2;
		this.gclass1367_2.genum275_0 = GEnum275.Centre;
		this.gclass1405_1.method_11(this.gclass1367_2);
		this.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.OptionsBindKey_ChangeBinding), 40f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 1f, true, GStruct88.White);
		this.gclass1367_0.method_62(true);
		this.gclass1367_0.gstruct84_9 = new GStruct84(1024f, 0f);
		this.gclass1367_0.genum270_0 = (GEnum270)2;
		this.gclass1367_0.genum275_0 = GEnum275.Centre;
		this.gclass1405_1.method_11(this.gclass1367_0);
		this.gclass1367_1 = new GClass1367(GClass1311.smethod_0(GEnum116.OptionsBindKey_ConflictsWarning), 30f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 360f), 1f, true, GStruct88.LightYellow);
		this.gclass1367_1.method_62(true);
		this.gclass1367_1.gstruct84_9 = new GStruct84(1024f, 0f);
		this.gclass1367_1.genum270_0 = (GEnum270)2;
		this.gclass1367_1.genum275_0 = GEnum275.Centre;
		this.gclass1405_1.method_11(this.gclass1367_1);
		GClass1360 gclass2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.91f, true, new GStruct88(0, 0, 0, 220), null);
		gclass2.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1);
		this.gclass1405_1.method_11(gclass2);
		this.method_11();
		base.Show();
	}

	// Token: 0x06004289 RID: 17033 RVA: 0x001ADF6C File Offset: 0x001AC16C
	internal void method_11()
	{
		GClass556.GClass1259 rebuildListClosure = new GClass556.GClass1259();
		rebuildListClosure.gclass556_0 = this;
		this.gclass560_0.method_30(false, true);
		int num = 0;
		for (int i = 1; i < GClass1338.string_0.Length; i++)
		{
			GClass556.GClass1260 gclass = new GClass556.GClass1260();
			gclass.gclass1259_0 = rebuildListClosure;
			string text = GClass1338.string_0[i];
			if (!text.StartsWith("__"))
			{
				bool flag;
				if (flag = (text[0] == '_'))
				{
					text = text.Substring(1);
				}
				gclass.gclass1367_0 = new GClass1367(text, (float)(flag ? 16 : 14), new GStruct84(0f, (float)num), new GStruct84(402f, 17f), flag ? 0.97f : 0.98f, true, GStruct88.White, false);
				this.gclass560_0.gclass1405_0.method_11(gclass.gclass1367_0);
				gclass.gclass1367_0.method_57(GStruct88.Black);
				if (flag)
				{
					gclass.gclass1367_0.method_61(GStruct88.YellowGreen);
					gclass.gclass1367_0.genum270_0 = (GEnum270)2;
				}
				else
				{
					GClass556.GClass1261 bindingRow = new GClass556.GClass1261();
					bindingRow.gclass1260_0 = gclass;
					bindingRow.gclass1260_0.gclass1367_0.int_8 = 2;
					bindingRow.gclass1260_0.gclass1367_0.method_59(GStruct88.LightGray);
					bindingRow.gclass1260_0.gclass1367_0.bool_1 = true;
					bindingRow.gclass1260_0.gclass1367_0.method_34(delegate(object sender, EventArgs e)
					{
						bindingRow.gclass1260_0.gclass1367_0.method_57(GStruct88.Gray);
						bindingRow.gclass1260_0.gclass1367_0.method_61(GStruct88.Black);
						bindingRow.gclass1260_0.gclass1367_0.bool_21 = true;
					});
					bindingRow.gclass1260_0.gclass1367_0.method_36(new EventHandler(bindingRow.gclass1260_0.method_0));
					bindingRow.string_0 = text;
					bindingRow.genum189_0 = (GEnum189)i;
					bindingRow.gclass1260_0.gclass1367_0.method_2(new EventHandler(bindingRow.method_0));
					bindingRow.gclass1260_0.gclass1367_0.bool_2 = true;
					bindingRow.gclass1260_0.gclass1367_0.genum270_0 = (GEnum270)1;
					GClass1367 gclass2 = new GClass1367(GClass1338.smethod_9((GEnum189)i), 12f, new GStruct84(300f, (float)(num + 1)), new GStruct84(100f, 15f), 1f, true, GStruct88.Gold, false);
					gclass2.method_57(new GStruct88(0, 0, 0, 160));
					gclass2.int_8 = 2;
					gclass2.method_59(GStruct88.LightGray);
					gclass2.genum270_0 = (GEnum270)2;
					this.gclass560_0.gclass1405_0.method_11(gclass2);
				}
				num += 17;
			}
		}
		rebuildListClosure.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.Options_ResetAllBindings), 14f, new GStruct84(0f, (float)num), new GStruct84(402f, 17f), 0.98f, true, GStruct88.White, false);
		rebuildListClosure.gclass1367_0.method_59(GStruct88.LightGray);
		rebuildListClosure.gclass1367_0.method_57(GStruct88.Black);
		rebuildListClosure.gclass1367_0.method_61(GStruct88.White);
		rebuildListClosure.gclass1367_0.bool_1 = true;
		rebuildListClosure.gclass1367_0.method_34(delegate(object sender, EventArgs e)
		{
			rebuildListClosure.gclass1367_0.method_57(GStruct88.Red);
			rebuildListClosure.gclass1367_0.bool_21 = true;
		});
		rebuildListClosure.gclass1367_0.method_36(new EventHandler(rebuildListClosure.method_0));
		rebuildListClosure.gclass1367_0.method_2(delegate(object sender, EventArgs e)
		{
			GClass1338.smethod_13(true);
			rebuildListClosure.gclass556_0.method_11();
			rebuildListClosure.gclass556_0.gclass560_0.method_24(0f, -0.99f);
		});
		rebuildListClosure.gclass1367_0.genum270_0 = (GEnum270)2;
		num += 17;
		this.gclass560_0.gclass1405_0.method_11(rebuildListClosure.gclass1367_0);
		this.gclass560_0.method_16(new GStruct84(510f, (float)num));
	}

	// Token: 0x0600428A RID: 17034 RVA: 0x0002FA92 File Offset: 0x0002DC92
	private void method_12(GEnum189 genum189_1, string string_1)
	{
		this.gclass1367_2.SetText(string_1);
		this.gclass1367_0.FadeIn(200, (GEnum264)0, 0);
		this.gclass1367_1.FadeIn(200, (GEnum264)0, 0);
		this.genum189_0 = genum189_1;
		GClass556.gclass556_0 = this;
	}

	// Token: 0x0600428B RID: 17035 RVA: 0x001AE37C File Offset: 0x001AC57C
	private bool method_13(GEnum104 genum104_1)
	{
		if (this.genum189_0 == GEnum189.None)
		{
			return false;
		}
		if (GClass1338.smethod_6(this.genum189_0))
		{
			if (GClass1338.smethod_4(genum104_1))
			{
				this.genum104_0 = genum104_1;
				return true;
			}
			this.genum104_0 = GEnum104.None;
			genum104_1 = GClass1338.smethod_5(genum104_1);
		}
		if (this.genum189_0 == GEnum189.OsuLeft && GClass1338.smethod_7(GEnum189.OsuRight) == genum104_1)
		{
			return false;
		}
		if (this.genum189_0 == GEnum189.OsuRight && GClass1338.smethod_7(GEnum189.OsuLeft) == genum104_1)
		{
			return false;
		}
		GClass1338.smethod_0(this.genum189_0, genum104_1);
		this.genum189_0 = GEnum189.None;
		this.method_11();
		return true;
	}

	// Token: 0x0600428C RID: 17036 RVA: 0x0002FAD1 File Offset: 0x0002DCD1
	internal override bool OnKeyDown(GEnum104 genum104_1)
	{
		if (this.genum189_0 != GEnum189.None && genum104_1 == GEnum104.Escape)
		{
			this.genum189_0 = GEnum189.None;
			return true;
		}
		return base.OnKeyDown(genum104_1) || this.method_13(genum104_1);
	}

	// Token: 0x0600428D RID: 17037 RVA: 0x0002FAFB File Offset: 0x0002DCFB
	internal override void DrawDialog()
	{
		base.DrawDialog();
		this.gclass560_0.method_20();
		if (this.genum189_0 != GEnum189.None)
		{
			this.gclass1405_1.method_21();
		}
	}

	// Token: 0x0600428E RID: 17038 RVA: 0x001AE404 File Offset: 0x001AC604
	public override void Update()
	{
		base.Update();
		if (this.genum104_0 != GEnum104.None && !GClass1595.smethod_9(this.genum104_0))
		{
			GEnum104 genum104_ = this.genum104_0;
			this.genum104_0 = GEnum104.None;
			if (this.genum189_0 != GEnum189.None)
			{
				GClass1338.smethod_0(this.genum189_0, genum104_);
				this.genum189_0 = GEnum189.None;
				this.method_11();
			}
		}
		this.gclass560_0.Update();
	}

	// Token: 0x0600428F RID: 17039 RVA: 0x0002FB22 File Offset: 0x0002DD22
	protected override void Dispose(bool bool_5)
	{
		base.Dispose(bool_5);
		this.gclass1405_1.Dispose();
		this.gclass560_0.Dispose();
	}

	// Token: 0x06004290 RID: 17040 RVA: 0x00028DCE File Offset: 0x00026FCE
	private void method_14(object sender, EventArgs e)
	{
		this.Close(false);
	}

	// Token: 0x040030A9 RID: 12457
	private GClass560 gclass560_0;

	// Token: 0x040030AA RID: 12458
	private GClass1405 gclass1405_1 = new GClass1405(true);

	// Token: 0x040030AB RID: 12459
	private GEnum189 genum189_0;

	// Token: 0x040030AC RID: 12460
	private static GClass556 gclass556_0;

	// Token: 0x040030AD RID: 12461
	private GClass1367 gclass1367_0;

	// Token: 0x040030AE RID: 12462
	private GClass1367 gclass1367_1;

	// Token: 0x040030AF RID: 12463
	private GClass1367 gclass1367_2;

	// Token: 0x040030B0 RID: 12464
	private GEnum104 genum104_0;

	// Token: 0x02000924 RID: 2340
	public sealed class GClass1259
	{
		// Token: 0x06004291 RID: 17041 RVA: 0x0002FB41 File Offset: 0x0002DD41
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass1367_0.method_57(GStruct88.Black);
			this.gclass1367_0.bool_21 = true;
		}

		// Token: 0x040030B1 RID: 12465
		public GClass556 gclass556_0;

		// Token: 0x040030B2 RID: 12466
		public GClass1367 gclass1367_0;
	}

	// Token: 0x02000925 RID: 2341
	public sealed class GClass1260
	{
		// Token: 0x06004293 RID: 17043 RVA: 0x0002FB5F File Offset: 0x0002DD5F
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass1367_0.method_57(GStruct88.Black);
			this.gclass1367_0.method_61(GStruct88.White);
			this.gclass1367_0.bool_21 = true;
		}

		// Token: 0x040030B3 RID: 12467
		public GClass1367 gclass1367_0;

		// Token: 0x040030B4 RID: 12468
		public GClass556.GClass1259 gclass1259_0;
	}

	// Token: 0x02000926 RID: 2342
	public sealed class GClass1261
	{
		// Token: 0x06004295 RID: 17045 RVA: 0x0002FB8D File Offset: 0x0002DD8D
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass1260_0.gclass1259_0.gclass556_0.method_12(this.genum189_0, this.string_0);
		}

		// Token: 0x040030B5 RID: 12469
		public GEnum189 genum189_0;

		// Token: 0x040030B6 RID: 12470
		public string string_0;

		// Token: 0x040030B7 RID: 12471
		public GClass556.GClass1260 gclass1260_0;
	}
}
