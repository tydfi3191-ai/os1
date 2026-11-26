using System;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;

// Token: 0x02000C0E RID: 3086
public sealed class GClass1582 : IpcClientChannel, IDisposable
{
	// Token: 0x060053EE RID: 21486 RVA: 0x0020FBAC File Offset: 0x0020DDAC
	public GClass1582()
	{
		try
		{
			ChannelServices.RegisterChannel(this, false);
		}
		catch
		{
		}
	}

	// Token: 0x060053EF RID: 21487 RVA: 0x0020FBDC File Offset: 0x0020DDDC
	public static GClass1582 smethod_0()
	{
		GClass1582 gclass = null;
		try
		{
			gclass = new GClass1582();
		}
		catch
		{
			if (gclass != null)
			{
				gclass.Dispose();
				gclass = null;
			}
		}
		return gclass;
	}

	// Token: 0x060053F0 RID: 21488 RVA: 0x0020FC14 File Offset: 0x0020DE14
	public void Dispose()
	{
		if (this.bool_0)
		{
			return;
		}
		this.bool_0 = true;
		try
		{
			ChannelServices.UnregisterChannel(this);
		}
		catch
		{
		}
	}

	// Token: 0x04003FA8 RID: 16296
	private bool bool_0;
}
