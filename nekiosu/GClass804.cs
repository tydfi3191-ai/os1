using System;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x020005A0 RID: 1440
public static class GClass804
{
	// Token: 0x06002C6D RID: 11373 RVA: 0x00113094 File Offset: 0x00111294
	internal static float smethod_0(Control control_0, bool bool_0)
	{
		if (!bool_0 && GClass804.float_0 > 0f)
		{
			return GClass804.float_0;
		}
		float result;
		using (Graphics graphics = control_0.CreateGraphics())
		{
			result = (GClass804.float_0 = graphics.DpiX);
		}
		return result;
	}

	// Token: 0x0400208B RID: 8331
	private static float float_0;
}
