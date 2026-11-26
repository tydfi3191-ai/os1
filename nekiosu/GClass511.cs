using System;
using System.Runtime.InteropServices;

// Token: 0x020003C7 RID: 967
[ComVisible(false)]
public sealed class GClass511
{
	// Token: 0x06001ED0 RID: 7888 RVA: 0x00006D4B File Offset: 0x00004F4B
	private GClass511()
	{
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x0009D8EC File Offset: 0x0009BAEC
	public GClass511(IntPtr intptr_0)
	{
		if (intptr_0 != IntPtr.Zero)
		{
			GClass511 gclass = (GClass511)Marshal.PtrToStructure(intptr_0, typeof(GClass511));
			this.version = gclass.version;
			this.formatc = gclass.formatc;
			this.formats = new GClass510[this.formatc];
			this.Method14385(this.formatc, intptr_0);
		}
	}

	// Token: 0x06001ED2 RID: 7890 RVA: 0x000196D8 File Offset: 0x000178D8
	internal GClass511(int int_0, GClass510[] gclass510_0)
	{
		this.version = int_0;
		this.formatc = gclass510_0.Length;
		this.formats = gclass510_0;
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x000196F7 File Offset: 0x000178F7
	internal GClass511(int int_0, int int_1, IntPtr intptr_0)
	{
		this.version = int_0;
		this.formatc = int_1;
		if (intptr_0 != IntPtr.Zero)
		{
			this.formats = new GClass510[int_1];
			this.Method14385(this.formatc, intptr_0);
		}
	}

	// Token: 0x06001ED4 RID: 7892 RVA: 0x0009D958 File Offset: 0x0009BB58
	private void Method14385(int int_0, IntPtr intptr_0)
	{
		for (int i = 0; i < int_0; i++)
		{
			this.formats[i] = (GClass510)Marshal.PtrToStructure(intptr_0, typeof(GClass510));
			intptr_0 = new IntPtr(intptr_0.ToInt64() + (long)Marshal.SizeOf(this.formats[i]));
		}
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x00019733 File Offset: 0x00017933
	public override string ToString()
	{
		return string.Format("{0}, {1}", this.version, this.formatc);
	}

	// Token: 0x04000F3A RID: 3898
	public int formatc;

	// Token: 0x04000F3B RID: 3899
	public GClass510[] formats;

	// Token: 0x04000F3C RID: 3900
	public int version;
}
