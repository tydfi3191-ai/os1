using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

// Token: 0x020003E7 RID: 999
internal static class Class3
{
	// Token: 0x06001F80 RID: 8064 RVA: 0x000A22E8 File Offset: 0x000A04E8
	internal static bool smethod_0(string string_1, int int_2)
	{
		bool result;
		try
		{
			Class3.string_0 = string_1;
			bool flag;
			Class3.mutex_0 = new Mutex(true, Class3.smethod_6(string_1), ref flag);
			if (!flag && !Class3.smethod_1(int_2) && (!Class3.smethod_3(string_1) || !Class3.smethod_1(60000)))
			{
				Class3.mutex_0.Dispose();
				Class3.mutex_0 = null;
				result = false;
			}
			else
			{
				result = true;
			}
		}
		catch (Exception)
		{
			result = true;
		}
		return result;
	}

	// Token: 0x06001F81 RID: 8065 RVA: 0x000A235C File Offset: 0x000A055C
	private static bool smethod_1(int int_2)
	{
		bool result;
		try
		{
			result = Class3.mutex_0.WaitOne(int_2);
		}
		catch (AbandonedMutexException)
		{
			result = true;
		}
		return result;
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x000A2390 File Offset: 0x000A0590
	internal static void smethod_2()
	{
		try
		{
			if (Class3.eventWaitHandle_0 == null && Class3.string_0 != null)
			{
				Class3.eventWaitHandle_0 = new EventWaitHandle(true, EventResetMode.ManualReset, Class3.smethod_6(Class3.string_0) + "-closing");
				Class3.eventWaitHandle_0.Set();
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x000A23EC File Offset: 0x000A05EC
	private static bool smethod_3(string string_1)
	{
		try
		{
			EventWaitHandle eventWaitHandle;
			if (EventWaitHandle.TryOpenExisting(Class3.smethod_6(string_1) + "-closing", out eventWaitHandle))
			{
				using (eventWaitHandle)
				{
					return eventWaitHandle.WaitOne(0);
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x000A244C File Offset: 0x000A064C
	internal static void smethod_4()
	{
		try
		{
			Mutex mutex = Class3.mutex_0;
			if (mutex != null)
			{
				mutex.ReleaseMutex();
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001F85 RID: 8069 RVA: 0x000A2480 File Offset: 0x000A0680
	internal static void smethod_5()
	{
		try
		{
			using (Process currentProcess = Process.GetCurrentProcess())
			{
				string fileName = currentProcess.MainModule.FileName;
				foreach (Process process in Process.GetProcessesByName(currentProcess.ProcessName))
				{
					using (process)
					{
						try
						{
							if (process.Id != currentProcess.Id && string.Equals(process.MainModule.FileName, fileName, StringComparison.OrdinalIgnoreCase))
							{
								IntPtr mainWindowHandle = process.MainWindowHandle;
								if (!(mainWindowHandle == IntPtr.Zero))
								{
									if (Class3.IsIconic(mainWindowHandle))
									{
										Class3.ShowWindow(mainWindowHandle, 9);
									}
									Class3.SetForegroundWindow(mainWindowHandle);
									break;
								}
							}
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001F86 RID: 8070 RVA: 0x000A2578 File Offset: 0x000A0778
	private static string smethod_6(string string_1)
	{
		string result;
		using (SHA1 sha = SHA1.Create())
		{
			byte[] value = sha.ComputeHash(Encoding.UTF8.GetBytes((string_1 ?? string.Empty).TrimEnd(new char[]
			{
				'\\',
				'/'
			}).ToLowerInvariant()));
			result = "Local\\nekiosu-" + BitConverter.ToString(value, 0, 8).Replace("-", string.Empty);
		}
		return result;
	}

	// Token: 0x06001F87 RID: 8071
	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr intptr_0);

	// Token: 0x06001F88 RID: 8072
	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr intptr_0, int int_2);

	// Token: 0x06001F89 RID: 8073
	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr intptr_0);

	// Token: 0x0400104B RID: 4171
	internal const int int_0 = 1000;

	// Token: 0x0400104C RID: 4172
	private const int int_1 = 60000;

	// Token: 0x0400104D RID: 4173
	private static Mutex mutex_0;

	// Token: 0x0400104E RID: 4174
	private static EventWaitHandle eventWaitHandle_0;

	// Token: 0x0400104F RID: 4175
	private static string string_0;
}
