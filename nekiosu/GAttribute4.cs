using System;
using System.Runtime.InteropServices;

// Token: 0x020000DB RID: 219
[AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GAttribute4 : Attribute
{
	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000949F File Offset: 0x0000769F
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public object[] ConverterParameters
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.converterParameters;
		}
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x000094A7 File Offset: 0x000076A7
	public GAttribute4(Type type_0)
	{
		if (type_0 == null)
		{
			throw new ArgumentNullException("#=zko$2e0E=");
		}
		this.converterType = type_0;
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x000094CA File Offset: 0x000076CA
	public GAttribute4(Type type_0, params object[] object_0) : this(type_0)
	{
		this.converterParameters = object_0;
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x000094DA File Offset: 0x000076DA
	public Type GetConverterType()
	{
		return this.converterType;
	}

	// Token: 0x04000434 RID: 1076
	private readonly Type converterType;

	// Token: 0x04000435 RID: 1077
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private readonly object[] converterParameters;
}
