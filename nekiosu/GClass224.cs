using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

// Token: 0x020001B4 RID: 436
[ComVisible(false)]
public sealed class GClass224
{
	// Token: 0x06000E05 RID: 3589 RVA: 0x0000F4A8 File Offset: 0x0000D6A8
	public GClass224()
	{
		this.SetIList9362_11937(new List<GClass154>());
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x0000F4BB File Offset: 0x0000D6BB
	public IList<GClass154> GetIList9362_11936()
	{
		return this.iList2;
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x0000F4C3 File Offset: 0x0000D6C3
	protected void SetIList9362_11937(IList<GClass154> ilist_0)
	{
		this.iList2 = ilist_0;
	}

	// Token: 0x06000E08 RID: 3592 RVA: 0x0005FDD0 File Offset: 0x0005DFD0
	public GClass154 Method11938(string string_0)
	{
		GClass224.GClass225 CS_0024_003C_003E8__locals3 = new GClass224.GClass225();
		CS_0024_003C_003E8__locals3.text = string_0;
		GClass154 gclass = this.GetIList9362_11936().SingleOrDefault((GClass154 gclass154_0) => string.Equals(gclass154_0.GetText5091_6370(), CS_0024_003C_003E8__locals3.text, StringComparison.Ordinal));
		if (gclass == null)
		{
			gclass = this.GetIList9362_11936().SingleOrDefault(new Func<GClass154, bool>(CS_0024_003C_003E8__locals3.Method11935));
		}
		return gclass;
	}

	// Token: 0x040006DA RID: 1754
	private IList<GClass154> iList2;

	// Token: 0x020001B5 RID: 437
	public sealed class GClass225
	{
		// Token: 0x06000E09 RID: 3593 RVA: 0x0000F4CC File Offset: 0x0000D6CC
		internal bool Method11934(GClass154 gclass154_0)
		{
			return string.Equals(gclass154_0.GetText5091_6370(), this.text, StringComparison.Ordinal);
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0000F4E0 File Offset: 0x0000D6E0
		internal bool Method11935(GClass154 gclass154_0)
		{
			return string.Equals(gclass154_0.GetText5124_6436(), this.text, StringComparison.Ordinal);
		}

		// Token: 0x040006DB RID: 1755
		public string text;
	}
}
