using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x0200020E RID: 526
[ComVisible(false)]
public static class GClass286
{
	// Token: 0x0600108E RID: 4238 RVA: 0x00067324 File Offset: 0x00065524
	public static byte[] Compress(byte[] byte_0)
	{
		object obj = GClass286.value;
		byte[] result;
		lock (obj)
		{
			MemoryStream memoryStream = new MemoryStream(byte_0);
			MemoryStream memoryStream2 = new MemoryStream();
			GClass286.lzmaEncoder.Method4578(GClass286.propertyIds, GClass286.valueArray);
			GClass286.lzmaEncoder.Method4574(memoryStream2);
			long length = memoryStream.Length;
			for (int i = 0; i < 8; i++)
			{
				memoryStream2.WriteByte((byte)(length >> 8 * i));
			}
			GClass286.lzmaEncoder.Method6888(memoryStream, memoryStream2, -1L, -1L, null);
			result = memoryStream2.ToArray();
		}
		return result;
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x000673DC File Offset: 0x000655DC
	public static MemoryStream DecompressStream(Stream stream_0)
	{
		object obj = GClass286.value;
		MemoryStream result;
		lock (obj)
		{
			GClass287 gclass = new GClass287();
			stream_0.Seek(0L, SeekOrigin.Begin);
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[5];
			if (stream_0.Read(array, 0, 5) != 5)
			{
				throw new Exception("input .lzma is too short");
			}
			long num = 0L;
			for (int i = 0; i < 8; i++)
			{
				int num2 = stream_0.ReadByte();
				if (num2 < 0)
				{
					throw new Exception("Can't Read 1");
				}
				num |= (long)((long)((ulong)((byte)num2)) << 8 * i);
			}
			gclass.Method6889(array);
			long long_ = stream_0.Length - stream_0.Position;
			gclass.Method6888(stream_0, memoryStream, long_, num, null);
			result = memoryStream;
		}
		return result;
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x000674C4 File Offset: 0x000656C4
	public static MemoryStream CompressStream(Stream stream_0)
	{
		object obj = GClass286.value;
		MemoryStream result;
		lock (obj)
		{
			stream_0.Seek(0L, SeekOrigin.Begin);
			MemoryStream memoryStream = new MemoryStream();
			GClass286.lzmaEncoder.Method4578(GClass286.propertyIds, GClass286.valueArray);
			GClass286.lzmaEncoder.Method4574(memoryStream);
			long length = stream_0.Length;
			for (int i = 0; i < 8; i++)
			{
				memoryStream.WriteByte((byte)(length >> 8 * i));
			}
			GClass286.lzmaEncoder.Method6888(stream_0, memoryStream, -1L, -1L, null);
			result = memoryStream;
		}
		return result;
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00067580 File Offset: 0x00065780
	public static byte[] DecompressResource(Assembly assembly_0, string string_0)
	{
		object obj = GClass286.value;
		byte[] result;
		lock (obj)
		{
			Stream manifestResourceStream = assembly_0.GetManifestResourceStream(string_0);
			byte[] array = new byte[(int)manifestResourceStream.Length];
			manifestResourceStream.Read(array, 0, array.Length);
			result = GClass286.Decompress(array);
		}
		return result;
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x000675E0 File Offset: 0x000657E0
	public static byte[] Decompress(byte[] byte_0)
	{
		object obj = GClass286.value;
		byte[] result;
		lock (obj)
		{
			MemoryStream memoryStream = new MemoryStream(byte_0);
			GClass287 gclass = new GClass287();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			MemoryStream memoryStream2 = new MemoryStream();
			byte[] array = new byte[5];
			if (memoryStream.Read(array, 0, 5) != 5)
			{
				throw new Exception("input .lzma is too short");
			}
			long num = 0L;
			for (int i = 0; i < 8; i++)
			{
				int num2 = memoryStream.ReadByte();
				if (num2 < 0)
				{
					throw new Exception("Can't Read 1");
				}
				num |= (long)((long)((ulong)((byte)num2)) << 8 * i);
			}
			gclass.Method6889(array);
			long long_ = memoryStream.Length - memoryStream.Position;
			gclass.Method6888(memoryStream, memoryStream2, long_, num, null);
			result = memoryStream2.ToArray();
		}
		return result;
	}

	// Token: 0x04000808 RID: 2056
	private static int dictionarySize = 2097152;

	// Token: 0x04000809 RID: 2057
	private static bool flag = false;

	// Token: 0x0400080A RID: 2058
	private static GEnum55[] propertyIds = new GEnum55[]
	{
		(GEnum55)1024,
		(GEnum55)1088,
		(GEnum55)1089,
		(GEnum55)1090,
		(GEnum55)1136,
		(GEnum55)1104,
		(GEnum55)1105,
		(GEnum55)1168
	};

	// Token: 0x0400080B RID: 2059
	private static object[] valueArray = new object[]
	{
		GClass286.dictionarySize,
		2,
		3,
		0,
		2,
		255,
		"bt4",
		GClass286.flag
	};

	// Token: 0x0400080C RID: 2060
	private static GClass290 lzmaEncoder = new GClass290();

	// Token: 0x0400080D RID: 2061
	private static object value = new object();
}
