using System;
using System.Collections.Generic;
using OpenTK.Graphics;

// Token: 0x020002CE RID: 718
public sealed class GClass399
{
	// Token: 0x06001564 RID: 5476 RVA: 0x0007558C File Offset: 0x0007378C
	public GraphicsMode Method12900(ColorFormat colorFormat_0, int int_0, int int_1, int int_2, ColorFormat colorFormat_1, int int_3, bool bool_0, out IntPtr intptr_0)
	{
		do
		{
			intptr_0 = this.Method12903(colorFormat_0, int_0, int_1, int_2, colorFormat_1, int_3, bool_0);
			if (intptr_0 == IntPtr.Zero && !GClass399.Method12901(ref colorFormat_0, ref int_0, ref int_1, ref int_2, ref colorFormat_1, ref int_3, ref bool_0))
			{
				goto Block_1;
			}
		}
		while (intptr_0 == IntPtr.Zero);
		return this.Method12902(intptr_0);
		Block_1:
		throw new GraphicsModeException("Requested GraphicsMode not available, error: " + GClass394.aglGetError().ToString());
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x00075610 File Offset: 0x00073810
	private static bool Method12901(ref ColorFormat colorFormat_0, ref int int_0, ref int int_1, ref int int_2, ref ColorFormat colorFormat_1, ref int int_3, ref bool bool_0)
	{
		if (colorFormat_1 != 0)
		{
			colorFormat_1 = 0;
			return true;
		}
		if (int_3 > 2)
		{
			int_3 = 2;
			return true;
		}
		if (int_2 > 0)
		{
			int_2 = Math.Max(int_2 - 1, 0);
			return true;
		}
		if (bool_0)
		{
			bool_0 = false;
			return true;
		}
		if (int_1 != 0)
		{
			int_1 = 0;
			return true;
		}
		if (int_0 != 0)
		{
			int_0 = 0;
			return true;
		}
		if (colorFormat_0 != 24)
		{
			colorFormat_0 = 24;
			return true;
		}
		if (int_3 != 0)
		{
			int_3 = 0;
			return true;
		}
		return false;
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x000756AC File Offset: 0x000738AC
	private GraphicsMode Method12902(IntPtr intptr_0)
	{
		int num;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)8, out num);
		int num2;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)9, out num2);
		int num3;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)10, out num3);
		int num4;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)11, out num4);
		int num5;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)17, out num5);
		int num6;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)14, out num6);
		int num7;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)15, out num7);
		int num8;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)16, out num8);
		int num9;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)12, out num9);
		int num10;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)13, out num10);
		int num11;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)56, out num11);
		int num12;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)5, out num12);
		int num13;
		GClass394.aglDescribePixelFormat(intptr_0, (GClass394.GEnum67)6, out num13);
		return new GraphicsMode(new ColorFormat(num, num2, num3, num4), num9, num10, num11, new ColorFormat(num6, num7, num8, num5), num12 + 1, num13 != 0);
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x00075770 File Offset: 0x00073970
	private IntPtr Method12903(ColorFormat colorFormat_0, int int_0, int int_1, int int_2, ColorFormat colorFormat_1, int int_3, bool bool_0)
	{
		List<int> list = new List<int>();
		if (colorFormat_0.BitsPerPixel > 0)
		{
			if (!colorFormat_0.IsIndexed)
			{
				list.Add(4);
			}
			list.Add(8);
			list.Add(colorFormat_0.Red);
			list.Add(9);
			list.Add(colorFormat_0.Green);
			list.Add(10);
			list.Add(colorFormat_0.Blue);
			list.Add(11);
			list.Add(colorFormat_0.Alpha);
		}
		if (int_0 > 0)
		{
			list.Add(12);
			list.Add(int_0);
		}
		if (int_3 > 1)
		{
			list.Add(5);
		}
		if (int_1 > 0)
		{
			list.Add(13);
			list.Add(int_1);
		}
		if (colorFormat_1.BitsPerPixel > 0)
		{
			list.Add(17);
			list.Add(colorFormat_1.Alpha);
			list.Add(16);
			list.Add(colorFormat_1.Blue);
			list.Add(15);
			list.Add(colorFormat_1.Green);
			list.Add(14);
			list.Add(colorFormat_1.Red);
		}
		if (int_2 > 0)
		{
			list.Add(55);
			list.Add(1);
			list.Add(56);
			list.Add(int_2);
		}
		if (bool_0)
		{
			list.Add(6);
		}
		list.Add(0);
		list.Add(0);
		return GClass394.aglChoosePixelFormat(IntPtr.Zero, 0, list.ToArray());
	}
}
