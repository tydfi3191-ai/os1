using System;

// Token: 0x0200047A RID: 1146
public class GClass563 : GClass562
{
	// Token: 0x060022DD RID: 8925 RVA: 0x0001BAA4 File Offset: 0x00019CA4
	public GClass563(GClass1186 gclass1186_1 = null) : base((gclass1186_1 == null) ? GClass1187.gclass1187_0 : gclass1186_1)
	{
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x0001BAC3 File Offset: 0x00019CC3
	public override void Initialize()
	{
		base.Initialize();
		GClass1187.smethod_13();
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x0001BAD0 File Offset: 0x00019CD0
	public override void Draw()
	{
		this.gclass1405_0.method_21();
		base.Draw();
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x0001BAE4 File Offset: 0x00019CE4
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x0001BAEC File Offset: 0x00019CEC
	protected override void Dispose(bool bool_0)
	{
		base.Dispose(bool_0);
		this.gclass1405_0.Dispose();
	}

	// Token: 0x04001827 RID: 6183
	internal GClass1405 gclass1405_0 = new GClass1405(true);
}
