using System;
using System.Runtime.InteropServices;

// Token: 0x02000320 RID: 800
[ComVisible(false)]
public sealed class GClass440 : GInterface45
{
	// Token: 0x06001817 RID: 6167 RVA: 0x000153E4 File Offset: 0x000135E4
	public GClass440(short short_0)
	{
		this.intValue2 = short_0;
	}

	// Token: 0x06001818 RID: 6168 RVA: 0x000153F3 File Offset: 0x000135F3
	public short GetInt169818_12597()
	{
		return this.intValue2;
	}

	// Token: 0x06001819 RID: 6169 RVA: 0x000153FB File Offset: 0x000135FB
	public void SetInt169818_12598(short short_0)
	{
		this.intValue2 = short_0;
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x00015404 File Offset: 0x00013604
	public void Method12599(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=z6rP0_lg=");
		}
		this.byteArray2 = new byte[int_1];
		Array.Copy(byte_0, int_0, this.byteArray2, 0, int_1);
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x0001542F File Offset: 0x0001362F
	public byte[] GetByteArray9819_12600()
	{
		return this.byteArray2;
	}

	// Token: 0x0600181C RID: 6172 RVA: 0x0001542F File Offset: 0x0001362F
	public byte[] GetByteArray9819_12601()
	{
		return this.byteArray2;
	}

	// Token: 0x0600181D RID: 6173 RVA: 0x00015437 File Offset: 0x00013637
	public void SetByteArray9819_12602(byte[] byte_0)
	{
		this.byteArray2 = byte_0;
	}

	// Token: 0x04000B3F RID: 2879
	private short intValue2;

	// Token: 0x04000B40 RID: 2880
	private byte[] byteArray2;
}
