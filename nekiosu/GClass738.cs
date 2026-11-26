using System;
using System.Collections.Generic;

// Token: 0x020008A4 RID: 2212
public sealed class GClass738 : GClass733
{
	// Token: 0x06003F49 RID: 16201 RVA: 0x0019A06C File Offset: 0x0019826C
	internal GClass738(GClass1472 gclass1472_1) : base(true)
	{
		this.method_2();
		this.gclass1472_0 = gclass1472_1;
		gclass1472_1.method_0(new GDelegate130(this.method_7));
		GClass1486.gclass1491_73.SubscribeChanged(new EventHandler(this.method_8));
		this.method_3();
	}

	// Token: 0x06003F4A RID: 16202 RVA: 0x0002D16F File Offset: 0x0002B36F
	private bool method_0()
	{
		return this.bool_1;
	}

	// Token: 0x06003F4B RID: 16203 RVA: 0x0019A15C File Offset: 0x0019835C
	private void method_1(bool bool_3)
	{
		if (bool_3 != this.bool_1)
		{
			this.bool_1 = bool_3;
			if (this.bool_1)
			{
				this.gclass1360_1.method_23(0.8f, 10000, (GEnum264)0);
				this.gclass1360_0.method_15(400, (GEnum264)0, 4000);
				this.gclass1367_0.method_15(400, (GEnum264)0, 4000);
				this.gclass1367_1.method_15(400, (GEnum264)0, 4000);
				return;
			}
			this.gclass1360_1.FadeIn(200, (GEnum264)0, 0);
			this.gclass1360_0.FadeIn(1000, (GEnum264)0, 0);
			this.gclass1367_0.FadeIn(1000, (GEnum264)0, 0);
			this.gclass1367_1.FadeIn(1000, (GEnum264)0, 0);
		}
	}

	// Token: 0x06003F4C RID: 16204 RVA: 0x0019A228 File Offset: 0x00198428
	internal void method_2()
	{
		GClass1405 gclass = this.gclass1405_1;
		GClass1368 gclass2 = new GClass1368(string.Empty, "fps", 1f, (GEnum196)14, GEnum275.Centre, (GEnum263)0, new GStruct84(35f, 25f), 1f, true, GStruct88.White, true, (GEnum199)1)
		{
			bool_24 = true,
			nullable_2 = new bool?(true)
		};
		GClass1367 gclass1357_ = gclass2;
		this.gclass1367_0 = gclass2;
		gclass.method_11(gclass1357_);
		GClass1405 gclass3 = this.gclass1405_1;
		GClass1368 gclass4 = new GClass1368(string.Empty, "fpss", 1f, (GEnum196)14, GEnum275.TopLeft, (GEnum263)0, new GStruct84(29f, 25f), 1f, true, GStruct88.White, true, (GEnum199)1)
		{
			bool_24 = true,
			nullable_2 = new bool?(true)
		};
		gclass1357_ = gclass4;
		this.gclass1367_1 = gclass4;
		gclass3.method_11(gclass1357_);
		this.gclass1405_1.method_11(this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("fps-box", (GEnum199)1, null), (GEnum196)14, GEnum275.Centre, (GEnum263)0, new GStruct84(23f, 25f), 0.8f, true, GStruct88.Black, null));
		GClass1405 gclass5 = this.gclass1405_1;
		GClass1368 gclass6 = new GClass1368(string.Empty, "fps", 1f, (GEnum196)14, GEnum275.Centre, (GEnum263)0, new GStruct84(23f, 10f), 1f, true, GStruct88.White, true, (GEnum199)1)
		{
			bool_24 = true,
			nullable_2 = new bool?(true)
		};
		gclass1357_ = gclass6;
		this.gclass1367_2 = gclass6;
		gclass5.method_11(gclass1357_);
		this.gclass1405_1.method_11(this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("fps-box", (GEnum199)1, null), (GEnum196)14, GEnum275.Centre, (GEnum263)0, new GStruct84(23f, 10f), 0.8f, true, GStruct88.Black, null));
		for (int i = 0; i < 10; i++)
		{
			this.list_0.Add(new GClass1360(GClass1422.smethod_1("fps-dropped", (GEnum199)1, null), (GEnum196)14, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(49 + i * 7), 6f), 0.8f, true, GStruct88.TransparentWhite, null)
			{
				gstruct88_0 = ((i == 0) ? this.gstruct88_2 : ((i < 3) ? this.gstruct88_1 : this.gstruct88_0))
			});
		}
		this.gclass1405_1.method_13<GClass1360>(this.list_0);
		this.method_3();
	}

	// Token: 0x06003F4D RID: 16205 RVA: 0x0002D177 File Offset: 0x0002B377
	private void method_3()
	{
		this.gclass1367_0.SetText("0");
		this.double_1 = 0.0;
	}

	// Token: 0x06003F4E RID: 16206 RVA: 0x0002D198 File Offset: 0x0002B398
	internal override void Draw()
	{
		if (GClass1486.gclass1491_73)
		{
			this.gclass1405_1.method_21();
			base.Draw();
		}
	}

	// Token: 0x06003F4F RID: 16207 RVA: 0x0019A464 File Offset: 0x00198664
	internal override void Update()
	{
		if (GClass1486.gclass1491_73 && (GClass1328.bool_13 || this.gclass1472_0.double_0 != 0.0))
		{
			base.Update();
			double num = Math.Pow(0.05, GClass1187.double_8 / 1000.0);
			double num2 = GClass1187.smethod_19();
			char c = '\\';
			if (num2 > 1000.0)
			{
				num2 = (double)GClass1187.int_6;
				c = '+';
			}
			if (Math.Abs(this.gclass1472_0.double_0 - this.double_1) > 0.5)
			{
				this.double_1 = this.double_1 * num + Math.Min(num2, this.gclass1472_0.double_0) * (1.0 - num);
				this.gclass1367_0.SetText(string.Format("{0:#,#}\\", (int)Math.Round(this.double_1)));
				this.gclass1367_1.SetText("/" + num2.ToString() + c.ToString());
			}
			this.method_1(Math.Abs(this.double_1 - num2) < 0.5);
			if (this.gclass1472_0.double_1 >= 10.0)
			{
				this.gclass1367_2.SetText(this.gclass1472_0.double_1.ToString("0") + "=");
			}
			else if (this.gclass1472_0.double_1 >= 1.0)
			{
				this.gclass1367_2.SetText(this.gclass1472_0.double_1.ToString("0.0") + "=");
			}
			else
			{
				this.gclass1367_2.SetText(this.gclass1472_0.double_1.ToString("0.00") + "=");
			}
			if (this.method_0())
			{
				this.gclass1360_0.gstruct88_0 = this.gstruct88_3;
			}
			else if (this.double_1 > num2 - 10.0 && this.double_1 > num2 * 0.949999988079071)
			{
				this.gclass1360_0.gstruct88_0 = this.gstruct88_2;
			}
			else
			{
				this.gclass1360_0.gstruct88_0 = this.gstruct88_1;
			}
			if (this.gclass1472_0.double_1 < 8.0)
			{
				this.gclass1360_1.gstruct88_0 = this.gstruct88_3;
			}
			else if (this.gclass1472_0.double_1 < 16.0)
			{
				this.gclass1360_1.gstruct88_0 = this.gstruct88_2;
			}
			else
			{
				this.gclass1360_1.gstruct88_0 = this.gstruct88_1;
			}
			this.method_4();
		}
	}

	// Token: 0x06003F50 RID: 16208 RVA: 0x0019A714 File Offset: 0x00198914
	private void method_4()
	{
		double num = this.double_0;
		if (this.bool_2)
		{
			num = Math.Min(10.0, Math.Ceiling(num + 1.0));
			this.bool_2 = false;
		}
		else
		{
			num = Math.Max(0.0, num - GClass1187.double_8 / 800.0);
		}
		int num2 = (int)Math.Ceiling(this.double_0);
		int num3 = (int)Math.Ceiling(num);
		if (num3 < num2)
		{
			for (int i = num3; i < 10; i++)
			{
				this.list_0[num3].method_15(200, (GEnum264)0, (int)((double)num3 * 320.0));
			}
		}
		else if (num3 > num2)
		{
			this.list_0[num3 - 1].FadeIn(40, (GEnum264)0, 0);
		}
		this.double_0 = num;
	}

	// Token: 0x06003F51 RID: 16209 RVA: 0x0019A7E8 File Offset: 0x001989E8
	internal void method_5(object object_0, int int_0)
	{
		GClass738.GClass1201 gclass = new GClass738.GClass1201();
		if (int_0 == 0)
		{
			this.dictionary_0.Remove(object_0);
		}
		else
		{
			this.dictionary_0[object_0] = (float)int_0;
		}
		gclass.int_0 = 0;
		foreach (float num in this.dictionary_0.Values)
		{
			int num2 = (int)num;
			if (num2 > gclass.int_0)
			{
				gclass.int_0 = num2;
			}
		}
		this.gclass1405_1.list_2.ForEach(new Action<GClass1357>(gclass.method_0));
	}

	// Token: 0x06003F52 RID: 16210 RVA: 0x0019A894 File Offset: 0x00198A94
	internal void method_6(object object_0, int int_0)
	{
		GClass738.GClass1202 gclass = new GClass738.GClass1202();
		if (int_0 == 0)
		{
			this.dictionary_1.Remove(object_0);
		}
		else
		{
			this.dictionary_1[object_0] = (float)int_0;
		}
		gclass.int_0 = 0;
		foreach (float num in this.dictionary_1.Values)
		{
			int num2 = (int)num;
			if (num2 > gclass.int_0)
			{
				gclass.int_0 = num2;
			}
		}
		this.gclass1405_1.list_2.ForEach(new Action<GClass1357>(gclass.method_0));
	}

	// Token: 0x06003F53 RID: 16211 RVA: 0x0002D1B8 File Offset: 0x0002B3B8
	private void method_7()
	{
		this.bool_2 = true;
	}

	// Token: 0x06003F54 RID: 16212 RVA: 0x0002D1C1 File Offset: 0x0002B3C1
	private void method_8(object sender, EventArgs e)
	{
		this.method_3();
	}

	// Token: 0x04002E48 RID: 11848
	private GClass1367 gclass1367_0;

	// Token: 0x04002E49 RID: 11849
	private GClass1367 gclass1367_1;

	// Token: 0x04002E4A RID: 11850
	private GClass1367 gclass1367_2;

	// Token: 0x04002E4B RID: 11851
	private GStruct88 gstruct88_0 = new GStruct88(byte.MaxValue, 36, 0);

	// Token: 0x04002E4C RID: 11852
	private GStruct88 gstruct88_1 = new GStruct88(byte.MaxValue, 149, 24);

	// Token: 0x04002E4D RID: 11853
	private GStruct88 gstruct88_2 = new GStruct88(byte.MaxValue, 204, 34);

	// Token: 0x04002E4E RID: 11854
	private GStruct88 gstruct88_3 = new GStruct88(172, 220, 25);

	// Token: 0x04002E4F RID: 11855
	private List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04002E50 RID: 11856
	private double double_0;

	// Token: 0x04002E51 RID: 11857
	private bool bool_1;

	// Token: 0x04002E52 RID: 11858
	private Dictionary<object, float> dictionary_0 = new Dictionary<object, float>();

	// Token: 0x04002E53 RID: 11859
	private Dictionary<object, float> dictionary_1 = new Dictionary<object, float>();

	// Token: 0x04002E54 RID: 11860
	private GClass1405 gclass1405_1 = new GClass1405(true)
	{
		bool_15 = true
	};

	// Token: 0x04002E55 RID: 11861
	private double double_1;

	// Token: 0x04002E56 RID: 11862
	private GClass1360 gclass1360_0;

	// Token: 0x04002E57 RID: 11863
	private GClass1360 gclass1360_1;

	// Token: 0x04002E58 RID: 11864
	private GClass1380 gclass1380_0 = GClass1422.smethod_1("fps-drop", (GEnum199)1, null);

	// Token: 0x04002E59 RID: 11865
	private GClass1472 gclass1472_0;

	// Token: 0x04002E5A RID: 11866
	private bool bool_2;

	// Token: 0x020008A5 RID: 2213
	public sealed class GClass1201
	{
		// Token: 0x06003F55 RID: 16213 RVA: 0x0002D1C9 File Offset: 0x0002B3C9
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_20(gclass1357_0.gstruct84_0.Y + (float)this.int_0, 300, (GEnum264)1);
		}

		// Token: 0x04002E5B RID: 11867
		public int int_0;
	}

	// Token: 0x020008A6 RID: 2214
	public sealed class GClass1202
	{
		// Token: 0x06003F57 RID: 16215 RVA: 0x0002D1EA File Offset: 0x0002B3EA
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_19(gclass1357_0.gstruct84_0.X + (float)this.int_0, 300, (GEnum264)1);
		}

		// Token: 0x04002E5C RID: 11868
		public int int_0;
	}
}
