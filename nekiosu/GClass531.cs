using System;

// Token: 0x02000415 RID: 1045
public class GClass531 : IDisposable
{
	// Token: 0x060020A1 RID: 8353 RVA: 0x0001A670 File Offset: 0x00018870
	public GClass531(GClass1186 gclass1186_1)
	{
		this.gclass1186_0 = gclass1186_1;
	}

	// Token: 0x060020A2 RID: 8354 RVA: 0x0001A67F File Offset: 0x0001887F
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060020A3 RID: 8355 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void Initialize()
	{
	}

	// Token: 0x060020A4 RID: 8356 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void Update()
	{
	}

	// Token: 0x060020A5 RID: 8357 RVA: 0x0001A68E File Offset: 0x0001888E
	protected virtual void Dispose(bool bool_0)
	{
		if (bool_0)
		{
			EventHandler eventHandler = this.eventHandler_0;
			if (eventHandler == null)
			{
				return;
			}
			eventHandler(this, EventArgs.Empty);
		}
	}

	// Token: 0x060020A6 RID: 8358 RVA: 0x000AF04C File Offset: 0x000AD24C
	~GClass531()
	{
		this.Dispose(false);
	}

	// Token: 0x0400112E RID: 4398
	private readonly GClass1186 gclass1186_0;

	// Token: 0x0400112F RID: 4399
	private EventHandler eventHandler_0;
}
