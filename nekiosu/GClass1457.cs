using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000B16 RID: 2838
public class GClass1457
{
	// Token: 0x06004ED1 RID: 20177 RVA: 0x001F9AB4 File Offset: 0x001F7CB4
	internal GClass1457(string string_0, object object_1, GStruct84 gstruct84_0, float float_0, bool bool_1, bool bool_2, GClass1413 gclass1413_0, float float_1 = 1f)
	{
		this.gclass1360_0 = new GClass1360(bool_2 ? GClass1422.smethod_1("selection-tab", (GEnum199)7, null) : GClass1422.smethod_1("selection-tab", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, float_0, true, gclass1413_0.gstruct88_0, null);
		if (bool_1)
		{
			this.gclass1360_0.method_42(true);
		}
		this.gclass1360_0.gclass1413_1 = gclass1413_0;
		this.gclass1360_0.method_34(new EventHandler(GClass1457.GClass1460.tabButtonCallbacks.method_0));
		this.gclass1360_0.gstruct84_5 = new GStruct84(70f, 12f);
		this.gclass1360_0.object_0 = this;
		this.object_0 = (object_1 ?? this);
		int num = (int)(13f / float_1);
		if (!string.IsNullOrEmpty(string_0))
		{
			string_0 = ((string_0.Length > num) ? (string_0.Remove(num) + "..") : string_0);
			this.gclass1360_0.bool_1 = true;
			this.gclass1360_0.method_2(new EventHandler(this.method_1));
		}
		else
		{
			this.gclass1360_0.gstruct88_0 = new GStruct88(160, 8, 42);
		}
		this.gclass1367_0 = new GClass1367(string_0, 12f * float_1, gstruct84_0, new GStruct84(82f, 12f) * float_1, float_0 + 0.0001f, true, GStruct88.White, false);
		this.gclass1367_0.method_53(true);
		this.gclass1367_0.method_62(true);
		this.gclass1367_0.genum275_0 = GEnum275.Centre;
		this.gclass1367_0.genum270_0 = (GEnum270)2;
		this.list_0.Add(this.gclass1360_0);
		this.list_0.Add(this.gclass1367_0);
	}

	// Token: 0x06004ED2 RID: 20178 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool IsSelectable()
	{
		return true;
	}

	// Token: 0x06004ED3 RID: 20179 RVA: 0x001F9C70 File Offset: 0x001F7E70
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

	// Token: 0x06004ED4 RID: 20180 RVA: 0x00036EEC File Offset: 0x000350EC
	protected void method_1(object sender, EventArgs e)
	{
		if (this.eventHandler_0 != null)
		{
			this.eventHandler_0(this, null);
		}
	}

	// Token: 0x04003AC4 RID: 15044
	internal GClass1360 gclass1360_0;

	// Token: 0x04003AC5 RID: 15045
	internal GClass1367 gclass1367_0;

	// Token: 0x04003AC6 RID: 15046
	internal object object_0;

	// Token: 0x04003AC7 RID: 15047
	internal List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04003AC8 RID: 15048
	internal bool bool_0;

	// Token: 0x04003AC9 RID: 15049
	private EventHandler eventHandler_0;

	// Token: 0x02000B17 RID: 2839
	[Serializable]
	public sealed class GClass1460
	{
		// Token: 0x06004ED5 RID: 20181 RVA: 0x000C8C74 File Offset: 0x000C6E74
		internal void method_0(object sender, EventArgs e)
		{
			GClass1519.smethod_19(null, "click-short", 1f, false);
		}

		// Token: 0x04003ACA RID: 15050
		public static readonly GClass1457.GClass1460 tabButtonCallbacks = new GClass1457.GClass1460();

		// Token: 0x04003ACB RID: 15051
		public static EventHandler eventHandler;
	}
}
