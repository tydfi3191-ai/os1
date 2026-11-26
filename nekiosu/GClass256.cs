using System;
using System.Runtime.InteropServices;

// Token: 0x020001F1 RID: 497
[ComVisible(false)]
public sealed class GClass256 : GClass254
{
	// Token: 0x06000FC6 RID: 4038 RVA: 0x00008435 File Offset: 0x00006635
	public GClass256(bool bool_0, bool bool_1)
	{
		base.SetProcessDictionaryKeys(bool_0);
		base.SetOverrideSpecifiedNames(bool_1);
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x000106A9 File Offset: 0x0000E8A9
	public GClass256(bool bool_0, bool bool_1, bool bool_2) : this(bool_0, bool_1)
	{
		base.SetProcessExtensionDataNames(bool_2);
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x0000845C File Offset: 0x0000665C
	public GClass256()
	{
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x000106BA File Offset: 0x0000E8BA
	[GAttribute18(1)]
	protected override string Method12215(string string_0)
	{
		return GClass164.Method6836(string_0);
	}
}
