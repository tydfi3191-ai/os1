using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000A7F RID: 2687
public sealed class GClass1352
{
	// Token: 0x06004A61 RID: 19041 RVA: 0x00033F77 File Offset: 0x00032177
	internal GClass1352(string string_0, GStruct84 gstruct84_1, float float_1, bool bool_2) : this(string_0, 1f, gstruct84_1, float_1, bool_2, 0f)
	{
	}

	// Token: 0x06004A62 RID: 19042 RVA: 0x001E277C File Offset: 0x001E097C
	internal GClass1352(string string_0, float float_1, GStruct84 gstruct84_1, float float_2, bool bool_2, float float_3 = 0f)
	{
		this.gstruct84_0 = gstruct84_1;
		this.bool_0 = bool_2;
		this.float_0 = float_1;
		this.gclass1380_0 = GClass1422.smethod_1("circle-full", (GEnum199)1, null);
		this.gclass1380_1 = GClass1422.smethod_1("circle-empty", (GEnum199)1, null);
		this.gclass1360_0 = new GClass1360(this.bool_0 ? this.gclass1380_0 : this.gclass1380_1, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_1 + new GStruct84(8f, 8f), float_2, true, GClass651.gstruct88_1, null);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.float_2 = float_1;
		this.gclass1360_0.method_2(delegate(object sender, EventArgs e)
		{
			this.method_4(!this.method_3());
			GClass1519.smethod_23("check-" + (this.method_3() ? "on" : "off"), 100, (GEnum199)3, false);
		});
		this.gclass1360_0.bool_2 = true;
		this.gclass1367_0 = new GClass1367(string_0, 15f * float_1, gstruct84_1 + new GStruct84(20f * float_1, 8f), new GStruct84(Math.Max(0f, float_3 - 20f * float_1), 0f), float_2, true, GStruct88.White, true);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1367_0.bool_2 = true;
		this.gclass1367_0.bool_1 = true;
		this.gclass1367_0.method_2(delegate(object sender, EventArgs e)
		{
			this.method_4(!this.method_3());
			GClass1519.smethod_23("check-" + (this.method_3() ? "on" : "off"), 100, (GEnum199)3, false);
		});
		this.list_0.Add(this.gclass1360_0);
		this.list_0.Add(this.gclass1367_0);
	}

	// Token: 0x06004A63 RID: 19043 RVA: 0x00033F8E File Offset: 0x0003218E
	internal bool method_0()
	{
		return this.bool_1;
	}

	// Token: 0x06004A64 RID: 19044 RVA: 0x001E2908 File Offset: 0x001E0B08
	internal void method_1(bool bool_2)
	{
		if (this.bool_1 == bool_2)
		{
			return;
		}
		this.bool_1 = bool_2;
		if (this.bool_1)
		{
			foreach (GClass1360 gclass in this.list_0)
			{
				gclass.gstruct88_0 = GStruct88.White;
				gclass.bool_1 = true;
			}
			this.gclass1360_0.gstruct88_0 = GClass651.gstruct88_1;
			return;
		}
		foreach (GClass1360 gclass2 in this.list_0)
		{
			gclass2.gstruct88_0 = GStruct88.Gray;
			gclass2.bool_1 = false;
		}
	}

	// Token: 0x06004A65 RID: 19045 RVA: 0x00033F96 File Offset: 0x00032196
	internal void method_2(string string_0)
	{
		this.gclass1367_0.SetText(string_0);
	}

	// Token: 0x06004A66 RID: 19046 RVA: 0x00033FA4 File Offset: 0x000321A4
	internal bool method_3()
	{
		return this.bool_0;
	}

	// Token: 0x06004A67 RID: 19047 RVA: 0x00033FAC File Offset: 0x000321AC
	internal void method_4(bool bool_2)
	{
		if (this.bool_0 != bool_2)
		{
			this.bool_0 = bool_2;
			this.method_7();
			if (this.gdelegate127_0 != null)
			{
				this.gdelegate127_0(this, this.method_3());
			}
		}
	}

	// Token: 0x06004A68 RID: 19048 RVA: 0x00033FDE File Offset: 0x000321DE
	public void method_5(string string_0)
	{
		this.gclass1367_0.string_0 = string_0;
		this.gclass1360_0.string_0 = string_0;
	}

	// Token: 0x06004A69 RID: 19049 RVA: 0x00033FF8 File Offset: 0x000321F8
	private void OnClick(object sender, EventArgs e)
	{
		this.method_4(!this.method_3());
		GClass1519.smethod_23("check-" + (this.method_3() ? "on" : "off"), 100, (GEnum199)3, false);
	}

	// Token: 0x06004A6A RID: 19050 RVA: 0x00034031 File Offset: 0x00032231
	internal void method_6(bool bool_2)
	{
		if (this.bool_0 != bool_2)
		{
			this.bool_0 = bool_2;
			this.method_7();
		}
	}

	// Token: 0x06004A6B RID: 19051 RVA: 0x001E29DC File Offset: 0x001E0BDC
	private void method_7()
	{
		this.gclass1360_0.SetTexture(this.method_3() ? this.gclass1380_0 : this.gclass1380_1);
		this.gclass1360_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1352.GClass1353.instance.method_0));
		if (this.method_3())
		{
			this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, this.float_0 * 1.2f, this.float_0, GClass1187.int_2, GClass1187.int_2 + 350, (GEnum264)1));
			return;
		}
		this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, this.float_0 * 0.8f, this.float_0, GClass1187.int_2, GClass1187.int_2 + 350, (GEnum264)1));
	}

	// Token: 0x06004A6C RID: 19052 RVA: 0x001E2AA8 File Offset: 0x001E0CA8
	internal void method_8(GDelegate127 gdelegate127_1)
	{
		GDelegate127 gdelegate = this.gdelegate127_0;
		GDelegate127 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate127 value = (GDelegate127)Delegate.Combine(gdelegate2, gdelegate127_1);
			gdelegate = Interlocked.CompareExchange<GDelegate127>(ref this.gdelegate127_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004A6D RID: 19053 RVA: 0x00034049 File Offset: 0x00032249
	public void Hide()
	{
		this.Hide(false);
	}

	// Token: 0x06004A6E RID: 19054 RVA: 0x001E2AE0 File Offset: 0x001E0CE0
	public void Hide(bool bool_2)
	{
		GClass1352.GClass1354 hideClosure = new GClass1352.GClass1354();
		hideClosure.bool_0 = bool_2;
		this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15((!hideClosure.bool_0) ? 20 : 0, (GEnum264)0, 0);
		});
	}

	// Token: 0x06004A6F RID: 19055 RVA: 0x00034052 File Offset: 0x00032252
	public void Show()
	{
		this.list_0.ForEach(new Action<GClass1360>(GClass1352.GClass1353.instance.method_1));
	}

	// Token: 0x0400376D RID: 14189
	private bool bool_0;

	// Token: 0x0400376E RID: 14190
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x0400376F RID: 14191
	private GClass1380 gclass1380_0;

	// Token: 0x04003770 RID: 14192
	private GClass1380 gclass1380_1;

	// Token: 0x04003771 RID: 14193
	internal GClass1367 gclass1367_0;

	// Token: 0x04003772 RID: 14194
	internal GClass1360 gclass1360_0;

	// Token: 0x04003773 RID: 14195
	private bool bool_1 = true;

	// Token: 0x04003774 RID: 14196
	private GStruct84 gstruct84_0;

	// Token: 0x04003775 RID: 14197
	private float float_0;

	// Token: 0x04003776 RID: 14198
	private GDelegate127 gdelegate127_0;

	// Token: 0x02000A80 RID: 2688
	[Serializable]
	public sealed class GClass1353
	{
		// Token: 0x06004A72 RID: 19058 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x06004A73 RID: 19059 RVA: 0x0003406F File Offset: 0x0003226F
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.FadeIn(20, (GEnum264)0, 0);
		}

		// Token: 0x04003777 RID: 14199
		public static readonly GClass1352.GClass1353 instance = new GClass1352.GClass1353();

		// Token: 0x04003778 RID: 14200
		public static Predicate<GClass1360> predicate;

		// Token: 0x04003779 RID: 14201
		public static Predicate<GClass1413> predicate2;

		// Token: 0x0400377A RID: 14202
		public static Action<GClass1360> action;
	}

	// Token: 0x02000A81 RID: 2689
	public sealed class GClass1354
	{
		// Token: 0x0400377B RID: 14203
		public bool bool_0;
	}
}
