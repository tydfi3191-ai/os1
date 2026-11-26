using System;
using System.Runtime.InteropServices;

// Token: 0x020001F2 RID: 498
[ComVisible(false)]
public sealed class GClass267 : GClass263
{
	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000FCA RID: 4042 RVA: 0x000106C2 File Offset: 0x0000E8C2
	// (set) Token: 0x06000FCB RID: 4043 RVA: 0x000106CA File Offset: 0x0000E8CA
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public GDelegate46<object> RecoveredType10454622
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this._recoveredType10454621;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this._recoveredType10454621 = value;
		}
	}

	// Token: 0x06000FCC RID: 4044 RVA: 0x000106D3 File Offset: 0x0000E8D3
	[GAttribute18(1)]
	public GClass267(Type type_0) : base(type_0)
	{
		this._recoveredType17440783 = (GEnum44)7;
	}

	// Token: 0x040007A8 RID: 1960
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> _recoveredType10454621;
}
