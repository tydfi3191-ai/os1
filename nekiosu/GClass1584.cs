using System;
using Microsoft.Win32;

// Token: 0x02000C1C RID: 3100
public static class GClass1584
{
	// Token: 0x06005428 RID: 21544 RVA: 0x0020FC4C File Offset: 0x0020DE4C
	public static void smethod_0()
	{
		if (!GClass1584.bool_0)
		{
			bool? flag = GClass1584.nullable_0;
			if (!(!flag.GetValueOrDefault() & flag != null))
			{
				GClass1584.nullable_0 = new bool?(false);
				if (GClass1584.registryKey_0 == null)
				{
					try
					{
						GClass1584.registryKey_0 = Registry.CurrentUser.OpenSubKey("ControlPanel\\Desktop", true);
						if (GClass1584.registryKey_0 != null)
						{
							GClass1584.bool_2 = (GClass1584.registryKey_0.GetValue("ScreenSaveActive").ToString() == "1");
						}
						else
						{
							GClass1584.bool_0 = true;
						}
					}
					catch
					{
						GClass1584.bool_0 = true;
					}
				}
				if (GClass1584.bool_2 && GClass1584.bool_1)
				{
					if (GClass1584.registryKey_0 != null)
					{
						GClass1584.registryKey_0.SetValue("ScreenSaveActive", "0");
					}
					GClass1584.bool_1 = false;
				}
				return;
			}
		}
	}

	// Token: 0x06005429 RID: 21545 RVA: 0x0020FD24 File Offset: 0x0020DF24
	public static void smethod_1()
	{
		if (!GClass1584.bool_0 && !GClass1584.nullable_0.GetValueOrDefault())
		{
			GClass1584.nullable_0 = new bool?(true);
			if (GClass1584.bool_2 && !GClass1584.bool_1)
			{
				if (GClass1584.registryKey_0 != null)
				{
					GClass1584.registryKey_0.SetValue("ScreenSaveActive", "1");
				}
				GClass1584.bool_1 = true;
			}
			return;
		}
	}

	// Token: 0x0400403E RID: 16446
	private static bool bool_0;

	// Token: 0x0400403F RID: 16447
	private static bool bool_1;

	// Token: 0x04004040 RID: 16448
	private static RegistryKey registryKey_0;

	// Token: 0x04004041 RID: 16449
	private static bool bool_2;

	// Token: 0x04004042 RID: 16450
	private static bool? nullable_0;
}
