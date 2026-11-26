using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x020003E5 RID: 997
internal static class Class2
{
	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06001F74 RID: 8052 RVA: 0x00019C20 File Offset: 0x00017E20
	// (set) Token: 0x06001F75 RID: 8053 RVA: 0x00019C29 File Offset: 0x00017E29
	internal static string Stage
	{
		get
		{
			return Class2.string_0;
		}
		set
		{
			Class2.string_0 = (value ?? string.Empty);
		}
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06001F76 RID: 8054 RVA: 0x00019C3C File Offset: 0x00017E3C
	// (set) Token: 0x06001F77 RID: 8055 RVA: 0x00019C45 File Offset: 0x00017E45
	internal static string BackgroundStage
	{
		get
		{
			return Class2.string_1;
		}
		set
		{
			Class2.string_1 = (value ?? string.Empty);
		}
	}

	// Token: 0x06001F78 RID: 8056 RVA: 0x000A2020 File Offset: 0x000A0220
	internal static void Start()
	{
		if (Class2.bool_0)
		{
			return;
		}
		Class2.bool_0 = true;
		Class2.thread_0 = Thread.CurrentThread;
		Class2.smethod_0();
		ThreadStart start;
		if ((start = Class2.<>O.<0>__Watch) == null)
		{
			start = (Class2.<>O.<0>__Watch = new ThreadStart(Class2.smethod_4));
		}
		new Thread(start)
		{
			IsBackground = true,
			Name = "nekiosu watchdog",
			Priority = ThreadPriority.BelowNormal
		}.Start();
	}

	// Token: 0x06001F79 RID: 8057 RVA: 0x00019C58 File Offset: 0x00017E58
	internal static void smethod_0()
	{
		Interlocked.Exchange(ref Class2.long_0, Class2.stopwatch_0.ElapsedMilliseconds);
	}

	// Token: 0x06001F7A RID: 8058 RVA: 0x00019C6F File Offset: 0x00017E6F
	internal static void smethod_1(string string_2)
	{
		if (Thread.CurrentThread == Class2.thread_0)
		{
			Class2.Stage = string_2;
			return;
		}
		Class2.BackgroundStage = string_2;
	}

	// Token: 0x06001F7B RID: 8059 RVA: 0x00019C8A File Offset: 0x00017E8A
	internal static void smethod_2(string string_2)
	{
		if (Thread.CurrentThread == Class2.thread_0)
		{
			Class2.Stage = string_2;
			return;
		}
		Class2.BackgroundStage = "idle";
	}

	// Token: 0x06001F7C RID: 8060 RVA: 0x00019CA9 File Offset: 0x00017EA9
	internal static void smethod_3(string string_2)
	{
		GClass1479.smethod_4("Runtime: " + string_2, GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x06001F7D RID: 8061 RVA: 0x000A2088 File Offset: 0x000A0288
	private static void smethod_4()
	{
		bool flag = false;
		bool flag2 = false;
		long num = 0L;
		for (;;)
		{
			Thread.Sleep(1000);
			long elapsedMilliseconds = Class2.stopwatch_0.ElapsedMilliseconds;
			long num2 = elapsedMilliseconds - Interlocked.Read(ref Class2.long_0);
			if (num2 < 5000L)
			{
				if (flag)
				{
					Class2.smethod_3(string.Concat(new string[]
					{
						"the game responds again after a ",
						((double)(elapsedMilliseconds - num) / 1000.0).ToString("0.0"),
						" s stall (step: ",
						Class2.string_0,
						")."
					}));
				}
				flag = false;
				flag2 = false;
			}
			else
			{
				if (!flag)
				{
					flag = true;
					num = elapsedMilliseconds - num2;
					Class2.smethod_3(string.Concat(new string[]
					{
						"no frame for ",
						(num2 / 1000L).ToString(),
						" s. Screen: ",
						GClass1187.genum113_1.ToString(),
						". Step: ",
						Class2.string_0,
						". Background: ",
						Class2.string_1,
						"."
					}));
				}
				else if (num2 / 1000L % 15L == 0L)
				{
					Class2.smethod_3(string.Concat(new string[]
					{
						"still no frame after ",
						(num2 / 1000L).ToString(),
						" s. Step: ",
						Class2.string_0,
						". Background: ",
						Class2.string_1,
						"."
					}));
				}
				if (!flag2 && num2 >= 10000L)
				{
					flag2 = true;
					Class2.smethod_3("main thread stack while stuck:\n" + Class2.smethod_5());
				}
			}
		}
	}

	// Token: 0x06001F7E RID: 8062 RVA: 0x000A225C File Offset: 0x000A045C
	private static string smethod_5()
	{
		Thread thread = Class2.thread_0;
		if (thread == null)
		{
			return "(unknown)";
		}
		StackTrace stackTrace = null;
		bool flag = false;
		string result;
		try
		{
			thread.Suspend();
			flag = true;
			stackTrace = new StackTrace(thread, false);
			goto IL_51;
		}
		catch (Exception ex)
		{
			result = "(could not be read: " + ex.Message + ")";
		}
		finally
		{
			if (flag)
			{
				try
				{
					thread.Resume();
				}
				catch (Exception)
				{
				}
			}
		}
		return result;
		IL_51:
		return stackTrace.ToString();
	}

	// Token: 0x04001042 RID: 4162
	private const int int_0 = 5000;

	// Token: 0x04001043 RID: 4163
	private const int int_1 = 10000;

	// Token: 0x04001044 RID: 4164
	private static readonly Stopwatch stopwatch_0 = Stopwatch.StartNew();

	// Token: 0x04001045 RID: 4165
	private static long long_0;

	// Token: 0x04001046 RID: 4166
	private static Thread thread_0;

	// Token: 0x04001047 RID: 4167
	private static volatile string string_0 = "starting";

	// Token: 0x04001048 RID: 4168
	private static volatile string string_1 = "idle";

	// Token: 0x04001049 RID: 4169
	private static bool bool_0;

	// Token: 0x020003E6 RID: 998
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x0400104A RID: 4170
		public static ThreadStart <0>__Watch;
	}
}
