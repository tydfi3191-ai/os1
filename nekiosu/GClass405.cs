using System;

// Token: 0x020002DA RID: 730
public class GClass405
{
	// Token: 0x060015E8 RID: 5608 RVA: 0x00013E0F File Offset: 0x0001200F
	protected byte DecryptByte()
	{
		uint num = (this.keys[2] & 65535U) | 2U;
		return (byte)(num * (num ^ 1U) >> 8);
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x00077268 File Offset: 0x00075468
	protected void SetKey(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=z0FMnxgg=");
		}
		if (byte_0.Length != 12)
		{
			throw new InvalidOperationException("Key length is not valid");
		}
		this.keys = new uint[3];
		this.keys[0] = (uint)((int)byte_0[3] << 24 | (int)byte_0[2] << 16 | (int)byte_0[1] << 8 | (int)byte_0[0]);
		this.keys[1] = (uint)((int)byte_0[7] << 24 | (int)byte_0[6] << 16 | (int)byte_0[5] << 8 | (int)byte_0[4]);
		this.keys[2] = (uint)((int)byte_0[11] << 24 | (int)byte_0[10] << 16 | (int)byte_0[9] << 8 | (int)byte_0[8]);
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x00077304 File Offset: 0x00075504
	protected void UpdateKeys(byte byte_0)
	{
		this.keys[0] = GClass422.Method8131(this.keys[0], byte_0);
		this.keys[1] = this.keys[1] + (uint)((byte)this.keys[0]);
		this.keys[1] = this.keys[1] * 134775813U + 1U;
		this.keys[2] = GClass422.Method8131(this.keys[2], (byte)(this.keys[1] >> 24));
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x00013E28 File Offset: 0x00012028
	protected void ClearKeys()
	{
		this.keys[0] = 0U;
		this.keys[1] = 0U;
		this.keys[2] = 0U;
	}

	// Token: 0x04000A5F RID: 2655
	private uint[] keys;
}
