using System;
using System.IO;

// Token: 0x02000034 RID: 52
public static class GClass31
{
	// Token: 0x0600014E RID: 334 RVA: 0x0003F680 File Offset: 0x0003D880
	public static byte[] Decode(string string_0)
	{
		if (string_0 == null)
		{
			throw new Exception();
		}
		MemoryStream memoryStream = new MemoryStream(string_0.Length * 4 / 5);
		byte[] result;
		try
		{
			int num = 0;
			uint num2 = 0U;
			foreach (char c in string_0)
			{
				if (c == 'z' && num == 0)
				{
					GClass31.WriteGroupBytes(memoryStream, num2, 0);
				}
				else
				{
					if (c < '!' || c > 'u')
					{
						throw new Exception();
					}
					checked
					{
						num2 += (uint)(unchecked((ulong)GClass31.powersOf85[num]) * (ulong)(unchecked((long)(checked(c - '!')))));
					}
					num++;
					if (num == 5)
					{
						GClass31.WriteGroupBytes(memoryStream, num2, 0);
						num = 0;
						num2 = 0U;
					}
				}
			}
			if (num == 1)
			{
				throw new Exception();
			}
			if (num > 1)
			{
				for (int j = num; j < 5; j++)
				{
					checked
					{
						num2 += 84U * GClass31.powersOf85[j];
					}
				}
				GClass31.WriteGroupBytes(memoryStream, num2, 5 - num);
			}
			result = memoryStream.ToArray();
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x0600014F RID: 335 RVA: 0x000072D1 File Offset: 0x000054D1
	private static void WriteGroupBytes(Stream stream_0, uint uint_0, int int_0)
	{
		stream_0.WriteByte((byte)(uint_0 >> 24));
		if (int_0 == 3)
		{
			return;
		}
		stream_0.WriteByte((byte)(uint_0 >> 16));
		if (int_0 != 2)
		{
			stream_0.WriteByte((byte)(uint_0 >> 8));
			if (int_0 != 1)
			{
				stream_0.WriteByte((byte)uint_0);
			}
		}
	}

	// Token: 0x04000080 RID: 128
	private static readonly uint[] powersOf85 = new uint[]
	{
		52200625U,
		614125U,
		7225U,
		85U,
		1U
	};
}
