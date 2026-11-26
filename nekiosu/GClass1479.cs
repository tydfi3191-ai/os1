using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000B36 RID: 2870
[ComVisible(false)]
public sealed class GClass1479
{
	// Token: 0x06004F4E RID: 20302 RVA: 0x000373A2 File Offset: 0x000355A2
	private GClass1479(GEnum206 genum206_0 = GEnum206.Runtime)
	{
		this.method_1(genum206_0);
	}

	// Token: 0x06004F4F RID: 20303 RVA: 0x000373B1 File Offset: 0x000355B1
	public static void smethod_0(string string_0)
	{
		GClass1479.directory = string_0;
		GClass1479.directoryExists = null;
	}

	// Token: 0x06004F50 RID: 20304 RVA: 0x001FC41C File Offset: 0x001FA61C
	public static void smethod_1(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			List<string> obj = GClass1479.maskedStrings;
			lock (obj)
			{
				if (!GClass1479.maskedStrings.Contains(string_0))
				{
					GClass1479.maskedStrings.Add(string_0);
				}
			}
		}
	}

	// Token: 0x06004F51 RID: 20305 RVA: 0x001FC478 File Offset: 0x001FA678
	public static string smethod_2(string string_0)
	{
		List<string> obj = GClass1479.maskedStrings;
		lock (obj)
		{
			foreach (string text in GClass1479.maskedStrings)
			{
				string_0 = string_0.Replace(text, string.Empty.PadRight(text.Length, '*'));
			}
		}
		return string_0;
	}

	// Token: 0x06004F52 RID: 20306 RVA: 0x000373C4 File Offset: 0x000355C4
	public static void smethod_3(Exception exception_0, string string_0, GEnum206 genum206_0)
	{
		GClass1479.smethod_4("ERROR: " + string_0, genum206_0, (GEnum245)3);
		GClass1479.smethod_4(exception_0.ToString(), genum206_0, (GEnum245)3);
	}

	// Token: 0x06004F53 RID: 20307 RVA: 0x001FC508 File Offset: 0x001FA708
	public static void smethod_4(string string_0, GEnum206 genum206_0, GEnum245 genum245_0)
	{
		try
		{
			GClass1479.smethod_6(genum206_0, true).method_3(string_0, genum245_0);
		}
		catch
		{
		}
	}

	// Token: 0x06004F54 RID: 20308 RVA: 0x000373E5 File Offset: 0x000355E5
	public static void smethod_5(string string_0, GEnum206 genum206_0, GEnum245 genum245_0)
	{
		GClass1479.smethod_4(string_0, genum206_0, genum245_0);
	}

	// Token: 0x06004F55 RID: 20309 RVA: 0x001FC538 File Offset: 0x001FA738
	public static GClass1479 smethod_6(GEnum206 genum206_0, bool bool_0)
	{
		GClass1479 gclass;
		if (!GClass1479.logsByCategory.TryGetValue(genum206_0, out gclass))
		{
			gclass = (GClass1479.logsByCategory[genum206_0] = new GClass1479(genum206_0));
			if (bool_0)
			{
				gclass.method_4(null);
			}
		}
		return gclass;
	}

	// Token: 0x06004F56 RID: 20310 RVA: 0x000373EF File Offset: 0x000355EF
	public GEnum206 method_0()
	{
		return this.category;
	}

	// Token: 0x06004F57 RID: 20311 RVA: 0x000373F7 File Offset: 0x000355F7
	private void method_1(GEnum206 genum206_0)
	{
		this.category = genum206_0;
	}

	// Token: 0x06004F58 RID: 20312 RVA: 0x001FC574 File Offset: 0x001FA774
	public string method_2()
	{
		return Path.Combine(GClass1479.directory, this.method_0().ToString().ToLower() + ".log");
	}

	// Token: 0x06004F59 RID: 20313 RVA: 0x001FC5B0 File Offset: 0x001FA7B0
	public void method_3(string string_0, GEnum245 genum245_0)
	{
		GClass1479.GClass1481 gclass = new GClass1479.GClass1481();
		gclass.gclass1479_0 = this;
		if (genum245_0 >= (GEnum245)2 && genum245_0 > (GEnum245)0 && GClass1479.isEnabled)
		{
			string_0 = GClass1479.smethod_2(string_0);
			gclass.string_0 = string_0.TrimEnd(Array.Empty<char>()).Replace("\\r\\n", "\\n").Split(new char[]
			{
				'\n'
			});
			for (int i = 0; i < gclass.string_0.Length; i++)
			{
				string text = gclass.string_0[i];
				gclass.string_0[i] = string.Format("{0:s}: {1}", DateTime.UtcNow, text.Trim());
			}
			GClass1479.scheduler.Schedule(new GDelegate130(gclass.method_0), true);
		}
	}

	// Token: 0x06004F5A RID: 20314 RVA: 0x001FC670 File Offset: 0x001FA870
	public void method_4(string string_0)
	{
		GClass1479.GClass1480 gclass = new GClass1479.GClass1480();
		gclass.string_0 = string_0;
		gclass.gclass1479_0 = this;
		GClass1479.scheduler.Schedule(new GDelegate130(gclass.method_0), true);
		this.method_5();
	}

	// Token: 0x06004F5B RID: 20315 RVA: 0x001FC6B0 File Offset: 0x001FA8B0
	private void method_5()
	{
		this.method_3("----------------------------------------------------------", (GEnum245)1);
		this.method_3(string.Format("{0} Log for {1}", this.method_0(), GClass1479.userName), (GEnum245)1);
		this.method_3("osu! version " + GClass1479.gameVersion, (GEnum245)1);
		this.method_3(string.Format("Running on {0}, {1} cores", Environment.OSVersion, Environment.ProcessorCount), (GEnum245)1);
		this.method_3("----------------------------------------------------------", (GEnum245)1);
	}

	// Token: 0x06004F5C RID: 20316 RVA: 0x001FC72C File Offset: 0x001FA92C
	private void method_6()
	{
		if (GClass1479.directoryExists != null)
		{
			return;
		}
		try
		{
			GClass1479.directoryExists = new bool?(Directory.CreateDirectory(GClass1479.directory) != null);
		}
		catch
		{
			GClass1479.directoryExists = new bool?(false);
		}
	}

	// Token: 0x04003B58 RID: 15192
	public static bool isEnabled = true;

	// Token: 0x04003B59 RID: 15193
	public static string userName = Environment.UserName;

	// Token: 0x04003B5A RID: 15194
	public static string gameVersion = "unknown";

	// Token: 0x04003B5B RID: 15195
	private GEnum206 category;

	// Token: 0x04003B5C RID: 15196
	private static List<string> maskedStrings = new List<string>();

	// Token: 0x04003B5D RID: 15197
	private static Dictionary<GEnum206, GClass1479> logsByCategory = new Dictionary<GEnum206, GClass1479>();

	// Token: 0x04003B5E RID: 15198
	private static GClass623 scheduler = new GClass623(50);

	// Token: 0x04003B5F RID: 15199
	private static bool? directoryExists;

	// Token: 0x04003B60 RID: 15200
	private static string directory;

	// Token: 0x02000B37 RID: 2871
	public sealed class GClass1480
	{
		// Token: 0x06004F5E RID: 20318 RVA: 0x001FC780 File Offset: 0x001FA980
		internal void method_0()
		{
			if (!string.IsNullOrEmpty(this.string_0))
			{
				GClass605.smethod_15(this.gclass1479_0.method_2(), this.gclass1479_0.method_2().Replace(".log", "_" + this.string_0 + ".log"), true);
				return;
			}
			GClass605.smethod_19(this.gclass1479_0.method_2());
		}

		// Token: 0x04003B61 RID: 15201
		public string string_0;

		// Token: 0x04003B62 RID: 15202
		public GClass1479 gclass1479_0;
	}

	// Token: 0x02000B38 RID: 2872
	public sealed class GClass1481
	{
		// Token: 0x06004F60 RID: 20320 RVA: 0x001FC7E8 File Offset: 0x001FA9E8
		internal void method_0()
		{
			this.gclass1479_0.method_6();
			if (!GClass1479.directoryExists.Value)
			{
				return;
			}
			try
			{
				File.AppendAllLines(this.gclass1479_0.method_2(), this.string_0);
			}
			catch
			{
			}
		}

		// Token: 0x04003B63 RID: 15203
		public GClass1479 gclass1479_0;

		// Token: 0x04003B64 RID: 15204
		public string[] string_0;
	}
}
