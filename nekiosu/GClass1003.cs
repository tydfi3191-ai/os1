using System;
using System.Collections.Generic;

// Token: 0x02000765 RID: 1893
public sealed class GClass1003
{
	// Token: 0x17000297 RID: 663
	internal GClass1001 this[int int_2]
	{
		get
		{
			if (int_2 >= 0 && int_2 < this.list_0.Count)
			{
				return this.list_0[int_2];
			}
			return null;
		}
	}

	// Token: 0x0600379A RID: 14234 RVA: 0x00028C07 File Offset: 0x00026E07
	internal GClass1003(int int_2, GEnum155 genum155_1)
	{
		this.int_0 = int_2;
		this.genum155_0 = genum155_1;
	}

	// Token: 0x0600379B RID: 14235 RVA: 0x00028C2F File Offset: 0x00026E2F
	internal int method_0()
	{
		return this.int_1;
	}

	// Token: 0x0600379C RID: 14236 RVA: 0x00028C37 File Offset: 0x00026E37
	internal void method_1(int int_2)
	{
		this.int_1 = ((int_2 < this.list_0.Count) ? Math.Max(int_2, -1) : -1);
	}

	// Token: 0x0600379D RID: 14237 RVA: 0x00028C57 File Offset: 0x00026E57
	internal GClass1001 method_2()
	{
		return this[this.method_0()];
	}

	// Token: 0x0600379E RID: 14238 RVA: 0x00172394 File Offset: 0x00170594
	internal void method_3(string string_0)
	{
		foreach (string string_ in string_0.Split(new char[]
		{
			';'
		}))
		{
			this.list_0.Add(new GClass1001(this.int_0, this.genum155_0, string_));
		}
	}

	// Token: 0x0600379F RID: 14239 RVA: 0x00028C65 File Offset: 0x00026E65
	internal GClass1001 method_4()
	{
		return new GClass1001(this.int_0, this.genum155_0, string.Empty);
	}

	// Token: 0x060037A0 RID: 14240 RVA: 0x00028C7D File Offset: 0x00026E7D
	internal void method_5(int int_2, GClass1001 gclass1001_0)
	{
		this.list_0.Insert(int_2, gclass1001_0 ?? this.method_4());
	}

	// Token: 0x060037A1 RID: 14241 RVA: 0x001723E4 File Offset: 0x001705E4
	public override string ToString()
	{
		string text = string.Empty;
		foreach (GClass1001 gclass in this.list_0)
		{
			text = text + gclass.ToString() + ";";
		}
		return text.TrimEnd(new char[]
		{
			';'
		});
	}

	// Token: 0x04002933 RID: 10547
	internal int int_0;

	// Token: 0x04002934 RID: 10548
	internal GEnum155 genum155_0;

	// Token: 0x04002935 RID: 10549
	private List<GClass1001> list_0 = new List<GClass1001>();

	// Token: 0x04002936 RID: 10550
	private int int_1 = -1;
}
