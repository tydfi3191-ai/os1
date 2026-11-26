using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000C1A RID: 3098
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("96406BD9-2B2B-11d3-B36B-00C04F6108FF")]
[SuppressUnmanagedCodeSecurity]
public interface GInterface59
{
	// Token: 0x06005424 RID: 21540
	uint Method8180([MarshalAs(UnmanagedType.LPWStr)] [In] string string_0);

	// Token: 0x06005425 RID: 21541
	uint Method8181();

	// Token: 0x06005426 RID: 21542
	uint Method8182();
}
