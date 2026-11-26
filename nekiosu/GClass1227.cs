using System;
using System.Collections.Generic;

// Token: 0x020008C8 RID: 2248
public sealed class GClass1227
{
	// Token: 0x06004081 RID: 16513 RVA: 0x001A14FC File Offset: 0x0019F6FC
	public GClass1227(GClass1215 gclass1215_1, EventHandler eventHandler_0)
	{
		this.gclass1215_0 = gclass1215_1;
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.1f, true, new GStruct88(8, 8, 8, 191), null);
		this.gclass1360_0.float_3 = 0.01f;
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.gstruct84_2 = new GStruct84(140f, 40f);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.method_2(eventHandler_0);
		this.gclass1360_0.bool_2 = true;
		this.gclass1360_0.method_34(new EventHandler(this.method_1));
		this.gclass1360_0.method_36(new EventHandler(this.method_0));
		this.gclass1360_0.object_0 = this.gclass1215_0;
		this.list_0.Add(this.gclass1360_0);
		this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)8, GEnum275.TopRight, (GEnum263)0, GStruct84.Zero, 0.11f, true, GClass651.gstruct88_1, null);
		this.gclass1360_1.float_3 = 0f;
		this.gclass1360_1.float_2 = 1.6f;
		this.gclass1360_1.gstruct84_2 = new GStruct84(4f, 40f);
		this.list_0.Add(this.gclass1360_1);
		this.gclass1369_0 = new GClass1369(gclass1215_1.genum265_0, 18f, new GStruct84(20f, 20f))
		{
			gstruct88_0 = new GStruct88(153, 153, 153)
		};
		this.list_0.Add(this.gclass1369_0);
		this.gclass1367_0 = new GClass1367(gclass1215_1.string_0, 14f, new GStruct84(45f, 20f), 0.5f, true, GStruct88.White)
		{
			genum275_0 = GEnum275.CentreLeft
		};
		this.list_0.Add(this.gclass1367_0);
	}

	// Token: 0x06004082 RID: 16514 RVA: 0x0002E150 File Offset: 0x0002C350
	private void method_0(object sender, EventArgs e)
	{
		if (!this.bool_0)
		{
			this.gclass1369_0.method_38(new GStruct88(153, 153, 153), 100, false, (GEnum264)0);
		}
	}

	// Token: 0x06004083 RID: 16515 RVA: 0x0002E17E File Offset: 0x0002C37E
	private void method_1(object sender, EventArgs e)
	{
		this.gclass1369_0.method_38(GStruct88.White, 100, false, (GEnum264)0);
	}

	// Token: 0x06004084 RID: 16516 RVA: 0x001A1704 File Offset: 0x0019F904
	internal void method_2(GStruct84 gstruct84_0)
	{
		foreach (GClass1360 gclass in this.list_0)
		{
			gclass.method_17(new GStruct84(gclass.gstruct84_0.X + gstruct84_0.X, gclass.gstruct84_0.Y + gstruct84_0.Y), 0);
		}
	}

	// Token: 0x06004085 RID: 16517 RVA: 0x0002E195 File Offset: 0x0002C395
	internal void method_3()
	{
		this.gclass1369_0.method_23(0.2f, 100, (GEnum264)0);
		this.gclass1367_0.method_23(0.2f, 100, (GEnum264)0);
	}

	// Token: 0x06004086 RID: 16518 RVA: 0x0002E1BD File Offset: 0x0002C3BD
	internal void method_4()
	{
		this.gclass1369_0.FadeIn(100, (GEnum264)0, 0);
		this.gclass1367_0.FadeIn(100, (GEnum264)0, 0);
	}

	// Token: 0x06004087 RID: 16519 RVA: 0x001A1784 File Offset: 0x0019F984
	internal void method_5(bool bool_1)
	{
		if (this.bool_0 != bool_1)
		{
			this.bool_0 = bool_1;
			if (this.bool_0)
			{
				this.gclass1360_0.FadeIn(100, (GEnum264)0, 0);
				this.gclass1360_1.FadeIn(300, (GEnum264)7, 0);
				this.method_1(null, null);
				return;
			}
			this.gclass1360_0.method_23(0.01f, 300, (GEnum264)0);
			this.gclass1360_1.method_15(300, (GEnum264)7, 0);
			this.method_0(null, null);
		}
	}

	// Token: 0x04002F2B RID: 12075
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04002F2C RID: 12076
	internal GClass1215 gclass1215_0;

	// Token: 0x04002F2D RID: 12077
	private GClass1360 gclass1360_0;

	// Token: 0x04002F2E RID: 12078
	private GClass1360 gclass1360_1;

	// Token: 0x04002F2F RID: 12079
	private GClass1369 gclass1369_0;

	// Token: 0x04002F30 RID: 12080
	private GClass1367 gclass1367_0;

	// Token: 0x04002F31 RID: 12081
	private bool bool_0;
}
