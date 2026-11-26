using System;
using System.Collections.Generic;

// Token: 0x020005FB RID: 1531
public abstract class GClass838 : GClass833
{
	// Token: 0x06002F00 RID: 12032 RVA: 0x0002373D File Offset: 0x0002193D
	internal GClass838(GClass896 gclass896_0, GEnum140 genum140_1) : base(gclass896_0, genum140_1)
	{
	}

	// Token: 0x06002F01 RID: 12033 RVA: 0x00125A1C File Offset: 0x00123C1C
	internal void method_14(GClass838.GDelegate81 gdelegate81_0)
	{
		for (int i = base.method_7(); i < this.list_2.Count; i++)
		{
			GClass1056 gclass1056_ = (GClass1056)this.list_2[i];
			gdelegate81_0(gclass1056_);
		}
	}

	// Token: 0x06002F02 RID: 12034 RVA: 0x00125A60 File Offset: 0x00123C60
	protected void method_15(bool bool_1)
	{
		this.list_6 = null;
		bool flag = false;
		if (bool_1)
		{
			this.list_6 = new List<int>();
			using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					GClass1058 gclass = ((GClass1056)obj) as GClass1058;
					if (gclass != null)
					{
						if (this.method_16(gclass))
						{
							flag = true;
						}
						this.list_6.Add(-1);
					}
				}
				goto IL_AB;
			}
		}
		if (this.list_2.Count > 1)
		{
			return;
		}
		try
		{
			GClass1058 gclass2 = this.list_2[0] as GClass1058;
			if (gclass2 != null)
			{
				this.list_6 = new List<int>();
				if (this.method_16(gclass2))
				{
					flag = true;
				}
			}
		}
		catch (IndexOutOfRangeException)
		{
		}
		IL_AB:
		if (!flag)
		{
			this.list_6 = null;
		}
	}

	// Token: 0x06002F03 RID: 12035 RVA: 0x00125B40 File Offset: 0x00123D40
	protected bool method_16(GClass1058 gclass1058_0)
	{
		bool result = false;
		int num = 0;
		using (List<GClass1076>.Enumerator enumerator = gclass1058_0.method_8().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.method_2())
				{
					result = true;
					this.list_6.Add(num);
				}
				num++;
			}
		}
		return result;
	}

	// Token: 0x06002F04 RID: 12036 RVA: 0x00023A6D File Offset: 0x00021C6D
	protected void method_17(GDelegate130 gdelegate130_0)
	{
		this.gclass902_0.gclass572_0.gclass808_0.method_14(this.list_2);
		gdelegate130_0();
	}

	// Token: 0x04002228 RID: 8744
	protected List<int> list_6;

	// Token: 0x020005FC RID: 1532
	// (Invoke) Token: 0x06002F06 RID: 12038
	public delegate void GDelegate81(GClass1056 gclass1056_0);
}
