using System;

// Token: 0x0200055D RID: 1373
public sealed class GClass586 : GClass585
{
	// Token: 0x06002A29 RID: 10793 RVA: 0x000FBB88 File Offset: 0x000F9D88
	public override void Initialize()
	{
		this.float_2 = new float[this.int_0];
		base.Initialize();
		new GClass1385();
		this.gclass1380_0 = GClass1422.smethod_1("menu-snow", (GEnum199)2, null);
		if (this.gclass1380_0 == null)
		{
			switch (GClass567.smethod_0())
			{
			case GEnum149.Taiko:
				this.gclass1380_0 = GClass1422.smethod_1("mode-taiko-small", (GEnum199)1, null);
				break;
			case GEnum149.CatchTheBeat:
				this.gclass1380_0 = GClass1422.smethod_1("mode-fruits-small", (GEnum199)1, null);
				break;
			case GEnum149.OsuMania:
				this.gclass1380_0 = GClass1422.smethod_1("mode-mania-small", (GEnum199)1, null);
				break;
			default:
				this.gclass1380_0 = GClass1422.smethod_1("mode-osu-small", (GEnum199)1, null);
				break;
			}
		}
		this.gclass1360_0 = new GClass1360(this.gclass1380_0, GEnum275.Centre, GStruct84.Zero, 1f, true, GStruct88.White);
		this.gclass1360_0.genum275_0 = GEnum275.Centre;
		this.gclass1360_0.bool_7 = true;
		this.gclass1360_0.bool_0 = true;
	}

	// Token: 0x06002A2A RID: 10794 RVA: 0x0002064D File Offset: 0x0001E84D
	protected override void Dispose(bool bool_1)
	{
		this.gclass1405_0.Dispose();
		base.Dispose(bool_1);
	}

	// Token: 0x06002A2B RID: 10795 RVA: 0x00020661 File Offset: 0x0001E861
	public override void Draw()
	{
		this.gclass1405_0.method_21();
		base.Draw();
	}

	// Token: 0x06002A2C RID: 10796 RVA: 0x000FBC7C File Offset: 0x000F9E7C
	public override void Update()
	{
		if (GClass1187.bool_4)
		{
			if (this.gclass1405_0.list_2.Count > 0)
			{
				GClass586.GClass751 gclass = new GClass586.GClass751();
				gclass.gclass586_0 = this;
				gclass.gstruct84_0 = GClass1328.gstruct84_0 / GClass1187.gclass1433_0.method_2();
				if (this.gstruct84_0 != GStruct84.Zero && this.gstruct84_0 != gclass.gstruct84_0)
				{
					this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(gclass.method_0));
				}
				this.gstruct84_0 = gclass.gstruct84_0;
				for (int i = 0; i < this.int_0; i++)
				{
					if (this.float_2[i] > 0f && this.float_2[i] < (float)GClass1187.gclass1433_0.method_1())
					{
						this.float_2[i] += 0.05f;
					}
				}
			}
			if (GClass1486.gclass1491_127.method_0())
			{
				int num = 0;
				try
				{
					num = Class160.smethod_9(GClass1519.gclass1531_0.method_0());
				}
				catch
				{
				}
				int num2 = GClass1625.smethod_7(num);
				int num3 = GClass1625.smethod_6(num);
				float num4 = GClass1519.smethod_62() ? 0.5f : (Math.Min(0.5f, Math.Max(0.1f, (float)(num2 + num3 - 30000) / 35536f)) * 0.4f);
				if (GClass1545.smethod_2() > (double)(1f - num4))
				{
					GClass1360 gclass2 = this.gclass1360_0.Clone();
					gclass2.gstruct84_1 = new GStruct84(GClass1545.smethod_5((float)GClass1187.gclass1433_0.method_0()), -50f);
					gclass2.float_3 = GClass1545.smethod_5(0.7f);
					gclass2.float_2 = GClass1545.smethod_6(0.1f, 0.6f);
					gclass2.int_0 = GClass1545.smethod_1(-500, 500);
					gclass2.object_0 = GClass1545.smethod_1(-2, 2);
					this.gclass1405_0.method_11(gclass2);
				}
			}
		}
		this.gclass1405_0.list_2.ForEach(delegate(GClass1357 gclass1357_0)
		{
			GClass1360 gclass3 = gclass1357_0 as GClass1360;
			if (gclass1357_0.bool_0)
			{
				bool flag = gclass1357_0.gstruct84_1.X >= 0f && gclass1357_0.gstruct84_1.X < (float)GClass1187.gclass1433_0.method_0();
				int num5 = (int)Math.Min((float)(this.int_0 - 1), Math.Max(0f, gclass1357_0.gstruct84_1.X / 1f));
				float num6 = flag ? this.float_2[num5] : 0f;
				float num7 = gclass1357_0.gstruct84_1.Y + gclass1357_0.float_2 * ((float)gclass3.int_2 / 1.6f / 2f);
				if (num7 >= (float)GClass1187.gclass1433_0.method_1() || (num6 > 0f && num6 <= num7))
				{
					gclass1357_0.object_0 = 0;
					gclass1357_0.int_0 = 0;
					gclass1357_0.bool_0 = false;
					gclass1357_0.method_15(60000, (GEnum264)0, 0);
					if (!flag)
					{
						return;
					}
					this.float_2[num5] = gclass1357_0.gstruct84_1.Y + gclass1357_0.float_2 * ((float)gclass3.int_2 / 1.6f / 4f);
				}
				if (gclass1357_0.int_0 != 0 || (int)gclass1357_0.object_0 != 0)
				{
					gclass1357_0.int_0 += (int)gclass1357_0.object_0;
					gclass1357_0.gstruct84_1.X = gclass1357_0.gstruct84_1.X + (float)gclass1357_0.int_0 / 5000f * (float)GClass1187.double_0;
					gclass1357_0.gstruct84_1.Y = gclass1357_0.gstruct84_1.Y + (float)GClass1187.double_0;
					gclass1357_0.float_1 += (float)gclass1357_0.int_0 / 10000f * (float)GClass1187.double_0 * 0.4f;
				}
			}
		});
		base.Update();
	}

	// Token: 0x04001EDB RID: 7899
	private GClass1405 gclass1405_0 = new GClass1405(true)
	{
		bool_6 = false
	};

	// Token: 0x04001EDC RID: 7900
	private GClass1380 gclass1380_0;

	// Token: 0x04001EDD RID: 7901
	private GClass1360 gclass1360_0;

	// Token: 0x04001EDE RID: 7902
	private int int_0 = GClass1187.gclass1433_0.method_0() + 1;

	// Token: 0x04001EDF RID: 7903
	private float[] float_2;

	// Token: 0x04001EE0 RID: 7904
	private GStruct84 gstruct84_0;

	// Token: 0x04001EE1 RID: 7905
	private float float_3;

	// Token: 0x0200055E RID: 1374
	public sealed class GClass751
	{
		// Token: 0x06002A2F RID: 10799 RVA: 0x000206A2 File Offset: 0x0001E8A2
		internal void method_0(GClass1357 gclass1357_0)
		{
			if (gclass1357_0.bool_0)
			{
				gclass1357_0.int_0 += (int)((this.gstruct84_0.X - this.gclass586_0.gstruct84_0.X) * 10f);
			}
		}

		// Token: 0x04001EE2 RID: 7906
		public GStruct84 gstruct84_0;

		// Token: 0x04001EE3 RID: 7907
		public GClass586 gclass586_0;
	}
}
