using System;

// Token: 0x0200054B RID: 1355
[Attribute2]
public abstract class GClass733 : IDisposable
{
	// Token: 0x0600299F RID: 10655 RVA: 0x00020052 File Offset: 0x0001E252
	public GClass733(bool bool_1 = false)
	{
		this.gclass1405_0 = new GClass1405(bool_1);
	}

	// Token: 0x060029A0 RID: 10656 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void Initialize()
	{
	}

	// Token: 0x060029A1 RID: 10657 RVA: 0x00020066 File Offset: 0x0001E266
	internal virtual void Draw()
	{
		this.gclass1405_0.method_21();
	}

	// Token: 0x060029A2 RID: 10658 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void Update()
	{
	}

	// Token: 0x060029A3 RID: 10659 RVA: 0x00020074 File Offset: 0x0001E274
	protected virtual void Dispose(bool bool_1)
	{
		if (!this.bool_0)
		{
			this.gclass1405_0.Dispose();
			this.bool_0 = true;
		}
	}

	// Token: 0x060029A4 RID: 10660 RVA: 0x00020090 File Offset: 0x0001E290
	public void Dispose()
	{
		this.Dispose(true);
	}

	// Token: 0x04001E3D RID: 7741
	internal GClass1405 gclass1405_0;

	// Token: 0x04001E3E RID: 7742
	private bool bool_0;
}
