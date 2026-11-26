using System;
using System.Runtime.InteropServices;

// Token: 0x020000F8 RID: 248
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(1)]
public abstract class GClass487<[GAttribute17(2)] TItem> : GClass470
{
	// Token: 0x1700007A RID: 122
	// (get) Token: 0x0600087C RID: 2172 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x0000B5CA File Offset: 0x000097CA
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		throw new NotSupportedException("CustomCreationConverter should only be used while deserializing.");
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x00050B10 File Offset: 0x0004ED10
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() == GEnum108.Null)
		{
			return null;
		}
		TItem titem = this.Method10430(type_0);
		if (titem == null)
		{
			throw new GException3("No object created.");
		}
		gclass102_0.Method3838(gclass86_0, titem);
		return titem;
	}

	// Token: 0x0600087F RID: 2175
	public abstract TItem Method10430(Type type_0);

	// Token: 0x06000880 RID: 2176 RVA: 0x0000B524 File Offset: 0x00009724
	public override bool CanConvert(Type type_0)
	{
		return typeof(TItem).IsAssignableFrom(type_0);
	}
}
