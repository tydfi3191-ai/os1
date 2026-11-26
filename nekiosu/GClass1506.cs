using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000B6F RID: 2927
public sealed class GClass1506
{
	// Token: 0x060050BC RID: 20668 RVA: 0x00204FD0 File Offset: 0x002031D0
	internal GClass1506(string string_2, GClass1506 gclass1506_1)
	{
		string[] array = string_2.Split(new char[]
		{
			Path.DirectorySeparatorChar
		});
		this.string_0 = array[array.Length - 1];
		this.string_1 = string_2;
		this.list_1 = new List<GClass1506>();
		this.list_0 = new List<GClass1051>();
		this.gclass1506_0 = gclass1506_1;
		GClass1506 gclass = this;
		while (gclass.gclass1506_0 != null)
		{
			this.int_0++;
			gclass = gclass.gclass1506_0;
		}
	}

	// Token: 0x04003D43 RID: 15683
	internal List<GClass1051> list_0;

	// Token: 0x04003D44 RID: 15684
	internal List<GClass1506> list_1;

	// Token: 0x04003D45 RID: 15685
	internal int int_0;

	// Token: 0x04003D46 RID: 15686
	internal string string_0;

	// Token: 0x04003D47 RID: 15687
	internal string string_1;

	// Token: 0x04003D48 RID: 15688
	internal GClass1506 gclass1506_0;
}
