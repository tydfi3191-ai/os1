using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000A2E RID: 2606
[ComVisible(false)]
public static class GClass1311
{
	// Token: 0x06004833 RID: 18483 RVA: 0x001D63E8 File Offset: 0x001D45E8
	public static string smethod_0(GEnum116 genum116_0)
	{
		if (!GClass1311.bool_0)
		{
			GClass1311.smethod_2(string.Empty);
		}
		string result;
		try
		{
			string text;
			result = (GClass1311.dictionary_0.TryGetValue(genum116_0, out text) ? text : string.Empty);
		}
		catch
		{
			result = string.Empty;
		}
		return result;
	}

	// Token: 0x06004834 RID: 18484 RVA: 0x001D643C File Offset: 0x001D463C
	public static bool smethod_1(string string_1, bool bool_1, GDelegate130 gdelegate130_0, string string_2)
	{
		GClass1311.GClass1312 gclass = new GClass1311.GClass1312();
		gclass.gdelegate130_0 = gdelegate130_0;
		gclass.string_1 = string_2;
		gclass.string_3 = string_1;
		Thread currentThread = Thread.CurrentThread;
		if (string.IsNullOrEmpty(gclass.string_3) || gclass.string_3 == "unknown")
		{
			string name = currentThread.CurrentUICulture.Name;
			string text = name.Substring(0, 2);
			if (!(text == "ms") && !(text == "vi") && !(text == "zh"))
			{
				gclass.string_3 = text;
			}
			else
			{
				gclass.string_3 = name;
			}
		}
		GClass1311.bool_0 = false;
		GClass1311.string_0 = gclass.string_3;
		if ((gclass.string_3 == "en" || !bool_1) && GClass1311.smethod_2(gclass.string_1))
		{
			try
			{
				currentThread.CurrentUICulture = new CultureInfo(gclass.string_3);
			}
			catch
			{
			}
			if (gclass.gdelegate130_0 != null)
			{
				gclass.gdelegate130_0();
			}
			return true;
		}
		gclass.string_0 = Path.Combine("Localisation", gclass.string_3 + ".txt");
		gclass.string_2 = gclass.string_0 + ".new";
		GClass1299 gclass2 = new GClass1299(gclass.string_2, string.Concat(new string[]
		{
			GClass1474.string_1,
			"Localisation/",
			gclass.string_3,
			".txt?",
			DateTime.Today.ToFileTimeUtc().ToString()
		}));
		gclass2.method_8(new GClass1298.GDelegate105(gclass.method_0));
		gclass2.Start();
		return false;
	}

	// Token: 0x06004835 RID: 18485 RVA: 0x001D65E4 File Offset: 0x001D47E4
	private static bool smethod_2(string string_1)
	{
		Dictionary<GEnum116, string> obj = GClass1311.dictionary_0;
		bool result;
		lock (obj)
		{
			if (!GClass1311.bool_0)
			{
				try
				{
					GClass1311.dictionary_0.Clear();
					if (!string.IsNullOrEmpty(string_1))
					{
						GClass1311.smethod_3(string_1);
					}
					else
					{
						GClass1311.smethod_4("en");
					}
					if (GClass1311.string_0 == "en")
					{
						return true;
					}
					return GClass1311.smethod_4(GClass1311.string_0);
				}
				finally
				{
					GClass1311.bool_0 = true;
				}
			}
			result = true;
		}
		return result;
	}

	// Token: 0x06004836 RID: 18486 RVA: 0x001D6684 File Offset: 0x001D4884
	private static bool smethod_3(string string_1)
	{
		StringReader stringReader = new StringReader(string_1);
		try
		{
			while (stringReader.Peek() != -1)
			{
				string text = stringReader.ReadLine();
				int num = text.IndexOf('=');
				GEnum116 key;
				if (num > 0 && Enum.TryParse<GEnum116>(text.Remove(num), false, out key))
				{
					GClass1311.dictionary_0[key] = text.Substring(num + 1).Replace("\\n", "\n");
				}
			}
		}
		finally
		{
			((IDisposable)stringReader).Dispose();
		}
		return true;
	}

	// Token: 0x06004837 RID: 18487 RVA: 0x001D6708 File Offset: 0x001D4908
	private static bool smethod_4(string string_1)
	{
		string path = Path.Combine("Localisation", string_1 + ".txt");
		if (!File.Exists(path))
		{
			return false;
		}
		bool result;
		try
		{
			GClass1311.smethod_3(File.ReadAllText(path));
			return true;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x04003541 RID: 13633
	private static Dictionary<GEnum116, string> dictionary_0 = new Dictionary<GEnum116, string>();

	// Token: 0x04003542 RID: 13634
	public static bool bool_0;

	// Token: 0x04003543 RID: 13635
	public static string string_0 = string.Empty;

	// Token: 0x02000A2F RID: 2607
	public sealed class GClass1312
	{
		// Token: 0x06004839 RID: 18489 RVA: 0x001D675C File Offset: 0x001D495C
		internal void method_0(GClass1298 gclass1298_0, Exception exception_0)
		{
			if (exception_0 != null)
			{
				if (!File.Exists(this.string_0))
				{
					new Thread(new ThreadStart(this.method_1))
					{
						IsBackground = true
					}.Start();
					return;
				}
			}
			else
			{
				GClass605.smethod_15(this.string_2, this.string_0, true);
			}
			GClass1311.smethod_1(this.string_3, false, this.gdelegate130_0, this.string_1);
		}

		// Token: 0x0600483A RID: 18490 RVA: 0x001D67C4 File Offset: 0x001D49C4
		internal void method_1()
		{
			try
			{
				Thread.Sleep(1000);
				GClass1311.smethod_1(null, false, this.gdelegate130_0, this.string_1);
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "loading the language", GEnum206.Runtime);
			}
		}

		// Token: 0x04003544 RID: 13636
		public string string_0;

		// Token: 0x04003545 RID: 13637
		public GDelegate130 gdelegate130_0;

		// Token: 0x04003546 RID: 13638
		public string string_1;

		// Token: 0x04003547 RID: 13639
		public string string_2;

		// Token: 0x04003548 RID: 13640
		public string string_3;
	}
}
