using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000C1 RID: 193
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(1)]
public sealed class GClass471 : GClass470
{
	// Token: 0x06000510 RID: 1296 RVA: 0x0004568C File Offset: 0x0004388C
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		byte[] byte_ = this.Method5640(object_0);
		gclass92_0.WriteValue(byte_);
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x000456B4 File Offset: 0x000438B4
	private byte[] Method5640(object object_0)
	{
		if (object_0.GetType().FullName == "System.Data.Linq.Binary")
		{
			GClass471.Method5641(object_0.GetType());
			return (byte[])GClass471._recoveredType13754491.Method7912(object_0, "ToArray");
		}
		if (!(object_0 is SqlBinary))
		{
			throw new GException3("Unexpected value type when writing binary: {0}".Method6825(CultureInfo.InvariantCulture, object_0.GetType()));
		}
		return ((SqlBinary)object_0).Value;
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00008F3B File Offset: 0x0000713B
	private static void Method5641(Type type_0)
	{
		if (GClass471._recoveredType13754491 == null)
		{
			GClass471._recoveredType13754491 = GClass171.Method7915(type_0, type_0.GetConstructor(new Type[]
			{
				typeof(byte[])
			}), new string[]
			{
				"ToArray"
			});
		}
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x0004572C File Offset: 0x0004392C
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() == GEnum108.Null)
		{
			if (!GClass279.IsNullable(type_0))
			{
				throw GException3.Method1687(gclass86_0, "Cannot convert null value to {0}.".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			return null;
		}
		else
		{
			byte[] array;
			if (gclass86_0.GetTokenType() == GEnum108.StartArray)
			{
				array = this.Method5642(gclass86_0);
			}
			else
			{
				if (gclass86_0.GetTokenType() != GEnum108.String)
				{
					throw GException3.Method1687(gclass86_0, "Unexpected token parsing binary. Expected String or StartArray, got {0}.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
				}
				array = Convert.FromBase64String(gclass86_0.GetValue().ToString());
			}
			Type type = GClass279.IsNullableType(type_0) ? Nullable.GetUnderlyingType(type_0) : type_0;
			if (type.FullName == "System.Data.Linq.Binary")
			{
				GClass471.Method5641(type);
				return GClass471._recoveredType13754491.RecoveredType10456129(new object[]
				{
					array
				});
			}
			if (!(type == typeof(SqlBinary)))
			{
				throw GException3.Method1687(gclass86_0, "Unexpected object type when writing binary: {0}".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			return new SqlBinary(array);
		}
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x0004582C File Offset: 0x00043A2C
	private byte[] Method5642(GClass86 gclass86_0)
	{
		List<byte> list = new List<byte>();
		while (gclass86_0.Read())
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.Comment)
			{
				if (tokenType != GEnum108.Integer)
				{
					if (tokenType != GEnum108.EndArray)
					{
						throw GException3.Method1687(gclass86_0, "Unexpected token when reading bytes: {0}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
					}
					return list.ToArray();
				}
				else
				{
					list.Add(Convert.ToByte(gclass86_0.GetValue(), CultureInfo.InvariantCulture));
				}
			}
		}
		throw GException3.Method1687(gclass86_0, "Unexpected end when reading bytes.");
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x00008F76 File Offset: 0x00007176
	public override bool CanConvert(Type type_0)
	{
		return type_0.FullName == "System.Data.Linq.Binary" || type_0 == typeof(SqlBinary) || type_0 == typeof(SqlBinary?);
	}

	// Token: 0x04000402 RID: 1026
	[GAttribute17(2)]
	private static GClass171 _recoveredType13754491;
}
