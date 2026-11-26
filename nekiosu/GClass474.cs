using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000CB RID: 203
[ComVisible(false)]
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass474 : GClass470
{
	// Token: 0x1700002D RID: 45
	// (get) Token: 0x06000531 RID: 1329 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x00006E54 File Offset: 0x00005054
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x000090C7 File Offset: 0x000072C7
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		return this.Method10631(gclass86_0);
	}

	// Token: 0x06000534 RID: 1332 RVA: 0x00046100 File Offset: 0x00044300
	[return: GAttribute17(2)]
	private object Method10631(GClass86 gclass86_0)
	{
		if (!gclass86_0.Method2847())
		{
			throw GException3.Method1687(gclass86_0, "Unexpected end when reading ExpandoObject.");
		}
		GEnum108 tokenType = gclass86_0.GetTokenType();
		if (tokenType == GEnum108.StartObject)
		{
			return this.Method10633(gclass86_0);
		}
		if (tokenType == GEnum108.StartArray)
		{
			return this.Method10632(gclass86_0);
		}
		if (GClass71.IsPrimitiveToken(gclass86_0.GetTokenType()))
		{
			return gclass86_0.GetValue();
		}
		throw GException3.Method1687(gclass86_0, "Unexpected token when converting ExpandoObject: {0}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x00046174 File Offset: 0x00044374
	private object Method10632(GClass86 gclass86_0)
	{
		IList<object> list = new List<object>();
		while (gclass86_0.Read())
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.Comment)
			{
				if (tokenType == GEnum108.EndArray)
				{
					return list;
				}
				object item = this.Method10631(gclass86_0);
				list.Add(item);
			}
		}
		throw GException3.Method1687(gclass86_0, "Unexpected end when reading ExpandoObject.");
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x000461C0 File Offset: 0x000443C0
	private object Method10633(GClass86 gclass86_0)
	{
		IDictionary<string, object> dictionary = new ExpandoObject();
		while (gclass86_0.Read())
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.PropertyName)
			{
				if (tokenType == GEnum108.EndObject)
				{
					return dictionary;
				}
			}
			else
			{
				string key = gclass86_0.GetValue().ToString();
				if (!gclass86_0.Read())
				{
					throw GException3.Method1687(gclass86_0, "Unexpected end when reading ExpandoObject.");
				}
				object value = this.Method10631(gclass86_0);
				dictionary[key] = value;
			}
		}
		throw GException3.Method1687(gclass86_0, "Unexpected end when reading ExpandoObject.");
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x000090D0 File Offset: 0x000072D0
	public override bool CanConvert(Type type_0)
	{
		return type_0 == typeof(ExpandoObject);
	}
}
