using System;

// Token: 0x02000656 RID: 1622
[AttributeUsage(AttributeTargets.Assembly, Inherited = false, AllowMultiple = false)]
[Serializable]
public sealed class GAttribute22 : Attribute
{
	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06003171 RID: 12657 RVA: 0x000253F8 File Offset: 0x000235F8
	// (set) Token: 0x06003172 RID: 12658 RVA: 0x00025400 File Offset: 0x00023600
	public string RulesetName { get; private set; }

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06003173 RID: 12659 RVA: 0x00025409 File Offset: 0x00023609
	// (set) Token: 0x06003174 RID: 12660 RVA: 0x00025411 File Offset: 0x00023611
	public string EntryType { get; private set; }

	// Token: 0x06003175 RID: 12661 RVA: 0x0002541A File Offset: 0x0002361A
	public GAttribute22(string string_0, string string_1)
	{
		this.method_0(string_0);
		this.method_1(string_1);
	}

	// Token: 0x06003176 RID: 12662 RVA: 0x00025430 File Offset: 0x00023630
	private void method_0(string string_0)
	{
		this.RulesetName = string_0;
	}

	// Token: 0x06003177 RID: 12663 RVA: 0x00025439 File Offset: 0x00023639
	private void method_1(string string_0)
	{
		this.EntryType = string_0;
	}
}
