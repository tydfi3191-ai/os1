using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001D2 RID: 466
[ComVisible(false)]
public static class GClass243
{
	// Token: 0x06000EE2 RID: 3810 RVA: 0x00061E10 File Offset: 0x00060010
	public static bool Method2017(this GClass495 gclass495_0, GClass154 gclass154_0)
	{
		GClass243.GClass244 gclass = new GClass243.GClass244();
		gclass.isValid = true;
		gclass495_0.Method2019(gclass154_0, new GDelegate49(gclass.MarkInvalid));
		return gclass.isValid;
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x00061E44 File Offset: 0x00060044
	public static bool Method2017(this GClass495 gclass495_0, GClass154 gclass154_0, out IList<string> ilist_0)
	{
		GClass243.GClass245 gclass = new GClass243.GClass245();
		gclass.errorMessages = new List<string>();
		gclass495_0.Method2019(gclass154_0, new GDelegate49(gclass.AddErrorMessage));
		ilist_0 = gclass.errorMessages;
		return ilist_0.Count == 0;
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x0000FDA2 File Offset: 0x0000DFA2
	public static void Method2019(this GClass495 gclass495_0, GClass154 gclass154_0)
	{
		gclass495_0.Method2019(gclass154_0, null);
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x00061E88 File Offset: 0x00060088
	public static void Method2019(this GClass495 gclass495_0, GClass154 gclass154_0, GDelegate49 gdelegate49_0)
	{
		GClass228.Method12216(gclass495_0, "source");
		GClass228.Method12216(gclass154_0, "schema");
		GClass91 gclass = new GClass91(gclass495_0.CreateReader());
		try
		{
			gclass.SetSchema(gclass154_0);
			if (gdelegate49_0 != null)
			{
				gclass.AddValidationEventHandler(gdelegate49_0);
			}
			while (gclass.Read())
			{
			}
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
	}

	// Token: 0x020001D3 RID: 467
	public sealed class GClass244
	{
		// Token: 0x06000EE6 RID: 3814 RVA: 0x0000FDAC File Offset: 0x0000DFAC
		internal void MarkInvalid(object sender, GEventArgs0 e)
		{
			this.isValid = false;
		}

		// Token: 0x04000740 RID: 1856
		public bool isValid;
	}

	// Token: 0x020001D4 RID: 468
	public sealed class GClass245
	{
		// Token: 0x06000EE8 RID: 3816 RVA: 0x0000FDB5 File Offset: 0x0000DFB5
		internal void AddErrorMessage(object sender, GEventArgs0 e)
		{
			this.errorMessages.Add(e.Method10355());
		}

		// Token: 0x04000741 RID: 1857
		public IList<string> errorMessages;
	}
}
