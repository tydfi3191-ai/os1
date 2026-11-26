using System;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000BF0 RID: 3056
[ComVisible(false)]
public sealed class GClass1561 : IDisposable
{
	// Token: 0x0600536D RID: 21357 RVA: 0x0020F544 File Offset: 0x0020D744
	public GClass1561(Guid guid_1, int int_0 = 5000)
	{
		this.guid_0 = guid_1;
		for (;;)
		{
			this.mutex_0 = new Mutex(true, guid_1.ToString(), ref this.bool_0);
			if (int_0 < 0)
			{
				break;
			}
			try
			{
				if (!this.mutex_0.WaitOne(int_0, false))
				{
					throw new GException22();
				}
				break;
			}
			catch (AbandonedMutexException)
			{
			}
		}
	}

	// Token: 0x0600536E RID: 21358 RVA: 0x00039BDF File Offset: 0x00037DDF
	public bool method_0()
	{
		return this.bool_0;
	}

	// Token: 0x0600536F RID: 21359 RVA: 0x0020F5B0 File Offset: 0x0020D7B0
	protected void method_1(bool bool_2)
	{
		if (this.bool_1)
		{
			return;
		}
		if (this.mutex_0 != null)
		{
			try
			{
				this.mutex_0.Close();
			}
			catch
			{
			}
			this.mutex_0 = null;
		}
		this.bool_1 = true;
	}

	// Token: 0x06005370 RID: 21360 RVA: 0x0020F5FC File Offset: 0x0020D7FC
	~GClass1561()
	{
		this.method_1(false);
	}

	// Token: 0x06005371 RID: 21361 RVA: 0x00039BE7 File Offset: 0x00037DE7
	public void Dispose()
	{
		this.method_1(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x04003F67 RID: 16231
	private Mutex mutex_0;

	// Token: 0x04003F68 RID: 16232
	private bool bool_0;

	// Token: 0x04003F69 RID: 16233
	private Guid guid_0;

	// Token: 0x04003F6A RID: 16234
	private bool bool_1;
}
