using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000CA3 RID: 3235
[ComVisible(false)]
[SuppressUnmanagedCodeSecurity]
public sealed class GClass1618 : GClass1617
{
	// Token: 0x0600564A RID: 22090 RVA: 0x00217658 File Offset: 0x00215858
	public GClass1618()
	{
		this.int_8 = 500;
		this.bool_2 = true;
		this.genum286_0 = (GEnum286)2097152;
		this.method_11(GClass1627.BASS_GetConfig((GEnum281)0));
		this.gdelegate149_0 = new GDelegate149(this.method_13);
	}

	// Token: 0x0600564B RID: 22091 RVA: 0x002176A8 File Offset: 0x002158A8
	public GClass1618(int int_11, int int_12) : base(int_11, int_12, IntPtr.Zero)
	{
		this.int_8 = 500;
		this.bool_2 = true;
		this.genum286_0 = (GEnum286)2097152;
		this.method_11(GClass1627.BASS_GetConfig((GEnum281)0));
		this.gdelegate149_0 = new GDelegate149(this.method_13);
	}

	// Token: 0x0600564C RID: 22092 RVA: 0x00217700 File Offset: 0x00215900
	public void method_11(int int_11)
	{
		if (int_11 > 5000)
		{
			this.int_8 = 5000;
		}
		else if (int_11 < 1)
		{
			this.int_8 = 1;
		}
		else
		{
			this.int_8 = int_11;
		}
		this.OnDetached();
		if ((base.method_6().genum286_0 & (GEnum286)256) != (GEnum286)0)
		{
			this.int_6 = (int)GClass1627.BASS_ChannelSeconds2Bytes(base.method_5(), (double)this.int_8 / 1000.0);
		}
		else if ((base.method_6().genum286_0 & (GEnum286)1) != (GEnum286)0 && base.method_4() == 32)
		{
			this.int_6 = (int)GClass1627.BASS_ChannelSeconds2Bytes(base.method_5(), (double)this.int_8 / 1000.0) * 4;
		}
		else if (base.method_4() == 32)
		{
			this.int_6 = (int)GClass1627.BASS_ChannelSeconds2Bytes(base.method_5(), (double)this.int_8 / 1000.0) * 2;
		}
		if (base.method_9())
		{
			this.OnAttached();
		}
	}

	// Token: 0x0600564D RID: 22093 RVA: 0x0003AC21 File Offset: 0x00038E21
	public int method_12()
	{
		return this.int_10;
	}

	// Token: 0x0600564E RID: 22094 RVA: 0x002177F4 File Offset: 0x002159F4
	private int method_13(int int_11, IntPtr intptr_1, int int_12, IntPtr intptr_2)
	{
		if (base.method_10())
		{
			return 0;
		}
		GClass1618 obj;
		if (this.method_12() != 0)
		{
			int num = GClass1627.BASS_ChannelGetData(this.method_12(), IntPtr.Zero, 0);
			num = (int)GClass1627.BASS_ChannelSeconds2Bytes(int_11, GClass1627.BASS_ChannelBytes2Seconds(this.method_12(), (long)num));
			if (num > this.int_6)
			{
				num = this.int_6;
			}
			else if (num < 0)
			{
				num = 0;
			}
			if (int_12 > num)
			{
				int_12 = num;
			}
			obj = this;
			int result;
			lock (obj)
			{
				Marshal.Copy(this.byte_0, this.int_6 - num, intptr_1, int_12);
				result = int_12;
			}
			return result;
		}
		if (this.int_9 + int_12 > this.int_6)
		{
			int_12 = this.int_6 - this.int_9;
		}
		obj = this;
		lock (obj)
		{
			Marshal.Copy(this.byte_0, this.int_9, intptr_1, int_12);
			this.int_9 += int_12;
			if (this.int_9 > this.int_6)
			{
				this.int_9 = this.int_6;
			}
		}
		return int_12;
	}

	// Token: 0x0600564F RID: 22095 RVA: 0x00217928 File Offset: 0x00215B28
	public void method_14()
	{
		if (this.byte_0 != null)
		{
			lock (this)
			{
				Array.Clear(this.byte_0, 0, this.int_6);
				this.int_9 = ((!this.bool_2) ? this.int_6 : 0);
			}
		}
	}

	// Token: 0x06005650 RID: 22096 RVA: 0x00217990 File Offset: 0x00215B90
	public override void ProcessAudio(int int_11, int int_12, IntPtr intptr_1, int int_13, IntPtr intptr_2)
	{
		if (base.method_10())
		{
			return;
		}
		if (int_13 > this.int_6)
		{
			int_13 = this.int_6;
		}
		lock (this)
		{
			Array.Copy(this.byte_0, int_13, this.byte_0, 0, this.int_6 - int_13);
			Marshal.Copy(intptr_1, this.byte_0, this.int_6 - int_13, int_13);
			this.int_9 -= int_13;
			if (this.int_9 < 0)
			{
				this.int_9 = 0;
			}
		}
	}

	// Token: 0x06005651 RID: 22097 RVA: 0x0003AC29 File Offset: 0x00038E29
	public override void OnStateChanged()
	{
		this.method_14();
	}

	// Token: 0x06005652 RID: 22098 RVA: 0x00217A3C File Offset: 0x00215C3C
	public override void OnChannelChanged()
	{
		this.OnDetached();
		if ((base.method_6().genum286_0 & (GEnum286)256) != (GEnum286)0)
		{
			this.int_6 = (int)GClass1627.BASS_ChannelSeconds2Bytes(base.method_5(), (double)this.int_8 / 1000.0);
		}
		else if ((base.method_6().genum286_0 & (GEnum286)1) != (GEnum286)0 && base.method_4() == 32)
		{
			this.int_6 = (int)GClass1627.BASS_ChannelSeconds2Bytes(base.method_5(), (double)this.int_8 / 1000.0) * 4;
		}
		else if (base.method_4() == 32)
		{
			this.int_6 = (int)GClass1627.BASS_ChannelSeconds2Bytes(base.method_5(), (double)this.int_8 / 1000.0) * 2;
		}
		this.genum286_0 = (base.method_6().genum286_0 | (GEnum286)2097152);
		this.genum286_0 &= (GEnum286)(-262145);
		if (base.method_4() == 32)
		{
			this.genum286_0 &= (GEnum286)(-2);
			this.genum286_0 |= (GEnum286)256;
		}
		else if (base.method_4() == 8)
		{
			this.genum286_0 &= (GEnum286)(-257);
			this.genum286_0 |= (GEnum286)1;
		}
		else
		{
			this.genum286_0 &= (GEnum286)(-257);
			this.genum286_0 &= (GEnum286)(-2);
		}
		if (base.method_9())
		{
			this.OnAttached();
		}
	}

	// Token: 0x06005653 RID: 22099 RVA: 0x00217BA8 File Offset: 0x00215DA8
	public override void OnAttached()
	{
		this.byte_0 = new byte[this.int_6];
		lock (this)
		{
			this.int_7 = GClass1627.BASS_StreamCreate(base.method_8(), base.method_7(), this.genum286_0, this.gdelegate149_0, IntPtr.Zero);
			this.int_9 = ((!this.bool_2) ? this.int_6 : 0);
		}
	}

	// Token: 0x06005654 RID: 22100 RVA: 0x0003AC31 File Offset: 0x00038E31
	public override void OnDetached()
	{
		if (this.int_7 != 0)
		{
			GClass1627.BASS_StreamFree(this.int_7);
			this.int_7 = 0;
		}
		this.byte_0 = null;
	}

	// Token: 0x06005655 RID: 22101 RVA: 0x0003AC55 File Offset: 0x00038E55
	public override string ToString()
	{
		return "Buffer Stream DSP";
	}

	// Token: 0x040043A4 RID: 17316
	private byte[] byte_0;

	// Token: 0x040043A5 RID: 17317
	private int int_6;

	// Token: 0x040043A6 RID: 17318
	private int int_7;

	// Token: 0x040043A7 RID: 17319
	private GEnum286 genum286_0;

	// Token: 0x040043A8 RID: 17320
	private int int_8;

	// Token: 0x040043A9 RID: 17321
	private bool bool_2;

	// Token: 0x040043AA RID: 17322
	private volatile int int_9;

	// Token: 0x040043AB RID: 17323
	private int int_10;

	// Token: 0x040043AC RID: 17324
	private GDelegate149 gdelegate149_0;
}
