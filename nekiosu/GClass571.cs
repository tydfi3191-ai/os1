using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

// Token: 0x02000561 RID: 1377
public sealed class GClass571 : GClass563
{
	// Token: 0x06002A3E RID: 10814 RVA: 0x000FC42C File Offset: 0x000FA62C
	public GClass571(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
		GClass1187.smethod_61(new EventHandler(this.method_0));
		GClass1187.double_7 = 0.0;
		GClass1187.genum102_0 = (GEnum102)2;
		GClass571.gclass757_0 = new GClass757(GClass1311.smethod_0(GEnum116.BeatmapImport_CheckingForNewFiles));
		GClass1507.smethod_19(new Action<string>(GClass571.gclass757_0.method_1));
	}

	// Token: 0x06002A3F RID: 10815 RVA: 0x0002076D File Offset: 0x0001E96D
	internal static bool smethod_0()
	{
		return GClass571.bool_1;
	}

	// Token: 0x06002A40 RID: 10816 RVA: 0x00020774 File Offset: 0x0001E974
	internal static void smethod_1(bool bool_3)
	{
		GClass571.bool_0 = !bool_3;
		GClass571.bool_1 = true;
	}

	// Token: 0x06002A41 RID: 10817 RVA: 0x00020785 File Offset: 0x0001E985
	protected override void Dispose(bool bool_3)
	{
		if (GClass571.gclass757_0 != null)
		{
			GClass571.gclass757_0.Dispose();
			GClass571.gclass757_0 = null;
		}
		base.Dispose(bool_3);
	}

	// Token: 0x06002A42 RID: 10818 RVA: 0x000207A5 File Offset: 0x0001E9A5
	internal static bool smethod_2()
	{
		return GClass571.ginterface29_0 != null && !GClass571.ginterface29_0.Method13423();
	}

	// Token: 0x06002A43 RID: 10819 RVA: 0x000207BD File Offset: 0x0001E9BD
	private void method_0(object sender, EventArgs e)
	{
		GClass1187.smethod_62(new EventHandler(this.method_0));
		GClass571.smethod_4();
	}

	// Token: 0x06002A44 RID: 10820 RVA: 0x000FC490 File Offset: 0x000FA690
	internal static bool smethod_3()
	{
		GEnum113 genum113_ = GClass1187.genum113_1;
		if (!GClass571.smethod_2() && genum113_ != GEnum113.Play && genum113_ != GEnum113.Edit)
		{
			if (genum113_ != GEnum113.BeatmapImport)
			{
				GClass571.bool_2 = false;
				GClass571.bool_0 = false;
				GClass571.smethod_5();
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002A45 RID: 10821 RVA: 0x000207D5 File Offset: 0x0001E9D5
	internal static void smethod_4()
	{
		if (!GClass1187.bool_8 && !GClass571.smethod_2())
		{
			GDelegate130 gdelegate130_;
			if ((gdelegate130_ = GClass571.<>O.<0>__RunImport) == null)
			{
				gdelegate130_ = (GClass571.<>O.<0>__RunImport = new GDelegate130(GClass571.smethod_5));
			}
			GClass571.ginterface29_0 = GClass1187.smethod_3(gdelegate130_);
		}
	}

	// Token: 0x06002A46 RID: 10822 RVA: 0x0002080A File Offset: 0x0001EA0A
	public override void Draw()
	{
		if (GClass571.gclass757_0 != null)
		{
			GClass571.gclass757_0.method_2();
		}
		base.Draw();
	}

	// Token: 0x06002A47 RID: 10823 RVA: 0x00020823 File Offset: 0x0001EA23
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x06002A48 RID: 10824 RVA: 0x000FC4D0 File Offset: 0x000FA6D0
	private static void smethod_5()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Class2.smethod_3(string.Concat(new string[]
		{
			"song import started (",
			GClass1507.list_1.Count.ToString(),
			" changed folder(s), full rescan ",
			GClass571.bool_0.ToString(),
			")."
		}));
		Class2.BackgroundStage = "song import: looking for new files";
		Class119.smethod_0();
		if (Thread.CurrentThread != GClass1187.thread_0)
		{
			Class2.BackgroundStage = "song import: checking song folders";
			GClass1507.smethod_28();
			Class2.BackgroundStage = "song import: looking for new files";
		}
		int num = -1;
		if (!GClass571.smethod_6() && GClass1507.list_2.Count <= 0 && GClass1507.list_1.Count <= 0)
		{
			if (!GClass571.bool_0)
			{
				num = Directory.GetDirectories(GClass1507.string_0).Length + Directory.GetFiles(GClass1507.string_0).Length;
				if (GClass1507.int_1 != num)
				{
					GClass1479.smethod_4(string.Format("Detected a change in folder/file count (changed from {0} to {1})", GClass1507.int_1, num), GEnum206.Runtime, (GEnum245)2);
					if (GClass1507.int_1 == 0)
					{
						GClass757 gclass = GClass571.gclass757_0;
						if (gclass != null)
						{
							gclass.method_1(GClass1311.smethod_0(GEnum116.BeatmapImport_TimeToPopulateAnEmptyDatabase));
						}
						GClass571.bool_0 = true;
						GClass571.bool_2 = false;
					}
					else
					{
						GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.BeatmapImport_ChangeDetected), GStruct88.OrangeRed, 10000, null);
					}
				}
			}
		}
		else
		{
			GClass571.bool_0 = false;
		}
		if (GClass571.gclass757_0 != null)
		{
			GClass1507.smethod_19(new Action<string>(GClass571.gclass757_0.method_1));
		}
		if (GClass571.bool_0 && GClass571.bool_2 && GClass1507.list_0.Count > 1000)
		{
			GClass571.GClass754 gclass2 = new GClass571.GClass754();
			gclass2.bool_0 = false;
			GClass1187.smethod_3(new GDelegate130(gclass2.method_0));
			while (GClass571.bool_2)
			{
				if (GClass1187.genum113_1 != GEnum113.BeatmapImport)
				{
					break;
				}
				Thread.Sleep(50);
			}
			if (!gclass2.bool_0)
			{
				GClass621 gclass621_ = GClass1187.gclass621_0;
				GDelegate130 gdelegate130_;
				if ((gdelegate130_ = GClass571.<>O.<1>__FinishImport) == null)
				{
					gdelegate130_ = (GClass571.<>O.<1>__FinishImport = new GDelegate130(GClass571.smethod_10));
				}
				gclass621_.Schedule(gdelegate130_, false);
				GClass1507.smethod_22();
				return;
			}
		}
		GClass1507.smethod_31(GClass571.bool_0);
		GClass1507.smethod_22();
		if (num >= 0)
		{
			GClass1507.int_1 = num;
		}
		Class2.smethod_3(string.Concat(new string[]
		{
			"song import finished in ",
			stopwatch.ElapsedMilliseconds.ToString(),
			" ms (",
			GClass1507.list_0.Count.ToString(),
			" beatmaps)."
		}));
		Class2.BackgroundStage = "idle";
		GClass621 gclass621_2 = GClass1187.gclass621_0;
		GDelegate130 gdelegate130_2;
		if ((gdelegate130_2 = GClass571.<>O.<1>__FinishImport) == null)
		{
			gdelegate130_2 = (GClass571.<>O.<1>__FinishImport = new GDelegate130(GClass571.smethod_10));
		}
		gclass621_2.Schedule(gdelegate130_2, false);
	}

	// Token: 0x06002A49 RID: 10825 RVA: 0x000FC778 File Offset: 0x000FA978
	private static bool smethod_6()
	{
		bool result = false;
		string string_ = GClass1507.string_0;
		string[] files = Directory.GetFiles(GClass1507.string_0);
		int i = 0;
		while (i < files.Length)
		{
			string text = files[i];
			GEnum114 genum = GClass605.smethod_23(text);
			switch (genum)
			{
			case (GEnum114)0:
				goto IL_62;
			case (GEnum114)1:
			case (GEnum114)4:
				goto IL_13C;
			case (GEnum114)2:
			case (GEnum114)3:
				break;
			default:
				if (genum == (GEnum114)7)
				{
					goto IL_62;
				}
				if (genum == (GEnum114)14)
				{
					GClass605.smethod_19(text);
				}
				break;
			}
			IL_40D:
			i++;
			continue;
			IL_13C:
			GClass571.GClass755 importPendingFilesClosure = new GClass571.GClass755();
			string fileName = Path.GetFileName(text);
			string text2 = Path.GetFileNameWithoutExtension(text).Replace("-novid", string.Empty);
			text2 = GClass605.smethod_2(text2);
			if (GClass571.gclass757_0 != null)
			{
				GClass571.gclass757_0.method_1(string.Format(GClass1311.smethod_0(GEnum116.BeatmapImport_Importing), (fileName.Length > 50) ? (fileName.Remove(50) + "...") : fileName));
			}
			int num = 212;
			string text3 = GClass605.smethod_33("_beatmaps");
			GClass605.smethod_19(text3);
			importPendingFilesClosure.list_1 = new List<string>();
			importPendingFilesClosure.list_0 = new List<string>();
			try
			{
				GClass436 gclass = new GClass436();
				gclass._recoveredType09649319 = (GDelegate64)Delegate.Combine(gclass._recoveredType09649319, new GDelegate64(delegate(object sender, GEventArgs8 e)
				{
					if (e != null)
					{
						importPendingFilesClosure.list_0.Add(Path.GetDirectoryName(e.GetText9990_12765()));
					}
				}));
				gclass._recoveredType20139320 = (GDelegate66)Delegate.Combine(gclass._recoveredType20139320, new GDelegate66(importPendingFilesClosure.method_0));
				new GClass401(gclass).Method5857(text, text3, ".*");
				if (importPendingFilesClosure.list_1.Count + importPendingFilesClosure.list_0.Count > 0)
				{
					GClass571.smethod_8(importPendingFilesClosure.list_1, importPendingFilesClosure.list_0);
					if (!GClass571.smethod_7(text3))
					{
						throw new Exception("Beatmap missing required files");
					}
				}
				int length = Path.GetFullPath(string_).Length;
				int num2 = text2.Length;
				if (length + text2.Length * 2 >= num)
				{
					num2 = GClass605.smethod_24(text3) - text3.Length;
				}
				int num3 = length + text2.Length + num2 - 248;
				if (num3 > 0)
				{
					if (num3 >= text2.Length - 1)
					{
						throw new PathTooLongException();
					}
					text2 = text2.Remove(text2.Length - num3);
				}
				text2 = text2.TrimEnd(new char[]
				{
					' ',
					'.'
				});
				if (text2.Length == 0)
				{
					throw new PathTooLongException();
				}
				FileInfo fileInfo = new FileInfo(text);
				if ((fileInfo.Attributes & FileAttributes.ReadOnly) > (FileAttributes)0)
				{
					fileInfo.Attributes &= ~FileAttributes.ReadOnly;
				}
				string text4 = Path.Combine(string_, text2);
				if (!Directory.Exists(text4))
				{
					GClass1507.int_1++;
				}
				GClass605.smethod_21(text3, text4);
				GClass1507.smethod_23(text4);
				GClass605.smethod_19(text);
			}
			catch (Exception ex)
			{
				if (!(ex is PathTooLongException) && importPendingFilesClosure.list_1.Count + importPendingFilesClosure.list_0.Count > 0)
				{
					GClass571.smethod_8(importPendingFilesClosure.list_1, importPendingFilesClosure.list_0);
				}
				GClass571.smethod_9(ex, text);
				try
				{
					Directory.Delete(text3, true);
				}
				catch
				{
				}
			}
			result = true;
			goto IL_40D;
			IL_62:
			string fileName2 = Path.GetFileName(text);
			if (GClass571.gclass757_0 != null)
			{
				GClass571.gclass757_0.method_1(string.Format(GClass1311.smethod_0(GEnum116.BeatmapImport_Importing), (fileName2.Length > 50) ? (fileName2.Remove(50) + "...") : fileName2));
			}
			GClass1507.fileSystemWatcher_0.EnableRaisingEvents = false;
			try
			{
				string text5 = Path.Combine(string_, Path.GetFileNameWithoutExtension(text));
				if (!Directory.Exists(text5))
				{
					Directory.CreateDirectory(text5);
					GClass1507.list_1.Add(text5);
					GClass1507.int_1++;
				}
				text5 = Path.Combine(text5, fileName2);
				if (!GClass605.smethod_15(text, text5, true))
				{
					try
					{
						File.Copy(text, text5);
					}
					catch
					{
						GClass1233.smethod_3(string.Format(GClass1311.smethod_0(GEnum116.BeatmapImport_FileInUse), fileName2));
					}
				}
				goto IL_416;
			}
			catch (Exception exception_)
			{
				GClass571.smethod_9(exception_, text);
				goto IL_416;
			}
			goto IL_13C;
			IL_416:
			GClass1507.fileSystemWatcher_0.EnableRaisingEvents = true;
			result = true;
			goto IL_40D;
		}
		return result;
	}

	// Token: 0x06002A4A RID: 10826 RVA: 0x000FCC10 File Offset: 0x000FAE10
	private static bool smethod_7(string string_0)
	{
		if (!Directory.Exists(string_0))
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		string[] files = Directory.GetFiles(string_0);
		for (int i = 0; i < files.Length; i++)
		{
			GEnum114 genum = GClass605.smethod_23(files[i]);
			if (genum != (GEnum114)0)
			{
				if (genum == (GEnum114)7)
				{
					flag = true;
				}
			}
			else
			{
				num++;
			}
		}
		return flag && num > 0;
	}

	// Token: 0x06002A4B RID: 10827 RVA: 0x000FCC68 File Offset: 0x000FAE68
	private static void smethod_8(List<string> list_0, List<string> list_1)
	{
		StringBuilder stringBuilder = new StringBuilder("Error extracting files: \n");
		foreach (string str in list_0)
		{
			stringBuilder.Append(str + "\n");
		}
		foreach (string str2 in list_1)
		{
			stringBuilder.Append(str2 + "\n");
		}
		GClass1233.smethod_3(stringBuilder.ToString());
	}

	// Token: 0x06002A4C RID: 10828 RVA: 0x000FCD24 File Offset: 0x000FAF24
	private static void smethod_9(Exception exception_0, string string_0)
	{
		string fileName = Path.GetFileName(string_0);
		if (exception_0 is PathTooLongException)
		{
			GClass1233.smethod_3(string.Format("File path is too long. Consider renaming the file or containing directory. \nFile: {0}", fileName));
		}
		else
		{
			GClass1233.smethod_3(string.Format(GClass1311.smethod_0(GEnum116.BeatmapImport_FileCorrupt), fileName));
		}
		try
		{
			Directory.CreateDirectory(GClass1507.smethod_0());
			GClass605.smethod_15(string_0, Path.Combine(GClass1507.smethod_0(), fileName), true);
		}
		catch
		{
		}
	}

	// Token: 0x06002A4D RID: 10829 RVA: 0x000FCD9C File Offset: 0x000FAF9C
	private static void smethod_10()
	{
		GClass1507.bool_3 = false;
		GClass571.bool_0 = false;
		GClass571.bool_1 = false;
		if (GClass1187.genum113_1 == GEnum113.BeatmapImport)
		{
			GClass1187.smethod_71(GClass1187.smethod_72(), false, 0);
		}
		if (GClass1187.bool_6 && GClass1187.bool_7)
		{
			GClass1507.smethod_12();
			return;
		}
		GClass928.smethod_12();
		GClass1484.smethod_1();
	}

	// Token: 0x06002A4E RID: 10830 RVA: 0x000FCDF0 File Offset: 0x000FAFF0
	public static bool smethod_11(bool bool_3, GClass1051 gclass1051_1)
	{
		if (GClass1187.smethod_15())
		{
			return false;
		}
		if (gclass1051_1 != null && GClass571.gclass1051_0 == gclass1051_1)
		{
			return false;
		}
		GClass571.gclass1051_0 = gclass1051_1;
		GClass571.bool_2 = bool_3;
		GClass571.bool_0 = true;
		GClass1187.gclass621_0.Schedule(delegate()
		{
			GClass1187.smethod_71(GEnum113.BeatmapImport, true, 0);
		}, false);
		return true;
	}

	// Token: 0x04001EF3 RID: 7923
	internal static bool bool_0;

	// Token: 0x04001EF4 RID: 7924
	private static GClass757 gclass757_0;

	// Token: 0x04001EF5 RID: 7925
	private static bool bool_1 = true;

	// Token: 0x04001EF6 RID: 7926
	private static GInterface29 ginterface29_0;

	// Token: 0x04001EF7 RID: 7927
	private static bool bool_2;

	// Token: 0x04001EF8 RID: 7928
	private static GClass1051 gclass1051_0;

	// Token: 0x02000562 RID: 1378
	[Serializable]
	public sealed class GClass753
	{
		// Token: 0x06002A50 RID: 10832 RVA: 0x00020833 File Offset: 0x0001EA33
		internal void method_0(object sender, EventArgs e)
		{
			GClass571.bool_2 = false;
		}

		// Token: 0x04001EF9 RID: 7929
		public static readonly GClass571.GClass753 instance = new GClass571.GClass753();

		// Token: 0x04001EFA RID: 7930
		public static EventHandler eventHandler;

		// Token: 0x04001EFB RID: 7931
		public static GDelegate130 voidDelegate;
	}

	// Token: 0x02000563 RID: 1379
	public sealed class GClass754
	{
		// Token: 0x06002A53 RID: 10835 RVA: 0x000FCE54 File Offset: 0x000FB054
		internal void method_0()
		{
			GClass571.GClass756 gclass = new GClass571.GClass756();
			gclass.gclass539_0 = new GClass554(GClass1311.smethod_0(GEnum116.BeatmapImport_FullProcess), new EventHandler(this.method_1), new EventHandler(this.method_2), false);
			gclass.gclass539_0.method_2(new EventHandler(GClass571.GClass753.instance.method_0));
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x00020847 File Offset: 0x0001EA47
		internal void method_1(object sender, EventArgs e)
		{
			this.bool_0 = true;
			GClass571.bool_2 = false;
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x00020856 File Offset: 0x0001EA56
		internal void method_2(object sender, EventArgs e)
		{
			this.bool_0 = false;
			GClass571.bool_2 = false;
		}

		// Token: 0x04001EFC RID: 7932
		public bool bool_0;
	}

	// Token: 0x02000564 RID: 1380
	public sealed class GClass755
	{
		// Token: 0x06002A57 RID: 10839 RVA: 0x00020865 File Offset: 0x0001EA65
		internal void method_0(object sender, GEventArgs8 e)
		{
			if (e != null)
			{
				this.list_1.Add(Path.GetFileName(e.GetText9990_12765()));
			}
		}

		// Token: 0x04001EFD RID: 7933
		public List<string> list_0;

		// Token: 0x04001EFE RID: 7934
		public List<string> list_1;
	}

	// Token: 0x02000565 RID: 1381
	public sealed class GClass756
	{
		// Token: 0x06002A59 RID: 10841 RVA: 0x00020880 File Offset: 0x0001EA80
		internal void method_0()
		{
			GClass1187.smethod_10(this.gclass539_0);
		}

		// Token: 0x04001EFF RID: 7935
		public GClass539 gclass539_0;
	}

	// Token: 0x02000566 RID: 1382
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04001F00 RID: 7936
		public static GDelegate130 <0>__RunImport;

		// Token: 0x04001F01 RID: 7937
		public static GDelegate130 <1>__FinishImport;
	}
}
