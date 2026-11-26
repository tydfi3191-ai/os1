using System;
using System.Threading;

// Token: 0x02000276 RID: 630
public sealed class GClass351 : GInterface30
{
	// Token: 0x06001308 RID: 4872 RVA: 0x0007014C File Offset: 0x0006E34C
	public GClass351(GInterface28 ginterface28_0, GClass361 gclass361_0, GDelegate51 gdelegate51_0, object object_0)
	{
		this.iWorkItemsGroup2 = ginterface28_0;
		this.workItemInfo2 = gclass361_0;
		if (this.workItemInfo2.GetFlag7369_9481() || this.workItemInfo2.GetFlag7370_9483())
		{
			this._recoveredType048510401 = GClass342.Method2783(this.workItemInfo2.GetFlag7369_9481(), this.workItemInfo2.GetFlag7370_9483());
		}
		this._recoveredType072410399 = gdelegate51_0;
		this.value2 = object_0;
		this._recoveredType244710407 = new GClass351.GClass352(this);
		this.Method13455();
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x000701E0 File Offset: 0x0006E3E0
	private static bool Method13447(GClass351.GEnum60 genum60_0, GClass351.GEnum60 genum60_1)
	{
		bool result = false;
		if (genum60_0 != (GClass351.GEnum60)0)
		{
			if (genum60_0 == (GClass351.GEnum60)1)
			{
				result = ((GClass351.GEnum60)2 == genum60_1 || (GClass351.GEnum60)3 == genum60_1);
			}
		}
		else
		{
			result = ((GClass351.GEnum60)1 == genum60_1 || (GClass351.GEnum60)3 == genum60_1);
		}
		return result;
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x00070214 File Offset: 0x0006E414
	private void Method13448(GDelegate55 gdelegate55_0)
	{
		GDelegate55 gdelegate = this._recoveredType225510409;
		GDelegate55 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate55 value = (GDelegate55)Delegate.Combine(gdelegate2, gdelegate55_0);
			gdelegate = Interlocked.CompareExchange<GDelegate55>(ref this._recoveredType225510409, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x0007024C File Offset: 0x0006E44C
	private void Method13449(GDelegate55 gdelegate55_0)
	{
		GDelegate55 gdelegate = this._recoveredType225510409;
		GDelegate55 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate55 value = (GDelegate55)Delegate.Remove(gdelegate2, gdelegate55_0);
			gdelegate = Interlocked.CompareExchange<GDelegate55>(ref this._recoveredType225510409, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x00070284 File Offset: 0x0006E484
	private void Method13450(GDelegate55 gdelegate55_0)
	{
		GDelegate55 gdelegate = this._recoveredType225510410;
		GDelegate55 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate55 value = (GDelegate55)Delegate.Combine(gdelegate2, gdelegate55_0);
			gdelegate = Interlocked.CompareExchange<GDelegate55>(ref this._recoveredType225510410, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x000702BC File Offset: 0x0006E4BC
	private void Method13451(GDelegate55 gdelegate55_0)
	{
		GDelegate55 gdelegate = this._recoveredType225510410;
		GDelegate55 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate55 value = (GDelegate55)Delegate.Remove(gdelegate2, gdelegate55_0);
			gdelegate = Interlocked.CompareExchange<GDelegate55>(ref this._recoveredType225510410, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x00012429 File Offset: 0x00010629
	public TimeSpan Method13452()
	{
		return this._recoveredType244310416.Method13418();
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x00012436 File Offset: 0x00010636
	public TimeSpan Method13453()
	{
		return this._recoveredType244310417.Method13418();
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x00012443 File Offset: 0x00010643
	internal GClass361 GetRecoveredType167410408_13454()
	{
		return this.workItemInfo2;
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x000702F4 File Offset: 0x0006E4F4
	internal void Method13455()
	{
		this._recoveredType244610404 = (GClass351.GEnum60)0;
		this.manualResetEvent = null;
		this.number2 = 0;
		this._recoveredType244310416 = new GClass378();
		this._recoveredType244310417 = new GClass378();
		this.number3 = ((this.workItemInfo2.GetNumber7375_9493() > 0L) ? (DateTime.UtcNow.Ticks + this.workItemInfo2.GetNumber7375_9493() * 10000L) : long.MaxValue);
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x0001244B File Offset: 0x0001064B
	internal bool Method13456(GInterface28 ginterface28_0)
	{
		return ginterface28_0 == this.iWorkItemsGroup2;
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x00012456 File Offset: 0x00010656
	internal GClass336 GetRecoveredType089410411_13457()
	{
		return this.canceledSmartThreadPool2;
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x0001245E File Offset: 0x0001065E
	internal void SetRecoveredType089410411_13458(GClass336 gclass336_0)
	{
		this.canceledSmartThreadPool2 = gclass336_0;
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x00012467 File Offset: 0x00010667
	internal GClass336 GetRecoveredType089410412_13459()
	{
		return this.canceledSmartThreadPool3;
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x0001246F File Offset: 0x0001066F
	internal void SetRecoveredType089410412_13460(GClass336 gclass336_0)
	{
		this.canceledSmartThreadPool3 = gclass336_0;
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x00070378 File Offset: 0x0006E578
	public bool Method13461()
	{
		this._recoveredType244310416.Method13417();
		this._recoveredType244310417.Method13415();
		lock (this)
		{
			if (this.Method13483())
			{
				bool result = false;
				if (this.workItemInfo2.GetPostExecuteWorkItemCallback() != null && (this.workItemInfo2.GetCallToPostExecute() & (GEnum58)1) == (GEnum58)1)
				{
					result = true;
				}
				return result;
			}
			this.thread2 = Thread.CurrentThread;
			this.Method13474((GClass351.GEnum60)1);
		}
		return true;
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x00070408 File Offset: 0x0006E608
	public void Method13462()
	{
		GEnum58 genum = (GEnum58)0;
		GClass351.GEnum60 genum2 = this.Method13473();
		if (genum2 != (GClass351.GEnum60)1)
		{
			if (genum2 != (GClass351.GEnum60)3)
			{
				throw new NotSupportedException();
			}
			genum |= (GEnum58)1;
		}
		else
		{
			genum |= (GEnum58)2;
			this.Method13465();
		}
		if ((genum & this.workItemInfo2.GetCallToPostExecute()) != (GEnum58)0)
		{
			this.Method13466();
		}
		this._recoveredType244310417.Method13417();
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x0007045C File Offset: 0x0006E65C
	internal void Method13463()
	{
		try
		{
			if (this._recoveredType225510410 != null)
			{
				this._recoveredType225510410(this);
			}
		}
		catch
		{
		}
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x00070494 File Offset: 0x0006E694
	internal void Method13464()
	{
		try
		{
			if (this._recoveredType225510409 != null)
			{
				this._recoveredType225510409(this);
			}
		}
		catch
		{
		}
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x000704CC File Offset: 0x0006E6CC
	private void Method13465()
	{
		GClass342 gclass342_ = null;
		if (this._recoveredType048510401 != null)
		{
			gclass342_ = GClass342.Method2783(this._recoveredType048510401.Method2781(), this._recoveredType048510401.Method2782());
			GClass342.Method2784(this._recoveredType048510401);
		}
		Exception exception_ = null;
		object object_ = null;
		try
		{
			try
			{
				object_ = this._recoveredType072410399(this.value2);
			}
			catch (Exception exception_)
			{
			}
			if (Interlocked.CompareExchange<Thread>(ref this.thread2, null, this.thread2) == null)
			{
				Thread.Sleep(60000);
			}
		}
		catch (ThreadAbortException ex)
		{
			ex.GetHashCode();
			if (!GClass364.GetCurrentWorkerThreadInfo().GetPool().GetIsShuttingDown())
			{
				Thread.ResetAbort();
			}
		}
		if (this._recoveredType048510401 != null)
		{
			GClass342.Method2784(gclass342_);
		}
		if (!GClass364.IsCurrentWorkItemCanceled())
		{
			this.Method13467(object_, exception_);
		}
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x0007059C File Offset: 0x0006E79C
	private void Method13466()
	{
		if (this.workItemInfo2.GetPostExecuteWorkItemCallback() != null)
		{
			try
			{
				this.workItemInfo2.GetPostExecuteWorkItemCallback()(this._recoveredType244710407);
			}
			catch (Exception)
			{
			}
		}
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x00012478 File Offset: 0x00010678
	internal void Method13467(object object_0, Exception exception_0)
	{
		this.value3 = object_0;
		this.exception2 = exception_0;
		this.Method13475(false);
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x0001248F File Offset: 0x0001068F
	internal GInterface29 GetRecoveredType244710407_13468()
	{
		return this._recoveredType244710407;
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x000705E4 File Offset: 0x0006E7E4
	internal static bool Method13469(GInterface34[] ginterface34_0, int int_0, bool bool_0, WaitHandle waitHandle_0)
	{
		if (ginterface34_0.Length == 0)
		{
			return true;
		}
		WaitHandle[] array = new WaitHandle[ginterface34_0.Length];
		GClass351.Method13471(ginterface34_0, array);
		bool result;
		if (waitHandle_0 == null && array.Length <= 64)
		{
			result = GClass359.WaitAll(array, int_0, bool_0);
		}
		else
		{
			result = true;
			int num = int_0;
			GClass378 gclass = GClass378.Method13416();
			WaitHandle[] array2;
			if (waitHandle_0 != null)
			{
				(array2 = new WaitHandle[2])[1] = waitHandle_0;
			}
			else
			{
				array2 = new WaitHandle[1];
			}
			WaitHandle[] array3 = array2;
			bool flag = -1 == int_0;
			int i = 0;
			while (i < ginterface34_0.Length)
			{
				if (flag || num >= 0)
				{
					array3[0] = array[i];
					int num2 = GClass359.Method5095(array3, num, bool_0);
					if (num2 <= 0)
					{
						if (-1 != num2)
						{
							if (!flag)
							{
								num = int_0 - (int)gclass.Method13419();
							}
							i++;
							continue;
						}
					}
					result = false;
					break;
				}
				result = false;
				break;
			}
		}
		GClass351.Method13472(ginterface34_0);
		return result;
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x0007069C File Offset: 0x0006E89C
	internal static int Method13470(GInterface34[] ginterface34_0, int int_0, bool bool_0, WaitHandle waitHandle_0)
	{
		WaitHandle[] array;
		if (waitHandle_0 != null)
		{
			array = new WaitHandle[ginterface34_0.Length + 1];
			GClass351.Method13471(ginterface34_0, array);
			array[ginterface34_0.Length] = waitHandle_0;
		}
		else
		{
			array = new WaitHandle[ginterface34_0.Length];
			GClass351.Method13471(ginterface34_0, array);
		}
		int num = GClass359.Method5095(array, int_0, bool_0);
		if (waitHandle_0 != null && num == ginterface34_0.Length)
		{
			num = -1;
		}
		GClass351.Method13472(ginterface34_0);
		return num;
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x000706F4 File Offset: 0x0006E8F4
	private static void Method13471(GInterface34[] ginterface34_0, WaitHandle[] waitHandle_0)
	{
		for (int i = 0; i < ginterface34_0.Length; i++)
		{
			GClass351.GClass352 gclass = ginterface34_0[i].Method13445() as GClass351.GClass352;
			waitHandle_0[i] = gclass.GetRecoveredType244510398_13422().Method13480();
		}
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x0007072C File Offset: 0x0006E92C
	private static void Method13472(GInterface34[] ginterface34_0)
	{
		for (int i = 0; i < ginterface34_0.Length; i++)
		{
			((GClass351.GClass352)ginterface34_0[i].Method13445()).GetRecoveredType244510398_13422().Method13481();
		}
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x00070760 File Offset: 0x0006E960
	private GClass351.GEnum60 Method13473()
	{
		GClass351.GEnum60 result;
		lock (this)
		{
			if ((GClass351.GEnum60)2 == this._recoveredType244610404)
			{
				result = this._recoveredType244610404;
			}
			else
			{
				long ticks = DateTime.UtcNow.Ticks;
				if ((GClass351.GEnum60)3 != this._recoveredType244610404 && ticks > this.number3)
				{
					this._recoveredType244610404 = (GClass351.GEnum60)3;
				}
				if ((GClass351.GEnum60)1 == this._recoveredType244610404)
				{
					result = this._recoveredType244610404;
				}
				else if (!this.GetRecoveredType089410412_13459().GetIsCanceled() && !this.GetRecoveredType089410411_13457().GetIsCanceled())
				{
					result = this._recoveredType244610404;
				}
				else
				{
					result = (GClass351.GEnum60)3;
				}
			}
		}
		return result;
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x00070808 File Offset: 0x0006EA08
	private void Method13474(GClass351.GEnum60 genum60_0)
	{
		lock (this)
		{
			if (GClass351.Method13447(this._recoveredType244610404, genum60_0))
			{
				this._recoveredType244610404 = genum60_0;
			}
		}
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x00070854 File Offset: 0x0006EA54
	private void Method13475(bool bool_0)
	{
		this.Method13474(bool_0 ? ((GClass351.GEnum60)3) : ((GClass351.GEnum60)2));
		lock (this)
		{
			if (this.manualResetEvent != null)
			{
				this.manualResetEvent.Set();
			}
		}
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x00012497 File Offset: 0x00010697
	internal void Method13476()
	{
		this._recoveredType244310416.Method13415();
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x000708AC File Offset: 0x0006EAAC
	private bool Method13477(bool bool_0)
	{
		bool result = false;
		bool flag = false;
		lock (this)
		{
			switch (this.Method13473())
			{
			case (GClass351.GEnum60)0:
				flag = true;
				result = true;
				break;
			case (GClass351.GEnum60)1:
				if (bool_0)
				{
					Thread thread = Interlocked.CompareExchange<Thread>(ref this.thread2, null, this.thread2);
					if (thread != null)
					{
						thread.Abort();
						result = true;
						flag = true;
					}
				}
				else
				{
					result = true;
					flag = true;
				}
				break;
			case (GClass351.GEnum60)3:
				if (bool_0)
				{
					Thread thread2 = Interlocked.CompareExchange<Thread>(ref this.thread2, null, this.thread2);
					if (thread2 != null)
					{
						thread2.Abort();
					}
				}
				result = true;
				break;
			}
			if (flag)
			{
				this.Method13475(true);
			}
		}
		return result;
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x00070968 File Offset: 0x0006EB68
	private object Method13478(int int_0, bool bool_0, WaitHandle waitHandle_0)
	{
		Exception ex;
		object result = this.Method13478(int_0, bool_0, waitHandle_0, out ex);
		if (ex != null)
		{
			throw new GException8("The work item caused an excpetion, see the inner exception for details", ex);
		}
		return result;
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x00070990 File Offset: 0x0006EB90
	private object Method13478(int int_0, bool bool_0, WaitHandle waitHandle_0, out Exception exception_0)
	{
		exception_0 = null;
		if ((GClass351.GEnum60)3 == this.Method13473())
		{
			throw new GException7("Work item canceled");
		}
		if (this.Method13482())
		{
			exception_0 = this.exception2;
			return this.value3;
		}
		if (waitHandle_0 != null)
		{
			WaitHandle waitHandle = this.Method13480();
			int num = GClass359.Method5095(new WaitHandle[]
			{
				waitHandle,
				waitHandle_0
			});
			this.Method13481();
			if (num != -1)
			{
				if (num != 1)
				{
					goto IL_81;
				}
			}
			throw new GException9("Work item timeout");
		}
		bool flag = !GClass359.WaitOne(this.Method13480(), int_0, bool_0);
		this.Method13481();
		if (flag)
		{
			throw new GException9("Work item timeout");
		}
		IL_81:
		if ((GClass351.GEnum60)3 == this.Method13473())
		{
			throw new GException7("Work item canceled");
		}
		exception_0 = this.exception2;
		return this.value3;
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x00070A4C File Offset: 0x0006EC4C
	private WaitHandle Method13480()
	{
		lock (this)
		{
			if (this.manualResetEvent == null)
			{
				this.manualResetEvent = GClass349.Method8117(this.Method13482());
			}
			this.number2++;
		}
		return this.manualResetEvent;
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x00070AB0 File Offset: 0x0006ECB0
	private void Method13481()
	{
		lock (this)
		{
			if (this.manualResetEvent != null)
			{
				this.number2--;
				if (this.number2 == 0)
				{
					this.manualResetEvent.Close();
					this.manualResetEvent = null;
				}
			}
		}
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x00070B18 File Offset: 0x0006ED18
	private bool Method13482()
	{
		bool result;
		lock (this)
		{
			GClass351.GEnum60 genum = this.Method13473();
			result = (genum == (GClass351.GEnum60)2 || genum == (GClass351.GEnum60)3);
		}
		return result;
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x00070B64 File Offset: 0x0006ED64
	public bool Method13483()
	{
		bool result;
		lock (this)
		{
			result = (this.Method13473() == (GClass351.GEnum60)3);
		}
		return result;
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x000124A4 File Offset: 0x000106A4
	public GEnum59 Method13484()
	{
		return this.workItemInfo2.GetWorkItemPriority();
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x000124B1 File Offset: 0x000106B1
	internal void Method13485(GDelegate55 gdelegate55_0)
	{
		this.Method13448(gdelegate55_0);
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x000124BA File Offset: 0x000106BA
	internal void Method13486(GDelegate55 gdelegate55_0)
	{
		this.Method13449(gdelegate55_0);
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x000124C3 File Offset: 0x000106C3
	internal void Method13487(GDelegate55 gdelegate55_0)
	{
		this.Method13450(gdelegate55_0);
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x000124CC File Offset: 0x000106CC
	internal void Method13488(GDelegate55 gdelegate55_0)
	{
		this.Method13451(gdelegate55_0);
	}

	// Token: 0x06001333 RID: 4915 RVA: 0x00070BA4 File Offset: 0x0006EDA4
	public void Method13489()
	{
		if (this.workItemInfo2.GetFlag7371_9485())
		{
			IDisposable disposable = this.value2 as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
				this.value2 = null;
			}
		}
	}

	// Token: 0x04000913 RID: 2323
	private readonly GDelegate51 _recoveredType072410399;

	// Token: 0x04000914 RID: 2324
	private object value2;

	// Token: 0x04000915 RID: 2325
	private readonly GClass342 _recoveredType048510401;

	// Token: 0x04000916 RID: 2326
	private object value3;

	// Token: 0x04000917 RID: 2327
	private Exception exception2;

	// Token: 0x04000918 RID: 2328
	private GClass351.GEnum60 _recoveredType244610404;

	// Token: 0x04000919 RID: 2329
	private ManualResetEvent manualResetEvent;

	// Token: 0x0400091A RID: 2330
	private int number2;

	// Token: 0x0400091B RID: 2331
	private readonly GClass351.GClass352 _recoveredType244710407;

	// Token: 0x0400091C RID: 2332
	private readonly GClass361 workItemInfo2;

	// Token: 0x0400091D RID: 2333
	private GDelegate55 _recoveredType225510409;

	// Token: 0x0400091E RID: 2334
	private GDelegate55 _recoveredType225510410;

	// Token: 0x0400091F RID: 2335
	private GClass336 canceledSmartThreadPool2 = GClass336.canceledSmartThreadPool;

	// Token: 0x04000920 RID: 2336
	private GClass336 canceledSmartThreadPool3 = GClass336.canceledSmartThreadPool;

	// Token: 0x04000921 RID: 2337
	private readonly GInterface28 iWorkItemsGroup2;

	// Token: 0x04000922 RID: 2338
	private Thread thread2;

	// Token: 0x04000923 RID: 2339
	private long number3;

	// Token: 0x04000924 RID: 2340
	private GClass378 _recoveredType244310416;

	// Token: 0x04000925 RID: 2341
	private GClass378 _recoveredType244310417;

	// Token: 0x02000277 RID: 631
	public enum GEnum60
	{

	}

	// Token: 0x02000278 RID: 632
	public sealed class GClass352 : GInterface31<object>, GInterface29, GInterface32, GInterface34, GInterface35
	{
		// Token: 0x06001334 RID: 4916 RVA: 0x000124D5 File Offset: 0x000106D5
		public GClass352(GClass351 gclass351_0)
		{
			this._recoveredType244510398 = gclass351_0;
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x000124E4 File Offset: 0x000106E4
		internal GClass351 GetRecoveredType244510398_13422()
		{
			return this._recoveredType244510398;
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x000124EC File Offset: 0x000106EC
		public bool Method13423()
		{
			return this._recoveredType244510398.Method13482();
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x000124F9 File Offset: 0x000106F9
		public bool Method13424()
		{
			return this._recoveredType244510398.Method13483();
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x00012506 File Offset: 0x00010706
		public object Method134252()
		{
			return this._recoveredType244510398.Method13478(-1, true, null);
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x00012516 File Offset: 0x00010716
		public object Method134252(int int_0, bool bool_0)
		{
			return this._recoveredType244510398.Method13478(int_0, bool_0, null);
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x00012526 File Offset: 0x00010726
		public object Method134252(TimeSpan timeSpan_0, bool bool_0)
		{
			return this._recoveredType244510398.Method13478((int)timeSpan_0.TotalMilliseconds, bool_0, null);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0001253D File Offset: 0x0001073D
		public object Method134252(int int_0, bool bool_0, WaitHandle waitHandle_0)
		{
			return this._recoveredType244510398.Method13478(int_0, bool_0, waitHandle_0);
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0001254D File Offset: 0x0001074D
		public object Method134252(TimeSpan timeSpan_0, bool bool_0, WaitHandle waitHandle_0)
		{
			return this._recoveredType244510398.Method13478((int)timeSpan_0.TotalMilliseconds, bool_0, waitHandle_0);
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x00012564 File Offset: 0x00010764
		public object Method134252(out Exception exception_0)
		{
			return this._recoveredType244510398.Method13478(-1, true, null, out exception_0);
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x00012575 File Offset: 0x00010775
		public object Method134252(int int_0, bool bool_0, out Exception exception_0)
		{
			return this._recoveredType244510398.Method13478(int_0, bool_0, null, out exception_0);
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x00012586 File Offset: 0x00010786
		public object Method134252(TimeSpan timeSpan_0, bool bool_0, out Exception exception_0)
		{
			return this._recoveredType244510398.Method13478((int)timeSpan_0.TotalMilliseconds, bool_0, null, out exception_0);
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0001259E File Offset: 0x0001079E
		public object Method134252(int int_0, bool bool_0, WaitHandle waitHandle_0, out Exception exception_0)
		{
			return this._recoveredType244510398.Method13478(int_0, bool_0, waitHandle_0, out exception_0);
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x000125B0 File Offset: 0x000107B0
		public object Method134252(TimeSpan timeSpan_0, bool bool_0, WaitHandle waitHandle_0, out Exception exception_0)
		{
			return this._recoveredType244510398.Method13478((int)timeSpan_0.TotalMilliseconds, bool_0, waitHandle_0, out exception_0);
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x000125C9 File Offset: 0x000107C9
		public bool Method134352()
		{
			return this.Method134352(false);
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x000125D2 File Offset: 0x000107D2
		public bool Method134352(bool bool_0)
		{
			return this._recoveredType244510398.Method13477(bool_0);
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x000125E0 File Offset: 0x000107E0
		public object GetValue10400_13437()
		{
			return this._recoveredType244510398.value2;
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x000125ED File Offset: 0x000107ED
		public GEnum59 Method13438()
		{
			return this._recoveredType244510398.workItemInfo2.GetWorkItemPriority();
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x000125FF File Offset: 0x000107FF
		public object Method13439()
		{
			return this.Method134252();
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00012607 File Offset: 0x00010807
		public object GetException10403_13440()
		{
			return this._recoveredType244510398.exception2;
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x00012614 File Offset: 0x00010814
		public void Method13441(GDelegate55 gdelegate55_0)
		{
			this._recoveredType244510398.Method13485(gdelegate55_0);
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00012622 File Offset: 0x00010822
		public void Method13442(GDelegate55 gdelegate55_0)
		{
			this._recoveredType244510398.Method13486(gdelegate55_0);
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00012630 File Offset: 0x00010830
		public void Method13443(GDelegate55 gdelegate55_0)
		{
			this._recoveredType244510398.Method13487(gdelegate55_0);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x0001263E File Offset: 0x0001083E
		public void Method13444(GDelegate55 gdelegate55_0)
		{
			this._recoveredType244510398.Method13488(gdelegate55_0);
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x0001264C File Offset: 0x0001084C
		public GInterface29 Method13445()
		{
			return this;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x0001264F File Offset: 0x0001084F
		public GInterface31<TResult> Method13446<TResult>()
		{
			return new GClass340<TResult>(this);
		}

		// Token: 0x04000927 RID: 2343
		private readonly GClass351 _recoveredType244510398;
	}
}
