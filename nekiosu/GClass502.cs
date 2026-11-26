using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020003B9 RID: 953
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(1)]
public class GClass502 : GClass501
{
	// Token: 0x06001D85 RID: 7557 RVA: 0x00018C4B File Offset: 0x00016E4B
	public GClass502(GClass502 gclass502_0) : base(gclass502_0, null)
	{
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x00018C55 File Offset: 0x00016E55
	internal GClass502(GClass502 gclass502_0, [GAttribute17(2)] GClass150 gclass150_0) : base(gclass502_0, gclass150_0)
	{
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x00018C5F File Offset: 0x00016E5F
	[GAttribute18(2)]
	public GClass502(object object_0) : base(object_0, GEnum49.Raw)
	{
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x0009A310 File Offset: 0x00098510
	public static GClass502 Create(GClass86 gclass86_0)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		GClass502 result;
		try
		{
			GClass94 gclass = new GClass94(stringWriter);
			try
			{
				gclass.WriteToken(gclass86_0);
				result = new GClass502(stringWriter.ToString());
			}
			finally
			{
				((IDisposable)gclass).Dispose();
			}
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
		return result;
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x00018C6A File Offset: 0x00016E6A
	internal override GClass495 Method14299([GAttribute17(2)] GClass150 gclass150_0)
	{
		return new GClass502(this, gclass150_0);
	}
}
