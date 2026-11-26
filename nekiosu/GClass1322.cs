using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

// Token: 0x02000A3D RID: 2621
[ComVisible(false)]
public sealed class GClass1322 : IDisposable
{
	// Token: 0x0600486A RID: 18538 RVA: 0x001D6E10 File Offset: 0x001D5010
	static GClass1322()
	{
		new GClass1543(1990).method_3(GClass1322.byte_2);
	}

	// Token: 0x0600486B RID: 18539 RVA: 0x00033069 File Offset: 0x00031269
	public GClass1322(string string_1) : this(string_1, null, false, false)
	{
	}

	// Token: 0x0600486C RID: 18540 RVA: 0x00033075 File Offset: 0x00031275
	public GClass1322(string string_1, bool bool_7, bool bool_8 = false) : this(string_1, null, bool_7, bool_8)
	{
	}

	// Token: 0x0600486D RID: 18541 RVA: 0x001D6E60 File Offset: 0x001D5060
	public GClass1322(Stream stream_1, bool bool_7 = false)
	{
		this.bool_1 = true;
		this.object_0 = new object();
		base..ctor();
		this.stream_0 = stream_1;
		try
		{
			this.method_9(bool_7);
		}
		catch (Exception)
		{
			this.Close();
			throw;
		}
	}

	// Token: 0x0600486E RID: 18542 RVA: 0x001D6EB0 File Offset: 0x001D50B0
	public GClass1322(string string_1, byte[] byte_7, bool bool_7, bool bool_8)
	{
		this.bool_1 = true;
		this.object_0 = new object();
		base..ctor();
		this.bool_4 = !File.Exists(string_1);
		if (this.bool_4 && !bool_7)
		{
			throw new IOException("File does not exist (" + string_1 + ").");
		}
		if (byte_7 != null)
		{
			this.byte_1 = byte_7;
		}
		try
		{
			this.string_0 = string_1;
			if (!this.bool_4)
			{
				this.stream_0 = File.Open(string_1, FileMode.Open, FileAccess.Read, FileShare.Read);
			}
			this.method_9(false);
		}
		catch (Exception)
		{
			this.Close();
			throw;
		}
	}

	// Token: 0x0600486F RID: 18543 RVA: 0x00033081 File Offset: 0x00031281
	public byte[] method_0()
	{
		return this.byte_4;
	}

	// Token: 0x06004870 RID: 18544 RVA: 0x00033089 File Offset: 0x00031289
	private void method_1(byte[] byte_7)
	{
		this.byte_4 = byte_7;
	}

	// Token: 0x06004871 RID: 18545 RVA: 0x00033092 File Offset: 0x00031292
	public byte[] method_2()
	{
		return this.byte_5;
	}

	// Token: 0x06004872 RID: 18546 RVA: 0x0003309A File Offset: 0x0003129A
	private void method_3(byte[] byte_7)
	{
		this.byte_5 = byte_7;
	}

	// Token: 0x06004873 RID: 18547 RVA: 0x000330A3 File Offset: 0x000312A3
	public byte[] method_4()
	{
		return this.byte_6;
	}

	// Token: 0x06004874 RID: 18548 RVA: 0x000330AB File Offset: 0x000312AB
	private void method_5(byte[] byte_7)
	{
		this.byte_6 = byte_7;
	}

	// Token: 0x06004875 RID: 18549 RVA: 0x000330B4 File Offset: 0x000312B4
	public int method_6()
	{
		return this.int_0;
	}

	// Token: 0x06004876 RID: 18550 RVA: 0x000330BC File Offset: 0x000312BC
	public bool method_7()
	{
		return this.bool_5;
	}

	// Token: 0x06004877 RID: 18551 RVA: 0x000330C4 File Offset: 0x000312C4
	private void method_8(bool bool_7)
	{
		this.bool_5 = bool_7;
	}

	// Token: 0x06004878 RID: 18552 RVA: 0x001D6F50 File Offset: 0x001D5150
	~GClass1322()
	{
		this.method_32(false);
	}

	// Token: 0x06004879 RID: 18553 RVA: 0x001D6F80 File Offset: 0x001D5180
	private void method_9(bool bool_7)
	{
		this.dictionary_5 = new Dictionary<GEnum188, string>();
		this.dictionary_0 = new Dictionary<string, GStruct136>(StringComparer.CurrentCultureIgnoreCase);
		this.sortedDictionary_0 = new SortedDictionary<string, int>();
		this.dictionary_2 = new Dictionary<string, DateTime>();
		this.dictionary_3 = new Dictionary<string, DateTime>();
		this.dictionary_4 = new Dictionary<string, bool>();
		this.list_0 = new List<GStream18>();
		this.dictionary_1 = new Dictionary<string, byte[]>(StringComparer.CurrentCultureIgnoreCase);
		this.bool_3 = false;
		this.bool_2 = false;
		this.bool_0 = false;
		if (this.bool_4)
		{
			this.int_0 = 0;
			this.int_1 = 0;
			GClass29 gclass = new GClass30();
			try
			{
				gclass.GenerateIV();
				this.byte_3 = new byte[gclass.IV.Length];
				Array.Copy(gclass.IV, this.byte_3, this.byte_3.Length);
				gclass.Clear();
				return;
			}
			finally
			{
				((IDisposable)gclass).Dispose();
			}
		}
		BinaryReader binaryReader = new BinaryReader(this.stream_0);
		byte[] array = binaryReader.ReadBytes(3);
		if (array.Length >= 3 && array[0] == 236 && array[1] == 72)
		{
			if (array[2] == 79)
			{
				binaryReader.ReadByte();
				this.byte_3 = binaryReader.ReadBytes(16);
				this.method_1(binaryReader.ReadBytes(16));
				this.method_3(binaryReader.ReadBytes(16));
				this.method_5(binaryReader.ReadBytes(16));
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
					try
					{
						int num = binaryReader.ReadInt32();
						binaryWriter.Write(num);
						for (int i = 0; i < num; i++)
						{
							short num2 = binaryReader.ReadInt16();
							string value = binaryReader.ReadString();
							if (Enum.IsDefined(typeof(GEnum188), (int)num2))
							{
								this.dictionary_5.Add((GEnum188)num2, value);
							}
							binaryWriter.Write(num2);
							binaryWriter.Write(value);
						}
						binaryWriter.Flush();
						if (!GClass605.smethod_27(GClass1322.smethod_2(memoryStream.ToArray(), num * 3, 167), this.method_0()))
						{
							throw new IOException("File failed integrity check.");
						}
						binaryWriter.Close();
					}
					finally
					{
						((IDisposable)binaryWriter).Dispose();
					}
				}
				finally
				{
					((IDisposable)memoryStream).Dispose();
				}
				int num3 = binaryReader.ReadInt32();
				for (int j = 0; j < num3; j++)
				{
					this.sortedDictionary_0.Add(binaryReader.ReadString(), binaryReader.ReadInt32());
				}
				if (this.byte_1 == null)
				{
					string s = this.dictionary_5[GEnum188.Creator] + "yhxyfjo5" + this.dictionary_5[GEnum188.BeatmapSetID];
					this.byte_1 = GClass1322.smethod_3(Encoding.ASCII.GetBytes(s));
				}
				if (bool_7)
				{
					this.long_1 = binaryReader.BaseStream.Position;
					return;
				}
				this.method_10(binaryReader);
				return;
			}
		}
		throw new IOException("Invalid file.");
	}

	// Token: 0x0600487A RID: 18554 RVA: 0x001D7270 File Offset: 0x001D5470
	private void method_10(BinaryReader binaryReader_0)
	{
		this.method_14(true);
		GStream16 gstream = new GStream16(binaryReader_0.BaseStream, (GEnum4)0, this.byte_1);
		try
		{
			byte[] buffer = new byte[64];
			gstream.Read(buffer, 0, 64);
			if (!GClass605.smethod_27(buffer, GClass1322.byte_2))
			{
				throw new Exception("Invalid key");
			}
		}
		finally
		{
			((IDisposable)gstream).Dispose();
		}
		this.int_1 = (int)binaryReader_0.BaseStream.Position;
		int num = binaryReader_0.ReadInt32();
		for (int i = 0; i < 16; i += 2)
		{
			num -= ((int)this.method_2()[i] | (int)this.method_2()[i + 1] << 17);
		}
		byte[] array = binaryReader_0.ReadBytes(num);
		this.int_0 = (int)binaryReader_0.BaseStream.Position;
		for (int j = 0; j < this.byte_3.Length; j++)
		{
			byte[] array2 = this.byte_3;
			int num2 = j;
			array2[num2] ^= this.method_4()[j % 16];
		}
		GClass29 gclass = new GClass30();
		try
		{
			gclass.IV = this.byte_3;
			gclass.Key = this.byte_1;
			MemoryStream memoryStream = new MemoryStream(array);
			try
			{
				Stream stream = new GStream16(memoryStream, (GEnum4)1, this.byte_1);
				try
				{
					BinaryReader binaryReader = new BinaryReader(stream);
					try
					{
						int num3 = binaryReader.ReadInt32();
						if (!GClass605.smethod_27(GClass1322.smethod_2(array, num3 * 4, 209), this.method_2()))
						{
							throw new IOException("File failed integrity check.");
						}
						int num4 = binaryReader.ReadInt32();
						int k = 0;
						while (k < num3)
						{
							string text = binaryReader.ReadString();
							byte[] array3 = binaryReader.ReadBytes(16);
							DateTime dateTime_ = DateTime.FromBinary(binaryReader.ReadInt64());
							DateTime dateTime_2 = DateTime.FromBinary(binaryReader.ReadInt64());
							int num5 = (k + 1 >= num3) ? ((int)binaryReader_0.BaseStream.Length - this.int_0) : binaryReader.ReadInt32();
							int num6 = num5 - num4;
							if (!GClass1322.smethod_7(text))
							{
								goto IL_2E0;
							}
							long position = binaryReader_0.BaseStream.Position;
							bool flag;
							if ((long)(this.int_0 + num4 + num6 / 2 - 512 + 4) < binaryReader_0.BaseStream.Length && num6 >= 1024)
							{
								byte[] buffer2 = new byte[1024];
								GStream18 gstream2 = new GStream18(this.method_15(), this.int_0 + num4, num6 - 4, this.byte_3, this.byte_1);
								try
								{
									int num7 = (num6 - 4) / 2;
									gstream2.Seek((long)(num7 - num7 % 16 - 512 + 16), SeekOrigin.Begin);
									gstream2.Read(buffer2, 0, 1024);
									binaryReader_0.BaseStream.Position = position;
								}
								finally
								{
									((IDisposable)gstream2).Dispose();
								}
								flag = !BitConverter.ToString(GClass1322.md5CryptoServiceProvider_0.ComputeHash(buffer2)).Replace("-", string.Empty).Equals(this.dictionary_5[GEnum188.VideoHash]);
							}
							else
							{
								flag = true;
							}
							if (!flag)
							{
								goto IL_2E0;
							}
							this.bool_1 = false;
							this.method_8(true);
							num4 = num5;
							IL_302:
							k++;
							continue;
							IL_2E0:
							this.dictionary_0.Add(text, new GStruct136(text, num4, num6, array3, dateTime_, dateTime_2));
							num4 = num5;
							goto IL_302;
						}
						binaryReader.Close();
					}
					finally
					{
						((IDisposable)binaryReader).Dispose();
					}
				}
				finally
				{
					((IDisposable)stream).Dispose();
				}
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
			gclass.Clear();
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		this.stream_0.Seek(0L, SeekOrigin.Begin);
	}

	// Token: 0x0600487B RID: 18555 RVA: 0x001D7668 File Offset: 0x001D5868
	private void method_11(Dictionary<string, byte[]> dictionary_6, ICryptoTransform icryptoTransform_0)
	{
		string[] array = new string[dictionary_6.Keys.Count];
		dictionary_6.Keys.CopyTo(array, 0);
		foreach (string key in array)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				Stream stream = new GStream16(memoryStream, (GEnum4)1, this.byte_1);
				try
				{
					BinaryWriter binaryWriter = new BinaryWriter(stream);
					try
					{
						binaryWriter.Write(dictionary_6[key].Length);
						if (!this.dictionary_4[key])
						{
							binaryWriter.Write(dictionary_6[key]);
						}
						else
						{
							memoryStream.Write(dictionary_6[key], 0, dictionary_6[key].Length);
						}
						stream.Flush();
						dictionary_6[key] = memoryStream.ToArray();
						binaryWriter.Close();
					}
					finally
					{
						((IDisposable)binaryWriter).Dispose();
					}
				}
				finally
				{
					((IDisposable)stream).Dispose();
				}
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
	}

	// Token: 0x0600487C RID: 18556 RVA: 0x001D7774 File Offset: 0x001D5974
	private static byte[] smethod_0(SortedDictionary<string, byte[]> sortedDictionary_1)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			try
			{
				foreach (byte[] buffer in sortedDictionary_1.Values)
				{
					binaryWriter.Write(buffer);
				}
				binaryWriter.Flush();
				byte[] array = memoryStream.ToArray();
				binaryWriter.Close();
				result = array;
			}
			finally
			{
				((IDisposable)binaryWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x0600487D RID: 18557 RVA: 0x001D7814 File Offset: 0x001D5A14
	private byte[] method_12(SortedDictionary<string, byte[]> sortedDictionary_1, Dictionary<string, byte[]> dictionary_6, Dictionary<string, DateTime> dictionary_7, Dictionary<string, DateTime> dictionary_8, ICryptoTransform icryptoTransform_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			GStream16 gstream = new GStream16(memoryStream, (GEnum4)1, this.byte_1);
			try
			{
				BinaryWriter binaryWriter = new BinaryWriter(gstream);
				try
				{
					binaryWriter.Write(sortedDictionary_1.Count);
					int num = 0;
					foreach (KeyValuePair<string, byte[]> keyValuePair in sortedDictionary_1)
					{
						binaryWriter.Write(num);
						binaryWriter.Write(keyValuePair.Key);
						GStream16 gstream2 = new GStream16(new MemoryStream(keyValuePair.Value, false), (GEnum4)1, this.byte_1);
						try
						{
							byte[] buffer = new byte[keyValuePair.Value.Length];
							gstream2.Read(buffer, 0, keyValuePair.Value.Length);
							byte[] array = GClass1322.md5CryptoServiceProvider_0.ComputeHash(buffer, 4, keyValuePair.Value.Length - 4);
							binaryWriter.Write(array);
							binaryWriter.Write(dictionary_7[keyValuePair.Key].ToBinary());
							binaryWriter.Write(dictionary_8[keyValuePair.Key].ToBinary());
							dictionary_6[keyValuePair.Key] = array;
						}
						finally
						{
							((IDisposable)gstream2).Dispose();
						}
						num += keyValuePair.Value.Length;
					}
					gstream.Flush();
					binaryWriter.Flush();
					byte[] array2 = memoryStream.ToArray();
					gstream.Close();
					binaryWriter.Close();
					result = array2;
				}
				finally
				{
					((IDisposable)binaryWriter).Dispose();
				}
			}
			finally
			{
				((IDisposable)gstream).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x0600487E RID: 18558 RVA: 0x001D7A08 File Offset: 0x001D5C08
	private static byte[] smethod_1(Dictionary<GEnum188, string> dictionary_6)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			try
			{
				binaryWriter.Write(dictionary_6.Count);
				foreach (KeyValuePair<GEnum188, string> keyValuePair in dictionary_6)
				{
					binaryWriter.Write((ushort)keyValuePair.Key);
					binaryWriter.Write(keyValuePair.Value ?? string.Empty);
				}
				binaryWriter.Close();
				result = memoryStream.ToArray();
			}
			finally
			{
				((IDisposable)binaryWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x0600487F RID: 18559 RVA: 0x001D7AC8 File Offset: 0x001D5CC8
	private static byte[] smethod_2(byte[] byte_7, int int_2, byte byte_8)
	{
		byte[] result;
		try
		{
			byte_7[int_2] ^= byte_8;
			byte[] array = GClass1322.md5CryptoServiceProvider_0.ComputeHash(byte_7);
			byte_7[int_2] ^= byte_8;
			for (int i = 0; i < 8; i++)
			{
				byte b = array[i];
				array[i] = array[i + 8];
				array[i + 8] = b;
			}
			byte[] array2 = array;
			int num = 5;
			array2[num] ^= 45;
			result = array;
		}
		catch (Exception)
		{
			throw new IOException("File failed integrity check.");
		}
		return result;
	}

	// Token: 0x06004880 RID: 18560 RVA: 0x001D7B48 File Offset: 0x001D5D48
	private byte[] method_13(Stream stream_1, int int_2, byte byte_7)
	{
		long position = stream_1.Position;
		long num = stream_1.Length - position;
		string value = this.method_20(GEnum188.VideoDataOffset);
		byte[] array;
		if (!string.IsNullOrEmpty(value))
		{
			long num2 = Convert.ToInt64(value);
			long num3 = Convert.ToInt64(this.method_20(GEnum188.VideoDataLength));
			array = new byte[num - num3];
			stream_1.Read(array, 0, (int)num2);
			long num4 = stream_1.Position + num3;
			if (num4 >= stream_1.Length)
			{
				stream_1.Position = num4;
				stream_1.Read(array, (int)(stream_1.Position - position - num3), (int)(stream_1.Length - stream_1.Position));
			}
			int_2 %= (int)(num - num3);
		}
		else
		{
			array = new byte[num];
			stream_1.Read(array, 0, array.Length);
		}
		return GClass1322.smethod_2(array, int_2, byte_7);
	}

	// Token: 0x06004881 RID: 18561 RVA: 0x000330CD File Offset: 0x000312CD
	public static byte[] smethod_3(byte[] byte_7)
	{
		return GClass1322.md5CryptoServiceProvider_0.ComputeHash(byte_7);
	}

	// Token: 0x06004882 RID: 18562 RVA: 0x001D7C0C File Offset: 0x001D5E0C
	public static bool smethod_4(string string_1)
	{
		GEnum114 genum = GClass605.smethod_23(string_1);
		return genum == (GEnum114)0 || genum == (GEnum114)6;
	}

	// Token: 0x06004883 RID: 18563 RVA: 0x000330DA File Offset: 0x000312DA
	public static bool smethod_5(string string_1)
	{
		return GClass605.smethod_23(string_1) == (GEnum114)7;
	}

	// Token: 0x06004884 RID: 18564 RVA: 0x001D7C2C File Offset: 0x001D5E2C
	public static bool smethod_6(string string_1)
	{
		GEnum114 genum = GClass605.smethod_23(string_1);
		return genum == (GEnum114)1 || genum == (GEnum114)2;
	}

	// Token: 0x06004885 RID: 18565 RVA: 0x000330E5 File Offset: 0x000312E5
	public static bool smethod_7(string string_1)
	{
		return GClass605.smethod_23(string_1) == (GEnum114)13;
	}

	// Token: 0x06004886 RID: 18566 RVA: 0x000330F1 File Offset: 0x000312F1
	private void method_14(bool bool_7)
	{
		this.bool_6 = bool_7;
	}

	// Token: 0x06004887 RID: 18567 RVA: 0x000330FA File Offset: 0x000312FA
	public string method_15()
	{
		return this.string_0;
	}

	// Token: 0x06004888 RID: 18568 RVA: 0x001D7C4C File Offset: 0x001D5E4C
	public string[] method_16()
	{
		this.method_33();
		string[] array = new string[this.sortedDictionary_0.Count];
		this.sortedDictionary_0.Keys.CopyTo(array, 0);
		return array;
	}

	// Token: 0x06004889 RID: 18569 RVA: 0x00033102 File Offset: 0x00031302
	public int method_17(string string_1)
	{
		if (!this.sortedDictionary_0.ContainsKey(string_1))
		{
			return -2;
		}
		return this.sortedDictionary_0[string_1];
	}

	// Token: 0x0600488A RID: 18570 RVA: 0x001D7C84 File Offset: 0x001D5E84
	public void method_18(string string_1, int int_2)
	{
		if (!this.sortedDictionary_0.ContainsKey(string_1))
		{
			throw new Exception("Map does not exist in this mappackage");
		}
		if (this.sortedDictionary_0.ContainsValue(int_2) && int_2 != -1 && this.method_17(string_1) != int_2)
		{
			throw new Exception("An other map already has this ID set");
		}
		this.sortedDictionary_0[string_1] = int_2;
	}

	// Token: 0x0600488B RID: 18571 RVA: 0x00033121 File Offset: 0x00031321
	public bool method_19(string string_1)
	{
		return this.dictionary_0.ContainsKey(string_1) || this.dictionary_1.ContainsKey(string_1);
	}

	// Token: 0x0600488C RID: 18572 RVA: 0x001D7CE0 File Offset: 0x001D5EE0
	public string method_20(GEnum188 genum188_0)
	{
		this.method_33();
		string result;
		this.dictionary_5.TryGetValue(genum188_0, out result);
		return result;
	}

	// Token: 0x0600488D RID: 18573 RVA: 0x0003313F File Offset: 0x0003133F
	public Stream method_21(string string_1)
	{
		return this.method_22(string_1, false);
	}

	// Token: 0x0600488E RID: 18574 RVA: 0x001D7D04 File Offset: 0x001D5F04
	public Stream method_22(string string_1, bool bool_7)
	{
		this.method_33();
		Stream result = null;
		if (this.dictionary_0.ContainsKey(string_1))
		{
			if (!bool_7)
			{
				GStream18 gstream = new GStream18(this.stream_0, this.int_0 + this.dictionary_0[string_1].method_4(), this.dictionary_0[string_1].method_2(), this.byte_3, this.byte_1);
				this.list_0.Add(gstream);
				gstream.method_2(delegate(GStream18 gstream18_0)
				{
					if (!this.bool_0 && this.list_0.Contains(gstream18_0))
					{
						this.list_0.Remove(gstream18_0);
					}
				});
				result = gstream;
			}
			else
			{
				byte[] array = new byte[this.dictionary_0[string_1].method_2() - 4];
				FileStream fileStream = File.Open(this.string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
				fileStream.Seek((long)(this.int_0 + this.dictionary_0[string_1].method_4() + 4), SeekOrigin.Begin);
				fileStream.Read(array, 0, array.Length);
				result = new MemoryStream(array, false);
			}
		}
		else if (this.dictionary_1.ContainsKey(string_1))
		{
			result = new MemoryStream(this.dictionary_1[string_1], false);
		}
		return result;
	}

	// Token: 0x0600488F RID: 18575 RVA: 0x001D7E20 File Offset: 0x001D6020
	public void method_23(GEnum188 genum188_0, string string_1)
	{
		this.method_33();
		this.dictionary_5[genum188_0] = string_1;
		this.bool_3 = true;
		if (genum188_0 == GEnum188.Creator || genum188_0 == GEnum188.BeatmapSetID)
		{
			string text;
			this.dictionary_5.TryGetValue(GEnum188.Creator, out text);
			string text2;
			this.dictionary_5.TryGetValue(GEnum188.BeatmapSetID, out text2);
			if (text != null && text2 != null && (this.byte_1 == null || this.byte_1 == GClass1322.byte_0))
			{
				string s = text + "yhxyfjo5" + text2;
				this.byte_1 = GClass1322.smethod_3(Encoding.ASCII.GetBytes(s));
			}
		}
	}

	// Token: 0x06004890 RID: 18576 RVA: 0x001D7EB0 File Offset: 0x001D60B0
	public void method_24(string string_1, bool bool_7)
	{
		this.method_33();
		string_1 = GClass605.smethod_17(string_1);
		string[] array;
		if (!bool_7)
		{
			array = Directory.GetFiles(string_1);
		}
		else
		{
			List<string> list = new List<string>();
			Stack<string> stack = new Stack<string>();
			stack.Push(string_1);
			while (stack.Count > 0)
			{
				string path = stack.Pop();
				foreach (string item in Directory.GetFiles(path))
				{
					list.Add(item);
				}
				foreach (string item2 in Directory.GetDirectories(path))
				{
					stack.Push(item2);
				}
			}
			array = list.ToArray();
		}
		foreach (string text in array)
		{
			if (!GClass1322.smethod_6(text))
			{
				this.method_25(GClass605.smethod_32(text, string_1), text, File.GetCreationTimeUtc(text), File.GetLastWriteTimeUtc(text));
			}
		}
		this.bool_2 = true;
	}

	// Token: 0x06004891 RID: 18577 RVA: 0x001D7FA8 File Offset: 0x001D61A8
	public void method_25(string string_1, string string_2, DateTime dateTime_0, DateTime dateTime_1)
	{
		this.method_33();
		if (GClass1322.smethod_6(string_1))
		{
			throw new IOException("Cannot add other map packages to a map package.");
		}
		byte[] array;
		using (FileStream fileStream = File.OpenRead(string_2))
		{
			array = new byte[fileStream.Length];
			fileStream.Read(array, 0, (int)fileStream.Length);
			fileStream.Close();
		}
		this.method_26(string_1, array, dateTime_0, dateTime_1);
		this.bool_2 = true;
	}

	// Token: 0x06004892 RID: 18578 RVA: 0x00033149 File Offset: 0x00031349
	public void method_26(string string_1, byte[] byte_7, DateTime dateTime_0, DateTime dateTime_1)
	{
		this.method_27(string_1, byte_7, dateTime_0, dateTime_1, false);
	}

	// Token: 0x06004893 RID: 18579 RVA: 0x001D8028 File Offset: 0x001D6228
	public void method_27(string string_1, byte[] byte_7, DateTime dateTime_0, DateTime dateTime_1, bool bool_7)
	{
		this.method_33();
		if (GClass1322.smethod_6(string_1))
		{
			throw new IOException("Cannot add other map packages to a map package.");
		}
		if (GClass1322.smethod_4(string_1) && !this.sortedDictionary_0.ContainsKey(string_1))
		{
			this.sortedDictionary_0.Add(string_1, -1);
		}
		if (GClass1322.smethod_7(string_1))
		{
			if (byte_7.Length < 1024)
			{
				throw new IOException("Video needs to be atleast 1024 bytes big");
			}
			long num = this.long_0;
			foreach (KeyValuePair<string, GStruct136> keyValuePair in this.dictionary_0)
			{
				num += (long)keyValuePair.Value.method_2();
			}
			byte[] array = new byte[1024];
			Array.Copy(byte_7, (long)byte_7.Length / 2L - (long)byte_7.Length / 2L % 16L - 512L + 16L, array, 0L, 1024L);
			byte[] value = GClass1322.md5CryptoServiceProvider_0.ComputeHash(array);
			this.method_23(GEnum188.VideoDataOffset, Convert.ToString(num));
			this.method_23(GEnum188.VideoDataLength, Convert.ToString(byte_7.Length));
			this.method_23(GEnum188.VideoHash, BitConverter.ToString(value).Replace("-", string.Empty));
			this.bool_3 = true;
		}
		this.dictionary_1[string_1] = byte_7;
		this.dictionary_2[string_1] = dateTime_0;
		this.dictionary_3[string_1] = dateTime_1;
		this.dictionary_4[string_1] = bool_7;
		this.long_0 += (long)byte_7.Length;
		if (this.dictionary_0.ContainsKey(string_1))
		{
			this.dictionary_0.Remove(string_1);
		}
		this.bool_2 = true;
	}

	// Token: 0x06004894 RID: 18580 RVA: 0x001D8200 File Offset: 0x001D6400
	public void method_28(string string_1)
	{
		this.method_33();
		bool flag = false;
		if (this.dictionary_0.ContainsKey(string_1))
		{
			this.dictionary_0.Remove(string_1);
			flag = true;
		}
		if (this.dictionary_1.ContainsKey(string_1))
		{
			this.dictionary_1.Remove(string_1);
			this.dictionary_2.Remove(string_1);
			this.dictionary_3.Remove(string_1);
			this.dictionary_4.Remove(string_1);
			flag = true;
		}
		if (flag)
		{
			this.bool_2 = true;
			if (this.sortedDictionary_0.ContainsKey(string_1))
			{
				this.sortedDictionary_0.Remove(string_1);
			}
		}
	}

	// Token: 0x06004895 RID: 18581 RVA: 0x001D829C File Offset: 0x001D649C
	public static void smethod_8(string string_1, List<GStruct136> list_1, int int_2, long long_2)
	{
		list_1.Sort(new Comparison<GStruct136>(GClass1322.GClass1323.instance.method_0));
		BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream());
		try
		{
			binaryWriter.Write(new byte[int_2]);
			GClass1322 gclass = new GClass1322(string_1);
			try
			{
				using (FileStream fileStream = File.OpenRead(string_1))
				{
					int num = gclass.method_6();
					foreach (GStruct136 gstruct in list_1)
					{
						if (gclass.dictionary_0.ContainsKey(gstruct.method_0()))
						{
							GStruct136 gstruct2 = gclass.dictionary_0[gstruct.method_0()];
							long num2 = (long)gstruct.method_4() - binaryWriter.BaseStream.Position;
							if (num2 > 0L)
							{
								binaryWriter.Write(new byte[num2]);
							}
							byte[] array = new byte[gstruct.method_2()];
							binaryWriter.Seek(gstruct.method_4() + int_2, SeekOrigin.Begin);
							fileStream.Seek((long)(gstruct2.method_4() + num), SeekOrigin.Begin);
							fileStream.Read(array, 0, array.Length);
							binaryWriter.Write(array);
						}
					}
				}
			}
			finally
			{
				((IDisposable)gclass).Dispose();
			}
			binaryWriter.Seek(0, SeekOrigin.Begin);
			using (FileStream fileStream2 = File.Open(string_1, FileMode.Create))
			{
				byte[] buffer = new byte[524288];
				Stream baseStream = binaryWriter.BaseStream;
				int count;
				while ((count = baseStream.Read(buffer, 0, 524288)) > 0)
				{
					fileStream2.Write(buffer, 0, count);
				}
				long position = fileStream2.Position;
			}
		}
		finally
		{
			((IDisposable)binaryWriter).Dispose();
		}
	}

	// Token: 0x06004896 RID: 18582 RVA: 0x001D84B4 File Offset: 0x001D66B4
	public List<GStruct136> method_29()
	{
		List<GStruct136> list = new List<GStruct136>();
		foreach (GStruct136 item in this.dictionary_0.Values)
		{
			list.Add(item);
		}
		return list;
	}

	// Token: 0x06004897 RID: 18583 RVA: 0x00033157 File Offset: 0x00031357
	public bool Save()
	{
		return this.Save(false);
	}

	// Token: 0x06004898 RID: 18584 RVA: 0x001D8514 File Offset: 0x001D6714
	public bool Save(bool bool_7)
	{
		this.method_33();
		if (!this.bool_1 && !bool_7)
		{
			throw new Exception("Cannot save a no-video beatmap if it's missing videodata when ignoreHeader is set to false");
		}
		if (!this.bool_2 && !this.bool_3)
		{
			return false;
		}
		if (this.list_0.Count != 0)
		{
			throw new IOException("Cannot save while streams are open.");
		}
		if (this.dictionary_0.Count + this.dictionary_1.Count == 0)
		{
			throw new IOException("Cannot save an empty package.");
		}
		if (this.stream_0 != null)
		{
			this.stream_0.Close();
		}
		byte[] array = null;
		if (this.bool_4)
		{
			this.bool_2 = true;
			this.bool_3 = true;
		}
		else
		{
			array = File.ReadAllBytes(this.string_0);
		}
		using (GClass29 gclass = new GClass30())
		{
			BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream());
			try
			{
				gclass.IV = this.byte_3;
				gclass.Key = this.byte_1;
				binaryWriter.Write(new byte[]
				{
					236,
					72,
					79
				});
				binaryWriter.Write(0);
				SortedDictionary<string, byte[]> sortedDictionary = new SortedDictionary<string, byte[]>(new GClass1322.GClass1324());
				Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
				Dictionary<string, DateTime> dictionary2 = new Dictionary<string, DateTime>();
				Dictionary<string, DateTime> dictionary3 = new Dictionary<string, DateTime>();
				byte[] array3;
				if (this.bool_2)
				{
					foreach (KeyValuePair<string, GStruct136> keyValuePair in this.dictionary_0)
					{
						byte[] array2 = new byte[keyValuePair.Value.method_2()];
						Array.Copy(array, this.int_0 + keyValuePair.Value.method_4(), array2, 0, array2.Length);
						sortedDictionary.Add(keyValuePair.Key, array2);
						dictionary2[keyValuePair.Key] = keyValuePair.Value.method_8();
						dictionary3[keyValuePair.Key] = keyValuePair.Value.method_10();
					}
					this.method_11(this.dictionary_1, gclass.CreateEncryptor());
					foreach (KeyValuePair<string, byte[]> keyValuePair2 in this.dictionary_1)
					{
						sortedDictionary.Add(keyValuePair2.Key, keyValuePair2.Value);
						dictionary2[keyValuePair2.Key] = this.dictionary_2[keyValuePair2.Key];
						dictionary3[keyValuePair2.Key] = this.dictionary_3[keyValuePair2.Key];
					}
					array3 = GClass1322.smethod_0(sortedDictionary);
				}
				else
				{
					array3 = new byte[array.Length - this.int_0];
					Array.Copy(array, this.int_0, array3, 0, array3.Length);
				}
				byte[] array4 = new byte[this.byte_3.Length];
				for (int i = 0; i < array4.Length; i++)
				{
					array4[i] = (this.byte_3[i] ^ array3[i]);
				}
				binaryWriter.Write(array4);
				byte[] array5;
				if (!this.bool_3 && !this.bool_2)
				{
					array5 = new byte[this.int_1 - 68];
					Array.Copy(array, 68, array5, 0, array5.Length);
					binaryWriter.Write(array5);
				}
				else
				{
					array5 = GClass1322.smethod_1(this.dictionary_5);
					binaryWriter.Write(array5);
					binaryWriter.Write(this.sortedDictionary_0.Count);
					foreach (KeyValuePair<string, int> keyValuePair3 in this.sortedDictionary_0)
					{
						binaryWriter.Write(keyValuePair3.Key);
						binaryWriter.Write(keyValuePair3.Value);
					}
					GStream16 gstream = new GStream16(binaryWriter.BaseStream, (GEnum4)0, this.byte_1);
					try
					{
						gstream.Write(GClass1322.byte_2, 0, 64);
					}
					finally
					{
						((IDisposable)gstream).Dispose();
					}
				}
				int num = (int)binaryWriter.BaseStream.Position;
				if (this.bool_2)
				{
					byte[] array6 = this.method_12(sortedDictionary, dictionary, dictionary2, dictionary3, gclass.CreateEncryptor());
					this.method_3(GClass1322.smethod_2(array6, sortedDictionary.Count * 4, 209));
					int num2 = array6.Length;
					for (int j = 0; j < 16; j += 2)
					{
						num2 += ((int)this.method_2()[j] | (int)this.method_2()[j + 1] << 17);
					}
					binaryWriter.Write(num2);
					binaryWriter.Write(array6);
				}
				else
				{
					byte[] array7 = new byte[this.int_0 - this.int_1];
					Array.Copy(array, this.int_1, array7, 0, array7.Length);
					binaryWriter.Write(array7);
				}
				int num3 = (int)binaryWriter.BaseStream.Position;
				binaryWriter.Write(array3);
				if (!bool_7)
				{
					this.method_1(GClass1322.smethod_2(array5, this.dictionary_5.Count * 3, 167));
					this.method_5(this.method_13(new MemoryStream(array3, false), array3.Length / 2, 159));
				}
				using (FileStream fileStream = File.Open(this.string_0, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					byte[] buffer = new byte[524288];
					binaryWriter.Seek(0, SeekOrigin.Begin);
					Stream baseStream = binaryWriter.BaseStream;
					baseStream.Read(buffer, 0, 20);
					fileStream.Write(buffer, 0, 20);
					fileStream.Write(this.method_0(), 0, 16);
					fileStream.Write(this.method_2(), 0, 16);
					fileStream.Write(this.method_4(), 0, 16);
					int count;
					while ((count = baseStream.Read(buffer, 0, 524288)) > 0)
					{
						fileStream.Write(buffer, 0, count);
					}
				}
				binaryWriter.Close();
				gclass.Clear();
				if (this.bool_2)
				{
					this.dictionary_0.Clear();
					int num4 = 0;
					foreach (KeyValuePair<string, byte[]> keyValuePair4 in sortedDictionary)
					{
						this.dictionary_0.Add(keyValuePair4.Key, new GStruct136(keyValuePair4.Key, num4, keyValuePair4.Value.Length, dictionary[keyValuePair4.Key], dictionary2[keyValuePair4.Key], dictionary3[keyValuePair4.Key]));
						num4 += keyValuePair4.Value.Length;
					}
				}
				this.int_1 = num;
				this.int_0 = num3;
				this.bool_4 = false;
				this.bool_3 = false;
				this.bool_2 = false;
				this.dictionary_2.Clear();
				this.dictionary_3.Clear();
				this.dictionary_1.Clear();
			}
			finally
			{
				((IDisposable)binaryWriter).Dispose();
			}
		}
		this.stream_0 = File.Open(this.string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		return true;
	}

	// Token: 0x06004899 RID: 18585 RVA: 0x001D8C74 File Offset: 0x001D6E74
	public void Close()
	{
		if (this.bool_0)
		{
			return;
		}
		if (this.list_0 != null)
		{
			foreach (GStream18 gstream in new List<GStream18>(this.list_0))
			{
				gstream.Close();
			}
		}
		if (this.byte_3 != null)
		{
			Array.Clear(this.byte_3, 0, this.byte_3.Length);
		}
		if (this.dictionary_0 != null)
		{
			this.dictionary_0.Clear();
		}
		if (this.dictionary_1 != null)
		{
			this.dictionary_1.Clear();
		}
		if (this.dictionary_2 != null)
		{
			this.dictionary_2.Clear();
		}
		if (this.dictionary_3 != null)
		{
			this.dictionary_3.Clear();
		}
		if (this.dictionary_4 != null)
		{
			this.dictionary_4.Clear();
		}
		if (this.dictionary_5 != null)
		{
			this.dictionary_5.Clear();
		}
		if (this.stream_0 != null)
		{
			this.stream_0.Close();
			this.stream_0.Dispose();
		}
		this.bool_0 = true;
	}

	// Token: 0x0600489A RID: 18586 RVA: 0x001D8D90 File Offset: 0x001D6F90
	public bool method_30(int int_2, bool bool_7)
	{
		try
		{
			object obj = this.object_0;
			lock (obj)
			{
				if (!Monitor.TryEnter(this.object_0, int_2))
				{
					return false;
				}
			}
		}
		catch
		{
			return false;
		}
		if (bool_7 && this.stream_0 != null)
		{
			this.stream_0.Close();
			this.stream_0 = null;
		}
		return true;
	}

	// Token: 0x0600489B RID: 18587 RVA: 0x001D8E10 File Offset: 0x001D7010
	public void method_31()
	{
		if (this.stream_0 == null)
		{
			this.stream_0 = File.Open(this.string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		object obj = this.object_0;
		lock (obj)
		{
			Monitor.Exit(this.object_0);
		}
	}

	// Token: 0x0600489C RID: 18588 RVA: 0x00033160 File Offset: 0x00031360
	public void Dispose()
	{
		this.method_32(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600489D RID: 18589 RVA: 0x0003316F File Offset: 0x0003136F
	private void method_32(bool bool_7)
	{
		this.Close();
	}

	// Token: 0x0600489E RID: 18590 RVA: 0x00033177 File Offset: 0x00031377
	private void method_33()
	{
		if (this.bool_0)
		{
			throw new Exception("Object is closed.");
		}
	}

	// Token: 0x04003588 RID: 13704
	private static readonly MD5CryptoServiceProvider md5CryptoServiceProvider_0 = new MD5CryptoServiceProvider();

	// Token: 0x04003589 RID: 13705
	private static byte[] byte_0 = new byte[]
	{
		216,
		98,
		163,
		48,
		2,
		109,
		118,
		89,
		244,
		247,
		37,
		194,
		235,
		70,
		174,
		52,
		13,
		106,
		97,
		84,
		242,
		62,
		186,
		48,
		25,
		66,
		72,
		85,
		242,
		22,
		15,
		92
	};

	// Token: 0x0400358A RID: 13706
	private byte[] byte_1;

	// Token: 0x0400358B RID: 13707
	private static readonly byte[] byte_2 = new byte[64];

	// Token: 0x0400358C RID: 13708
	private string string_0;

	// Token: 0x0400358D RID: 13709
	private Dictionary<string, GStruct136> dictionary_0;

	// Token: 0x0400358E RID: 13710
	private Dictionary<string, byte[]> dictionary_1;

	// Token: 0x0400358F RID: 13711
	private long long_0;

	// Token: 0x04003590 RID: 13712
	private byte[] byte_3;

	// Token: 0x04003591 RID: 13713
	private byte[] byte_4;

	// Token: 0x04003592 RID: 13714
	private byte[] byte_5;

	// Token: 0x04003593 RID: 13715
	private byte[] byte_6;

	// Token: 0x04003594 RID: 13716
	private SortedDictionary<string, int> sortedDictionary_0;

	// Token: 0x04003595 RID: 13717
	private Dictionary<string, DateTime> dictionary_2;

	// Token: 0x04003596 RID: 13718
	private Dictionary<string, DateTime> dictionary_3;

	// Token: 0x04003597 RID: 13719
	private Dictionary<string, bool> dictionary_4;

	// Token: 0x04003598 RID: 13720
	private List<GStream18> list_0;

	// Token: 0x04003599 RID: 13721
	private Dictionary<GEnum188, string> dictionary_5;

	// Token: 0x0400359A RID: 13722
	private Stream stream_0;

	// Token: 0x0400359B RID: 13723
	internal bool bool_0;

	// Token: 0x0400359C RID: 13724
	private bool bool_1;

	// Token: 0x0400359D RID: 13725
	private bool bool_2;

	// Token: 0x0400359E RID: 13726
	private bool bool_3;

	// Token: 0x0400359F RID: 13727
	private bool bool_4;

	// Token: 0x040035A0 RID: 13728
	private int int_0;

	// Token: 0x040035A1 RID: 13729
	private int int_1;

	// Token: 0x040035A2 RID: 13730
	private bool bool_5;

	// Token: 0x040035A3 RID: 13731
	private long long_1;

	// Token: 0x040035A4 RID: 13732
	private bool bool_6;

	// Token: 0x040035A5 RID: 13733
	private object object_0;

	// Token: 0x02000A3E RID: 2622
	[Serializable]
	public sealed class GClass1323
	{
		// Token: 0x060048A0 RID: 18592 RVA: 0x000331B1 File Offset: 0x000313B1
		internal int method_0(GStruct136 gstruct136_0, GStruct136 gstruct136_1)
		{
			return gstruct136_0.method_4() - gstruct136_1.method_4();
		}

		// Token: 0x040035A6 RID: 13734
		public static readonly GClass1322.GClass1323 instance = new GClass1322.GClass1323();

		// Token: 0x040035A7 RID: 13735
		public static Comparison<GStruct136> comparison;
	}

	// Token: 0x02000A3F RID: 2623
	public sealed class GClass1324 : IComparer<string>
	{
		// Token: 0x060048A3 RID: 18595 RVA: 0x000331CE File Offset: 0x000313CE
		public int Compare(string x, string y)
		{
			if (x == y)
			{
				return 0;
			}
			if (GClass1322.smethod_7(x))
			{
				return 1;
			}
			if (GClass1322.smethod_7(y))
			{
				return -1;
			}
			return x.CompareTo(y);
		}
	}
}
