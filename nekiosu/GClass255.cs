using System;
using System.Runtime.InteropServices;

// Token: 0x020000AD RID: 173
[ComVisible(false)]
public sealed class GClass255 : GClass254
{
	// Token: 0x06000456 RID: 1110 RVA: 0x00008435 File Offset: 0x00006635
	public GClass255(bool bool_0, bool bool_1)
	{
		base.SetProcessDictionaryKeys(bool_0);
		base.SetOverrideSpecifiedNames(bool_1);
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x0000844B File Offset: 0x0000664B
	public GClass255(bool bool_0, bool bool_1, bool bool_2) : this(bool_0, bool_1)
	{
		base.SetProcessExtensionDataNames(bool_2);
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x0000845C File Offset: 0x0000665C
	public GClass255()
	{
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x00008464 File Offset: 0x00006664
	[GAttribute18(1)]
	protected override string Method12215(string string_0)
	{
		return GClass164.Method6837(string_0);
	}
}
