using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000F3 RID: 243
[ComVisible(false)]
[GAttribute18(1)]
[GAttribute17(0)]
public abstract class GClass481<[GAttribute17(2)] TItem> : GClass470
{
	// Token: 0x06000863 RID: 2147 RVA: 0x000508A8 File Offset: 0x0004EAA8
	public sealed override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (!((object_0 != null) ? (object_0 is TItem) : GClass279.IsNullable(typeof(TItem))))
		{
			throw new GException3("Converter cannot write specified value to JSON. {0} is required.".Method6825(CultureInfo.InvariantCulture, typeof(TItem)));
		}
		this.WriteJson(gclass92_0, (TItem)((object)object_0), gclass102_0);
	}

	// Token: 0x06000864 RID: 2148
	public abstract void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] TItem gparam_0, GClass102 gclass102_0);

	// Token: 0x06000865 RID: 2149 RVA: 0x00050904 File Offset: 0x0004EB04
	[return: GAttribute17(2)]
	public sealed override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		bool flag;
		if (!(flag = (object_0 == null)) && !(object_0 is TItem))
		{
			throw new GException3("Converter cannot read JSON with the specified existing value. {0} is required.".Method6825(CultureInfo.InvariantCulture, typeof(TItem)));
		}
		return this.Method3143(gclass86_0, type_0, flag ? default(TItem) : ((TItem)((object)object_0)), !flag, gclass102_0);
	}

	// Token: 0x06000866 RID: 2150
	[return: GAttribute17(2)]
	public abstract TItem Method3143(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] TItem gparam_0, bool bool_0, GClass102 gclass102_0);

	// Token: 0x06000867 RID: 2151 RVA: 0x0000B524 File Offset: 0x00009724
	public sealed override bool CanConvert(Type type_0)
	{
		return typeof(TItem).IsAssignableFrom(type_0);
	}
}
