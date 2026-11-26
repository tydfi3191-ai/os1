using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;

// Token: 0x02000352 RID: 850
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[DebuggerNonUserCode]
public sealed class GClass466
{
	// Token: 0x06001A65 RID: 6757 RVA: 0x00006D4B File Offset: 0x00004F4B
	internal GClass466()
	{
	}

	// Token: 0x06001A66 RID: 6758 RVA: 0x00016DA6 File Offset: 0x00014FA6
	internal static ResourceManager GetResourceManager()
	{
		if (GClass466.resourceManager == null)
		{
			GClass466.resourceManager = new ResourceManager("Resources", typeof(GClass466).Assembly);
		}
		return GClass466.resourceManager;
	}

	// Token: 0x06001A67 RID: 6759 RVA: 0x00016DD2 File Offset: 0x00014FD2
	internal static CultureInfo GetCulture()
	{
		return GClass466.currentCulture;
	}

	// Token: 0x06001A68 RID: 6760 RVA: 0x00016DD9 File Offset: 0x00014FD9
	internal static void SetCulture(CultureInfo cultureInfo_0)
	{
		GClass466.currentCulture = cultureInfo_0;
	}

	// Token: 0x06001A69 RID: 6761 RVA: 0x00016DE1 File Offset: 0x00014FE1
	internal static Bitmap GetAddImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("add", GClass466.currentCulture);
	}

	// Token: 0x06001A6A RID: 6762 RVA: 0x00016DFC File Offset: 0x00014FFC
	internal static Bitmap GetAimodErrorImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("aimod_error", GClass466.currentCulture);
	}

	// Token: 0x06001A6B RID: 6763 RVA: 0x00016E17 File Offset: 0x00015017
	internal static Bitmap GetAimodInfoImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("aimod_info", GClass466.currentCulture);
	}

	// Token: 0x06001A6C RID: 6764 RVA: 0x00016E32 File Offset: 0x00015032
	internal static Bitmap GetAimodWarningImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("aimod_warning", GClass466.currentCulture);
	}

	// Token: 0x06001A6D RID: 6765 RVA: 0x00016E4D File Offset: 0x0001504D
	internal static string GetEnglishLocalisation()
	{
		return GClass466.GetResourceManager().GetString("en", GClass466.currentCulture);
	}

	// Token: 0x06001A6E RID: 6766 RVA: 0x00016E63 File Offset: 0x00015063
	internal static Bitmap GetGlassButtonImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("glassbutton", GClass466.currentCulture);
	}

	// Token: 0x06001A6F RID: 6767 RVA: 0x00016E7E File Offset: 0x0001507E
	internal static Bitmap GetGlassCornerImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("glasscorner", GClass466.currentCulture);
	}

	// Token: 0x06001A70 RID: 6768 RVA: 0x00016E99 File Offset: 0x00015099
	internal static Bitmap GetGreenBulletImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("greenbullet", GClass466.currentCulture);
	}

	// Token: 0x06001A71 RID: 6769 RVA: 0x00016EB4 File Offset: 0x000150B4
	internal static Bitmap GetOsuCrashImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("osu_crash", GClass466.currentCulture);
	}

	// Token: 0x06001A72 RID: 6770 RVA: 0x00016ECF File Offset: 0x000150CF
	internal static Bitmap GetRedBulletImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("redbullet", GClass466.currentCulture);
	}

	// Token: 0x06001A73 RID: 6771 RVA: 0x00016EEA File Offset: 0x000150EA
	internal static Bitmap GetSplashImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("splash", GClass466.currentCulture);
	}

	// Token: 0x06001A74 RID: 6772 RVA: 0x00016F05 File Offset: 0x00015105
	internal static Bitmap GetSubImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("sub", GClass466.currentCulture);
	}

	// Token: 0x06001A75 RID: 6773 RVA: 0x00016F20 File Offset: 0x00015120
	internal static Bitmap GetUpdaterGrid1Image()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("updater_grid1", GClass466.currentCulture);
	}

	// Token: 0x06001A76 RID: 6774 RVA: 0x00016F3B File Offset: 0x0001513B
	internal static Bitmap GetUpdaterGrid2Image()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("updater_grid2", GClass466.currentCulture);
	}

	// Token: 0x06001A77 RID: 6775 RVA: 0x00016F56 File Offset: 0x00015156
	internal static Bitmap GetUpdaterGrid3Image()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("updater_grid3", GClass466.currentCulture);
	}

	// Token: 0x06001A78 RID: 6776 RVA: 0x00016F71 File Offset: 0x00015171
	internal static Bitmap GetUpdaterGrid4Image()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("updater_grid4", GClass466.currentCulture);
	}

	// Token: 0x06001A79 RID: 6777 RVA: 0x00016F8C File Offset: 0x0001518C
	internal static Bitmap GetUpdaterLogoImage()
	{
		return (Bitmap)GClass466.GetResourceManager().GetObject("updater_logo", GClass466.currentCulture);
	}

	// Token: 0x04000C9D RID: 3229
	private static ResourceManager resourceManager;

	// Token: 0x04000C9E RID: 3230
	private static CultureInfo currentCulture;
}
