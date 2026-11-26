using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000CA RID: 202
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GClass473 : GClass470
{
	// Token: 0x0600052B RID: 1323 RVA: 0x00045EF0 File Offset: 0x000440F0
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		GClass473.Method9553(object_0.GetType());
		GClass54 gclass = gclass102_0.Method1759() as GClass54;
		string string_ = (string)GClass473._recoveredType13757484.Method7912(object_0, "Key");
		object obj = GClass473._recoveredType13757484.Method7912(object_0, "Value");
		Type type = (obj != null) ? obj.GetType() : null;
		gclass92_0.WriteStartObject();
		gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName("Key") : "Key");
		gclass92_0.WriteValue(string_);
		gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName("Type") : "Type");
		gclass92_0.WriteValue((type != null) ? type.FullName : null);
		gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName("Value") : "Value");
		if (type != null)
		{
			string string_2;
			if (GClass106.Method12846(obj, type, out string_2))
			{
				gclass92_0.WriteValue(string_2);
			}
			else
			{
				gclass92_0.WriteValue(obj);
			}
		}
		else
		{
			gclass92_0.WriteNull();
		}
		gclass92_0.WriteEndObject();
	}

	// Token: 0x0600052C RID: 1324 RVA: 0x00045FF8 File Offset: 0x000441F8
	private static void Method9552(GClass86 gclass86_0, string string_0)
	{
		gclass86_0.Method2843();
		if (gclass86_0.GetTokenType() == GEnum108.PropertyName)
		{
			object value = gclass86_0.GetValue();
			if (string.Equals((value != null) ? value.ToString() : null, string_0, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
		}
		throw new GException3("Expected JSON property '{0}'.".Method6825(CultureInfo.InvariantCulture, string_0));
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x00046048 File Offset: 0x00044248
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		GClass473.Method9553(type_0);
		object obj = GClass473._recoveredType13757484.RecoveredType10456129(Array.Empty<object>());
		GClass473.Method9552(gclass86_0, "Key");
		gclass86_0.Method2843();
		GClass171 recoveredType = GClass473._recoveredType13757484;
		object object_ = obj;
		string string_ = "Key";
		object value = gclass86_0.GetValue();
		recoveredType.Method7913(object_, string_, (value != null) ? value.ToString() : null);
		GClass473.Method9552(gclass86_0, "Type");
		gclass86_0.Method2843();
		object value2 = gclass86_0.GetValue();
		Type type = Type.GetType((value2 != null) ? value2.ToString() : null);
		GClass473.Method9552(gclass86_0, "Value");
		gclass86_0.Method2843();
		GClass473._recoveredType13757484.Method7913(obj, "Value", gclass102_0.Method3841(gclass86_0, type));
		gclass86_0.Method2843();
		return obj;
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x0000908C File Offset: 0x0000728C
	private static void Method9553(Type type_0)
	{
		if (GClass473._recoveredType13757484 == null)
		{
			GClass473._recoveredType13757484 = GClass171.Method7915(type_0, new string[]
			{
				"Key",
				"Value"
			});
		}
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x000090B6 File Offset: 0x000072B6
	public override bool CanConvert(Type type_0)
	{
		return type_0.Method6716("System.Data.EntityKeyMember", false);
	}

	// Token: 0x04000413 RID: 1043
	[GAttribute17(2)]
	private static GClass171 _recoveredType13757484;
}
