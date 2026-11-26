using System;
using System.Runtime.InteropServices;

// Token: 0x020001F6 RID: 502
[ComVisible(false)]
public sealed class GClass258 : GClass254
{
	// Token: 0x06000FE9 RID: 4073 RVA: 0x00008435 File Offset: 0x00006635
	public GClass258(bool bool_0, bool bool_1)
	{
		base.SetProcessDictionaryKeys(bool_0);
		base.SetOverrideSpecifiedNames(bool_1);
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x00010838 File Offset: 0x0000EA38
	public GClass258(bool bool_0, bool bool_1, bool bool_2) : this(bool_0, bool_1)
	{
		base.SetProcessExtensionDataNames(bool_2);
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x0000845C File Offset: 0x0000665C
	public GClass258()
	{
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00010849 File Offset: 0x0000EA49
	[GAttribute18(1)]
	protected override string Method12215(string string_0)
	{
		return GClass164.Method6834(string_0);
	}
}
