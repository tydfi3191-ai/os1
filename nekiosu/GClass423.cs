using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002FF RID: 767
[ComVisible(false)]
public abstract class GClass423 : GInterface39
{
	// Token: 0x060016F6 RID: 5878 RVA: 0x00014896 File Offset: 0x00012A96
	protected GClass423(GEnum76 genum76_0)
	{
		this._recoveredType07366813 = genum76_0;
	}

	// Token: 0x060016F7 RID: 5879
	public abstract Stream Method7557();

	// Token: 0x060016F8 RID: 5880
	public abstract Stream Method7558();

	// Token: 0x060016F9 RID: 5881
	public abstract Stream Method7559(Stream stream_0);

	// Token: 0x060016FA RID: 5882
	public abstract Stream Method7560(Stream stream_0);

	// Token: 0x060016FB RID: 5883
	public abstract void Method7561();

	// Token: 0x060016FC RID: 5884 RVA: 0x000148A5 File Offset: 0x00012AA5
	public GEnum76 GetRecoveredType07366813_8757()
	{
		return this._recoveredType07366813;
	}

	// Token: 0x04000AD3 RID: 2771
	private GEnum76 _recoveredType07366813;
}
