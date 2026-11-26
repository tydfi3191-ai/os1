using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000CA5 RID: 3237
[SuppressUnmanagedCodeSecurity]
[ComVisible(false)]
public sealed class GClass1620 : GClass1617
{
	// Token: 0x0600565A RID: 22106 RVA: 0x0003ACB6 File Offset: 0x00038EB6
	public GClass1620()
	{
		this.double_0 = 0.7;
	}

	// Token: 0x0600565B RID: 22107 RVA: 0x0003ACCD File Offset: 0x00038ECD
	public GClass1620(int int_6, int int_7) : base(int_6, int_7, IntPtr.Zero)
	{
		this.double_0 = 0.7;
	}

	// Token: 0x0600565C RID: 22108 RVA: 0x00217E28 File Offset: 0x00216028
	public unsafe override void ProcessAudio(int int_6, int int_7, IntPtr intptr_1, int int_8, IntPtr intptr_2)
	{
		if (base.method_10())
		{
			return;
		}
		if (base.method_4() == 32)
		{
			float* ptr = (float*)((void*)intptr_1);
			for (int i = 0; i < int_8 / 4; i += 2)
			{
				if (this.double_2 < 0.0)
				{
					ptr[(i + 1) * 4] = (float)((double)ptr[(i + 1) * 4] * (1.0 + this.double_2));
				}
				else if (this.double_2 > 0.0)
				{
					ptr[i * 4] = (float)((double)ptr[i * 4] * (1.0 - this.double_2));
				}
			}
			return;
		}
		if (base.method_4() == 16)
		{
			short* ptr2 = (short*)((void*)intptr_1);
			for (int j = 0; j < int_8 / 2; j += 2)
			{
				if (this.bool_2)
				{
					if (this.double_2 < 0.0)
					{
						this.double_3 = GClass1625.smethod_9((double)ptr2[j + 1] * (1.0 + this.double_2), this.double_0, 32768.0);
					}
					else if (this.double_2 > 0.0)
					{
						this.double_1 = GClass1625.smethod_9((double)ptr2[j] * (1.0 - this.double_2), this.double_0, 32768.0);
					}
				}
				else if (this.double_2 < 0.0)
				{
					this.double_3 = Math.Round((double)ptr2[j + 1] * (1.0 + this.double_2));
				}
				else if (this.double_2 > 0.0)
				{
					this.double_3 = Math.Round((double)ptr2[j] * (1.0 - this.double_2));
				}
				if (this.double_1 > 32767.0)
				{
					ptr2[j] = short.MaxValue;
				}
				else if (this.double_1 < -32768.0)
				{
					ptr2[j] = short.MinValue;
				}
				else
				{
					ptr2[j] = (short)this.double_1;
				}
				if (this.double_3 > 32767.0)
				{
					ptr2[j + 1] = short.MaxValue;
				}
				else if (this.double_3 < -32768.0)
				{
					ptr2[j + 1] = short.MinValue;
				}
				else
				{
					ptr2[j + 1] = (short)this.double_3;
				}
			}
			return;
		}
		byte* ptr3 = (byte*)((void*)intptr_1);
		for (int k = 0; k < int_8; k += 2)
		{
			if (this.bool_2)
			{
				if (this.double_2 < 0.0)
				{
					this.double_3 = GClass1625.smethod_9((double)(ptr3[k + 1] - 128) * (1.0 + this.double_2), this.double_0, 128.0);
				}
				else if (this.double_2 > 0.0)
				{
					this.double_1 = GClass1625.smethod_9((double)(ptr3[k] - 128) * (1.0 - this.double_2), this.double_0, 128.0);
				}
			}
			else if (this.double_2 < 0.0)
			{
				this.double_3 = Math.Round((double)(ptr3[k + 1] - 128) * (1.0 + this.double_2));
			}
			else if (this.double_2 > 0.0)
			{
				this.double_3 = Math.Round((double)(ptr3[k] - 128) * (1.0 - this.double_2));
			}
			if (this.double_1 > 127.0)
			{
				ptr3[k] = byte.MaxValue;
			}
			else if (this.double_1 < -128.0)
			{
				ptr3[k] = 0;
			}
			else
			{
				ptr3[k] = (byte)((int)this.double_1 + 128);
			}
			if (this.double_3 > 127.0)
			{
				ptr3[k] = byte.MaxValue;
			}
			else if (this.double_3 < -128.0)
			{
				ptr3[k] = 0;
			}
			else
			{
				ptr3[k] = (byte)((int)this.double_3 + 128);
			}
		}
	}

	// Token: 0x0600565D RID: 22109 RVA: 0x0003ACEB File Offset: 0x00038EEB
	public override string ToString()
	{
		return "Stereo Panning DSP";
	}

	// Token: 0x040043B1 RID: 17329
	private double double_0;

	// Token: 0x040043B2 RID: 17330
	private double double_1;

	// Token: 0x040043B3 RID: 17331
	private double double_2;

	// Token: 0x040043B4 RID: 17332
	private double double_3;

	// Token: 0x040043B5 RID: 17333
	private bool bool_2;
}
