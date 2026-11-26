using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

// Token: 0x02000328 RID: 808
[ComVisible(false)]
public sealed class GClass444 : IDisposable, IEnumerable
{
	// Token: 0x17000115 RID: 277
	public GClass443 this[int int_0]
	{
		get
		{
			return (GClass443)this.entries[int_0].Clone();
		}
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x00080FE0 File Offset: 0x0007F1E0
	public GClass444(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zcC_miSk=");
		}
		this.fileName = string_0;
		this.baseStream = File.Open(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		this.isStreamOwner = true;
		try
		{
			this.ReadEntries();
		}
		catch
		{
			this.DisposeInternal(true);
			throw;
		}
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x00081060 File Offset: 0x0007F260
	public GClass444(FileStream fileStream_0)
	{
		if (fileStream_0 == null)
		{
			throw new ArgumentNullException("#=zI1WtFOk=");
		}
		if (!fileStream_0.CanSeek)
		{
			throw new ArgumentException("Stream is not seekable", "#=zI1WtFOk=");
		}
		this.baseStream = fileStream_0;
		this.fileName = fileStream_0.Name;
		this.isStreamOwner = true;
		try
		{
			this.ReadEntries();
		}
		catch
		{
			this.DisposeInternal(true);
			throw;
		}
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x000810F4 File Offset: 0x0007F2F4
	public GClass444(Stream stream_0)
	{
		if (stream_0 == null)
		{
			throw new ArgumentNullException("#=zls9YYyc=");
		}
		if (!stream_0.CanSeek)
		{
			throw new ArgumentException("Stream is not seekable", "#=zls9YYyc=");
		}
		this.baseStream = stream_0;
		this.isStreamOwner = true;
		if (this.baseStream.Length > 0L)
		{
			try
			{
				this.ReadEntries();
				return;
			}
			catch
			{
				this.DisposeInternal(true);
				throw;
			}
		}
		this.entries = new GClass443[0];
		this.isNewArchive = true;
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x0001591E File Offset: 0x00013B1E
	internal GClass444()
	{
		this.entries = new GClass443[0];
		this.isNewArchive = true;
	}

	// Token: 0x06001893 RID: 6291 RVA: 0x000811A4 File Offset: 0x0007F3A4
	private void OnKeysRequired(string string_0)
	{
		if (this.keysRequired != null)
		{
			GEventArgs4 geventArgs = new GEventArgs4(string_0, this.passwordKeys);
			this.keysRequired(this, geventArgs);
			this.passwordKeys = geventArgs.GetByteArray3608_4591();
		}
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x00015956 File Offset: 0x00013B56
	private byte[] GetPasswordKeys()
	{
		return this.passwordKeys;
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x0001595E File Offset: 0x00013B5E
	private void SetPasswordKeys(byte[] byte_0)
	{
		this.passwordKeys = byte_0;
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x00015967 File Offset: 0x00013B67
	public void SetPassword(string string_0)
	{
		if (string_0 != null && string_0.Length != 0)
		{
			this.password = string_0;
			this.passwordKeys = GClass420.Method7523(GClass418.Method4014(string_0));
			return;
		}
		this.passwordKeys = null;
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x00015994 File Offset: 0x00013B94
	private bool HasPassword()
	{
		return this.passwordKeys != null;
	}

	// Token: 0x06001898 RID: 6296 RVA: 0x000811E0 File Offset: 0x0007F3E0
	~GClass444()
	{
		this.DisposeCore(false);
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x0001599F File Offset: 0x00013B9F
	public void Close()
	{
		this.DisposeInternal(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x00081210 File Offset: 0x0007F410
	public static GClass444 Method13277(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("fileName");
		}
		FileStream fileStream = File.Create(string_0);
		return new GClass444
		{
			fileName = string_0,
			baseStream = fileStream,
			isStreamOwner = true
		};
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x0008124C File Offset: 0x0007F44C
	public static GClass444 Method13277(Stream stream_0)
	{
		if (stream_0 == null)
		{
			throw new ArgumentNullException("outStream");
		}
		if (!stream_0.CanWrite)
		{
			throw new ArgumentException("Stream is not writeable", "outStream");
		}
		if (!stream_0.CanSeek)
		{
			throw new ArgumentException("Stream is not seekable", "outStream");
		}
		return new GClass444
		{
			baseStream = stream_0
		};
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x000159AE File Offset: 0x00013BAE
	public bool GetIsStreamOwner()
	{
		return this.isStreamOwner;
	}

	// Token: 0x0600189D RID: 6301 RVA: 0x000159B6 File Offset: 0x00013BB6
	public void SetIsStreamOwner(bool bool_0)
	{
		this.isStreamOwner = bool_0;
	}

	// Token: 0x0600189E RID: 6302 RVA: 0x000159BF File Offset: 0x00013BBF
	public bool IsEmbeddedArchive()
	{
		return this.archiveOffset > 0L;
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x000159D2 File Offset: 0x00013BD2
	public bool GetIsNewArchive()
	{
		return this.isNewArchive;
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x000159DA File Offset: 0x00013BDA
	public string GetComment()
	{
		return this.comment;
	}

	// Token: 0x060018A1 RID: 6305 RVA: 0x000159E2 File Offset: 0x00013BE2
	public string GetName()
	{
		return this.fileName;
	}

	// Token: 0x060018A2 RID: 6306 RVA: 0x000159EA File Offset: 0x00013BEA
	public int GetEntryCount()
	{
		return this.entries.Length;
	}

	// Token: 0x060018A3 RID: 6307 RVA: 0x000159F4 File Offset: 0x00013BF4
	public long GetCount()
	{
		return (long)this.entries.Length;
	}

	// Token: 0x060018A4 RID: 6308 RVA: 0x000159FF File Offset: 0x00013BFF
	public IEnumerator GetEnumerator()
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		return new GClass444.GClass448(this.entries);
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x000812A4 File Offset: 0x0007F4A4
	public int FindEntry(string string_0, bool bool_0)
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		for (int i = 0; i < this.entries.Length; i++)
		{
			if (string.Compare(string_0, this.entries[i].GetText9996_12802(), bool_0, CultureInfo.InvariantCulture) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x000812F8 File Offset: 0x0007F4F8
	public GClass443 GetEntry(string string_0)
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		int num = this.FindEntry(string_0, true);
		if (num < 0)
		{
			return null;
		}
		return (GClass443)this.entries[num].Clone();
	}

	// Token: 0x060018A7 RID: 6311 RVA: 0x0008133C File Offset: 0x0007F53C
	public Stream Method13289(GClass443 gclass443_0)
	{
		if (gclass443_0 == null)
		{
			throw new ArgumentNullException("entry");
		}
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		long num = gclass443_0.GetNumber10006_12781();
		if (num < 0L || num >= (long)this.entries.Length || this.entries[(int)(checked((IntPtr)num))].GetText9996_12802() != gclass443_0.GetText9996_12802())
		{
			num = (long)this.FindEntry(gclass443_0.GetText9996_12802(), true);
			if (num < 0L)
			{
				throw new GException13("Entry cannot be found");
			}
		}
		return this.Method13289(num);
	}

	// Token: 0x060018A8 RID: 6312 RVA: 0x000813D4 File Offset: 0x0007F5D4
	public Stream Method13289(long long_0)
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		checked
		{
			long long_ = this.LocateEntry(this.entries[(int)((IntPtr)long_0)]);
			GEnum77 recoveredType118710002_ = this.entries[(int)((IntPtr)long_0)].GetRecoveredType118710002_12809();
			Stream stream = new GClass444.GStream9(this, long_, this.entries[(int)((IntPtr)long_0)].Method12805());
			if (this.entries[(int)((IntPtr)long_0)].Method12773())
			{
				stream = this.CreateDecryptionStream(stream, this.entries[(int)((IntPtr)long_0)]);
				if (stream == null)
				{
					throw new GException13("Unable to decrypt this entry");
				}
			}
			if (recoveredType118710002_ != GEnum77.Stored)
			{
				if (recoveredType118710002_ != GEnum77.Deflated)
				{
					throw new GException13("Unsupported compression method " + recoveredType118710002_.ToString());
				}
				stream = new GStream2(stream, new GClass403(true));
			}
			return stream;
		}
	}

	// Token: 0x060018A9 RID: 6313 RVA: 0x00015A1F File Offset: 0x00013C1F
	public bool Method13291(bool bool_0)
	{
		return this.Method13291(bool_0, (GEnum75)0, null);
	}

	// Token: 0x060018AA RID: 6314 RVA: 0x0008148C File Offset: 0x0007F68C
	public bool Method13291(bool bool_0, GEnum75 genum75_0, GDelegate65 gdelegate65_0)
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		GClass417 gclass = new GClass417(this);
		if (gdelegate65_0 != null)
		{
			gdelegate65_0(gclass, null);
		}
		GClass444.GEnum84 genum84_ = bool_0 ? ((GClass444.GEnum84)3) : ((GClass444.GEnum84)2);
		bool flag = true;
		try
		{
			int num = 0;
			while (flag && (long)num < this.GetCount())
			{
				if (gdelegate65_0 != null)
				{
					gclass.Method3152(this[num]);
					gclass.SetRecoveredType18782520_3151((GEnum81)1);
					gdelegate65_0(gclass, null);
				}
				try
				{
					this.TestLocalHeader(this[num], genum84_);
					goto IL_210;
				}
				catch (GException13 gexception)
				{
					gclass.Method3150();
					if (gdelegate65_0 != null)
					{
						gdelegate65_0(gclass, string.Format("Exception during test - '{0}'", gexception.Message));
					}
					if (genum75_0 == (GEnum75)0)
					{
						flag = false;
					}
					goto IL_210;
				}
				goto IL_A5;
				IL_1F5:
				if (gdelegate65_0 != null)
				{
					gclass.SetRecoveredType18782520_3151((GEnum81)3);
					gdelegate65_0(gclass, null);
				}
				num++;
				continue;
				IL_A5:
				if (!this[num].Method12824())
				{
					goto IL_1F5;
				}
				if (gdelegate65_0 != null)
				{
					gclass.SetRecoveredType18782520_3151((GEnum81)2);
					gdelegate65_0(gclass, null);
				}
				GClass422 gclass2 = new GClass422();
				using (Stream stream = this.Method13289(this[num]))
				{
					byte[] array = new byte[4096];
					long num2 = 0L;
					int num3;
					while ((num3 = stream.Read(array, 0, array.Length)) > 0)
					{
						gclass2.Method90912(array, 0, num3);
						if (gdelegate65_0 != null)
						{
							num2 += (long)num3;
							gclass.SetNumber2519_3153(num2);
							gdelegate65_0(gclass, null);
						}
					}
				}
				if (this[num].Method12807() != gclass2.GetNumber7041_9089())
				{
					gclass.Method3150();
					if (gdelegate65_0 != null)
					{
						gdelegate65_0(gclass, "CRC mismatch");
					}
					if (genum75_0 == (GEnum75)0)
					{
						flag = false;
					}
				}
				if ((this[num].GetNumber10005_12779() & 8) == 0)
				{
					goto IL_1F5;
				}
				GStream1 gstream = new GStream1(this.baseStream);
				GClass414 gclass3 = new GClass414();
				gstream._000E_2005_2006_2001_2005_2006_2000_2005_2003_2002_200B_2003_200A_2000_200B_2009_2000_2002_2009_2005_2008(this[num].Method12796(), gclass3);
				if (this[num].Method12807() != gclass3.GetNumber1962_2495())
				{
					gclass.Method3150();
				}
				if (this[num].Method12805() != gclass3.GetNumber1961_2491())
				{
					gclass.Method3150();
				}
				if (this[num].Method12803() != gclass3.GetNumber1960_2493())
				{
					gclass.Method3150();
					goto IL_1F5;
				}
				goto IL_1F5;
				IL_210:
				if (flag && bool_0)
				{
					goto IL_A5;
				}
				goto IL_1F5;
			}
			if (gdelegate65_0 != null)
			{
				gclass.SetRecoveredType18782520_3151((GEnum81)4);
				gdelegate65_0(gclass, null);
			}
		}
		catch (Exception ex)
		{
			gclass.Method3150();
			if (gdelegate65_0 != null)
			{
				gdelegate65_0(gclass, string.Format("Exception during test - '{0}'", ex.Message));
			}
		}
		if (gdelegate65_0 != null)
		{
			gclass.SetRecoveredType18782520_3151((GEnum81)5);
			gclass.Method3152(null);
			gdelegate65_0(gclass, null);
		}
		return gclass.GetNumber2518_3147() == 0;
	}

	// Token: 0x060018AB RID: 6315 RVA: 0x0008175C File Offset: 0x0007F95C
	private long TestLocalHeader(GClass443 gclass443_0, GClass444.GEnum84 genum84_0)
	{
		Stream obj = this.baseStream;
		long result;
		lock (obj)
		{
			bool flag2 = (genum84_0 & (GClass444.GEnum84)2) > (GClass444.GEnum84)0;
			bool flag3 = (genum84_0 & (GClass444.GEnum84)1) > (GClass444.GEnum84)0;
			this.baseStream.Seek(this.archiveOffset + gclass443_0.GetNumber10007_12783(), SeekOrigin.Begin);
			if (this.ReadLeUint() != 67324752U)
			{
				throw new GException13(string.Format("Wrong local header signature @{0:X}", this.archiveOffset + gclass443_0.GetNumber10007_12783()));
			}
			short num = (short)(this.ReadLeUshort() & 255);
			short num2 = (short)this.ReadLeUshort();
			short num3 = (short)this.ReadLeUshort();
			short num4 = (short)this.ReadLeUshort();
			short num5 = (short)this.ReadLeUshort();
			uint num6 = this.ReadLeUint();
			long num7 = (long)((ulong)this.ReadLeUint());
			long num8 = (long)((ulong)this.ReadLeUint());
			int num9 = (int)this.ReadLeUshort();
			int num10 = (int)this.ReadLeUshort();
			byte[] byte_ = new byte[num9];
			GClass415.Method2546(this.baseStream, byte_);
			byte[] byte_2 = new byte[num10];
			GClass415.Method2546(this.baseStream, byte_2);
			GClass438 gclass = new GClass438(byte_2);
			if (gclass.Method12226(1))
			{
				num8 = gclass.Method12237();
				num7 = gclass.Method12237();
				if ((num2 & 8) != 0)
				{
					if (num8 != -1L && num8 != gclass443_0.Method12803())
					{
						throw new GException13("Size invalid for descriptor");
					}
					if (num7 != -1L && num7 != gclass443_0.Method12805())
					{
						throw new GException13("Compressed size invalid for descriptor");
					}
				}
			}
			else if (num >= 45 && ((int)num8 == -1 || (int)num7 == -1))
			{
				throw new GException13("Required Zip64 extended information missing");
			}
			if (flag3 && gclass443_0.Method12824() && !gclass443_0.Method12825())
			{
				throw new GException13("Compression method not supported");
			}
			if (flag2)
			{
				if (num <= 63 && num != 10 && num != 11 && num != 20 && num != 21 && num != 25 && num != 27 && num != 45 && num != 46 && num != 50 && num != 51 && num != 52 && num != 61 && num != 62 && num != 63)
				{
					throw new GException13(string.Format("Version required to extract this entry is invalid ({0})", num));
				}
				if (((int)num2 & 49168) != 0)
				{
					throw new GException13("Reserved bit flags cannot be set.");
				}
				if ((num2 & 1) != 0 && num < 20)
				{
					throw new GException13(string.Format("Version required to extract this entry is too low for encryption ({0})", num));
				}
				if ((num2 & 64) != 0)
				{
					if ((num2 & 1) == 0)
					{
						throw new GException13("Strong encryption flag set but encryption flag is not set");
					}
					if (num < 50)
					{
						throw new GException13(string.Format("Version required to extract this entry is too low for encryption ({0})", num));
					}
				}
				if ((num2 & 32) != 0 && num < 27)
				{
					throw new GException13(string.Format("Patched data requires higher version than ({0})", num));
				}
				if ((int)num2 != gclass443_0.GetNumber10005_12779())
				{
					throw new GException13("Central header/local header flags mismatch");
				}
				if (gclass443_0.GetRecoveredType118710002_12809() != (GEnum77)num3)
				{
					throw new GException13("Central header/local header compression method mismatch");
				}
				if (gclass443_0.Method12792() != (int)num)
				{
					throw new GException13("Extract version mismatch");
				}
				if ((num2 & 64) != 0 && num < 62)
				{
					throw new GException13("Strong encryption flag set but version not high enough");
				}
				if ((num2 & 8192) != 0 && (num4 != 0 || num5 != 0))
				{
					throw new GException13("Header masked set but date/time values non-zero");
				}
				if ((num2 & 8) == 0 && num6 != (uint)gclass443_0.Method12807())
				{
					throw new GException13("Central header/local header crc mismatch");
				}
				if (num8 == 0L && num7 == 0L && num6 != 0U)
				{
					throw new GException13("Invalid CRC for empty entry");
				}
				if (gclass443_0.GetText9996_12802().Length > num9)
				{
					throw new GException13("File name length mismatch");
				}
				string text = GClass418.Method4012((int)num2, byte_);
				if (text != gclass443_0.GetText9996_12802())
				{
					throw new GException13("Central header and local header file name mismatch");
				}
				if (gclass443_0.Method12823())
				{
					if (num8 > 0L)
					{
						throw new GException13("Directory cannot have size");
					}
					if (gclass443_0.Method12773())
					{
						if (num7 > 14L)
						{
							throw new GException13("Directory compressed size invalid");
						}
					}
					else if (num7 > 2L)
					{
						throw new GException13("Directory compressed size invalid");
					}
				}
				if (!GClass430.Method10313(text, true))
				{
					throw new GException13("Name is invalid");
				}
			}
			if ((num2 & 8) == 0 || num8 > 0L || num7 > 0L)
			{
				if (num8 != gclass443_0.Method12803())
				{
					throw new GException13(string.Format("Size mismatch between central header({0}) and local header({1})", gclass443_0.Method12803(), num8));
				}
				if (num7 != gclass443_0.Method12805() && num7 != 4294967295L && num7 != -1L)
				{
					throw new GException13(string.Format("Compressed size mismatch between central header({0}) and local header({1})", gclass443_0.Method12805(), num7));
				}
			}
			int num11 = num9 + num10;
			result = this.archiveOffset + gclass443_0.GetNumber10007_12783() + 30L + (long)num11;
		}
		return result;
	}

	// Token: 0x060018AC RID: 6316 RVA: 0x00015A2A File Offset: 0x00013C2A
	public GInterface40 GetNameTransform()
	{
		return this.entryFactory.GetRecoveredType03711143_1668();
	}

	// Token: 0x060018AD RID: 6317 RVA: 0x00015A37 File Offset: 0x00013C37
	public void SetNameTransform(GInterface40 ginterface40_0)
	{
		this.entryFactory.Method1669(ginterface40_0);
	}

	// Token: 0x060018AE RID: 6318 RVA: 0x00015A45 File Offset: 0x00013C45
	public GInterface44 GetEntryFactory()
	{
		return this.entryFactory;
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x00015A4D File Offset: 0x00013C4D
	public void SetEntryFactory(GInterface44 ginterface44_0)
	{
		if (ginterface44_0 == null)
		{
			this.entryFactory = new GClass410();
			return;
		}
		this.entryFactory = ginterface44_0;
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x00015A65 File Offset: 0x00013C65
	public int GetBufferSize()
	{
		return this.bufferSize;
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x00015A6D File Offset: 0x00013C6D
	public void SetBufferSize(int int_0)
	{
		if (int_0 < 1024)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=", "cannot be below 1024");
		}
		if (this.bufferSize != int_0)
		{
			this.bufferSize = int_0;
			this.copyBuffer = null;
		}
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x00015A9E File Offset: 0x00013C9E
	public bool IsUpdating()
	{
		return this.arrayList != null;
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x00015AA9 File Offset: 0x00013CA9
	public GEnum79 GetUseZip64()
	{
		return this.useZip64;
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x00015AB1 File Offset: 0x00013CB1
	public void SetUseZip64(GEnum79 genum79_0)
	{
		this.useZip64 = genum79_0;
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x00081C10 File Offset: 0x0007FE10
	public void Method13303(GInterface39 ginterface39_0, GInterface42 ginterface42_0)
	{
		if (ginterface39_0 == null)
		{
			throw new ArgumentNullException("archiveStorage");
		}
		if (ginterface42_0 == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		if (this.IsEmbeddedArchive())
		{
			throw new GException13("Cannot update embedded/SFX archives");
		}
		this.archiveStorage = ginterface39_0;
		this.dataSource = ginterface42_0;
		this.hashtable = new Hashtable();
		this.arrayList = new ArrayList(this.entries.Length);
		foreach (GClass443 gclass in this.entries)
		{
			int num = this.arrayList.Add(new GClass444.GClass446(gclass));
			this.hashtable.Add(gclass.GetText9996_12802(), num);
		}
		this.arrayList.Sort(new GClass444.GClass445());
		int num2 = 0;
		foreach (object obj in this.arrayList)
		{
			GClass444.GClass446 gclass2 = (GClass444.GClass446)obj;
			if (num2 == this.arrayList.Count - 1)
			{
				break;
			}
			gclass2.SetOriginalSpan(((GClass444.GClass446)this.arrayList[num2 + 1]).GetEntry().GetNumber10007_12783() - gclass2.GetEntry().GetNumber10007_12783());
			num2++;
		}
		this.entryCount = (long)this.arrayList.Count;
		this.hasEntryChanges = false;
		this.hasCommentChanges = false;
		this.pendingComment = null;
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x00015ABA File Offset: 0x00013CBA
	public void Method13303(GInterface39 ginterface39_0)
	{
		this.Method13303(ginterface39_0, new GClass413());
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x00015AC8 File Offset: 0x00013CC8
	public void Method13303()
	{
		if (this.GetName() == null)
		{
			this.Method13303(new GClass425(), new GClass413());
			return;
		}
		this.Method13303(new GClass424(this), new GClass413());
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x00081DA0 File Offset: 0x0007FFA0
	public void CommitUpdate()
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		this.CheckUpdating();
		try
		{
			this.hashtable.Clear();
			this.hashtable = null;
			if (this.hasEntryChanges)
			{
				this.RunUpdates();
			}
			else if (this.hasCommentChanges)
			{
				this.UpdateCommentOnly();
			}
			else if (this.entries.Length == 0)
			{
				byte[] byte_ = (this.pendingComment != null) ? this.pendingComment.GetRawBytes() : GClass418.Method4014(this.comment);
				GStream1 gstream = new GStream1(this.baseStream);
				try
				{
					gstream._0008_2006_2000_200A_2003_200B_2002_2006_2005_200B_2008_2005_2009_2003_2000(0L, 0L, 0L, byte_);
				}
				finally
				{
					((IDisposable)gstream).Dispose();
				}
			}
		}
		finally
		{
			this.CleanupUpdate();
		}
	}

	// Token: 0x060018B9 RID: 6329 RVA: 0x00015AF4 File Offset: 0x00013CF4
	public void AbortUpdate()
	{
		this.CleanupUpdate();
	}

	// Token: 0x060018BA RID: 6330 RVA: 0x00081E80 File Offset: 0x00080080
	public void SetComment(string string_0)
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		this.CheckUpdating();
		this.pendingComment = new GClass444.GClass447(string_0);
		if (this.pendingComment.GetRawLength() > 65535)
		{
			this.pendingComment = null;
			throw new GException13("Comment length exceeds maximum - 65535");
		}
		this.hasCommentChanges = true;
	}

	// Token: 0x060018BB RID: 6331 RVA: 0x00081EE0 File Offset: 0x000800E0
	private void AddOrReplaceUpdate(GClass444.GClass446 gclass446_0)
	{
		this.hasEntryChanges = true;
		int num = this.Method13338(gclass446_0.GetEntry().GetText9996_12802());
		if (num >= 0)
		{
			if (this.arrayList[num] == null)
			{
				this.entryCount += 1L;
			}
			this.arrayList[num] = gclass446_0;
			return;
		}
		num = this.arrayList.Add(gclass446_0);
		this.entryCount += 1L;
		this.hashtable.Add(gclass446_0.GetEntry().GetText9996_12802(), num);
	}

	// Token: 0x060018BC RID: 6332 RVA: 0x00081F7C File Offset: 0x0008017C
	public void Method13310(string string_0, GEnum77 genum77_0, bool bool_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("fileName");
		}
		if (this.isDisposed)
		{
			throw new ObjectDisposedException("ZipFile");
		}
		if (!GClass443.Method12825(genum77_0))
		{
			throw new ArgumentOutOfRangeException("compressionMethod");
		}
		this.CheckUpdating();
		this.hasEntryChanges = true;
		GClass443 gclass = this.GetEntryFactory().Method16802(string_0);
		gclass.Method12776(bool_0);
		gclass.Method12810(genum77_0);
		this.AddOrReplaceUpdate(new GClass444.GClass446(string_0, gclass));
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x00081FF4 File Offset: 0x000801F4
	public void Method13310(string string_0, GEnum77 genum77_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("fileName");
		}
		if (!GClass443.Method12825(genum77_0))
		{
			throw new ArgumentOutOfRangeException("compressionMethod");
		}
		this.CheckUpdating();
		this.hasEntryChanges = true;
		GClass443 gclass = this.GetEntryFactory().Method16802(string_0);
		gclass.Method12810(genum77_0);
		this.AddOrReplaceUpdate(new GClass444.GClass446(string_0, gclass));
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x00015AFC File Offset: 0x00013CFC
	public void Method13310(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zVhQsvQQ=");
		}
		this.CheckUpdating();
		this.AddOrReplaceUpdate(new GClass444.GClass446(string_0, this.GetEntryFactory().Method16802(string_0)));
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x00015B2A File Offset: 0x00013D2A
	public void Method13310(string string_0, string string_1)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zVhQsvQQ=");
		}
		if (string_1 == null)
		{
			throw new ArgumentNullException("#=zRBjuzko=");
		}
		this.CheckUpdating();
		this.AddOrReplaceUpdate(new GClass444.GClass446(string_0, this.GetEntryFactory().Method16802(string_0, string_1, true)));
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x00015B68 File Offset: 0x00013D68
	public void Method13310(GInterface46 ginterface46_0, string string_0)
	{
		if (ginterface46_0 == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		if (string_0 == null)
		{
			throw new ArgumentNullException("entryName");
		}
		this.CheckUpdating();
		this.AddOrReplaceUpdate(new GClass444.GClass446(ginterface46_0, this.GetEntryFactory().Method16802(string_0, false)));
	}

	// Token: 0x060018C1 RID: 6337 RVA: 0x00082050 File Offset: 0x00080250
	public void Method13310(GInterface46 ginterface46_0, string string_0, GEnum77 genum77_0)
	{
		if (ginterface46_0 == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		if (string_0 == null)
		{
			throw new ArgumentNullException("entryName");
		}
		this.CheckUpdating();
		GClass443 gclass = this.GetEntryFactory().Method16802(string_0, false);
		gclass.Method12810(genum77_0);
		this.AddOrReplaceUpdate(new GClass444.GClass446(ginterface46_0, gclass));
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x000820A4 File Offset: 0x000802A4
	public void Method13310(GInterface46 ginterface46_0, string string_0, GEnum77 genum77_0, bool bool_0)
	{
		if (ginterface46_0 == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		if (string_0 == null)
		{
			throw new ArgumentNullException("entryName");
		}
		this.CheckUpdating();
		GClass443 gclass = this.GetEntryFactory().Method16802(string_0, false);
		gclass.Method12776(bool_0);
		gclass.Method12810(genum77_0);
		this.AddOrReplaceUpdate(new GClass444.GClass446(ginterface46_0, gclass));
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x00015BA5 File Offset: 0x00013DA5
	public void Method13310(GClass443 gclass443_0)
	{
		if (gclass443_0 == null)
		{
			throw new ArgumentNullException("entry");
		}
		this.CheckUpdating();
		if (gclass443_0.Method12803() != 0L || gclass443_0.Method12805() != 0L)
		{
			throw new GException13("Entry cannot have any data");
		}
		this.AddOrReplaceUpdate(new GClass444.GClass446((GClass444.GEnum83)2, gclass443_0));
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x00082100 File Offset: 0x00080300
	public void AddDirectory(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zTKljP6Q=");
		}
		this.CheckUpdating();
		GClass443 gclass443_ = this.GetEntryFactory().Method16832(string_0);
		this.AddOrReplaceUpdate(new GClass444.GClass446((GClass444.GEnum83)2, gclass443_));
	}

	// Token: 0x060018C5 RID: 6341 RVA: 0x0008213C File Offset: 0x0008033C
	public bool Method13319(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zVhQsvQQ=");
		}
		this.CheckUpdating();
		int num = this.Method13338(string_0);
		if (num < 0 || this.arrayList[num] == null)
		{
			throw new GException13("Cannot find entry to delete");
		}
		bool result = true;
		this.hasEntryChanges = true;
		this.arrayList[num] = null;
		this.entryCount -= 1L;
		return result;
	}

	// Token: 0x060018C6 RID: 6342 RVA: 0x000821B0 File Offset: 0x000803B0
	public void Method13319(GClass443 gclass443_0)
	{
		if (gclass443_0 == null)
		{
			throw new ArgumentNullException("entry");
		}
		this.CheckUpdating();
		int num = this.Method13338(gclass443_0);
		if (num < 0)
		{
			throw new GException13("Cannot find entry to delete");
		}
		this.hasEntryChanges = true;
		this.arrayList[num] = null;
		this.entryCount -= 1L;
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x00015BE3 File Offset: 0x00013DE3
	private void WriteLeShort(int int_0)
	{
		this.baseStream.WriteByte((byte)int_0);
		this.baseStream.WriteByte((byte)(int_0 >> 8));
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x00015BE3 File Offset: 0x00013DE3
	private void WriteLeUshort(ushort ushort_0)
	{
		this.baseStream.WriteByte((byte)ushort_0);
		this.baseStream.WriteByte((byte)(ushort_0 >> 8));
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x00015C01 File Offset: 0x00013E01
	private void WriteLeInt(int int_0)
	{
		this.WriteLeShort(int_0 & 65535);
		this.WriteLeShort(int_0 >> 16);
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x00015C1A File Offset: 0x00013E1A
	private void WriteLeUint(uint uint_0)
	{
		this.WriteLeUshort((ushort)uint_0);
		this.WriteLeUshort((ushort)(uint_0 >> 16));
	}

	// Token: 0x060018CB RID: 6347 RVA: 0x00015C2F File Offset: 0x00013E2F
	private void WriteLeLong(long long_0)
	{
		this.WriteLeInt((int)(long_0 & 4294967295L));
		this.WriteLeInt((int)(long_0 >> 32));
	}

	// Token: 0x060018CC RID: 6348 RVA: 0x00015C4E File Offset: 0x00013E4E
	private void WriteLeUlong(ulong ulong_0)
	{
		this.WriteLeUint((uint)(ulong_0 & 4294967295UL));
		this.WriteLeUint((uint)(ulong_0 >> 32));
	}

	// Token: 0x060018CD RID: 6349 RVA: 0x00082214 File Offset: 0x00080414
	private void WriteLocalEntryHeader(GClass444.GClass446 gclass446_0)
	{
		GClass443 outEntry = gclass446_0.GetOutEntry();
		outEntry.SetNumber10007_12784(this.baseStream.Position);
		if (gclass446_0.GetCommand() != (GClass444.GEnum83)0)
		{
			if (outEntry.GetRecoveredType118710002_12809() == GEnum77.Deflated)
			{
				if (outEntry.Method12803() == 0L)
				{
					outEntry.Method12806(outEntry.Method12803());
					outEntry.Method12808(0L);
					outEntry.Method12810(GEnum77.Stored);
				}
			}
			else if (outEntry.GetRecoveredType118710002_12809() == GEnum77.Stored)
			{
				outEntry.SetNumber10005_12780(outEntry.GetNumber10005_12779() & -9);
			}
			if (this.HasPassword())
			{
				outEntry.Method12774(true);
				if (outEntry.Method12807() < 0L)
				{
					outEntry.SetNumber10005_12780(outEntry.GetNumber10005_12779() | 8);
				}
			}
			else
			{
				outEntry.Method12774(false);
			}
			GEnum79 genum = this.useZip64;
			if (genum != (GEnum79)1)
			{
				if (genum == (GEnum79)2 && outEntry.Method12803() < 0L)
				{
					outEntry.SetFlag10008_12794();
				}
			}
			else
			{
				outEntry.SetFlag10008_12794();
			}
		}
		this.WriteLeInt(67324752);
		this.WriteLeShort(outEntry.Method12792());
		this.WriteLeShort(outEntry.GetNumber10005_12779());
		this.WriteLeShort((int)((byte)outEntry.GetRecoveredType118710002_12809()));
		this.WriteLeInt((int)outEntry.Method12798());
		if (!outEntry.Method12772())
		{
			gclass446_0.SetCrcPatchOffset(this.baseStream.Position);
			this.WriteLeInt(0);
		}
		else
		{
			this.WriteLeInt((int)outEntry.Method12807());
		}
		if (outEntry.Method12796())
		{
			this.WriteLeInt(-1);
			this.WriteLeInt(-1);
		}
		else
		{
			if (outEntry.Method12805() < 0L || outEntry.Method12803() < 0L)
			{
				gclass446_0.SetSizePatchOffset(this.baseStream.Position);
			}
			this.WriteLeInt((int)outEntry.Method12805());
			this.WriteLeInt((int)outEntry.Method12803());
		}
		byte[] array = GClass418.Method4014(outEntry.GetNumber10005_12779(), outEntry.GetText9996_12802());
		if (array.Length > 65535)
		{
			throw new GException13("Entry name too long.");
		}
		GClass438 gclass = new GClass438(outEntry.GetByteArray10003_12812());
		if (outEntry.Method12796())
		{
			gclass.SetMemoryStream9560_12229();
			gclass.Method12235(outEntry.Method12803());
			gclass.Method12235(outEntry.Method12805());
			gclass.Method12230(1);
		}
		else
		{
			gclass.Method12236(1);
		}
		outEntry.Method12813(gclass.Method12217());
		this.WriteLeShort(array.Length);
		this.WriteLeShort(outEntry.GetByteArray10003_12812().Length);
		if (array.Length != 0)
		{
			this.baseStream.Write(array, 0, array.Length);
		}
		if (outEntry.Method12796())
		{
			if (!gclass.Method12226(1))
			{
				throw new GException13("Internal error cannot find extra data");
			}
			gclass446_0.SetSizePatchOffset(this.baseStream.Position + (long)gclass.GetNumber9557_12224());
		}
		if (outEntry.GetByteArray10003_12812().Length != 0)
		{
			this.baseStream.Write(outEntry.GetByteArray10003_12812(), 0, outEntry.GetByteArray10003_12812().Length);
		}
	}

	// Token: 0x060018CE RID: 6350 RVA: 0x000824C0 File Offset: 0x000806C0
	private int WriteCentralEntryHeader(GClass443 gclass443_0)
	{
		if (gclass443_0.Method12805() < 0L)
		{
			throw new GException13("Attempt to write central directory entry with unknown csize");
		}
		if (gclass443_0.Method12803() < 0L)
		{
			throw new GException13("Attempt to write central directory entry with unknown size");
		}
		if (gclass443_0.Method12807() < 0L)
		{
			throw new GException13("Attempt to write central directory entry with unknown crc");
		}
		this.WriteLeInt(33639248);
		this.WriteLeShort(51);
		this.WriteLeShort(gclass443_0.Method12792());
		this.WriteLeShort(gclass443_0.GetNumber10005_12779());
		this.WriteLeShort((int)((byte)gclass443_0.GetRecoveredType118710002_12809()));
		this.WriteLeInt((int)gclass443_0.Method12798());
		this.WriteLeInt((int)gclass443_0.Method12807());
		if (!gclass443_0.GetFlag10008_12795() && gclass443_0.Method12805() < 4294967295L)
		{
			this.WriteLeInt((int)(gclass443_0.Method12805() & 4294967295L));
		}
		else
		{
			this.WriteLeInt(-1);
		}
		if (!gclass443_0.GetFlag10008_12795() && gclass443_0.Method12803() < 4294967295L)
		{
			this.WriteLeInt((int)gclass443_0.Method12803());
		}
		else
		{
			this.WriteLeInt(-1);
		}
		byte[] array = GClass418.Method4014(gclass443_0.GetNumber10005_12779(), gclass443_0.GetText9996_12802());
		if (array.Length > 65535)
		{
			throw new GException13("Entry name is too long.");
		}
		this.WriteLeShort(array.Length);
		GClass438 gclass = new GClass438(gclass443_0.GetByteArray10003_12812());
		if (gclass443_0.Method12797())
		{
			gclass.SetMemoryStream9560_12229();
			if (gclass443_0.Method12803() >= 4294967295L || this.useZip64 == (GEnum79)1)
			{
				gclass.Method12235(gclass443_0.Method12803());
			}
			if (gclass443_0.Method12805() >= 4294967295L || this.useZip64 == (GEnum79)1)
			{
				gclass.Method12235(gclass443_0.Method12805());
			}
			if (gclass443_0.GetNumber10007_12783() >= 4294967295L)
			{
				gclass.Method12235(gclass443_0.GetNumber10007_12783());
			}
			gclass.Method12230(1);
		}
		else
		{
			gclass.Method12236(1);
		}
		byte[] array2 = gclass.Method12217();
		this.WriteLeShort(array2.Length);
		this.WriteLeShort((gclass443_0.GetText10004_12821() != null) ? gclass443_0.GetText10004_12821().Length : 0);
		this.WriteLeShort(0);
		this.WriteLeShort(0);
		if (gclass443_0.Method12785() != -1)
		{
			this.WriteLeInt(gclass443_0.Method12785());
		}
		else if (gclass443_0.Method12823())
		{
			this.WriteLeUint(16U);
		}
		else
		{
			this.WriteLeUint(0U);
		}
		if (gclass443_0.GetNumber10007_12783() >= 4294967295L)
		{
			this.WriteLeUint(uint.MaxValue);
		}
		else
		{
			this.WriteLeUint((uint)gclass443_0.GetNumber10007_12783());
		}
		if (array.Length != 0)
		{
			this.baseStream.Write(array, 0, array.Length);
		}
		if (array2.Length != 0)
		{
			this.baseStream.Write(array2, 0, array2.Length);
		}
		byte[] array3 = (gclass443_0.GetText10004_12821() != null) ? Encoding.ASCII.GetBytes(gclass443_0.GetText10004_12821()) : new byte[0];
		if (array3.Length != 0)
		{
			this.baseStream.Write(array3, 0, array3.Length);
		}
		return 46 + array.Length + array2.Length + array3.Length;
	}

	// Token: 0x060018CF RID: 6351 RVA: 0x00015C6D File Offset: 0x00013E6D
	private void CleanupUpdate()
	{
		this.dataSource = null;
		this.arrayList = null;
		this.hashtable = null;
		if (this.archiveStorage != null)
		{
			this.archiveStorage.Method7561();
			this.archiveStorage = null;
		}
	}

	// Token: 0x060018D0 RID: 6352 RVA: 0x0008279C File Offset: 0x0008099C
	private string TransformEntryKey(string string_0)
	{
		GInterface40 nameTransform = this.GetNameTransform();
		if (nameTransform == null)
		{
			return string_0;
		}
		return nameTransform.Method10309(string_0);
	}

	// Token: 0x060018D1 RID: 6353 RVA: 0x000827BC File Offset: 0x000809BC
	private string Method13331(string string_0)
	{
		GInterface40 nameTransform = this.GetNameTransform();
		if (nameTransform == null)
		{
			return string_0;
		}
		return nameTransform.Method10308(string_0);
	}

	// Token: 0x060018D2 RID: 6354 RVA: 0x00015C9E File Offset: 0x00013E9E
	private byte[] GetCopyBuffer()
	{
		if (this.copyBuffer == null)
		{
			this.copyBuffer = new byte[this.bufferSize];
		}
		return this.copyBuffer;
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x000827DC File Offset: 0x000809DC
	private void CopyDescriptor(GClass444.GClass446 gclass446_0, Stream stream_0, Stream stream_1)
	{
		int i = this.GetDescriptorSize(gclass446_0);
		if (i <= 0)
		{
			return;
		}
		byte[] array = this.GetCopyBuffer();
		while (i > 0)
		{
			int count = Math.Min(array.Length, i);
			int num = stream_1.Read(array, 0, count);
			if (num <= 0)
			{
				throw new GException13("Unxpected end of stream");
			}
			stream_0.Write(array, 0, num);
			i -= num;
		}
	}

	// Token: 0x060018D4 RID: 6356 RVA: 0x00082838 File Offset: 0x00080A38
	private void CopyEntryData(GClass444.GClass446 gclass446_0, Stream stream_0, Stream stream_1, long long_0, bool bool_0)
	{
		if (stream_0 == stream_1)
		{
			throw new InvalidOperationException("Destination and source are the same");
		}
		GClass422 gclass = new GClass422();
		byte[] array = this.GetCopyBuffer();
		long num = long_0;
		long num2 = 0L;
		do
		{
			int num3 = array.Length;
			if (long_0 < (long)num3)
			{
				num3 = (int)long_0;
			}
			int num4 = stream_1.Read(array, 0, num3);
			if (num4 > 0)
			{
				if (bool_0)
				{
					gclass.Method90912(array, 0, num4);
				}
				stream_0.Write(array, 0, num4);
				long_0 -= (long)num4;
				num2 += (long)num4;
			}
			if (num4 <= 0)
			{
				break;
			}
		}
		while (long_0 > 0L);
		if (num2 != num)
		{
			throw new GException13(string.Format("Failed to copy bytes expected {0} read {1}", num, num2));
		}
		if (bool_0)
		{
			gclass446_0.GetOutEntry().Method12808(gclass.GetNumber7041_9089());
		}
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x00082908 File Offset: 0x00080B08
	private int GetDescriptorSize(GClass444.GClass446 gclass446_0)
	{
		int result = 0;
		if ((gclass446_0.GetEntry().GetNumber10005_12779() & 8) != 0)
		{
			result = 12;
			if (gclass446_0.GetEntry().Method12796())
			{
				result = 20;
			}
		}
		return result;
	}

	// Token: 0x060018D6 RID: 6358 RVA: 0x0008293C File Offset: 0x00080B3C
	private void MoveDescriptor(GClass444.GClass446 gclass446_0, Stream stream_0, ref long long_0, long long_1)
	{
		int i = this.GetDescriptorSize(gclass446_0);
		while (i > 0)
		{
			int count = i;
			byte[] buffer = this.GetCopyBuffer();
			stream_0.Position = long_1;
			int num = stream_0.Read(buffer, 0, count);
			if (num <= 0)
			{
				throw new GException13("Unxpected end of stream");
			}
			stream_0.Position = long_0;
			stream_0.Write(buffer, 0, num);
			i -= num;
			long_0 += (long)num;
			long_1 += (long)num;
		}
	}

	// Token: 0x060018D7 RID: 6359 RVA: 0x000829A8 File Offset: 0x00080BA8
	private void MoveCompressedData(GClass444.GClass446 gclass446_0, Stream stream_0, bool bool_0, ref long long_0, ref long long_1)
	{
		long num = gclass446_0.GetEntry().Method12805();
		GClass422 gclass = new GClass422();
		byte[] array = this.GetCopyBuffer();
		long num2 = num;
		long num3 = 0L;
		do
		{
			int num4 = array.Length;
			if (num < (long)num4)
			{
				num4 = (int)num;
			}
			stream_0.Position = long_1;
			int num5 = stream_0.Read(array, 0, num4);
			if (num5 > 0)
			{
				if (bool_0)
				{
					gclass.Method90912(array, 0, num5);
				}
				stream_0.Position = long_0;
				stream_0.Write(array, 0, num5);
				long_0 += (long)num5;
				long_1 += (long)num5;
				num -= (long)num5;
				num3 += (long)num5;
			}
			if (num5 <= 0)
			{
				break;
			}
		}
		while (num > 0L);
		if (num3 != num2)
		{
			throw new GException13(string.Format("Failed to copy bytes expected {0} read {1}", num2, num3));
		}
		if (bool_0)
		{
			gclass446_0.GetOutEntry().Method12808(gclass.GetNumber7041_9089());
		}
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x00082A98 File Offset: 0x00080C98
	private int Method13338(GClass443 gclass443_0)
	{
		int result = -1;
		string key = this.TransformEntryKey(gclass443_0.GetText9996_12802());
		if (this.hashtable.ContainsKey(key))
		{
			result = (int)this.hashtable[key];
		}
		return result;
	}

	// Token: 0x060018D9 RID: 6361 RVA: 0x00082AD8 File Offset: 0x00080CD8
	private int Method13338(string string_0)
	{
		int result = -1;
		string key = this.TransformEntryKey(string_0);
		if (this.hashtable.ContainsKey(key))
		{
			result = (int)this.hashtable[key];
		}
		return result;
	}

	// Token: 0x060018DA RID: 6362 RVA: 0x00082B10 File Offset: 0x00080D10
	private Stream CreateOutputStream(GClass443 gclass443_0)
	{
		Stream stream_ = this.baseStream;
		if (gclass443_0.Method12773())
		{
			stream_ = this.CreateEncryptionStream(stream_, gclass443_0);
		}
		GEnum77 recoveredType118710002_ = gclass443_0.GetRecoveredType118710002_12809();
		if (recoveredType118710002_ == GEnum77.Stored)
		{
			return new GClass444.GStream10(stream_);
		}
		if (recoveredType118710002_ != GEnum77.Deflated)
		{
			throw new GException13("Unknown compression method " + gclass443_0.GetRecoveredType118710002_12809().ToString());
		}
		GStream5 gstream = new GStream5(stream_, new GClass400(9, true));
		gstream._0005_2000_200A_200A_2009_200A_2006_2009_200A_2003_2003_2006_2006(false);
		return gstream;
	}

	// Token: 0x060018DB RID: 6363 RVA: 0x00082B84 File Offset: 0x00080D84
	private void AddEntry(GClass444 gclass444_0, GClass444.GClass446 gclass446_0)
	{
		Stream stream = null;
		if (gclass446_0.GetEntry().Method12824())
		{
			stream = gclass446_0.GetSourceStream();
			if (stream == null)
			{
				stream = this.dataSource.Method2040(gclass446_0.GetEntry(), gclass446_0.GetFileName());
			}
		}
		if (stream != null)
		{
			using (stream)
			{
				long length = stream.Length;
				if (gclass446_0.GetOutEntry().Method12803() < 0L)
				{
					gclass446_0.GetOutEntry().Method12804(length);
				}
				else if (gclass446_0.GetOutEntry().Method12803() != length)
				{
					throw new GException13("Entry size/stream size mismatch");
				}
				gclass444_0.WriteLocalEntryHeader(gclass446_0);
				long position = gclass444_0.baseStream.Position;
				using (Stream stream3 = gclass444_0.CreateOutputStream(gclass446_0.GetOutEntry()))
				{
					this.CopyEntryData(gclass446_0, stream3, stream, length, true);
				}
				long position2 = gclass444_0.baseStream.Position;
				gclass446_0.GetOutEntry().Method12806(position2 - position);
				if ((gclass446_0.GetOutEntry().GetNumber10005_12779() & 8) == 8)
				{
					new GStream1(gclass444_0.baseStream)._000E_200B_2000_2005_2001_2005_200A_2004_2008_2002_2000_2006_2005_2004_2007_2002_2002_2008_200A_2003_2007_2004_200B(gclass446_0.GetOutEntry());
				}
				return;
			}
		}
		gclass444_0.WriteLocalEntryHeader(gclass446_0);
		gclass446_0.GetOutEntry().Method12806(0L);
	}

	// Token: 0x060018DC RID: 6364 RVA: 0x00082CD0 File Offset: 0x00080ED0
	private void ModifyEntry(GClass444 gclass444_0, GClass444.GClass446 gclass446_0)
	{
		gclass444_0.WriteLocalEntryHeader(gclass446_0);
		long position = gclass444_0.baseStream.Position;
		if (gclass446_0.GetEntry().Method12824() && gclass446_0.GetFileName() != null)
		{
			using (Stream stream = gclass444_0.CreateOutputStream(gclass446_0.GetOutEntry()))
			{
				using (Stream stream2 = this.Method13289(gclass446_0.GetEntry()))
				{
					this.CopyEntryData(gclass446_0, stream, stream2, stream2.Length, true);
				}
			}
		}
		long position2 = gclass444_0.baseStream.Position;
		gclass446_0.GetEntry().Method12806(position2 - position);
	}

	// Token: 0x060018DD RID: 6365 RVA: 0x00082D7C File Offset: 0x00080F7C
	private void RelocateEntry(GClass444 gclass444_0, GClass444.GClass446 gclass446_0, ref long long_0)
	{
		bool flag = false;
		if (gclass446_0.GetEntry().GetNumber10007_12783() == long_0)
		{
			flag = true;
		}
		if (!flag)
		{
			this.baseStream.Position = long_0;
			gclass444_0.WriteLocalEntryHeader(gclass446_0);
			long_0 = this.baseStream.Position;
		}
		long num = 0L;
		long num2 = gclass446_0.GetEntry().GetNumber10007_12783() + 26L;
		this.baseStream.Seek(num2, SeekOrigin.Begin);
		uint num3 = (uint)this.ReadLeUshort();
		uint num4 = (uint)this.ReadLeUshort();
		num = this.baseStream.Position + (long)((ulong)num3) + (long)((ulong)num4);
		if (!flag)
		{
			if (gclass446_0.GetEntry().Method12805() > 0L)
			{
				this.MoveCompressedData(gclass446_0, this.baseStream, false, ref long_0, ref num);
			}
			this.MoveDescriptor(gclass446_0, this.baseStream, ref long_0, num);
			return;
		}
		if (gclass446_0.GetOriginalSpan() != -1L)
		{
			long_0 += gclass446_0.GetOriginalSpan();
			return;
		}
		long_0 += num - num2 + 26L + gclass446_0.GetEntry().Method12805() + (long)this.GetDescriptorSize(gclass446_0);
	}

	// Token: 0x060018DE RID: 6366 RVA: 0x00082E90 File Offset: 0x00081090
	private void CopyEntry(GClass444 gclass444_0, GClass444.GClass446 gclass446_0)
	{
		gclass444_0.WriteLocalEntryHeader(gclass446_0);
		if (gclass446_0.GetEntry().Method12805() > 0L)
		{
			long offset = gclass446_0.GetEntry().GetNumber10007_12783() + 26L;
			this.baseStream.Seek(offset, SeekOrigin.Begin);
			uint num = (uint)this.ReadLeUshort();
			uint num2 = (uint)this.ReadLeUshort();
			this.baseStream.Seek((long)((ulong)(num + num2)), SeekOrigin.Current);
			this.CopyEntryData(gclass446_0, gclass444_0.baseStream, this.baseStream, gclass446_0.GetEntry().Method12805(), false);
		}
		this.CopyDescriptor(gclass446_0, gclass444_0.baseStream, this.baseStream);
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x00015CBF File Offset: 0x00013EBF
	private void Method13345(Stream stream_0)
	{
		if (stream_0 == null)
		{
			throw new GException13("Failed to reopen archive - no source");
		}
		this.isNewArchive = false;
		this.baseStream = stream_0;
		this.ReadEntries();
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x00015CE3 File Offset: 0x00013EE3
	private void Method13345()
	{
		if (this.GetName() == null)
		{
			throw new InvalidOperationException("Name is not known cannot Reopen");
		}
		this.Method13345(File.Open(this.GetName(), FileMode.Open, FileAccess.Read, FileShare.Read));
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x00082F30 File Offset: 0x00081130
	private void UpdateCommentOnly()
	{
		long length = this.baseStream.Length;
		GStream1 gstream;
		if (this.archiveStorage.GetRecoveredType07366813_8757() == (GEnum76)0)
		{
			gstream = new GStream1(this.archiveStorage.Method7559(this.baseStream));
			gstream._0005_2004_2002_2004_2008_2008_2006_2004_2004_2000_2000_2002_2006_2000_2000_2003_2008_200A_2004_200B_2001_2005_2001_2001(true);
			this.baseStream.Close();
			this.baseStream = null;
		}
		else if (this.archiveStorage.GetRecoveredType07366813_8757() == (GEnum76)1)
		{
			this.baseStream = this.archiveStorage.Method7560(this.baseStream);
			gstream = new GStream1(this.baseStream);
		}
		else
		{
			this.baseStream.Close();
			this.baseStream = null;
			gstream = new GStream1(this.GetName());
		}
		using (gstream)
		{
			if (gstream._0003_2000_2003_2001_2003_2009_2000_2003_2005_2002_2008_2004(101010256, length, 22, 65535) < 0L)
			{
				throw new GException13("Cannot find central directory");
			}
			gstream.Position += 16L;
			byte[] rawBytes = this.pendingComment.GetRawBytes();
			gstream._0003_2005_2003_2009_2009_2004_2003_2005_2006_2002_2006_2002_2006_2007_2000_200B_2005_2004_2003_2000_2003_2001_2004_2009(rawBytes.Length);
			gstream.Write(rawBytes, 0, rawBytes.Length);
			gstream.SetLength(gstream.Position);
		}
		if (this.archiveStorage.GetRecoveredType07366813_8757() == (GEnum76)0)
		{
			this.Method13345(this.archiveStorage.Method7558());
			return;
		}
		this.ReadEntries();
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x0008308C File Offset: 0x0008128C
	private void RunUpdates()
	{
		long num = 0L;
		long length = 0L;
		bool flag = false;
		long position = 0L;
		GClass444 gclass;
		if (this.GetIsNewArchive())
		{
			gclass = this;
			gclass.baseStream.Position = 0L;
			flag = true;
		}
		else if (this.archiveStorage.GetRecoveredType07366813_8757() == (GEnum76)1)
		{
			gclass = this;
			gclass.baseStream.Position = 0L;
			flag = true;
			this.arrayList.Sort(new GClass444.GClass445());
		}
		else
		{
			gclass = GClass444.Method13277(this.archiveStorage.Method7557());
			gclass.SetUseZip64(this.GetUseZip64());
			if (this.passwordKeys != null)
			{
				gclass.passwordKeys = (byte[])this.passwordKeys.Clone();
			}
		}
		try
		{
			foreach (object obj in this.arrayList)
			{
				GClass444.GClass446 gclass2 = (GClass444.GClass446)obj;
				if (gclass2 != null)
				{
					switch (gclass2.GetCommand())
					{
					case (GClass444.GEnum83)0:
						if (flag)
						{
							this.RelocateEntry(gclass, gclass2, ref position);
						}
						else
						{
							this.CopyEntry(gclass, gclass2);
						}
						break;
					case (GClass444.GEnum83)1:
						this.ModifyEntry(gclass, gclass2);
						break;
					case (GClass444.GEnum83)2:
						if (!this.GetIsNewArchive() && flag)
						{
							gclass.baseStream.Position = position;
						}
						this.AddEntry(gclass, gclass2);
						if (flag)
						{
							position = gclass.baseStream.Position;
						}
						break;
					}
				}
			}
			if (!this.GetIsNewArchive() && flag)
			{
				gclass.baseStream.Position = position;
			}
			long position2 = gclass.baseStream.Position;
			foreach (object obj2 in this.arrayList)
			{
				GClass444.GClass446 gclass3 = (GClass444.GClass446)obj2;
				if (gclass3 != null)
				{
					num += (long)gclass.WriteCentralEntryHeader(gclass3.GetOutEntry());
				}
			}
			byte[] byte_ = (this.pendingComment != null) ? this.pendingComment.GetRawBytes() : GClass418.Method4014(this.comment);
			GStream1 gstream = new GStream1(gclass.baseStream);
			try
			{
				gstream._0008_2006_2000_200A_2003_200B_2002_2006_2005_200B_2008_2005_2009_2003_2000(this.entryCount, num, position2, byte_);
			}
			finally
			{
				((IDisposable)gstream).Dispose();
			}
			length = gclass.baseStream.Position;
			foreach (object obj3 in this.arrayList)
			{
				GClass444.GClass446 gclass4 = (GClass444.GClass446)obj3;
				if (gclass4 != null)
				{
					if (gclass4.GetCrcPatchOffset() > 0L && gclass4.GetOutEntry().Method12805() > 0L)
					{
						gclass.baseStream.Position = gclass4.GetCrcPatchOffset();
						gclass.WriteLeInt((int)gclass4.GetOutEntry().Method12807());
					}
					if (gclass4.GetSizePatchOffset() > 0L)
					{
						gclass.baseStream.Position = gclass4.GetSizePatchOffset();
						if (gclass4.GetOutEntry().Method12796())
						{
							gclass.WriteLeLong(gclass4.GetOutEntry().Method12803());
							gclass.WriteLeLong(gclass4.GetOutEntry().Method12805());
						}
						else
						{
							gclass.WriteLeInt((int)gclass4.GetOutEntry().Method12805());
							gclass.WriteLeInt((int)gclass4.GetOutEntry().Method12803());
						}
					}
				}
			}
		}
		catch
		{
			gclass.Close();
			if (!flag && gclass.GetName() != null)
			{
				File.Delete(gclass.GetName());
			}
			throw;
		}
		if (flag)
		{
			gclass.baseStream.SetLength(length);
			gclass.baseStream.Flush();
			this.isNewArchive = false;
			this.ReadEntries();
			return;
		}
		this.baseStream.Close();
		this.Method13345(this.archiveStorage.Method7558());
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x00015D0C File Offset: 0x00013F0C
	private void CheckUpdating()
	{
		if (this.arrayList == null)
		{
			throw new InvalidOperationException("BeginUpdate has not been called");
		}
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x00015D21 File Offset: 0x00013F21
	private void CloseArchive()
	{
		this.Close();
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x00015D29 File Offset: 0x00013F29
	void IDisposable.Dispose()
	{
		this.CloseArchive();
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x000834F4 File Offset: 0x000816F4
	private void DisposeInternal(bool bool_0)
	{
		if (this.isDisposed)
		{
			return;
		}
		this.isDisposed = true;
		this.entries = new GClass443[0];
		if (this.GetIsStreamOwner() && this.baseStream != null)
		{
			Stream obj = this.baseStream;
			lock (obj)
			{
				this.baseStream.Close();
			}
		}
		this.CleanupUpdate();
	}

	// Token: 0x060018E7 RID: 6375 RVA: 0x00015D31 File Offset: 0x00013F31
	protected void DisposeCore(bool bool_0)
	{
		this.DisposeInternal(bool_0);
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x0008356C File Offset: 0x0008176C
	private ushort ReadLeUshort()
	{
		int num = this.baseStream.ReadByte();
		if (num < 0)
		{
			throw new EndOfStreamException("End of stream");
		}
		int num2 = this.baseStream.ReadByte();
		if (num2 < 0)
		{
			throw new EndOfStreamException("End of stream");
		}
		return (ushort)num | (ushort)(num2 << 8);
	}

	// Token: 0x060018E9 RID: 6377 RVA: 0x00015D3A File Offset: 0x00013F3A
	private uint ReadLeUint()
	{
		return (uint)((int)this.ReadLeUshort() | (int)this.ReadLeUshort() << 16);
	}

	// Token: 0x060018EA RID: 6378 RVA: 0x00015D4C File Offset: 0x00013F4C
	private ulong ReadLeUlong()
	{
		return (ulong)this.ReadLeUint() | (ulong)this.ReadLeUint() << 32;
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x000835B8 File Offset: 0x000817B8
	private long LocateBlockWithSignature(int int_0, long long_0, int int_1, int int_2)
	{
		GStream1 gstream = new GStream1(this.baseStream);
		long result;
		try
		{
			result = gstream._0003_2000_2003_2001_2003_2009_2000_2003_2005_2002_2008_2004(int_0, long_0, int_1, int_2);
		}
		finally
		{
			((IDisposable)gstream).Dispose();
		}
		return result;
	}

	// Token: 0x060018EC RID: 6380 RVA: 0x000835F8 File Offset: 0x000817F8
	private void ReadEntries()
	{
		if (!this.baseStream.CanSeek)
		{
			throw new GException13("ZipFile stream must be seekable");
		}
		long num = this.LocateBlockWithSignature(101010256, this.baseStream.Length, 22, 65535);
		if (num < 0L)
		{
			throw new GException13("Cannot find central directory");
		}
		int num2 = (int)this.ReadLeUshort();
		ushort num3 = this.ReadLeUshort();
		ulong num4 = (ulong)this.ReadLeUshort();
		ulong num5 = (ulong)this.ReadLeUshort();
		ulong num6 = (ulong)this.ReadLeUint();
		long num7 = (long)((ulong)this.ReadLeUint());
		uint num8 = (uint)this.ReadLeUshort();
		if (num8 != 0U)
		{
			byte[] byte_ = new byte[num8];
			GClass415.Method2546(this.baseStream, byte_);
			this.comment = GClass418.Method4010(byte_);
		}
		else
		{
			this.comment = string.Empty;
		}
		bool flag = false;
		if (num2 == 65535 || num3 == 65535 || num4 == 65535UL || num5 == 65535UL || num6 == 4294967295UL || num7 == 4294967295L)
		{
			flag = true;
			if (this.LocateBlockWithSignature(117853008, num, 0, 4096) < 0L)
			{
				throw new GException13("Cannot find Zip64 locator");
			}
			this.ReadLeUint();
			ulong num9 = this.ReadLeUlong();
			this.ReadLeUint();
			this.baseStream.Position = (long)num9;
			if ((ulong)this.ReadLeUint() != 101075792UL)
			{
				throw new GException13(string.Format("Invalid Zip64 Central directory signature at {0:X}", num9));
			}
			this.ReadLeUlong();
			this.ReadLeUshort();
			this.ReadLeUshort();
			this.ReadLeUint();
			this.ReadLeUint();
			num4 = this.ReadLeUlong();
			num5 = this.ReadLeUlong();
			num6 = this.ReadLeUlong();
			num7 = (long)this.ReadLeUlong();
		}
		this.entries = new GClass443[num4];
		if (!flag && num7 < num - (long)(4UL + num6))
		{
			this.archiveOffset = num - (long)(4UL + num6 + (ulong)num7);
			if (this.archiveOffset <= 0L)
			{
				throw new GException13("Invalid embedded zip archive");
			}
		}
		this.baseStream.Seek(this.archiveOffset + num7, SeekOrigin.Begin);
		for (ulong num10 = 0UL; num10 < num4; num10 += 1UL)
		{
			if (this.ReadLeUint() != 33639248U)
			{
				throw new GException13("Wrong Central Directory signature");
			}
			int int_ = (int)this.ReadLeUshort();
			int int_2 = (int)this.ReadLeUshort();
			int num11 = (int)this.ReadLeUshort();
			int genum77_ = (int)this.ReadLeUshort();
			uint num12 = this.ReadLeUint();
			uint num13 = this.ReadLeUint();
			long num14 = (long)((ulong)this.ReadLeUint());
			long num15 = (long)((ulong)this.ReadLeUint());
			int num16 = (int)this.ReadLeUshort();
			int num17 = (int)this.ReadLeUshort();
			int num18 = (int)this.ReadLeUshort();
			this.ReadLeUshort();
			this.ReadLeUshort();
			uint int_3 = this.ReadLeUint();
			long number10007_ = (long)((ulong)this.ReadLeUint());
			byte[] byte_2 = new byte[Math.Max(num16, num18)];
			GClass415.Method2546(this.baseStream, byte_2, 0, num16);
			GClass443 gclass = new GClass443(GClass418.Method4012(num11, byte_2, num16), int_2, int_, (GEnum77)genum77_);
			gclass.Method12808((long)((ulong)num13 & 4294967295UL));
			gclass.Method12804(num15 & 4294967295L);
			gclass.Method12806(num14 & 4294967295L);
			gclass.SetNumber10005_12780(num11);
			gclass.Method12799((long)((ulong)num12));
			gclass.SetNumber10006_12782((long)num10);
			gclass.SetNumber10007_12784(number10007_);
			gclass.Method12786((int)int_3);
			if ((num11 & 8) == 0)
			{
				gclass.SetByte10009_12778((byte)(num13 >> 24));
			}
			else
			{
				gclass.SetByte10009_12778((byte)(num12 >> 8));
			}
			if (num17 > 0)
			{
				byte[] byte_3 = new byte[num17];
				GClass415.Method2546(this.baseStream, byte_3);
				gclass.Method12813(byte_3);
			}
			gclass.Method12819(false);
			if (num18 > 0)
			{
				GClass415.Method2546(this.baseStream, byte_2, 0, num18);
				gclass.Method12822(GClass418.Method4012(num11, byte_2, num18));
			}
			this.entries[(int)(checked((IntPtr)num10))] = gclass;
		}
	}

	// Token: 0x060018ED RID: 6381 RVA: 0x00015D60 File Offset: 0x00013F60
	private long LocateEntry(GClass443 gclass443_0)
	{
		return this.TestLocalHeader(gclass443_0, (GClass444.GEnum84)1);
	}

	// Token: 0x060018EE RID: 6382 RVA: 0x00083A08 File Offset: 0x00081C08
	private Stream CreateDecryptionStream(Stream stream_0, GClass443 gclass443_0)
	{
		CryptoStream cryptoStream;
		if (gclass443_0.Method12792() >= 50 && (gclass443_0.GetNumber10005_12779() & 64) != 0)
		{
			if (gclass443_0.Method12792() != 51)
			{
				throw new GException13("Decryption method not supported");
			}
			this.OnKeysRequired(gclass443_0.GetText9996_12802());
			if (!this.HasPassword())
			{
				throw new GException13("No password available for AES encrypted stream");
			}
			int num = gclass443_0.Method12817();
			byte[] array = new byte[num];
			int num2 = stream_0.Read(array, 0, num);
			if (num2 != num)
			{
				throw new GException13("AES Salt expected " + num.ToString() + " got " + num2.ToString());
			}
			byte[] array2 = new byte[2];
			stream_0.Read(array2, 0, 2);
			int int_ = gclass443_0.Method12814() / 8;
			GClass416 gclass = new GClass416(this.password, array, int_, false);
			byte[] byteArray2458_ = gclass.GetByteArray2458_3084();
			if (byteArray2458_[0] == array2[0])
			{
				if (byteArray2458_[1] == array2[1])
				{
					return new GStream8(stream_0, gclass, CryptoStreamMode.Read);
				}
			}
			throw new Exception("Invalid password for AES");
		}
		else
		{
			GClass421 gclass2 = new GClass421();
			this.OnKeysRequired(gclass443_0.GetText9996_12802());
			if (!this.HasPassword())
			{
				throw new GException13("No password available for encrypted stream");
			}
			cryptoStream = new CryptoStream(stream_0, gclass2.CreateDecryptor(this.passwordKeys, null), CryptoStreamMode.Read);
			GClass444.CheckDecryptionHeader(cryptoStream, gclass443_0);
		}
		return cryptoStream;
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x00083B50 File Offset: 0x00081D50
	private Stream CreateEncryptionStream(Stream stream_0, GClass443 gclass443_0)
	{
		CryptoStream cryptoStream = null;
		if (gclass443_0.Method12792() < 50 || (gclass443_0.GetNumber10005_12779() & 64) == 0)
		{
			GClass421 gclass = new GClass421();
			this.OnKeysRequired(gclass443_0.GetText9996_12802());
			if (!this.HasPassword())
			{
				throw new GException13("No password available for encrypted stream");
			}
			cryptoStream = new CryptoStream(new GClass444.GStream10(stream_0), gclass.CreateEncryptor(this.passwordKeys, null), CryptoStreamMode.Write);
			if (gclass443_0.Method12807() >= 0L && (gclass443_0.GetNumber10005_12779() & 8) == 0)
			{
				GClass444.WriteEncryptionHeader(cryptoStream, gclass443_0.Method12807());
			}
			else
			{
				GClass444.WriteEncryptionHeader(cryptoStream, gclass443_0.Method12798() << 16);
			}
		}
		return cryptoStream;
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x00083BEC File Offset: 0x00081DEC
	private static void CheckDecryptionHeader(CryptoStream cryptoStream_0, GClass443 gclass443_0)
	{
		byte[] array = new byte[12];
		GClass415.Method2546(cryptoStream_0, array);
		if (array[11] != gclass443_0.GetByte10009_12777())
		{
			throw new GException13("Invalid password");
		}
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x00083C20 File Offset: 0x00081E20
	private static void WriteEncryptionHeader(Stream stream_0, long long_0)
	{
		byte[] array = new byte[12];
		new Random().NextBytes(array);
		array[11] = (byte)(long_0 >> 24);
		stream_0.Write(array, 0, array.Length);
	}

	// Token: 0x04000B85 RID: 2949
	public GClass444.GDelegate67 keysRequired;

	// Token: 0x04000B86 RID: 2950
	private bool isDisposed;

	// Token: 0x04000B87 RID: 2951
	private string fileName;

	// Token: 0x04000B88 RID: 2952
	private string comment;

	// Token: 0x04000B89 RID: 2953
	private string password;

	// Token: 0x04000B8A RID: 2954
	private Stream baseStream;

	// Token: 0x04000B8B RID: 2955
	private bool isStreamOwner;

	// Token: 0x04000B8C RID: 2956
	private long archiveOffset;

	// Token: 0x04000B8D RID: 2957
	private GClass443[] entries;

	// Token: 0x04000B8E RID: 2958
	private byte[] passwordKeys;

	// Token: 0x04000B8F RID: 2959
	private bool isNewArchive;

	// Token: 0x04000B90 RID: 2960
	private GEnum79 useZip64 = (GEnum79)2;

	// Token: 0x04000B91 RID: 2961
	private ArrayList arrayList;

	// Token: 0x04000B92 RID: 2962
	private long entryCount;

	// Token: 0x04000B93 RID: 2963
	private Hashtable hashtable;

	// Token: 0x04000B94 RID: 2964
	private GInterface39 archiveStorage;

	// Token: 0x04000B95 RID: 2965
	private GInterface42 dataSource;

	// Token: 0x04000B96 RID: 2966
	private bool hasEntryChanges;

	// Token: 0x04000B97 RID: 2967
	private int bufferSize = 4096;

	// Token: 0x04000B98 RID: 2968
	private byte[] copyBuffer;

	// Token: 0x04000B99 RID: 2969
	private GClass444.GClass447 pendingComment;

	// Token: 0x04000B9A RID: 2970
	private bool hasCommentChanges;

	// Token: 0x04000B9B RID: 2971
	private GInterface44 entryFactory = new GClass410();

	// Token: 0x02000329 RID: 809
	public sealed class GClass445 : IComparer
	{
		// Token: 0x060018F2 RID: 6386 RVA: 0x00083C54 File Offset: 0x00081E54
		public int Compare(object x, object y)
		{
			GClass444.GClass446 gclass = x as GClass444.GClass446;
			GClass444.GClass446 gclass2 = y as GClass444.GClass446;
			int num;
			if (gclass == null)
			{
				num = ((gclass2 != null) ? -1 : 0);
			}
			else if (gclass2 == null)
			{
				num = 1;
			}
			else
			{
				int num2;
				if (gclass.GetCommand() != (GClass444.GEnum83)0)
				{
					if (gclass.GetCommand() != (GClass444.GEnum83)1)
					{
						num2 = 1;
						goto IL_39;
					}
				}
				num2 = 0;
				IL_39:
				int num3;
				if (gclass2.GetCommand() != (GClass444.GEnum83)0)
				{
					if (gclass2.GetCommand() != (GClass444.GEnum83)1)
					{
						num3 = 1;
						goto IL_50;
					}
				}
				num3 = 0;
				IL_50:
				int num4 = num3;
				num = num2 - num4;
				if (num == 0)
				{
					long num5 = gclass.GetEntry().GetNumber10007_12783() - gclass2.GetEntry().GetNumber10007_12783();
					num = ((num5 < 0L) ? -1 : ((num5 != 0L) ? 1 : 0));
				}
			}
			return num;
		}
	}

	// Token: 0x0200032A RID: 810
	public enum GEnum83
	{

	}

	// Token: 0x0200032B RID: 811
	public sealed class GStream9 : Stream
	{
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x00015D6A File Offset: 0x00013F6A
		// (set) Token: 0x060018F5 RID: 6389 RVA: 0x00083CF0 File Offset: 0x00081EF0
		public override long Position
		{
			get
			{
				return this.currentOffset - this.startOffset;
			}
			set
			{
				long num = this.startOffset + value;
				if (num < this.startOffset)
				{
					throw new ArgumentException("Negative position is invalid");
				}
				if (num >= this.endOffset)
				{
					throw new InvalidOperationException("Cannot seek past end");
				}
				this.currentOffset = num;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x00015D79 File Offset: 0x00013F79
		public override long Length
		{
			get
			{
				return this.totalLength;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x000090C4 File Offset: 0x000072C4
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x00009E06 File Offset: 0x00008006
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060018F9 RID: 6393 RVA: 0x00009E06 File Offset: 0x00008006
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x00015D81 File Offset: 0x00013F81
		public override bool CanTimeout
		{
			get
			{
				return this.stream.CanTimeout;
			}
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x00015D8E File Offset: 0x00013F8E
		public GStream9(GClass444 gclass444_0, long long_0, long long_1)
		{
			this.startOffset = long_0;
			this.totalLength = long_1;
			this.zipFile = gclass444_0;
			this.stream = this.zipFile.baseStream;
			this.currentOffset = long_0;
			this.endOffset = long_0 + long_1;
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x00083D38 File Offset: 0x00081F38
		public override int ReadByte()
		{
			if (this.currentOffset >= this.endOffset)
			{
				return -1;
			}
			Stream obj = this.stream;
			int result;
			lock (obj)
			{
				Stream stream = this.stream;
				long num = this.currentOffset;
				this.currentOffset = num + 1L;
				stream.Seek(num, SeekOrigin.Begin);
				result = this.stream.ReadByte();
			}
			return result;
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x00006E54 File Offset: 0x00005054
		public override void Close()
		{
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x00083DB8 File Offset: 0x00081FB8
		public override int Read(byte[] array, int offset, int count)
		{
			Stream obj = this.stream;
			int result;
			lock (obj)
			{
				if ((long)count > this.endOffset - this.currentOffset)
				{
					count = (int)(this.endOffset - this.currentOffset);
					if (count == 0)
					{
						return 0;
					}
				}
				this.stream.Seek(this.currentOffset, SeekOrigin.Begin);
				int num = this.stream.Read(array, offset, count);
				if (num > 0)
				{
					this.currentOffset += (long)num;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x00006E76 File Offset: 0x00005076
		public override void Write(byte[] array, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x00006E76 File Offset: 0x00005076
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x00083E54 File Offset: 0x00082054
		public override long Seek(long offset, SeekOrigin origin)
		{
			long num = this.currentOffset;
			switch (origin)
			{
			case SeekOrigin.Begin:
				num = this.startOffset + offset;
				break;
			case SeekOrigin.Current:
				num = this.currentOffset + offset;
				break;
			case SeekOrigin.End:
				num = this.endOffset + offset;
				break;
			}
			if (num < this.startOffset)
			{
				throw new ArgumentException("Negative position is invalid");
			}
			if (num >= this.endOffset)
			{
				throw new IOException("Cannot seek past end");
			}
			this.currentOffset = num;
			return this.currentOffset;
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x00006E54 File Offset: 0x00005054
		public override void Flush()
		{
		}

		// Token: 0x04000B9D RID: 2973
		private GClass444 zipFile;

		// Token: 0x04000B9E RID: 2974
		private Stream stream;

		// Token: 0x04000B9F RID: 2975
		private long startOffset;

		// Token: 0x04000BA0 RID: 2976
		private long totalLength;

		// Token: 0x04000BA1 RID: 2977
		private long currentOffset;

		// Token: 0x04000BA2 RID: 2978
		private long endOffset;
	}

	// Token: 0x0200032C RID: 812
	// (Invoke) Token: 0x06001904 RID: 6404
	public delegate void GDelegate67(object sender, GEventArgs4 e);

	// Token: 0x0200032D RID: 813
	public sealed class GClass446
	{
		// Token: 0x06001907 RID: 6407 RVA: 0x00083ED0 File Offset: 0x000820D0
		public GClass446(string string_0, GClass443 gclass443_0)
		{
			this.command = (GClass444.GEnum83)2;
			this.entry = gclass443_0;
			this.fileName = string_0;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x00083F28 File Offset: 0x00082128
		[Obsolete]
		public GClass446(string string_0, string string_1, GEnum77 genum77_0)
		{
			this.command = (GClass444.GEnum83)2;
			this.entry = new GClass443(string_1);
			this.entry.Method12810(genum77_0);
			this.fileName = string_0;
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x00015DCC File Offset: 0x00013FCC
		[Obsolete]
		public GClass446(string string_0, string string_1) : this(string_0, string_1, GEnum77.Deflated)
		{
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x00083F90 File Offset: 0x00082190
		[Obsolete]
		public GClass446(GInterface46 ginterface46_0, string string_0, GEnum77 genum77_0)
		{
			this.command = (GClass444.GEnum83)2;
			this.entry = new GClass443(string_0);
			this.entry.Method12810(genum77_0);
			this.dataSource = ginterface46_0;
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x00083FF8 File Offset: 0x000821F8
		public GClass446(GInterface46 ginterface46_0, GClass443 gclass443_0)
		{
			this.command = (GClass444.GEnum83)2;
			this.entry = gclass443_0;
			this.dataSource = ginterface46_0;
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x00015DD7 File Offset: 0x00013FD7
		public GClass446(GClass443 gclass443_0, GClass443 gclass443_1)
		{
			throw new GException13("Modify not currently supported");
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x00084050 File Offset: 0x00082250
		public GClass446(GClass444.GEnum83 genum83_0, GClass443 gclass443_0)
		{
			this.command = genum83_0;
			this.entry = (GClass443)gclass443_0.Clone();
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x00015E16 File Offset: 0x00014016
		public GClass446(GClass443 gclass443_0) : this((GClass444.GEnum83)0, gclass443_0)
		{
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x00015E20 File Offset: 0x00014020
		public GClass443 GetEntry()
		{
			return this.entry;
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x00015E28 File Offset: 0x00014028
		public GClass443 GetOutEntry()
		{
			if (this.outEntry == null)
			{
				this.outEntry = (GClass443)this.entry.Clone();
			}
			return this.outEntry;
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x00015E4E File Offset: 0x0001404E
		public GClass444.GEnum83 GetCommand()
		{
			return this.command;
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x00015E56 File Offset: 0x00014056
		public string GetFileName()
		{
			return this.fileName;
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x00015E5E File Offset: 0x0001405E
		public long GetSizePatchOffset()
		{
			return this.sizePatchOffset;
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x00015E66 File Offset: 0x00014066
		public void SetSizePatchOffset(long long_0)
		{
			this.sizePatchOffset = long_0;
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x00015E6F File Offset: 0x0001406F
		public long GetCrcPatchOffset()
		{
			return this.crcPatchOffset;
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x00015E77 File Offset: 0x00014077
		public void SetCrcPatchOffset(long long_0)
		{
			this.crcPatchOffset = long_0;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x00015E80 File Offset: 0x00014080
		public long GetOriginalSpan()
		{
			return this.originalSpan;
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x00015E88 File Offset: 0x00014088
		public void SetOriginalSpan(long long_0)
		{
			this.originalSpan = long_0;
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x000840A8 File Offset: 0x000822A8
		public Stream GetSourceStream()
		{
			Stream result = null;
			if (this.dataSource != null)
			{
				result = this.dataSource.OpenStream();
			}
			return result;
		}

		// Token: 0x04000BA3 RID: 2979
		private GClass443 entry;

		// Token: 0x04000BA4 RID: 2980
		private GClass443 outEntry;

		// Token: 0x04000BA5 RID: 2981
		private GClass444.GEnum83 command;

		// Token: 0x04000BA6 RID: 2982
		private GInterface46 dataSource;

		// Token: 0x04000BA7 RID: 2983
		private string fileName;

		// Token: 0x04000BA8 RID: 2984
		private long sizePatchOffset = -1L;

		// Token: 0x04000BA9 RID: 2985
		private long crcPatchOffset = -1L;

		// Token: 0x04000BAA RID: 2986
		private long originalSpan = -1L;
	}

	// Token: 0x0200032E RID: 814
	public enum GEnum84
	{

	}

	// Token: 0x0200032F RID: 815
	public sealed class GClass447
	{
		// Token: 0x0600191A RID: 6426 RVA: 0x00015E91 File Offset: 0x00014091
		public GClass447(string string_0)
		{
			this.stringValue = string_0;
			this.isFromText = true;
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x00015EA7 File Offset: 0x000140A7
		public GClass447(byte[] byte_0)
		{
			this.rawBytes = byte_0;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x00015EB6 File Offset: 0x000140B6
		public bool GetIsFromText()
		{
			return this.isFromText;
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x00015EBE File Offset: 0x000140BE
		public int GetRawLength()
		{
			this.EnsureBytes();
			return this.rawBytes.Length;
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x00015ECE File Offset: 0x000140CE
		public byte[] GetRawBytes()
		{
			this.EnsureBytes();
			return (byte[])this.rawBytes.Clone();
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x00015EE6 File Offset: 0x000140E6
		public void ReleaseCache()
		{
			if (this.isFromText)
			{
				this.rawBytes = null;
				return;
			}
			this.stringValue = null;
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x00015EFF File Offset: 0x000140FF
		private void EnsureText()
		{
			if (this.stringValue == null)
			{
				this.stringValue = GClass418.Method4010(this.rawBytes);
			}
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x00015F1A File Offset: 0x0001411A
		private void EnsureBytes()
		{
			if (this.rawBytes == null)
			{
				this.rawBytes = GClass418.Method4014(this.stringValue);
			}
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x00015F35 File Offset: 0x00014135
		public static implicit operator string(GClass444.GClass447 gclass447_0)
		{
			gclass447_0.EnsureText();
			return gclass447_0.stringValue;
		}

		// Token: 0x04000BAC RID: 2988
		private string stringValue;

		// Token: 0x04000BAD RID: 2989
		private byte[] rawBytes;

		// Token: 0x04000BAE RID: 2990
		private bool isFromText;
	}

	// Token: 0x02000330 RID: 816
	public sealed class GStream10 : Stream
	{
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x000090C4 File Offset: 0x000072C4
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06001924 RID: 6436 RVA: 0x00015F43 File Offset: 0x00014143
		public override bool CanWrite
		{
			get
			{
				return this.innerStream.CanWrite;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x000090C4 File Offset: 0x000072C4
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x0001212B File Offset: 0x0001032B
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06001927 RID: 6439 RVA: 0x00015F50 File Offset: 0x00014150
		// (set) Token: 0x06001928 RID: 6440 RVA: 0x00006E54 File Offset: 0x00005054
		public override long Position
		{
			get
			{
				return this.innerStream.Position;
			}
			set
			{
			}
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x00015F5D File Offset: 0x0001415D
		public GStream10(Stream stream_0)
		{
			this.innerStream = stream_0;
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x00006E54 File Offset: 0x00005054
		public override void Close()
		{
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x00015F6C File Offset: 0x0001416C
		public override void Flush()
		{
			this.innerStream.Flush();
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x000090C4 File Offset: 0x000072C4
		public override int Read(byte[] array, int offset, int count)
		{
			return 0;
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x0001212B File Offset: 0x0001032B
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x00006E54 File Offset: 0x00005054
		public override void SetLength(long value)
		{
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x00015F79 File Offset: 0x00014179
		public override void Write(byte[] array, int offset, int count)
		{
			this.innerStream.Write(array, offset, count);
		}

		// Token: 0x04000BAF RID: 2991
		private Stream innerStream;
	}

	// Token: 0x02000331 RID: 817
	public sealed class GClass448 : IEnumerator
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x00015F89 File Offset: 0x00014189
		public object Current
		{
			get
			{
				return this.entries[this.currentIndex];
			}
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00015F98 File Offset: 0x00014198
		public GClass448(GClass443[] gclass443_0)
		{
			this.entries = gclass443_0;
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x00015FAE File Offset: 0x000141AE
		public void Reset()
		{
			this.currentIndex = -1;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x000840CC File Offset: 0x000822CC
		public bool MoveNext()
		{
			int num = this.currentIndex + 1;
			this.currentIndex = num;
			return num < this.entries.Length;
		}

		// Token: 0x04000BB0 RID: 2992
		private GClass443[] entries;

		// Token: 0x04000BB1 RID: 2993
		private int currentIndex = -1;
	}
}
