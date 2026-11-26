using System;
using System.Threading;

// Token: 0x0200026D RID: 621
public sealed class GClass363 : GClass362
{
	// Token: 0x060012D6 RID: 4822 RVA: 0x0006FC84 File Offset: 0x0006DE84
	public GClass363(GClass364 gclass364_0, int int_0, GClass347 gclass347_0)
	{
		if (int_0 <= 0)
		{
			throw new ArgumentOutOfRangeException("concurrency", int_0, "concurrency must be greater than zero");
		}
		this.smartThreadPool2 = gclass364_0;
		this.number2 = int_0;
		this._recoveredType12856513 = new GClass347(gclass347_0).Method7504();
		this._recoveredType11016510 = new GClass345();
		base.SetName("WorkItemsGroup");
		this.number3 = this.number4;
		this.flag2 = this._recoveredType12856513.GetFlag5792_7498();
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x0006FD28 File Offset: 0x0006DF28
	private void Method8335(GDelegate52 gdelegate52_0)
	{
		GDelegate52 gdelegate = this._recoveredType11616507;
		GDelegate52 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate52 value = (GDelegate52)Delegate.Combine(gdelegate2, gdelegate52_0);
			gdelegate = Interlocked.CompareExchange<GDelegate52>(ref this._recoveredType11616507, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x0006FD60 File Offset: 0x0006DF60
	private void Method8336(GDelegate52 gdelegate52_0)
	{
		GDelegate52 gdelegate = this._recoveredType11616507;
		GDelegate52 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate52 value = (GDelegate52)Delegate.Remove(gdelegate2, gdelegate52_0);
			gdelegate = Interlocked.CompareExchange<GDelegate52>(ref this._recoveredType11616507, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x00012343 File Offset: 0x00010543
	public override int GetNumber6509_8337()
	{
		return this.number2;
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x0006FD98 File Offset: 0x0006DF98
	public override void Method8338(int int_0)
	{
		int num = int_0 - this.number2;
		this.number2 = int_0;
		if (num > 0)
		{
			this.Method8350(num);
		}
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x0001234B File Offset: 0x0001054B
	public override int GetNumber6512_8339()
	{
		return this.number4;
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x00012353 File Offset: 0x00010553
	public override int Method8340()
	{
		return this._recoveredType11016510.GetNumber4843_6109();
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x0006FDC0 File Offset: 0x0006DFC0
	public override object[] Method8341()
	{
		object obj = this.value2;
		object[] result;
		lock (obj)
		{
			object[] array = new object[this._recoveredType11016510.GetNumber4843_6109()];
			int num = 0;
			foreach (object obj2 in this._recoveredType11016510)
			{
				GClass351 gclass = (GClass351)obj2;
				array[num] = gclass.GetRecoveredType244710407_13468().GetValue10400_13437();
				num++;
			}
			result = array;
		}
		return result;
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x00012360 File Offset: 0x00010560
	public override GClass347 GetRecoveredType12856513_8342()
	{
		return this._recoveredType12856513;
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x00012368 File Offset: 0x00010568
	public override void Method8343()
	{
		if (this.flag2)
		{
			this.flag2 = false;
			this.Method8350(Math.Min(this._recoveredType11016510.GetNumber4843_6109(), this.number2));
		}
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x0006FE70 File Offset: 0x0006E070
	public override void Method8344(bool bool_0)
	{
		object obj = this.value2;
		lock (obj)
		{
			this.canceledSmartThreadPool.SetIsCanceled(true);
			this._recoveredType11016510.Method6110();
			this.number3 = 0;
			this.canceledSmartThreadPool = new GClass336();
		}
		if (bool_0)
		{
			this.smartThreadPool2.CancelRunningWorkItemsOfGroup(this);
		}
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x00012395 File Offset: 0x00010595
	public override bool Method8345(int int_0)
	{
		GClass364.CheckWaitForGroupDeadlock(this);
		return GClass359.WaitOne(this.manualResetEvent, int_0, false);
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x000123AA File Offset: 0x000105AA
	public override void Method8346(GDelegate52 gdelegate52_0)
	{
		this.Method8335(gdelegate52_0);
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x000123B3 File Offset: 0x000105B3
	public override void Method8347(GDelegate52 gdelegate52_0)
	{
		this.Method8336(gdelegate52_0);
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x000123BC File Offset: 0x000105BC
	private void Method8348(GInterface29 ginterface29_0)
	{
		GInterface35 ginterface = (GInterface35)ginterface29_0;
		ginterface.Method13441(new GDelegate55(this.Method8353));
		ginterface.Method13443(new GDelegate55(this.Method8354));
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x000123E7 File Offset: 0x000105E7
	public void Method8349()
	{
		if (!this.flag2)
		{
			this.Method8350(this.number2);
		}
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x0006FEE4 File Offset: 0x0006E0E4
	public void Method8350(int int_0)
	{
		for (int i = 0; i < int_0; i++)
		{
			this.Method8356(null, false);
		}
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x000123FD File Offset: 0x000105FD
	private object Method8351(object object_0)
	{
		this.Method8352(this._recoveredType11616507);
		return null;
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x0006FF08 File Offset: 0x0006E108
	private void Method8352(GDelegate52 gdelegate52_0)
	{
		if (gdelegate52_0 == null)
		{
			return;
		}
		foreach (GDelegate52 gdelegate in gdelegate52_0.GetInvocationList())
		{
			try
			{
				gdelegate(this);
			}
			catch
			{
			}
		}
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x0006FF54 File Offset: 0x0006E154
	private void Method8353(GClass351 gclass351_0)
	{
		object obj = this.value2;
		lock (obj)
		{
			this.number4++;
		}
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x0001240C File Offset: 0x0001060C
	private void Method8354(GClass351 gclass351_0)
	{
		this.Method8356(null, true);
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x00012416 File Offset: 0x00010616
	internal override void Enqueue(GClass351 gclass351_0)
	{
		this.Method8356(gclass351_0);
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x0001241F File Offset: 0x0001061F
	private void Method8356(GClass351 gclass351_0)
	{
		this.Method8356(gclass351_0, false);
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x0006FF9C File Offset: 0x0006E19C
	private void Method8356(GClass351 gclass351_0, bool bool_0)
	{
		object obj = this.value2;
		lock (obj)
		{
			if (bool_0)
			{
				this.number3--;
				if (this.number3 < 0)
				{
					this.number3 = 0;
				}
				this.number4--;
				if (this.number4 < 0)
				{
					this.number4 = 0;
				}
			}
			if (gclass351_0 != null)
			{
				gclass351_0.SetRecoveredType089410411_13458(this.canceledSmartThreadPool);
				this.Method8348(gclass351_0.GetRecoveredType244710407_13468());
				this._recoveredType11016510.Method6106(gclass351_0);
				if (1 == this._recoveredType11016510.GetNumber4843_6109() && this.number3 == 0)
				{
					this.smartThreadPool2.RegisterWorkItemsGroup(this);
					base.SetFlag2902_3661(false);
					this.manualResetEvent.Reset();
				}
			}
			if (this._recoveredType11016510.GetNumber4843_6109() == 0)
			{
				if (this.number3 == 0)
				{
					this.smartThreadPool2.UnregisterWorkItemsGroup(this);
					base.SetFlag2902_3661(true);
					this.manualResetEvent.Set();
					if (bool_0 && this._recoveredType11616507 != null && this._recoveredType11616507.GetInvocationList().Length != 0)
					{
						this.smartThreadPool2.Method36622(new GDelegate51(this.Method8351));
					}
				}
			}
			else if (!this.flag2 && this.number3 < this.number2)
			{
				GClass351 gclass351_ = this._recoveredType11016510.Method6107() as GClass351;
				try
				{
					this.smartThreadPool2.Enqueue(gclass351_);
				}
				catch (ObjectDisposedException ex)
				{
					ex.GetHashCode();
				}
				this.number3++;
			}
		}
	}

	// Token: 0x04000907 RID: 2311
	private readonly object value2 = new object();

	// Token: 0x04000908 RID: 2312
	private readonly GClass364 smartThreadPool2;

	// Token: 0x04000909 RID: 2313
	private GDelegate52 _recoveredType11616507;

	// Token: 0x0400090A RID: 2314
	private bool flag2;

	// Token: 0x0400090B RID: 2315
	private int number2;

	// Token: 0x0400090C RID: 2316
	private readonly GClass345 _recoveredType11016510;

	// Token: 0x0400090D RID: 2317
	private int number3;

	// Token: 0x0400090E RID: 2318
	private int number4;

	// Token: 0x0400090F RID: 2319
	private readonly GClass347 _recoveredType12856513;

	// Token: 0x04000910 RID: 2320
	private readonly ManualResetEvent manualResetEvent = GClass349.Method8117(true);

	// Token: 0x04000911 RID: 2321
	private GClass336 canceledSmartThreadPool = new GClass336();
}
