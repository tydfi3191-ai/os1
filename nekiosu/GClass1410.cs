using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x02000AD2 RID: 2770
public sealed class GClass1410
{
	// Token: 0x06004D03 RID: 19715 RVA: 0x00035B3E File Offset: 0x00033D3E
	internal GClass1410()
	{
	}

	// Token: 0x06004D04 RID: 19716 RVA: 0x001F0980 File Offset: 0x001EEB80
	internal void method_0(GClass1410.GDelegate117 gdelegate117_1)
	{
		GClass1410.GDelegate117 gdelegate = this.gdelegate117_0;
		GClass1410.GDelegate117 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1410.GDelegate117 value = (GClass1410.GDelegate117)Delegate.Combine(gdelegate2, gdelegate117_1);
			gdelegate = Interlocked.CompareExchange<GClass1410.GDelegate117>(ref this.gdelegate117_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06004D05 RID: 19717 RVA: 0x00035B63 File Offset: 0x00033D63
	public void method_1()
	{
		this.ginterface29_0 = GClass1187.smethod_3(new GDelegate130(this.method_2));
	}

	// Token: 0x06004D06 RID: 19718 RVA: 0x001F09B8 File Offset: 0x001EEBB8
	private void method_2()
	{
		for (;;)
		{
			if (this.bool_0 && !GClass567.bool_7)
			{
				List<GClass1410.GClass1412> list = new List<GClass1410.GClass1412>(GClass1410.list_1);
				using (List<GClass1410.GClass1412>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GClass1410.GClass1412 item = enumerator.Current;
						list.Remove(item);
					}
					goto IL_D1;
				}
				IL_60:
				Process[] processes = Process.GetProcesses();
				for (int i = 0; i < processes.Length; i++)
				{
					GClass1410.GClass1412 gclass;
					if ((gclass = list.Find(new Predicate<GClass1410.GClass1412>(new GClass1410.GClass1411
					{
						process_0 = processes[i]
					}.method_0))) != null)
					{
						GClass1410.GDelegate117 gdelegate = this.gdelegate117_0;
						if (gdelegate != null)
						{
							gdelegate(gclass);
						}
						this.list_0.Add(gclass);
					}
				}
				Thread.Sleep(this.int_0);
				continue;
				IL_D1:
				if (list.Count == 0)
				{
					break;
				}
				goto IL_60;
			}
			else
			{
				Thread.Sleep(1000);
			}
		}
	}

	// Token: 0x04003967 RID: 14695
	internal bool bool_0 = true;

	// Token: 0x04003968 RID: 14696
	internal int int_0 = 300000;

	// Token: 0x04003969 RID: 14697
	private List<GClass1410.GClass1412> list_0 = new List<GClass1410.GClass1412>();

	// Token: 0x0400396A RID: 14698
	private GClass1410.GDelegate117 gdelegate117_0;

	// Token: 0x0400396B RID: 14699
	private static List<GClass1410.GClass1412> list_1 = new List<GClass1410.GClass1412>
	{
		new GClass1410.GClass1412
		{
			string_0 = "f.lux",
			string_1 = "flux"
		}
	};

	// Token: 0x0400396C RID: 14700
	private GInterface29 ginterface29_0;

	// Token: 0x02000AD3 RID: 2771
	public sealed class GClass1411
	{
		// Token: 0x06004D08 RID: 19720 RVA: 0x00035BA9 File Offset: 0x00033DA9
		internal bool method_0(GClass1410.GClass1412 gclass1412_0)
		{
			return gclass1412_0.string_1 == this.process_0.ProcessName;
		}

		// Token: 0x0400396D RID: 14701
		public Process process_0;
	}

	// Token: 0x02000AD4 RID: 2772
	public sealed class GClass1412
	{
		// Token: 0x0400396E RID: 14702
		public string string_0;

		// Token: 0x0400396F RID: 14703
		public string string_1;
	}

	// Token: 0x02000AD5 RID: 2773
	// (Invoke) Token: 0x06004D0C RID: 19724
	public delegate void GDelegate117(GClass1410.GClass1412 gclass1412_0);
}
