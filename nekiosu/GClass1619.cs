using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000CA4 RID: 3236
[SuppressUnmanagedCodeSecurity]
[ComVisible(false)]
public sealed class GClass1619 : GClass1617
{
	// Token: 0x06005656 RID: 22102 RVA: 0x0003AC5C File Offset: 0x00038E5C
	public GClass1619()
	{
		this.double_2 = 1.0;
		this.double_1 = 0.7;
	}

	// Token: 0x06005657 RID: 22103 RVA: 0x0003AC82 File Offset: 0x00038E82
	public GClass1619(int int_6, int int_7) : base(int_6, int_7, IntPtr.Zero)
	{
		this.double_2 = 1.0;
		this.double_1 = 0.7;
	}

	// Token: 0x06005658 RID: 22104 RVA: 0x00217C30 File Offset: 0x00215E30
	public unsafe override void ProcessAudio(int int_6, int int_7, IntPtr intptr_1, int int_8, IntPtr intptr_2)
	{
		if (!base.method_10())
		{
			if (this.double_2 != 1.0)
			{
				if (base.method_4() == 32)
				{
					float* ptr = (float*)((void*)intptr_1);
					for (int i = 0; i < int_8 / 4; i++)
					{
						ptr[i * 4] = (float)((double)ptr[i * 4] * this.double_2);
					}
					return;
				}
				if (base.method_4() == 16)
				{
					short* ptr2 = (short*)((void*)intptr_1);
					for (int j = 0; j < int_8 / 2; j++)
					{
						if (this.bool_2)
						{
							this.double_0 = GClass1625.smethod_9((double)ptr2[j] * this.double_2, this.double_1, 32768.0);
						}
						else
						{
							this.double_0 = Math.Round((double)ptr2[j] * this.double_2);
						}
						if (this.double_0 > 32767.0)
						{
							ptr2[j] = short.MaxValue;
						}
						else if (this.double_0 < -32768.0)
						{
							ptr2[j] = short.MinValue;
						}
						else
						{
							ptr2[j] = (short)this.double_0;
						}
					}
					return;
				}
				byte* ptr3 = (byte*)((void*)intptr_1);
				for (int k = 0; k < int_8; k++)
				{
					if (this.bool_2)
					{
						this.double_0 = GClass1625.smethod_9((double)(ptr3[k] - 128) * this.double_2, this.double_1, 128.0);
					}
					else
					{
						this.double_0 = Math.Round((double)(ptr3[k] - 128) * this.double_2);
					}
					if (this.double_0 > 127.0)
					{
						ptr3[k] = byte.MaxValue;
					}
					else if (this.double_0 < -128.0)
					{
						ptr3[k] = 0;
					}
					else
					{
						ptr3[k] = (byte)((double)((int)this.double_0) + 128.0);
					}
				}
				return;
			}
		}
	}

	// Token: 0x06005659 RID: 22105 RVA: 0x0003ACAF File Offset: 0x00038EAF
	public override string ToString()
	{
		return "Gain DSP";
	}

	// Token: 0x040043AD RID: 17325
	private double double_0;

	// Token: 0x040043AE RID: 17326
	private double double_1;

	// Token: 0x040043AF RID: 17327
	private double double_2;

	// Token: 0x040043B0 RID: 17328
	private bool bool_2;
}
