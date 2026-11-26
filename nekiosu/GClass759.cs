using System;
using System.Collections.Generic;

// Token: 0x0200056B RID: 1387
public abstract class GClass759 : MarshalByRefObject
{
	// Token: 0x06002A68 RID: 10856 RVA: 0x00020906 File Offset: 0x0001EB06
	public GClass759()
	{
		this.list_0 = new List<GClass789>();
	}

	// Token: 0x06002A69 RID: 10857
	public abstract GEnum131 _0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000();

	// Token: 0x06002A6A RID: 10858 RVA: 0x00020919 File Offset: 0x0001EB19
	public List<GClass789> _000F_2003_2007_2008_2001_2009_2000_2007_2008_200A_2001_2002_2009_200A_2007_2007_2003_2005(GClass1094 gclass1094_0)
	{
		this.list_0.Clear();
		this._000E_2000_2004_2001_2006_2006_2000_2005_2007_2009_2007_2000_2005_200B_200A_2004_2007_2002_2003_2001_2003_2005_200A_2007_200B(gclass1094_0);
		return this.list_0;
	}

	// Token: 0x06002A6B RID: 10859
	protected abstract void _000E_2000_2004_2001_2006_2006_2000_2005_2007_2009_2007_2000_2005_200B_200A_2004_2007_2002_2003_2001_2003_2005_200A_2007_200B(GClass1094 gclass1094_0);

	// Token: 0x04001F0C RID: 7948
	public List<GClass789> list_0;
}
