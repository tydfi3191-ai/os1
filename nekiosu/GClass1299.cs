using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020009B1 RID: 2481
[ComVisible(false)]
public sealed class GClass1299 : GClass1298
{
	// Token: 0x06004589 RID: 17801 RVA: 0x000318DB File Offset: 0x0002FADB
	public GClass1299(string string_0, string string_1) : base(string_1, Array.Empty<object>())
	{
		this.idleTimeoutMs *= 2;
		this.filePath = string_0;
	}

	// Token: 0x0600458A RID: 17802 RVA: 0x001C2D90 File Offset: 0x001C0F90
	protected override Stream CreateResponseStream()
	{
		string directoryName = Path.GetDirectoryName(this.filePath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		return new FileStream(this.filePath, FileMode.Create, FileAccess.Write, FileShare.Write, 32768);
	}

	// Token: 0x0600458B RID: 17803 RVA: 0x000318FE File Offset: 0x0002FAFE
	protected override void Finish(Exception exception_0 = null)
	{
		Stream responseStream = this.responseStream;
		if (responseStream != null)
		{
			responseStream.Close();
		}
		if (exception_0 != null)
		{
			GClass605.smethod_19(this.filePath);
		}
		base.Finish(exception_0);
	}

	// Token: 0x040032E9 RID: 13033
	public string filePath;
}
