using System;
using System.Collections.Generic;

// Token: 0x02000858 RID: 2136
public sealed class GClass1154
{
	// Token: 0x06003DF6 RID: 15862 RVA: 0x0002C759 File Offset: 0x0002A959
	public GClass1154(GClass1154 gclass1154_1)
	{
		this.gclass1154_0 = gclass1154_1;
	}

	// Token: 0x06003DF7 RID: 15863 RVA: 0x0002C77B File Offset: 0x0002A97B
	public GClass1146 method_0()
	{
		return this.list_0[0].method_0();
	}

	// Token: 0x06003DF8 RID: 15864 RVA: 0x0002C78E File Offset: 0x0002A98E
	public int method_1()
	{
		return this.int_0;
	}

	// Token: 0x06003DF9 RID: 15865 RVA: 0x0002C796 File Offset: 0x0002A996
	private void method_2(int int_1)
	{
		this.int_0 = int_1;
	}

	// Token: 0x06003DFA RID: 15866 RVA: 0x001972B4 File Offset: 0x001954B4
	private bool method_3(GClass1154 gclass1154_1)
	{
		if (this.list_0.Count != gclass1154_1.list_0.Count)
		{
			return false;
		}
		for (int i = 0; i < Math.Min(this.list_0.Count, 2); i++)
		{
			if (!this.list_0[i].method_2(gclass1154_1.list_0[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003DFB RID: 15867 RVA: 0x0019731C File Offset: 0x0019551C
	public void method_4()
	{
		if (this.gclass1154_0 == null)
		{
			this.method_2(17);
			return;
		}
		GClass1154 gclass = this.gclass1154_0;
		for (int i = 1; i < 16; i++)
		{
			if (this.method_3(gclass))
			{
				this.method_2(Math.Min(i, 16));
				return;
			}
			gclass = gclass.gclass1154_0;
			if (gclass == null)
			{
				IL_49:
				this.method_2(17);
				return;
			}
		}
		goto IL_49;
	}

	// Token: 0x04002D6E RID: 11630
	public readonly List<GClass1151> list_0 = new List<GClass1151>();

	// Token: 0x04002D6F RID: 11631
	public readonly GClass1154 gclass1154_0;

	// Token: 0x04002D70 RID: 11632
	private int int_0 = 17;
}
