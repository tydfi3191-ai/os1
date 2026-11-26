using System;
using System.Collections.Generic;

// Token: 0x020008B4 RID: 2228
public sealed class GClass574 : GClass563
{
	// Token: 0x06003FB8 RID: 16312 RVA: 0x0002D8B4 File Offset: 0x0002BAB4
	internal GClass574(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
	}

	// Token: 0x06003FB9 RID: 16313 RVA: 0x0019BB38 File Offset: 0x00199D38
	public override void Initialize()
	{
		GClass1595.smethod_4(new GClass1595.GDelegate114(this.method_4));
		GClass1328.smethod_39((GEnum249)1, new GDelegate134(this.method_1), GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)0, delegate(object object_0, EventArgs eventArgs_0)
		{
			this.method_2(-1);
			return true;
		}, GEnum192.Default, (GEnum193)0);
		this.gclass1405_1 = new GClass1405(true);
		this.gclass1345_0 = new GClass1345(new EventHandler(GClass574.GClass1207.instance.method_0), true, false);
		this.gclass1405_1.method_13<GClass1360>(this.gclass1345_0.list_0);
		GClass1367 gclass = new GClass1367(GClass1311.smethod_0(GEnum116.OptionsOffsetWizard_Instructions), 16f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 400f), new GStruct84(500f, 0f), 0.8f, true, GStruct88.White, false);
		gclass.genum270_0 = (GEnum270)2;
		gclass.genum275_0 = GEnum275.TopCentre;
		this.gclass1405_1.method_11(gclass);
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("options-offset-tick", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 0.8f, true, GStruct88.White, null);
		this.gclass1360_0.gstruct84_2 = new GStruct84(0.1f, 2f);
		this.gclass1405_1.method_11(this.gclass1360_0);
		this.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.OptionsOffsetWizard_UniversalOffset), 30f, new GStruct84(50f, 20f), 0.8f, true, GStruct88.White);
		this.gclass1405_1.method_11(this.gclass1367_0);
		this.gclass1367_0 = new GClass1367(GClass1486.gclass1493_14.ToString(), 30f, new GStruct84(50f + this.gclass1367_0.GetTextSize().X, 20f), 0.8f, true, GStruct88.YellowGreen);
		this.gclass1367_0.method_53(true);
		this.gclass1405_1.method_11(this.gclass1367_0);
		this.gclass1352_0 = new GClass1352(GClass1311.smethod_0(GEnum116.OptionsOffsetWizard_TickOther), new GStruct84(50f, 80f), 0.8f, false);
		this.gclass1405_1.method_13<GClass1360>(this.gclass1352_0.list_0);
		this.gclass1352_0.method_8(delegate(object object_0, bool bool_3)
		{
			this.bool_0 = true;
			this.bool_2 = false;
			this.bool_1 = true;
		});
		this.gclass1352_2 = new GClass1352(GClass1311.smethod_0(GEnum116.OptionsOffsetWizard_HalfTick), new GStruct84(50f, 60f), 0.8f, false);
		this.gclass1405_1.method_13<GClass1360>(this.gclass1352_2.list_0);
		this.gclass1352_2.method_8(new GDelegate127(this.method_3));
		this.gclass1352_1 = new GClass1352(GClass1311.smethod_0(GEnum116.OptionsOffsetWizard_DoubleTick), new GStruct84(150f, 60f), 0.8f, false);
		this.gclass1405_1.method_13<GClass1360>(this.gclass1352_1.list_0);
		this.gclass1352_1.method_8(delegate(object object_0, bool bool_3)
		{
			this.gclass1352_2.method_6(false);
			this.gclass1352_0.Hide();
			this.bool_0 = true;
			this.bool_2 = false;
			this.bool_1 = true;
		});
		this.gclass1352_0.Hide();
		this.list_0 = new List<GClass1360>();
		GClass1531 gclass1531_ = GClass1519.gclass1531_0;
		if (gclass1531_ != null && gclass1531_.IsDirectStream())
		{
			GClass1519.smethod_98(GClass1507.smethod_4(), false, false, true, false);
			GClass1519.smethod_97();
			GClass1519.Pause();
		}
		base.Initialize();
		this.method_0(false);
	}

	// Token: 0x06003FBA RID: 16314 RVA: 0x0019BE80 File Offset: 0x0019A080
	private void method_0(bool bool_3)
	{
		if (GClass1507.smethod_4() != this.gclass1051_0 || bool_3)
		{
			this.gclass1051_0 = GClass1507.smethod_4();
			this.int_2 = 0;
			this.double_0 = 0.0;
			this.int_4 = 0;
			this.int_0 = 0;
			this.int_3 = 0;
			this.bool_0 = true;
		}
	}

	// Token: 0x06003FBB RID: 16315 RVA: 0x0002D8BD File Offset: 0x0002BABD
	private bool method_1(object object_0, EventArgs eventArgs_0)
	{
		this.method_2(1);
		return true;
	}

	// Token: 0x06003FBC RID: 16316 RVA: 0x0002D8C7 File Offset: 0x0002BAC7
	private void method_2(int int_5)
	{
		GClass1493 gclass1493_ = GClass1486.gclass1493_14;
		gclass1493_.method_6(gclass1493_.method_5() + int_5);
		this.gclass1367_0.SetText(GClass1486.gclass1493_14.ToString());
		this.gclass1367_0.method_39(GStruct88.White, 200);
	}

	// Token: 0x06003FBD RID: 16317 RVA: 0x0002D905 File Offset: 0x0002BB05
	private void method_3(object object_0, bool bool_3)
	{
		if (bool_3)
		{
			this.gclass1352_0.Show();
			this.gclass1352_1.method_6(false);
		}
		else
		{
			this.gclass1352_0.Hide();
		}
		this.bool_0 = true;
		this.bool_2 = false;
		this.bool_1 = true;
	}

	// Token: 0x06003FBE RID: 16318 RVA: 0x0019BEE0 File Offset: 0x0019A0E0
	private bool method_4(object object_0, GEnum104 genum104_0, bool bool_3)
	{
		if (genum104_0 == GEnum104.Escape)
		{
			this.gclass1345_0.method_2();
			return true;
		}
		if (genum104_0 == GEnum104.Up)
		{
			if (GClass1595.bool_2)
			{
				this.method_2(5);
			}
			else
			{
				this.method_2(1);
			}
			return true;
		}
		if (genum104_0 != GEnum104.Down)
		{
			return false;
		}
		if (GClass1595.bool_2)
		{
			this.method_2(-5);
		}
		else
		{
			this.method_2(-1);
		}
		return true;
	}

	// Token: 0x06003FBF RID: 16319 RVA: 0x0019BF40 File Offset: 0x0019A140
	private void method_5()
	{
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1("options-offset-tick", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(560f, 240f), 0.8f, true, GStruct88.White, null);
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0));
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + this.int_0 - 300, GClass1187.int_2 + this.int_0, (GEnum264)0));
		gclass.list_0.Add(new GClass1413(GEnum201.Movement, new GStruct84(560f, 240f), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 560), 240f), GClass1187.int_2, GClass1187.int_2 + this.int_0, (GEnum264)0));
		gclass.gstruct84_2 = new GStruct84(0.3f, 1f);
		gclass.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(1f, 1f), new GStruct84(0.3f, 1f), GClass1187.int_2 + this.int_0 / 2, GClass1187.int_2 + this.int_0 / 2 + 100, (GEnum264)0));
		this.gclass1405_1.method_11(gclass);
		this.list_0.Add(gclass);
		if (!this.bool_2)
		{
			this.bool_2 = true;
			this.int_1 = (int)GClass1519.smethod_63();
		}
	}

	// Token: 0x06003FC0 RID: 16320 RVA: 0x0002D943 File Offset: 0x0002BB43
	protected override void Dispose(bool bool_3)
	{
		GClass1595.smethod_5(new GClass1595.GDelegate114(this.method_4));
		this.gclass1405_1.Dispose();
		base.Dispose(bool_3);
	}

	// Token: 0x06003FC1 RID: 16321 RVA: 0x0019C0CC File Offset: 0x0019A2CC
	public override void Update()
	{
		this.method_0(false);
		if (this.int_0 == 0)
		{
			this.int_0 = (int)((double)((float)(1120 - GClass1187.gclass1433_0.method_0()) / 120f) * GClass1519.smethod_75());
		}
		if (this.int_4 == 0)
		{
			this.int_4 = (int)((double)((float)(560 - GClass1187.gclass1433_0.method_0() / 2) / 120f) * GClass1519.smethod_75());
		}
		if (this.double_0 == 0.0)
		{
			this.double_0 = GClass1519.smethod_75() / 2.0;
		}
		double num = GClass1519.smethod_63();
		int num2 = (int)((num + (double)this.int_4) / this.double_0);
		if (num2 > this.int_3)
		{
			this.int_3 = num2;
			if (this.method_6(this.int_3))
			{
				this.method_5();
			}
		}
		int num3 = (int)(num / this.double_0);
		if (num3 < this.int_2)
		{
			this.method_0(true);
		}
		else if (num3 > this.int_2)
		{
			this.int_2 = num3;
			if (this.bool_2 && !this.bool_1)
			{
				if (this.method_6(this.int_2))
				{
					GClass1519.smethod_23("metronomelow", 100, (GEnum199)3, false);
					this.gclass1360_0.list_0.Add(new GClass1413(GStruct88.White, GStruct88.Black, GClass1187.int_2, GClass1187.int_2 + 80));
				}
			}
			else if (this.bool_2 && num > (double)(this.int_1 + this.int_4 / 2))
			{
				this.bool_1 = false;
			}
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			if (this.list_0[i].gstruct84_1.X <= (float)(GClass1187.gclass1433_0.method_0() - 560))
			{
				this.gclass1405_1.Remove(this.list_0[i]);
				this.list_0.RemoveAt(i);
			}
		}
		if (this.bool_0)
		{
			this.list_0.ForEach(new Action<GClass1360>(GClass574.GClass1207.instance.method_1));
			this.bool_0 = false;
		}
		base.Update();
	}

	// Token: 0x06003FC2 RID: 16322 RVA: 0x0019C2E0 File Offset: 0x0019A4E0
	private bool method_6(int int_5)
	{
		int num = 2;
		if (this.gclass1352_1.method_3())
		{
			num = 1;
		}
		else if (this.gclass1352_2.method_3())
		{
			num = 4;
		}
		int num2 = 0;
		if (this.gclass1352_2.method_3() && this.gclass1352_0.method_3())
		{
			num2 = 2;
		}
		return int_5 % num == num2;
	}

	// Token: 0x06003FC3 RID: 16323 RVA: 0x0002D968 File Offset: 0x0002BB68
	public override void Draw()
	{
		this.gclass1405_1.method_21();
		base.Draw();
	}

	// Token: 0x04002E92 RID: 11922
	private GClass1405 gclass1405_1;

	// Token: 0x04002E93 RID: 11923
	private GClass1367 gclass1367_0;

	// Token: 0x04002E94 RID: 11924
	private GClass1352 gclass1352_0;

	// Token: 0x04002E95 RID: 11925
	private GClass1360 gclass1360_0;

	// Token: 0x04002E96 RID: 11926
	private List<GClass1360> list_0;

	// Token: 0x04002E97 RID: 11927
	private int int_0;

	// Token: 0x04002E98 RID: 11928
	private GClass1051 gclass1051_0;

	// Token: 0x04002E99 RID: 11929
	private bool bool_0;

	// Token: 0x04002E9A RID: 11930
	private bool bool_1;

	// Token: 0x04002E9B RID: 11931
	private bool bool_2;

	// Token: 0x04002E9C RID: 11932
	private int int_1;

	// Token: 0x04002E9D RID: 11933
	private int int_2;

	// Token: 0x04002E9E RID: 11934
	private int int_3;

	// Token: 0x04002E9F RID: 11935
	private GClass1352 gclass1352_1;

	// Token: 0x04002EA0 RID: 11936
	private GClass1352 gclass1352_2;

	// Token: 0x04002EA1 RID: 11937
	private int int_4;

	// Token: 0x04002EA2 RID: 11938
	private double double_0;

	// Token: 0x04002EA3 RID: 11939
	private GClass1345 gclass1345_0;

	// Token: 0x020008B5 RID: 2229
	[Serializable]
	public sealed class GClass1207
	{
		// Token: 0x06003FC7 RID: 16327 RVA: 0x0002D9CB File Offset: 0x0002BBCB
		internal void method_0(object sender, EventArgs e)
		{
			GClass1187.SetMode(GClass1187.smethod_72(), false);
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x0002D9D8 File Offset: 0x0002BBD8
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(300, (GEnum264)0, 0);
			gclass1360_0.bool_0 = false;
		}

		// Token: 0x04002EA4 RID: 11940
		public static readonly GClass574.GClass1207 instance = new GClass574.GClass1207();

		// Token: 0x04002EA5 RID: 11941
		public static EventHandler eventHandler;

		// Token: 0x04002EA6 RID: 11942
		public static Action<GClass1360> action;
	}
}
