using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

// Token: 0x0200095E RID: 2398
public sealed partial class Maintenance : GForm1
{
	// Token: 0x060043AE RID: 17326 RVA: 0x001B8078 File Offset: 0x001B6278
	public Maintenance(GEnum207 genum207_0)
	{
		this.InitializeComponent();
		switch (genum207_0)
		{
		case (GEnum207)0:
			this.backgroundWorker_0.DoWork += this.backgroundWorker_0_DoWork_1;
			break;
		case (GEnum207)1:
			this.backgroundWorker_0.DoWork += this.backgroundWorker_0_DoWork_2;
			break;
		case (GEnum207)2:
			if (!GClass527.bool_1)
			{
				base.TopMost = false;
			}
			base.ShowInTaskbar = true;
			this.Text = "osu! updater";
			this.backgroundWorker_0.DoWork += delegate(object sender, DoWorkEventArgs e)
			{
				this.method_9();
				try
				{
					GEnum118 genum118_ = GEnum118.Stable40;
					bool flag = File.Exists("OpenTK.dll");
					List<string> list = new List<string>(Directory.GetFiles(Environment.CurrentDirectory));
					bool flag2;
					if (!File.Exists("osu!.cfg"))
					{
						if (list.Count != 1)
						{
							flag2 = false;
							goto IL_54;
						}
					}
					flag2 = !Environment.CurrentDirectory.ToUpper().Contains("TEMP");
					IL_54:
					bool flag3;
					if ((flag3 = flag2) && GClass527.smethod_2() != "osu!.exe")
					{
						byte[] array = File.ReadAllBytes(GClass527.smethod_0());
						using (FileStream fileStream = File.Create("osu!.exe"))
						{
							fileStream.Write(array, 0, array.Length);
						}
						GClass605.smethod_19(GClass527.smethod_0());
						try
						{
							this.method_10();
						}
						catch
						{
							GClass516.Start("osu!.exe");
						}
						GClass527.smethod_15();
					}
					if (!flag)
					{
						string text;
						for (;;)
						{
							IL_22F:
							if (!flag3)
							{
								this.string_0 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "osu!");
								this.label.Click += this.label_Click_1;
								int i = 10;
								while (i > 0)
								{
									this.method_11(string.Format(GClass1311.smethod_0(GEnum116.Maintenance_InstallationPath) + "\n" + GClass1311.smethod_0(GEnum116.Maintenance_InstallationPath2), this.string_0, i), true);
									Thread.Sleep(1000);
									i--;
									while (this.string_0 == null)
									{
										Thread.Sleep(100);
									}
								}
								this.label.Click -= this.label_Click_1;
							}
							while (this.string_0 != Environment.CurrentDirectory)
							{
								text = Path.Combine(this.string_0, "osu!.exe");
								try
								{
									if (!Directory.Exists(this.string_0))
									{
										Directory.CreateDirectory(this.string_0);
									}
									try
									{
										File.Delete(text);
									}
									catch (IOException)
									{
									}
									byte[] array2 = File.ReadAllBytes(GClass527.smethod_0());
									using (FileStream fileStream2 = File.Create(text))
									{
										fileStream2.Write(array2, 0, array2.Length);
									}
									goto IL_23A;
								}
								catch (UnauthorizedAccessException)
								{
									if (GClass527.smethod_17())
									{
										goto IL_23A;
									}
									if (!GClass527.smethod_16("-allowuserwrites " + this.string_0, true))
									{
										goto IL_22F;
									}
								}
							}
							break;
						}
						goto IL_272;
						IL_23A:
						try
						{
							using (File.Create(Path.Combine(this.string_0, ".require_update")))
							{
							}
						}
						catch
						{
						}
						GClass516.Start(text);
						GClass527.smethod_15();
					}
					IL_272:
					try
					{
						if (flag)
						{
							genum118_ = GClass1486.gclass1494_28.GetValue();
						}
					}
					catch (Exception exception_)
					{
						GClass527.smethod_14(true, exception_);
					}
					this.method_11(string.Empty, false);
					for (;;)
					{
						this.method_8(0f, GEnum116.Maintenance_Hi);
						if (flag)
						{
							GClass1486.smethod_6();
						}
						GClass1474.smethod_4(new GDelegate71(Maintenance.GClass1268.instance.method_0), genum118_, ThreadPriority.Normal);
						for (;;)
						{
							switch (GClass1474.genum117_0)
							{
							case GEnum117.NoUpdate:
								goto IL_426;
							case GEnum117.Checking:
								this.method_11(GClass1474.smethod_2(false), this.bool_1);
								this.method_8(0f, GEnum116.Maintenance_Hi);
								Thread.Sleep(20);
								continue;
							case GEnum117.Updating:
								this.method_11(GClass1474.smethod_2(false), false);
								this.method_8(GClass1474.smethod_1(), GEnum116.Maintenance_Hi);
								Thread.Sleep(20);
								continue;
							case GEnum117.Error:
								goto IL_344;
							case GEnum117.NeedsRestart:
							case GEnum117.Completed:
								goto IL_443;
							}
							goto Block_16;
						}
						IL_344:
						GClass1474.smethod_9(true);
						try
						{
							new GClass1300<List<GClass619>>(string.Format(GClass1474.string_0 + "?action=error&stream={0}&time={1}", GClass1474.genum118_0.ToString().ToLower(), DateTime.Now.Ticks), Array.Empty<object>()).Start();
							goto IL_41A;
						}
						catch
						{
							goto IL_41A;
						}
						goto IL_39D;
						IL_3B3:
						this.method_8(0f, GEnum116.Maintenance_Hi);
						this.method_11(GClass1311.smethod_0(GEnum116.Maintenance_ErrorOccurred), true);
						Thread.Sleep(this.int_0);
						this.int_0 = (int)Math.Min(300000.0, (double)this.int_0 * (1.0 + GClass1545.smethod_2()));
						continue;
						IL_39D:
						GClass619.useBackgroundThread = false;
						GClass1474.smethod_0("Disabling threaded downloads", new object[0]);
						goto IL_3B3;
						IL_41A:
						if (GClass619.useBackgroundThread)
						{
							goto IL_39D;
						}
						goto IL_3B3;
					}
					Block_16:
					goto IL_454;
					IL_426:
					this.method_11(GClass1311.smethod_0(GEnum116.CommonUpdater_Updated), true);
					Thread.Sleep(1000);
					goto IL_454;
					IL_443:
					this.method_11(GClass1311.smethod_0(GEnum116.CommonUpdater_Updated), false);
					IL_454:
					if (!GClass1574.smethod_0() && !flag)
					{
						GClass1588.smethod_0(Maintenance.smethod_3(), Path.Combine(Environment.CurrentDirectory, "osu!.exe"), "osu!", string.Empty);
						GClass1588.smethod_0(Maintenance.smethod_4(), Path.Combine(Environment.CurrentDirectory, "osu!.exe"), "osu!", string.Empty);
					}
					this.gclass1561_0.Dispose();
					base.DialogResult = DialogResult.OK;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error occured (please report this!):\\n\\n" + ex.ToString());
				}
			};
			break;
		case (GEnum207)3:
			if (!GClass527.bool_1)
			{
				base.TopMost = false;
			}
			base.ShowInTaskbar = true;
			this.Text = "osu! uninstaller";
			this.backgroundWorker_0.DoWork += this.backgroundWorker_0_DoWork;
			break;
		}
		this.backgroundWorker_0.WorkerReportsProgress = true;
		this.backgroundWorker_0.ProgressChanged += this.backgroundWorker_0_ProgressChanged;
		this.backgroundWorker_0.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs e)
		{
			base.Close();
		};
		this.backgroundWorker_0.RunWorkerAsync();
		this.timer_1.Tick += this.timer_1_Tick;
		this.timer_1.Interval = 20;
		this.timer_1.Start();
	}

	// Token: 0x060043AF RID: 17327 RVA: 0x0003076D File Offset: 0x0002E96D
	private static string smethod_3()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "osu!.lnk");
	}

	// Token: 0x060043B0 RID: 17328 RVA: 0x00030780 File Offset: 0x0002E980
	private static string smethod_4()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs", "osu!.lnk");
	}

	// Token: 0x060043B1 RID: 17329 RVA: 0x00030798 File Offset: 0x0002E998
	private void timer_1_Tick(object sender, EventArgs e)
	{
		this.float_0 += 0.01f;
	}

	// Token: 0x060043B2 RID: 17330 RVA: 0x001B8228 File Offset: 0x001B6428
	protected override void OnPaint(PaintEventArgs e)
	{
		Image image = this.image_0;
		Graphics graphics = e.Graphics;
		float num = e.Graphics.DpiX / 96f;
		int width = (int)Math.Ceiling((double)(380f * num));
		int height = (int)Math.Ceiling((double)(350f * num));
		graphics.DrawImage(image, new Rectangle(0, 0, width, height), 0, 0, 380, 350, GraphicsUnit.Pixel);
		base.OnPaint(e);
	}

	// Token: 0x060043B3 RID: 17331 RVA: 0x000307AC File Offset: 0x0002E9AC
	protected override void OnClosing(CancelEventArgs e)
	{
		if (this.timer_1 != null)
		{
			this.timer_1.Dispose();
		}
		base.OnClosing(e);
	}

	// Token: 0x060043B4 RID: 17332 RVA: 0x001B8298 File Offset: 0x001B6498
	private void method_8(float float_1, GEnum116 genum116_0)
	{
		Maintenance.GClass1271 CS_0024_003C_003E8__locals11 = new Maintenance.GClass1271();
		CS_0024_003C_003E8__locals11.float_0 = float_1;
		CS_0024_003C_003E8__locals11.maintenance_0 = this;
		CS_0024_003C_003E8__locals11.genum116_0 = genum116_0;
		base.method_3(delegate
		{
			if (CS_0024_003C_003E8__locals11.float_0 <= 0f)
			{
				CS_0024_003C_003E8__locals11.maintenance_0.progressBar1.method_5(0);
				CS_0024_003C_003E8__locals11.maintenance_0.label1.Text = GClass1311.smethod_0(CS_0024_003C_003E8__locals11.genum116_0);
				return;
			}
			CS_0024_003C_003E8__locals11.maintenance_0.progressBar1.method_5((int)CS_0024_003C_003E8__locals11.float_0);
			CS_0024_003C_003E8__locals11.maintenance_0.label1.Text = ((int)CS_0024_003C_003E8__locals11.float_0).ToString() + "%";
		});
	}

	// Token: 0x060043B5 RID: 17333 RVA: 0x000307C8 File Offset: 0x0002E9C8
	private void backgroundWorker_0_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		this.progressBar1.method_5(e.ProgressPercentage);
	}

	// Token: 0x060043B6 RID: 17334 RVA: 0x001B82EC File Offset: 0x001B64EC
	private void method_9()
	{
		try
		{
			Maintenance.GClass1269 gclass = new Maintenance.GClass1269();
			SplashScreen.smethod_3();
			base.method_1();
			gclass.bool_0 = GClass1311.bool_0;
			if (!gclass.bool_0)
			{
				base.method_3(new MethodInvoker(gclass.method_0));
				int num = 20000;
				while (!gclass.bool_0 && (num -= 100) > 0)
				{
					this.method_11("Downloading localisation...", true);
					Thread.Sleep(100);
				}
			}
			for (;;)
			{
				try
				{
					this.gclass1561_0 = new GClass1561(GClass527.guid_0, 500);
					break;
				}
				catch (GException22)
				{
					if (GClass1574.smethod_0())
					{
						break;
					}
					this.method_11(GClass1311.smethod_0(GEnum116.Maintenance_OsuIsAlreadyRunning), true);
					Thread.Sleep(100);
				}
			}
			if (!GClass1557.smethod_1(GEnum234.dotnet4, true))
			{
				string text = (Environment.OSVersion.Version.Major < 6) ? "dotNetFx40_Full_setup.exe" : "NDP452-KB2901954-Web.exe";
				this.method_11(GClass1311.smethod_0(GEnum116.Maintenance_DotNetInstall), true);
				GClass1299 gclass2 = new GClass1299(text, "http://m1.offline.invalid/r/" + text);
				gclass2.method_7(new GClass1298.GDelegate104(this.method_12));
				try
				{
					gclass2.RunSynchronously();
					Process process = GClass516.Start(text, "/passive /promptrestart");
					while (process != null && !process.HasExited)
					{
						this.method_11(GClass1311.smethod_0(GEnum116.Maintenance_WaitingForDotNetComplete), true);
						this.method_8(0f, GEnum116.Maintenance_Hi);
						Thread.Sleep(500);
					}
				}
				catch
				{
				}
				GClass605.smethod_19(text);
				this.label.Click += this.label_Click;
				while (!GClass1557.smethod_1(GEnum234.dotnet4, false))
				{
					this.method_11(GClass1311.smethod_0(GEnum116.Maintenance_DotNetFailed), true);
					this.method_8(0f, GEnum116.Maintenance_Hi);
					Thread.Sleep(500);
				}
				this.label.Click -= this.label_Click;
			}
			this.method_11(null, false);
			this.method_8(0f, GEnum116.Maintenance_Hi);
		}
		catch
		{
		}
	}

	// Token: 0x060043B7 RID: 17335 RVA: 0x000307DB File Offset: 0x0002E9DB
	private void label_Click(object sender, EventArgs e)
	{
		GClass516.Start("https://www.microsoft.com/download/details.aspx?id=42643");
	}

	// Token: 0x060043B8 RID: 17336 RVA: 0x001B8524 File Offset: 0x001B6724
	private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
	{
		if (!GClass527.smethod_17())
		{
			GClass527.smethod_16("-uninstall", false);
			return;
		}
		try
		{
			Maintenance.GClass1270 CS_0024_003C_003E8__locals2 = new Maintenance.GClass1270();
			this.method_9();
			this.method_8(0f, GEnum116.Maintenance_Bye);
			int i = 10;
			while (i > 0)
			{
				this.method_11(string.Format(GClass1311.smethod_0(GEnum116.Maintenance_Uninstall) + "\n" + GClass1311.smethod_0(GEnum116.Maintenance_Uninstall2), i), true);
				Thread.Sleep(1000);
				i--;
				while (this.string_0 == null)
				{
					Thread.Sleep(100);
				}
			}
			this.method_11(GClass1311.smethod_0(GEnum116.Maintenance_Uninstalling), true);
			IEnumerable<string> directories = Directory.GetDirectories(Environment.CurrentDirectory);
			Func<string, string> selector;
			if ((selector = Maintenance.<>O.<0>__GetFileName) == null)
			{
				selector = (Maintenance.<>O.<0>__GetFileName = new Func<string, string>(Path.GetFileName));
			}
			string[] array = directories.Select(selector).ToArray<string>();
			string[] second = new string[]
			{
				"_staging",
				"_cleanup",
				"_pending",
				"Data",
				"Downloads",
				"Exports",
				"Logs",
				"Screenshots",
				"Skins",
				"Songs"
			};
			string[] array2 = array.Except(second).ToArray<string>();
			string[] files = Directory.GetFiles(Environment.CurrentDirectory);
			CS_0024_003C_003E8__locals2.string_0 = new string[]
			{
				".db",
				".cfg",
				".exe",
				".dll",
				".lnk",
				".version"
			};
			IEnumerable<string> source = from string_0 in files
			where !CS_0024_003C_003E8__locals2.string_0.Contains(Path.GetExtension(string_0))
			select string_0;
			Func<string, string> selector2;
			if ((selector2 = Maintenance.<>O.<0>__GetFileName) == null)
			{
				selector2 = (Maintenance.<>O.<0>__GetFileName = new Func<string, string>(Path.GetFileName));
			}
			string[] array3 = source.Select(selector2).ToArray<string>();
			string text = string.Empty;
			if (array2.Length != 0)
			{
				text = text + "\n\nDirectories:\n" + Maintenance.smethod_5(string.Join(", ", array2), 200);
			}
			if (array3.Length != 0)
			{
				text = text + "\n\nFiles:\n" + Maintenance.smethod_5(string.Join(", ", array3), 200);
			}
			if (!string.IsNullOrEmpty(text) && GClass1262.smethod_1("SUPER IMPORTANT: Files or directories were found which may not be related to osu!. If you use the built-in uninstaller these will be deleted:" + text + "\n\nIf unsure, please cancel and manually delete osu! files.", "An important confirmation", MessageBoxButtons.OKCancel) != DialogResult.OK)
			{
				GClass516.Start(Environment.CurrentDirectory);
				GClass527.smethod_15();
			}
			else
			{
				int num = array.Length + 8;
				int num2 = 0;
				string[] array4 = array;
				foreach (string path in array4)
				{
					this.method_8((float)((int)((float)(++num2) / (float)num * 100f)), GEnum116.Maintenance_Hi);
					try
					{
						Directory.Delete(path, true);
					}
					catch
					{
					}
					Thread.Sleep(100);
				}
				try
				{
					this.method_8((float)((int)((float)(++num2) / (float)num * 100f)), GEnum116.Maintenance_Hi);
					Directory.Delete(Environment.CurrentDirectory, true);
				}
				catch
				{
				}
				try
				{
					this.method_8((float)((int)((float)(++num2) / (float)num * 100f)), GEnum116.Maintenance_Hi);
					array4 = Directory.GetFiles(Environment.CurrentDirectory);
					for (int k = 0; k < array4.Length; k++)
					{
						GClass605.smethod_18(array4[k]);
					}
				}
				catch
				{
				}
				try
				{
					this.method_8((float)((int)((float)(++num2) / (float)num * 100f)), GEnum116.Maintenance_Hi);
					Directory.Delete(Environment.CurrentDirectory);
				}
				catch
				{
				}
				try
				{
					this.method_8((float)((int)((float)(++num2) / (float)num * 100f)), GEnum116.Maintenance_Hi);
					GClass605.smethod_18(Environment.CurrentDirectory);
				}
				catch
				{
				}
				try
				{
					this.method_8((float)((int)((float)(++num2) / (float)num * 100f)), GEnum116.Maintenance_Hi);
					GClass1562.smethod_0();
				}
				catch
				{
				}
				try
				{
					this.method_8((float)((int)((float)(++num2) / (float)num * 100f)), GEnum116.Maintenance_Hi);
					File.Delete(Maintenance.smethod_3());
					File.Delete(Maintenance.smethod_4());
				}
				catch
				{
				}
				try
				{
					this.method_8((float)((int)((float)(++num2) / (float)num * 100f)), GEnum116.Maintenance_Hi);
					GClass605.smethod_6("osu!");
					GClass605.smethod_5("osu");
					GClass1192.smethod_3();
				}
				catch
				{
				}
				this.method_8(100f, GEnum116.Maintenance_Hi);
				this.method_11(GClass1311.smethod_0(GEnum116.Maintenance_Farewell), true);
				Thread.Sleep(5000);
			}
		}
		catch
		{
		}
	}

	// Token: 0x060043B9 RID: 17337 RVA: 0x0001A5CA File Offset: 0x000187CA
	private void method_10()
	{
		if (!string.IsNullOrEmpty(GClass527.string_3))
		{
			GClass516.Start("osu!.exe", "-devserver " + GClass527.string_3);
			return;
		}
		GClass516.Start("osu!.exe");
	}

	// Token: 0x060043BA RID: 17338 RVA: 0x001B8A78 File Offset: 0x001B6C78
	private void label_Click_1(object sender, EventArgs e)
	{
		Maintenance.GClass1267 gclass = new Maintenance.GClass1267();
		gclass.maintenance_0 = this;
		gclass.string_0 = this.string_0;
		this.string_0 = null;
		base.method_3(new MethodInvoker(gclass.method_0));
	}

	// Token: 0x060043BB RID: 17339 RVA: 0x001B8AB8 File Offset: 0x001B6CB8
	private void backgroundWorker_0_DoWork_1(object sender, DoWorkEventArgs e)
	{
		if (Directory.Exists("Avatars"))
		{
			string[] files = Directory.GetFiles("Avatars");
			for (int i = 0; i < files.Length; i++)
			{
				File.Delete(files[i]);
				this.backgroundWorker_0.ReportProgress((int)((float)i / (float)files.Length * 100f));
			}
			Directory.Delete("Avatars", true);
		}
		base.DialogResult = DialogResult.OK;
	}

	// Token: 0x060043BC RID: 17340 RVA: 0x001B8B20 File Offset: 0x001B6D20
	private void backgroundWorker_0_DoWork_2(object sender, DoWorkEventArgs e)
	{
		GClass928.dictionary_1.Clear();
		if (Directory.Exists(GClass928.smethod_1()))
		{
			string[] files = Directory.GetFiles(GClass928.smethod_1());
			for (int i = 0; i < files.Length; i++)
			{
				GClass928.smethod_18(files[i], false);
				this.backgroundWorker_0.ReportProgress((int)((float)i / (float)files.Length * 100f));
			}
			base.DialogResult = DialogResult.OK;
		}
	}

	// Token: 0x060043BD RID: 17341 RVA: 0x001B8B88 File Offset: 0x001B6D88
	private void method_11(string string_2, bool bool_3)
	{
		if (string_2 != null)
		{
			this.bool_1 = bool_3;
			this.string_1 = string_2;
		}
		if (!this.bool_2 && !this.bool_1)
		{
			base.method_3(new MethodInvoker(this.method_14));
			return;
		}
		base.method_3(new MethodInvoker(this.method_13));
	}

	// Token: 0x060043BE RID: 17342 RVA: 0x000307E8 File Offset: 0x0002E9E8
	private void label_MouseEnter(object sender, EventArgs e)
	{
		this.bool_2 = true;
		this.method_11(null, false);
	}

	// Token: 0x060043BF RID: 17343 RVA: 0x000307F9 File Offset: 0x0002E9F9
	private void label_MouseLeave(object sender, EventArgs e)
	{
		this.bool_2 = false;
		this.method_11(null, false);
	}

	// Token: 0x060043C2 RID: 17346 RVA: 0x00030829 File Offset: 0x0002EA29
	private void method_12(GClass1298 gclass1298_0, long long_0, long long_1)
	{
		this.method_8((float)long_0 / (float)long_1 * 100f, GEnum116.Maintenance_DotNetInstall);
	}

	// Token: 0x060043C3 RID: 17347 RVA: 0x00030841 File Offset: 0x0002EA41
	internal static string smethod_5(string string_2, int int_1)
	{
		if (string_2.Length > int_1)
		{
			return string_2.Substring(0, int_1) + " (and more not listed here)";
		}
		return string_2;
	}

	// Token: 0x060043C4 RID: 17348 RVA: 0x00030860 File Offset: 0x0002EA60
	private void method_13()
	{
		this.label.Text = this.string_1;
	}

	// Token: 0x060043C5 RID: 17349 RVA: 0x00030873 File Offset: 0x0002EA73
	private void method_14()
	{
		this.label.Text = GClass1311.smethod_0(GEnum116.CommonUpdater_UpdatingGeneral);
	}

	// Token: 0x0400319F RID: 12703
	private BackgroundWorker backgroundWorker_0 = new BackgroundWorker();

	// Token: 0x040031A0 RID: 12704
	private GClass1561 gclass1561_0;

	// Token: 0x040031A1 RID: 12705
	private float float_0;

	// Token: 0x040031A2 RID: 12706
	private System.Windows.Forms.Timer timer_1 = new System.Windows.Forms.Timer();

	// Token: 0x040031A3 RID: 12707
	private Image image_0 = GClass466.GetUpdaterGrid1Image();

	// Token: 0x040031A4 RID: 12708
	private Image image_1 = GClass466.GetUpdaterGrid2Image();

	// Token: 0x040031A5 RID: 12709
	private Image image_2 = GClass466.GetUpdaterGrid3Image();

	// Token: 0x040031A6 RID: 12710
	private Image image_3 = GClass466.GetUpdaterGrid4Image();

	// Token: 0x040031A7 RID: 12711
	private string string_0 = Environment.CurrentDirectory;

	// Token: 0x040031A8 RID: 12712
	private int int_0 = 5000;

	// Token: 0x040031A9 RID: 12713
	private string string_1 = string.Empty;

	// Token: 0x040031AA RID: 12714
	private bool bool_1;

	// Token: 0x040031AB RID: 12715
	private bool bool_2;

	// Token: 0x0200095F RID: 2399
	public sealed class GClass1267
	{
		// Token: 0x060043C8 RID: 17352 RVA: 0x001B9718 File Offset: 0x001B7918
		internal void method_0()
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = GClass1311.smethod_0(GEnum116.Maintenance_ChooseInstallFolder);
			folderBrowserDialog.ShowNewFolderButton = true;
			folderBrowserDialog.SelectedPath = Environment.CurrentDirectory;
			if (folderBrowserDialog.ShowDialog(this.maintenance_0) != DialogResult.OK)
			{
				this.maintenance_0.string_0 = this.string_0;
				return;
			}
			this.maintenance_0.string_0 = folderBrowserDialog.SelectedPath;
			if (!Directory.Exists(this.maintenance_0.string_0))
			{
				this.maintenance_0.string_0 = this.string_0;
				return;
			}
			if (!File.Exists(Path.Combine(this.maintenance_0.string_0, "osu!.exe")) && !File.Exists(Path.Combine(this.maintenance_0.string_0, "osu!ui.dll")) && !File.Exists(Path.Combine(this.maintenance_0.string_0, "osu!.cfg")) && Directory.GetDirectories(this.maintenance_0.string_0).Length + Directory.GetFiles(this.maintenance_0.string_0).Length > 0)
			{
				this.maintenance_0.string_0 = Path.Combine(this.maintenance_0.string_0, "osu!");
			}
		}

		// Token: 0x040031B2 RID: 12722
		public Maintenance maintenance_0;

		// Token: 0x040031B3 RID: 12723
		public string string_0;
	}

	// Token: 0x02000960 RID: 2400
	[Serializable]
	public sealed class GClass1268
	{
		// Token: 0x060043CA RID: 17354 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_0(GEnum117 genum117_0)
		{
		}

		// Token: 0x040031B4 RID: 12724
		public static readonly Maintenance.GClass1268 instance = new Maintenance.GClass1268();

		// Token: 0x040031B5 RID: 12725
		public static GDelegate71 _recoveredType10655579;
	}

	// Token: 0x02000961 RID: 2401
	public sealed class GClass1269
	{
		// Token: 0x060043CD RID: 17357 RVA: 0x00030896 File Offset: 0x0002EA96
		internal void method_0()
		{
			GClass1311.smethod_1(null, false, new GDelegate130(this.method_1), GClass466.GetEnglishLocalisation());
		}

		// Token: 0x060043CE RID: 17358 RVA: 0x000308B1 File Offset: 0x0002EAB1
		internal void method_1()
		{
			this.bool_0 = true;
		}

		// Token: 0x040031B6 RID: 12726
		public bool bool_0;
	}

	// Token: 0x02000962 RID: 2402
	public sealed class GClass1270
	{
		// Token: 0x040031B7 RID: 12727
		public string[] string_0;
	}

	// Token: 0x02000963 RID: 2403
	public sealed class GClass1271
	{
		// Token: 0x040031B8 RID: 12728
		public float float_0;

		// Token: 0x040031B9 RID: 12729
		public Maintenance maintenance_0;

		// Token: 0x040031BA RID: 12730
		public GEnum116 genum116_0;
	}

	// Token: 0x02000964 RID: 2404
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x040031BB RID: 12731
		public static Func<string, string> <0>__GetFileName;
	}
}
