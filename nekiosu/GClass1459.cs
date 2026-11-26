using System;
using System.Threading;

// Token: 0x02000B14 RID: 2836
public sealed class GClass1459 : GClass1457
{
	// Token: 0x06004EC3 RID: 20163 RVA: 0x001F96BC File Offset: 0x001F78BC
	internal GClass1459(string string_0, object object_1, GStruct84 gstruct84_0, float float_0, bool bool_2, bool bool_3, GClass1413 gclass1413_0, bool bool_4) : base(string_0, object_1, gstruct84_0, float_0, bool_2, bool_3, gclass1413_0, 1f)
	{
		this.bool_1 = bool_4;
		if (bool_4)
		{
			this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("selection-tab-close", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, float_0 + 0.0002f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 1), null);
			this.gclass1360_1.gstruct84_5 = new GStruct84(-49f, 8f);
			this.gclass1360_1.object_0 = this;
			this.list_0.Add(this.gclass1360_1);
			this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("selection-tab-close", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, float_0 + 0.0002f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 1), null);
			this.gclass1360_2.gstruct84_5 = new GStruct84(-49f, 8f);
			this.gclass1360_2.bool_1 = true;
			this.gclass1360_2.method_2(new EventHandler(this.method_5));
			this.gclass1360_2.object_0 = this;
			this.gclass1360_2.float_4 = -10f;
			this.gclass1360_2.method_34(new EventHandler(this.method_6));
			this.gclass1360_2.method_36(new EventHandler(this.method_7));
			this.list_0.Add(this.gclass1360_2);
			this.gclass1360_0.method_34(new EventHandler(this.method_3));
			this.gclass1360_0.method_36(new EventHandler(this.method_2));
		}
	}

	// Token: 0x06004EC4 RID: 20164 RVA: 0x00036DD1 File Offset: 0x00034FD1
	private void method_2(object sender, EventArgs e)
	{
		this.gclass1360_1.gstruct88_0 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 1);
		this.gclass1360_1.float_3 = 0.01f;
	}

	// Token: 0x06004EC5 RID: 20165 RVA: 0x00036E03 File Offset: 0x00035003
	private void method_3(object sender, EventArgs e)
	{
		this.gclass1360_1.gstruct88_0 = GStruct88.White;
		this.gclass1360_1.float_3 = 0.4f;
	}

	// Token: 0x06004EC6 RID: 20166 RVA: 0x001F9860 File Offset: 0x001F7A60
	internal void method_4(EventHandler eventHandler_2)
	{
		EventHandler eventHandler = this.eventHandler_1;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_2);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004EC7 RID: 20167 RVA: 0x001F9898 File Offset: 0x001F7A98
	private void method_5(object sender, EventArgs e)
	{
		GClass1519.smethod_19(null, "click-close", 1f, false);
		if (this.eventHandler_1 != null)
		{
			this.eventHandler_1(this, null);
		}
	}

	// Token: 0x06004EC8 RID: 20168 RVA: 0x00036E25 File Offset: 0x00035025
	private void method_6(object sender, EventArgs e)
	{
		this.gclass1360_2.float_3 = this.gclass1360_0.float_3;
		this.gclass1360_2.gstruct88_0 = GStruct88.White;
	}

	// Token: 0x06004EC9 RID: 20169 RVA: 0x00036E4D File Offset: 0x0003504D
	private void method_7(object sender, EventArgs e)
	{
		this.gclass1360_2.float_3 = this.gclass1360_0.float_3 * 0.01f;
		this.gclass1360_2.gstruct88_0 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 1);
	}

	// Token: 0x04003ABB RID: 15035
	internal GClass1360 gclass1360_1;

	// Token: 0x04003ABC RID: 15036
	internal GClass1360 gclass1360_2;

	// Token: 0x04003ABD RID: 15037
	internal bool bool_1;

	// Token: 0x04003ABE RID: 15038
	private EventHandler eventHandler_1;
}
