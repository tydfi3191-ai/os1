using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

// Token: 0x02000A22 RID: 2594
public sealed class GClass1309 : IComparer<GClass1309>, IComparable<GClass1309>
{
	// Token: 0x060047FE RID: 18430 RVA: 0x00032DC9 File Offset: 0x00030FC9
	public GClass1309(GClass1306 gclass1306_1, bool bool_3) : this(gclass1306_1.int_0, gclass1306_1.method_0(), gclass1306_1.string_2, bool_3, bool_3 ? gclass1306_1.int_3 : gclass1306_1.int_4)
	{
		this.gclass1306_0 = gclass1306_1;
		this.ginterface52_0 = gclass1306_1.ginterface52_0;
	}

	// Token: 0x060047FF RID: 18431 RVA: 0x001D58BC File Offset: 0x001D3ABC
	public GClass1309(int int_2, string string_4, string string_5 = null, bool bool_3 = false, int int_3 = 0) : this()
	{
		this.method_3(string_4 = GClass1309.smethod_2(string_4));
		this.int_0 = int_3;
		this.method_5(string_5);
		this.int_1 = int_2;
		this.bool_1 = bool_3;
		Directory.CreateDirectory(GClass1309.smethod_1());
		this.string_2 = Path.GetFileName(string_4);
		string path = Path.Combine(GClass1309.smethod_1(), this.string_2);
		try
		{
			File.Delete(path);
		}
		catch
		{
			return;
		}
		this.string_3 = path;
	}

	// Token: 0x06004800 RID: 18432 RVA: 0x001D5948 File Offset: 0x001D3B48
	private void method_0(GInterface52 ginterface52_1)
	{
		this.ginterface52_0 = ginterface52_1;
		this.hashSet_0.Add(ginterface52_1);
		this.gclass1299_0 = new GClass1299(this.string_3, this.ginterface52_0.GetDownloadUrl(this.int_1, this.bool_1));
		this.gclass1299_0.method_9(new GClass1298.GDelegate106(this.method_9));
		this.gclass1299_0.method_8(new GClass1298.GDelegate105(this.method_8));
		this.gclass1299_0.method_7(new GClass1298.GDelegate104(this.method_7));
		this.gclass1299_0.Start();
	}

	// Token: 0x06004801 RID: 18433 RVA: 0x001D59E4 File Offset: 0x001D3BE4
	private bool method_1(GClass1299 gclass1299_1, Exception exception_0)
	{
		if (exception_0 != null || !File.Exists(gclass1299_1.filePath))
		{
			return false;
		}
		if (this.method_2().EndsWith(".osz2", StringComparison.OrdinalIgnoreCase))
		{
			return new FileInfo(gclass1299_1.filePath).Length > 100L;
		}
		bool result;
		using (FileStream fileStream = File.OpenRead(gclass1299_1.filePath))
		{
			result = (fileStream.Length > 100L && fileStream.ReadByte() == 80 && fileStream.ReadByte() == 75);
		}
		return result;
	}

	// Token: 0x06004802 RID: 18434 RVA: 0x001D5A84 File Offset: 0x001D3C84
	private static string smethod_0(GClass1299 gclass1299_1)
	{
		string result;
		try
		{
			if (gclass1299_1 != null && File.Exists(gclass1299_1.filePath) && new FileInfo(gclass1299_1.filePath).Length <= 4096L)
			{
				Match match = Regex.Match(File.ReadAllText(gclass1299_1.filePath), "\"error\"\\s*:\\s*\"([^\"]{1,200})\"");
				result = (match.Success ? match.Groups[1].Value : null);
			}
			else
			{
				result = null;
			}
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06004803 RID: 18435 RVA: 0x001D5B0C File Offset: 0x001D3D0C
	protected GClass1309()
	{
		this.gdelegate108_0 = (GDelegate108)Delegate.Combine(this.gdelegate108_0, new GDelegate108(this.method_12));
	}

	// Token: 0x06004804 RID: 18436 RVA: 0x00032E08 File Offset: 0x00031008
	internal static string smethod_1()
	{
		return Path.Combine(GClass527.smethod_3(), "Downloads");
	}

	// Token: 0x06004805 RID: 18437 RVA: 0x00032E19 File Offset: 0x00031019
	public string method_2()
	{
		return this.string_0;
	}

	// Token: 0x06004806 RID: 18438 RVA: 0x00032E21 File Offset: 0x00031021
	protected void method_3(string string_4)
	{
		this.string_0 = string_4;
	}

	// Token: 0x06004807 RID: 18439 RVA: 0x00032E2A File Offset: 0x0003102A
	public string method_4()
	{
		return this.string_1;
	}

	// Token: 0x06004808 RID: 18440 RVA: 0x00032E32 File Offset: 0x00031032
	protected void method_5(string string_4)
	{
		this.string_1 = string_4;
	}

	// Token: 0x06004809 RID: 18441 RVA: 0x00032E3B File Offset: 0x0003103B
	public static string smethod_2(string string_4)
	{
		return string.Join("_", string_4.Split(Path.GetInvalidFileNameChars()));
	}

	// Token: 0x0600480A RID: 18442 RVA: 0x00032E52 File Offset: 0x00031052
	public int Compare(GClass1309 x, GClass1309 y)
	{
		return x.method_2().CompareTo(y.method_2());
	}

	// Token: 0x0600480B RID: 18443 RVA: 0x001D5BB8 File Offset: 0x001D3DB8
	internal bool method_6(GStruct84 gstruct84_0)
	{
		if (this.list_0 == null)
		{
			this.list_0 = new List<GClass1360>();
			this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(gstruct84_0.X, gstruct84_0.Y), 0.79f, true, new GStruct88(40, 40, 40, 150), null);
			this.gclass1360_0.float_2 = 1.6f;
			this.gclass1360_0.bool_1 = true;
			this.gclass1360_0.gclass1413_1 = new GClass1413(this.gclass1360_0.gstruct88_0, new GStruct88(60, 60, 60, 180), 0, 10);
			this.gclass1360_0.method_2(new EventHandler(this.method_13));
			this.gclass1360_0.gstruct84_2 = new GStruct84(120f, 18f);
			this.gclass1360_2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(gstruct84_0.X + 5f, gstruct84_0.Y + 10f), 0.8f, true, new GStruct88(0, 0, 0, 150), null);
			this.gclass1360_2.float_2 = 1.6f;
			this.gclass1360_2.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.4f, 0.7f, 0, 600, (GEnum264)0);
			this.gclass1360_2.gstruct84_2 = new GStruct84(110f, 5f);
			this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(gstruct84_0.X + 5f, gstruct84_0.Y + 10f), 0.81f, true, new GStruct88(0, 78, 192, byte.MaxValue), null);
			this.gclass1360_1.float_2 = 1.6f;
			this.gclass1360_1.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.4f, 0.7f, 0, 600, (GEnum264)0);
			this.gclass1360_1.gstruct84_2 = new GStruct84(0f, 5f);
			this.gclass1367_0 = new GClass1367((this.genum185_0 == (GEnum185)0) ? "waiting..." : "initialising", 9f, new GStruct84(gstruct84_0.X + 5f, gstruct84_0.Y + 8f), 0.82f, true, GStruct88.White);
			this.gclass1367_1 = new GClass1367(this.method_4(), 9f, new GStruct84(gstruct84_0.X + 5f, gstruct84_0.Y), 0.81f, true, GStruct88.White);
			this.list_0.Add(this.gclass1360_0);
			this.list_0.Add(this.gclass1360_2);
			this.list_0.Add(this.gclass1360_1);
			this.list_0.Add(this.gclass1367_0);
			this.list_0.Add(this.gclass1367_1);
			GClass538.bool_1 = true;
			return true;
		}
		GStruct84 gstruct84_ = this.list_0[0].gstruct84_0;
		foreach (GClass1360 gclass in this.list_0)
		{
			GStruct84 gstruct = gstruct84_0 + (gclass.gstruct84_0 - gstruct84_);
			if (!(gstruct == gclass.gstruct84_1) || gclass.list_0.Count != 0)
			{
				gclass.method_18(gstruct, 500, (GEnum264)1);
				gclass.gstruct84_0 = gstruct;
			}
		}
		return false;
	}

	// Token: 0x0600480C RID: 18444 RVA: 0x001D5F30 File Offset: 0x001D4130
	private void method_7(object object_0, long long_0, long long_1)
	{
		if (this.genum185_0 != (GEnum185)3)
		{
			if (this.genum185_0 == (GEnum185)1)
			{
				this.genum185_0 = (GEnum185)2;
			}
			long num = Math.Max((long)this.int_0, long_1);
			bool flag;
			double num2 = (flag = (num > 0L && long_0 <= num)) ? ((double)long_0 / (double)num) : 0.0;
			this.gclass1367_0.SetText(flag ? string.Format("{0:0.0%} of {1}", num2, GClass1309.smethod_3(num)) : GClass1309.smethod_3(long_0));
			if (this.list_0 != null)
			{
				this.gclass1360_1.gstruct84_2.X = (float)num2 * 110f;
			}
			this.gclass1367_0.gstruct84_1 = new GStruct84(this.gclass1360_1.gstruct84_0.X, this.gclass1360_1.gstruct84_1.Y - 2f);
			this.gclass1367_0.gstruct84_0 = this.gclass1367_0.gstruct84_1;
			this.gdelegate109_0(num2);
		}
	}

	// Token: 0x0600480D RID: 18445 RVA: 0x00032E65 File Offset: 0x00031065
	private static string smethod_3(long long_0)
	{
		return string.Format(GClass1187.numberFormatInfo_0, "{0:0.0} MB", (double)long_0 / 1048576.0);
	}

	// Token: 0x0600480E RID: 18446 RVA: 0x001D6038 File Offset: 0x001D4238
	private void method_8(GClass1298 gclass1298_0, Exception exception_0)
	{
		GClass1299 gclass = gclass1298_0 as GClass1299;
		if (this.bool_2 || this.method_1(gclass, exception_0))
		{
			try
			{
				File.Delete(Path.Combine(GClass1507.string_0, this.string_2));
			}
			catch
			{
				GClass1233.smethod_3("osu!Direct download failed because the file already exists in your songs folder and is not writeable.");
			}
			bool flag = exception_0 == null;
			try
			{
				if (flag && File.Exists(gclass.filePath))
				{
					if (!(flag &= (new FileInfo(gclass.filePath).Length > 100L)))
					{
						string text = File.ReadAllText(gclass.filePath);
						File.Delete(gclass.filePath);
						if (text.StartsWith("ERROR:"))
						{
							if (text.Replace("ERROR:", string.Empty).Trim() == "DOWNLOAD_NOT_AVAILABLE")
							{
								GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.OsuDirect_DownloadNotAvailable), GStruct88.DarkRed, 4000, new GDelegate130(this.method_14));
							}
							return;
						}
					}
					string text2 = Path.GetExtension(this.method_2()).ToLower();
					int num = Path.GetFullPath(GClass1507.string_0).Length + this.method_2().Length - 248;
					if (num > 0)
					{
						if (num < this.method_2().Length - (text2.Length + 1) - 1)
						{
							this.method_3(this.method_2().Substring(0, this.method_2().Length - num - (text2.Length + 1)) + text2);
						}
						else
						{
							flag = false;
						}
					}
					if (flag)
					{
						if (!GClass567.bool_7 || GClass1486.gclass1491_95.method_0())
						{
							GClass1519.smethod_23("match-confirm", 100, (GEnum199)3, false);
						}
						File.Move(gclass.filePath, Path.Combine(GClass1507.string_0, this.string_2));
					}
					else
					{
						GClass1233.smethod_3("osu!direct download failed. Please check your connection and try again!");
						File.Delete(gclass.filePath);
					}
				}
			}
			finally
			{
				this.gdelegate108_0(flag);
			}
			return;
		}
		GInterface52 ginterface = GClass1290.smethod_0().FirstOrDefault((GInterface52 ginterface52_1) => !this.hashSet_0.Contains(ginterface52_1));
		string text3 = GClass1309.smethod_0(gclass);
		try
		{
			File.Delete(gclass.filePath);
		}
		catch
		{
		}
		if (ginterface != null)
		{
			this.method_0(ginterface);
			return;
		}
		string str = "osu!direct: ";
		string str2 = this.gclass1306_0.int_0.ToString();
		string str3 = " not downloaded: ";
		string str4;
		if ((str4 = text3) == null)
		{
			if (exception_0 != null)
			{
				if ((str4 = exception_0.Message) != null)
				{
					goto IL_90;
				}
			}
			str4 = "not a beatmap archive";
		}
		IL_90:
		GClass1479.smethod_4(str + str2 + str3 + str4, GEnum206.Runtime, (GEnum245)2);
		GClass1233.smethod_4("The beatmap mirror could not give this beatmap" + ((text3 != null) ? (": " + text3) : ".") + "\nTry again later.", GStruct88.OrangeRed, 6000, null);
		this.gdelegate108_0(false);
	}

	// Token: 0x0600480F RID: 18447 RVA: 0x00032E87 File Offset: 0x00031087
	private void method_9(GClass1298 gclass1298_0)
	{
		this.gdelegate110_0();
	}

	// Token: 0x06004810 RID: 18448 RVA: 0x00032E94 File Offset: 0x00031094
	protected void method_10()
	{
		this.genum185_0 = (GEnum185)3;
		GClass538.bool_1 = true;
	}

	// Token: 0x06004811 RID: 18449 RVA: 0x00032EA3 File Offset: 0x000310A3
	protected void Cancel()
	{
		this.bool_2 = true;
		GClass1299 gclass = this.gclass1299_0;
		if (gclass != null)
		{
			gclass.method_17();
		}
		this.gdelegate108_0(false);
	}

	// Token: 0x06004812 RID: 18450 RVA: 0x001D6334 File Offset: 0x001D4534
	internal void method_11(bool bool_3)
	{
		if (bool_3)
		{
			GClass539 gclass = new GClass539("Would you like to cancel the download?", true);
			gclass.method_6("Yes, cancel this download.", GStruct88.OrangeRed, new EventHandler(this.method_15), true, false, true);
			gclass.method_6("No, keep downloading.", GStruct88.YellowGreen, null, true, false, true);
			GClass1187.smethod_10(gclass);
			return;
		}
		this.Cancel();
	}

	// Token: 0x06004813 RID: 18451 RVA: 0x00032EC9 File Offset: 0x000310C9
	public int CompareTo(GClass1309 other)
	{
		return this.method_2().CompareTo(other.method_2());
	}

	// Token: 0x06004814 RID: 18452 RVA: 0x001D6390 File Offset: 0x001D4590
	internal void Start()
	{
		if (!this.bool_0)
		{
			this.bool_0 = true;
			this.genum185_0 = (GEnum185)1;
			if (this.gclass1367_0 != null)
			{
				this.gclass1367_0.SetText("initialising");
			}
			if (this.string_3 != null && !this.bool_2)
			{
				this.method_0(this.ginterface52_0);
			}
		}
	}

	// Token: 0x06004815 RID: 18453 RVA: 0x00032EDC File Offset: 0x000310DC
	private void method_12(bool bool_3)
	{
		this.method_10();
	}

	// Token: 0x06004816 RID: 18454 RVA: 0x00032EE4 File Offset: 0x000310E4
	private void method_13(object sender, EventArgs e)
	{
		this.method_11(true);
	}

	// Token: 0x06004817 RID: 18455 RVA: 0x00032EED File Offset: 0x000310ED
	private void method_14()
	{
		GClass1187.smethod_52(string.Format(GClass1285.smethod_7(), this.gclass1306_0.int_0));
	}

	// Token: 0x06004818 RID: 18456 RVA: 0x00032F0E File Offset: 0x0003110E
	private void method_15(object sender, EventArgs e)
	{
		this.method_11(false);
	}

	// Token: 0x0400350B RID: 13579
	private string string_0;

	// Token: 0x0400350C RID: 13580
	protected GClass1299 gclass1299_0;

	// Token: 0x0400350D RID: 13581
	private string string_1;

	// Token: 0x0400350E RID: 13582
	protected GClass1360 gclass1360_0;

	// Token: 0x0400350F RID: 13583
	protected GClass1360 gclass1360_1;

	// Token: 0x04003510 RID: 13584
	protected GClass1360 gclass1360_2;

	// Token: 0x04003511 RID: 13585
	protected GClass1367 gclass1367_0;

	// Token: 0x04003512 RID: 13586
	protected GClass1367 gclass1367_1;

	// Token: 0x04003513 RID: 13587
	internal List<GClass1360> list_0;

	// Token: 0x04003514 RID: 13588
	internal GEnum185 genum185_0;

	// Token: 0x04003515 RID: 13589
	protected string string_2;

	// Token: 0x04003516 RID: 13590
	protected int int_0;

	// Token: 0x04003517 RID: 13591
	internal GClass1306 gclass1306_0;

	// Token: 0x04003518 RID: 13592
	internal GDelegate110 gdelegate110_0 = delegate()
	{
	};

	// Token: 0x04003519 RID: 13593
	internal GDelegate109 gdelegate109_0 = delegate(double double_0)
	{
	};

	// Token: 0x0400351A RID: 13594
	internal GDelegate108 gdelegate108_0 = new GDelegate108(GClass1309.GClass1310.instance.method_0);

	// Token: 0x0400351B RID: 13595
	private bool bool_0;

	// Token: 0x0400351C RID: 13596
	private readonly int int_1;

	// Token: 0x0400351D RID: 13597
	private readonly bool bool_1;

	// Token: 0x0400351E RID: 13598
	private string string_3;

	// Token: 0x0400351F RID: 13599
	private GInterface52 ginterface52_0 = GClass1290.Current;

	// Token: 0x04003520 RID: 13600
	private readonly HashSet<GInterface52> hashSet_0 = new HashSet<GInterface52>();

	// Token: 0x04003521 RID: 13601
	private bool bool_2;

	// Token: 0x02000A23 RID: 2595
	[Serializable]
	public sealed class GClass1310
	{
		// Token: 0x0600481A RID: 18458 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_0(bool bool_0)
		{
		}

		// Token: 0x04003522 RID: 13602
		public static readonly GClass1309.GClass1310 instance = new GClass1309.GClass1310();

		// Token: 0x04003523 RID: 13603
		public static GDelegate110 downloadStartedHandler;

		// Token: 0x04003524 RID: 13604
		public static GDelegate109 downloadProgressHandler;

		// Token: 0x04003525 RID: 13605
		public static GDelegate108 downloadCompletedHandler;
	}
}
