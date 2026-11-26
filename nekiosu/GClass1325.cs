using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000A43 RID: 2627
[ComVisible(false)]
public static class GClass1325
{
	// Token: 0x060048CB RID: 18635 RVA: 0x00033332 File Offset: 0x00031532
	public static GClass1322 smethod_0(string string_0)
	{
		return GClass1325.smethod_1(string_0, false, false);
	}

	// Token: 0x060048CC RID: 18636 RVA: 0x001D9338 File Offset: 0x001D7538
	public static GClass1322 smethod_1(string string_0, bool bool_0, bool bool_1)
	{
		object obj = GClass1325.object_0;
		GClass1322 result;
		lock (obj)
		{
			GClass1325.GClass1326 gclass = new GClass1325.GClass1326();
			gclass.string_0 = Path.GetFullPath(string_0);
			GClass1322 gclass2 = GClass1325.list_0.Find(new Predicate<GClass1322>(gclass.method_0));
			if (gclass2 != null && gclass2.bool_0)
			{
				GClass1325.smethod_2(gclass2);
				gclass2 = null;
			}
			if (gclass2 == null)
			{
				try
				{
					gclass2 = new GClass1322(gclass.string_0, null, bool_0, bool_1);
				}
				catch (Exception)
				{
					return null;
				}
				GClass1325.list_0.Add(gclass2);
			}
			result = gclass2;
		}
		return result;
	}

	// Token: 0x060048CD RID: 18637 RVA: 0x001D93E4 File Offset: 0x001D75E4
	public static void smethod_2(GClass1322 gclass1322_0)
	{
		if (gclass1322_0 == null)
		{
			return;
		}
		object obj = GClass1325.object_0;
		lock (obj)
		{
			gclass1322_0.Close();
			GClass1325.list_0.Remove(gclass1322_0);
		}
	}

	// Token: 0x040035B7 RID: 13751
	private static List<GClass1322> list_0 = new List<GClass1322>();

	// Token: 0x040035B8 RID: 13752
	private static List<AutoResetEvent> list_1 = new List<AutoResetEvent>();

	// Token: 0x040035B9 RID: 13753
	private static object object_0 = new object();

	// Token: 0x02000A44 RID: 2628
	public sealed class GClass1326
	{
		// Token: 0x060048CF RID: 18639 RVA: 0x0003335C File Offset: 0x0003155C
		internal bool method_0(GClass1322 gclass1322_0)
		{
			return gclass1322_0.method_15().Equals(this.string_0);
		}

		// Token: 0x040035BA RID: 13754
		public string string_0;
	}
}
