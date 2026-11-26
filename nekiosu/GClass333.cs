using System;
using System.Dynamic;

// Token: 0x02000250 RID: 592
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass333 : SetMemberBinder
{
	// Token: 0x0600120C RID: 4620 RVA: 0x00011E80 File Offset: 0x00010080
	public GClass333(SetMemberBinder setMemberBinder_0) : base(setMemberBinder_0.Name, setMemberBinder_0.IgnoreCase)
	{
		this.setMemberBinder2 = setMemberBinder_0;
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x0006F360 File Offset: 0x0006D560
	public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, [GAttribute17(2)] DynamicMetaObject errorSuggestion)
	{
		DynamicMetaObject dynamicMetaObject = this.setMemberBinder2.Bind(target, new DynamicMetaObject[]
		{
			value
		});
		return new DynamicMetaObject(new GClass334().Visit(dynamicMetaObject.Expression), dynamicMetaObject.Restrictions);
	}

	// Token: 0x040008DB RID: 2267
	private readonly SetMemberBinder setMemberBinder2;
}
