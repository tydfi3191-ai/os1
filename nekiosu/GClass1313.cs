using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Threading;

// Token: 0x02000A30 RID: 2608
public static class GClass1313
{
	// Token: 0x0600483C RID: 18492 RVA: 0x001D6810 File Offset: 0x001D4A10
	internal static void smethod_0(string string_1)
	{
		bool flag;
		if (!(flag = GClass1313.smethod_1(string_1)) && !GClass527.bool_0 && GClass1313.smethod_3())
		{
			int num = 20;
			while (num-- > 0 && !flag)
			{
				Thread.Sleep(200);
				flag = GClass1313.smethod_1(string_1);
			}
			if (!flag)
			{
				GClass1187.SetMode(GEnum113.Exit, false);
			}
		}
	}

	// Token: 0x0600483D RID: 18493 RVA: 0x001D6860 File Offset: 0x001D4A60
	private static bool smethod_1(string string_1)
	{
		try
		{
			GClass1313.ipcChannel_0 = new IpcChannel(string_1);
			ChannelServices.RegisterChannel(GClass1313.ipcChannel_0, false);
			RemotingConfiguration.RegisterWellKnownServiceType(typeof(InterProcessOsu), "loader", WellKnownObjectMode.Singleton);
			return true;
		}
		catch
		{
			GClass1313.ipcChannel_0 = null;
		}
		return false;
	}

	// Token: 0x0600483E RID: 18494 RVA: 0x001D68B8 File Offset: 0x001D4AB8
	internal static void smethod_2()
	{
		if (GClass1313.ipcChannel_0 != null)
		{
			try
			{
				ChannelServices.UnregisterChannel(GClass1313.ipcChannel_0);
			}
			catch
			{
			}
			GClass1313.ipcChannel_0 = null;
		}
	}

	// Token: 0x0600483F RID: 18495 RVA: 0x001D68F4 File Offset: 0x001D4AF4
	private static bool smethod_3()
	{
		try
		{
			using (GClass1582 gclass = GClass1582.smethod_0())
			{
				if (gclass == null)
				{
					return false;
				}
				InterProcessOsu interProcessOsu = (InterProcessOsu)Activator.GetObject(typeof(InterProcessOsu), "ipc://nekiosu/loader");
				if (interProcessOsu != null)
				{
					interProcessOsu.Quit();
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x06004840 RID: 18496 RVA: 0x001D6968 File Offset: 0x001D4B68
	internal static InterProcessOsu smethod_4()
	{
		InterProcessOsu result;
		try
		{
			using (GClass1582 gclass = GClass1582.smethod_0())
			{
				if (gclass == null)
				{
					result = null;
				}
				else
				{
					result = (InterProcessOsu)Activator.GetObject(typeof(InterProcessOsu), "ipc://nekiosu/loader");
				}
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06004841 RID: 18497 RVA: 0x001D69CC File Offset: 0x001D4BCC
	internal static void smethod_5(string string_1)
	{
		try
		{
			using (GClass1582 gclass = GClass1582.smethod_0())
			{
				if (gclass != null)
				{
					InterProcessOsu interProcessOsu = (InterProcessOsu)Activator.GetObject(typeof(InterProcessOsu), "ipc://nekiosu/loader");
					if (interProcessOsu != null)
					{
						interProcessOsu.HandleArguments(string_1);
					}
				}
			}
		}
		catch
		{
		}
	}

	// Token: 0x04003549 RID: 13641
	internal static IpcChannel ipcChannel_0;

	// Token: 0x0400354A RID: 13642
	private const string string_0 = "ipc://nekiosu/loader";

	// Token: 0x0400354B RID: 13643
	public static int int_0;
}
