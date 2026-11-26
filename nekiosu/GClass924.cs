using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000655 RID: 1621
public sealed class GClass924 : IDisposable
{
	// Token: 0x0600316B RID: 12651 RVA: 0x000253CC File Offset: 0x000235CC
	public GClass924()
	{
		this.method_0();
	}

	// Token: 0x0600316C RID: 12652 RVA: 0x00140C28 File Offset: 0x0013EE28
	internal void method_0()
	{
		this.method_1();
		if (!Directory.Exists("Plugins/AiMod"))
		{
			return;
		}
		AppDomain appDomain = AppDomain.CreateDomain("AiModPluginInterface", AppDomain.CurrentDomain.Evidence, new AppDomainSetup
		{
			ApplicationBase = AppDomain.CurrentDomain.SetupInformation.ApplicationBase,
			PrivateBinPath = "Plugins/AiMod",
			DisallowCodeDownload = true,
			ApplicationName = "AiModPluginInterface"
		});
		if (Directory.Exists("Plugins/AiMod"))
		{
			foreach (string string_ in Directory.GetFiles("Plugins/AiMod", "*.dll"))
			{
				GAttribute22[] array = (appDomain.CreateInstanceAndUnwrap("osu!framework", typeof(GClass925).FullName) as GClass925).LoadAssemblyAttributes(string_);
				if (array.Length != 0)
				{
					this.list_0.Add(this.method_3(array[0]));
				}
			}
		}
		AppDomain.Unload(appDomain);
	}

	// Token: 0x0600316D RID: 12653 RVA: 0x00140D0C File Offset: 0x0013EF0C
	internal void method_1()
	{
		if (this.dictionary_0 == null)
		{
			return;
		}
		foreach (AppDomain domain in this.dictionary_0.Values)
		{
			AppDomain.Unload(domain);
		}
		this.dictionary_0.Clear();
	}

	// Token: 0x0600316E RID: 12654 RVA: 0x00140D78 File Offset: 0x0013EF78
	private AppDomain method_2(GAttribute22 gattribute22_0)
	{
		AppDomainSetup appDomainSetup = new AppDomainSetup
		{
			ApplicationName = gattribute22_0.RulesetName,
			ConfigurationFile = gattribute22_0.RulesetName + ".dll.config",
			ApplicationBase = AppDomain.CurrentDomain.BaseDirectory,
			DisallowCodeDownload = true,
			PrivateBinPath = "Plugins/AiMod"
		};
		return AppDomain.CreateDomain(appDomainSetup.ApplicationName, AppDomain.CurrentDomain.Evidence, appDomainSetup);
	}

	// Token: 0x0600316F RID: 12655 RVA: 0x00140DE8 File Offset: 0x0013EFE8
	private GClass759 method_3(GAttribute22 gattribute22_0)
	{
		AppDomain appDomain;
		if (!this.dictionary_0.TryGetValue(gattribute22_0, out appDomain))
		{
			appDomain = this.method_2(gattribute22_0);
			this.dictionary_0[gattribute22_0] = appDomain;
		}
		return (GClass759)appDomain.CreateInstanceAndUnwrap(gattribute22_0.RulesetName, gattribute22_0.EntryType);
	}

	// Token: 0x06003170 RID: 12656 RVA: 0x000253F0 File Offset: 0x000235F0
	public void Dispose()
	{
		this.method_1();
	}

	// Token: 0x04002467 RID: 9319
	internal List<GClass759> list_0 = new List<GClass759>();

	// Token: 0x04002468 RID: 9320
	private Dictionary<GAttribute22, AppDomain> dictionary_0 = new Dictionary<GAttribute22, AppDomain>();
}
