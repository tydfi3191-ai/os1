using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000333 RID: 819
[ComVisible(false)]
public sealed class GStream6 : GStream5
{
	// Token: 0x0600193B RID: 6459 RVA: 0x000841A4 File Offset: 0x000823A4
	public GStream6(Stream stream_0) : base(stream_0, new GClass400(-1, true))
	{
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x00084214 File Offset: 0x00082414
	public GStream6(Stream stream_0, int int_0) : base(stream_0, new GClass400(-1, true), int_0)
	{
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x0001600F File Offset: 0x0001420F
	public bool _0008_200A_2003_200A_2000_2007_2006_2008_2008_2007_200B_2002_2006_2007_2008_2005_2003_200A_200A()
	{
		return this.arrayList == null;
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x00084288 File Offset: 0x00082488
	public void _0006_2003_2008_2006_2007_2001_2002_2000_2001_2005_2006_2009_2000_2005_2009_2001_2006_2005_2000_2009_2008_2000_2002_2003_200B_2006_2007_2001(string string_0)
	{
		byte[] array = GClass418.Method4014(string_0);
		if (array.Length > 65535)
		{
			throw new ArgumentOutOfRangeException("#=z7tdLgog=");
		}
		this.commentBytes = array;
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x0001601A File Offset: 0x0001421A
	public void _000F_2003_2007_2009_2002_2004_2008_2008_2007_2006_2009_200B_200B_2007_2004_2005_2004_2008(int int_0)
	{
		this.deflater2.SetLevel(int_0);
		this.defaultCompressionLevel = int_0;
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x0001602F File Offset: 0x0001422F
	public int _0002_2006_2009_200A_2001_2007_2009_2002_2008_2000_2008_2005_2009_2007_2000_2008_2009_2006_200B_2009_2003_2008_2006_2009_200B_200B_2004_2009_2005()
	{
		return this.deflater2.GetLevel();
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x0001603C File Offset: 0x0001423C
	public GEnum79 _000E_200B_2001_2003_2009_2005_2003_2000_200A_2008_2006_2000_2004_200B_2001_2002_2007_2003_2004_200A_200B_2003_2002_2009_2001()
	{
		return this.useZip64;
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x00016044 File Offset: 0x00014244
	public void _0002_2003_2006_2000_200B_200B_2000_2006_200B_2000_2006(GEnum79 genum79_0)
	{
		this.useZip64 = genum79_0;
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x0001604D File Offset: 0x0001424D
	private void WriteLeShort(int int_0)
	{
		this.stream2.WriteByte((byte)int_0);
		this.stream2.WriteByte((byte)(int_0 >> 8));
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x0001606B File Offset: 0x0001426B
	private void WriteLeInt(int int_0)
	{
		this.WriteLeShort(int_0);
		this.WriteLeShort(int_0 >> 16);
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x0001607E File Offset: 0x0001427E
	private void WriteLeLong(long long_0)
	{
		this.WriteLeInt((int)long_0);
		this.WriteLeInt((int)(long_0 >> 32));
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x000842B8 File Offset: 0x000824B8
	public void _0003_2001_2009_2004_2006_2007_2000_2005_2008_2005_2001_2007_2002_2000_2005_2006_2008_2005_2004_2002_2004_2001_2005_2007_2007(GClass443 gclass443_0)
	{
		if (gclass443_0 == null)
		{
			throw new ArgumentNullException("entry");
		}
		if (this.arrayList == null)
		{
			throw new InvalidOperationException("ZipOutputStream was finished");
		}
		if (this.curEntry != null)
		{
			this._0005_2003_2008_2007_2005_2003_200B_2008_2009_2004_200A_2008_200B_2001_2007_2003_2009_2005_200A_2008();
		}
		if (this.arrayList.Count == 2147483647)
		{
			throw new GException13("Too many entries for Zip file");
		}
		GEnum77 genum = gclass443_0.GetRecoveredType118710002_12809();
		int level = this.defaultCompressionLevel;
		gclass443_0.SetNumber10005_12780(gclass443_0.GetNumber10005_12779() & 2048);
		this.patchEntryHeader = false;
		bool flag;
		if (gclass443_0.Method12803() == 0L)
		{
			gclass443_0.Method12806(gclass443_0.Method12803());
			gclass443_0.Method12808(0L);
			genum = GEnum77.Stored;
			flag = true;
		}
		else
		{
			flag = (gclass443_0.Method12803() >= 0L && gclass443_0.Method12772() && gclass443_0.Method12805() >= 0L);
			if (genum == GEnum77.Stored)
			{
				if (!flag)
				{
					if (!base._0002_2005_2009_200A_200A_2007_2005_2005_2009_2006_200B_2004_2008_2009_200A_2002_2006())
					{
						genum = GEnum77.Deflated;
						level = 0;
					}
				}
				else
				{
					gclass443_0.Method12806(gclass443_0.Method12803());
					flag = gclass443_0.Method12772();
				}
			}
		}
		if (!flag)
		{
			if (!base._0002_2005_2009_200A_200A_2007_2005_2005_2009_2006_200B_2004_2008_2009_200A_2002_2006())
			{
				gclass443_0.SetNumber10005_12780(gclass443_0.GetNumber10005_12779() | 8);
			}
			else
			{
				this.patchEntryHeader = true;
			}
		}
		if (base._0006_2000_2006_2003_2001_200B_2008_2001_2004_2006_2008_2006_2008_2001_2006_2004_200A_2004_2005_2007_2003_2009_2005() != null)
		{
			gclass443_0.Method12774(true);
			if (gclass443_0.Method12807() < 0L)
			{
				gclass443_0.SetNumber10005_12780(gclass443_0.GetNumber10005_12779() | 8);
			}
		}
		gclass443_0.SetNumber10007_12784(this.offset);
		gclass443_0.Method12810(genum);
		this.curMethod = genum;
		this.sizePatchPos = -1L;
		if (this.useZip64 == (GEnum79)1 || (gclass443_0.Method12803() < 0L && this.useZip64 == (GEnum79)2))
		{
			gclass443_0.SetFlag10008_12794();
		}
		this.WriteLeInt(67324752);
		this.WriteLeShort(gclass443_0.Method12792());
		this.WriteLeShort(gclass443_0.GetNumber10005_12779());
		this.WriteLeShort((int)((byte)gclass443_0.Method12811()));
		this.WriteLeInt((int)gclass443_0.Method12798());
		if (flag)
		{
			this.WriteLeInt((int)gclass443_0.Method12807());
			if (gclass443_0.Method12796())
			{
				this.WriteLeInt(-1);
				this.WriteLeInt(-1);
			}
			else
			{
				this.WriteLeInt((int)(gclass443_0.Method12773() ? ((long)((int)gclass443_0.Method12805() + 12)) : gclass443_0.Method12805()));
				this.WriteLeInt((int)gclass443_0.Method12803());
			}
		}
		else
		{
			if (this.patchEntryHeader)
			{
				this.crcPatchPos = this.stream2.Position;
			}
			this.WriteLeInt(0);
			if (this.patchEntryHeader)
			{
				this.sizePatchPos = this.stream2.Position;
			}
			if (!gclass443_0.Method12796() && !this.patchEntryHeader)
			{
				this.WriteLeInt(0);
				this.WriteLeInt(0);
			}
			else
			{
				this.WriteLeInt(-1);
				this.WriteLeInt(-1);
			}
		}
		byte[] array = GClass418.Method4014(gclass443_0.GetNumber10005_12779(), gclass443_0.GetText9996_12802());
		if (array.Length > 65535)
		{
			throw new GException13("Entry name too long.");
		}
		GClass438 gclass = new GClass438(gclass443_0.GetByteArray10003_12812());
		if (gclass443_0.Method12796())
		{
			gclass.SetMemoryStream9560_12229();
			if (flag)
			{
				gclass.Method12235(gclass443_0.Method12803());
				gclass.Method12235(gclass443_0.Method12805());
			}
			else
			{
				gclass.Method12235(-1L);
				gclass.Method12235(-1L);
			}
			gclass.Method12230(1);
			if (!gclass.Method12226(1))
			{
				throw new GException13("Internal error cant find extra data");
			}
			if (this.patchEntryHeader)
			{
				this.sizePatchPos = (long)gclass.GetNumber9557_12224();
			}
		}
		else
		{
			gclass.Method12236(1);
		}
		if (gclass443_0.Method12814() > 0)
		{
			GStream6.AddExtraDataAES(gclass443_0, gclass);
		}
		byte[] array2 = gclass.Method12217();
		this.WriteLeShort(array.Length);
		this.WriteLeShort(array2.Length);
		if (array.Length != 0)
		{
			this.stream2.Write(array, 0, array.Length);
		}
		if (gclass443_0.Method12796() && this.patchEntryHeader)
		{
			this.sizePatchPos += this.stream2.Position;
		}
		if (array2.Length != 0)
		{
			this.stream2.Write(array2, 0, array2.Length);
		}
		this.offset += (long)(30 + array.Length + array2.Length);
		if (gclass443_0.Method12814() > 0)
		{
			this.offset += (long)gclass443_0.Method12818();
		}
		this.curEntry = gclass443_0;
		this.crc.SetNumber7041_9090();
		if (genum == GEnum77.Deflated)
		{
			this.deflater2.Reset();
			this.deflater2.SetLevel(level);
		}
		this.entrySize = 0L;
		if (gclass443_0.Method12773())
		{
			if (gclass443_0.Method12814() > 0)
			{
				this.WriteAesHeader(gclass443_0);
				return;
			}
			if (gclass443_0.Method12807() < 0L)
			{
				this.WriteEncryptionHeader(gclass443_0.Method12798() << 16);
				return;
			}
			this.WriteEncryptionHeader(gclass443_0.Method12807());
		}
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x00084754 File Offset: 0x00082954
	public void _0005_2003_2008_2007_2005_2003_200B_2008_2009_2004_200A_2008_200B_2001_2007_2003_2009_2005_200A_2008()
	{
		if (this.curEntry == null)
		{
			throw new InvalidOperationException("No open entry");
		}
		long totalOut = this.entrySize;
		if (this.curMethod == GEnum77.Deflated)
		{
			if (this.entrySize >= 0L)
			{
				base._0006_2003_2009_2001_2002_200A_2006_2008_200B_2000_2004_2009_2009_2004_200A_2005_2007_2003_2005_2003_200B_2003_2002();
				totalOut = this.deflater2.GetTotalOut();
			}
			else
			{
				this.deflater2.Reset();
			}
		}
		if (this.curEntry.Method12814() > 0)
		{
			this.stream2.Write(this.byteArray4, 0, 10);
		}
		if (this.curEntry.Method12803() < 0L)
		{
			this.curEntry.Method12804(this.entrySize);
		}
		else if (this.curEntry.Method12803() != this.entrySize)
		{
			throw new GException13("size was " + this.entrySize.ToString() + ", but I expected " + this.curEntry.Method12803().ToString());
		}
		if (this.curEntry.Method12805() < 0L)
		{
			this.curEntry.Method12806(totalOut);
		}
		else if (this.curEntry.Method12805() != totalOut)
		{
			throw new GException13("compressed size was " + totalOut.ToString() + ", but I expected " + this.curEntry.Method12805().ToString());
		}
		if (this.curEntry.Method12807() < 0L)
		{
			this.curEntry.Method12808(this.crc.GetNumber7041_9089());
		}
		else if (this.curEntry.Method12807() != this.crc.GetNumber7041_9089())
		{
			throw new GException13("crc was " + this.crc.GetNumber7041_9089().ToString() + ", but I expected " + this.curEntry.Method12807().ToString());
		}
		this.offset += totalOut;
		if (this.curEntry.Method12773())
		{
			if (this.curEntry.Method12814() > 0)
			{
				GClass443 gclass = this.curEntry;
				gclass.Method12806(gclass.Method12805() + (long)this.curEntry.Method12818());
			}
			else
			{
				GClass443 gclass2 = this.curEntry;
				gclass2.Method12806(gclass2.Method12805() + 12L);
			}
		}
		if (this.patchEntryHeader)
		{
			this.patchEntryHeader = false;
			long position = this.stream2.Position;
			this.stream2.Seek(this.crcPatchPos, SeekOrigin.Begin);
			this.WriteLeInt((int)this.curEntry.Method12807());
			if (this.curEntry.Method12796())
			{
				if (this.sizePatchPos == -1L)
				{
					throw new GException13("Entry requires zip64 but this has been turned off");
				}
				this.stream2.Seek(this.sizePatchPos, SeekOrigin.Begin);
				this.WriteLeLong(this.curEntry.Method12803());
				this.WriteLeLong(this.curEntry.Method12805());
			}
			else
			{
				this.WriteLeInt((int)this.curEntry.Method12805());
				this.WriteLeInt((int)this.curEntry.Method12803());
			}
			this.stream2.Seek(position, SeekOrigin.Begin);
		}
		if ((this.curEntry.GetNumber10005_12779() & 8) != 0)
		{
			this.WriteLeInt(134695760);
			this.WriteLeInt((int)this.curEntry.Method12807());
			if (this.curEntry.Method12796())
			{
				this.WriteLeLong(this.curEntry.Method12805());
				this.WriteLeLong(this.curEntry.Method12803());
				this.offset += 24L;
			}
			else
			{
				this.WriteLeInt((int)this.curEntry.Method12805());
				this.WriteLeInt((int)this.curEntry.Method12803());
				this.offset += 16L;
			}
		}
		this.arrayList.Add(this.curEntry);
		this.curEntry = null;
	}

	// Token: 0x06001948 RID: 6472 RVA: 0x00084B2C File Offset: 0x00082D2C
	private void WriteEncryptionHeader(long long_0)
	{
		this.offset += 12L;
		base.Method9085(base._0006_2000_2006_2003_2001_200B_2008_2001_2004_2006_2008_2006_2008_2001_2006_2004_200A_2004_2005_2007_2003_2009_2005());
		byte[] array = new byte[12];
		new Random().NextBytes(array);
		array[11] = (byte)(long_0 >> 24);
		base.Method9084(array, 0, array.Length);
		this.stream2.Write(array, 0, array.Length);
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x00016093 File Offset: 0x00014293
	private static void AddExtraDataAES(GClass443 gclass443_0, GClass438 gclass438_0)
	{
		gclass438_0.SetMemoryStream9560_12229();
		gclass438_0.Method12233(2);
		gclass438_0.Method12233(17729);
		gclass438_0.Method12231(gclass443_0.Method12816());
		gclass438_0.Method12233((int)gclass443_0.GetRecoveredType118710002_12809());
		gclass438_0.Method12230(39169);
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x00084B94 File Offset: 0x00082D94
	private void WriteAesHeader(GClass443 gclass443_0)
	{
		byte[] array;
		byte[] array2;
		base.Method9086(gclass443_0, base._0006_2000_2006_2003_2001_200B_2008_2001_2004_2006_2008_2006_2008_2001_2006_2004_200A_2004_2005_2007_2003_2009_2005(), out array, out array2);
		this.stream2.Write(array, 0, array.Length);
		this.stream2.Write(array2, 0, array2.Length);
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x00084BD4 File Offset: 0x00082DD4
	public override void Write(byte[] array, int offset, int count)
	{
		if (this.curEntry == null)
		{
			throw new InvalidOperationException("No open entry.");
		}
		if (array == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=", "Cannot be negative");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=", "Cannot be negative");
		}
		if (array.Length - offset < count)
		{
			throw new ArgumentException("Invalid offset/count combination");
		}
		this.crc.Method90912(array, offset, count);
		this.entrySize += (long)count;
		GEnum77 genum = this.curMethod;
		if (genum != GEnum77.Stored)
		{
			if (genum == GEnum77.Deflated)
			{
				base.Write(array, offset, count);
				return;
			}
		}
		else
		{
			if (base._0006_2000_2006_2003_2001_200B_2008_2001_2004_2006_2008_2006_2008_2001_2006_2004_200A_2004_2005_2007_2003_2009_2005() != null)
			{
				this.WriteEncryptedData(array, offset, count);
				return;
			}
			this.stream2.Write(array, offset, count);
		}
	}

	// Token: 0x0600194C RID: 6476 RVA: 0x00084C94 File Offset: 0x00082E94
	private void WriteEncryptedData(byte[] byte_0, int int_0, int int_1)
	{
		byte[] array = new byte[4096];
		while (int_1 > 0)
		{
			int num = (int_1 < 4096) ? int_1 : 4096;
			Array.Copy(byte_0, int_0, array, 0, num);
			base.Method9084(array, 0, num);
			this.stream2.Write(array, 0, num);
			int_1 -= num;
			int_0 += num;
		}
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x00084CF0 File Offset: 0x00082EF0
	public override void _0006_2003_2009_2001_2002_200A_2006_2008_200B_2000_2004_2009_2009_2004_200A_2005_2007_2003_2005_2003_200B_2003_2002()
	{
		if (this.arrayList == null)
		{
			return;
		}
		if (this.curEntry != null)
		{
			this._0005_2003_2008_2007_2005_2003_200B_2008_2009_2004_200A_2008_200B_2001_2007_2003_2009_2005_200A_2008();
		}
		long long_ = (long)this.arrayList.Count;
		long num = 0L;
		foreach (object obj in this.arrayList)
		{
			GClass443 gclass = (GClass443)obj;
			this.WriteLeInt(33639248);
			this.WriteLeShort(51);
			this.WriteLeShort(gclass.Method12792());
			this.WriteLeShort(gclass.GetNumber10005_12779());
			this.WriteLeShort((int)((short)gclass.Method12811()));
			this.WriteLeInt((int)gclass.Method12798());
			this.WriteLeInt((int)gclass.Method12807());
			if (!gclass.GetFlag10008_12795() && gclass.Method12805() < 4294967295L)
			{
				this.WriteLeInt((int)gclass.Method12805());
			}
			else
			{
				this.WriteLeInt(-1);
			}
			if (!gclass.GetFlag10008_12795() && gclass.Method12803() < 4294967295L)
			{
				this.WriteLeInt((int)gclass.Method12803());
			}
			else
			{
				this.WriteLeInt(-1);
			}
			byte[] array = GClass418.Method4014(gclass.GetNumber10005_12779(), gclass.GetText9996_12802());
			if (array.Length > 65535)
			{
				throw new GException13("Name too long.");
			}
			GClass438 gclass2 = new GClass438(gclass.GetByteArray10003_12812());
			if (gclass.Method12797())
			{
				gclass2.SetMemoryStream9560_12229();
				if (gclass.GetFlag10008_12795() || gclass.Method12803() >= 4294967295L)
				{
					gclass2.Method12235(gclass.Method12803());
				}
				if (gclass.GetFlag10008_12795() || gclass.Method12805() >= 4294967295L)
				{
					gclass2.Method12235(gclass.Method12805());
				}
				if (gclass.GetNumber10007_12783() >= 4294967295L)
				{
					gclass2.Method12235(gclass.GetNumber10007_12783());
				}
				gclass2.Method12230(1);
			}
			else
			{
				gclass2.Method12236(1);
			}
			if (gclass.Method12814() > 0)
			{
				GStream6.AddExtraDataAES(gclass, gclass2);
			}
			byte[] array2 = gclass2.Method12217();
			byte[] array3 = (gclass.GetText10004_12821() != null) ? GClass418.Method4014(gclass.GetNumber10005_12779(), gclass.GetText10004_12821()) : new byte[0];
			if (array3.Length > 65535)
			{
				throw new GException13("Comment too long.");
			}
			this.WriteLeShort(array.Length);
			this.WriteLeShort(array2.Length);
			this.WriteLeShort(array3.Length);
			this.WriteLeShort(0);
			this.WriteLeShort(0);
			if (gclass.Method12785() != -1)
			{
				this.WriteLeInt(gclass.Method12785());
			}
			else if (gclass.Method12823())
			{
				this.WriteLeInt(16);
			}
			else
			{
				this.WriteLeInt(0);
			}
			if (gclass.GetNumber10007_12783() >= 4294967295L)
			{
				this.WriteLeInt(-1);
			}
			else
			{
				this.WriteLeInt((int)gclass.GetNumber10007_12783());
			}
			if (array.Length != 0)
			{
				this.stream2.Write(array, 0, array.Length);
			}
			if (array2.Length != 0)
			{
				this.stream2.Write(array2, 0, array2.Length);
			}
			if (array3.Length != 0)
			{
				this.stream2.Write(array3, 0, array3.Length);
			}
			num += (long)(46 + array.Length + array2.Length + array3.Length);
		}
		GStream1 gstream = new GStream1(this.stream2);
		try
		{
			gstream._0008_2006_2000_200A_2003_200B_2002_2006_2005_200B_2008_2005_2009_2003_2000(long_, num, this.offset, this.commentBytes);
		}
		finally
		{
			((IDisposable)gstream).Dispose();
		}
		this.arrayList = null;
	}

	// Token: 0x04000BB4 RID: 2996
	private ArrayList arrayList = new ArrayList();

	// Token: 0x04000BB5 RID: 2997
	private GClass422 crc = new GClass422();

	// Token: 0x04000BB6 RID: 2998
	private GClass443 curEntry;

	// Token: 0x04000BB7 RID: 2999
	private int defaultCompressionLevel = -1;

	// Token: 0x04000BB8 RID: 3000
	private GEnum77 curMethod = GEnum77.Deflated;

	// Token: 0x04000BB9 RID: 3001
	private long entrySize;

	// Token: 0x04000BBA RID: 3002
	private long offset;

	// Token: 0x04000BBB RID: 3003
	private byte[] commentBytes = new byte[0];

	// Token: 0x04000BBC RID: 3004
	private bool patchEntryHeader;

	// Token: 0x04000BBD RID: 3005
	private long crcPatchPos = -1L;

	// Token: 0x04000BBE RID: 3006
	private long sizePatchPos = -1L;

	// Token: 0x04000BBF RID: 3007
	private GEnum79 useZip64 = (GEnum79)2;
}
