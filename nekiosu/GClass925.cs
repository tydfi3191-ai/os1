using System;
using System.Reflection;

// Token: 0x02000657 RID: 1623
public class GClass925 : MarshalByRefObject
{
	// Token: 0x06003178 RID: 12664 RVA: 0x00025442 File Offset: 0x00023642
	public GAttribute22[] LoadAssemblyAttributes(string string_0)
	{
		return Assembly.LoadFrom(string_0).GetCustomAttributes(typeof(GAttribute22), false) as GAttribute22[];
	}
}
