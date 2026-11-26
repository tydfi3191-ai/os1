using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020006CA RID: 1738
[ComVisible(false)]
public static class GClass944
{
	// Token: 0x060033A6 RID: 13222 RVA: 0x00154BB0 File Offset: 0x00152DB0
	public static string smethod_0(GEnum149 genum149_0)
	{
		string result;
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			result = "osu!taiko";
			break;
		case GEnum149.CatchTheBeat:
			result = "osu!catch";
			break;
		case GEnum149.OsuMania:
			result = "osu!mania";
			break;
		default:
			result = "osu!";
			break;
		}
		return result;
	}

	// Token: 0x04002692 RID: 9874
	public static NumberFormatInfo numberFormatInfo_0 = new CultureInfo("en-US", false).NumberFormat;

	// Token: 0x04002693 RID: 9875
	public static int int_0 = 0;

	// Token: 0x04002694 RID: 9876
	public static bool bool_0 = false;
}
