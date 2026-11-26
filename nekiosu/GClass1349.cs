using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000A7B RID: 2683
public sealed class GClass1349
{
	// Token: 0x06004A47 RID: 19015 RVA: 0x001E2008 File Offset: 0x001E0208
	internal GClass1349(string string_0, GStruct84 gstruct84_0, GStruct84 gstruct84_1, float float_0, GStruct88 gstruct88_2, EventHandler eventHandler_1, bool bool_3 = true, bool bool_4 = false, float? nullable_0 = null, bool bool_5 = true)
	{
		this.method_3(gstruct88_2);
		if (eventHandler_1 != null)
		{
			this.method_1(eventHandler_1);
		}
		this.list_0 = new List<GClass1360>();
		int num = (!bool_4) ? 1 : -1;
		GClass1367 gclass = new GClass1367(string_0, (nullable_0 != null) ? nullable_0.Value : (14f * gstruct84_1.Y / 18f / (float)((string_0.IndexOf('\n') <= 0) ? 1 : 2)), gstruct84_0, float_0 + 0.002f, true, GStruct88.White);
		gclass.method_66((GEnum272)1);
		this.gclass1367_0 = gclass;
		if (bool_4)
		{
			this.gclass1367_0.genum196_0 = (GEnum196)8;
		}
		this.gclass1367_0.genum275_0 = GEnum275.Centre;
		float x = this.gclass1367_0.GetTextSize().X;
		if (x > gstruct84_1.X)
		{
			gstruct84_1.X = x;
		}
		this.gclass1367_0.gstruct84_0 += new GStruct84(gstruct84_1.X * (float)num, gstruct84_1.Y) / 2f;
		this.gclass1367_0.gstruct84_1 = this.gclass1367_0.gstruct84_0;
		this.gclass1367_0.UpdateOriginOffset();
		GClass1360 gclass2 = new GClass1360(bool_3 ? GClass1422.smethod_1("button-left", (GEnum199)3, null) : GClass1422.smethod_1("button-left", (GEnum199)1, null), bool_4 ? ((GEnum196)8) : ((GEnum196)6), GEnum275.TopLeft, (GEnum263)0, gstruct84_0, float_0, true, this.gstruct88_1, this);
		gclass2.float_2 = gstruct84_1.Y / ((float)gclass2.int_2 * 0.625f);
		gclass2.bool_1 = true;
		gclass2.method_2(delegate(object sender, EventArgs e)
		{
			if (this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, null);
			}
			if (this.bool_0)
			{
				GClass1519.smethod_23("click-short-confirm", 100, (GEnum199)3, false);
			}
			this.list_0.ForEach(new Action<GClass1360>(GClass1349.GClass1350.instance.method_0));
		});
		gclass2.method_34(new EventHandler(this.method_2));
		gclass2.method_36(delegate(object sender, EventArgs e)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_7), true);
		});
		this.list_0.Add(gclass2);
		float num2 = (float)this.list_0[0].int_3 * 0.625f * this.list_0[0].float_2;
		gclass2 = new GClass1360(bool_3 ? GClass1422.smethod_1("button-right", (GEnum199)3, null) : GClass1422.smethod_1("button-right", (GEnum199)1, null), bool_4 ? ((GEnum196)8) : ((GEnum196)6), GEnum275.TopLeft, (GEnum263)0, gstruct84_0 + (float)num * new GStruct84(gstruct84_1.X - num2, 0f), float_0, true, this.gstruct88_1, this);
		gclass2.float_2 = gstruct84_1.Y / ((float)gclass2.int_2 * 0.625f);
		gclass2.bool_1 = true;
		gclass2.method_2(delegate(object sender, EventArgs e)
		{
			if (this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, null);
			}
			if (this.bool_0)
			{
				GClass1519.smethod_23("click-short-confirm", 100, (GEnum199)3, false);
			}
			this.list_0.ForEach(new Action<GClass1360>(GClass1349.GClass1350.instance.method_0));
		});
		gclass2.method_34(new EventHandler(this.method_2));
		gclass2.method_36(delegate(object sender, EventArgs e)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_7), true);
		});
		this.list_0.Add(gclass2);
		gclass2 = new GClass1360(bool_3 ? GClass1422.smethod_1("button-middle", (GEnum199)3, null) : GClass1422.smethod_1("button-middle", (GEnum199)1, null), bool_4 ? ((GEnum196)8) : ((GEnum196)6), GEnum275.TopLeft, (GEnum263)0, gstruct84_0 + (float)num * new GStruct84(num2, 0f), float_0 + 0.001f, true, this.gstruct88_1, this);
		gclass2.bool_1 = true;
		gclass2.method_2(delegate(object sender, EventArgs e)
		{
			if (this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, null);
			}
			if (this.bool_0)
			{
				GClass1519.smethod_23("click-short-confirm", 100, (GEnum199)3, false);
			}
			this.list_0.ForEach(new Action<GClass1360>(GClass1349.GClass1350.instance.method_0));
		});
		gclass2.method_34(new EventHandler(this.method_2));
		gclass2.method_36(delegate(object sender, EventArgs e)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_7), true);
		});
		if (gclass2.GetTexture() != null)
		{
			gclass2.gstruct84_2 = new GStruct84((gstruct84_1.X - num2 * 2f) / (float)gclass2.GetTexture().method_2() * 1.6f, this.list_0[1].float_2);
		}
		this.list_0.Add(gclass2);
		this.list_0.Add(this.gclass1367_0);
		this.method_0(bool_5);
	}

	// Token: 0x06004A48 RID: 19016 RVA: 0x001E23C0 File Offset: 0x001E05C0
	public void method_0(bool bool_3)
	{
		foreach (GClass1360 gclass in this.list_0)
		{
			if (!(gclass is GClass1367))
			{
				gclass.bool_2 = bool_3;
			}
		}
	}

	// Token: 0x06004A49 RID: 19017 RVA: 0x001E241C File Offset: 0x001E061C
	internal void method_1(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004A4A RID: 19018 RVA: 0x001E2454 File Offset: 0x001E0654
	private void OnClick(object sender, EventArgs e)
	{
		if (this.eventHandler_0 != null)
		{
			this.eventHandler_0(this, null);
		}
		if (this.bool_0)
		{
			GClass1519.smethod_23("click-short-confirm", 100, (GEnum199)3, false);
		}
		this.list_0.ForEach(new Action<GClass1360>(GClass1349.GClass1350.instance.method_0));
	}

	// Token: 0x06004A4B RID: 19019 RVA: 0x001E24A8 File Offset: 0x001E06A8
	private void method_2(object sender, EventArgs e)
	{
		if (!this.bool_1 && this.bool_2)
		{
			this.bool_1 = true;
			this.list_0[0].method_38(this.gstruct88_0, 50, true, (GEnum264)0);
			this.list_0[1].method_38(this.gstruct88_0, 50, true, (GEnum264)0);
			this.list_0[2].method_38(this.gstruct88_0, 50, true, (GEnum264)0);
			if (this.bool_0)
			{
				GClass1519.smethod_19(null, "click-short", 1f, false);
			}
		}
	}

	// Token: 0x06004A4C RID: 19020 RVA: 0x00033EB4 File Offset: 0x000320B4
	public void Hide()
	{
		this.list_0.ForEach(new Action<GClass1360>(GClass1349.GClass1350.instance.method_1));
	}

	// Token: 0x06004A4D RID: 19021 RVA: 0x00033ED1 File Offset: 0x000320D1
	public void Show()
	{
		this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
		{
			if (!(gclass1360_0 is GClass1367))
			{
				gclass1360_0.bool_1 = this.bool_2;
			}
			gclass1360_0.FadeIn(50, (GEnum264)0, 0);
		});
	}

	// Token: 0x06004A4E RID: 19022 RVA: 0x00033EEA File Offset: 0x000320EA
	public void method_3(GStruct88 gstruct88_2)
	{
		this.gstruct88_0 = gstruct88_2;
		this.method_4();
	}

	// Token: 0x06004A4F RID: 19023 RVA: 0x001E2544 File Offset: 0x001E0744
	public void method_4()
	{
		GStruct88 gstruct = this.bool_2 ? this.gstruct88_0 : GStruct88.Gray;
		this.gstruct88_1 = new GStruct88((byte)Math.Max(0, (int)(gstruct.R - 20)), (byte)Math.Max(0, (int)(gstruct.G - 20)), (byte)Math.Max(0, (int)(gstruct.B - 20)));
		if (this.list_0 != null && this.list_0.Count >= 3)
		{
			this.list_0[0].gstruct88_0 = this.gstruct88_1;
			this.list_0[1].gstruct88_0 = this.gstruct88_1;
			this.list_0[2].gstruct88_0 = this.gstruct88_1;
			this.list_0[3].gstruct88_0 = (this.bool_2 ? GStruct88.White : GStruct88.LightGray);
		}
	}

	// Token: 0x06004A50 RID: 19024 RVA: 0x001E2624 File Offset: 0x001E0824
	public void method_5(string string_0)
	{
		GClass1349.GClass1351 setTooltipClosure = new GClass1349.GClass1351();
		setTooltipClosure.string_0 = string_0;
		this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
		{
			gclass1360_0.string_0 = setTooltipClosure.string_0;
		});
	}

	// Token: 0x06004A51 RID: 19025 RVA: 0x001E2668 File Offset: 0x001E0868
	internal void method_6(bool bool_3)
	{
		if (this.bool_2 != bool_3)
		{
			this.bool_2 = bool_3;
			this.list_0[0].bool_1 = (this.list_0[1].bool_1 = (this.list_0[2].bool_1 = this.bool_2));
			this.method_4();
		}
	}

	// Token: 0x06004A52 RID: 19026 RVA: 0x001E26CC File Offset: 0x001E08CC
	private void method_7()
	{
		if (this.bool_2 && !this.list_0[0].IsHovered() && !this.list_0[1].IsHovered() && !this.list_0[2].IsHovered())
		{
			this.list_0[0].method_38(this.gstruct88_1, 50, false, (GEnum264)0);
			this.list_0[1].method_38(this.gstruct88_1, 50, false, (GEnum264)0);
			this.list_0[2].method_38(this.gstruct88_1, 50, false, (GEnum264)0);
			this.bool_1 = false;
		}
	}

	// Token: 0x04003760 RID: 14176
	internal List<GClass1360> list_0;

	// Token: 0x04003761 RID: 14177
	private GStruct88 gstruct88_0;

	// Token: 0x04003762 RID: 14178
	private GStruct88 gstruct88_1;

	// Token: 0x04003763 RID: 14179
	internal GClass1367 gclass1367_0;

	// Token: 0x04003764 RID: 14180
	public bool bool_0 = true;

	// Token: 0x04003765 RID: 14181
	private EventHandler eventHandler_0;

	// Token: 0x04003766 RID: 14182
	private bool bool_1;

	// Token: 0x04003767 RID: 14183
	private bool bool_2 = true;

	// Token: 0x02000A7C RID: 2684
	[Serializable]
	public sealed class GClass1350
	{
		// Token: 0x06004A5A RID: 19034 RVA: 0x00033F33 File Offset: 0x00032133
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_39(GStruct88.White, 400);
		}

		// Token: 0x06004A5B RID: 19035 RVA: 0x00033F45 File Offset: 0x00032145
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.bool_1 = false;
			gclass1360_0.method_15(50, (GEnum264)0, 0);
		}

		// Token: 0x04003768 RID: 14184
		public static readonly GClass1349.GClass1350 instance = new GClass1349.GClass1350();

		// Token: 0x04003769 RID: 14185
		public static Action<GClass1360> action;

		// Token: 0x0400376A RID: 14186
		public static Action<GClass1360> action2;
	}

	// Token: 0x02000A7D RID: 2685
	public sealed class GClass1351
	{
		// Token: 0x0400376B RID: 14187
		public string string_0;
	}
}
