using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000A5B RID: 2651
public sealed class GClass1595 : GClass1593
{
	// Token: 0x06004941 RID: 18753 RVA: 0x001DD49C File Offset: 0x001DB69C
	internal static void smethod_0(GClass1595.GDelegate113 gdelegate113_2)
	{
		GClass1595.GDelegate113 gdelegate = GClass1595.gdelegate113_0;
		GClass1595.GDelegate113 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1595.GDelegate113 value = (GClass1595.GDelegate113)Delegate.Combine(gdelegate2, gdelegate113_2);
			gdelegate = Interlocked.CompareExchange<GClass1595.GDelegate113>(ref GClass1595.gdelegate113_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004942 RID: 18754 RVA: 0x001DD4D0 File Offset: 0x001DB6D0
	internal static void smethod_1(GClass1595.GDelegate113 gdelegate113_2)
	{
		GClass1595.GDelegate113 gdelegate = GClass1595.gdelegate113_0;
		GClass1595.GDelegate113 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1595.GDelegate113 value = (GClass1595.GDelegate113)Delegate.Remove(gdelegate2, gdelegate113_2);
			gdelegate = Interlocked.CompareExchange<GClass1595.GDelegate113>(ref GClass1595.gdelegate113_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004943 RID: 18755 RVA: 0x001DD504 File Offset: 0x001DB704
	internal static void smethod_2(GClass1595.GDelegate113 gdelegate113_2)
	{
		GClass1595.GDelegate113 gdelegate = GClass1595.gdelegate113_1;
		GClass1595.GDelegate113 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1595.GDelegate113 value = (GClass1595.GDelegate113)Delegate.Combine(gdelegate2, gdelegate113_2);
			gdelegate = Interlocked.CompareExchange<GClass1595.GDelegate113>(ref GClass1595.gdelegate113_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004944 RID: 18756 RVA: 0x001DD538 File Offset: 0x001DB738
	internal static void smethod_3(GClass1595.GDelegate113 gdelegate113_2)
	{
		GClass1595.GDelegate113 gdelegate = GClass1595.gdelegate113_1;
		GClass1595.GDelegate113 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1595.GDelegate113 value = (GClass1595.GDelegate113)Delegate.Remove(gdelegate2, gdelegate113_2);
			gdelegate = Interlocked.CompareExchange<GClass1595.GDelegate113>(ref GClass1595.gdelegate113_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004945 RID: 18757 RVA: 0x001DD56C File Offset: 0x001DB76C
	internal static void smethod_4(GClass1595.GDelegate114 gdelegate114_1)
	{
		GClass1595.GDelegate114 gdelegate = GClass1595.gdelegate114_0;
		GClass1595.GDelegate114 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1595.GDelegate114 value = (GClass1595.GDelegate114)Delegate.Combine(gdelegate2, gdelegate114_1);
			gdelegate = Interlocked.CompareExchange<GClass1595.GDelegate114>(ref GClass1595.gdelegate114_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004946 RID: 18758 RVA: 0x001DD5A0 File Offset: 0x001DB7A0
	internal static void smethod_5(GClass1595.GDelegate114 gdelegate114_1)
	{
		GClass1595.GDelegate114 gdelegate = GClass1595.gdelegate114_0;
		GClass1595.GDelegate114 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1595.GDelegate114 value = (GClass1595.GDelegate114)Delegate.Remove(gdelegate2, gdelegate114_1);
			gdelegate = Interlocked.CompareExchange<GClass1595.GDelegate114>(ref GClass1595.gdelegate114_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004947 RID: 18759 RVA: 0x001DD5D4 File Offset: 0x001DB7D4
	internal static bool smethod_6(GEnum104 genum104_0)
	{
		if (GClass1595.smethod_8(genum104_0, true))
		{
			return true;
		}
		if (GClass1595.gdelegate113_0 != null)
		{
			Delegate[] array = GClass1595.gdelegate113_0.GetInvocationList();
			if (GClass1595.bool_0 && GClass1595.bool_2)
			{
				List<Delegate> list = new List<Delegate>(array);
				list.Reverse();
				array = list.ToArray();
			}
			if (array.Length == 0)
			{
				return false;
			}
			for (int i = array.Length - 1; i >= 0; i--)
			{
				GClass1595.GDelegate113 gdelegate = array[i] as GClass1595.GDelegate113;
				if (gdelegate != null && (bool)gdelegate.DynamicInvoke(new object[]
				{
					null,
					genum104_0
				}))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06004948 RID: 18760 RVA: 0x001DD664 File Offset: 0x001DB864
	internal static void smethod_7(GEnum104 genum104_0)
	{
		if (GClass1595.gdelegate113_1 == null)
		{
			return;
		}
		Delegate[] array = GClass1595.gdelegate113_1.GetInvocationList();
		if (GClass1595.bool_0 && GClass1595.bool_2)
		{
			List<Delegate> list = new List<Delegate>(array);
			list.Reverse();
			array = list.ToArray();
		}
		if (array.Length != 0)
		{
			for (int i = array.Length - 1; i >= 0; i--)
			{
				GClass1595.GDelegate113 gdelegate = array[i] as GClass1595.GDelegate113;
				if (gdelegate != null && (bool)gdelegate.DynamicInvoke(new object[]
				{
					null,
					genum104_0
				}))
				{
					break;
				}
			}
		}
	}

	// Token: 0x06004949 RID: 18761 RVA: 0x001DD6E0 File Offset: 0x001DB8E0
	internal static bool smethod_8(GEnum104 genum104_0, bool bool_3)
	{
		if (GClass1595.gdelegate114_0 != null)
		{
			Delegate[] array = GClass1595.gdelegate114_0.GetInvocationList();
			if (GClass1595.bool_0 && GClass1595.bool_2)
			{
				List<Delegate> list = new List<Delegate>(array);
				list.Reverse();
				array = list.ToArray();
			}
			if (array.Length == 0)
			{
				return false;
			}
			for (int i = array.Length - 1; i >= 0; i--)
			{
				GClass1595.GDelegate114 gdelegate = array[i] as GClass1595.GDelegate114;
				if (gdelegate != null && (bool)gdelegate.DynamicInvoke(new object[]
				{
					null,
					genum104_0,
					bool_3
				}))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600494A RID: 18762 RVA: 0x0003379A File Offset: 0x0003199A
	internal static bool smethod_9(GEnum104 genum104_0)
	{
		return genum104_0 != GEnum104.None && GClass1328.list_1.Contains(genum104_0);
	}

	// Token: 0x0600494B RID: 18763 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool Initialize()
	{
		return true;
	}

	// Token: 0x0600494C RID: 18764 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Dispose()
	{
	}

	// Token: 0x0600494D RID: 18765 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Update(bool bool_3)
	{
	}

	// Token: 0x0600494E RID: 18766 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsActive()
	{
		return false;
	}

	// Token: 0x0600494F RID: 18767 RVA: 0x0000A863 File Offset: 0x00008A63
	internal override int GetPriority()
	{
		return 2;
	}

	// Token: 0x040036B0 RID: 14000
	public static bool bool_0;

	// Token: 0x040036B1 RID: 14001
	public static bool bool_1;

	// Token: 0x040036B2 RID: 14002
	public static bool bool_2;

	// Token: 0x040036B3 RID: 14003
	private static GClass1595.GDelegate113 gdelegate113_0;

	// Token: 0x040036B4 RID: 14004
	private static GClass1595.GDelegate113 gdelegate113_1;

	// Token: 0x040036B5 RID: 14005
	private static GClass1595.GDelegate114 gdelegate114_0;

	// Token: 0x02000A5C RID: 2652
	// (Invoke) Token: 0x06004952 RID: 18770
	public delegate bool GDelegate113(object object_0, GEnum104 genum104_0);

	// Token: 0x02000A5D RID: 2653
	// (Invoke) Token: 0x06004956 RID: 18774
	public delegate bool GDelegate114(object object_0, GEnum104 genum104_0, bool bool_0);
}
