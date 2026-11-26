using System;
using System.Dynamic;

// Token: 0x02000252 RID: 594
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass335 : GetMemberBinder
{
	// Token: 0x06001211 RID: 4625 RVA: 0x00011EE3 File Offset: 0x000100E3
	public GClass335(GetMemberBinder getMemberBinder_0) : base(getMemberBinder_0.Name, getMemberBinder_0.IgnoreCase)
	{
		this.getMemberBinder2 = getMemberBinder_0;
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x0006F3A0 File Offset: 0x0006D5A0
	public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, [GAttribute17(2)] DynamicMetaObject errorSuggestion)
	{
		DynamicMetaObject dynamicMetaObject = this.getMemberBinder2.Bind(target, GClass131.GetItemArray2540_3182<DynamicMetaObject>());
		return new DynamicMetaObject(new GClass334().Visit(dynamicMetaObject.Expression), dynamicMetaObject.Restrictions);
	}

	// Token: 0x040008DD RID: 2269
	private readonly GetMemberBinder getMemberBinder2;
}
