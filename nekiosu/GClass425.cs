using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002FA RID: 762
[ComVisible(false)]
public sealed class GClass425 : GClass423
{
	// Token: 0x060016E2 RID: 5858 RVA: 0x0001476B File Offset: 0x0001296B
	public GClass425() : base((GEnum76)1)
	{
	}

	// Token: 0x060016E3 RID: 5859 RVA: 0x00014774 File Offset: 0x00012974
	public GClass425(GEnum76 genum76_0) : base(genum76_0)
	{
	}

	// Token: 0x060016E4 RID: 5860 RVA: 0x0001477D File Offset: 0x0001297D
	public MemoryStream GetMemoryStream5856_7556()
	{
		return this.memoryStream2;
	}

	// Token: 0x060016E5 RID: 5861 RVA: 0x00014785 File Offset: 0x00012985
	public override Stream Method7557()
	{
		this.memoryStream = new MemoryStream();
		return this.memoryStream;
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x00014798 File Offset: 0x00012998
	public override Stream Method7558()
	{
		if (this.memoryStream == null)
		{
			throw new GException13("No temporary stream has been created");
		}
		this.memoryStream2 = new MemoryStream(this.memoryStream.ToArray());
		return this.memoryStream2;
	}

	// Token: 0x060016E7 RID: 5863 RVA: 0x000147C9 File Offset: 0x000129C9
	public override Stream Method7559(Stream stream_0)
	{
		this.memoryStream = new MemoryStream();
		stream_0.Position = 0L;
		GClass415.Method2548(stream_0, this.memoryStream, new byte[4096]);
		return this.memoryStream;
	}

	// Token: 0x060016E8 RID: 5864 RVA: 0x0007A518 File Offset: 0x00078718
	public override Stream Method7560(Stream stream_0)
	{
		Stream stream;
		if (stream_0 != null && stream_0.CanWrite)
		{
			stream = stream_0;
		}
		else
		{
			stream = new MemoryStream();
			if (stream_0 != null)
			{
				stream_0.Position = 0L;
				GClass415.Method2548(stream_0, stream, new byte[4096]);
				stream_0.Close();
			}
		}
		return stream;
	}

	// Token: 0x060016E9 RID: 5865 RVA: 0x00014801 File Offset: 0x00012A01
	public override void Method7561()
	{
		if (this.memoryStream != null)
		{
			this.memoryStream.Close();
		}
	}

	// Token: 0x04000ACD RID: 2765
	private MemoryStream memoryStream;

	// Token: 0x04000ACE RID: 2766
	private MemoryStream memoryStream2;
}
