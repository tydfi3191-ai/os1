using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000B28 RID: 2856
[ComVisible(false)]
public static class GClass1468
{
	// Token: 0x06004F1C RID: 20252 RVA: 0x001FACE8 File Offset: 0x001F8EE8
	static GClass1468()
	{
		try
		{
			GClass1468.streamWriter_0 = new StreamWriter(new FileStream("lockLog.txt", FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read));
			GClass1468.streamWriter_0.BaseStream.Position = GClass1468.streamWriter_0.BaseStream.Length;
			GClass1468.bool_0 = true;
		}
		catch
		{
			GClass1468.bool_0 = false;
		}
	}

	// Token: 0x06004F1D RID: 20253 RVA: 0x001FAD60 File Offset: 0x001F8F60
	private static void smethod_0(object object_1)
	{
		GClass1468.GClass1471 gclass = null;
		try
		{
			object obj = GClass1468.object_0;
			lock (obj)
			{
				if (!GClass1468.dictionary_0.TryGetValue(object_1, out gclass) || gclass == null)
				{
					gclass = (GClass1468.dictionary_0[object_1] = new GClass1468.GClass1471(object_1));
					gclass.thread_0 = Thread.CurrentThread;
				}
				if (gclass.thread_0 != Thread.CurrentThread)
				{
					gclass.list_0.Add(Thread.CurrentThread);
					GClass1468.smethod_2(gclass);
				}
			}
			Monitor.Enter(object_1);
		}
		finally
		{
			object obj = GClass1468.object_0;
			lock (obj)
			{
				if (gclass != null)
				{
					gclass.list_0.Remove(Thread.CurrentThread);
				}
			}
		}
	}

	// Token: 0x06004F1E RID: 20254 RVA: 0x001FAE44 File Offset: 0x001F9044
	private static void smethod_1(object object_1)
	{
		object obj = GClass1468.object_0;
		lock (obj)
		{
			GClass1468.GClass1471 gclass;
			if (!GClass1468.dictionary_0.TryGetValue(object_1, out gclass))
			{
				return;
			}
			if (gclass.list_0.Count == 0)
			{
				GClass1468.dictionary_0.Remove(object_1);
			}
		}
		Monitor.Exit(object_1);
	}

	// Token: 0x06004F1F RID: 20255 RVA: 0x001FAEB0 File Offset: 0x001F90B0
	private static void smethod_2(GClass1468.GClass1471 gclass1471_0)
	{
		if (gclass1471_0.bool_0)
		{
			return;
		}
		List<Thread> list = new List<Thread>();
		int index = 0;
		int num = 0;
		if (!GClass1468.smethod_4(gclass1471_0, list, ref index, ref num))
		{
			return;
		}
		gclass1471_0.bool_0 = true;
		if (GClass1468.bool_0)
		{
			GClass1468.streamWriter_0.WriteLine("Deadlock detected!");
			int num2 = 1;
			while (index++ < num)
			{
				StackTrace stackTrace = GClass1468.smethod_3(list[index]);
				GClass1468.streamWriter_0.WriteLine("\tStackTrace{0}:\n{1}", num2++, (stackTrace == null) ? string.Empty : stackTrace.ToString().Trim(new char[]
				{
					'\r',
					'\n'
				}).Replace("   ", "\t\t"));
			}
			GClass1468.streamWriter_0.WriteLine();
			GClass1468.streamWriter_0.Flush();
		}
	}

	// Token: 0x06004F20 RID: 20256 RVA: 0x001FAF7C File Offset: 0x001F917C
	private static StackTrace smethod_3(Thread thread_0)
	{
		GClass1468.GClass1470 gclass = new GClass1468.GClass1470();
		gclass.thread_0 = thread_0;
		gclass.manualResetEvent_0 = new ManualResetEvent(false);
		StackTrace result;
		try
		{
			gclass.manualResetEvent_1 = new ManualResetEvent(false);
			try
			{
				Thread thread = new Thread(new ThreadStart(gclass.method_0));
				try
				{
					thread.Start();
					gclass.manualResetEvent_0.WaitOne();
					gclass.thread_0.Suspend();
					StackTrace stackTrace = null;
					try
					{
						stackTrace = new StackTrace(gclass.thread_0, true);
					}
					catch (ThreadStateException)
					{
					}
					try
					{
						gclass.thread_0.Resume();
					}
					catch (ThreadStateException)
					{
					}
					result = stackTrace;
				}
				finally
				{
					gclass.manualResetEvent_1.Set();
					thread.Join();
				}
			}
			finally
			{
				if (gclass.manualResetEvent_1 != null)
				{
					((IDisposable)gclass.manualResetEvent_1).Dispose();
				}
			}
		}
		finally
		{
			if (gclass.manualResetEvent_0 != null)
			{
				((IDisposable)gclass.manualResetEvent_0).Dispose();
			}
		}
		return result;
	}

	// Token: 0x06004F21 RID: 20257 RVA: 0x001FB084 File Offset: 0x001F9284
	private static bool smethod_4(GClass1468.GClass1471 gclass1471_0, List<Thread> list_0, ref int int_0, ref int int_1)
	{
		list_0.Add(gclass1471_0.thread_0);
		if (int_1 + 2 < list_0.Count)
		{
			int_0++;
			int_1 += 2;
			if (list_0[int_0] == list_0[int_1])
			{
				return true;
			}
		}
		for (int i = 0; i < gclass1471_0.list_0.Count; i++)
		{
			foreach (KeyValuePair<object, GClass1468.GClass1471> keyValuePair in GClass1468.dictionary_0)
			{
				if (keyValuePair.Value.thread_0 == gclass1471_0.list_0[i] && GClass1468.smethod_4(keyValuePair.Value, list_0, ref int_0, ref int_1))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04003B1E RID: 15134
	private static object object_0 = new object();

	// Token: 0x04003B1F RID: 15135
	private static Dictionary<object, GClass1468.GClass1471> dictionary_0 = new Dictionary<object, GClass1468.GClass1471>();

	// Token: 0x04003B20 RID: 15136
	private static StreamWriter streamWriter_0;

	// Token: 0x04003B21 RID: 15137
	private static bool bool_0;

	// Token: 0x02000B29 RID: 2857
	public sealed class GClass1469 : IDisposable
	{
		// Token: 0x06004F22 RID: 20258 RVA: 0x0003723F File Offset: 0x0003543F
		public GClass1469(object object_1)
		{
			this.object_0 = object_1;
			GClass1468.smethod_0(object_1);
		}

		// Token: 0x06004F23 RID: 20259 RVA: 0x00037254 File Offset: 0x00035454
		public void Dispose()
		{
			if (this.object_0 != null)
			{
				GClass1468.smethod_1(this.object_0);
				this.object_0 = null;
			}
		}

		// Token: 0x04003B22 RID: 15138
		private object object_0;
	}

	// Token: 0x02000B2A RID: 2858
	public sealed class GClass1470
	{
		// Token: 0x06004F24 RID: 20260 RVA: 0x001FB150 File Offset: 0x001F9350
		internal void method_0()
		{
			this.manualResetEvent_0.Set();
			while (!this.manualResetEvent_1.WaitOne(200))
			{
				try
				{
					this.thread_0.Resume();
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x04003B23 RID: 15139
		public Thread thread_0;

		// Token: 0x04003B24 RID: 15140
		public ManualResetEvent manualResetEvent_0;

		// Token: 0x04003B25 RID: 15141
		public ManualResetEvent manualResetEvent_1;
	}

	// Token: 0x02000B2B RID: 2859
	public sealed class GClass1471
	{
		// Token: 0x06004F26 RID: 20262 RVA: 0x00037270 File Offset: 0x00035470
		public GClass1471(object object_1)
		{
			this.object_0 = object_1;
		}

		// Token: 0x04003B26 RID: 15142
		public List<Thread> list_0 = new List<Thread>();

		// Token: 0x04003B27 RID: 15143
		public Thread thread_0;

		// Token: 0x04003B28 RID: 15144
		public object object_0;

		// Token: 0x04003B29 RID: 15145
		public bool bool_0;
	}
}
