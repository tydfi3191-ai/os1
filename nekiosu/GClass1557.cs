using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32;

// Token: 0x02000BEA RID: 3050
[ComVisible(false)]
public static class GClass1557
{
	// Token: 0x0600535C RID: 21340 RVA: 0x0020F064 File Offset: 0x0020D264
	public static List<GEnum234> smethod_0(bool bool_0)
	{
		if (GClass1557.list_0 == null || !bool_0)
		{
			List<GEnum234> list = new List<GEnum234>();
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\"))
			{
				foreach (string text in registryKey.GetSubKeyNames())
				{
					if (text.StartsWith("v"))
					{
						RegistryKey registryKey2 = registryKey.OpenSubKey(text);
						string text2 = (string)registryKey2.GetValue("Version", string.Empty);
						string a = registryKey2.GetValue("SP", string.Empty).ToString();
						string a2 = registryKey2.GetValue("Install", string.Empty).ToString();
						if (a2 != string.Empty)
						{
							if (a != string.Empty && a2 == "1")
							{
								if (text.StartsWith("v3.0"))
								{
									list.Add(GEnum234.dotnet30);
								}
								else if (text.StartsWith("v3.5"))
								{
									list.Add(GEnum234.dotnet35);
								}
							}
						}
						else
						{
							foreach (string name in registryKey2.GetSubKeyNames())
							{
								RegistryKey registryKey3 = registryKey2.OpenSubKey(name);
								text2 = (string)registryKey3.GetValue("Version", string.Empty);
								a2 = registryKey3.GetValue("Install", string.Empty).ToString();
								if (a2 == "1")
								{
									if (!text2.StartsWith("4.5") && !text2.StartsWith("4.6"))
									{
										if (text2.StartsWith("4"))
										{
											list.Add(GEnum234.dotnet4);
										}
									}
									else
									{
										list.Add(GEnum234.dotnet45);
									}
								}
							}
						}
					}
				}
			}
			GClass1557.list_0 = list;
		}
		return GClass1557.list_0;
	}

	// Token: 0x0600535D RID: 21341 RVA: 0x00039BA7 File Offset: 0x00037DA7
	public static bool smethod_1(GEnum234 genum234_0, bool bool_0)
	{
		return GClass1557.smethod_0(bool_0).Contains(genum234_0);
	}

	// Token: 0x04003F56 RID: 16214
	private static List<GEnum234> list_0;
}
