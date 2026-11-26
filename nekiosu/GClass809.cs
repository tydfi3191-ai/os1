using System;

// Token: 0x02000586 RID: 1414
public sealed class GClass809 : GClass808
{
	// Token: 0x06002BC6 RID: 11206 RVA: 0x000214E0 File Offset: 0x0001F6E0
	public GClass809(GClass572 gclass572_1) : base(gclass572_1)
	{
	}

	// Token: 0x06002BC7 RID: 11207 RVA: 0x000214E9 File Offset: 0x0001F6E9
	protected override float MeasureDistance(GStruct84 gstruct84_6, GStruct84 gstruct84_7)
	{
		return Math.Abs(gstruct84_6.X - gstruct84_7.X);
	}
}
