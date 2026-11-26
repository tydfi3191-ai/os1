using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002D1 RID: 721
[ComVisible(false)]
public sealed class GClass424 : GClass423
{
	// Token: 0x0600157F RID: 5503 RVA: 0x00013980 File Offset: 0x00011B80
	public GClass424(GClass444 gclass444_0, GEnum76 genum76_0) : base(genum76_0)
	{
		if (gclass444_0.GetName() == null)
		{
			throw new GException13("Cant handle non file archives");
		}
		this.fileName = gclass444_0.GetName();
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x000139A8 File Offset: 0x00011BA8
	public GClass424(GClass444 gclass444_0) : this(gclass444_0, (GEnum76)0)
	{
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x00075B20 File Offset: 0x00073D20
	public override Stream Method7557()
	{
		if (this.temporaryName != null)
		{
			this.temporaryName = GClass424.GetTempFileName(this.temporaryName, true);
			this.temporaryStream = File.Open(this.temporaryName, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
		}
		else
		{
			this.temporaryName = Path.GetTempFileName();
			this.temporaryStream = File.Open(this.temporaryName, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
		}
		return this.temporaryStream;
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x00075B84 File Offset: 0x00073D84
	public override Stream Method7558()
	{
		if (this.temporaryStream == null)
		{
			throw new GException13("No temporary stream has been created");
		}
		string tempFileName = GClass424.GetTempFileName(this.fileName, false);
		bool flag = false;
		Stream result;
		try
		{
			this.temporaryStream.Close();
			File.Move(this.fileName, tempFileName);
			File.Move(this.temporaryName, this.fileName);
			flag = true;
			File.Delete(tempFileName);
			result = File.Open(this.fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		catch (Exception)
		{
			if (!flag)
			{
				File.Move(tempFileName, this.fileName);
				File.Delete(this.temporaryName);
			}
			throw;
		}
		return result;
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x00075C24 File Offset: 0x00073E24
	public override Stream Method7559(Stream stream_0)
	{
		stream_0.Close();
		this.temporaryName = GClass424.GetTempFileName(this.fileName, true);
		File.Copy(this.fileName, this.temporaryName, true);
		this.temporaryStream = new FileStream(this.temporaryName, FileMode.Open, FileAccess.ReadWrite);
		return this.temporaryStream;
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x000139B2 File Offset: 0x00011BB2
	public override Stream Method7560(Stream stream_0)
	{
		if (stream_0 != null && stream_0.CanWrite)
		{
			return stream_0;
		}
		if (stream_0 != null)
		{
			stream_0.Close();
		}
		return new FileStream(this.fileName, FileMode.Open, FileAccess.ReadWrite);
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x000139D7 File Offset: 0x00011BD7
	public override void Method7561()
	{
		if (this.temporaryStream != null)
		{
			this.temporaryStream.Close();
		}
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x00075C74 File Offset: 0x00073E74
	private static string GetTempFileName(string string_0, bool bool_0)
	{
		string text = null;
		if (string_0 == null)
		{
			text = Path.GetTempFileName();
		}
		else
		{
			int num = 0;
			int second = DateTime.Now.Second;
			while (text == null)
			{
				num++;
				string text2 = string.Format("{0}.{1}{2}.tmp", string_0, second, num);
				if (!File.Exists(text2))
				{
					if (bool_0)
					{
						try
						{
							using (File.Create(text2))
							{
							}
							text = text2;
							continue;
						}
						catch
						{
							second = DateTime.Now.Second;
							continue;
						}
					}
					text = text2;
				}
			}
		}
		return text;
	}

	// Token: 0x04000A23 RID: 2595
	private Stream temporaryStream;

	// Token: 0x04000A24 RID: 2596
	private string fileName;

	// Token: 0x04000A25 RID: 2597
	private string temporaryName;
}
