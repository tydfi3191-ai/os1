using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020000CC RID: 204
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GClass475 : GClass470
{
	// Token: 0x06000539 RID: 1337 RVA: 0x0004622C File Offset: 0x0004442C
	private static GClass171 Method7927(Type type_0)
	{
		Type[] genericArguments = type_0.GetGenericArguments();
		Type type = ((IList<Type>)genericArguments)[0];
		Type type2 = ((IList<Type>)genericArguments)[1];
		return GClass171.Method7915(type_0, type_0.GetConstructor(new Type[]
		{
			type,
			type2
		}), new string[]
		{
			"Key",
			"Value"
		});
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x00046280 File Offset: 0x00044480
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		GClass171 gclass = GClass475._recoveredType08386138.Method4701(object_0.GetType());
		GClass54 gclass2 = gclass102_0.Method1759() as GClass54;
		gclass92_0.WriteStartObject();
		gclass92_0.WritePropertyName((gclass2 != null) ? gclass2.GetResolvedPropertyName("Key") : "Key");
		gclass102_0.Method3848(gclass92_0, gclass.Method7912(object_0, "Key"), gclass.Method7914("Key"));
		gclass92_0.WritePropertyName((gclass2 != null) ? gclass2.GetResolvedPropertyName("Value") : "Value");
		gclass102_0.Method3848(gclass92_0, gclass.Method7912(object_0, "Value"), gclass.Method7914("Value"));
		gclass92_0.WriteEndObject();
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x00046334 File Offset: 0x00044534
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() != GEnum108.Null)
		{
			object obj = null;
			object obj2 = null;
			gclass86_0.Method2843();
			Type gparam_ = GClass279.IsNullableType(type_0) ? Nullable.GetUnderlyingType(type_0) : type_0;
			GClass171 gclass = GClass475._recoveredType08386138.Method4701(gparam_);
			GClass262 gclass2 = gclass102_0.Method1759().ResolveContract(gclass.Method7914("Key"));
			GClass262 gclass3 = gclass102_0.Method1759().ResolveContract(gclass.Method7914("Value"));
			while (gclass86_0.GetTokenType() == GEnum108.PropertyName)
			{
				string a = gclass86_0.GetValue().ToString();
				if (string.Equals(a, "Key", StringComparison.OrdinalIgnoreCase))
				{
					gclass86_0.Method2844(gclass2, false);
					obj = gclass102_0.Method3841(gclass86_0, gclass2.GetUnderlyingType());
				}
				else if (string.Equals(a, "Value", StringComparison.OrdinalIgnoreCase))
				{
					gclass86_0.Method2844(gclass3, false);
					obj2 = gclass102_0.Method3841(gclass86_0, gclass3.GetUnderlyingType());
				}
				else
				{
					gclass86_0.Skip();
				}
				gclass86_0.Method2843();
			}
			return gclass.RecoveredType10456129(new object[]
			{
				obj,
				obj2
			});
		}
		if (!GClass279.IsNullableType(type_0))
		{
			throw GException3.Method1687(gclass86_0, "Cannot convert null value to KeyValuePair.");
		}
		return null;
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x0004644C File Offset: 0x0004464C
	public override bool CanConvert(Type type_0)
	{
		Type type = GClass279.IsNullableType(type_0) ? Nullable.GetUnderlyingType(type_0) : type_0;
		return type.Method6714() && type.Method6705() && type.GetGenericTypeDefinition() == typeof(KeyValuePair<, >);
	}

	// Token: 0x04000414 RID: 1044
	private static readonly GClass151<Type, GClass171> _recoveredType08386138 = new GClass151<Type, GClass171>(new Func<Type, GClass171>(GClass475.Method7927));
}
