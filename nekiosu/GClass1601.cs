using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.StylusInput;

// Token: 0x02000A69 RID: 2665
public sealed class GClass1601 : GClass1593
{
	// Token: 0x060049E5 RID: 18917 RVA: 0x00033BCA File Offset: 0x00031DCA
	internal void method_0(bool bool_2)
	{
		if (this.bool_0 && this.realTimeStylus_0.Enabled != bool_2)
		{
			this.realTimeStylus_0.Enabled = bool_2;
		}
	}

	// Token: 0x060049E6 RID: 18918
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int int_0);

	// Token: 0x060049E7 RID: 18919 RVA: 0x001DF1FC File Offset: 0x001DD3FC
	internal static bool smethod_0()
	{
		try
		{
			return GClass1601.GetSystemMetrics(86) != 0;
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x060049E8 RID: 18920 RVA: 0x001DF22C File Offset: 0x001DD42C
	internal static bool smethod_1()
	{
		try
		{
			return GClass1601.smethod_0() && GClass1601.GetSystemMetrics(8195) == 0;
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x060049E9 RID: 18921 RVA: 0x001DF26C File Offset: 0x001DD46C
	internal override bool Initialize()
	{
		if (GClass1574.smethod_0())
		{
			return false;
		}
		try
		{
			if (!this.bool_0)
			{
				this.realTimeStylus_0 = new RealTimeStylus(GClass1187.gclass1187_0.method_3().GetWindowHandle(), false);
				GClass1342 item = new GClass1342(this);
				this.realTimeStylus_0.AsyncPluginCollection.Add(item);
				this.realTimeStylus_0.Enabled = GClass1486.gclass1491_109.method_0();
				this.bool_0 = true;
				return true;
			}
		}
		catch (Exception)
		{
			GClass1233.smethod_3("Tablet initialisation failed.");
		}
		return false;
	}

	// Token: 0x060049EA RID: 18922 RVA: 0x00033BEE File Offset: 0x00031DEE
	internal override void Dispose()
	{
		this.method_0(false);
		this.realTimeStylus_0.Dispose();
	}

	// Token: 0x060049EB RID: 18923 RVA: 0x001DF300 File Offset: 0x001DD500
	internal override void Update(bool bool_2)
	{
		if (GClass567.bool_7 && GClass1486.gclass1491_88)
		{
			this.bool_1 = false;
			return;
		}
		if (this.bool_1)
		{
			GClass1340.smethod_2(GEnum103.Pressed);
			this.bool_1 = false;
			return;
		}
		if (this.genum103_0 == GEnum103.Pressed)
		{
			GClass1340.smethod_2(this.genum103_0);
		}
	}

	// Token: 0x060049EC RID: 18924 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsActive()
	{
		return false;
	}

	// Token: 0x060049ED RID: 18925 RVA: 0x00009E06 File Offset: 0x00008006
	internal override int GetPriority()
	{
		return 1;
	}

	// Token: 0x04003701 RID: 14081
	internal bool bool_0;

	// Token: 0x04003702 RID: 14082
	internal bool bool_1;

	// Token: 0x04003703 RID: 14083
	internal GEnum103 genum103_0;

	// Token: 0x04003704 RID: 14084
	private RealTimeStylus realTimeStylus_0;
}
