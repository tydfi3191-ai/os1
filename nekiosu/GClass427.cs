using System;
using System.Runtime.InteropServices;

// Token: 0x02000304 RID: 772
[ComVisible(false)]
public sealed class GClass427 : GInterface43
{
	// Token: 0x06001733 RID: 5939 RVA: 0x00014B86 File Offset: 0x00012D86
	public GClass427()
	{
		this.SetNumber7041_9090();
	}

	// Token: 0x06001734 RID: 5940 RVA: 0x00014B94 File Offset: 0x00012D94
	public long GetNumber7041_9089()
	{
		return (long)((ulong)this.number3);
	}

	// Token: 0x06001735 RID: 5941 RVA: 0x00014B9D File Offset: 0x00012D9D
	public void SetNumber7041_9090()
	{
		this.number3 = 1U;
	}

	// Token: 0x06001736 RID: 5942 RVA: 0x0007ABA0 File Offset: 0x00078DA0
	public void Method90912(int int_0)
	{
		uint num = this.number3 & 65535U;
		uint num2 = this.number3 >> 16;
		num = (num + (uint)(int_0 & 255)) % 65521U;
		num2 = (num + num2) % 65521U;
		this.number3 = (num2 << 16) + num;
	}

	// Token: 0x06001737 RID: 5943 RVA: 0x00014BA6 File Offset: 0x00012DA6
	public void Method90912(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		this.Method90912(byte_0, 0, byte_0.Length);
	}

	// Token: 0x06001738 RID: 5944 RVA: 0x0007ABEC File Offset: 0x00078DEC
	public void Method90912(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=", "cannot be negative");
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=", "cannot be negative");
		}
		if (int_0 >= byte_0.Length)
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=", "not a valid index into buffer");
		}
		if (int_0 + int_1 > byte_0.Length)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=", "exceeds buffer size");
		}
		uint num = this.number3 & 65535U;
		uint num2 = this.number3 >> 16;
		while (int_1 > 0)
		{
			int num3 = 3800;
			if (3800 > int_1)
			{
				num3 = int_1;
			}
			int_1 -= num3;
			while (--num3 >= 0)
			{
				num += (uint)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
			}
			num %= 65521U;
			num2 %= 65521U;
		}
		this.number3 = (num2 << 16 | num);
	}

	// Token: 0x04000AE3 RID: 2787
	private uint number3;
}
