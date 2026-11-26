using System;
using System.Diagnostics;

// Token: 0x02000C27 RID: 3111
public static class GClass1590
{
	// Token: 0x0600543D RID: 21565 RVA: 0x0020FD80 File Offset: 0x0020DF80
	static GClass1590()
	{
		OperatingSystem osversion = Environment.OSVersion;
		GClass1590.bool_0 = (osversion.Platform == PlatformID.Win32NT && osversion.Version >= new Version(6, 0));
		if (GClass1590.smethod_0())
		{
			try
			{
				GClass1590.bool_1 = GClass1590.smethod_2(osversion);
			}
			catch
			{
				GClass1590.bool_1 = false;
			}
		}
	}

	// Token: 0x0600543E RID: 21566 RVA: 0x00039F95 File Offset: 0x00038195
	public static bool smethod_0()
	{
		return GClass1590.bool_0;
	}

	// Token: 0x0600543F RID: 21567 RVA: 0x00039F9C File Offset: 0x0003819C
	public static bool smethod_1()
	{
		return GClass1590.bool_1;
	}

	// Token: 0x06005440 RID: 21568 RVA: 0x00039FA3 File Offset: 0x000381A3
	private static bool smethod_2(OperatingSystem operatingSystem_0)
	{
		return operatingSystem_0.Platform != PlatformID.Win32NT || !(operatingSystem_0.Version < new Version(6, 2, 9200)) || Process.GetCurrentProcess().SessionId != 0;
	}

	// Token: 0x04004053 RID: 16467
	private static readonly bool bool_0;

	// Token: 0x04004054 RID: 16468
	private static readonly bool bool_1;
}
