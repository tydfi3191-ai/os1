using System;
using System.Collections.Generic;

// Token: 0x02000AFC RID: 2812
public sealed class GClass740 : GClass733
{
	// Token: 0x06004E30 RID: 20016 RVA: 0x001F6A5C File Offset: 0x001F4C5C
	internal GClass740(GClass1472 gclass1472_1) : base(true)
	{
		this.method_2();
		GClass1187.smethod_59(new GDelegate130(this.method_2));
		this.gclass1472_0 = gclass1472_1;
	}

	// Token: 0x06004E31 RID: 20017 RVA: 0x00036854 File Offset: 0x00034A54
	private int method_0()
	{
		return this.int_0 / 800;
	}

	// Token: 0x06004E32 RID: 20018 RVA: 0x00036862 File Offset: 0x00034A62
	private int method_1()
	{
		return this.int_0 % 800;
	}

	// Token: 0x06004E33 RID: 20019 RVA: 0x001F6ACC File Offset: 0x001F4CCC
	internal void method_2()
	{
		this.gclass1405_0.method_14(true);
		this.list_0.Clear();
		this.gclass1405_0.method_11(new GClass1367("0ms", 18f / GClass1187.gclass1433_0.method_2(), new GStruct84(0f, 100f / GClass1187.gclass1433_0.method_2()), 1f, true, GStruct88.White)
		{
			bool_15 = false,
			genum196_0 = (GEnum196)6,
			genum275_0 = GEnum275.BottomLeft
		});
		GClass1367 gclass = new GClass1367(20f.ToString() + "ms", 18f / GClass1187.gclass1433_0.method_2(), new GStruct84(0f, 0f), 1f, true, GStruct88.White)
		{
			bool_15 = false,
			genum196_0 = (GEnum196)6,
			genum275_0 = GEnum275.TopLeft
		};
		this.gclass1405_0.method_11(gclass);
		gclass.GetTextSize();
		float num = gclass.gstruct84_4.X;
		foreach (object obj in Enum.GetValues(typeof(GEnum205)))
		{
			GEnum205 genum = (GEnum205)obj;
			if (genum < GEnum205.Empty)
			{
				gclass = new GClass1367(genum.ToString(), 27f / GClass1187.gclass1433_0.method_2(), new GStruct84(num / GClass1187.gclass1433_0.method_2(), 0f), 1f, true, this.method_4(genum))
				{
					float_3 = 0f,
					bool_15 = false,
					genum196_0 = (GEnum196)6,
					genum275_0 = GEnum275.TopLeft
				};
				this.list_0.Add(gclass);
				gclass.GetTextSize();
				num += gclass.gstruct84_4.X;
			}
		}
		this.gclass1405_0.method_13<GClass1360>(this.list_0);
		GClass1486.gclass1491_130.SubscribeChanged(new EventHandler(this.method_6));
		for (int i = 0; i < this.gclass1360_0.Length; i++)
		{
			this.gclass1360_0[i] = new GClass1360(new GClass1380(800, 100), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 0f))
			{
				float_0 = 0f,
				bool_0 = true,
				bool_15 = false
			};
			this.gclass1405_0.method_11(this.gclass1360_0[i]);
		}
		this.gclass1405_0.method_25(new GStruct182((float)(GClass1187.gclass1433_0.int_0 - 800), (float)(GClass1187.gclass1433_0.int_1 - 100 + 1), 801f, 100f) / GClass1187.gclass1433_0.method_2());
		for (int j = 0; j < 800 * this.gclass1360_0.Length; j++)
		{
			this.int_0 = j;
			GClass1360 gclass2 = this.gclass1360_0[this.method_0()];
			this.method_5(GEnum205.Empty, 100);
			((GClass1420)gclass2.GetTexture().gpuTexture).method_3(this.byte_0, new GStruct83(this.method_1(), 0, 1, 100), 0, 6408);
			gclass2.GetTexture().gpuTexture.FlushPendingUpload();
		}
	}

	// Token: 0x06004E34 RID: 20020 RVA: 0x001F6E10 File Offset: 0x001F5010
	internal void method_3(GStruct88 gstruct88_1, float float_0)
	{
		GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(799f / GClass1187.gclass1433_0.method_2(), 0f), 0.1f + float_0, true, gstruct88_1, null)
		{
			bool_15 = false,
			gstruct84_2 = new GStruct84(3f, 3f)
		};
		this.list_1.Add(gclass);
		this.gclass1405_0.method_11(gclass);
	}

	// Token: 0x06004E35 RID: 20021 RVA: 0x001F6E84 File Offset: 0x001F5084
	internal override void Update()
	{
		base.Update();
		if (GClass1595.bool_0)
		{
			this.list_0.ForEach(new Action<GClass1360>(GClass740.GClass1445.spriteAlphaActions.method_0));
			return;
		}
		this.list_0.ForEach(new Action<GClass1360>(GClass740.GClass1445.spriteAlphaActions.method_1));
		for (int i = 0; i < this.int_1.Length; i++)
		{
			int num = GC.CollectionCount(i);
			if (this.int_1[i] != num)
			{
				this.int_1[i] = num;
				this.method_3(GClass740.gstruct88_0[i], (float)i);
			}
		}
		GClass1360 gclass = this.gclass1360_0[this.method_0()];
		int int_ = 100;
		for (int j = 0; j <= 7; j++)
		{
			int_ = this.method_5((GEnum205)j, int_);
		}
		((GClass1420)gclass.GetTexture().gpuTexture).method_3(this.byte_0, new GStruct83(this.method_1(), 0, 1, 100), 0, 6408);
		gclass.GetTexture().gpuTexture.FlushPendingUpload();
		this.gclass1360_0[this.method_0()].method_19((float)(800 - this.method_1()) / GClass1187.gclass1433_0.method_2(), 0, (GEnum264)0);
		this.gclass1360_0[(this.method_0() + 1) % this.gclass1360_0.Length].method_19((float)(-(float)this.method_1()) / GClass1187.gclass1433_0.method_2(), 0, (GEnum264)0);
		this.int_0 = (this.int_0 + 1) % (this.gclass1360_0.Length * 800);
		for (int k = 0; k < this.list_1.Count; k++)
		{
			GClass1360 gclass2 = this.list_1[k];
			GClass1360 gclass3 = gclass2;
			gclass3.gstruct84_1.X = gclass3.gstruct84_1.X - 1f / GClass1187.gclass1433_0.method_2();
			if (gclass2.gstruct84_1.X < -2f)
			{
				gclass2.bool_0 = false;
				gclass2.method_15(0, (GEnum264)0, 0);
				this.list_1.RemoveAt(k--);
			}
		}
	}

	// Token: 0x06004E36 RID: 20022 RVA: 0x001F7080 File Offset: 0x001F5280
	private GStruct88 method_4(GEnum205 genum205_0)
	{
		switch (genum205_0)
		{
		case GEnum205.Draw:
			return GStruct88.BlueViolet;
		case GEnum205.SwapBuffer:
			return GStruct88.Red;
		case GEnum205.BetweenFrames:
			return GStruct88.GhostWhite;
		case GEnum205.Sleep:
			return GStruct88.DarkBlue;
		case GEnum205.Scheduler:
			return GStruct88.HotPink;
		case GEnum205.Empty:
			return new GStruct88(50, 40, 40, 180);
		}
		return GStruct88.YellowGreen;
	}

	// Token: 0x06004E37 RID: 20023 RVA: 0x001F70F8 File Offset: 0x001F52F8
	private int method_5(GEnum205 genum205_0, int int_2)
	{
		double num = 0.0;
		int num2;
		if (genum205_0 == GEnum205.Empty)
		{
			num2 = int_2;
		}
		else
		{
			if (!this.gclass1472_0.dictionary_0.TryGetValue(genum205_0, out num))
			{
				return int_2;
			}
			num2 = (int)(num * 5.0);
		}
		GStruct88 gstruct = this.method_4(genum205_0);
		int num3 = int_2 - 1;
		while (num3 >= 0 && num2-- != 0)
		{
			int num4 = num3 * 4;
			this.byte_0[num4] = gstruct.R;
			this.byte_0[num4 + 1] = gstruct.G;
			this.byte_0[num4 + 2] = gstruct.B;
			this.byte_0[num4 + 3] = ((genum205_0 == GEnum205.Empty) ? ((byte)((float)gstruct.A * (1f - (float)(num3 * 4 / 100) / 8f))) : gstruct.A);
			int_2--;
			num3--;
		}
		return int_2;
	}

	// Token: 0x06004E38 RID: 20024 RVA: 0x00036870 File Offset: 0x00034A70
	private void method_6(object sender, EventArgs e)
	{
		this.gclass1405_0.float_0 = (GClass1486.gclass1491_130 > false);
	}

	// Token: 0x04003A50 RID: 14928
	private static GStruct84 gstruct84_0 = new GStruct84(0f, 0f);

	// Token: 0x04003A51 RID: 14929
	private GClass1472 gclass1472_0;

	// Token: 0x04003A52 RID: 14930
	private GClass1360[] gclass1360_0 = new GClass1360[2];

	// Token: 0x04003A53 RID: 14931
	private byte[] byte_0 = new byte[400];

	// Token: 0x04003A54 RID: 14932
	private int int_0;

	// Token: 0x04003A55 RID: 14933
	private List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04003A56 RID: 14934
	private List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x04003A57 RID: 14935
	private static GStruct88[] gstruct88_0 = new GStruct88[]
	{
		GStruct88.Green,
		GStruct88.Yellow,
		GStruct88.Red
	};

	// Token: 0x04003A58 RID: 14936
	private int[] int_1 = new int[3];

	// Token: 0x02000AFD RID: 2813
	[Serializable]
	public sealed class GClass1445
	{
		// Token: 0x06004E3A RID: 20026 RVA: 0x0003688B File Offset: 0x00034A8B
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.float_3 = 1f;
		}

		// Token: 0x06004E3B RID: 20027 RVA: 0x0002CFDD File Offset: 0x0002B1DD
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.float_3 = 0f;
		}

		// Token: 0x04003A59 RID: 14937
		public static readonly GClass740.GClass1445 spriteAlphaActions = new GClass740.GClass1445();

		// Token: 0x04003A5A RID: 14938
		public static Action<GClass1360> action;

		// Token: 0x04003A5B RID: 14939
		public static Action<GClass1360> action2;
	}
}
