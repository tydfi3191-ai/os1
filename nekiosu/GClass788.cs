using System;

// Token: 0x02000588 RID: 1416
public static class GClass788
{
	// Token: 0x06002BC8 RID: 11208 RVA: 0x0010D1D8 File Offset: 0x0010B3D8
	internal static GClass759 smethod_0()
	{
		GClass764 result;
		switch (GClass1507.smethod_4().method_2())
		{
		case GEnum149.Taiko:
			result = new GClass767();
			break;
		case GEnum149.CatchTheBeat:
			result = new GClass766();
			break;
		case GEnum149.OsuMania:
			result = new GClass765();
			break;
		default:
			result = new GClass764();
			break;
		}
		return result;
	}

	// Token: 0x06002BC9 RID: 11209 RVA: 0x0010D224 File Offset: 0x0010B424
	internal static GClass759 smethod_1()
	{
		GEnum149 genum = GClass1507.smethod_4().method_2();
		GClass770 result;
		if (genum != GEnum149.Taiko)
		{
			if (genum != GEnum149.OsuMania)
			{
				result = new GClass770();
			}
			else
			{
				result = new GClass771();
			}
		}
		else
		{
			result = new GClass772();
		}
		return result;
	}

	// Token: 0x06002BCA RID: 11210 RVA: 0x0010D25C File Offset: 0x0010B45C
	internal static GClass759 smethod_2()
	{
		GClass760 result;
		switch (GClass1507.smethod_4().method_2())
		{
		case GEnum149.Taiko:
			result = new GClass762();
			break;
		case GEnum149.CatchTheBeat:
			result = new GClass761();
			break;
		case GEnum149.OsuMania:
			result = new GClass763();
			break;
		default:
			result = new GClass760();
			break;
		}
		return result;
	}

	// Token: 0x06002BCB RID: 11211 RVA: 0x000214FD File Offset: 0x0001F6FD
	internal static GClass759 smethod_3()
	{
		GClass1507.smethod_4().method_2();
		return new GClass768();
	}

	// Token: 0x06002BCC RID: 11212 RVA: 0x0002150F File Offset: 0x0001F70F
	internal static GClass759 smethod_4()
	{
		return new GClass769();
	}
}
