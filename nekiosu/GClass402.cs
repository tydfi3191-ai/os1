using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002D5 RID: 725
[ComVisible(false)]
public sealed class GClass402
{
	// Token: 0x060015A9 RID: 5545 RVA: 0x00013B18 File Offset: 0x00011D18
	public GClass402(string string_0)
	{
		this.fileFilter = new GClass411(string_0);
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x00013B2C File Offset: 0x00011D2C
	public GClass402(string string_0, string string_1)
	{
		this.fileFilter = new GClass411(string_0);
		this.directoryFilter = new GClass411(string_1);
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x00013B4C File Offset: 0x00011D4C
	public GClass402(GInterface41 ginterface41_0)
	{
		this.fileFilter = ginterface41_0;
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x00013B5B File Offset: 0x00011D5B
	public GClass402(GInterface41 ginterface41_0, GInterface41 ginterface41_1)
	{
		this.fileFilter = ginterface41_0;
		this.directoryFilter = ginterface41_1;
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x000764E4 File Offset: 0x000746E4
	private bool OnDirectoryFailure(string string_0, Exception exception_0)
	{
		GDelegate64 gdelegate = this.directoryFailure;
		bool flag = gdelegate != null;
		if (flag)
		{
			GEventArgs8 geventArgs = new GEventArgs8(string_0, exception_0);
			gdelegate(this, geventArgs);
			this.alive = geventArgs.GetFlag9992_12767();
		}
		return flag;
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x0007651C File Offset: 0x0007471C
	private bool OnFileFailure(string string_0, Exception exception_0)
	{
		bool flag = this.fileFailure != null;
		if (flag)
		{
			GEventArgs8 geventArgs = new GEventArgs8(string_0, exception_0);
			this.fileFailure(this, geventArgs);
			this.alive = geventArgs.GetFlag9992_12767();
		}
		return flag;
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x00076558 File Offset: 0x00074758
	private void OnProcessFile(string string_0)
	{
		GDelegate63 gdelegate = this.processFile;
		if (gdelegate != null)
		{
			GEventArgs5 geventArgs = new GEventArgs5(string_0);
			gdelegate(this, geventArgs);
			this.alive = geventArgs.GetFlag9563_12246();
		}
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x0007658C File Offset: 0x0007478C
	private void OnCompletedFile(string string_0)
	{
		GDelegate59 gdelegate = this.completedFile;
		if (gdelegate != null)
		{
			GEventArgs5 geventArgs = new GEventArgs5(string_0);
			gdelegate(this, geventArgs);
			this.alive = geventArgs.GetFlag9563_12246();
		}
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x000765C0 File Offset: 0x000747C0
	private void OnProcessDirectory(string string_0, bool bool_0)
	{
		GDelegate61 gdelegate = this.processDirectory;
		if (gdelegate != null)
		{
			GEventArgs6 geventArgs = new GEventArgs6(string_0, bool_0);
			gdelegate(this, geventArgs);
			this.alive = geventArgs.GetFlag9563_12246();
		}
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x00013B71 File Offset: 0x00011D71
	public void Scan(string string_0, bool bool_0)
	{
		this.alive = true;
		this.ScanDir(string_0, bool_0);
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x000765F4 File Offset: 0x000747F4
	private void ScanDir(string string_0, bool bool_0)
	{
		try
		{
			string[] files = Directory.GetFiles(string_0);
			bool flag = false;
			for (int i = 0; i < files.Length; i++)
			{
				if (!this.fileFilter.Method11363(files[i]))
				{
					files[i] = null;
				}
				else
				{
					flag = true;
				}
			}
			this.OnProcessDirectory(string_0, flag);
			if (this.alive && flag)
			{
				foreach (string text in files)
				{
					try
					{
						if (text != null)
						{
							this.OnProcessFile(text);
							if (!this.alive)
							{
								break;
							}
						}
					}
					catch (Exception exception_)
					{
						if (!this.OnFileFailure(text, exception_))
						{
							throw;
						}
					}
				}
			}
		}
		catch (Exception exception_2)
		{
			if (!this.OnDirectoryFailure(string_0, exception_2))
			{
				throw;
			}
		}
		if (!this.alive || !bool_0)
		{
			return;
		}
		try
		{
			foreach (string string_ in Directory.GetDirectories(string_0))
			{
				if (this.directoryFilter == null || this.directoryFilter.Method11363(string_))
				{
					this.ScanDir(string_, true);
					if (!this.alive)
					{
						break;
					}
				}
			}
		}
		catch (Exception exception_3)
		{
			if (!this.OnDirectoryFailure(string_0, exception_3))
			{
				throw;
			}
		}
	}

	// Token: 0x04000A39 RID: 2617
	public GDelegate61 processDirectory;

	// Token: 0x04000A3A RID: 2618
	public GDelegate63 processFile;

	// Token: 0x04000A3B RID: 2619
	public GDelegate59 completedFile;

	// Token: 0x04000A3C RID: 2620
	public GDelegate64 directoryFailure;

	// Token: 0x04000A3D RID: 2621
	public GDelegate66 fileFailure;

	// Token: 0x04000A3E RID: 2622
	private GInterface41 fileFilter;

	// Token: 0x04000A3F RID: 2623
	private GInterface41 directoryFilter;

	// Token: 0x04000A40 RID: 2624
	private bool alive;
}
