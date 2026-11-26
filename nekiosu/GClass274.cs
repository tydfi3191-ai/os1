using System;
using System.IO;

// Token: 0x020001FB RID: 507
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass274
{
	// Token: 0x0600100F RID: 4111 RVA: 0x000109C0 File Offset: 0x0000EBC0
	public GClass274(TextWriter textWriter_0)
	{
		GClass228.Method12216(textWriter_0, "writer");
		this.writer = textWriter_0;
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x0006529C File Offset: 0x0006349C
	private void ValidateEncodeParameters(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zEcSd6Vg=");
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		if (int_1 > byte_0.Length - int_0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x000652E8 File Offset: 0x000634E8
	public void Encode(byte[] byte_0, int int_0, int int_1)
	{
		this.ValidateEncodeParameters(byte_0, int_0, int_1);
		if (this.leftOverBytesCount > 0)
		{
			if (this.EncodeLeftOverBytes(byte_0, int_0, ref int_1))
			{
				return;
			}
			int int_2 = Convert.ToBase64CharArray(this.leftOverBytes, 0, 3, this.charsLine, 0);
			this.WriteChars(this.charsLine, 0, int_2);
		}
		this.StoreLeftOverBytes(byte_0, int_0, ref int_1);
		int num = int_0 + int_1;
		int num2 = 57;
		while (int_0 < num)
		{
			if (int_0 + num2 > num)
			{
				num2 = num - int_0;
			}
			int int_3 = Convert.ToBase64CharArray(byte_0, int_0, num2, this.charsLine, 0);
			this.WriteChars(this.charsLine, 0, int_3);
			int_0 += num2;
		}
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x0006537C File Offset: 0x0006357C
	private void StoreLeftOverBytes(byte[] byte_0, int int_0, ref int int_1)
	{
		int num = int_1 % 3;
		if (num > 0)
		{
			int_1 -= num;
			if (this.leftOverBytes == null)
			{
				this.leftOverBytes = new byte[3];
			}
			for (int i = 0; i < num; i++)
			{
				this.leftOverBytes[i] = byte_0[int_0 + int_1 + i];
			}
		}
		this.leftOverBytesCount = num;
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x000653D0 File Offset: 0x000635D0
	private bool EncodeLeftOverBytes(byte[] byte_0, int int_0, ref int int_1)
	{
		int num = this.leftOverBytesCount;
		while (num < 3 && int_1 > 0)
		{
			this.leftOverBytes[num++] = byte_0[int_0++];
			int_1--;
		}
		if (int_1 == 0 && num < 3)
		{
			this.leftOverBytesCount = num;
			return true;
		}
		return false;
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x0006541C File Offset: 0x0006361C
	public void Flush()
	{
		if (this.leftOverBytesCount > 0)
		{
			int int_ = Convert.ToBase64CharArray(this.leftOverBytes, 0, this.leftOverBytesCount, this.charsLine, 0);
			this.WriteChars(this.charsLine, 0, int_);
			this.leftOverBytesCount = 0;
		}
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x000109E7 File Offset: 0x0000EBE7
	private void WriteChars(char[] char_0, int int_0, int int_1)
	{
		this.writer.Write(char_0, int_0, int_1);
	}

	// Token: 0x040007D0 RID: 2000
	private readonly char[] charsLine = new char[76];

	// Token: 0x040007D1 RID: 2001
	private readonly TextWriter writer;

	// Token: 0x040007D2 RID: 2002
	[GAttribute17(2)]
	private byte[] leftOverBytes;

	// Token: 0x040007D3 RID: 2003
	private int leftOverBytesCount;
}
