using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

// Token: 0x020002D8 RID: 728
[ComVisible(false)]
public sealed class GClass404
{
	// Token: 0x060015D0 RID: 5584 RVA: 0x00013C9D File Offset: 0x00011E9D
	public GClass404(Stream stream_0) : this(stream_0, 4096)
	{
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x00013CAB File Offset: 0x00011EAB
	public GClass404(Stream stream_0, int int_0)
	{
		this.inputStream = stream_0;
		if (int_0 < 1024)
		{
			int_0 = 1024;
		}
		this.rawData = new byte[int_0];
		this.clearText = this.rawData;
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x00013CE1 File Offset: 0x00011EE1
	public int GetRawLength()
	{
		return this.rawLength;
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x00013CE9 File Offset: 0x00011EE9
	public byte[] GetRawData()
	{
		return this.rawData;
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x00013CF1 File Offset: 0x00011EF1
	public int GetClearTextLength()
	{
		return this.clearTextLength;
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x00013CF9 File Offset: 0x00011EF9
	public byte[] GetClearText()
	{
		return this.clearText;
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x00013D01 File Offset: 0x00011F01
	public int GetAvailable()
	{
		return this.available;
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x00013D09 File Offset: 0x00011F09
	public void SetAvailable(int int_0)
	{
		this.available = int_0;
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x00013D12 File Offset: 0x00011F12
	public void SetInflaterInput(GClass403 gclass403_0)
	{
		if (this.available > 0)
		{
			gclass403_0.Method10662(this.clearText, this.clearTextLength - this.available, this.available);
			this.available = 0;
		}
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x00076F7C File Offset: 0x0007517C
	public void Fill()
	{
		this.rawLength = 0;
		int num;
		for (int i = this.rawData.Length; i > 0; i -= num)
		{
			num = this.inputStream.Read(this.rawData, this.rawLength, i);
			if (num <= 0)
			{
				break;
			}
			this.rawLength += num;
		}
		if (this.cryptoTransform != null)
		{
			this.clearTextLength = this.cryptoTransform.TransformBlock(this.rawData, 0, this.rawLength, this.clearText, 0);
		}
		else
		{
			this.clearTextLength = this.rawLength;
		}
		this.available = this.clearTextLength;
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x00013D43 File Offset: 0x00011F43
	public int Method5820(byte[] byte_0)
	{
		return this.Method5820(byte_0, 0, byte_0.Length);
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x00077018 File Offset: 0x00075218
	public int Method5820(byte[] byte_0, int int_0, int int_1)
	{
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zidzotuw=");
		}
		int num = int_0;
		int i = int_1;
		while (i > 0)
		{
			if (this.available <= 0)
			{
				this.Fill();
				if (this.available <= 0)
				{
					return 0;
				}
			}
			int num2 = Math.Min(i, this.available);
			Array.Copy(this.rawData, this.rawLength - this.available, byte_0, num, num2);
			num += num2;
			i -= num2;
			this.available -= num2;
		}
		return int_1;
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x00077098 File Offset: 0x00075298
	public int ReadClearTextBuffer(byte[] byte_0, int int_0, int int_1)
	{
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zidzotuw=");
		}
		int num = int_0;
		int i = int_1;
		while (i > 0)
		{
			if (this.available <= 0)
			{
				this.Fill();
				if (this.available <= 0)
				{
					return 0;
				}
			}
			int num2 = Math.Min(i, this.available);
			Array.Copy(this.clearText, this.clearTextLength - this.available, byte_0, num, num2);
			num += num2;
			i -= num2;
			this.available -= num2;
		}
		return int_1;
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x00077118 File Offset: 0x00075318
	public int ReadLeByte()
	{
		if (this.available <= 0)
		{
			this.Fill();
			if (this.available <= 0)
			{
				throw new GException13("EOF in header");
			}
		}
		int result = (int)this.rawData[this.rawLength - this.available];
		this.available--;
		return result;
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x00013D50 File Offset: 0x00011F50
	public int ReadLeShort()
	{
		return this.ReadLeByte() | this.ReadLeByte() << 8;
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x00013D61 File Offset: 0x00011F61
	public int ReadLeInt()
	{
		return this.ReadLeShort() | this.ReadLeShort() << 16;
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x00013D73 File Offset: 0x00011F73
	public long ReadLeLong()
	{
		return (long)((ulong)this.ReadLeInt() | (ulong)((ulong)((long)this.ReadLeInt()) << 32));
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x0007716C File Offset: 0x0007536C
	public void SetCryptoTransform(ICryptoTransform icryptoTransform_0)
	{
		this.cryptoTransform = icryptoTransform_0;
		if (this.cryptoTransform != null)
		{
			if (this.rawData == this.clearText)
			{
				if (this.clearTextBuffer == null)
				{
					this.clearTextBuffer = new byte[this.rawData.Length];
				}
				this.clearText = this.clearTextBuffer;
			}
			this.clearTextLength = this.rawLength;
			if (this.available > 0)
			{
				this.cryptoTransform.TransformBlock(this.rawData, this.rawLength - this.available, this.available, this.clearText, this.rawLength - this.available);
				return;
			}
		}
		else
		{
			this.clearText = this.rawData;
			this.clearTextLength = this.rawLength;
		}
	}

	// Token: 0x04000A55 RID: 2645
	private int rawLength;

	// Token: 0x04000A56 RID: 2646
	private byte[] rawData;

	// Token: 0x04000A57 RID: 2647
	private int clearTextLength;

	// Token: 0x04000A58 RID: 2648
	private byte[] clearText;

	// Token: 0x04000A59 RID: 2649
	private byte[] clearTextBuffer;

	// Token: 0x04000A5A RID: 2650
	private int available;

	// Token: 0x04000A5B RID: 2651
	private ICryptoTransform cryptoTransform;

	// Token: 0x04000A5C RID: 2652
	private Stream inputStream;
}
