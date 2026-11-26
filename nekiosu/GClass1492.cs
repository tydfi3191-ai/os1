using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000B58 RID: 2904
public class GClass1492 : GInterface55
{
	// Token: 0x06004FFC RID: 20476 RVA: 0x00037A64 File Offset: 0x00035C64
	public GClass1492(double double_5 = 0.0)
	{
		this.double_0 = double_5;
	}

	// Token: 0x06004FFD RID: 20477 RVA: 0x00037AA0 File Offset: 0x00035CA0
	[CompilerGenerated]
	public string GetConfigurationKey()
	{
		return this.string_0;
	}

	// Token: 0x06004FFE RID: 20478 RVA: 0x00037AA8 File Offset: 0x00035CA8
	[CompilerGenerated]
	public void SetConfigurationKey(string string_1)
	{
		this.string_0 = string_1;
	}

	// Token: 0x06004FFF RID: 20479 RVA: 0x00037AB1 File Offset: 0x00035CB1
	internal double method_0()
	{
		return this.double_1;
	}

	// Token: 0x06005000 RID: 20480 RVA: 0x00037AB9 File Offset: 0x00035CB9
	internal void method_1(double double_5)
	{
		this.double_1 = double_5;
		if (this.double_1 > this.double_0)
		{
			this.double_0 = this.double_1;
		}
	}

	// Token: 0x06005001 RID: 20481 RVA: 0x00037ADC File Offset: 0x00035CDC
	internal double method_2()
	{
		return this.double_2;
	}

	// Token: 0x06005002 RID: 20482 RVA: 0x00037AE4 File Offset: 0x00035CE4
	internal void method_3(double double_5)
	{
		this.double_2 = double_5;
		if (this.double_0 > this.double_2)
		{
			this.double_0 = this.double_2;
		}
	}

	// Token: 0x06005003 RID: 20483 RVA: 0x00037B07 File Offset: 0x00035D07
	public virtual double GetValue()
	{
		return this.double_0;
	}

	// Token: 0x06005004 RID: 20484 RVA: 0x001FF71C File Offset: 0x001FD91C
	public virtual void SetValue(double double_5)
	{
		double num = double_5;
		if (num > this.method_2())
		{
			num = this.method_2();
		}
		else if (num < this.method_0())
		{
			num = this.method_0();
		}
		if (this.double_4 > 5E-324)
		{
			num = Math.Round(num / this.double_4) * this.double_4;
		}
		if (num != this.double_0)
		{
			this.double_0 = num;
			if (this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, null);
			}
		}
	}

	// Token: 0x06005005 RID: 20485 RVA: 0x00037B0F File Offset: 0x00035D0F
	public static implicit operator double(GClass1492 gclass1492_0)
	{
		if (gclass1492_0 == null)
		{
			return 0.0;
		}
		return gclass1492_0.GetValue();
	}

	// Token: 0x06005006 RID: 20486 RVA: 0x00037B24 File Offset: 0x00035D24
	public static implicit operator GClass1492(double double_5)
	{
		return new GClass1492(double_5);
	}

	// Token: 0x06005007 RID: 20487 RVA: 0x00037B2C File Offset: 0x00035D2C
	public override string ToString()
	{
		return this.double_0.ToString("0.##", GClass1187.numberFormatInfo_0);
	}

	// Token: 0x06005008 RID: 20488 RVA: 0x00037B43 File Offset: 0x00035D43
	public void ClearChangedHandlers()
	{
		this.eventHandler_0 = null;
	}

	// Token: 0x06005009 RID: 20489 RVA: 0x00037B4C File Offset: 0x00035D4C
	public bool method_4()
	{
		return Math.Abs(this.double_0 - this.double_3) < this.double_4;
	}

	// Token: 0x0600500A RID: 20490 RVA: 0x001FF798 File Offset: 0x001FD998
	[CompilerGenerated]
	public void SubscribeChanged(EventHandler eventHandler_1)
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

	// Token: 0x0600500B RID: 20491 RVA: 0x001FF7D0 File Offset: 0x001FD9D0
	[CompilerGenerated]
	public void UnsubscribeChanged(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x04003C9D RID: 15517
	private double double_0;

	// Token: 0x04003C9E RID: 15518
	private double double_1 = double.MinValue;

	// Token: 0x04003C9F RID: 15519
	private double double_2 = double.MaxValue;

	// Token: 0x04003CA0 RID: 15520
	public double double_3;

	// Token: 0x04003CA1 RID: 15521
	private string string_0;

	// Token: 0x04003CA2 RID: 15522
	public double double_4 = 0.01;

	// Token: 0x04003CA3 RID: 15523
	private EventHandler eventHandler_0;
}
