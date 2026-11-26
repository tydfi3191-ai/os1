using System;
using System.IO;
using System.Text;

// Token: 0x02000336 RID: 822
public sealed class GClass452
{
	// Token: 0x0600195E RID: 6494 RVA: 0x00085794 File Offset: 0x00083994
	public static int Method2138(TextReader textReader_0, byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0.Length == 0)
		{
			return 0;
		}
		char[] array = new char[byte_0.Length];
		int num = textReader_0.Read(array, int_0, int_1);
		if (num == 0)
		{
			return -1;
		}
		for (int i = int_0; i < int_0 + num; i++)
		{
			byte_0[i] = (byte)array[i];
		}
		return num;
	}

	// Token: 0x0600195F RID: 6495 RVA: 0x0001615C File Offset: 0x0001435C
	internal static byte[] Method2139(string string_0)
	{
		return Encoding.UTF8.GetBytes(string_0);
	}

	// Token: 0x06001960 RID: 6496 RVA: 0x00016169 File Offset: 0x00014369
	internal static char[] Method2140(byte[] byte_0)
	{
		return Encoding.UTF8.GetChars(byte_0);
	}

	// Token: 0x06001961 RID: 6497 RVA: 0x00016176 File Offset: 0x00014376
	public static int Method2141(int int_0, int int_1)
	{
		return int_0 >> int_1;
	}

	// Token: 0x06001962 RID: 6498 RVA: 0x0001617E File Offset: 0x0001437E
	public static long Method2141(long long_0, int int_0)
	{
		return long_0 >> int_0;
	}
}
