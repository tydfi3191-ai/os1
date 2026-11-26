using System;

// Token: 0x020001B7 RID: 439
public sealed class GClass215 : GClass207
{
	// Token: 0x06000E0E RID: 3598 RVA: 0x0000F50D File Offset: 0x0000D70D
	public GClass215(string string_0, string string_1)
	{
		this.SetRecoveredType21559482_12132(new GClass214(string_0, false));
		this.SetRecoveredType21559483_12134(new GClass214(string_1, false));
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x0000F52F File Offset: 0x0000D72F
	public GClass214 GetRecoveredType21559482_12131()
	{
		return this._recoveredType21559482;
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x0000F537 File Offset: 0x0000D737
	public void SetRecoveredType21559482_12132(GClass214 gclass214_0)
	{
		this._recoveredType21559482 = gclass214_0;
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0000F540 File Offset: 0x0000D740
	public GClass214 GetRecoveredType21559483_12133()
	{
		return this._recoveredType21559483;
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x0000F548 File Offset: 0x0000D748
	public void SetRecoveredType21559483_12134(GClass214 gclass214_0)
	{
		this._recoveredType21559483 = gclass214_0;
	}

	// Token: 0x06000E13 RID: 3603 RVA: 0x0000F551 File Offset: 0x0000D751
	public override GEnum39 GetRegex_12135()
	{
		return GEnum39.Regex;
	}

	// Token: 0x040006DD RID: 1757
	private GClass214 _recoveredType21559482;

	// Token: 0x040006DE RID: 1758
	private GClass214 _recoveredType21559483;
}
