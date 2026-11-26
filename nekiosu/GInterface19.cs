using System;
using System.Runtime.InteropServices;

// Token: 0x020001AA RID: 426
[GAttribute18(1)]
[ComVisible(false)]
public interface GInterface19
{
	// Token: 0x06000DD2 RID: 3538
	Type BindToType([GAttribute17(2)] string assemblyName, string typeName);

	// Token: 0x06000DD3 RID: 3539
	[GAttribute18(2)]
	void BindToName([GAttribute17(1)] Type serializedType, out string assemblyName, out string typeName);
}
