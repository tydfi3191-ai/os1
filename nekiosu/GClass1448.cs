using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000B02 RID: 2818
public sealed class GClass1448 : IDisposable
{
	// Token: 0x06004E63 RID: 20067 RVA: 0x000369BF File Offset: 0x00034BBF
	internal GClass1448(GClass1405 gclass1405_1) : this(gclass1405_1, new List<GClass1447>())
	{
	}

	// Token: 0x06004E64 RID: 20068 RVA: 0x000369CD File Offset: 0x00034BCD
	internal GClass1448(GClass1405 gclass1405_1, List<GClass1447> list_1)
	{
		this.list_0 = list_1;
		this.gclass1405_0 = gclass1405_1;
		this.bool_0 = false;
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.OnClick), GEnum192.Default, (GEnum193)0);
	}

	// Token: 0x06004E65 RID: 20069 RVA: 0x000369FE File Offset: 0x00034BFE
	internal void method_0()
	{
		if (this.method_1())
		{
			this.Hide();
			return;
		}
		this.Show();
	}

	// Token: 0x06004E66 RID: 20070 RVA: 0x001F795C File Offset: 0x001F5B5C
	internal void Show()
	{
		this.bool_0 = true;
		this.bool_1 = true;
		int num = 0;
		foreach (GClass1447 gclass in this.list_0)
		{
			gclass.Show(num);
			num += 20;
		}
	}

	// Token: 0x06004E67 RID: 20071 RVA: 0x001F79C4 File Offset: 0x001F5BC4
	internal void Hide()
	{
		this.bool_0 = false;
		foreach (GClass1447 gclass in this.list_0)
		{
			gclass.Hide();
		}
	}

	// Token: 0x06004E68 RID: 20072 RVA: 0x00036A15 File Offset: 0x00034C15
	internal bool method_1()
	{
		return this.bool_0;
	}

	// Token: 0x06004E69 RID: 20073 RVA: 0x001F7A1C File Offset: 0x001F5C1C
	internal void method_2()
	{
		foreach (GClass1447 gclass in this.list_0)
		{
			gclass.Dispose();
		}
		this.list_0.Clear();
	}

	// Token: 0x06004E6A RID: 20074 RVA: 0x001F7A78 File Offset: 0x001F5C78
	internal void method_3(EventHandler eventHandler_1)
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

	// Token: 0x06004E6B RID: 20075 RVA: 0x00036A1D File Offset: 0x00034C1D
	private bool OnClick(object object_0, EventArgs eventArgs_0)
	{
		if (this.method_1() && !this.bool_1)
		{
			this.Hide();
			if (this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, EventArgs.Empty);
			}
			return true;
		}
		this.bool_1 = false;
		return false;
	}

	// Token: 0x06004E6C RID: 20076 RVA: 0x00036A58 File Offset: 0x00034C58
	public void Dispose()
	{
		this.method_2();
	}

	// Token: 0x04003A71 RID: 14961
	internal List<GClass1447> list_0;

	// Token: 0x04003A72 RID: 14962
	private GClass1405 gclass1405_0;

	// Token: 0x04003A73 RID: 14963
	private bool bool_0;

	// Token: 0x04003A74 RID: 14964
	private bool bool_1;

	// Token: 0x04003A75 RID: 14965
	private EventHandler eventHandler_0;
}
