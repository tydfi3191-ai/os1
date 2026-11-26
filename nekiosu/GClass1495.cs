using System;
using System.Threading;

// Token: 0x02000B53 RID: 2899
public sealed class GClass1495<TItem> : GClass1494<TItem>, IDisposable where TItem : IComparable
{
	// Token: 0x06004FDE RID: 20446 RVA: 0x001FF618 File Offset: 0x001FD818
	public GClass1495(GClass1495<TItem>.GDelegate122<TItem> gdelegate122_1, int int_2 = 1000, bool bool_2 = false)
	{
		this.int_0 = int_2;
		this.gdelegate122_0 = gdelegate122_1;
		this.method_4();
		if (bool_2)
		{
			this.gclass1552_0 = GClass1187.gclass623_0.method_1(new GDelegate130(this.method_4), int_2, true);
		}
	}

	// Token: 0x06004FDF RID: 20447 RVA: 0x00037978 File Offset: 0x00035B78
	internal bool method_3()
	{
		return this.gclass1552_0 != null;
	}

	// Token: 0x06004FE0 RID: 20448 RVA: 0x00037983 File Offset: 0x00035B83
	internal void method_4()
	{
		base.SetValue(this.gdelegate122_0());
		this.int_1 = GClass1187.int_2;
	}

	// Token: 0x06004FE1 RID: 20449 RVA: 0x000379A1 File Offset: 0x00035BA1
	private bool method_5()
	{
		return this.int_1 < 0 || GClass1187.int_2 > this.int_1 + this.int_0;
	}

	// Token: 0x06004FE2 RID: 20450 RVA: 0x001FF670 File Offset: 0x001FD870
	public override TItem GetValue()
	{
		if (this.method_5())
		{
			if (!this.method_3())
			{
				GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_4), false);
			}
			if (!this.bool_0)
			{
				while (this.method_5() && !this.bool_1)
				{
					Thread.Sleep(1);
				}
			}
		}
		return base.GetValue();
	}

	// Token: 0x06004FE3 RID: 20451 RVA: 0x000379C2 File Offset: 0x00035BC2
	public override void SetValue(TItem gparam_2)
	{
		throw new Exception("Can't directly set a cached property!");
	}

	// Token: 0x06004FE4 RID: 20452 RVA: 0x000379CE File Offset: 0x00035BCE
	protected void method_6(bool bool_2)
	{
		if (!this.bool_1)
		{
			GClass1552 gclass = this.gclass1552_0;
			if (gclass != null)
			{
				gclass.Cancel();
			}
			this.bool_1 = true;
		}
	}

	// Token: 0x06004FE5 RID: 20453 RVA: 0x001FF6CC File Offset: 0x001FD8CC
	~GClass1495()
	{
		this.method_6(false);
	}

	// Token: 0x06004FE6 RID: 20454 RVA: 0x000379F0 File Offset: 0x00035BF0
	private void method_7()
	{
		this.method_6(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004FE7 RID: 20455 RVA: 0x000379FF File Offset: 0x00035BFF
	void IDisposable.Dispose()
	{
		this.method_7();
	}

	// Token: 0x04003C97 RID: 15511
	internal readonly int int_0;

	// Token: 0x04003C98 RID: 15512
	internal bool bool_0 = true;

	// Token: 0x04003C99 RID: 15513
	private GClass1495<TItem>.GDelegate122<TItem> gdelegate122_0;

	// Token: 0x04003C9A RID: 15514
	private int int_1 = -1;

	// Token: 0x04003C9B RID: 15515
	private GClass1552 gclass1552_0;

	// Token: 0x04003C9C RID: 15516
	private bool bool_1;

	// Token: 0x02000B54 RID: 2900
	// (Invoke) Token: 0x06004FE9 RID: 20457
	public delegate TItem GDelegate122<TItem>();
}
