using System;
using System.Runtime.InteropServices;

// Token: 0x020003AB RID: 939
[GAttribute18(1)]
[GAttribute17(0)]
[ComVisible(false)]
public abstract class GClass470
{
	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06001CCF RID: 7375 RVA: 0x00009E06 File Offset: 0x00008006
	public virtual bool CanRead
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06001CD0 RID: 7376 RVA: 0x00009E06 File Offset: 0x00008006
	public virtual bool CanWrite
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001CD1 RID: 7377
	public abstract void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0);

	// Token: 0x06001CD2 RID: 7378
	[return: GAttribute17(2)]
	public abstract object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0);

	// Token: 0x06001CD3 RID: 7379
	public abstract bool CanConvert(Type type_0);
}
