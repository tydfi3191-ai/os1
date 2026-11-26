using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x0200034F RID: 847
public sealed class GStream15 : Stream
{
	// Token: 0x17000136 RID: 310
	// (get) Token: 0x06001A44 RID: 6724 RVA: 0x00016C4C File Offset: 0x00014E4C
	public override bool CanRead
	{
		get
		{
			return this.innerStream.CanRead;
		}
	}

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x06001A45 RID: 6725 RVA: 0x00016C59 File Offset: 0x00014E59
	public override bool CanSeek
	{
		get
		{
			return this.innerStream.CanSeek;
		}
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06001A46 RID: 6726 RVA: 0x00016C66 File Offset: 0x00014E66
	public override bool CanWrite
	{
		get
		{
			return this.innerStream.CanWrite;
		}
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x06001A47 RID: 6727 RVA: 0x00016C73 File Offset: 0x00014E73
	public override long Length
	{
		get
		{
			return this.innerStream.Length;
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x06001A48 RID: 6728 RVA: 0x0001502D File Offset: 0x0001322D
	// (set) Token: 0x06001A49 RID: 6729 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Position
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x06001A4A RID: 6730 RVA: 0x0008BA60 File Offset: 0x00089C60
	public GStream15(Stream stream_0, GEnum91 genum91_0, GEnum90 genum90_0, GEnum87 genum87_0, bool bool_0)
	{
		this.innerStream = stream_0;
		this.leaveOpen = bool_0;
		this.compressionMode = genum91_0;
		this.flavor = genum87_0;
		this.compressionLevel = genum90_0;
		if (genum87_0 == (GEnum87)1952)
		{
			this.crc32 = new GClass451();
		}
	}

	// Token: 0x06001A4B RID: 6731 RVA: 0x0008BACC File Offset: 0x00089CCC
	private int ReadAndValidateGzipHeader()
	{
		int num = 0;
		byte[] array = new byte[10];
		int num2 = this.innerStream.Read(array, 0, array.Length);
		if (num2 == 0)
		{
			return 0;
		}
		if (num2 != 10)
		{
			throw new GException15("Not a valid GZIP stream.");
		}
		if (array[0] == 31 && array[1] == 139)
		{
			if (array[2] == 8)
			{
				int num3 = BitConverter.ToInt32(array, 4);
				this.dateTime = GStream11.dateTime.AddSeconds((double)num3);
				num += num2;
				if ((array[3] & 4) == 4)
				{
					num2 = this.innerStream.Read(array, 0, 2);
					num += num2;
					short num4 = (short)((int)array[0] + (int)array[1] * 256);
					byte[] array2 = new byte[(int)num4];
					num2 = this.innerStream.Read(array2, 0, array2.Length);
					if (num2 != (int)num4)
					{
						throw new GException15("Unexpected end-of-file reading GZIP header.");
					}
					num += num2;
				}
				if ((array[3] & 8) == 8)
				{
					this.gzipFileName = this.ReadZeroTerminatedString();
				}
				if ((array[3] & 16) == 16)
				{
					this.text = this.ReadZeroTerminatedString();
				}
				if ((array[3] & 2) == 2)
				{
					this.Read(this.singleByteBuffer, 0, 1);
				}
				return num;
			}
		}
		throw new GException15("Bad GZIP header.");
	}

	// Token: 0x06001A4C RID: 6732 RVA: 0x0008BBF4 File Offset: 0x00089DF4
	public override void Close()
	{
		if (this.innerStream == null)
		{
			return;
		}
		try
		{
			this.FinishStream();
		}
		finally
		{
			this.EndCodec();
			if (!this.leaveOpen)
			{
				this.innerStream.Close();
			}
			this.innerStream = null;
		}
	}

	// Token: 0x06001A4D RID: 6733 RVA: 0x00016C80 File Offset: 0x00014E80
	private void EndCodec()
	{
		if (this.EnsureZlibCodec() != null)
		{
			if (this.IsCompressing())
			{
				this.zlibCodec.Method7083();
			}
			else
			{
				this.zlibCodec.Method7084();
			}
			this.zlibCodec = null;
		}
	}

	// Token: 0x06001A4E RID: 6734 RVA: 0x0008BC44 File Offset: 0x00089E44
	private void FinishStream()
	{
		if (this.zlibCodec == null)
		{
			return;
		}
		if (this.streamMode == (GStream15.GEnum92)0)
		{
			bool flag;
			do
			{
				this.zlibCodec.byteArray3 = this.GetWorkingBuffer();
				this.zlibCodec.number7 = 0;
				this.zlibCodec.number5 = this.workingBuffer.Length;
				int num = this.IsCompressing() ? this.zlibCodec.Method7082((GEnum88)4) : this.zlibCodec.Method7086((GEnum88)4);
				if (num != 1 && num != 0)
				{
					goto IL_116;
				}
				if (this.workingBuffer.Length - this.zlibCodec.number5 > 0)
				{
					this.innerStream.Write(this.workingBuffer, 0, this.workingBuffer.Length - this.zlibCodec.number5);
				}
				flag = (this.zlibCodec.number4 == 0 && this.zlibCodec.number5 != 0);
				if (this.flavor == (GEnum87)1952 && !this.IsCompressing())
				{
					flag = (this.zlibCodec.number4 == 8 && this.zlibCodec.number5 != 0);
				}
			}
			while (!flag);
			this.Flush();
			if (this.flavor != (GEnum87)1952)
			{
				return;
			}
			if (!this.IsCompressing())
			{
				throw new GException15("Writing with decompression is not supported.");
			}
			int value = this.crc32.Method1890();
			this.innerStream.Write(BitConverter.GetBytes(value), 0, 4);
			int value2 = (int)(this.crc32.GetNumber1278_1891() & 4294967295L);
			this.innerStream.Write(BitConverter.GetBytes(value2), 0, 4);
			return;
			IL_116:
			throw new GException15((this.IsCompressing() ? "de" : "in") + "flating: " + this.zlibCodec.text);
		}
		if (this.streamMode == (GStream15.GEnum92)1)
		{
			if (this.flavor == (GEnum87)1952)
			{
				if (this.IsCompressing())
				{
					throw new GException15("Reading with compression is not supported.");
				}
				if (this.zlibCodec.number9 == 0L)
				{
					return;
				}
				byte[] array = new byte[8];
				if (this.zlibCodec.number4 != 8)
				{
					throw new GException15(string.Format("Protocol error. AvailableBytesIn={0}, expected 8", this.zlibCodec.number4));
				}
				Array.Copy(this.zlibCodec.byteArray2, this.zlibCodec.number6, array, 0, array.Length);
				int num2 = BitConverter.ToInt32(array, 0);
				int num3 = this.crc32.Method1890();
				int num4 = BitConverter.ToInt32(array, 4);
				int num5 = (int)(this.zlibCodec.number9 & 4294967295L);
				if (num3 != num2)
				{
					throw new GException15(string.Format("Bad CRC32 in GZIP stream. (actual({0:X8})!=expected({1:X8}))", num3, num2));
				}
				if (num5 != num4)
				{
					throw new GException15(string.Format("Bad size in GZIP stream. (actual({0})!=expected({1}))", num5, num4));
				}
				return;
			}
		}
		return;
	}

	// Token: 0x06001A4F RID: 6735 RVA: 0x00016CB3 File Offset: 0x00014EB3
	public override void Flush()
	{
		this.innerStream.Flush();
	}

	// Token: 0x06001A50 RID: 6736 RVA: 0x0008BF24 File Offset: 0x0008A124
	public override int Read(byte[] array, int offset, int count)
	{
		if (this.streamMode == (GStream15.GEnum92)2)
		{
			if (!this.innerStream.CanRead)
			{
				throw new GException15("The stream is not readable.");
			}
			this.streamMode = (GStream15.GEnum92)1;
			this.EnsureZlibCodec().number4 = 0;
			if (this.flavor == (GEnum87)1952)
			{
				this.gzipHeaderByteCount = this.ReadAndValidateGzipHeader();
				if (this.gzipHeaderByteCount == 0)
				{
					return 0;
				}
			}
		}
		if (this.streamMode != (GStream15.GEnum92)1)
		{
			throw new GException15("Cannot Read after Writing.");
		}
		if (count == 0)
		{
			return 0;
		}
		if (this.noMoreInput && this.IsCompressing())
		{
			return 0;
		}
		if (array == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		if (offset < array.GetLowerBound(0))
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=");
		}
		if (offset + count > array.GetLength(0))
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		this.zlibCodec.byteArray3 = array;
		this.zlibCodec.number7 = offset;
		this.zlibCodec.number5 = count;
		this.zlibCodec.byteArray2 = this.GetWorkingBuffer();
		int num;
		for (;;)
		{
			if (this.zlibCodec.number4 == 0 && !this.noMoreInput)
			{
				this.zlibCodec.number6 = 0;
				this.zlibCodec.number4 = this.innerStream.Read(this.workingBuffer, 0, this.workingBuffer.Length);
				if (this.zlibCodec.number4 == 0)
				{
					this.noMoreInput = true;
				}
			}
			num = (this.IsCompressing() ? this.zlibCodec.Method7082(this.flushMode) : this.zlibCodec.Method7086(this.flushMode));
			if (this.noMoreInput && num == -5)
			{
				break;
			}
			if (num != 0 && num != 1)
			{
				goto Block_17;
			}
			if (((this.noMoreInput || num == 1) && this.zlibCodec.number5 == count) || this.zlibCodec.number5 <= 0 || this.noMoreInput)
			{
				goto IL_234;
			}
			if (num != 0)
			{
				goto Block_21;
			}
		}
		return 0;
		Block_17:
		throw new GException15(string.Format("{0}flating:  rc={1}  msg={2}", this.IsCompressing() ? "de" : "in", num, this.zlibCodec.text));
		Block_21:
		IL_234:
		if (this.zlibCodec.number5 > 0)
		{
			if (num != 0)
			{
			}
			if (this.noMoreInput && this.IsCompressing())
			{
				num = this.zlibCodec.Method7082((GEnum88)4);
				if (num != 0 && num != 1)
				{
					throw new GException15(string.Format("Deflating:  rc={0}  msg={1}", num, this.zlibCodec.text));
				}
			}
		}
		num = count - this.zlibCodec.number5;
		if (this.crc32 != null)
		{
			this.crc32.Method1889(array, offset, num);
		}
		return num;
	}

	// Token: 0x06001A51 RID: 6737 RVA: 0x0008C1E0 File Offset: 0x0008A3E0
	private string ReadZeroTerminatedString()
	{
		List<byte> list = new List<byte>();
		bool flag = false;
		while (this.innerStream.Read(this.singleByteBuffer, 0, 1) == 1)
		{
			if (this.singleByteBuffer[0] == 0)
			{
				flag = true;
			}
			else
			{
				list.Add(this.singleByteBuffer[0]);
			}
			if (flag)
			{
				byte[] array = list.ToArray();
				return GStream11.encoding.GetString(array, 0, array.Length);
			}
		}
		throw new GException15("Unexpected EOF reading GZIP header.");
	}

	// Token: 0x06001A52 RID: 6738 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06001A53 RID: 6739 RVA: 0x00016CC0 File Offset: 0x00014EC0
	public override void SetLength(long value)
	{
		this.innerStream.SetLength(value);
	}

	// Token: 0x06001A54 RID: 6740 RVA: 0x0008C250 File Offset: 0x0008A450
	public override void Write(byte[] array, int offset, int count)
	{
		if (this.crc32 != null)
		{
			this.crc32.Method1889(array, offset, count);
		}
		if (this.streamMode == (GStream15.GEnum92)2)
		{
			this.streamMode = (GStream15.GEnum92)0;
		}
		else if (this.streamMode != (GStream15.GEnum92)0)
		{
			throw new GException15("Cannot Write after Reading.");
		}
		if (count == 0)
		{
			return;
		}
		this.EnsureZlibCodec().byteArray2 = array;
		this.zlibCodec.number6 = offset;
		this.zlibCodec.number4 = count;
		for (;;)
		{
			this.zlibCodec.byteArray3 = this.GetWorkingBuffer();
			this.zlibCodec.number7 = 0;
			this.zlibCodec.number5 = this.workingBuffer.Length;
			int num = this.IsCompressing() ? this.zlibCodec.Method7082(this.flushMode) : this.zlibCodec.Method7086(this.flushMode);
			if (num != 0 && num != 1)
			{
				break;
			}
			this.innerStream.Write(this.workingBuffer, 0, this.workingBuffer.Length - this.zlibCodec.number5);
			bool flag = this.zlibCodec.number4 == 0 && this.zlibCodec.number5 != 0;
			if (this.flavor == (GEnum87)1952 && !this.IsCompressing())
			{
				flag = (this.zlibCodec.number4 == 8 && this.zlibCodec.number5 != 0);
			}
			if (flag)
			{
				return;
			}
		}
		throw new GException15((this.IsCompressing() ? "de" : "in") + "flating: " + this.zlibCodec.text);
	}

	// Token: 0x06001A55 RID: 6741 RVA: 0x00016CCE File Offset: 0x00014ECE
	protected internal bool IsCompressing()
	{
		return this.compressionMode == (GEnum91)0;
	}

	// Token: 0x06001A56 RID: 6742 RVA: 0x00016CD9 File Offset: 0x00014ED9
	internal int GetCrc32()
	{
		if (this.crc32 == null)
		{
			return 0;
		}
		return this.crc32.Method1890();
	}

	// Token: 0x06001A57 RID: 6743 RVA: 0x00016CF0 File Offset: 0x00014EF0
	private byte[] GetWorkingBuffer()
	{
		if (this.workingBuffer == null)
		{
			this.workingBuffer = new byte[this.bufferSize];
		}
		return this.workingBuffer;
	}

	// Token: 0x06001A58 RID: 6744 RVA: 0x0008C3EC File Offset: 0x0008A5EC
	private GClass456 EnsureZlibCodec()
	{
		if (this.zlibCodec == null)
		{
			bool bool_ = this.flavor == (GEnum87)1950;
			this.zlibCodec = new GClass456();
			if (this.compressionMode == (GEnum91)1)
			{
				this.zlibCodec.Method7092(bool_);
			}
			else
			{
				this.zlibCodec._recoveredType05485618 = this._recoveredType05489037;
				this.zlibCodec.Method7087(this.compressionLevel, bool_);
			}
		}
		return this.zlibCodec;
	}

	// Token: 0x04000C80 RID: 3200
	protected internal byte[] singleByteBuffer = new byte[1];

	// Token: 0x04000C81 RID: 3201
	protected internal int bufferSize = 8192;

	// Token: 0x04000C82 RID: 3202
	protected internal GEnum91 compressionMode;

	// Token: 0x04000C83 RID: 3203
	protected internal GEnum87 flavor;

	// Token: 0x04000C84 RID: 3204
	protected internal GEnum88 flushMode;

	// Token: 0x04000C85 RID: 3205
	protected internal string text;

	// Token: 0x04000C86 RID: 3206
	protected internal string gzipFileName;

	// Token: 0x04000C87 RID: 3207
	protected internal int gzipHeaderByteCount;

	// Token: 0x04000C88 RID: 3208
	protected internal DateTime dateTime;

	// Token: 0x04000C89 RID: 3209
	protected internal bool leaveOpen;

	// Token: 0x04000C8A RID: 3210
	protected internal GEnum90 compressionLevel;

	// Token: 0x04000C8B RID: 3211
	protected internal Stream innerStream;

	// Token: 0x04000C8C RID: 3212
	protected internal GStream15.GEnum92 streamMode = (GStream15.GEnum92)2;

	// Token: 0x04000C8D RID: 3213
	protected internal byte[] workingBuffer;

	// Token: 0x04000C8E RID: 3214
	protected internal GClass456 zlibCodec;

	// Token: 0x04000C8F RID: 3215
	private GClass451 crc32;

	// Token: 0x04000C90 RID: 3216
	private bool noMoreInput;

	// Token: 0x04000C91 RID: 3217
	protected internal GEnum86 _recoveredType05489037;

	// Token: 0x02000350 RID: 848
	public enum GEnum92
	{

	}
}
