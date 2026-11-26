using System;
using System.Threading;

// Token: 0x020008AE RID: 2222
public sealed class GClass1210 : GClass1208
{
	// Token: 0x06003F97 RID: 16279 RVA: 0x0002D5C5 File Offset: 0x0002B7C5
	internal GClass1210(GEnum116 genum116_0, GClass1491 gclass1491_1, EventHandler eventHandler_2 = null) : this(GClass1311.smethod_0(genum116_0), GClass1311.smethod_0(genum116_0 + 1), gclass1491_1, eventHandler_2)
	{
		base.method_9(genum116_0.ToString());
	}

	// Token: 0x06003F98 RID: 16280 RVA: 0x0002D5F0 File Offset: 0x0002B7F0
	internal GClass1210(string string_0, string string_1, GClass1491 gclass1491_1 = null, EventHandler eventHandler_2 = null) : this(string_0, string_1, gclass1491_1 != null && gclass1491_1.method_0(), eventHandler_2)
	{
		this.gclass1491_0 = gclass1491_1;
		if (gclass1491_1 != null)
		{
			gclass1491_1.SubscribeChanged(new EventHandler(this.method_18));
		}
	}

	// Token: 0x06003F99 RID: 16281 RVA: 0x0019B6F8 File Offset: 0x001998F8
	internal GClass1210(string string_0, string string_1, bool bool_2 = false, EventHandler eventHandler_2 = null)
	{
		GClass1352 gclass = new GClass1352(string_0, 0.8f, GStruct84.Zero, 1f, bool_3, 244f);
		gclass.method_5(string_1);
		this.gclass1352_0 = gclass;
		this.gclass1352_0.method_8(delegate(object object_0, bool bool_2)
		{
			this.gclass1491_0.method_1(bool_2);
			if (this.eventHandler_1 != null)
			{
				this.eventHandler_1(this, null);
			}
		});
		if (eventHandler_2 != null)
		{
			this.method_17(eventHandler_2);
		}
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_0.list_0);
		base.method_9(string_0);
		base.method_9(string_1);
		this.method_19(string_0);
	}

	// Token: 0x06003F9A RID: 16282 RVA: 0x0019B784 File Offset: 0x00199984
	private void method_17(EventHandler eventHandler_2)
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

	// Token: 0x06003F9B RID: 16283 RVA: 0x0002D624 File Offset: 0x0002B824
	internal override bool IsDefaultValue()
	{
		GClass1491 gclass = this.gclass1491_0;
		return gclass == null || gclass.method_4();
	}

	// Token: 0x06003F9C RID: 16284 RVA: 0x0002D637 File Offset: 0x0002B837
	protected override void ResetToDefault()
	{
		this.gclass1491_0.method_1(this.gclass1491_0.bool_1);
		base.ResetToDefault();
	}

	// Token: 0x06003F9D RID: 16285 RVA: 0x0002D655 File Offset: 0x0002B855
	private void method_18(object sender, EventArgs e)
	{
		this.gclass1352_0.method_6(this.gclass1491_0.method_0());
		base.method_0();
	}

	// Token: 0x06003F9E RID: 16286 RVA: 0x0019B7BC File Offset: 0x001999BC
	internal void method_19(string string_0)
	{
		this.gclass1352_0.method_2(string_0);
		this.gclass1352_0.list_0.ForEach(new Action<GClass1360>(this.method_21));
		base.method_2(new GStruct84(20f, 0f) + this.gclass1352_0.gclass1367_0.GetTextSize());
	}

	// Token: 0x06003F9F RID: 16287 RVA: 0x0002D673 File Offset: 0x0002B873
	public override void Dispose()
	{
		base.Dispose();
		if (this.gclass1491_0 != null)
		{
			this.gclass1491_0.UnsubscribeChanged(new EventHandler(this.method_18));
		}
	}

	// Token: 0x06003FA0 RID: 16288 RVA: 0x0002D69A File Offset: 0x0002B89A
	internal void method_20(bool bool_2)
	{
		this.gclass1352_0.method_1(bool_2);
	}

	// Token: 0x06003FA1 RID: 16289 RVA: 0x0002D6A8 File Offset: 0x0002B8A8
	private void method_21(GClass1360 gclass1360_1)
	{
		gclass1360_1.gstruct84_1 = gclass1360_1.gstruct84_0 + new GStruct84(0f, -8f + this.gclass1352_0.gclass1367_0.GetTextSize().Y / 2f);
	}

	// Token: 0x04002E85 RID: 11909
	private GClass1491 gclass1491_0;

	// Token: 0x04002E86 RID: 11910
	private EventHandler eventHandler_1;

	// Token: 0x04002E87 RID: 11911
	internal GClass1352 gclass1352_0;
}
