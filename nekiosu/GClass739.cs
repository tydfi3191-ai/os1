using System;

// Token: 0x02000AF3 RID: 2803
public sealed class GClass739 : GClass733
{
	// Token: 0x06004E0E RID: 19982 RVA: 0x001F5E20 File Offset: 0x001F4020
	public GClass739() : base(false)
	{
		this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("notification", (GEnum199)1, null), (GEnum196)19, GEnum275.Centre, (GEnum263)0, new GStruct84(0f, 0f), 0.8f, true, new GStruct88(0, 0, 0, 128), null);
		this.gclass1405_0.method_11(this.gclass1360_1);
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("loading-small", (GEnum199)1, null), (GEnum196)19, GEnum275.Centre, (GEnum263)0, new GStruct84(-100f, 11f), 1f, true, GStruct88.White, null);
		GClass1413 item = new GClass1413(GEnum201.Rotation, 0f, 6.2831855f, GClass1187.int_2, GClass1187.int_2 + 1500, (GEnum264)0)
		{
			bool_0 = true
		};
		this.gclass1360_0.list_0.Add(item);
		this.gclass1360_0.method_14(2000);
		this.gclass1405_0.method_11(this.gclass1360_0);
		this.gclass1367_0 = new GClass1367("Bancho is connecting...", 8f, new GStruct84(-88f, 18f), 1f, true, GStruct88.White);
		this.gclass1367_0.bool_17 = false;
		this.gclass1367_0.bool_20 = false;
		this.gclass1367_0.genum196_0 = (GEnum196)19;
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass739.GClass1442.instance.method_0));
		this.gclass1405_0.float_0 = 0f;
	}

	// Token: 0x06004E0F RID: 19983 RVA: 0x000366C6 File Offset: 0x000348C6
	internal void method_0(string string_1)
	{
		if (!(this.string_0 == string_1))
		{
			this.string_0 = string_1;
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_2), false);
		}
	}

	// Token: 0x06004E10 RID: 19984 RVA: 0x001F5FAC File Offset: 0x001F41AC
	internal override void Update()
	{
		if (!GClass567.bool_7 && GClass1328.bool_13)
		{
			if (this.gclass1405_0.float_0 < 1f)
			{
				this.gclass1405_0.float_0 = Math.Min(1f, this.gclass1405_0.float_0 + 0.01f);
			}
		}
		else if (this.gclass1405_0.float_0 > 0f)
		{
			this.gclass1405_0.float_0 = Math.Max(0f, this.gclass1405_0.float_0 - 0.01f);
		}
		base.Update();
	}

	// Token: 0x06004E11 RID: 19985 RVA: 0x001F6040 File Offset: 0x001F4240
	internal void method_1(bool bool_2)
	{
		GClass739.GClass1441 gclass = new GClass739.GClass1441();
		gclass.bool_0 = bool_2;
		gclass.gclass739_0 = this;
		if (!GClass1187.bool_6)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}
	}

	// Token: 0x06004E12 RID: 19986 RVA: 0x001F6080 File Offset: 0x001F4280
	private void method_2()
	{
		this.gclass1367_0.SetText(this.string_0);
		float x = this.gclass1367_0.GetTextSize().X;
		this.gclass1360_1.gstruct84_2.X = Math.Max(1f, (x + 40f) / ((float)this.gclass1360_1.int_7 / 1.6f));
		this.gclass1367_0.gstruct84_0.X = (this.gclass1367_0.gstruct84_1.X = -88f * this.gclass1360_1.gstruct84_2.X - 30f * Math.Max(0f, this.gclass1360_1.gstruct84_2.X - 1f));
		this.gclass1367_0.list_0.ForEach(new Action<GClass1413>(this.method_3));
		this.gclass1360_0.gstruct84_0.X = (this.gclass1360_0.gstruct84_1.X = -12f - 88f * this.gclass1360_1.gstruct84_2.X - 30f * Math.Max(0f, this.gclass1360_1.gstruct84_2.X - 1f));
		this.gclass1360_0.list_0.ForEach(new Action<GClass1413>(this.method_4));
		if (!string.IsNullOrEmpty(this.string_0))
		{
			this.method_1(true);
		}
	}

	// Token: 0x06004E13 RID: 19987 RVA: 0x000366F5 File Offset: 0x000348F5
	private void method_3(GClass1413 gclass1413_0)
	{
		gclass1413_0.gstruct84_1.X = this.gclass1367_0.gstruct84_1.X;
	}

	// Token: 0x06004E14 RID: 19988 RVA: 0x00036712 File Offset: 0x00034912
	private void method_4(GClass1413 gclass1413_0)
	{
		gclass1413_0.gstruct84_1.X = this.gclass1360_0.gstruct84_1.X;
	}

	// Token: 0x04003A38 RID: 14904
	private GClass1360 gclass1360_0;

	// Token: 0x04003A39 RID: 14905
	private GClass1367 gclass1367_0;

	// Token: 0x04003A3A RID: 14906
	private GClass1360 gclass1360_1;

	// Token: 0x04003A3B RID: 14907
	private bool bool_1;

	// Token: 0x04003A3C RID: 14908
	private string string_0;

	// Token: 0x02000AF4 RID: 2804
	public sealed class GClass1441
	{
		// Token: 0x06004E15 RID: 19989 RVA: 0x001F61F8 File Offset: 0x001F43F8
		internal void method_0()
		{
			if (this.bool_0 == this.gclass739_0.bool_1)
			{
				return;
			}
			this.gclass739_0.bool_1 = this.bool_0;
			foreach (GClass1357 gclass in this.gclass739_0.gclass1405_0.list_2)
			{
				GClass1360 gclass2 = (GClass1360)gclass;
				if (this.gclass739_0.bool_1)
				{
					gclass2.FadeIn(500, (GEnum264)0, 0);
					gclass2.method_18(gclass2.gstruct84_0, 500, (GEnum264)1);
				}
				else
				{
					gclass2.method_15(3000, (GEnum264)0, 0);
					gclass2.method_18(new GStruct84(gclass2.gstruct84_0.X, gclass2.gstruct84_0.Y - 25f), 1500, (GEnum264)2);
				}
			}
		}

		// Token: 0x04003A3D RID: 14909
		public bool bool_0;

		// Token: 0x04003A3E RID: 14910
		public GClass739 gclass739_0;
	}

	// Token: 0x02000AF5 RID: 2805
	[Serializable]
	public sealed class GClass1442
	{
		// Token: 0x06004E17 RID: 19991 RVA: 0x0003672F File Offset: 0x0003492F
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.float_3 = 0f;
			gclass1357_0.gstruct84_1.Y = gclass1357_0.gstruct84_1.Y - 25f;
		}

		// Token: 0x04003A3F RID: 14911
		public static readonly GClass739.GClass1442 instance = new GClass739.GClass1442();

		// Token: 0x04003A40 RID: 14912
		public static Action<GClass1357> prepareFadeInAction;
	}
}
