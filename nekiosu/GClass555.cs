using System;
using System.Collections.Generic;

// Token: 0x0200091E RID: 2334
public sealed class GClass555 : GClass539
{
	// Token: 0x0600426A RID: 17002 RVA: 0x001AD264 File Offset: 0x001AB464
	public GClass555() : base(GClass1311.smethod_0(GEnum116.JumpToDialog_Title), true)
	{
		this.gclass1405_0.method_11(new GClass1363(new GStruct84(10f, 79f), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 20), 1f), 1f, GStruct88.White));
		this.gclass1405_0.method_11(new GClass1363(new GStruct84(10f, 440f), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 20), 1f), 1f, GStruct88.White));
		GStruct83 gstruct83_ = new GStruct83(10, 80, (int)(640f * GClass1187.gclass1433_0.method_5()) - 20, 360);
		this.gclass560_0 = new GClass560(gstruct83_, GStruct84.Zero, true, 0f, GEnum192.Dialog);
		this.gclass1405_1 = new GClass1405(true);
		this.gclass1405_2 = new GClass1405(true);
		this.gclass1405_1.method_5(GClass1187.gclass1433_0.method_6(), null);
		this.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.SongSelection_Collections) + ":", 20f, new GStruct84(10f, 30f), 2f, true, new GStruct88(254, 220, 97));
		this.gclass1376_0 = new GClass1376(this.gclass1405_2, "All", new GStruct84(10f, 55f), 140f, 3f);
		this.gclass1416_0 = new GClass1416(20, new GStruct84(10f, 50f), 20, (GEnum270)3);
		this.int_0 = -1;
		this.gclass1405_0.method_13<GClass1360>(this.gclass1416_0.list_0);
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.gclass560_0.method_31(this.gclass1405_1);
		this.gclass1416_0.method_3(new GClass1414.GDelegate118(this.method_21));
		base.method_2(new EventHandler(GClass555.GClass1257.instance.method_0));
		this.gclass1376_0.method_9("All", "All");
		this.gclass1376_0.method_17("All", true);
		foreach (string text in GClass1496.smethod_0().Keys)
		{
			this.gclass1376_0.method_9(text, text);
		}
		this.gclass1376_0.method_0(new EventHandler(this.method_16));
		this.gclass1051_0 = GClass1507.smethod_4();
		this.method_11();
	}

	// Token: 0x0600426B RID: 17003 RVA: 0x0002F8EC File Offset: 0x0002DAEC
	internal override void DrawDialog()
	{
		base.DrawDialog();
		this.gclass560_0.method_20();
		this.gclass1405_2.method_21();
		GClass589.smethod_2();
	}

	// Token: 0x0600426C RID: 17004 RVA: 0x001AD534 File Offset: 0x001AB734
	public override void Update()
	{
		this.method_18(false, false);
		base.Update();
		this.gclass560_0.Update();
		GClass589.gclass1405_0.float_0 = 1f;
		if (!this.gclass1416_0.method_0() || !this.gclass1416_0.textInputControl_0.method_2())
		{
			this.gclass1416_0.method_16(true);
		}
		if (this.int_0 > 0 && this.int_0 < GClass1187.int_2)
		{
			this.int_0 = -1;
			this.method_11();
		}
	}

	// Token: 0x0600426D RID: 17005 RVA: 0x001AD5B8 File Offset: 0x001AB7B8
	protected override void Dispose(bool bool_6)
	{
		base.Dispose(bool_6);
		this.gclass1405_1.Dispose();
		this.gclass1416_0.Dispose();
		this.gclass560_0.Dispose();
		this.gclass1405_2.Dispose();
		GClass1376 gclass = this.gclass1376_0;
		if (gclass == null)
		{
			return;
		}
		gclass.method_16();
	}

	// Token: 0x0600426E RID: 17006 RVA: 0x001AD608 File Offset: 0x001AB808
	private void method_11()
	{
		this.method_14();
		int num = 0;
		foreach (GClass1051 gclass1051_ in this.list_2)
		{
			if (this.list_3.Count == 250)
			{
				break;
			}
			this.method_12(gclass1051_, num);
			num++;
		}
		int num2 = Math.Min(num, 250);
		this.gclass560_0.method_16(new GStruct84(640f * GClass1187.gclass1433_0.method_5(), (float)(num2 * 30)));
		this.method_18(false, true);
	}

	// Token: 0x0600426F RID: 17007 RVA: 0x001AD6B8 File Offset: 0x001AB8B8
	private void method_12(GClass1051 gclass1051_1, int int_1)
	{
		GClass1258 gclass = new GClass1258(this, gclass1051_1, int_1);
		gclass.gclass1363_0.method_2(new EventHandler(this.method_17));
		this.method_13(gclass);
	}

	// Token: 0x06004270 RID: 17008 RVA: 0x0002F910 File Offset: 0x0002DB10
	private void method_13(GClass1258 gclass1258_0)
	{
		this.list_3.Add(gclass1258_0);
		this.gclass1405_1.method_11(gclass1258_0.gclass1367_0);
		this.gclass1405_1.method_11(gclass1258_0.gclass1363_0);
		GClass589.smethod_8(gclass1258_0.gclass1051_0);
	}

	// Token: 0x06004271 RID: 17009 RVA: 0x0002F94B File Offset: 0x0002DB4B
	private void method_14()
	{
		GClass589.smethod_9();
		this.method_15();
		this.gclass1405_1.method_14(true);
		this.list_3.Clear();
	}

	// Token: 0x06004272 RID: 17010 RVA: 0x001AD6EC File Offset: 0x001AB8EC
	private void method_15()
	{
		GClass555.GClass1256 filterBeatmapsClosure = new GClass555.GClass1256();
		filterBeatmapsClosure.gclass555_0 = this;
		this.list_2.Clear();
		filterBeatmapsClosure.string_0 = this.gclass1416_0.GetText();
		List<GClass1051> list = (this.gclass1376_0.object_0 == "All") ? new List<GClass1051>(GClass1507.list_0) : GClass1507.list_0.FindAll(new Predicate<GClass1051>(filterBeatmapsClosure.method_0));
		if (!string.IsNullOrEmpty(filterBeatmapsClosure.string_0))
		{
			list = list.FindAll((GClass1051 gclass1051_0) => gclass1051_0.string_19.IndexOf(filterBeatmapsClosure.string_0, StringComparison.CurrentCultureIgnoreCase) >= 0);
		}
		if (list.Count == 0)
		{
			return;
		}
		list.Sort();
		this.list_2.Add(list[0]);
		for (int i = 1; i < list.Count; i++)
		{
			if (list[i].string_11 != list[i - 1].string_11)
			{
				this.list_2.Add(list[i]);
			}
		}
		this.list_2.Sort(new Comparison<GClass1051>(GClass555.GClass1257.instance.method_1));
	}

	// Token: 0x06004273 RID: 17011 RVA: 0x0002F96F File Offset: 0x0002DB6F
	private void method_16(object sender, EventArgs e)
	{
		this.method_11();
	}

	// Token: 0x06004274 RID: 17012 RVA: 0x0002F977 File Offset: 0x0002DB77
	private void method_17(object sender, EventArgs e)
	{
		if (this.bool_5)
		{
			this.Close(false);
		}
	}

	// Token: 0x06004275 RID: 17013 RVA: 0x001AD818 File Offset: 0x001ABA18
	internal void method_18(bool bool_6, bool bool_7)
	{
		if (GClass1507.smethod_4() != this.gclass1051_0 || bool_6 || bool_7)
		{
			if ((!bool_6 && GClass1507.smethod_4() != null) || (bool_6 && this.gclass1051_0 == null))
			{
				this.gclass1051_0 = GClass1507.smethod_4();
			}
			else
			{
				GClass1507.SetCurrentBeatmap(this.gclass1051_0);
			}
			foreach (GClass1258 gclass in this.list_3)
			{
				GClass1051 gclass2 = this.gclass1051_0;
				if (((gclass2 != null) ? gclass2.string_11 : null) == gclass.gclass1051_0.string_11)
				{
					gclass.gclass1363_0.method_23(0.6f, 100, (GEnum264)0);
					gclass.gclass1363_0.method_38(GStruct88.CornflowerBlue, 100, false, (GEnum264)0);
					if (!bool_6)
					{
						if (this.list_3.Count <= 12)
						{
							this.gclass560_0.method_16(new GStruct84(0f, 0f));
						}
						else
						{
							int num = this.list_3.IndexOf(gclass) * 30;
							this.gclass560_0.method_19(new GStruct84(0f, Math.Min(this.gclass560_0.gstruct84_2.Y - 360f, (float)num)), 0f);
						}
					}
				}
				else if (gclass.gclass1363_0.float_3 > 0.001f)
				{
					gclass.gclass1363_0.method_23(0.001f, 20, (GEnum264)0);
					gclass.gclass1363_0.method_38(GStruct88.White, 20, false, (GEnum264)0);
				}
			}
		}
		if (bool_6 && !this.bool_5)
		{
			GClass589.smethod_5(false, false);
			GClass589.smethod_7(GClass1507.smethod_4());
		}
	}

	// Token: 0x06004276 RID: 17014 RVA: 0x001AD9E0 File Offset: 0x001ABBE0
	private void method_19(bool bool_6)
	{
		foreach (GClass1258 gclass in this.list_3)
		{
			if (this.gclass1051_0 == null || this.gclass1051_0.string_11 == gclass.gclass1051_0.string_11)
			{
				int num = this.list_3.IndexOf(gclass);
				int num2 = num + (bool_6 ? 1 : -1);
				if (this.method_20(bool_6, num2))
				{
					int num3 = (!bool_6) ? 1 : 10;
					this.gclass1051_0 = this.list_2[num2];
					this.method_18(true, false);
					int num4 = num * 30;
					float y = this.gclass560_0.gstruct84_3.Y;
					if (bool_6 ? (y + 300f <= (float)num4) : (y >= (float)num4))
					{
						this.gclass560_0.method_19(new GStruct84(0f, (float)(30 * (num - num3))), 0f);
					}
				}
				break;
			}
		}
	}

	// Token: 0x06004277 RID: 17015 RVA: 0x0002F988 File Offset: 0x0002DB88
	private bool method_20(bool bool_6, int int_1)
	{
		if (!bool_6)
		{
			return int_1 >= 0;
		}
		return int_1 < this.list_3.Count;
	}

	// Token: 0x06004278 RID: 17016 RVA: 0x0002F9A3 File Offset: 0x0002DBA3
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		if (GClass1187.gclass589_0.method_1(null, genum104_0))
		{
			return true;
		}
		if (genum104_0 == GEnum104.Up)
		{
			this.method_19(false);
			return true;
		}
		if (genum104_0 == GEnum104.Down)
		{
			this.method_19(true);
			return true;
		}
		return base.OnKeyDown(genum104_0);
	}

	// Token: 0x06004279 RID: 17017 RVA: 0x001ADAFC File Offset: 0x001ABCFC
	private void method_21(GClass1414 gclass1414_0, bool bool_6)
	{
		if (bool_6)
		{
			if (this.gclass1416_0.method_27() && this.gclass1416_0.string_0.Length == 1)
			{
				this.int_0 = GClass1187.int_2;
				return;
			}
			if (!this.gclass1416_0.method_27())
			{
				this.int_0 = GClass1187.int_2 + 300;
			}
		}
	}

	// Token: 0x04003094 RID: 12436
	private List<GClass1051> list_2 = new List<GClass1051>();

	// Token: 0x04003095 RID: 12437
	private List<GClass1258> list_3 = new List<GClass1258>();

	// Token: 0x04003096 RID: 12438
	private GClass1376 gclass1376_0;

	// Token: 0x04003097 RID: 12439
	private GClass1367 gclass1367_0;

	// Token: 0x04003098 RID: 12440
	private readonly GClass560 gclass560_0;

	// Token: 0x04003099 RID: 12441
	private GClass1416 gclass1416_0;

	// Token: 0x0400309A RID: 12442
	private GClass1405 gclass1405_1;

	// Token: 0x0400309B RID: 12443
	private GClass1405 gclass1405_2;

	// Token: 0x0400309C RID: 12444
	private int int_0;

	// Token: 0x0400309D RID: 12445
	public bool bool_5;

	// Token: 0x0400309E RID: 12446
	public GClass1051 gclass1051_0;

	// Token: 0x0200091F RID: 2335
	public sealed class GClass1256
	{
		// Token: 0x0600427A RID: 17018 RVA: 0x0002F9D8 File Offset: 0x0002DBD8
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return GClass1496.smethod_0()[this.gclass555_0.gclass1376_0.string_0].Contains(gclass1051_0.string_8);
		}

		// Token: 0x0400309F RID: 12447
		public GClass555 gclass555_0;

		// Token: 0x040030A0 RID: 12448
		public string string_0;
	}

	// Token: 0x02000920 RID: 2336
	[Serializable]
	public sealed class GClass1257
	{
		// Token: 0x0600427C RID: 17020 RVA: 0x0002F9FF File Offset: 0x0002DBFF
		internal void method_0(object sender, EventArgs e)
		{
			GClass589.smethod_9();
		}

		// Token: 0x0600427D RID: 17021 RVA: 0x0002FA06 File Offset: 0x0002DC06
		internal int method_1(GClass1051 gclass1051_0, GClass1051 gclass1051_1)
		{
			return gclass1051_1.dateTime_0.CompareTo(gclass1051_0.dateTime_0);
		}

		// Token: 0x040030A1 RID: 12449
		public static readonly GClass555.GClass1257 instance = new GClass555.GClass1257();

		// Token: 0x040030A2 RID: 12450
		public static EventHandler eventHandler;

		// Token: 0x040030A3 RID: 12451
		public static Comparison<GClass1051> comparison;
	}
}
