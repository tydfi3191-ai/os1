using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020001CA RID: 458
[GAttribute18(1)]
[GAttribute17(0)]
[ComVisible(false)]
public sealed class GClass485 : GClass482
{
	// Token: 0x06000E91 RID: 3729 RVA: 0x00060AC8 File Offset: 0x0005ECC8
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		long long_;
		if (object_0 is DateTime)
		{
			long_ = GClass125.Method2113(((DateTime)object_0).ToUniversalTime());
		}
		else
		{
			if (!(object_0 is DateTimeOffset))
			{
				throw new GException3("Expected date object value.");
			}
			long_ = GClass125.Method2113(((DateTimeOffset)object_0).ToUniversalTime().UtcDateTime);
		}
		gclass92_0.WriteStartConstructor("Date");
		gclass92_0.WriteValue(long_);
		gclass92_0.WriteEndConstructor();
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x00060B3C File Offset: 0x0005ED3C
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (gclass86_0.GetTokenType() != GEnum108.Null)
		{
			if (gclass86_0.GetTokenType() == GEnum108.StartConstructor)
			{
				object value = gclass86_0.GetValue();
				if (string.Equals((value != null) ? value.ToString() : null, "Date", StringComparison.Ordinal))
				{
					DateTime dateTime;
					string string_;
					if (!GClass148.Method4465(gclass86_0, out dateTime, out string_))
					{
						throw GException3.Method1687(gclass86_0, string_);
					}
					if ((GClass279.IsNullableType(type_0) ? Nullable.GetUnderlyingType(type_0) : type_0) == typeof(DateTimeOffset))
					{
						return new DateTimeOffset(dateTime);
					}
					return dateTime;
				}
			}
			throw GException3.Method1687(gclass86_0, "Unexpected token or value when parsing date. Token: {0}, Value: {1}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType(), gclass86_0.GetValue()));
		}
		if (!GClass279.IsNullable(type_0))
		{
			throw GException3.Method1687(gclass86_0, "Cannot convert null value to {0}.".Method6825(CultureInfo.InvariantCulture, type_0));
		}
		return null;
	}
}
