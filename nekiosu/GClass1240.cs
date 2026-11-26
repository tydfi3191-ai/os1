using System;
using System.Collections.Generic;

// Token: 0x020008EE RID: 2286
public sealed class GClass1240
{
	// Token: 0x0600412C RID: 16684 RVA: 0x001A4814 File Offset: 0x001A2A14
	public GClass1240(GStruct84 gstruct84_0, params GEnum148[] genum148_1)
	{
		this.list_1 = new List<GEnum148>(genum148_1);
		int i = 0;
		while (i < genum148_1.Length)
		{
			GEnum148 int_ = genum148_1[i];
			GClass1360 gclass = new GClass1360(GClass1422.smethod_1("selection-mod-" + int_.ToString().ToLower(), (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_0, 0.94f, true, GStruct88.TransparentWhite, null);
			gclass.int_0 = (int)int_;
			gclass.method_34(new EventHandler(GClass1240.GClass1241.instance.method_0));
			gclass.method_2(new EventHandler(this.OnClick));
			gclass.bool_1 = true;
			if (GClass567.smethod_0() != GEnum149.Osu)
			{
				try
				{
					gclass.string_0 = GClass1311.smethod_0((GEnum116)Enum.Parse(typeof(GEnum116), "ModSelection_Mod_" + int_.ToString() + "_" + GClass567.smethod_0().ToString()));
					goto IL_148;
				}
				catch
				{
					goto IL_148;
				}
				goto Block_3;
			}
			goto IL_148;
			IL_133:
			this.list_0.Add(gclass);
			i++;
			continue;
			Block_3:
			try
			{
				IL_F8:
				gclass.string_0 = GClass1311.smethod_0((GEnum116)Enum.Parse(typeof(GEnum116), "ModSelection_Mod_" + int_.ToString()));
			}
			catch
			{
			}
			goto IL_133;
			IL_148:
			if (gclass.string_0 == null)
			{
				goto IL_F8;
			}
			goto IL_133;
		}
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("lighting", (GEnum199)1, null), GEnum275.Centre, gstruct84_0, 0.99f, true, GStruct88.SkyBlue);
		this.gclass1360_0.float_3 = 0f;
		this.gclass1360_0.bool_7 = true;
		this.list_0.Add(this.gclass1360_0);
	}

	// Token: 0x0600412D RID: 16685 RVA: 0x001A49E0 File Offset: 0x001A2BE0
	internal void method_0(bool bool_0, GEnum148 genum148_1, bool bool_1)
	{
		GClass1240.GClass1242 gclass = new GClass1240.GClass1242();
		gclass.genum148_0 = genum148_1;
		this.list_0.ForEach(new Action<GClass1360>(GClass1240.GClass1241.instance.method_1));
		GEnum148 genum = this.genum148_0;
		if (!bool_0)
		{
			this.genum148_0 = GEnum148.None;
			this.list_0[0].FadeIn(100, (GEnum264)0, 0);
		}
		else
		{
			GClass1360 gclass2 = this.list_0.Find(new Predicate<GClass1360>(gclass.method_0));
			if (gclass2 == null || gclass.genum148_0 == GEnum148.None)
			{
				gclass2 = this.list_0[0];
			}
			this.genum148_0 = (GEnum148)gclass2.int_0;
			gclass2.FadeIn(100, (GEnum264)0, 0);
			gclass2.method_24(1.2f, 400, (GEnum264)25);
			gclass2.method_25(0.1f, 400, (GEnum264)25);
		}
		this.gclass1360_0.method_23((this.genum148_0 == GEnum148.None) ? 0f : 0.2f, 100, (GEnum264)0);
		if (genum != this.genum148_0 && bool_1)
		{
			GClass1519.smethod_19(null, (this.genum148_0 != GEnum148.None) ? "check-on" : "check-off", 1f, false);
		}
		if (this.eventHandler_0 != null)
		{
			this.eventHandler_0(this, null);
		}
	}

	// Token: 0x0600412E RID: 16686 RVA: 0x001A4B18 File Offset: 0x001A2D18
	internal void method_1(bool bool_0)
	{
		if (this.genum148_0 == GEnum148.None)
		{
			this.method_0(true, this.list_1[bool_0 ? (this.list_1.Count - 1) : 0], true);
			return;
		}
		if (this.list_1[(!bool_0) ? (this.list_1.Count - 1) : 0] == this.genum148_0)
		{
			this.method_0(false, GEnum148.None, true);
			return;
		}
		this.method_0(true, this.list_1[this.list_1.FindIndex(new Predicate<GEnum148>(this.method_2)) + ((!bool_0) ? 1 : -1)], true);
	}

	// Token: 0x0600412F RID: 16687 RVA: 0x0002EA3D File Offset: 0x0002CC3D
	private void OnClick(object sender, EventArgs e)
	{
		if (this.action_0 != null && GClass1340.smethod_3() == GEnum103.Pressed)
		{
			this.action_0();
			return;
		}
		this.method_1(GClass1340.smethod_3() == GEnum103.Pressed);
	}

	// Token: 0x06004130 RID: 16688 RVA: 0x0002EA69 File Offset: 0x0002CC69
	private bool method_2(GEnum148 genum148_1)
	{
		return genum148_1 == this.genum148_0;
	}

	// Token: 0x04002FA6 RID: 12198
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04002FA7 RID: 12199
	private GClass1360 gclass1360_0;

	// Token: 0x04002FA8 RID: 12200
	public GEnum148 genum148_0;

	// Token: 0x04002FA9 RID: 12201
	internal List<GEnum148> list_1;

	// Token: 0x04002FAA RID: 12202
	internal EventHandler eventHandler_0;

	// Token: 0x04002FAB RID: 12203
	internal Action action_0;

	// Token: 0x020008EF RID: 2287
	[Serializable]
	public sealed class GClass1241
	{
		// Token: 0x06004131 RID: 16689 RVA: 0x000C8C74 File Offset: 0x000C6E74
		internal void method_0(object sender, EventArgs e)
		{
			GClass1519.smethod_19(null, "click-short", 1f, false);
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x0002EA74 File Offset: 0x0002CC74
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(100, (GEnum264)0, 0);
			gclass1360_0.method_24(1f, 400, (GEnum264)25);
			gclass1360_0.method_25(0f, 400, (GEnum264)25);
		}

		// Token: 0x04002FAC RID: 12204
		public static readonly GClass1240.GClass1241 instance = new GClass1240.GClass1241();

		// Token: 0x04002FAD RID: 12205
		public static EventHandler eventHandler;

		// Token: 0x04002FAE RID: 12206
		public static Action<GClass1360> action;
	}

	// Token: 0x020008F0 RID: 2288
	public sealed class GClass1242
	{
		// Token: 0x06004135 RID: 16693 RVA: 0x0002EAB1 File Offset: 0x0002CCB1
		internal bool method_0(GClass1360 gclass1360_0)
		{
			return gclass1360_0.int_0 == (int)this.genum148_0;
		}

		// Token: 0x04002FAF RID: 12207
		public GEnum148 genum148_0;
	}
}
