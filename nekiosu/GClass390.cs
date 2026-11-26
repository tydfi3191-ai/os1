using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Resources;

// Token: 0x020002B6 RID: 694
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
public sealed class GClass390
{
	// Token: 0x060014EF RID: 5359 RVA: 0x00006D4B File Offset: 0x00004F4B
	internal GClass390()
	{
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x000134F0 File Offset: 0x000116F0
	internal static ResourceManager GetResourceManager()
	{
		if (GClass390.resourceManager == null)
		{
			GClass390.resourceManager = new ResourceManager("Microsoft.Xna.Framework.MathResources", typeof(GClass390).Assembly);
		}
		return GClass390.resourceManager;
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x0001351C File Offset: 0x0001171C
	internal static CultureInfo GetCultureInfo()
	{
		return GClass390.cultureInfo2;
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x00013523 File Offset: 0x00011723
	internal static void SetCultureInfo(CultureInfo cultureInfo_0)
	{
		GClass390.cultureInfo2 = cultureInfo_0;
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x0001352B File Offset: 0x0001172B
	internal static string GetBoundingBoxZeroPointsMessage()
	{
		return GClass390.GetResourceManager().GetString("BoundingBoxZeroPoints", GClass390.cultureInfo2);
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x00013541 File Offset: 0x00011741
	internal static string GetBoundingSphereZeroPointsMessage()
	{
		return GClass390.GetResourceManager().GetString("BoundingSphereZeroPoints", GClass390.cultureInfo2);
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x00013557 File Offset: 0x00011757
	internal static string GetInvalidStringFormatMessage()
	{
		return GClass390.GetResourceManager().GetString("InvalidStringFormat", GClass390.cultureInfo2);
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x0001356D File Offset: 0x0001176D
	internal static string GetNegativePlaneDistanceMessage()
	{
		return GClass390.GetResourceManager().GetString("NegativePlaneDistance", GClass390.cultureInfo2);
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x00013583 File Offset: 0x00011783
	internal static string GetNegativeRadiusMessage()
	{
		return GClass390.GetResourceManager().GetString("NegativeRadius", GClass390.cultureInfo2);
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x00013599 File Offset: 0x00011799
	internal static string GetNotEnoughCornersMessage()
	{
		return GClass390.GetResourceManager().GetString("NotEnoughCorners", GClass390.cultureInfo2);
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x000135AF File Offset: 0x000117AF
	internal static string GetNotEnoughSourceSizeMessage()
	{
		return GClass390.GetResourceManager().GetString("NotEnoughSourceSize", GClass390.cultureInfo2);
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x000135C5 File Offset: 0x000117C5
	internal static string GetNotEnoughTargetSizeMessage()
	{
		return GClass390.GetResourceManager().GetString("NotEnoughTargetSize", GClass390.cultureInfo2);
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x000135DB File Offset: 0x000117DB
	internal static string GetOppositePlanesMessage()
	{
		return GClass390.GetResourceManager().GetString("OppositePlanes", GClass390.cultureInfo2);
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x000135F1 File Offset: 0x000117F1
	internal static string GetOutRangeFieldOfViewMessage()
	{
		return GClass390.GetResourceManager().GetString("OutRangeFieldOfView", GClass390.cultureInfo2);
	}

	// Token: 0x040009DA RID: 2522
	private static ResourceManager resourceManager;

	// Token: 0x040009DB RID: 2523
	private static CultureInfo cultureInfo2;
}
