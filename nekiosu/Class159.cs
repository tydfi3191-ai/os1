using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000B87 RID: 2951
internal static class Class159
{
	// Token: 0x0600511B RID: 20763 RVA: 0x002073E4 File Offset: 0x002055E4
	internal static void smethod_0(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write("nekiosu-difficulty");
		gclass1289_0.Write(Class159.int_0.Length);
		foreach (int value in Class159.int_0)
		{
			gclass1289_0.Write(value);
		}
	}

	// Token: 0x0600511C RID: 20764 RVA: 0x00207428 File Offset: 0x00205628
	internal static int[] smethod_1(GClass1288 gclass1288_0)
	{
		int[] array = new int[Class159.int_0.Length];
		Stream baseStream = gclass1288_0.BaseStream;
		if (baseStream.CanSeek && baseStream.Length - baseStream.Position > 0L && !(gclass1288_0.ReadString() != "nekiosu-difficulty"))
		{
			int num = gclass1288_0.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int num2 = gclass1288_0.ReadInt32();
				if (i < array.Length)
				{
					array[i] = num2;
				}
			}
			return array;
		}
		return array;
	}

	// Token: 0x0600511D RID: 20765 RVA: 0x002074A4 File Offset: 0x002056A4
	internal static void smethod_2(int[] int_1, List<GClass1051> list_0)
	{
		for (int i = 0; i < Class159.int_0.Length; i++)
		{
			if (int_1[i] < Class159.int_0[i])
			{
				foreach (GClass1051 gclass in list_0)
				{
					gclass.method_20((GEnum149)i);
				}
			}
		}
	}

	// Token: 0x04003D9E RID: 15774
	private static readonly int[] int_0 = new int[]
	{
		0,
		20261023,
		20261023,
		20261023
	};

	// Token: 0x04003D9F RID: 15775
	private const string string_0 = "nekiosu-difficulty";
}
