using System;
using System.Runtime.Serialization;

// Token: 0x02000159 RID: 345
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass167 : GInterface19
{
	// Token: 0x06000BEC RID: 3052 RVA: 0x0000DBC2 File Offset: 0x0000BDC2
	public GClass167(SerializationBinder serializationBinder_0)
	{
		this.serializationBinder2 = serializationBinder_0;
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x0000DBD1 File Offset: 0x0000BDD1
	public Type BindToType([GAttribute17(2)] string assemblyName, string typeName)
	{
		return this.serializationBinder2.BindToType(assemblyName, typeName);
	}

	// Token: 0x06000BEE RID: 3054 RVA: 0x0000DBE0 File Offset: 0x0000BDE0
	[GAttribute18(2)]
	public void BindToName([GAttribute17(1)] Type serializedType, out string assemblyName, out string typeName)
	{
		this.serializationBinder2.BindToName(serializedType, out assemblyName, out typeName);
	}

	// Token: 0x040005CE RID: 1486
	public readonly SerializationBinder serializationBinder2;
}
