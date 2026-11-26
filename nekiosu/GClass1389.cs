using System;
using OpenTK.Graphics.ES20;

// Token: 0x02000AAC RID: 2732
public static class GClass1389
{
	// Token: 0x06004BCF RID: 19407 RVA: 0x001E9224 File Offset: 0x001E7424
	internal static void smethod_0(int int_3)
	{
		if (int_3 < 0 || int_3 > 16384)
		{
			throw new ArgumentOutOfRangeException("quadCount");
		}
		int num = int_3 * 6;
		if (GClass1389.int_2 != GControl1.BufferContextGeneration)
		{
			GL.GenBuffers(1, ref GClass1389.int_0);
			GClass1389.int_2 = GControl1.BufferContextGeneration;
			GClass1389.int_1 = 0;
		}
		GControl1.smethod_19(34963, GClass1389.int_0);
		if (num <= GClass1389.int_1)
		{
			return;
		}
		ushort[] array = new ushort[num];
		int i = 0;
		int num2 = 0;
		while (i < num)
		{
			array[i] = (ushort)num2;
			array[i + 1] = (ushort)(num2 + 1);
			array[i + 2] = (ushort)(num2 + 3);
			array[i + 3] = (ushort)(num2 + 2);
			array[i + 4] = (ushort)(num2 + 3);
			array[i + 5] = (ushort)(num2 + 1);
			i += 6;
			num2 += 4;
		}
		GL.BufferData<ushort>(34963, (IntPtr)(num * 2), array, 35044);
		GClass1389.int_1 = num;
	}

	// Token: 0x04003876 RID: 14454
	public static int int_0;

	// Token: 0x04003877 RID: 14455
	public static int int_1;

	// Token: 0x04003878 RID: 14456
	private static int int_2 = -1;
}
