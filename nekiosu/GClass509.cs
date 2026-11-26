using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x020003C3 RID: 963
[ComVisible(false)]
[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
public class GClass509
{
	// Token: 0x17000215 RID: 533
	// (get) Token: 0x06001ECB RID: 7883 RVA: 0x00019636 File Offset: 0x00017836
	public byte[] Value
	{
		[CompilerGenerated]
		get
		{
			return this.byteArray;
		}
	}

	// Token: 0x06001ECC RID: 7884 RVA: 0x0001963E File Offset: 0x0001783E
	public GClass509(byte[] byte_0)
	{
		GClass228.Method12216(byte_0, "value");
		if (byte_0.Length != 12)
		{
			throw new ArgumentException("An ObjectId must be 12 bytes", "value");
		}
		this.byteArray = byte_0;
	}

	// Token: 0x04000EDB RID: 3803
	private readonly byte[] byteArray;
}
