using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000658 RID: 1624
public sealed class GClass573 : GClass563
{
	// Token: 0x0600317A RID: 12666 RVA: 0x00025467 File Offset: 0x00023667
	public GClass573(GClass1187 gclass1187_0) : base(gclass1187_0)
	{
	}

	// Token: 0x0600317B RID: 12667 RVA: 0x00140E34 File Offset: 0x0013F034
	public override void Initialize()
	{
		this.gclass1367_0 = new GClass1367("Please click to start the benchmark.\nWhile running do not move your mouse or switch windows.", 20f, new GStruct84(0f, 0f), new GStruct84(600f, 0f), 1f, true, GStruct88.White, true)
		{
			genum270_0 = (GEnum270)3,
			genum275_0 = GEnum275.Centre,
			genum196_0 = (GEnum196)10
		};
		this.gclass1405_1.method_11(this.gclass1367_0);
		base.Initialize();
		GClass1595.smethod_0(new GClass1595.GDelegate113(this.method_2));
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.method_1), GEnum192.Default, (GEnum193)0);
		this.gclass1378_0 = new GClass1378(this.gclass1405_1, GEnum198.Bottom, 34f);
	}

	// Token: 0x0600317C RID: 12668 RVA: 0x00025493 File Offset: 0x00023693
	private void Start()
	{
		if (!this.bool_0)
		{
			this.bool_0 = true;
			this.double_0 = (double)GClass1187.int_2;
			this.method_0();
		}
	}

	// Token: 0x0600317D RID: 12669 RVA: 0x000254B6 File Offset: 0x000236B6
	protected override void Dispose(bool bool_2)
	{
		this.gclass1405_1.Dispose();
		this.gclass1405_2.Dispose();
		this.gclass1378_0.Dispose();
		GClass1595.smethod_1(new GClass1595.GDelegate113(this.method_2));
		base.Dispose(bool_2);
	}

	// Token: 0x0600317E RID: 12670 RVA: 0x000254F1 File Offset: 0x000236F1
	public override void Draw()
	{
		base.Draw();
		this.gclass1405_2.method_21();
		this.gclass1405_1.method_21();
	}

	// Token: 0x0600317F RID: 12671 RVA: 0x00140EEC File Offset: 0x0013F0EC
	public override void Update()
	{
		base.Update();
		this.gclass1378_0.SetProgress((float)(this.double_0 / 6000.0));
		if (!this.bool_0)
		{
			return;
		}
		this.double_0 += GClass1187.double_8;
		if (this.double_0 > 6000.0)
		{
			this.method_0();
			return;
		}
		if (this.double_0 > 5000.0)
		{
			if (!this.bool_1)
			{
				this.gclass1405_2.list_2.ForEach(new Action<GClass1357>(GClass573.GClass926.instance.method_0));
				this.bool_1 = true;
			}
			GC.Collect();
		}
		if (this.dictionary_0.ContainsKey(this.genum145_0))
		{
			Dictionary<GClass573.GEnum145, int> dictionary = this.dictionary_0;
			GClass573.GEnum145 key = this.genum145_0;
			int num = dictionary[key];
			dictionary[key] = num + 1;
		}
		if (this.bool_1)
		{
			return;
		}
		switch (this.genum145_0)
		{
		case GClass573.GEnum145.TextRendering:
			if (this.gclass1405_2.list_2.Count == 0)
			{
				for (int i = 0; i < 4; i++)
				{
					this.gclass1405_2.method_11(new GClass1367("Testing text rendering", 20f, new GStruct84((float)GClass1545.smethod_1(0, GClass1187.gclass1433_0.int_0), (float)GClass1545.smethod_1(0, GClass1187.gclass1433_0.int_1)), new GStruct84(400f, 0f), 1f, true, GStruct88.White, true)
					{
						genum270_0 = (GEnum270)2,
						genum275_0 = GEnum275.Centre
					});
				}
			}
			for (int j = 0; j < 4; j++)
			{
				((GClass1367)this.gclass1405_2.list_2[j]).SetText(GClass1545.smethod_2().ToString());
			}
			return;
		case GClass573.GEnum145.FillRate:
			if (this.gclass1405_2.list_2.Count == 0)
			{
				for (int k = 0; k < 10; k++)
				{
					GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0f, true, new GStruct88((byte)GClass1545.smethod_1(0, 255), (byte)GClass1545.smethod_1(0, 255), (byte)GClass1545.smethod_1(0, 255), byte.MaxValue), null)
					{
						bool_7 = true,
						gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1)
					};
					gclass.method_14(GClass1545.smethod_1(10000, 30000));
					this.gclass1405_2.method_11(gclass);
				}
				return;
			}
			break;
		case GClass573.GEnum145.TexturedFillRate:
			if (this.gclass1405_2.list_2.Count == 0)
			{
				for (int l = 0; l < 10; l++)
				{
					GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("menu-background", (GEnum199)1, null), (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0f, true, GStruct88.White, null);
					if ((float)(GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.int_1) > 1.6f)
					{
						gclass2.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2() / 640f, (float)GClass1187.gclass1433_0.int_1 / GClass1187.gclass1433_0.method_2() / 480f);
					}
					gclass2.bool_7 = true;
					gclass2.method_14(20000);
					this.gclass1405_2.method_11(gclass2);
				}
			}
			break;
		case GClass573.GEnum145.TextureLoading:
		{
			GClass1422.smethod_8(false);
			GClass1360 gclass3 = new GClass1360(GClass1422.smethod_1("sliderb" + GClass1545.smethod_1(0, 10).ToString(), (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)GClass1545.smethod_1(0, GClass1187.gclass1433_0.int_0), (float)GClass1545.smethod_1(0, GClass1187.gclass1433_0.int_1)), 0f, false, GStruct88.White, null)
			{
				bool_7 = true
			};
			gclass3.method_16(500);
			this.gclass1405_2.method_11(gclass3);
			this.gclass1405_2.list_2.ForEach(new Action<GClass1357>(GClass573.GClass926.instance.method_1));
			return;
		}
		case GClass573.GEnum145.Threading:
			if (this.gclass1405_2.list_2.Count == 0)
			{
				GClass1360 gclass4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0f, true, GStruct88.Orange, null)
				{
					bool_7 = true,
					gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1)
				};
				gclass4.method_14(5000);
				this.gclass1405_2.method_11(gclass4);
				for (int m = 0; m < 2; m++)
				{
					GClass1187.smethod_3(new GDelegate130(this.method_3));
				}
				return;
			}
			break;
		case GClass573.GEnum145.CPUPerformance:
		case GClass573.GEnum145.GarbageCollection:
		{
			GStruct88 gstruct88_ = GStruct88.MediumPurple;
			if (this.genum145_0 == GClass573.GEnum145.CPUPerformance)
			{
				this.gclass1405_2.method_14(true);
				gstruct88_ = GStruct88.GreenYellow;
			}
			else
			{
				this.gclass1405_2.list_2.Clear();
			}
			for (int n = 0; n < 1000; n++)
			{
				this.gclass1405_2.method_11(new GClass1360(GClass1187.gclass1380_0, (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)GClass1545.smethod_1(0, GClass1187.gclass1433_0.int_0), (float)GClass1545.smethod_1(0, GClass1187.gclass1433_0.int_1)), 0f, true, gstruct88_, null)
				{
					float_3 = 1f,
					bool_7 = true
				});
			}
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x06003180 RID: 12672 RVA: 0x00141438 File Offset: 0x0013F638
	private void method_0()
	{
		this.gclass1405_2.method_14(true);
		this.genum145_0++;
		this.double_0 = 0.0;
		this.bool_1 = false;
		GClass573.GEnum145 genum = this.genum145_0;
		if (genum == GClass573.GEnum145.Start)
		{
			this.gclass1367_0.SetText("Preparing...");
			return;
		}
		if (genum != GClass573.GEnum145.Finished)
		{
			this.gclass1367_0.SetText(string.Format("Running stage {0} of {1}\n{2}", this.genum145_0 - GClass573.GEnum145.Start, 8, this.genum145_0));
			this.dictionary_0[this.genum145_0] = 0;
			return;
		}
		this.gclass1367_0.genum270_0 = (GEnum270)3;
		this.gclass1367_0.SetText("Complete!\n");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = this.dictionary_0[GClass573.GEnum145.IdleFramerate];
		foreach (KeyValuePair<GClass573.GEnum145, int> keyValuePair in this.dictionary_0)
		{
			if (keyValuePair.Key == GClass573.GEnum145.IdleFramerate)
			{
				GClass1367 gclass = this.gclass1367_0;
				gclass.SetText(gclass.GetText() + string.Format("\nIdle framerate: {0}fps\n\nIndividual tests:", keyValuePair.Value / 6));
				num2 += keyValuePair.Value;
			}
			else
			{
				int num5 = (int)Math.Min(100f, (float)keyValuePair.Value / (float)num4 * 100f);
				num3++;
				int num6 = keyValuePair.Value / 6;
				if (num6 > 120)
				{
					num5 = (int)Math.Min(100f, (float)num5 + (float)(num6 - 120) / 2f);
				}
				num += num5;
				num2 += keyValuePair.Value;
				GClass1367 gclass2 = this.gclass1367_0;
				gclass2.SetText(gclass2.GetText() + string.Format("\n{0}: {1} ({2}fps)", keyValuePair.Key, num5, num6));
			}
		}
		GClass1367 gclass3 = this.gclass1367_0;
		gclass3.SetText(gclass3.GetText() + "\n\nOverall Smoothness: " + (num / num3).ToString());
		GClass1367 gclass4 = this.gclass1367_0;
		gclass4.SetText(gclass4.GetText() + "\nRaw Score: " + num2.ToString());
		this.bool_0 = false;
		this.genum145_0 = GClass573.GEnum145.Idle;
	}

	// Token: 0x06003181 RID: 12673 RVA: 0x00025511 File Offset: 0x00023711
	private bool method_1(object object_0, EventArgs eventArgs_0)
	{
		if (!this.bool_0)
		{
			this.Start();
			return true;
		}
		return false;
	}

	// Token: 0x06003182 RID: 12674 RVA: 0x00025524 File Offset: 0x00023724
	private bool method_2(object object_0, GEnum104 genum104_0)
	{
		if (genum104_0 == GEnum104.Escape)
		{
			GClass1187.SetMode(GEnum113.Menu, false);
			return true;
		}
		return false;
	}

	// Token: 0x06003183 RID: 12675 RVA: 0x00025535 File Offset: 0x00023735
	private void method_3()
	{
		while (this.double_0 < 5000.0)
		{
			Thread.SpinWait(1);
		}
	}

	// Token: 0x0400246B RID: 9323
	private GClass1405 gclass1405_1 = new GClass1405(true);

	// Token: 0x0400246C RID: 9324
	private GClass1405 gclass1405_2 = new GClass1405(true);

	// Token: 0x0400246D RID: 9325
	private bool bool_0;

	// Token: 0x0400246E RID: 9326
	private GClass573.GEnum145 genum145_0;

	// Token: 0x0400246F RID: 9327
	private Dictionary<GClass573.GEnum145, int> dictionary_0 = new Dictionary<GClass573.GEnum145, int>();

	// Token: 0x04002470 RID: 9328
	private double double_0;

	// Token: 0x04002471 RID: 9329
	private GClass1367 gclass1367_0;

	// Token: 0x04002472 RID: 9330
	private bool bool_1;

	// Token: 0x04002473 RID: 9331
	private GClass1378 gclass1378_0;

	// Token: 0x02000659 RID: 1625
	[Serializable]
	public sealed class GClass926
	{
		// Token: 0x06003184 RID: 12676 RVA: 0x00025551 File Offset: 0x00023751
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15(300, (GEnum264)0, 0);
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x001416A0 File Offset: 0x0013F8A0
		internal void method_1(GClass1357 gclass1357_0)
		{
			((GClass1360)gclass1357_0).SetTexture(GClass1422.smethod_1("sliderb" + GClass1545.smethod_1(0, 10).ToString(), (GEnum199)1, null));
		}

		// Token: 0x04002474 RID: 9332
		public static readonly GClass573.GClass926 instance = new GClass573.GClass926();

		// Token: 0x04002475 RID: 9333
		public static Action<GClass1357> action;

		// Token: 0x04002476 RID: 9334
		public static Action<GClass1357> action2;
	}

	// Token: 0x0200065A RID: 1626
	public enum GEnum145
	{
		// Token: 0x04002478 RID: 9336
		Idle,
		// Token: 0x04002479 RID: 9337
		Start,
		// Token: 0x0400247A RID: 9338
		IdleFramerate,
		// Token: 0x0400247B RID: 9339
		TextRendering,
		// Token: 0x0400247C RID: 9340
		FillRate,
		// Token: 0x0400247D RID: 9341
		TexturedFillRate,
		// Token: 0x0400247E RID: 9342
		TextureLoading,
		// Token: 0x0400247F RID: 9343
		Threading,
		// Token: 0x04002480 RID: 9344
		CPUPerformance,
		// Token: 0x04002481 RID: 9345
		GarbageCollection,
		// Token: 0x04002482 RID: 9346
		Finished
	}
}
