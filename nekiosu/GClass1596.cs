using System;
using System.Threading;
using System.Windows.Forms;

// Token: 0x02000A5F RID: 2655
public abstract class GClass1596 : GClass1593
{
	// Token: 0x0600495B RID: 18779 RVA: 0x001DD7C8 File Offset: 0x001DB9C8
	internal override bool Initialize()
	{
		if (GClass1596.intptr_0 == IntPtr.Zero)
		{
			GClass1596.intptr_0 = GClass1187.smethod_0().Handle;
		}
		Mutex obj = GClass1596.mutex_0;
		lock (obj)
		{
			if (GClass1596.int_0 == 0)
			{
				GClass1596.gclass1570_0 = new GClass1568.GClass1569.GClass1570(GClass1596.intptr_0);
				GClass1596.gclass1570_0.method_0(new GDelegate132(this.method_0));
				GClass1596.gstruct83_0 = GClass1568.GClass1569.smethod_0();
			}
			GClass1596.int_0++;
		}
		return true;
	}

	// Token: 0x0600495C RID: 18780 RVA: 0x001DD864 File Offset: 0x001DBA64
	internal override void Dispose()
	{
		Mutex obj = GClass1596.mutex_0;
		lock (obj)
		{
			GClass1596.int_0--;
			if (GClass1596.int_0 == 0)
			{
				GClass1596.gclass1570_0.method_1();
				GClass1596.intptr_0 = IntPtr.Zero;
			}
		}
	}

	// Token: 0x0600495D RID: 18781 RVA: 0x000337B4 File Offset: 0x000319B4
	internal override void OnWindowSizeChanged()
	{
		GClass1596.gstruct83_0 = GClass1568.GClass1569.smethod_0();
		base.OnWindowSizeChanged();
	}

	// Token: 0x0600495E RID: 18782 RVA: 0x001DD8C4 File Offset: 0x001DBAC4
	private void method_0(ref Message message_0)
	{
		int msg = message_0.Msg;
		if (msg != 255)
		{
			switch (msg)
			{
			case 581:
			case 582:
			case 583:
			case 585:
			case 586:
			case 588:
			case 590:
			case 591:
			{
				int num = message_0.WParam.ToInt32() & 65535;
				GStruct174 gstruct;
				if (!GClass1486.gclass1491_109.method_0() && GClass1568.GetPointerInfo(num, out gstruct) && gstruct.genum255_0 == (GEnum255)2U)
				{
					if (GClass1596.gdelegate135_0 != null)
					{
						GClass1596.gdelegate135_0(gstruct);
					}
					if (GClass1187.gclass1187_0.method_1() && !GClass1340.bool_5)
					{
						message_0.Result = new IntPtr(-1);
					}
				}
				break;
			}
			case 584:
			case 587:
			case 589:
				break;
			default:
				return;
			}
		}
		else
		{
			int num2 = 40;
			GStruct177 gstruct2;
			GClass1568.GetRawInputData(message_0.LParam, (GEnum237)268435459, out gstruct2, ref num2, sizeof(GStruct176));
			switch (gstruct2.gstruct176_0.genum257_0)
			{
			case (GEnum257)0:
				if (GClass1596.gdelegate136_1 != null)
				{
					GClass1596.gdelegate136_1(gstruct2);
					return;
				}
				break;
			case (GEnum257)1:
				if (GClass1596.gdelegate136_0 != null)
				{
					GClass1596.gdelegate136_0(gstruct2);
					return;
				}
				break;
			case (GEnum257)2:
				if (GClass1596.gdelegate136_2 != null)
				{
					GClass1596.gdelegate136_2(gstruct2);
					return;
				}
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x0600495F RID: 18783 RVA: 0x001DDA10 File Offset: 0x001DBC10
	protected static void smethod_0(GDelegate135 gdelegate135_1)
	{
		GDelegate135 gdelegate = GClass1596.gdelegate135_0;
		GDelegate135 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate135 value = (GDelegate135)Delegate.Combine(gdelegate2, gdelegate135_1);
			gdelegate = Interlocked.CompareExchange<GDelegate135>(ref GClass1596.gdelegate135_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004960 RID: 18784 RVA: 0x001DDA44 File Offset: 0x001DBC44
	protected static void smethod_1(GDelegate135 gdelegate135_1)
	{
		GDelegate135 gdelegate = GClass1596.gdelegate135_0;
		GDelegate135 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate135 value = (GDelegate135)Delegate.Remove(gdelegate2, gdelegate135_1);
			gdelegate = Interlocked.CompareExchange<GDelegate135>(ref GClass1596.gdelegate135_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004961 RID: 18785 RVA: 0x001DDA78 File Offset: 0x001DBC78
	protected static void smethod_2(GDelegate136 gdelegate136_3)
	{
		GDelegate136 gdelegate = GClass1596.gdelegate136_1;
		GDelegate136 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate136 value = (GDelegate136)Delegate.Combine(gdelegate2, gdelegate136_3);
			gdelegate = Interlocked.CompareExchange<GDelegate136>(ref GClass1596.gdelegate136_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004962 RID: 18786 RVA: 0x001DDAAC File Offset: 0x001DBCAC
	protected static void smethod_3(GDelegate136 gdelegate136_3)
	{
		GDelegate136 gdelegate = GClass1596.gdelegate136_1;
		GDelegate136 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate136 value = (GDelegate136)Delegate.Remove(gdelegate2, gdelegate136_3);
			gdelegate = Interlocked.CompareExchange<GDelegate136>(ref GClass1596.gdelegate136_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x040036B6 RID: 14006
	protected static GStruct83 gstruct83_0;

	// Token: 0x040036B7 RID: 14007
	private static Mutex mutex_0 = new Mutex();

	// Token: 0x040036B8 RID: 14008
	private static GClass1568.GClass1569.GClass1570 gclass1570_0;

	// Token: 0x040036B9 RID: 14009
	protected static IntPtr intptr_0 = IntPtr.Zero;

	// Token: 0x040036BA RID: 14010
	private static int int_0 = 0;

	// Token: 0x040036BB RID: 14011
	private static GDelegate135 gdelegate135_0;

	// Token: 0x040036BC RID: 14012
	private static GDelegate136 gdelegate136_0;

	// Token: 0x040036BD RID: 14013
	private static GDelegate136 gdelegate136_1;

	// Token: 0x040036BE RID: 14014
	private static GDelegate136 gdelegate136_2;
}
