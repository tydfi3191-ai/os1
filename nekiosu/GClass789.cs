using System;
using System.Collections.Generic;

// Token: 0x02000589 RID: 1417
public class GClass789 : MarshalByRefObject
{
	// Token: 0x06002BCD RID: 11213 RVA: 0x00021516 File Offset: 0x0001F716
	public GClass789(GEnum137 genum137_1, string string_2) : this(-1, genum137_1, string_2, 0, null)
	{
	}

	// Token: 0x06002BCE RID: 11214 RVA: 0x0010D2A8 File Offset: 0x0010B4A8
	public GClass789(int int_1, GEnum137 genum137_1, string string_2, int int_2, GDelegate79 gdelegate79_1)
	{
		this.int_0 = int_1;
		this.genum137_0 = genum137_1;
		this.string_0 = string_2;
		this.string_1 = "http://osu.offline.invalid/web/osu-gethelp.php?p=" + int_2.ToString();
		this.gdelegate79_0 = gdelegate79_1;
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x00006E54 File Offset: 0x00005054
	public virtual void _0008_200A_200B_2000_2005_200B_200B_2000_2000_200B_200B_2002_2008_200B()
	{
	}

	// Token: 0x06002BD0 RID: 11216 RVA: 0x00021523 File Offset: 0x0001F723
	public bool _0002_2002_2003_2006_200A_2006_2002_200B_2008_2007_2004_200A_2000_2004_2008_2006_2004_2004()
	{
		return this.gdelegate79_0 != null && this.gdelegate79_0();
	}

	// Token: 0x0400200F RID: 8207
	public readonly string string_0;

	// Token: 0x04002010 RID: 8208
	public readonly GEnum137 genum137_0;

	// Token: 0x04002011 RID: 8209
	public int int_0;

	// Token: 0x04002012 RID: 8210
	public readonly string string_1;

	// Token: 0x04002013 RID: 8211
	public readonly List<GClass1055> list_0 = new List<GClass1055>();

	// Token: 0x04002014 RID: 8212
	public readonly GDelegate79 gdelegate79_0;
}
