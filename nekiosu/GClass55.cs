using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001B8 RID: 440
[GAttribute18(1)]
[GAttribute17(0)]
[ComVisible(false)]
public sealed class GClass55 : GClass54
{
	// Token: 0x06000E14 RID: 3604 RVA: 0x0005FE34 File Offset: 0x0005E034
	public GClass55()
	{
		GClass258 gclass = new GClass258();
		gclass.SetProcessDictionaryKeys(true);
		gclass.SetOverrideSpecifiedNames(true);
		base.NamingStrategy = gclass;
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x0005FE64 File Offset: 0x0005E064
	public override GClass262 ResolveContract(Type type_0)
	{
		if (type_0 == null)
		{
			throw new ArgumentNullException("type");
		}
		GStruct31<Type, Type> key = new GStruct31<Type, Type>(base.GetType(), type_0);
		Dictionary<GStruct31<Type, Type>, GClass262> dictionary = GClass55.dictionary2;
		GClass262 gclass;
		if (dictionary == null || !dictionary.TryGetValue(key, out gclass))
		{
			gclass = this.CreateContract(type_0);
			object obj = GClass55.value2;
			lock (obj)
			{
				dictionary = GClass55.dictionary2;
				Dictionary<GStruct31<Type, Type>, GClass262> dictionary2 = (dictionary != null) ? new Dictionary<GStruct31<Type, Type>, GClass262>(dictionary) : new Dictionary<GStruct31<Type, Type>, GClass262>();
				dictionary2[key] = gclass;
				GClass55.dictionary2 = dictionary2;
			}
		}
		return gclass;
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x0000F555 File Offset: 0x0000D755
	internal override GClass130 GetNameTable()
	{
		return GClass55._recoveredType13979486;
	}

	// Token: 0x040006DF RID: 1759
	private static readonly object value2 = new object();

	// Token: 0x040006E0 RID: 1760
	private static readonly GClass130 _recoveredType13979486 = new GClass130();

	// Token: 0x040006E1 RID: 1761
	[GAttribute17(new byte[]
	{
		2,
		0,
		1,
		1,
		1
	})]
	private static Dictionary<GStruct31<Type, Type>, GClass262> dictionary2;
}
