using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000978 RID: 2424
[ComVisible(false)]
public sealed class GClass619 : GClass618
{
	// Token: 0x0600441E RID: 17438 RVA: 0x001BB10C File Offset: 0x001B930C
	internal void Download(bool bool_0)
	{
		GClass619.GClass1278 gclass = new GClass619.GClass1278();
		gclass.gclass619_0 = this;
		gclass.bool_0 = bool_0;
		this.isDownloading = true;
		this.progress = 0f;
		this.bytesReceived = 0;
		this.isPatching = false;
		if (gclass.bool_0 && this.url_patch == null)
		{
			throw new Exception("patch not available for this file!");
		}
		string text = "_staging/" + this.filename + (gclass.bool_0 ? "_patch" : ".zip");
		this.request = new GClass1299(text, gclass.bool_0 ? this.url_patch : (this.url_full + ".zip"));
		this.request.isUpdateDownload = true;
		this.request.method_7(new GClass1298.GDelegate104(gclass.method_0));
		try
		{
			this.request.RunSynchronously();
			if (this.request.method_2())
			{
				this.isDownloading = false;
			}
			else if (!File.Exists(text))
			{
				throw new Exception("couldn't find downloaded file (" + text + ")");
			}
		}
		catch (ThreadAbortException)
		{
			this.isDownloading = false;
			return;
		}
		if (this.request.filePath.EndsWith(".zip"))
		{
			new GClass401().Method5857(text, "_staging", ".*");
			GClass605.smethod_19(text);
		}
		if (!gclass.bool_0)
		{
			return;
		}
		string text2 = "_staging/" + this.filename;
		string text3 = "_staging/" + this.filename + "_patched";
		try
		{
			this.isPatching = true;
			GClass450 gclass2 = new GClass450();
			gclass2.Method1455(new GDelegate0(gclass.method_1));
			gclass2.Method1458(text2, text3, text, (GEnum3)1);
		}
		finally
		{
			GClass605.smethod_19(text);
			GClass605.smethod_19(text2);
			if (File.Exists(text3))
			{
				GClass605.smethod_15(text3, text2, true);
			}
			this.isPatching = false;
		}
		this.isDownloading = false;
	}

	// Token: 0x0600441F RID: 17439 RVA: 0x001BB300 File Offset: 0x001B9500
	internal void Start(GDelegate130 gdelegate130_0, GDelegate130 gdelegate130_1)
	{
		GClass619.GClass1277 downloadAttempts = new GClass619.GClass1277();
		downloadAttempts.gclass619_0 = this;
		downloadAttempts.gdelegate130_0 = gdelegate130_0;
		downloadAttempts.gdelegate130_1 = gdelegate130_1;
		if (GClass619.useBackgroundThread)
		{
			this.thread = new Thread(delegate()
			{
				int num = 0;
				for (;;)
				{
					try
					{
						downloadAttempts.gclass619_0.Download(false);
						if (downloadAttempts.gdelegate130_0 != null)
						{
							downloadAttempts.gdelegate130_0();
						}
						break;
					}
					catch (ThreadAbortException)
					{
						downloadAttempts.gclass619_0.Cancel();
						break;
					}
					catch (Exception error)
					{
						if (++num >= 4)
						{
							GClass1474.string_2 = (downloadAttempts.gclass619_0.url_patch ?? downloadAttempts.gclass619_0.url_full);
							downloadAttempts.gclass619_0.Error = error;
							if (downloadAttempts.gdelegate130_1 != null)
							{
								downloadAttempts.gdelegate130_1();
							}
							break;
						}
						if (num > 1)
						{
							string oldValue = "m" + (num - 1).ToString() + ".";
							string newValue = "m" + num.ToString() + ".";
							if (!string.IsNullOrEmpty(downloadAttempts.gclass619_0.url_full))
							{
								downloadAttempts.gclass619_0.url_full = downloadAttempts.gclass619_0.url_full.Replace(oldValue, newValue);
							}
							if (!string.IsNullOrEmpty(downloadAttempts.gclass619_0.url_patch))
							{
								downloadAttempts.gclass619_0.url_patch = downloadAttempts.gclass619_0.url_patch.Replace(oldValue, newValue);
							}
						}
						Thread.Sleep(1500);
					}
				}
			});
			this.thread.IsBackground = true;
			this.thread.Start();
			return;
		}
		downloadAttempts.method_0();
	}

	// Token: 0x06004420 RID: 17440 RVA: 0x00030C1A File Offset: 0x0002EE1A
	internal void Cancel()
	{
		if (this.thread != null)
		{
			this.thread.Abort();
			this.thread = null;
		}
		if (this.request != null)
		{
			this.request.method_17();
		}
	}

	// Token: 0x06004421 RID: 17441 RVA: 0x00030C49 File Offset: 0x0002EE49
	public override string ToString()
	{
		return this.filename;
	}

	// Token: 0x040031FB RID: 12795
	internal GClass1299 request;

	// Token: 0x040031FC RID: 12796
	internal float progress;

	// Token: 0x040031FD RID: 12797
	internal bool isPatching;

	// Token: 0x040031FE RID: 12798
	internal bool isDownloading;

	// Token: 0x040031FF RID: 12799
	private int bytesReceived;

	// Token: 0x04003200 RID: 12800
	public Exception Error;

	// Token: 0x04003201 RID: 12801
	public static bool useBackgroundThread = true;

	// Token: 0x04003202 RID: 12802
	private Thread thread;

	// Token: 0x02000979 RID: 2425
	public sealed class GClass1277
	{
		// Token: 0x06004424 RID: 17444 RVA: 0x001BB384 File Offset: 0x001B9584
		internal void method_0()
		{
			int num = 0;
			for (;;)
			{
				try
				{
					this.gclass619_0.Download(false);
					if (this.gdelegate130_0 != null)
					{
						this.gdelegate130_0();
					}
					break;
				}
				catch (ThreadAbortException)
				{
					this.gclass619_0.Cancel();
					break;
				}
				catch (Exception error)
				{
					if (++num >= 4)
					{
						GClass1474.string_2 = (this.gclass619_0.url_patch ?? this.gclass619_0.url_full);
						this.gclass619_0.Error = error;
						if (this.gdelegate130_1 != null)
						{
							this.gdelegate130_1();
						}
						break;
					}
					if (num > 1)
					{
						string oldValue = "m" + (num - 1).ToString() + ".";
						string newValue = "m" + num.ToString() + ".";
						if (!string.IsNullOrEmpty(this.gclass619_0.url_full))
						{
							this.gclass619_0.url_full = this.gclass619_0.url_full.Replace(oldValue, newValue);
						}
						if (!string.IsNullOrEmpty(this.gclass619_0.url_patch))
						{
							this.gclass619_0.url_patch = this.gclass619_0.url_patch.Replace(oldValue, newValue);
						}
					}
					Thread.Sleep(1500);
				}
			}
		}

		// Token: 0x04003203 RID: 12803
		public GClass619 gclass619_0;

		// Token: 0x04003204 RID: 12804
		public GDelegate130 gdelegate130_0;

		// Token: 0x04003205 RID: 12805
		public GDelegate130 gdelegate130_1;
	}

	// Token: 0x0200097A RID: 2426
	public sealed class GClass1278
	{
		// Token: 0x06004426 RID: 17446 RVA: 0x00030C61 File Offset: 0x0002EE61
		internal void method_0(GClass1298 gclass1298_0, long long_0, long long_1)
		{
			this.gclass619_0.progress = (float)long_0 / (float)long_1 * (float)(this.bool_0 ? 50 : 100);
			this.gclass619_0.bytesReceived = (int)long_0;
			this.gclass619_0.filesize = (int)long_1;
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x00030C9D File Offset: 0x0002EE9D
		internal void method_1(object object_0, long long_0, long long_1)
		{
			this.gclass619_0.progress = 50f + (float)long_0 / (float)long_1 * 50f;
		}

		// Token: 0x04003206 RID: 12806
		public GClass619 gclass619_0;

		// Token: 0x04003207 RID: 12807
		public bool bool_0;
	}
}
