using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security;
using System.Threading;

// Token: 0x0200027C RID: 636
public sealed class GClass364 : GClass362, IDisposable
{
	// Token: 0x0600135B RID: 4955 RVA: 0x00070BDC File Offset: 0x0006EDDC
	public GClass364()
	{
		this.startInfo = new GClass348();
		this.InitializeFromStartInfo();
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x00070C5C File Offset: 0x0006EE5C
	public GClass364(int int_0)
	{
		GClass348 gclass = new GClass348();
		gclass.SetIdleTimeout(int_0);
		this.startInfo = gclass;
		this.InitializeFromStartInfo();
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x00070CE4 File Offset: 0x0006EEE4
	public GClass364(bool bool_0)
	{
		GClass348 gclass = new GClass348();
		gclass.Method7499(bool_0);
		this.startInfo = gclass;
		this.InitializeFromStartInfo();
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x00070D6C File Offset: 0x0006EF6C
	public GClass364(int int_0, int int_1)
	{
		GClass348 gclass = new GClass348();
		gclass.SetIdleTimeout(int_0);
		gclass.SetMaxWorkerThreads(int_1);
		this.startInfo = gclass;
		this.InitializeFromStartInfo();
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x00070DFC File Offset: 0x0006EFFC
	public GClass364(int int_0, int int_1, int int_2)
	{
		GClass348 gclass = new GClass348();
		gclass.SetIdleTimeout(int_0);
		gclass.SetMaxWorkerThreads(int_1);
		gclass.SetMinWorkerThreads(int_2);
		this.startInfo = gclass;
		this.InitializeFromStartInfo();
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x00070E94 File Offset: 0x0006F094
	public GClass364(GClass348 gclass348_0)
	{
		this.startInfo = new GClass348(gclass348_0);
		this.InitializeFromStartInfo();
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x00070F14 File Offset: 0x0006F114
	private void AddThreadInitializationCallback(GDelegate57 gdelegate57_0)
	{
		GDelegate57 gdelegate = this.threadInitialization;
		GDelegate57 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate57 value = (GDelegate57)Delegate.Combine(gdelegate2, gdelegate57_0);
			gdelegate = Interlocked.CompareExchange<GDelegate57>(ref this.threadInitialization, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x00070F4C File Offset: 0x0006F14C
	private void RemoveThreadInitializationCallback(GDelegate57 gdelegate57_0)
	{
		GDelegate57 gdelegate = this.threadInitialization;
		GDelegate57 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate57 value = (GDelegate57)Delegate.Remove(gdelegate2, gdelegate57_0);
			gdelegate = Interlocked.CompareExchange<GDelegate57>(ref this.threadInitialization, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06001363 RID: 4963 RVA: 0x00070F84 File Offset: 0x0006F184
	private void AddThreadTerminationCallback(GDelegate54 gdelegate54_0)
	{
		GDelegate54 gdelegate = this.threadTermination;
		GDelegate54 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate54 value = (GDelegate54)Delegate.Combine(gdelegate2, gdelegate54_0);
			gdelegate = Interlocked.CompareExchange<GDelegate54>(ref this.threadTermination, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x00070FBC File Offset: 0x0006F1BC
	private void RemoveThreadTerminationCallback(GDelegate54 gdelegate54_0)
	{
		GDelegate54 gdelegate = this.threadTermination;
		GDelegate54 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate54 value = (GDelegate54)Delegate.Remove(gdelegate2, gdelegate54_0);
			gdelegate = Interlocked.CompareExchange<GDelegate54>(ref this.threadTermination, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x0001265F File Offset: 0x0001085F
	internal static GClass364.GClass357 GetCurrentWorkerThreadInfo()
	{
		return GClass364.currentWorkerThreadInfo;
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x00012666 File Offset: 0x00010866
	internal static void SetCurrentWorkerThreadInfo(GClass364.GClass357 gclass357_0)
	{
		GClass364.currentWorkerThreadInfo = gclass357_0;
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x00070FF4 File Offset: 0x0006F1F4
	private void InitializeFromStartInfo()
	{
		base.SetName(this.startInfo.GetText7312_9337());
		this.ValidateStartInfo();
		this.isSuspended = this.startInfo.GetFlag5792_7498();
		if (this.startInfo.GetText7309_9339() != null)
		{
			try
			{
				this.performanceCounters = new GClass343(this.startInfo.GetText7309_9339());
			}
			catch (Exception)
			{
				this.performanceCounters = GClass341.GetRecoveredType04451947_2474();
			}
		}
		if (this.startInfo.GetFlag7311_9341())
		{
			this.localPerformanceCounters = new GClass350();
		}
		if (!this.isSuspended)
		{
			this.EnsureMinimumThreads();
		}
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x00071094 File Offset: 0x0006F294
	private void EnsureMinimumThreads()
	{
		int num = Math.Max(this.workItemsQueue.GetWorkItemsCount(), this.startInfo.GetMinWorkerThreads());
		num = Math.Min(num, this.startInfo.GetMaxWorkerThreads());
		num -= this.workerThreads.Method11338();
		if (num > 0)
		{
			this.StartWorkerThreads(num);
		}
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x000710E8 File Offset: 0x0006F2E8
	private void ValidateStartInfo()
	{
		if (this.startInfo.GetMinWorkerThreads() < 0)
		{
			throw new ArgumentOutOfRangeException("MinWorkerThreads", "MinWorkerThreads cannot be negative");
		}
		if (this.startInfo.GetMaxWorkerThreads() <= 0)
		{
			throw new ArgumentOutOfRangeException("MaxWorkerThreads", "MaxWorkerThreads must be greater than zero");
		}
		if (this.startInfo.GetMinWorkerThreads() > this.startInfo.GetMaxWorkerThreads())
		{
			throw new ArgumentOutOfRangeException("MinWorkerThreads, maxWorkerThreads", "MaxWorkerThreads must be greater or equal to MinWorkerThreads");
		}
		int? nullable7314_ = this.startInfo.GetNullable7314_9345();
		if (nullable7314_.GetValueOrDefault() < 0 & nullable7314_ != null)
		{
			throw new ArgumentOutOfRangeException("MaxQueueLength", "MaxQueueLength must be >= 0 or null (for unbounded)");
		}
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x0001266E File Offset: 0x0001086E
	private static void ThrowIfMulticastDelegate(Delegate delegate_0)
	{
		if (delegate_0.GetInvocationList().Length > 1)
		{
			throw new NotSupportedException("SmartThreadPool doesn't support delegates chains");
		}
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x00012686 File Offset: 0x00010886
	private GClass351 DequeueWorkItem()
	{
		return this.workItemsQueue.DequeueWorkItem(this.startInfo.GetIdleTimeout(), this.shutdownEvent);
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x0007118C File Offset: 0x0006F38C
	internal override void Enqueue(GClass351 gclass351_0)
	{
		this.OnWorkItemQueued();
		gclass351_0.SetRecoveredType089410412_13460(this.cancellation);
		this.workItemsQueue.EnqueueWorkItem(gclass351_0);
		gclass351_0.Method13476();
		if (this.currentWorkItemsCount > this.workerThreads.Method11338())
		{
			this.StartWorkerThreads(1);
		}
	}

	// Token: 0x0600136D RID: 4973 RVA: 0x000711DC File Offset: 0x0006F3DC
	private void OnWorkItemQueued()
	{
		this.performanceCounters.Method8127((long)this.workItemsQueue.GetWorkItemsCount(), (long)this.workItemsExecuted);
		this.localPerformanceCounters.Method8127((long)this.workItemsQueue.GetWorkItemsCount(), (long)this.workItemsExecuted);
		if (Interlocked.Increment(ref this.currentWorkItemsCount) == 1)
		{
			base.SetFlag2902_3661(false);
			this.idleEvent.Reset();
		}
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x00071248 File Offset: 0x0006F448
	private void OnWorkItemCompleted()
	{
		if (Interlocked.Decrement(ref this.currentWorkItemsCount) == 0)
		{
			base.SetFlag2902_3661(true);
			this.idleEvent.Set();
		}
		Interlocked.Increment(ref this.workItemsExecuted);
		if (!this.isShuttingDown)
		{
			this.performanceCounters.Method8127((long)this.workItemsQueue.GetWorkItemsCount(), (long)this.workItemsExecuted);
			this.localPerformanceCounters.Method8127((long)this.workItemsQueue.GetWorkItemsCount(), (long)this.workItemsExecuted);
		}
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x000126A4 File Offset: 0x000108A4
	internal void RegisterWorkItemsGroup(GInterface28 ginterface28_0)
	{
		this.workItemsGroups[ginterface28_0] = ginterface28_0;
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x000126B3 File Offset: 0x000108B3
	internal void UnregisterWorkItemsGroup(GInterface28 ginterface28_0)
	{
		if (this.workItemsGroups.Method11339(ginterface28_0))
		{
			this.workItemsGroups.Method11340(ginterface28_0);
		}
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x000712C8 File Offset: 0x0006F4C8
	private void OnWorkerThreadExit()
	{
		if (this.workerThreads.Method11339(Thread.CurrentThread))
		{
			this.workerThreads.Method11340(Thread.CurrentThread);
			this.performanceCounters.Method8126((long)this.workerThreads.Method11338(), (long)this.inUseThreads);
			this.localPerformanceCounters.Method8126((long)this.workerThreads.Method11338(), (long)this.inUseThreads);
		}
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x00071334 File Offset: 0x0006F534
	private void StartWorkerThreads(int int_0)
	{
		if (this.isSuspended)
		{
			return;
		}
		object value9006_ = this.workerThreads.GetValue9006_11341();
		lock (value9006_)
		{
			if (!this.isShuttingDown)
			{
				for (int i = 0; i < int_0; i++)
				{
					if (this.workerThreads.Method11338() >= this.startInfo.GetMaxWorkerThreads())
					{
						break;
					}
					Thread thread = (this.startInfo.GetNullable7313_9350() != null) ? new Thread(new ThreadStart(this.WorkerThreadMain), this.startInfo.GetNullable7313_9350().Value) : new Thread(new ThreadStart(this.WorkerThreadMain));
					thread.Name = "STP " + base.GetName() + " Thread #" + this.threadCounter.ToString();
					thread.IsBackground = this.startInfo.GetFlag7310_9343();
					if (this.startInfo.GetApartmentState7315_9348() != ApartmentState.Unknown)
					{
						thread.SetApartmentState(this.startInfo.GetApartmentState7315_9348());
					}
					thread.Priority = this.startInfo.GetThreadPriority();
					thread.Start();
					this.threadCounter++;
					this.workerThreads[thread] = new GClass364.GClass357(this);
					this.performanceCounters.Method8126((long)this.workerThreads.Method11338(), (long)this.inUseThreads);
					this.localPerformanceCounters.Method8126((long)this.workerThreads.Method11338(), (long)this.inUseThreads);
				}
			}
		}
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x000714DC File Offset: 0x0006F6DC
	private void WorkerThreadMain()
	{
		GClass364.SetCurrentWorkerThreadInfo(this.workerThreads[Thread.CurrentThread]);
		this.RunThreadInitialization();
		try
		{
			bool flag = false;
			while (!this.isShuttingDown)
			{
				GClass364.GetCurrentWorkerThreadInfo().UpdateLastActiveTime();
				if (this.workerThreads.Method11338() > this.startInfo.GetMaxWorkerThreads())
				{
					object value9006_ = this.workerThreads.GetValue9006_11341();
					lock (value9006_)
					{
						if (this.workerThreads.Method11338() > this.startInfo.GetMaxWorkerThreads())
						{
							this.OnWorkerThreadExit();
							break;
						}
					}
				}
				GClass351 gclass = this.DequeueWorkItem();
				GClass364.GetCurrentWorkerThreadInfo().UpdateLastActiveTime();
				if (gclass == null && this.workerThreads.Method11338() > this.startInfo.GetMinWorkerThreads())
				{
					object value9006_ = this.workerThreads.GetValue9006_11341();
					lock (value9006_)
					{
						if (this.workerThreads.Method11338() > this.startInfo.GetMinWorkerThreads())
						{
							this.OnWorkerThreadExit();
							break;
						}
					}
				}
				if (gclass != null)
				{
					try
					{
						flag = false;
						GClass364.GetCurrentWorkerThreadInfo().SetCurrentWorkItem(gclass);
						if (gclass.Method13461())
						{
							int num = Interlocked.Increment(ref this.inUseThreads);
							this.performanceCounters.Method8126((long)this.workerThreads.Method11338(), (long)num);
							this.localPerformanceCounters.Method8126((long)this.workerThreads.Method11338(), (long)num);
							flag = true;
							gclass.Method13464();
							this.ExecuteWorkItem(gclass);
						}
					}
					catch (Exception ex)
					{
						ex.GetHashCode();
					}
					finally
					{
						gclass.Method13489();
						GClass364.GetCurrentWorkerThreadInfo().SetCurrentWorkItem(null);
						if (flag)
						{
							int num2 = Interlocked.Decrement(ref this.inUseThreads);
							this.performanceCounters.Method8126((long)this.workerThreads.Method11338(), (long)num2);
							this.localPerformanceCounters.Method8126((long)this.workerThreads.Method11338(), (long)num2);
						}
						gclass.Method13463();
						this.OnWorkItemCompleted();
					}
				}
			}
		}
		catch (ThreadAbortException ex2)
		{
			ex2.GetHashCode();
			Thread.ResetAbort();
		}
		catch (Exception)
		{
		}
		finally
		{
			this.OnWorkerThreadExit();
			this.RunThreadTermination();
		}
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x00071794 File Offset: 0x0006F994
	private void ExecuteWorkItem(GClass351 gclass351_0)
	{
		this.performanceCounters.Method8128(gclass351_0.Method13452());
		this.localPerformanceCounters.Method8128(gclass351_0.Method13452());
		try
		{
			gclass351_0.Method13462();
		}
		finally
		{
			this.performanceCounters.Method8129(gclass351_0.Method13453());
			this.localPerformanceCounters.Method8129(gclass351_0.Method13453());
		}
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x000126CF File Offset: 0x000108CF
	private void ThrowIfCalledFromOwnWorkerThread()
	{
		if (GClass364.GetCurrentWorkerThreadInfo() != null && GClass364.GetCurrentWorkerThreadInfo().GetPool() == this)
		{
			throw new NotSupportedException("WaitForIdle cannot be called from a thread on its SmartThreadPool, it causes a deadlock");
		}
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x00071800 File Offset: 0x0006FA00
	internal static void CheckWaitForGroupDeadlock(GInterface28 ginterface28_0)
	{
		if (GClass364.GetCurrentWorkerThreadInfo() != null)
		{
			GClass351 currentWorkItem = GClass364.GetCurrentWorkerThreadInfo().GetCurrentWorkItem();
			GClass364.CheckWaitForItemDeadlock(ginterface28_0, currentWorkItem);
			if (ginterface28_0 != null && currentWorkItem != null && GClass364.GetCurrentWorkerThreadInfo().GetCurrentWorkItem().Method13456(ginterface28_0))
			{
				throw new NotSupportedException("WaitForIdle cannot be called from a thread on its SmartThreadPool, it causes a deadlock");
			}
		}
	}

	// Token: 0x06001377 RID: 4983 RVA: 0x000126F0 File Offset: 0x000108F0
	private static void CheckWaitForItemDeadlock(GInterface28 ginterface28_0, GClass351 gclass351_0)
	{
		if (ginterface28_0 != null && gclass351_0 != null && gclass351_0.Method13456(ginterface28_0))
		{
			throw new NotSupportedException("WaitForIdle cannot be called from a thread on its SmartThreadPool, it causes a deadlock");
		}
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x0001270C File Offset: 0x0001090C
	public void Method4890()
	{
		this.Method4890(true, 0);
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x00012716 File Offset: 0x00010916
	public void Method4890(bool bool_0, TimeSpan timeSpan_0)
	{
		this.Method4890(bool_0, (int)timeSpan_0.TotalMilliseconds);
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x0007184C File Offset: 0x0006FA4C
	public void Method4890(bool bool_0, int int_0)
	{
		this.ThrowIfDisposed();
		GInterface36 ginterface = this.performanceCounters;
		if (GClass341.GetRecoveredType04451947_2474() != this.performanceCounters)
		{
			this.performanceCounters = GClass341.GetRecoveredType04451947_2474();
			ginterface.Dispose();
		}
		object value9006_ = this.workerThreads.GetValue9006_11341();
		Thread[] array;
		lock (value9006_)
		{
			this.workItemsQueue.Dispose();
			this.isShuttingDown = true;
			this.shutdownEvent.Set();
			array = new Thread[this.workerThreads.Method11338()];
			this.workerThreads.Method11342().CopyTo(array, 0);
		}
		int num = int_0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool flag2 = -1 == int_0;
		bool flag3 = false;
		Thread[] array2 = array;
		int i = 0;
		while (i < array2.Length)
		{
			Thread thread = array2[i];
			if (flag2 || num >= 0)
			{
				if (thread.Join(num))
				{
					if (!flag2)
					{
						num = int_0 - (int)stopwatch.ElapsedMilliseconds;
					}
					i++;
					continue;
				}
				flag3 = true;
			}
			else
			{
				flag3 = true;
			}
			IL_EB:
			if (!flag3 || !bool_0)
			{
				return;
			}
			foreach (Thread thread2 in array)
			{
				if (thread2 != null && thread2.IsAlive)
				{
					try
					{
						thread2.Abort();
					}
					catch (SecurityException ex)
					{
						ex.GetHashCode();
					}
					catch (ThreadStateException ex2)
					{
						ex2.GetHashCode();
					}
				}
			}
			return;
		}
		goto IL_EB;
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x00012727 File Offset: 0x00010927
	public static bool Method4893(GInterface34[] ginterface34_0)
	{
		return GClass364.Method4893(ginterface34_0, -1, true);
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x00012731 File Offset: 0x00010931
	public static bool Method4893(GInterface34[] ginterface34_0, TimeSpan timeSpan_0, bool bool_0)
	{
		return GClass364.Method4893(ginterface34_0, (int)timeSpan_0.TotalMilliseconds, bool_0);
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x00012742 File Offset: 0x00010942
	public static bool Method4893(GInterface34[] ginterface34_0, TimeSpan timeSpan_0, bool bool_0, WaitHandle waitHandle_0)
	{
		return GClass364.Method4893(ginterface34_0, (int)timeSpan_0.TotalMilliseconds, bool_0, waitHandle_0);
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x00012754 File Offset: 0x00010954
	public static bool Method4893(GInterface34[] ginterface34_0, int int_0, bool bool_0)
	{
		return GClass351.Method13469(ginterface34_0, int_0, bool_0, null);
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x0001275F File Offset: 0x0001095F
	public static bool Method4893(GInterface34[] ginterface34_0, int int_0, bool bool_0, WaitHandle waitHandle_0)
	{
		return GClass351.Method13469(ginterface34_0, int_0, bool_0, waitHandle_0);
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x0001276A File Offset: 0x0001096A
	public static int Method4898(GInterface34[] ginterface34_0)
	{
		return GClass364.Method4898(ginterface34_0, -1, true);
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x00012774 File Offset: 0x00010974
	public static int Method4898(GInterface34[] ginterface34_0, TimeSpan timeSpan_0, bool bool_0)
	{
		return GClass364.Method4898(ginterface34_0, (int)timeSpan_0.TotalMilliseconds, bool_0);
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x00012785 File Offset: 0x00010985
	public static int Method4898(GInterface34[] ginterface34_0, TimeSpan timeSpan_0, bool bool_0, WaitHandle waitHandle_0)
	{
		return GClass364.Method4898(ginterface34_0, (int)timeSpan_0.TotalMilliseconds, bool_0, waitHandle_0);
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x00012797 File Offset: 0x00010997
	public static int Method4898(GInterface34[] ginterface34_0, int int_0, bool bool_0)
	{
		return GClass351.Method13470(ginterface34_0, int_0, bool_0, null);
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x000127A2 File Offset: 0x000109A2
	public static int Method4898(GInterface34[] ginterface34_0, int int_0, bool bool_0, WaitHandle waitHandle_0)
	{
		return GClass351.Method13470(ginterface34_0, int_0, bool_0, waitHandle_0);
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x000127AD File Offset: 0x000109AD
	public GInterface28 Method4903(int int_0)
	{
		return new GClass363(this, int_0, this.startInfo);
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x000127BC File Offset: 0x000109BC
	public GInterface28 Method4903(int int_0, GClass347 gclass347_0)
	{
		return new GClass363(this, int_0, gclass347_0);
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x000719B8 File Offset: 0x0006FBB8
	private void RunThreadInitialization()
	{
		if (this.threadInitialization == null)
		{
			return;
		}
		foreach (GDelegate57 gdelegate in this.threadInitialization.GetInvocationList())
		{
			try
			{
				gdelegate();
			}
			catch (Exception ex)
			{
				ex.GetHashCode();
				throw;
			}
		}
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x00071A14 File Offset: 0x0006FC14
	private void RunThreadTermination()
	{
		if (this.threadTermination == null)
		{
			return;
		}
		foreach (GDelegate54 gdelegate in this.threadTermination.GetInvocationList())
		{
			try
			{
				gdelegate();
			}
			catch (Exception ex)
			{
				ex.GetHashCode();
				throw;
			}
		}
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x000127C6 File Offset: 0x000109C6
	public void AddThreadInitializationHandler(GDelegate57 gdelegate57_0)
	{
		this.AddThreadInitializationCallback(gdelegate57_0);
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x000127CF File Offset: 0x000109CF
	public void RemoveThreadInitializationHandler(GDelegate57 gdelegate57_0)
	{
		this.RemoveThreadInitializationCallback(gdelegate57_0);
	}

	// Token: 0x0600138B RID: 5003 RVA: 0x000127D8 File Offset: 0x000109D8
	public void AddThreadTerminationHandler(GDelegate54 gdelegate54_0)
	{
		this.AddThreadTerminationCallback(gdelegate54_0);
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x000127E1 File Offset: 0x000109E1
	public void RemoveThreadTerminationHandler(GDelegate54 gdelegate54_0)
	{
		this.RemoveThreadTerminationCallback(gdelegate54_0);
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x00071A70 File Offset: 0x0006FC70
	internal void CancelRunningWorkItemsOfGroup(GClass363 gclass363_0)
	{
		foreach (GClass364.GClass357 gclass in this.workerThreads.Method11343())
		{
			GClass351 currentWorkItem = gclass.GetCurrentWorkItem();
			if (currentWorkItem != null && currentWorkItem.Method13456(gclass363_0) && !currentWorkItem.Method13483())
			{
				gclass.GetCurrentWorkItem().GetRecoveredType244710407_13468().Method134352(true);
			}
		}
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x00071AF0 File Offset: 0x0006FCF0
	private void ThrowIfQueueFull()
	{
		int? nullable7314_ = this.startInfo.GetNullable7314_9345();
		if (nullable7314_ != null)
		{
			int num = this.currentWorkItemsCount;
			int? num2 = nullable7314_ + this.GetMaxThreads();
			if (num >= num2.GetValueOrDefault() & num2 != null)
			{
				string str = "Queue is at its maximum (";
				num2 = nullable7314_;
				throw new GException10(str + num2.ToString() + ")");
			}
		}
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x000127EA File Offset: 0x000109EA
	public int GetMinThreads()
	{
		this.ThrowIfDisposed();
		return this.startInfo.GetMinWorkerThreads();
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x000127FD File Offset: 0x000109FD
	public void SetMinThreads(int int_0)
	{
		if (this.startInfo.GetMaxWorkerThreads() < int_0)
		{
			this.startInfo.SetMaxWorkerThreads(int_0);
		}
		this.startInfo.SetMinWorkerThreads(int_0);
		this.EnsureMinimumThreads();
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x0001282B File Offset: 0x00010A2B
	public int GetMaxThreads()
	{
		this.ThrowIfDisposed();
		return this.startInfo.GetMaxWorkerThreads();
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x0001283E File Offset: 0x00010A3E
	public void SetMaxThreads(int int_0)
	{
		if (this.startInfo.GetMinWorkerThreads() > int_0)
		{
			this.startInfo.SetMinWorkerThreads(int_0);
		}
		this.startInfo.SetMaxWorkerThreads(int_0);
		this.EnsureMinimumThreads();
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x0001286C File Offset: 0x00010A6C
	public int? GetMaxQueueLength()
	{
		this.ThrowIfDisposed();
		return this.startInfo.GetNullable7314_9345();
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x0001287F File Offset: 0x00010A7F
	public void SetMaxQueueLength(int? nullable_0)
	{
		this.startInfo.Method9346(nullable_0);
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x0001288D File Offset: 0x00010A8D
	public int GetActiveThreads()
	{
		this.ThrowIfDisposed();
		return this.workerThreads.Method11338();
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x000128A0 File Offset: 0x00010AA0
	public int GetCurrentWorkItemsCount()
	{
		this.ThrowIfDisposed();
		return this.currentWorkItemsCount;
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x000128B0 File Offset: 0x00010AB0
	public static bool IsCurrentWorkItemCanceled()
	{
		return GClass364.GetCurrentWorkerThreadInfo().GetCurrentWorkItem().Method13483();
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x000128C1 File Offset: 0x00010AC1
	public static void AbortIfCurrentWorkItemCanceled()
	{
		if (GClass364.IsCurrentWorkItemCanceled())
		{
			Thread.CurrentThread.Abort();
		}
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x000128D4 File Offset: 0x00010AD4
	public GClass348 GetStartInfo()
	{
		return this.startInfo.Method9347();
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x000128E1 File Offset: 0x00010AE1
	public bool GetIsShuttingDown()
	{
		return this.isShuttingDown;
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x000128E9 File Offset: 0x00010AE9
	public GInterface33 GetLocalPerformanceCounters()
	{
		return (GInterface33)this.localPerformanceCounters;
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x00071B84 File Offset: 0x0006FD84
	public void Dispose()
	{
		if (!this.isDisposed)
		{
			if (!this.isShuttingDown)
			{
				this.Method4890();
			}
			if (this.shutdownEvent != null)
			{
				this.shutdownEvent.Close();
				this.shutdownEvent = null;
			}
			this.workerThreads.Method11344();
			if (this.idleEvent != null)
			{
				this.idleEvent.Close();
				this.idleEvent = null;
			}
			this.isDisposed = true;
		}
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x000128F6 File Offset: 0x00010AF6
	private void ThrowIfDisposed()
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException(base.GetType().ToString(), "The SmartThreadPool has been shutdown");
		}
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x00012916 File Offset: 0x00010B16
	public override int GetNumber6509_8337()
	{
		return this.GetMaxThreads();
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x0001291E File Offset: 0x00010B1E
	public override void Method8338(int int_0)
	{
		this.SetMaxThreads(int_0);
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x00012927 File Offset: 0x00010B27
	public override int GetNumber6512_8339()
	{
		this.ThrowIfDisposed();
		return this.inUseThreads;
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x00012935 File Offset: 0x00010B35
	public override int Method8340()
	{
		this.ThrowIfDisposed();
		return this.workItemsQueue.GetWorkItemsCount();
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x00012948 File Offset: 0x00010B48
	public override object[] Method8341()
	{
		return this.workItemsQueue.Method8371();
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x000128D4 File Offset: 0x00010AD4
	public override GClass347 GetRecoveredType12856513_8342()
	{
		return this.startInfo.Method9347();
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x00071BF0 File Offset: 0x0006FDF0
	public override void Method8343()
	{
		if (!this.isSuspended)
		{
			return;
		}
		this.isSuspended = false;
		foreach (object obj in ((IEnumerable)this.workItemsGroups.Method11343()))
		{
			((GClass363)obj).Method8349();
		}
		this.EnsureMinimumThreads();
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x00071C64 File Offset: 0x0006FE64
	public override void Method8344(bool bool_0)
	{
		this.cancellation.SetIsCanceled(true);
		this.cancellation = new GClass336();
		foreach (object obj in ((IEnumerable)this.workItemsGroups.Method11343()))
		{
			((GClass363)obj).Method8344(bool_0);
		}
		if (!bool_0)
		{
			return;
		}
		foreach (GClass364.GClass357 gclass in this.workerThreads.Method11343())
		{
			GClass351 currentWorkItem = gclass.GetCurrentWorkItem();
			if (currentWorkItem != null && gclass.GetPool() == this && !currentWorkItem.Method13483())
			{
				gclass.GetCurrentWorkItem().GetRecoveredType244710407_13468().Method134352(true);
			}
		}
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x00012955 File Offset: 0x00010B55
	public override bool Method8345(int int_0)
	{
		this.ThrowIfCalledFromOwnWorkerThread();
		return GClass359.WaitOne(this.idleEvent, int_0, false);
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x0001296A File Offset: 0x00010B6A
	public override void Method8346(GDelegate52 gdelegate52_0)
	{
		throw new NotImplementedException("This event is not implemented in the SmartThreadPool class. Please create a WorkItemsGroup in order to use this feature.");
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x0001296A File Offset: 0x00010B6A
	public override void Method8347(GDelegate52 gdelegate52_0)
	{
		throw new NotImplementedException("This event is not implemented in the SmartThreadPool class. Please create a WorkItemsGroup in order to use this feature.");
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x00012976 File Offset: 0x00010B76
	internal override void OnBeforeEnqueue()
	{
		this.ThrowIfDisposed();
		this.ThrowIfQueueFull();
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x00071D50 File Offset: 0x0006FF50
	public void Method4939(IEnumerable<Action> ienumerable_0)
	{
		GClass347 gclass = new GClass347();
		gclass.Method7499(true);
		GClass347 gclass347_ = gclass;
		GInterface28 ginterface = this.Method4903(int.MaxValue, gclass347_);
		foreach (Action action_ in ienumerable_0)
		{
			ginterface.Method36622(action_, (GEnum59)2);
		}
		ginterface.Method8343();
		ginterface.Method8345();
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x00012984 File Offset: 0x00010B84
	public void Method4939(Action[] action_0)
	{
		this.Method4939(action_0);
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x00071DC4 File Offset: 0x0006FFC4
	public int Method4941(IEnumerable<Action> ienumerable_0)
	{
		GClass364.GClass353 gclass = new GClass364.GClass353();
		GClass347 gclass2 = new GClass347();
		gclass2.Method7499(true);
		GClass347 gclass347_ = gclass2;
		GInterface28 ginterface = this.Method4903(int.MaxValue, gclass347_);
		gclass.manualResetEvent = new ManualResetEvent(false);
		gclass.completionIndex = new GClass364.GClass355();
		int num = 0;
		foreach (Action action in ienumerable_0)
		{
			ginterface.Method36622(new Action(new GClass364.GClass354
			{
				invokeState = gclass,
				action = action,
				number = num
			}.ExecuteAndSignal), (GEnum59)2);
			num++;
		}
		ginterface.Method8343();
		gclass.manualResetEvent.WaitOne();
		return gclass.completionIndex.number;
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x0001298D File Offset: 0x00010B8D
	public int Method4941(Action[] action_0)
	{
		return this.Method4941(action_0);
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x00071E9C File Offset: 0x0007009C
	public void Method4943<T>(T gparam_0, IEnumerable<Action<T>> ienumerable_0)
	{
		GClass364.GClass356<T> gclass = new GClass364.GClass356<T>();
		gclass._item3834 = gparam_0;
		GClass347 gclass2 = new GClass347();
		gclass2.Method7499(true);
		GClass347 gclass347_ = gclass2;
		GInterface28 ginterface = this.Method4903(1, gclass347_);
		foreach (Action<T> action in ienumerable_0)
		{
			ginterface.Method36622(new Action(new GClass364.GClass358<T>
			{
				_recoveredType08743840 = gclass,
				_action3839 = action
			}.Method4866), (GEnum59)2);
		}
		ginterface.Method8343();
		ginterface.Method8345();
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x00012996 File Offset: 0x00010B96
	public void Method4943<T>(T gparam_0, Action<T>[] action_0)
	{
		this.Method4943<T>(gparam_0, action_0);
	}

	// Token: 0x04000928 RID: 2344
	public static readonly GDelegate53 _recoveredType18073841;

	// Token: 0x04000929 RID: 2345
	public static readonly string text;

	// Token: 0x0400092A RID: 2346
	public static readonly int? nullable2;

	// Token: 0x0400092B RID: 2347
	public static readonly int? nullable3;

	// Token: 0x0400092C RID: 2348
	private readonly GClass23<Thread, GClass364.GClass357> workerThreads = new GClass23<Thread, GClass364.GClass357>();

	// Token: 0x0400092D RID: 2349
	private readonly GClass375 workItemsQueue = new GClass375();

	// Token: 0x0400092E RID: 2350
	private int workItemsExecuted;

	// Token: 0x0400092F RID: 2351
	private int inUseThreads;

	// Token: 0x04000930 RID: 2352
	private GClass348 startInfo;

	// Token: 0x04000931 RID: 2353
	private volatile int currentWorkItemsCount;

	// Token: 0x04000932 RID: 2354
	private ManualResetEvent idleEvent = GClass349.Method8117(true);

	// Token: 0x04000933 RID: 2355
	private ManualResetEvent shutdownEvent = GClass349.Method8117(false);

	// Token: 0x04000934 RID: 2356
	private bool isSuspended;

	// Token: 0x04000935 RID: 2357
	private bool isShuttingDown;

	// Token: 0x04000936 RID: 2358
	private int threadCounter;

	// Token: 0x04000937 RID: 2359
	private bool isDisposed;

	// Token: 0x04000938 RID: 2360
	private readonly GClass23<GInterface28, GInterface28> workItemsGroups = new GClass23<GInterface28, GInterface28>();

	// Token: 0x04000939 RID: 2361
	private GClass336 cancellation = new GClass336();

	// Token: 0x0400093A RID: 2362
	private GInterface36 performanceCounters = GClass341.GetRecoveredType04451947_2474();

	// Token: 0x0400093B RID: 2363
	private GInterface36 localPerformanceCounters = GClass341.GetRecoveredType04451947_2474();

	// Token: 0x0400093C RID: 2364
	[ThreadStatic]
	private static GClass364.GClass357 currentWorkerThreadInfo;

	// Token: 0x0400093D RID: 2365
	private GDelegate57 threadInitialization;

	// Token: 0x0400093E RID: 2366
	private GDelegate54 threadTermination;

	// Token: 0x0200027D RID: 637
	public sealed class GClass353
	{
		// Token: 0x0400093F RID: 2367
		public GClass364.GClass355 completionIndex;

		// Token: 0x04000940 RID: 2368
		public ManualResetEvent manualResetEvent;
	}

	// Token: 0x0200027E RID: 638
	public sealed class GClass354
	{
		// Token: 0x060013B1 RID: 5041 RVA: 0x000129A0 File Offset: 0x00010BA0
		internal void ExecuteAndSignal()
		{
			this.action();
			Interlocked.CompareExchange(ref this.invokeState.completionIndex.number, this.number, -1);
			this.invokeState.manualResetEvent.Set();
		}

		// Token: 0x04000941 RID: 2369
		public Action action;

		// Token: 0x04000942 RID: 2370
		public int number;

		// Token: 0x04000943 RID: 2371
		public GClass364.GClass353 invokeState;
	}

	// Token: 0x0200027F RID: 639
	public sealed class GClass355
	{
		// Token: 0x04000944 RID: 2372
		public int number = -1;
	}

	// Token: 0x02000280 RID: 640
	public sealed class GClass356<TItem>
	{
		// Token: 0x04000945 RID: 2373
		public TItem _item3834;
	}

	// Token: 0x02000281 RID: 641
	public sealed class GClass357
	{
		// Token: 0x060013B5 RID: 5045 RVA: 0x000129EA File Offset: 0x00010BEA
		public GClass357(GClass364 gclass364_0)
		{
			this.pool = gclass364_0;
			this.creationTime = DateTime.UtcNow;
			this.lastActiveTime = DateTime.MinValue;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00012A0F File Offset: 0x00010C0F
		public GClass351 GetCurrentWorkItem()
		{
			return this.currentWorkItem;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00012A17 File Offset: 0x00010C17
		public void SetCurrentWorkItem(GClass351 gclass351_0)
		{
			this.currentWorkItem = gclass351_0;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x00012A20 File Offset: 0x00010C20
		public GClass364 GetPool()
		{
			return this.pool;
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00012A28 File Offset: 0x00010C28
		public void UpdateLastActiveTime()
		{
			this.lastActiveTime = DateTime.UtcNow;
		}

		// Token: 0x04000946 RID: 2374
		private readonly DateTime creationTime;

		// Token: 0x04000947 RID: 2375
		private DateTime lastActiveTime;

		// Token: 0x04000948 RID: 2376
		private readonly GClass364 pool;

		// Token: 0x04000949 RID: 2377
		private GClass351 currentWorkItem;
	}

	// Token: 0x02000282 RID: 642
	public sealed class GClass358<TItem>
	{
		// Token: 0x060013BA RID: 5050 RVA: 0x00012A35 File Offset: 0x00010C35
		internal void Method4866()
		{
			this._action3839(this._recoveredType08743840._item3834);
		}

		// Token: 0x0400094A RID: 2378
		public Action<TItem> _action3839;

		// Token: 0x0400094B RID: 2379
		public GClass364.GClass356<TItem> _recoveredType08743840;
	}
}
