using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002D2 RID: 722
[ComVisible(false)]
public sealed class GClass401
{
	// Token: 0x06001587 RID: 5511 RVA: 0x000139EC File Offset: 0x00011BEC
	public GClass401()
	{
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x00013A06 File Offset: 0x00011C06
	public GClass401(GClass436 gclass436_0)
	{
		this.events = gclass436_0;
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x00013A27 File Offset: 0x00011C27
	public bool GetCreateEmptyDirectories()
	{
		return this.createEmptyDirectories;
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x00013A2F File Offset: 0x00011C2F
	public void SetCreateEmptyDirectories(bool bool_0)
	{
		this.createEmptyDirectories = bool_0;
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x00013A38 File Offset: 0x00011C38
	public string GetPassword()
	{
		return this.password;
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x00013A40 File Offset: 0x00011C40
	public void SetPassword(string string_0)
	{
		this.password = string_0;
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x00013A49 File Offset: 0x00011C49
	public GInterface40 GetNameTransform()
	{
		return this.entryFactory.GetRecoveredType03711143_1668();
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x00013A56 File Offset: 0x00011C56
	public void SetNameTransform(GInterface40 ginterface40_0)
	{
		this.entryFactory.Method1669(ginterface40_0);
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x00013A64 File Offset: 0x00011C64
	public GInterface44 GetEntryFactory()
	{
		return this.entryFactory;
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x00013A6C File Offset: 0x00011C6C
	public void SetEntryFactory(GInterface44 ginterface44_0)
	{
		if (ginterface44_0 == null)
		{
			this.entryFactory = new GClass410();
			return;
		}
		this.entryFactory = ginterface44_0;
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x00013A84 File Offset: 0x00011C84
	public GEnum79 GetUseZip64()
	{
		return this.useZip64;
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x00013A8C File Offset: 0x00011C8C
	public void SetUseZip64(GEnum79 genum79_0)
	{
		this.useZip64 = genum79_0;
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x00013A95 File Offset: 0x00011C95
	public bool GetRestoreDateTimeOnExtract()
	{
		return this.restoreDateTimeOnExtract;
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x00013A9D File Offset: 0x00011C9D
	public void SetRestoreDateTimeOnExtract(bool bool_0)
	{
		this.restoreDateTimeOnExtract = bool_0;
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x00013AA6 File Offset: 0x00011CA6
	public bool GetRestoreAttributesOnExtract()
	{
		return this.restoreAttributesOnExtract;
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x00013AAE File Offset: 0x00011CAE
	public void SetRestoreAttributesOnExtract(bool bool_0)
	{
		this.restoreAttributesOnExtract = bool_0;
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x00013AB7 File Offset: 0x00011CB7
	public void Method5854(string string_0, string string_1, bool bool_0, string string_2, string string_3)
	{
		this.Method5854(File.Create(string_0), string_1, bool_0, string_2, string_3);
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x00013ACB File Offset: 0x00011CCB
	public void Method5854(string string_0, string string_1, bool bool_0, string string_2)
	{
		this.Method5854(File.Create(string_0), string_1, bool_0, string_2, null);
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x00075D1C File Offset: 0x00073F1C
	public void Method5854(Stream stream_0, string string_0, bool bool_0, string string_1, string string_2)
	{
		this.SetNameTransform(new GClass430(string_0));
		this.sourceDirectory = string_0;
		using (this.zipOutputStream = new GStream6(stream_0))
		{
			if (this.password != null)
			{
				this.zipOutputStream._000F_200B_2004_2005_2008_2005_2003_2000_2003_200A_2007_2002_2005_2006_2002_2005_2008_2002_2009_2000_200A_2006_2009_2004(this.password);
			}
			this.zipOutputStream._0002_2003_2006_2000_200B_200B_2000_2006_200B_2000_2006(this.GetUseZip64());
			GClass402 gclass = new GClass402(string_1, string_2);
			gclass.processFile = (GDelegate63)Delegate.Combine(gclass.processFile, new GDelegate63(this.ProcessFile));
			if (this.GetCreateEmptyDirectories())
			{
				gclass.processDirectory = (GDelegate61)Delegate.Combine(gclass.processDirectory, new GDelegate61(this.ProcessDirectory));
			}
			if (this.events != null)
			{
				if (this.events._recoveredType20139320 != null)
				{
					gclass.fileFailure = (GDelegate66)Delegate.Combine(gclass.fileFailure, this.events._recoveredType20139320);
				}
				if (this.events._recoveredType09649319 != null)
				{
					gclass.directoryFailure = (GDelegate64)Delegate.Combine(gclass.directoryFailure, this.events._recoveredType09649319);
				}
			}
			gclass.Scan(string_0, bool_0);
		}
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x00013ADE File Offset: 0x00011CDE
	public void Method5857(string string_0, string string_1, string string_2)
	{
		this.Method5857(string_0, string_1, (GClass401.GEnum73)2, null, string_2, null, this.restoreDateTimeOnExtract);
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x00075E54 File Offset: 0x00074054
	public void Method5857(string string_0, string string_1, GClass401.GEnum73 genum73_0, GClass401.GDelegate58 gdelegate58_0, string string_2, string string_3, bool bool_0)
	{
		Stream stream_ = File.Open(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		this.Method5857(stream_, string_1, genum73_0, gdelegate58_0, string_2, string_3, bool_0, true);
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x00075E80 File Offset: 0x00074080
	public void Method5857(Stream stream_0, string string_0, GClass401.GEnum73 genum73_0, GClass401.GDelegate58 gdelegate58_0, string string_1, string string_2, bool bool_0, bool bool_1)
	{
		if (genum73_0 == (GClass401.GEnum73)0 && gdelegate58_0 == null)
		{
			throw new ArgumentNullException("confirmDelegate");
		}
		this.targetDirectory = string_0;
		this.continueRunning = true;
		this.overwriteMode = genum73_0;
		this.confirmDelegate = gdelegate58_0;
		this.extractNameTransform = new GClass426(string_0);
		this.fileFilter = new GClass409(string_1);
		this.directoryFilter = new GClass409(string_2);
		this.restoreDateTimeOnExtract = bool_0;
		using (this.zipFile = new GClass444(stream_0))
		{
			if (this.password != null)
			{
				this.zipFile.SetPassword(this.password);
			}
			this.zipFile.SetIsStreamOwner(bool_1);
			IEnumerator enumerator = this.zipFile.GetEnumerator();
			while (this.continueRunning && enumerator.MoveNext())
			{
				GClass443 gclass2 = (GClass443)enumerator.Current;
				if (gclass2.Method12824())
				{
					if (this.directoryFilter.Method11363(Path.GetDirectoryName(gclass2.GetText9996_12802())) && this.fileFilter.Method11363(gclass2.GetText9996_12802()))
					{
						this.ExtractEntry(gclass2);
					}
				}
				else if (gclass2.Method12823() && this.directoryFilter.Method11363(gclass2.GetText9996_12802()) && this.GetCreateEmptyDirectories())
				{
					this.ExtractEntry(gclass2);
				}
			}
		}
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x00075FD0 File Offset: 0x000741D0
	private void ProcessDirectory(object sender, GEventArgs6 e)
	{
		if (!e.GetFlag6029_7765() && this.GetCreateEmptyDirectories())
		{
			if (this.events != null)
			{
				this.events.Method11829(e.GetText9562_12245(), e.GetFlag6029_7765());
			}
			if (e.GetFlag9563_12246() && e.GetText9562_12245() != this.sourceDirectory)
			{
				GClass443 gclass443_ = this.entryFactory.Method16832(e.GetText9562_12245());
				this.zipOutputStream._0003_2001_2009_2004_2006_2007_2000_2005_2008_2005_2001_2007_2002_2000_2005_2006_2008_2005_2004_2002_2004_2001_2005_2007_2007(gclass443_);
			}
		}
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x00076048 File Offset: 0x00074248
	private void ProcessFile(object sender, GEventArgs5 e)
	{
		if (this.events != null && this.events._recoveredType08789316 != null)
		{
			this.events._recoveredType08789316(sender, e);
		}
		if (!e.GetFlag9563_12246())
		{
			return;
		}
		try
		{
			using (FileStream fileStream = File.Open(e.GetText9562_12245(), FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				GClass443 gclass443_ = this.entryFactory.Method16802(e.GetText9562_12245());
				this.zipOutputStream._0003_2001_2009_2004_2006_2007_2000_2005_2008_2005_2001_2007_2002_2000_2005_2006_2008_2005_2004_2002_2004_2001_2005_2007_2007(gclass443_);
				this.WriteEntryData(e.GetText9562_12245(), fileStream);
			}
		}
		catch (Exception exception_)
		{
			if (this.events == null)
			{
				this.continueRunning = false;
				throw;
			}
			this.continueRunning = this.events.Method11826(e.GetText9562_12245(), exception_);
		}
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x00076118 File Offset: 0x00074318
	private void WriteEntryData(string string_0, Stream stream_0)
	{
		if (stream_0 == null)
		{
			throw new ArgumentNullException("#=zls9YYyc=");
		}
		if (this.copyBuffer == null)
		{
			this.copyBuffer = new byte[4096];
		}
		if (this.events != null && this.events._recoveredType03709317 != null)
		{
			GClass415.Method2548(stream_0, this.zipOutputStream, this.copyBuffer, this.events._recoveredType03709317, this.events.GetTimeSpan9321_11830(), this, string_0);
		}
		else
		{
			GClass415.Method2548(stream_0, this.zipOutputStream, this.copyBuffer);
		}
		if (this.events != null)
		{
			this.continueRunning = this.events.Method11828(string_0);
		}
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x000761B8 File Offset: 0x000743B8
	private void ExtractFileEntry(GClass443 gclass443_0, string string_0)
	{
		bool flag = true;
		if (this.overwriteMode != (GClass401.GEnum73)2 && File.Exists(string_0))
		{
			flag = (this.overwriteMode == (GClass401.GEnum73)0 && this.confirmDelegate != null && this.confirmDelegate(string_0));
		}
		if (!flag)
		{
			return;
		}
		if (this.events != null)
		{
			this.continueRunning = this.events.Method11827(gclass443_0.GetText9996_12802());
		}
		if (!this.continueRunning)
		{
			return;
		}
		try
		{
			using (FileStream fileStream = File.Create(string_0))
			{
				if (this.copyBuffer == null)
				{
					this.copyBuffer = new byte[4096];
				}
				if (this.events != null && this.events._recoveredType03709317 != null)
				{
					GClass415.Method2548(this.zipFile.Method13289(gclass443_0), fileStream, this.copyBuffer, this.events._recoveredType03709317, this.events.GetTimeSpan9321_11830(), this, gclass443_0.GetText9996_12802(), gclass443_0.Method12803());
				}
				else
				{
					GClass415.Method2548(this.zipFile.Method13289(gclass443_0), fileStream, this.copyBuffer);
				}
				if (this.events != null)
				{
					this.continueRunning = this.events.Method11828(gclass443_0.GetText9996_12802());
				}
			}
			if (this.restoreDateTimeOnExtract)
			{
				File.SetLastWriteTime(string_0, gclass443_0.Method12800());
			}
			if (this.GetRestoreAttributesOnExtract() && gclass443_0.Method12788() && gclass443_0.Method12785() != -1)
			{
				FileAttributes fileAttributes = (FileAttributes)gclass443_0.Method12785();
				fileAttributes &= (FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.Archive | FileAttributes.Normal);
				File.SetAttributes(string_0, fileAttributes);
			}
		}
		catch (Exception exception_)
		{
			if (this.events == null)
			{
				this.continueRunning = false;
				throw;
			}
			this.continueRunning = this.events.Method11826(string_0, exception_);
		}
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x00076364 File Offset: 0x00074564
	private void ExtractEntry(GClass443 gclass443_0)
	{
		bool flag = gclass443_0.Method12825();
		string text = gclass443_0.GetText9996_12802();
		if (flag)
		{
			try
			{
				if (gclass443_0.Method12824())
				{
					text = this.extractNameTransform.Method10309(text);
				}
				else if (gclass443_0.Method12823())
				{
					text = this.extractNameTransform.Method10308(text);
				}
				flag = (text != null && text.Length != 0 && !text.Contains("..\\") && !text.Contains("../"));
				if (!Path.GetFullPath(text).Contains(Path.GetFullPath(this.targetDirectory)))
				{
					flag = false;
				}
			}
			catch (Exception exception_)
			{
				this.HandleFailure(gclass443_0, text, exception_);
				flag = false;
			}
		}
		string path = null;
		if (flag)
		{
			path = ((!gclass443_0.Method12823()) ? Path.GetDirectoryName(Path.GetFullPath(text)) : text);
		}
		if (flag && !Directory.Exists(path) && (!gclass443_0.Method12823() || this.GetCreateEmptyDirectories()))
		{
			try
			{
				Directory.CreateDirectory(path);
			}
			catch (Exception exception_2)
			{
				flag = false;
				if (!this.HandleFailure(gclass443_0, text, exception_2))
				{
					this.continueRunning = false;
					throw;
				}
			}
		}
		if (flag && gclass443_0.Method12824())
		{
			this.ExtractFileEntry(gclass443_0, text);
		}
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x00076494 File Offset: 0x00074694
	private bool HandleFailure(GClass443 gclass443_0, string string_0, Exception exception_0)
	{
		if (this.events == null)
		{
			return false;
		}
		if (gclass443_0.Method12824())
		{
			this.continueRunning = this.events.Method11826(string_0, exception_0);
		}
		else if (gclass443_0.Method12823())
		{
			this.continueRunning = this.events.Method11825(string_0, exception_0);
		}
		return true;
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x00013AF2 File Offset: 0x00011CF2
	private static int GetFileAttributesValue(FileInfo fileInfo_0)
	{
		return (int)fileInfo_0.Attributes;
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x00013AFA File Offset: 0x00011CFA
	private static bool IsValidPath(string string_0)
	{
		return string_0 != null && string_0.Length > 0 && string_0.IndexOfAny(Path.GetInvalidPathChars()) < 0;
	}

	// Token: 0x04000A26 RID: 2598
	private bool continueRunning;

	// Token: 0x04000A27 RID: 2599
	private byte[] copyBuffer;

	// Token: 0x04000A28 RID: 2600
	private GStream6 zipOutputStream;

	// Token: 0x04000A29 RID: 2601
	private GClass444 zipFile;

	// Token: 0x04000A2A RID: 2602
	private string sourceDirectory;

	// Token: 0x04000A2B RID: 2603
	private GClass409 fileFilter;

	// Token: 0x04000A2C RID: 2604
	private GClass409 directoryFilter;

	// Token: 0x04000A2D RID: 2605
	private GClass401.GEnum73 overwriteMode;

	// Token: 0x04000A2E RID: 2606
	private GClass401.GDelegate58 confirmDelegate;

	// Token: 0x04000A2F RID: 2607
	private bool restoreDateTimeOnExtract;

	// Token: 0x04000A30 RID: 2608
	private bool restoreAttributesOnExtract;

	// Token: 0x04000A31 RID: 2609
	private bool createEmptyDirectories;

	// Token: 0x04000A32 RID: 2610
	private GClass436 events;

	// Token: 0x04000A33 RID: 2611
	private GInterface44 entryFactory = new GClass410();

	// Token: 0x04000A34 RID: 2612
	private GInterface40 extractNameTransform;

	// Token: 0x04000A35 RID: 2613
	private GEnum79 useZip64 = (GEnum79)2;

	// Token: 0x04000A36 RID: 2614
	private string password;

	// Token: 0x04000A37 RID: 2615
	private string targetDirectory;

	// Token: 0x020002D3 RID: 723
	public enum GEnum73
	{

	}

	// Token: 0x020002D4 RID: 724
	// (Invoke) Token: 0x060015A6 RID: 5542
	public delegate bool GDelegate58(string string_0);
}
