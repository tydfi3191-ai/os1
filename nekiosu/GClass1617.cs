using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000C78 RID: 3192
[ComVisible(false)]
[SuppressUnmanagedCodeSecurity]
public abstract class GClass1617 : IDisposable
{
	// Token: 0x0600552A RID: 21802 RVA: 0x0021615C File Offset: 0x0021435C
	public GClass1617()
	{
		this.int_0 = 16;
		this.int_5 = 44100;
		this.int_4 = 2;
		this.gclass1621_0 = new GClass1621();
		this.intptr_0 = IntPtr.Zero;
		this.gdelegate140_0 = new GDelegate140(this.ProcessAudio);
		if (GClass1627.BASS_GetConfig((GEnum281)9) == 1)
		{
			this.int_0 = 32;
		}
	}

	// Token: 0x0600552B RID: 21803 RVA: 0x0003A86B File Offset: 0x00038A6B
	public GClass1617(int int_6, int int_7, IntPtr intptr_1) : this()
	{
		this.int_1 = int_6;
		this.int_3 = int_7;
		this.intptr_0 = intptr_1;
		this.method_1(int_6);
		this.method_2();
	}

	// Token: 0x0600552C RID: 21804 RVA: 0x0003A896 File Offset: 0x00038A96
	public void Dispose()
	{
		this.method_0(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600552D RID: 21805 RVA: 0x002161C4 File Offset: 0x002143C4
	private void method_0(bool bool_2)
	{
		if (!this.bool_1)
		{
			try
			{
				this.method_3();
			}
			catch
			{
			}
		}
		this.bool_1 = true;
	}

	// Token: 0x0600552E RID: 21806
	public abstract void ProcessAudio(int int_6, int int_7, IntPtr intptr_1, int int_8, IntPtr intptr_2);

	// Token: 0x0600552F RID: 21807 RVA: 0x002161FC File Offset: 0x002143FC
	~GClass1617()
	{
		this.method_0(false);
	}

	// Token: 0x06005530 RID: 21808 RVA: 0x0021622C File Offset: 0x0021442C
	private void method_1(int int_6)
	{
		if (int_6 != 0)
		{
			if (!GClass1627.smethod_1(int_6, this.gclass1621_0))
			{
				throw new ArgumentException("Invalid channel: " + Enum.GetName(typeof(GEnum111), GClass1627.BASS_ErrorGetCode()));
			}
			this.int_5 = this.gclass1621_0.int_1;
			this.int_4 = this.gclass1621_0.int_0;
			if ((this.gclass1621_0.genum286_0 & (GEnum286)2) != (GEnum286)0)
			{
				this.int_4 = 1;
			}
			this.int_0 = 16;
			bool flag = GClass1627.BASS_GetConfig((GEnum281)9) == 1;
			if ((this.gclass1621_0.genum286_0 & (GEnum286)256) > (GEnum286)0 || flag)
			{
				this.int_0 = 32;
				return;
			}
			if ((this.gclass1621_0.genum286_0 & (GEnum286)1) != (GEnum286)0)
			{
				this.int_0 = 8;
			}
		}
	}

	// Token: 0x06005531 RID: 21809 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void OnStateChanged()
	{
	}

	// Token: 0x06005532 RID: 21810 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void OnChannelChanged()
	{
	}

	// Token: 0x06005533 RID: 21811 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void OnAttached()
	{
	}

	// Token: 0x06005534 RID: 21812 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void OnDetached()
	{
	}

	// Token: 0x06005535 RID: 21813 RVA: 0x0003A8A5 File Offset: 0x00038AA5
	public bool method_2()
	{
		if (this.method_9())
		{
			return true;
		}
		this.int_2 = GClass1627.BASS_ChannelSetDSP(this.int_1, this.gdelegate140_0, this.intptr_0, this.int_3);
		this.OnAttached();
		return this.int_2 != 0;
	}

	// Token: 0x06005536 RID: 21814 RVA: 0x0003A8E3 File Offset: 0x00038AE3
	public bool method_3()
	{
		bool result = GClass1627.BASS_ChannelRemoveDSP(this.int_1, this.int_2);
		this.int_2 = 0;
		this.OnDetached();
		return result;
	}

	// Token: 0x06005537 RID: 21815
	public abstract override string ToString();

	// Token: 0x06005538 RID: 21816 RVA: 0x0003A903 File Offset: 0x00038B03
	public int method_4()
	{
		return this.int_0;
	}

	// Token: 0x06005539 RID: 21817 RVA: 0x0003A90B File Offset: 0x00038B0B
	public int method_5()
	{
		return this.int_1;
	}

	// Token: 0x0600553A RID: 21818 RVA: 0x0003A913 File Offset: 0x00038B13
	public GClass1621 method_6()
	{
		return this.gclass1621_0;
	}

	// Token: 0x0600553B RID: 21819 RVA: 0x0003A91B File Offset: 0x00038B1B
	public int method_7()
	{
		return this.int_4;
	}

	// Token: 0x0600553C RID: 21820 RVA: 0x0003A923 File Offset: 0x00038B23
	public int method_8()
	{
		return this.int_5;
	}

	// Token: 0x0600553D RID: 21821 RVA: 0x0003A92B File Offset: 0x00038B2B
	public bool method_9()
	{
		if (this.int_2 == 0 || this.int_1 == 0)
		{
			return false;
		}
		if (GClass1627.BASS_ChannelFlags(this.int_1, (GEnum286)0, (GEnum286)0) == (GEnum286)(-1))
		{
			this.int_2 = 0;
			this.int_1 = 0;
			return false;
		}
		return true;
	}

	// Token: 0x0600553E RID: 21822 RVA: 0x0003A960 File Offset: 0x00038B60
	public bool method_10()
	{
		return this.bool_0;
	}

	// Token: 0x0400433F RID: 17215
	private int int_0;

	// Token: 0x04004340 RID: 17216
	private bool bool_0;

	// Token: 0x04004341 RID: 17217
	private int int_1;

	// Token: 0x04004342 RID: 17218
	private GClass1621 gclass1621_0;

	// Token: 0x04004343 RID: 17219
	private int int_2;

	// Token: 0x04004344 RID: 17220
	private int int_3;

	// Token: 0x04004345 RID: 17221
	private GDelegate140 gdelegate140_0;

	// Token: 0x04004346 RID: 17222
	private int int_4;

	// Token: 0x04004347 RID: 17223
	private int int_5;

	// Token: 0x04004348 RID: 17224
	private IntPtr intptr_0;

	// Token: 0x04004349 RID: 17225
	private bool bool_1;
}
