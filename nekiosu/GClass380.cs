using System;
using System.IO;

// Token: 0x020002A2 RID: 674
public static class GClass380
{
	// Token: 0x06001477 RID: 5239 RVA: 0x00013195 File Offset: 0x00011395
	public static void WriteInt32(int int_0, byte[] byte_0, int int_1)
	{
		byte_0[int_1] = (byte)int_0;
		byte_0[int_1 + 1] = (byte)(int_0 >> 8);
		byte_0[int_1 + 2] = (byte)(int_0 >> 16);
		byte_0[int_1 + 3] = (byte)(int_0 >> 24);
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x000732C4 File Offset: 0x000714C4
	public static void WriteInt64(long long_0, byte[] byte_0, int int_0)
	{
		byte_0[int_0] = (byte)long_0;
		byte_0[int_0 + 1] = (byte)(long_0 >> 8);
		byte_0[int_0 + 2] = (byte)(long_0 >> 16);
		byte_0[int_0 + 3] = (byte)(long_0 >> 24);
		byte_0[int_0 + 4] = (byte)(long_0 >> 32);
		byte_0[int_0 + 5] = (byte)(long_0 >> 40);
		byte_0[int_0 + 6] = (byte)(long_0 >> 48);
		byte_0[int_0 + 7] = (byte)(long_0 >> 56);
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x0007331C File Offset: 0x0007151C
	public static byte[] GetInt32Bytes(int int_0)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.GetBytes(int_0);
		}
		byte[] array = new byte[4];
		GClass380.WriteInt32(int_0, array, 0);
		return array;
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x00073348 File Offset: 0x00071548
	public static byte[] GetInt64Bytes(long long_0)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.GetBytes(long_0);
		}
		byte[] array = new byte[8];
		GClass380.WriteInt64(long_0, array, 0);
		return array;
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x000131B9 File Offset: 0x000113B9
	public static int ReadInt32(byte[] byte_0, int int_0)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.ToInt32(byte_0, int_0);
		}
		return (int)byte_0[int_0] | (int)byte_0[int_0 + 1] << 8 | (int)byte_0[int_0 + 2] << 16 | (int)byte_0[int_0 + 3] << 24;
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x00073374 File Offset: 0x00071574
	public static long ReadInt64(byte[] byte_0, int int_0)
	{
		if (BitConverter.IsLittleEndian)
		{
			return BitConverter.ToInt64(byte_0, int_0);
		}
		return (long)((ulong)byte_0[int_0] | (ulong)byte_0[int_0 + 1] << 8 | (ulong)byte_0[int_0 + 2] << 16 | (ulong)byte_0[int_0 + 3] << 24 | (ulong)byte_0[int_0 + 4] << 32 | (ulong)byte_0[int_0 + 5] << 40 | (ulong)byte_0[int_0 + 6] << 48 | (ulong)byte_0[int_0 + 7] << 56);
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x000733DC File Offset: 0x000715DC
	public static float ReadSingle(byte[] byte_0, int int_0)
	{
		if (BitConverter.IsLittleEndian && GStruct50.flag)
		{
			return BitConverter.ToSingle(byte_0, int_0);
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(byte_0, int_0, 4, false));
		float result = binaryReader.ReadSingle();
		binaryReader.Close();
		return result;
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x0007341C File Offset: 0x0007161C
	public static double ReadDouble(byte[] byte_0, int int_0)
	{
		if (BitConverter.IsLittleEndian && GStruct51.flag)
		{
			return BitConverter.ToDouble(byte_0, int_0);
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(byte_0, int_0, 8, false));
		double result = binaryReader.ReadDouble();
		binaryReader.Close();
		return result;
	}
}
