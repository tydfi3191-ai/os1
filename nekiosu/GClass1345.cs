using System;
using System.Collections.Generic;

// Token: 0x02000A72 RID: 2674
public sealed class GClass1345
{
	// Token: 0x06004A29 RID: 18985 RVA: 0x001E1034 File Offset: 0x001DF234
	public GClass1345(EventHandler eventHandler_1, bool bool_1 = true, bool bool_2 = false)
	{
		this.eventHandler_0 = eventHandler_1;
		GClass1380[] array = null;
		if (bool_1)
		{
			array = GClass1422.smethod_4("menu-back", (GEnum199)3, true);
		}
		if (array != null && array.Length != 0)
		{
			this.gclass1362_1 = new GClass1362(array, (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84(0f, 480f), 0.9f, true, GStruct88.White);
			this.gclass1362_1.method_60();
			this.gclass1362_1.bool_13 = true;
			this.list_0.Add(this.gclass1362_1);
			this.gclass1362_0 = new GClass1362(array, (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84(0f, 480f), 0.91f, true, GStruct88.White);
			if (bool_2)
			{
				this.gclass1362_0.method_23(0f, 0, (GEnum264)0);
			}
			this.gclass1362_0.float_3 = 0.01f;
			this.gclass1362_0.method_60();
			this.gclass1362_0.method_2(new EventHandler(this.OnClick));
			this.gclass1362_0.method_34(delegate(object sender, EventArgs e)
			{
				if (GClass1187.gclass1187_0.method_1())
				{
					GClass1519.smethod_26(new string[]
					{
						"back-button-hover",
						"menuclick"
					});
				}
			});
			this.gclass1362_0.bool_1 = true;
			this.gclass1362_0.bool_13 = true;
			this.gclass1362_0.bool_7 = true;
			this.gclass1362_0.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.003921569f, 0.4f, 0, 250, (GEnum264)0);
			this.list_0.Add(this.gclass1362_0);
			return;
		}
		List<GClass1360> list = this.list_0;
		GClass1367 gclass = new GClass1367(GClass1311.smethod_0(GEnum116.General_Back).ToLower(), 15f, new GStruct84(0f, 21f), 0.91f, true, GStruct88.White)
		{
			genum196_0 = (GEnum196)12,
			genum275_0 = GEnum275.Centre,
			bool_13 = true
		};
		GClass1367 item = gclass;
		this.gclass1367_0 = gclass;
		list.Add(item);
		float x = this.gclass1367_0.GetTextSize().X;
		if (x > 38f)
		{
			this.float_0 = x - 38f;
		}
		List<GClass1360> list2 = this.list_0;
		GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("back-button-layer", (GEnum199)1, null), (GEnum196)12, GEnum275.BottomRight, (GEnum263)0, new GStruct84(0f, 0f), 0.91f, true, this.gstruct88_0, null);
		gclass2.bool_13 = true;
		GClass1360 item2 = gclass2;
		this.gclass1360_0 = gclass2;
		list2.Add(item2);
		List<GClass1360> list3 = this.list_0;
		GClass1369 gclass3 = new GClass1369(GEnum265.chevron_circle_left, 18f, new GStruct84(0f, 21f));
		gclass3.float_0 = 0.92f;
		gclass3.genum196_0 = (GEnum196)12;
		GClass1369 item3 = gclass3;
		this.gclass1369_0 = gclass3;
		list3.Add(item3);
		this.gclass1369_0.method_28(delegate
		{
			if (GClass1519.bool_12)
			{
				this.gclass1369_0.float_2 = (this.bool_0 ? 1.5f : 0.9f);
				GClass1413 gclass5 = this.gclass1369_0.method_24(1f, (int)GClass1519.smethod_75() * 3, (GEnum264)25);
				if (gclass5 != null)
				{
					gclass5.int_0 -= (int)GClass1519.smethod_75() / 4;
					gclass5.int_1 -= (int)GClass1519.smethod_75() / 4;
				}
			}
		});
		List<GClass1360> list4 = this.list_0;
		GClass1360 gclass4 = new GClass1360(GClass1422.smethod_1("back-button-layer", (GEnum199)1, null), (GEnum196)12, GEnum275.BottomRight, (GEnum263)0, new GStruct84(0f, 0f), 0.9f, true, this.gstruct88_0, null);
		gclass4.bool_1 = true;
		gclass4.bool_13 = true;
		item2 = gclass4;
		this.gclass1360_1 = gclass4;
		list4.Add(item2);
		this.gclass1360_1.method_2(new EventHandler(this.method_3));
		this.gclass1360_1.method_34(new EventHandler(this.method_4));
		this.gclass1360_1.method_34(delegate(object sender, EventArgs e)
		{
			if (GClass1187.gclass1187_0.method_1())
			{
				GClass1519.smethod_26(new string[]
				{
					"back-button-hover",
					"menuclick"
				});
			}
		});
		this.gclass1360_1.method_36(new EventHandler(this.method_5));
		this.method_1((GEnum264)25, 0);
	}

	// Token: 0x06004A2A RID: 18986 RVA: 0x001E13E4 File Offset: 0x001DF5E4
	private void method_0(GEnum264 genum264_0, int int_0)
	{
		this.bool_0 = true;
		this.gclass1360_0.method_18(new GStruct84(40f, this.gclass1360_0.gstruct84_1.Y), int_0, genum264_0);
		this.gclass1369_0.method_18(new GStruct84(16.666666f, this.gclass1369_0.gstruct84_1.Y), int_0, genum264_0);
		this.gclass1360_1.method_18(new GStruct84(86f + this.float_0, this.gclass1360_1.gstruct84_1.Y), int_0, genum264_0);
		this.gclass1367_0.method_18(new GStruct84((86f + this.float_0 - 40f) / 2.4f + 40f, this.gclass1367_0.gstruct84_1.Y), int_0, genum264_0);
		this.gclass1360_0.method_38(this.gstruct88_1, int_0, false, genum264_0);
	}

	// Token: 0x06004A2B RID: 18987 RVA: 0x001E14D0 File Offset: 0x001DF6D0
	private void method_1(GEnum264 genum264_0, int int_0)
	{
		this.bool_0 = false;
		this.gclass1360_0.method_18(new GStruct84(22f, this.gclass1360_0.gstruct84_1.Y), int_0, genum264_0);
		this.gclass1369_0.method_18(new GStruct84(9.166666f, this.gclass1369_0.gstruct84_1.Y), int_0, genum264_0);
		this.gclass1360_1.method_18(new GStruct84(60f + this.float_0, this.gclass1360_1.gstruct84_1.Y), int_0, genum264_0);
		this.gclass1367_0.method_18(new GStruct84((60f + this.float_0 - 22f) / 2.4f + 22f, this.gclass1367_0.gstruct84_1.Y), int_0, genum264_0);
		this.gclass1360_0.method_38(this.gstruct88_0, int_0, false, genum264_0);
	}

	// Token: 0x06004A2C RID: 18988 RVA: 0x00033D85 File Offset: 0x00031F85
	private void OnClick(object sender, EventArgs e)
	{
		this.method_2();
	}

	// Token: 0x06004A2D RID: 18989 RVA: 0x00033D8D File Offset: 0x00031F8D
	internal void method_2()
	{
		GClass1519.smethod_26(new string[]
		{
			"back-button-click",
			"menuback"
		});
		EventHandler eventHandler = this.eventHandler_0;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, null);
	}

	// Token: 0x06004A2E RID: 18990 RVA: 0x00033DBD File Offset: 0x00031FBD
	private void method_3(object sender, EventArgs e)
	{
		this.OnClick(this, null);
		this.method_1((GEnum264)31, 400);
	}

	// Token: 0x06004A2F RID: 18991 RVA: 0x00033DD4 File Offset: 0x00031FD4
	private void method_4(object sender, EventArgs e)
	{
		this.method_0((GEnum264)25, 600);
	}

	// Token: 0x06004A30 RID: 18992 RVA: 0x00033DE3 File Offset: 0x00031FE3
	private void method_5(object sender, EventArgs e)
	{
		this.method_1((GEnum264)25, 600);
	}

	// Token: 0x0400373D RID: 14141
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x0400373E RID: 14142
	private float float_0;

	// Token: 0x0400373F RID: 14143
	private GStruct88 gstruct88_0 = new GStruct88(238, 51, 153);

	// Token: 0x04003740 RID: 14144
	private GStruct88 gstruct88_1 = new GStruct88(187, 17, 119);

	// Token: 0x04003741 RID: 14145
	private GClass1367 gclass1367_0;

	// Token: 0x04003742 RID: 14146
	private GClass1369 gclass1369_0;

	// Token: 0x04003743 RID: 14147
	private GClass1360 gclass1360_0;

	// Token: 0x04003744 RID: 14148
	private GClass1360 gclass1360_1;

	// Token: 0x04003745 RID: 14149
	private GClass1362 gclass1362_0;

	// Token: 0x04003746 RID: 14150
	private GClass1362 gclass1362_1;

	// Token: 0x04003747 RID: 14151
	private EventHandler eventHandler_0;

	// Token: 0x04003748 RID: 14152
	private bool bool_0;
}
