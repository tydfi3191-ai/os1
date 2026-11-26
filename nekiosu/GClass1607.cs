using System;
using System.Drawing;

// Token: 0x02000C57 RID: 3159
public static class GClass1607
{
	// Token: 0x060054B5 RID: 21685 RVA: 0x002139BC File Offset: 0x00211BBC
	internal static GStruct88 smethod_0(GStruct88 gstruct88_0, float float_0)
	{
		return new GStruct88((byte)Math.Min(255f, (float)gstruct88_0.R * (1f + float_0)), (byte)Math.Min(255f, (float)gstruct88_0.G * (1f + float_0)), (byte)Math.Min(255f, (float)gstruct88_0.B * (1f + float_0)), gstruct88_0.A);
	}

	// Token: 0x060054B6 RID: 21686 RVA: 0x00213A24 File Offset: 0x00211C24
	internal static GStruct88 smethod_1(GStruct88 gstruct88_0, float float_0)
	{
		float_0 *= 0.5f;
		return new GStruct88((byte)Math.Min(255f, (float)gstruct88_0.R * (1f + 0.5f * float_0) + 255f * float_0), (byte)Math.Min(255f, (float)gstruct88_0.G * (1f + 0.5f * float_0) + 255f * float_0), (byte)Math.Min(255f, (float)gstruct88_0.B * (1f + 0.5f * float_0) + 255f * float_0), gstruct88_0.A);
	}

	// Token: 0x060054B7 RID: 21687 RVA: 0x00213AC0 File Offset: 0x00211CC0
	internal static GStruct88 smethod_2(GStruct88 gstruct88_0, float float_0)
	{
		return new GStruct88((byte)Math.Min(255f, (float)gstruct88_0.R / (1f + float_0)), (byte)Math.Min(255f, (float)gstruct88_0.G / (1f + float_0)), (byte)Math.Min(255f, (float)gstruct88_0.B / (1f + float_0)), gstruct88_0.A);
	}

	// Token: 0x060054B8 RID: 21688 RVA: 0x00213B28 File Offset: 0x00211D28
	internal static GStruct88 smethod_3(GStruct88 gstruct88_0, GStruct88 gstruct88_1, float float_0)
	{
		return new GStruct88((byte)GClass1614.smethod_15((float)gstruct88_0.R, (float)gstruct88_1.R, float_0), (byte)GClass1614.smethod_15((float)gstruct88_0.G, (float)gstruct88_1.G, float_0), (byte)GClass1614.smethod_15((float)gstruct88_0.B, (float)gstruct88_1.B, float_0), (byte)GClass1614.smethod_15((float)gstruct88_0.A, (float)gstruct88_1.A, float_0));
	}

	// Token: 0x060054B9 RID: 21689 RVA: 0x00213B90 File Offset: 0x00211D90
	internal static Color smethod_4(Color color_0, Color color_1, float float_0)
	{
		return Color.FromArgb((int)((byte)GClass1614.smethod_15((float)color_0.A, (float)color_1.A, float_0)), (int)((byte)GClass1614.smethod_15((float)color_0.R, (float)color_1.R, float_0)), (int)((byte)GClass1614.smethod_15((float)color_0.G, (float)color_1.G, float_0)), (int)((byte)GClass1614.smethod_15((float)color_0.B, (float)color_1.B, float_0)));
	}

	// Token: 0x060054BA RID: 21690 RVA: 0x0003A1FF File Offset: 0x000383FF
	internal static string smethod_5(GStruct88 gstruct88_0)
	{
		return string.Format("{0:X2}{1:X2}{2:X2}", gstruct88_0.R, gstruct88_0.G, gstruct88_0.B);
	}

	// Token: 0x060054BB RID: 21691 RVA: 0x00213C00 File Offset: 0x00211E00
	internal static GStruct88 smethod_6(string string_0)
	{
		if (string_0.Length != 6)
		{
			return GStruct88.White;
		}
		string value = string_0.Substring(0, 2);
		string value2 = string_0.Substring(2, 2);
		byte byte_ = Convert.ToByte(string_0.Substring(4, 2), 16);
		return new GStruct88(Convert.ToByte(value, 16), Convert.ToByte(value2, 16), byte_);
	}

	// Token: 0x060054BC RID: 21692 RVA: 0x0003A22C File Offset: 0x0003842C
	internal static GStruct88 smethod_7(GStruct88 gstruct88_0, byte byte_0)
	{
		return new GStruct88(gstruct88_0.R, gstruct88_0.G, gstruct88_0.B, byte_0);
	}
}
