using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000B01 RID: 2817
public sealed class GClass1447 : IDisposable
{
	// Token: 0x06004E5B RID: 20059 RVA: 0x001F7550 File Offset: 0x001F5750
	internal GClass1447(GClass1448 gclass1448_1, GClass1405 gclass1405_1, GStruct84 gstruct84_2, GStruct84 gstruct84_3, bool bool_2)
	{
		this.gstruct84_0 = gstruct84_2;
		this.gstruct84_1 = gstruct84_3;
		this.gclass1448_0 = gclass1448_1;
		this.gclass1405_0 = gclass1405_1;
		this.bool_0 = bool_2;
		this.bool_1 = false;
		GStruct88 gstruct88_ = bool_2 ? this.gstruct88_2 : this.gstruct88_0;
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("opaque-white", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(gstruct84_3.X, gstruct84_3.Y), 0.99f, true, GStruct88.TransparentBlack, null);
		this.gclass1360_0.gstruct84_2 = new GStruct84(gstruct84_2.X / 16f, gstruct84_2.Y / 16f);
		this.gclass1360_0.list_2 = new List<GClass1413>();
		this.gclass1360_0.list_2.Add(new GClass1413(gstruct88_, this.gstruct88_1, 0, 10));
		this.gclass1360_0.list_3 = new List<GClass1413>();
		this.gclass1360_0.list_3.Add(new GClass1413(this.gstruct88_1, gstruct88_, 0, 100));
		this.gclass1360_0.method_2(new EventHandler(this.method_1));
		this.gclass1405_0.method_11(this.gclass1360_0);
	}

	// Token: 0x06004E5C RID: 20060 RVA: 0x001F76D8 File Offset: 0x001F58D8
	internal void Show(int int_1)
	{
		if (this.bool_1)
		{
			return;
		}
		GStruct88 gstruct = this.bool_0 ? this.gstruct88_2 : this.gstruct88_0;
		foreach (GClass1360 gclass in this.list_0)
		{
			gclass.list_0.Clear();
			gclass.FadeIn(200, (GEnum264)0, 0);
		}
		this.gclass1360_0.list_0.Clear();
		this.gclass1360_0.method_38(gstruct, 0, false, (GEnum264)0);
		this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, (float)gstruct.A / 255f, GClass1187.int_2 + int_1, GClass1187.int_2 + int_1 + 200, (GEnum264)0));
		this.gclass1360_0.bool_3 = true;
		this.gclass1360_0.bool_1 = true;
		this.bool_1 = true;
	}

	// Token: 0x06004E5D RID: 20061 RVA: 0x001F77D8 File Offset: 0x001F59D8
	internal void Hide()
	{
		if (!this.bool_1)
		{
			return;
		}
		foreach (GClass1360 gclass in this.list_0)
		{
			gclass.list_0.Clear();
			gclass.method_15(100, (GEnum264)0, 0);
		}
		this.gclass1360_0.bool_1 = false;
		this.gclass1360_0.list_0.Clear();
		this.gclass1360_0.method_15(100, (GEnum264)0, 0);
		this.bool_1 = false;
	}

	// Token: 0x06004E5E RID: 20062 RVA: 0x001F7874 File Offset: 0x001F5A74
	internal void method_0(EventHandler eventHandler_1)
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

	// Token: 0x06004E5F RID: 20063 RVA: 0x00036995 File Offset: 0x00034B95
	private void method_1(object sender, EventArgs e)
	{
		if (this.eventHandler_0 != null)
		{
			this.eventHandler_0(this, EventArgs.Empty);
		}
	}

	// Token: 0x06004E60 RID: 20064 RVA: 0x000369B0 File Offset: 0x00034BB0
	public void Dispose()
	{
		this.method_2(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004E61 RID: 20065 RVA: 0x001F78AC File Offset: 0x001F5AAC
	private void method_2(bool bool_2)
	{
		if (!bool_2)
		{
			return;
		}
		foreach (GClass1360 gclass in this.list_0)
		{
			this.gclass1405_0.Remove(gclass);
			gclass.Dispose();
		}
		this.gclass1405_0.Remove(this.gclass1360_0);
		this.gclass1360_0.Dispose();
	}

	// Token: 0x06004E62 RID: 20066 RVA: 0x001F792C File Offset: 0x001F5B2C
	~GClass1447()
	{
		this.method_2(false);
	}

	// Token: 0x04003A63 RID: 14947
	private GStruct84 gstruct84_0;

	// Token: 0x04003A64 RID: 14948
	private GStruct84 gstruct84_1;

	// Token: 0x04003A65 RID: 14949
	private bool bool_0;

	// Token: 0x04003A66 RID: 14950
	private bool bool_1;

	// Token: 0x04003A67 RID: 14951
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04003A68 RID: 14952
	internal GStruct88 gstruct88_0 = new GStruct88(0, 0, 0, 160);

	// Token: 0x04003A69 RID: 14953
	internal GStruct88 gstruct88_1 = new GStruct88(165, 90, 234, 230);

	// Token: 0x04003A6A RID: 14954
	internal GStruct88 gstruct88_2 = new GStruct88(0, 85, 85, 85);

	// Token: 0x04003A6B RID: 14955
	internal string string_0;

	// Token: 0x04003A6C RID: 14956
	internal int int_0;

	// Token: 0x04003A6D RID: 14957
	internal GClass1360 gclass1360_0;

	// Token: 0x04003A6E RID: 14958
	private GClass1448 gclass1448_0;

	// Token: 0x04003A6F RID: 14959
	private GClass1405 gclass1405_0;

	// Token: 0x04003A70 RID: 14960
	private EventHandler eventHandler_0;
}
