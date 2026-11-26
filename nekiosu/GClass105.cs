using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.Serialization;

// Token: 0x02000105 RID: 261
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass105 : GClass104
{
	// Token: 0x06000904 RID: 2308 RVA: 0x0000BC14 File Offset: 0x00009E14
	public GClass105(GClass102 gclass102_0) : base(gclass102_0)
	{
	}

	// Token: 0x06000905 RID: 2309 RVA: 0x00051FE8 File Offset: 0x000501E8
	public void Method11644(GClass86 gclass86_0, object object_0)
	{
		GClass228.Method12216(object_0, "target");
		Type type = object_0.GetType();
		GClass262 gclass = this.jsonSerializer2._recoveredType21142968.ResolveContract(type);
		if (!gclass86_0.Method2847())
		{
			throw GException3.Method1687(gclass86_0, "No JSON content found.");
		}
		if (gclass86_0.GetTokenType() == GEnum108.StartArray)
		{
			if (gclass._recoveredType17440783 == (GEnum44)2)
			{
				GClass264 gclass2 = (GClass264)gclass;
				object obj;
				if (!gclass2.GetFlag4646_5831())
				{
					obj = (IList)object_0;
				}
				else
				{
					obj = gclass2.CreateWrapper(object_0);
				}
				this.Method11675((IList)obj, gclass86_0, gclass2, null, null);
				return;
			}
			throw GException3.Method1687(gclass86_0, "Cannot populate JSON array onto type '{0}'.".Method6825(CultureInfo.InvariantCulture, type));
		}
		else
		{
			if (gclass86_0.GetTokenType() != GEnum108.StartObject)
			{
				throw GException3.Method1687(gclass86_0, "Unexpected initial token '{0}' when populating object. Expected JSON object or array.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
			}
			gclass86_0.Method2843();
			string string_ = null;
			if (this.jsonSerializer2.Method1773() != (GEnum36)2 && gclass86_0.GetTokenType() == GEnum108.PropertyName && string.Equals(gclass86_0.GetValue().ToString(), "$id", StringComparison.Ordinal))
			{
				gclass86_0.Method2843();
				object value = gclass86_0.GetValue();
				string_ = ((value != null) ? value.ToString() : null);
				gclass86_0.Method2843();
			}
			if (gclass._recoveredType17440783 == (GEnum44)5)
			{
				GClass266 gclass3 = (GClass266)gclass;
				object obj2;
				if (!gclass3.GetFlag4184_5369())
				{
					obj2 = (IDictionary)object_0;
				}
				else
				{
					obj2 = gclass3.Method5373(object_0);
				}
				this.Method11672((IDictionary)obj2, gclass86_0, gclass3, null, string_);
				return;
			}
			if (gclass._recoveredType17440783 != (GEnum44)1)
			{
				throw GException3.Method1687(gclass86_0, "Cannot populate JSON object onto type '{0}'.".Method6825(CultureInfo.InvariantCulture, type));
			}
			this.Method11683(object_0, gclass86_0, (GClass268)gclass, null, string_);
			return;
		}
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x0000BC1D File Offset: 0x00009E1D
	[GAttribute18(2)]
	private GClass262 Method11645(Type type_0)
	{
		if (type_0 == null)
		{
			return null;
		}
		return this.Method11646(type_0);
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x0000BC31 File Offset: 0x00009E31
	private GClass262 Method11646(Type type_0)
	{
		return this.jsonSerializer2._recoveredType21142968.ResolveContract(type_0);
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x00052184 File Offset: 0x00050384
	[GAttribute18(2)]
	public object Method11647([GAttribute17(1)] GClass86 gclass86_0, Type type_0, bool bool_0)
	{
		if (gclass86_0 == null)
		{
			throw new ArgumentNullException("reader");
		}
		GClass262 gclass = this.Method11645(type_0);
		object result;
		try
		{
			GClass470 gclass2 = this.Method11654(gclass, null, null, null);
			if (gclass86_0.GetTokenType() == GEnum108.None && !gclass86_0.Method2845(gclass, gclass2 != null))
			{
				if (gclass != null && !gclass.isNullable)
				{
					throw GException3.Method1687(gclass86_0, "No JSON content found and type '{0}' is not nullable.".Method6825(CultureInfo.InvariantCulture, gclass.GetUnderlyingType()));
				}
				result = null;
			}
			else
			{
				object obj = (gclass2 == null || !gclass2.CanRead) ? this.Method11651(gclass86_0, type_0, gclass, null, null, null, null) : this.Method11680(gclass2, gclass86_0, type_0, null);
				if (bool_0)
				{
					while (gclass86_0.Read())
					{
						if (gclass86_0.GetTokenType() != GEnum108.Comment)
						{
							throw GException3.Method1687(gclass86_0, "Additional text found in JSON string after finishing deserializing object.");
						}
					}
				}
				result = obj;
			}
		}
		catch (Exception exception_)
		{
			if (!base.Method4120(null, gclass, null, gclass86_0 as GInterface5, gclass86_0.Path, exception_))
			{
				base.Method4119();
				throw;
			}
			this.Method11690(gclass86_0, false, 0);
			result = null;
		}
		return result;
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x0000BC44 File Offset: 0x00009E44
	private GClass103 Method11648()
	{
		if (this._recoveredType03193201 == null)
		{
			this._recoveredType03193201 = new GClass103(this);
		}
		return this._recoveredType03193201;
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x00052284 File Offset: 0x00050484
	[GAttribute18(2)]
	private GClass495 Method11649([GAttribute17(1)] GClass86 gclass86_0, GClass262 gclass262_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		if (gclass262_0 != null)
		{
			if (gclass262_0.GetUnderlyingType() == typeof(GClass502))
			{
				return GClass502.Create(gclass86_0);
			}
			if (gclass86_0.GetTokenType() == GEnum108.Null && !(gclass262_0.GetUnderlyingType() == typeof(GClass501)) && !(gclass262_0.GetUnderlyingType() == typeof(GClass495)))
			{
				return null;
			}
		}
		GClass495 gclass2;
		using (GClass95 gclass = new GClass95())
		{
			gclass.WriteToken(gclass86_0);
			gclass2 = gclass.Method11875();
		}
		if (gclass262_0 != null && gclass2 != null && !gclass262_0.GetUnderlyingType().IsAssignableFrom(gclass2.GetType()))
		{
			throw GException3.Method1687(gclass86_0, "Deserialized JSON type '{0}' is not compatible with expected type '{1}'.".Method6825(CultureInfo.InvariantCulture, gclass2.GetType().FullName, gclass262_0.GetUnderlyingType().FullName));
		}
		return gclass2;
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x00052370 File Offset: 0x00050570
	private GClass495 Method11650(GClass86 gclass86_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		GClass95 gclass = new GClass95();
		try
		{
			gclass.WriteStartObject();
			for (;;)
			{
				if (gclass86_0.GetTokenType() == GEnum108.PropertyName)
				{
					string string_ = (string)gclass86_0.GetValue();
					if (!gclass86_0.Method2846())
					{
						goto IL_6A;
					}
					if (!this.Method11685(gclass86_0, string_))
					{
						gclass.WritePropertyName(string_);
						gclass.WriteToken(gclass86_0, true, true, false);
					}
				}
				else if (gclass86_0.GetTokenType() != GEnum108.Comment)
				{
					break;
				}
				if (!gclass86_0.Read())
				{
					goto Block_4;
				}
			}
			gclass.WriteEndObject();
			return gclass.Method11875();
			Block_4:
			IL_6A:
			throw GException3.Method1687(gclass86_0, "Unexpected end when deserializing object.");
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		GClass495 result;
		return result;
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x0005241C File Offset: 0x0005061C
	[GAttribute18(2)]
	private object Method11651([GAttribute17(1)] GClass86 gclass86_0, Type type_0, GClass262 gclass262_0, GClass200 gclass200_0, GClass263 gclass263_0, GClass200 gclass200_1, object object_0)
	{
		if (gclass262_0 != null && gclass262_0._recoveredType17440783 == (GEnum44)8)
		{
			return this.Method11649(gclass86_0, gclass262_0);
		}
		for (;;)
		{
			switch (gclass86_0.GetTokenType())
			{
			case GEnum108.StartObject:
				goto IL_78;
			case GEnum108.StartArray:
				goto IL_8A;
			case GEnum108.StartConstructor:
				goto IL_99;
			case GEnum108.Comment:
				if (gclass86_0.Read())
				{
					continue;
				}
				goto IL_B5;
			case GEnum108.Raw:
				goto IL_C1;
			case GEnum108.Integer:
			case GEnum108.Float:
			case GEnum108.Boolean:
			case GEnum108.Date:
			case GEnum108.Bytes:
				goto IL_165;
			case GEnum108.String:
				goto IL_D2;
			case GEnum108.Null:
			case GEnum108.Undefined:
				goto IL_113;
			}
			break;
		}
		goto IL_140;
		IL_78:
		return this.Method11655(gclass86_0, type_0, gclass262_0, gclass200_0, gclass263_0, gclass200_1, object_0);
		IL_8A:
		return this.Method11660(gclass86_0, type_0, gclass262_0, gclass200_0, object_0, null);
		IL_99:
		string object_ = gclass86_0.GetValue().ToString();
		return this.Method11662(gclass86_0, object_, CultureInfo.InvariantCulture, gclass262_0, type_0);
		IL_B5:
		throw GException3.Method1687(gclass86_0, "Unexpected end when deserializing object.");
		IL_C1:
		return new GClass502((string)gclass86_0.GetValue());
		IL_D2:
		string text = (string)gclass86_0.GetValue();
		if (type_0 == typeof(byte[]))
		{
			return Convert.FromBase64String(text);
		}
		if (GClass105.Method11652(type_0, gclass262_0, text))
		{
			return null;
		}
		return this.Method11662(gclass86_0, text, CultureInfo.InvariantCulture, gclass262_0, type_0);
		IL_113:
		if (type_0 == typeof(DBNull))
		{
			return DBNull.Value;
		}
		return this.Method11662(gclass86_0, gclass86_0.GetValue(), CultureInfo.InvariantCulture, gclass262_0, type_0);
		IL_140:
		throw GException3.Method1687(gclass86_0, "Unexpected token while deserializing object: " + gclass86_0.GetTokenType().ToString());
		IL_165:
		return this.Method11662(gclass86_0, gclass86_0.GetValue(), CultureInfo.InvariantCulture, gclass262_0, type_0);
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x000525A4 File Offset: 0x000507A4
	[GAttribute18(2)]
	private static bool Method11652(Type type_0, GClass262 gclass262_0, [GAttribute17(1)] string string_0)
	{
		return GClass164.Method6824(string_0) && type_0 != null && type_0 != typeof(string) && type_0 != typeof(object) && gclass262_0 != null && gclass262_0.isNullable;
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x000525F4 File Offset: 0x000507F4
	internal string Method11653(GClass262 gclass262_0)
	{
		switch (gclass262_0._recoveredType17440783)
		{
		case (GEnum44)1:
		case (GEnum44)5:
		case (GEnum44)6:
		case (GEnum44)7:
			return "JSON object (e.g. {\"name\":\"value\"})";
		case (GEnum44)2:
			return "JSON array (e.g. [1,2,3])";
		case (GEnum44)3:
			return "JSON primitive value (e.g. string, number, boolean, null)";
		case (GEnum44)4:
			return "JSON string value";
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0005264C File Offset: 0x0005084C
	[GAttribute18(2)]
	private GClass470 Method11654(GClass262 gclass262_0, GClass470 gclass470_0, GClass263 gclass263_0, GClass200 gclass200_0)
	{
		GClass470 result = null;
		if (gclass470_0 != null)
		{
			result = gclass470_0;
		}
		else if (((gclass200_0 != null) ? gclass200_0.GetJsonConverter7784_9923() : null) != null)
		{
			result = gclass200_0.GetJsonConverter7784_9923();
		}
		else if (((gclass263_0 != null) ? gclass263_0.GetItemConverter() : null) != null)
		{
			result = gclass263_0.GetItemConverter();
		}
		else if (gclass262_0 != null)
		{
			if (gclass262_0.Converter != null)
			{
				result = gclass262_0.Converter;
			}
			else
			{
				GClass470 gclass = this.jsonSerializer2.Method3855(gclass262_0.GetUnderlyingType());
				if (gclass != null)
				{
					result = gclass;
				}
				else if (gclass262_0.InternalConverter != null)
				{
					result = gclass262_0.InternalConverter;
				}
			}
		}
		return result;
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x000526D0 File Offset: 0x000508D0
	[GAttribute18(2)]
	private object Method11655([GAttribute17(1)] GClass86 gclass86_0, Type type_0, GClass262 gclass262_0, GClass200 gclass200_0, GClass263 gclass263_0, GClass200 gclass200_1, object object_0)
	{
		Type type = type_0;
		string text;
		if (this.jsonSerializer2.Method1773() == (GEnum36)2)
		{
			gclass86_0.Method2843();
			text = null;
		}
		else if (this.jsonSerializer2.Method1773() == (GEnum36)1)
		{
			GClass89 gclass = gclass86_0 as GClass89;
			if (gclass == null)
			{
				gclass = (GClass89)GClass495.ReadFrom(gclass86_0).CreateReader();
				gclass.Culture = gclass86_0.Culture;
				gclass.SetDateFormatString(gclass86_0.GetDateFormatString());
				gclass.SetDateParseHandling(gclass86_0.GetDateParseHandling());
				gclass.SetDateTimeZoneHandling(gclass86_0.GetDateTimeZoneHandling());
				gclass.SetFloatParseHandling(gclass86_0.GetFloatParseHandling());
				gclass.SetSupportMultipleContent(gclass86_0.GetSupportMultipleContent());
				gclass.Method2843();
				gclass86_0 = gclass;
			}
			object result;
			if (this.Method11656(gclass, ref type, ref gclass262_0, gclass200_0, gclass263_0, gclass200_1, object_0, out result, out text))
			{
				return result;
			}
		}
		else
		{
			gclass86_0.Method2843();
			object result2;
			if (this.Method11657(gclass86_0, ref type, ref gclass262_0, gclass200_0, gclass263_0, gclass200_1, object_0, out result2, out text))
			{
				return result2;
			}
		}
		if (this.Method11661(gclass262_0))
		{
			return this.Method11650(gclass86_0);
		}
		switch (gclass262_0._recoveredType17440783)
		{
		case (GEnum44)1:
		{
			bool flag = false;
			GClass268 gclass268_ = (GClass268)gclass262_0;
			object obj = (object_0 == null || (!(type == type_0) && !type.IsAssignableFrom(object_0.GetType()))) ? this.Method11682(gclass86_0, gclass268_, gclass200_0, gclass200_1, text, out flag) : object_0;
			if (flag)
			{
				return obj;
			}
			return this.Method11683(obj, gclass86_0, gclass268_, gclass200_0, text);
		}
		case (GEnum44)3:
		{
			GClass270 gclass262_ = (GClass270)gclass262_0;
			if (this.jsonSerializer2.Method1773() != (GEnum36)2 && gclass86_0.GetTokenType() == GEnum108.PropertyName && string.Equals(gclass86_0.GetValue().ToString(), "$value", StringComparison.Ordinal))
			{
				gclass86_0.Method2843();
				if (gclass86_0.GetTokenType() == GEnum108.StartObject)
				{
					throw GException3.Method1687(gclass86_0, "Unexpected token when deserializing primitive value: " + gclass86_0.GetTokenType().ToString());
				}
				object result3 = this.Method11651(gclass86_0, type, gclass262_, gclass200_0, null, null, object_0);
				gclass86_0.Method2843();
				return result3;
			}
			break;
		}
		case (GEnum44)5:
		{
			GClass266 gclass2 = (GClass266)gclass262_0;
			if (object_0 != null)
			{
				object obj2;
				if (!gclass2.GetFlag4184_5369() && object_0 is IDictionary)
				{
					obj2 = (IDictionary)object_0;
				}
				else
				{
					obj2 = gclass2.Method5373(object_0);
				}
				return this.Method11672((IDictionary)obj2, gclass86_0, gclass2, gclass200_0, text);
			}
			bool flag2;
			IDictionary dictionary = this.Method11669(gclass86_0, gclass2, out flag2);
			if (flag2)
			{
				if (text != null)
				{
					throw GException3.Method1687(gclass86_0, "Cannot preserve reference to readonly dictionary, or dictionary created from a non-default constructor: {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType()));
				}
				if (gclass262_0.Method1376().Count > 0)
				{
					throw GException3.Method1687(gclass86_0, "Cannot call OnSerializing on readonly dictionary, or dictionary created from a non-default constructor: {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType()));
				}
				if (gclass262_0.GetOnErrorCallbacks().Count > 0)
				{
					throw GException3.Method1687(gclass86_0, "Cannot call OnError on readonly list, or dictionary created from a non-default constructor: {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType()));
				}
				if (!gclass2.Method5372())
				{
					throw GException3.Method1687(gclass86_0, "Cannot deserialize readonly or fixed size dictionary: {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType()));
				}
			}
			this.Method11672(dictionary, gclass86_0, gclass2, gclass200_0, text);
			if (flag2)
			{
				return (gclass2.RecoveredType10454191 ?? gclass2.RecoveredType10454190)(new object[]
				{
					dictionary
				});
			}
			GInterface8 ginterface = dictionary as GInterface8;
			if (ginterface != null)
			{
				return ginterface.Value7881;
			}
			return dictionary;
		}
		case (GEnum44)6:
		{
			GClass265 gclass265_ = (GClass265)gclass262_0;
			return this.Method11678(gclass86_0, gclass265_, gclass200_0, text);
		}
		case (GEnum44)7:
		{
			GClass267 gclass267_ = (GClass267)gclass262_0;
			return this.Method11676(gclass86_0, gclass267_, gclass200_0, text);
		}
		}
		string string_ = "Cannot deserialize the current JSON object (e.g. {{\"name\":\"value\"}}) into type '{0}' because the type requires a {1} to deserialize correctly." + Environment.NewLine + "To fix this error either change the JSON to a {1} or change the deserialized type so that it is a normal .NET type (e.g. not a primitive type like integer, not a collection type like an array or List<T>) that can be deserialized from a JSON object. JsonObjectAttribute can also be added to the type to force it to deserialize from a JSON object." + Environment.NewLine;
		string_ = string_.Method6825(CultureInfo.InvariantCulture, type, this.Method11653(gclass262_0));
		throw GException3.Method1687(gclass86_0, string_);
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x00052A74 File Offset: 0x00050C74
	[GAttribute18(2)]
	private bool Method11656([GAttribute17(1)] GClass89 gclass89_0, ref Type type_0, ref GClass262 gclass262_0, GClass200 gclass200_0, GClass263 gclass263_0, GClass200 gclass200_1, object object_0, out object object_1, out string string_0)
	{
		string_0 = null;
		object_1 = null;
		if (gclass89_0.GetTokenType() == GEnum108.StartObject)
		{
			GClass499 gclass = (GClass499)gclass89_0.JToken6023;
			GClass500 gclass2 = gclass.Property("$ref", StringComparison.Ordinal);
			if (gclass2 != null)
			{
				GClass495 value = gclass2.Value;
				if (value.Type != GEnum49.String && value.Type != GEnum49.Null)
				{
					throw GException3.Method1687(value, value.Path, "JSON reference {0} property must have a string or null value.".Method6825(CultureInfo.InvariantCulture, "$ref"), null);
				}
				string text = (string)gclass2;
				if (text != null)
				{
					GClass495 gclass3 = gclass2.Next ?? gclass2.Previous;
					if (gclass3 != null)
					{
						throw GException3.Method1687(gclass3, gclass3.Path, "Additional content found in JSON reference object. A JSON reference object should only have a {0} property.".Method6825(CultureInfo.InvariantCulture, "$ref"), null);
					}
					object_1 = this.jsonSerializer2.Method3854().Method11692(this, text);
					if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
					{
						this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass89_0, gclass89_0.Path, "Resolved object reference '{0}' to {1}.".Method6825(CultureInfo.InvariantCulture, text, object_1.GetType())), null);
					}
					gclass89_0.Skip();
					return true;
				}
			}
			GClass495 gclass4 = gclass["$type"];
			if (gclass4 != null)
			{
				string string_ = (string)gclass4;
				GClass86 gclass5 = gclass4.CreateReader();
				gclass5.Method2843();
				this.Method11658(gclass5, ref type_0, ref gclass262_0, gclass200_0, gclass263_0, gclass200_1, string_);
				if (gclass["$value"] != null)
				{
					for (;;)
					{
						gclass89_0.Method2843();
						if (gclass89_0.GetTokenType() == GEnum108.PropertyName)
						{
							if ((string)gclass89_0.GetValue() == "$value")
							{
								break;
							}
						}
						gclass89_0.Method2843();
						gclass89_0.Skip();
					}
					return false;
				}
			}
			GClass495 gclass6 = gclass["$id"];
			if (gclass6 != null)
			{
				string_0 = (string)gclass6;
			}
			GClass495 gclass7 = gclass["$values"];
			if (gclass7 != null)
			{
				GClass86 gclass8 = gclass7.CreateReader();
				gclass8.Method2843();
				object_1 = this.Method11660(gclass8, type_0, gclass262_0, gclass200_0, object_0, string_0);
				gclass89_0.Skip();
				return true;
			}
		}
		gclass89_0.Method2843();
		return false;
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x00052C84 File Offset: 0x00050E84
	[GAttribute18(2)]
	private bool Method11657([GAttribute17(1)] GClass86 gclass86_0, ref Type type_0, ref GClass262 gclass262_0, GClass200 gclass200_0, GClass263 gclass263_0, GClass200 gclass200_1, object object_0, out object object_1, out string string_0)
	{
		string_0 = null;
		object_1 = null;
		if (gclass86_0.GetTokenType() == GEnum108.PropertyName)
		{
			string text = gclass86_0.GetValue().ToString();
			if (text.Length > 0 && text[0] == '$')
			{
				string text2;
				do
				{
					text = gclass86_0.GetValue().ToString();
					bool flag;
					if (string.Equals(text, "$ref", StringComparison.Ordinal))
					{
						gclass86_0.Method2843();
						if (gclass86_0.GetTokenType() != GEnum108.String && gclass86_0.GetTokenType() != GEnum108.Null)
						{
							goto Block_11;
						}
						object value = gclass86_0.GetValue();
						text2 = ((value != null) ? value.ToString() : null);
						gclass86_0.Method2843();
						if (text2 != null)
						{
							goto IL_149;
						}
						flag = true;
					}
					else if (string.Equals(text, "$type", StringComparison.Ordinal))
					{
						gclass86_0.Method2843();
						string string_ = gclass86_0.GetValue().ToString();
						this.Method11658(gclass86_0, ref type_0, ref gclass262_0, gclass200_0, gclass263_0, gclass200_1, string_);
						gclass86_0.Method2843();
						flag = true;
					}
					else if (string.Equals(text, "$id", StringComparison.Ordinal))
					{
						gclass86_0.Method2843();
						object value2 = gclass86_0.GetValue();
						string_0 = ((value2 != null) ? value2.ToString() : null);
						gclass86_0.Method2843();
						flag = true;
					}
					else
					{
						if (string.Equals(text, "$values", StringComparison.Ordinal))
						{
							goto IL_1D0;
						}
						flag = false;
					}
					if (!flag)
					{
						break;
					}
				}
				while (gclass86_0.GetTokenType() == GEnum108.PropertyName);
				return false;
				Block_11:
				throw GException3.Method1687(gclass86_0, "JSON reference {0} property must have a string or null value.".Method6825(CultureInfo.InvariantCulture, "$ref"));
				IL_149:
				if (gclass86_0.GetTokenType() == GEnum108.PropertyName)
				{
					throw GException3.Method1687(gclass86_0, "Additional content found in JSON reference object. A JSON reference object should only have a {0} property.".Method6825(CultureInfo.InvariantCulture, "$ref"));
				}
				object_1 = this.jsonSerializer2.Method3854().Method11692(this, text2);
				if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
				{
					this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Resolved object reference '{0}' to {1}.".Method6825(CultureInfo.InvariantCulture, text2, object_1.GetType())), null);
				}
				return true;
				IL_1D0:
				gclass86_0.Method2843();
				object obj = this.Method11660(gclass86_0, type_0, gclass262_0, gclass200_0, object_0, string_0);
				gclass86_0.Method2843();
				object_1 = obj;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x00052E8C File Offset: 0x0005108C
	[GAttribute18(2)]
	private void Method11658([GAttribute17(1)] GClass86 gclass86_0, ref Type type_0, ref GClass262 gclass262_0, GClass200 gclass200_0, GClass263 gclass263_0, GClass200 gclass200_1, [GAttribute17(1)] string string_0)
	{
		if ((((gclass200_0 != null) ? gclass200_0.GetNullable7779_9921() : null) ?? (((gclass263_0 != null) ? gclass263_0.GetItemTypeNameHandling() : null) ?? (((gclass200_1 != null) ? gclass200_1.GetNullable7786_9927() : null) ?? this.jsonSerializer2.typeNameHandling2))) != (GEnum30)0)
		{
			GStruct31<string, string> gstruct = GClass279.SplitFullyQualifiedTypeName(string_0);
			Type type;
			try
			{
				type = this.jsonSerializer2._recoveredType20112971.BindToType(gstruct._item5821, gstruct._item5822);
			}
			catch (Exception exception_)
			{
				throw GException3.Method1687(gclass86_0, "Error resolving type specified in JSON '{0}'.".Method6825(CultureInfo.InvariantCulture, string_0), exception_);
			}
			if (type == null)
			{
				throw GException3.Method1687(gclass86_0, "Type specified in JSON '{0}' was not resolved.".Method6825(CultureInfo.InvariantCulture, string_0));
			}
			if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
			{
				this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Resolved type '{0}' to {1}.".Method6825(CultureInfo.InvariantCulture, string_0, type)), null);
			}
			if (type_0 != null && type_0 != typeof(IDynamicMetaObjectProvider) && !type_0.IsAssignableFrom(type))
			{
				throw GException3.Method1687(gclass86_0, "Type specified in JSON '{0}' is not compatible with '{1}'.".Method6825(CultureInfo.InvariantCulture, type.AssemblyQualifiedName, type_0.AssemblyQualifiedName));
			}
			type_0 = type;
			gclass262_0 = this.Method11646(type);
		}
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x00053040 File Offset: 0x00051240
	private GClass264 Method11659(GClass86 gclass86_0, Type type_0, GClass262 gclass262_0)
	{
		if (gclass262_0 == null)
		{
			throw GException3.Method1687(gclass86_0, "Could not resolve type '{0}' to a JsonContract.".Method6825(CultureInfo.InvariantCulture, type_0));
		}
		GClass264 gclass = gclass262_0 as GClass264;
		if (gclass == null)
		{
			string string_ = "Cannot deserialize the current JSON array (e.g. [1,2,3]) into type '{0}' because the type requires a {1} to deserialize correctly." + Environment.NewLine + "To fix this error either change the JSON to a {1} or change the deserialized type to an array or a type that implements a collection interface (e.g. ICollection, IList) like List<T> that can be deserialized from a JSON array. JsonArrayAttribute can also be added to the type to force it to deserialize from a JSON array." + Environment.NewLine;
			string_ = string_.Method6825(CultureInfo.InvariantCulture, type_0, this.Method11653(gclass262_0));
			throw GException3.Method1687(gclass86_0, string_);
		}
		return gclass;
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x000530A8 File Offset: 0x000512A8
	[GAttribute18(2)]
	private object Method11660([GAttribute17(1)] GClass86 gclass86_0, Type type_0, GClass262 gclass262_0, GClass200 gclass200_0, object object_0, string string_0)
	{
		if (this.Method11661(gclass262_0))
		{
			return this.Method11649(gclass86_0, gclass262_0);
		}
		GClass264 gclass = this.Method11659(gclass86_0, type_0, gclass262_0);
		if (object_0 == null)
		{
			bool flag;
			IList list = this.Method11668(gclass86_0, gclass, out flag);
			if (flag)
			{
				if (string_0 != null)
				{
					throw GException3.Method1687(gclass86_0, "Cannot preserve reference to array or readonly list, or list created from a non-default constructor: {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType()));
				}
				if (gclass262_0.Method1376().Count > 0)
				{
					throw GException3.Method1687(gclass86_0, "Cannot call OnSerializing on an array or readonly list, or list created from a non-default constructor: {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType()));
				}
				if (gclass262_0.GetOnErrorCallbacks().Count > 0)
				{
					throw GException3.Method1687(gclass86_0, "Cannot call OnError on an array or readonly list, or list created from a non-default constructor: {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType()));
				}
				if (!gclass.Method5836() && !gclass.GetIsArrayLike())
				{
					throw GException3.Method1687(gclass86_0, "Cannot deserialize readonly or fixed size list: {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType()));
				}
			}
			if (!gclass.GetIsMultidimensionalArray())
			{
				this.Method11675(list, gclass86_0, gclass, gclass200_0, string_0);
			}
			else
			{
				this.Method11673(list, gclass86_0, gclass, gclass200_0, string_0);
			}
			if (flag)
			{
				if (gclass.GetIsMultidimensionalArray())
				{
					list = GClass131.Method3181(list, gclass.GetCollectionItemType(), gclass262_0.GetCreatedType().GetArrayRank());
				}
				else
				{
					if (!gclass.GetIsArrayLike())
					{
						return (gclass.RecoveredType10454653 ?? gclass.RecoveredType10454652)(new object[]
						{
							list
						});
					}
					Array array = Array.CreateInstance(gclass.GetCollectionItemType(), list.Count);
					list.CopyTo(array, 0);
					list = array;
				}
			}
			else
			{
				GInterface9 ginterface = list as GInterface9;
				if (ginterface != null)
				{
					return ginterface.Value8359;
				}
			}
			return list;
		}
		if (!gclass.GetCanDeserialize())
		{
			throw GException3.Method1687(gclass86_0, "Cannot populate list type {0}.".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetCreatedType()));
		}
		IList ilist_;
		if (!gclass.GetFlag4646_5831())
		{
			IList list2 = object_0 as IList;
			if (list2 != null)
			{
				ilist_ = list2;
				goto IL_1CD;
			}
		}
		ilist_ = gclass.CreateWrapper(object_0);
		IL_1CD:
		return this.Method11675(ilist_, gclass86_0, gclass, gclass200_0, string_0);
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0000BC60 File Offset: 0x00009E60
	[GAttribute18(2)]
	private bool Method11661(GClass262 gclass262_0)
	{
		return gclass262_0 == null || gclass262_0.GetUnderlyingType() == typeof(object) || gclass262_0._recoveredType17440783 == (GEnum44)8 || gclass262_0.GetUnderlyingType() == typeof(IDynamicMetaObjectProvider);
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x00053290 File Offset: 0x00051490
	[GAttribute18(2)]
	private object Method11662([GAttribute17(1)] GClass86 gclass86_0, object object_0, [GAttribute17(1)] CultureInfo cultureInfo_0, GClass262 gclass262_0, Type type_0)
	{
		if (type_0 == null)
		{
			return object_0;
		}
		if (!(GClass279.GetObjectType(object_0) != type_0))
		{
			return object_0;
		}
		if (object_0 == null && gclass262_0.isNullable)
		{
			return null;
		}
		object result;
		try
		{
			if (gclass262_0.flag3)
			{
				GClass270 gclass = (GClass270)gclass262_0;
				if (gclass262_0.flag4)
				{
					string text = object_0 as string;
					if (text != null)
					{
						return GClass275.ParseEnum(gclass262_0.nonNullableUnderlyingType, null, text, false);
					}
					if (GClass111.Method1504(gclass.GetRecoveredType206110432_13502()))
					{
						return Enum.ToObject(gclass262_0.nonNullableUnderlyingType, object_0);
					}
				}
				else if (gclass262_0.nonNullableUnderlyingType == typeof(DateTime))
				{
					string text2 = object_0 as string;
					DateTime dateTime_;
					if (text2 != null && GClass125.Method2121(text2, gclass86_0.GetDateTimeZoneHandling(), gclass86_0.GetDateFormatString(), gclass86_0.Culture, out dateTime_))
					{
						return GClass125.Method2108(dateTime_, gclass86_0.GetDateTimeZoneHandling());
					}
				}
				if (object_0 is BigInteger)
				{
					BigInteger bigInteger_ = (BigInteger)object_0;
					result = GClass111.Method1497(bigInteger_, gclass262_0.nonNullableUnderlyingType);
				}
				else
				{
					result = Convert.ChangeType(object_0, gclass262_0.nonNullableUnderlyingType, cultureInfo_0);
				}
			}
			else
			{
				result = GClass111.Method1501(object_0, cultureInfo_0, gclass262_0.nonNullableUnderlyingType);
			}
		}
		catch (Exception exception_)
		{
			throw GException3.Method1687(gclass86_0, "Error converting value {0} to type '{1}'.".Method6825(CultureInfo.InvariantCulture, GClass221.Method11630(object_0), type_0), exception_);
		}
		return result;
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x00053400 File Offset: 0x00051600
	private bool Method11663(GClass200 gclass200_0, [GAttribute17(2)] GClass470 gclass470_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1, GClass86 gclass86_0, object object_0)
	{
		bool flag;
		object obj;
		GClass262 gclass262_;
		bool flag2;
		bool result;
		if (this.Method11664(gclass200_0, ref gclass470_0, gclass263_0, gclass200_1, gclass86_0, object_0, out flag, out obj, out gclass262_, out flag2, out result))
		{
			return result;
		}
		object obj2;
		if (gclass470_0 != null && gclass470_0.CanRead)
		{
			if (!flag2 && gclass200_0.GetFlag7771_9899())
			{
				obj = gclass200_0.GetRecoveredType13467767_9887().Method8005(object_0);
			}
			obj2 = this.Method11680(gclass470_0, gclass86_0, gclass200_0.GetType7762_9891(), obj);
		}
		else
		{
			obj2 = this.Method11651(gclass86_0, gclass200_0.GetType7762_9891(), gclass262_, gclass200_0, gclass263_0, gclass200_1, flag ? obj : null);
		}
		if ((!flag || obj2 != obj) && this.Method11667(gclass200_0, gclass263_0 as GClass268, obj2))
		{
			gclass200_0.GetRecoveredType13467767_9887().Method8004(object_0, obj2);
			if (gclass200_0.Action7791 != null)
			{
				if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
				{
					this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "IsSpecified for property '{0}' on {1} set to true.".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879(), gclass200_0.GetType7764_9881())), null);
				}
				gclass200_0.Action7791(object_0, true);
			}
			return true;
		}
		return flag;
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x00053520 File Offset: 0x00051720
	[GAttribute18(2)]
	private bool Method11664([GAttribute17(1)] GClass200 gclass200_0, ref GClass470 gclass470_0, GClass263 gclass263_0, GClass200 gclass200_1, [GAttribute17(1)] GClass86 gclass86_0, [GAttribute17(1)] object object_0, out bool bool_0, out object object_1, out GClass262 gclass262_0, out bool bool_1, out bool bool_2)
	{
		object_1 = null;
		bool_0 = false;
		gclass262_0 = null;
		bool_1 = false;
		bool_2 = false;
		if (gclass200_0.GetFlag7770_9897())
		{
			return true;
		}
		GEnum108 tokenType = gclass86_0.GetTokenType();
		if (gclass200_0.GetRecoveredType02517763_9877() == null)
		{
			gclass200_0.SetRecoveredType02517763_9878(this.Method11645(gclass200_0.GetType7762_9891()));
		}
		if (gclass200_0.GetNullable7778_9919().GetValueOrDefault(this.jsonSerializer2.objectCreationHandling2) != (GEnum25)2 && (tokenType == GEnum108.StartArray || tokenType == GEnum108.StartObject || gclass470_0 != null) && gclass200_0.GetFlag7771_9899())
		{
			GClass262 recoveredType02517763_ = gclass200_0.GetRecoveredType02517763_9877();
			if (recoveredType02517763_ == null || recoveredType02517763_._recoveredType17440783 != (GEnum44)8)
			{
				object_1 = gclass200_0.GetRecoveredType13467767_9887().Method8005(object_0);
				bool_1 = true;
				if (object_1 != null)
				{
					gclass262_0 = this.Method11646(object_1.GetType());
					bool_0 = (!gclass262_0.flag5 && !gclass262_0.GetUnderlyingType().Method6714());
				}
			}
		}
		if (!gclass200_0.GetFlag7772_9901() && !bool_0)
		{
			if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
			{
				this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Unable to deserialize value to non-writable property '{0}' on {1}.".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879(), gclass200_0.GetType7764_9881())), null);
			}
			return true;
		}
		if (tokenType == GEnum108.Null && base.Method4117(gclass263_0 as GClass268, gclass200_0) == (GEnum24)1)
		{
			bool_2 = true;
			return true;
		}
		if (this.Method11666(gclass200_0.GetNullable7776_9915().GetValueOrDefault(this.jsonSerializer2.defaultValueHandling2), (GEnum17)1) && !this.Method11666(gclass200_0.GetNullable7776_9915().GetValueOrDefault(this.jsonSerializer2.defaultValueHandling2), (GEnum17)2) && GClass71.IsPrimitiveToken(tokenType) && GClass221.Method11628(gclass86_0.GetValue(), gclass200_0.Method9907()))
		{
			bool_2 = true;
			return true;
		}
		if (object_1 == null)
		{
			gclass262_0 = gclass200_0.GetRecoveredType02517763_9877();
		}
		else
		{
			gclass262_0 = this.Method11646(object_1.GetType());
			if (gclass262_0 != gclass200_0.GetRecoveredType02517763_9877())
			{
				gclass470_0 = this.Method11654(gclass262_0, gclass200_0.GetJsonConverter7769_9893(), gclass263_0, gclass200_1);
			}
		}
		return false;
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x0005371C File Offset: 0x0005191C
	private void Method11665(GClass86 gclass86_0, string string_0, object object_0)
	{
		try
		{
			if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
			{
				this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Read object reference Id '{0}' for {1}.".Method6825(CultureInfo.InvariantCulture, string_0, object_0.GetType())), null);
			}
			this.jsonSerializer2.Method3854().Method11694(this, string_0, object_0);
		}
		catch (Exception exception_)
		{
			throw GException3.Method1687(gclass86_0, "Error reading object reference '{0}'.".Method6825(CultureInfo.InvariantCulture, string_0), exception_);
		}
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x000090FA File Offset: 0x000072FA
	private bool Method11666(GEnum17 genum17_0, GEnum17 genum17_1)
	{
		return (genum17_0 & genum17_1) == genum17_1;
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x000537B4 File Offset: 0x000519B4
	[GAttribute18(2)]
	private bool Method11667([GAttribute17(1)] GClass200 gclass200_0, GClass268 gclass268_0, object object_0)
	{
		return (object_0 != null || base.Method4117(gclass268_0, gclass200_0) != (GEnum24)1) && (!this.Method11666(gclass200_0.GetNullable7776_9915().GetValueOrDefault(this.jsonSerializer2.defaultValueHandling2), (GEnum17)1) || this.Method11666(gclass200_0.GetNullable7776_9915().GetValueOrDefault(this.jsonSerializer2.defaultValueHandling2), (GEnum17)2) || !GClass221.Method11628(object_0, gclass200_0.Method9907())) && gclass200_0.GetFlag7772_9901();
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x00053830 File Offset: 0x00051A30
	private IList Method11668(GClass86 gclass86_0, GClass264 gclass264_0, out bool bool_0)
	{
		if (!gclass264_0.GetCanDeserialize())
		{
			throw GException3.Method1687(gclass86_0, "Cannot create and populate list type {0}.".Method6825(CultureInfo.InvariantCulture, gclass264_0.GetCreatedType()));
		}
		if (gclass264_0.RecoveredType10454653 != null)
		{
			if (gclass264_0.GetFlag4651_5834())
			{
				bool_0 = true;
				return gclass264_0.CreateTemporaryCollection();
			}
			object obj = gclass264_0.RecoveredType10454653(Array.Empty<object>());
			if (gclass264_0.GetFlag4646_5831())
			{
				obj = gclass264_0.CreateWrapper(obj);
			}
			bool_0 = false;
			return (IList)obj;
		}
		else
		{
			if (gclass264_0.flag5)
			{
				bool_0 = true;
				IList list = gclass264_0.CreateTemporaryCollection();
				if (gclass264_0.GetFlag4646_5831())
				{
					list = gclass264_0.CreateWrapper(list);
				}
				return list;
			}
			if (gclass264_0.DefaultCreator != null && (!gclass264_0.GetFlag0798_1378() || this.jsonSerializer2._recoveredType14152965 == (GEnum41)1))
			{
				object obj2 = gclass264_0.DefaultCreator();
				if (gclass264_0.GetFlag4646_5831())
				{
					obj2 = gclass264_0.CreateWrapper(obj2);
				}
				bool_0 = false;
				return (IList)obj2;
			}
			if (gclass264_0.Method5836())
			{
				bool_0 = true;
				return gclass264_0.CreateTemporaryCollection();
			}
			if (!gclass264_0.isInstantiable)
			{
				throw GException3.Method1687(gclass86_0, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".Method6825(CultureInfo.InvariantCulture, gclass264_0.GetUnderlyingType()));
			}
			throw GException3.Method1687(gclass86_0, "Unable to find a constructor to use for type {0}.".Method6825(CultureInfo.InvariantCulture, gclass264_0.GetUnderlyingType()));
		}
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x00053960 File Offset: 0x00051B60
	private IDictionary Method11669(GClass86 gclass86_0, GClass266 gclass266_0, out bool bool_0)
	{
		if (gclass266_0.RecoveredType10454191 != null)
		{
			if (gclass266_0.GetFlag4188_5370())
			{
				bool_0 = true;
				return gclass266_0.Method5374();
			}
			bool_0 = false;
			return (IDictionary)gclass266_0.RecoveredType10454191(Array.Empty<object>());
		}
		else
		{
			if (gclass266_0.flag5)
			{
				bool_0 = true;
				return gclass266_0.Method5374();
			}
			if (gclass266_0.DefaultCreator != null && (!gclass266_0.GetFlag0798_1378() || this.jsonSerializer2._recoveredType14152965 == (GEnum41)1))
			{
				object obj = gclass266_0.DefaultCreator();
				if (gclass266_0.GetFlag4184_5369())
				{
					obj = gclass266_0.Method5373(obj);
				}
				bool_0 = false;
				return (IDictionary)obj;
			}
			if (gclass266_0.Method5372())
			{
				bool_0 = true;
				return gclass266_0.Method5374();
			}
			if (!gclass266_0.isInstantiable)
			{
				throw GException3.Method1687(gclass86_0, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".Method6825(CultureInfo.InvariantCulture, gclass266_0.GetUnderlyingType()));
			}
			throw GException3.Method1687(gclass86_0, "Unable to find a default constructor to use for type {0}.".Method6825(CultureInfo.InvariantCulture, gclass266_0.GetUnderlyingType()));
		}
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x00053A48 File Offset: 0x00051C48
	private void Method11670(GClass86 gclass86_0, GClass262 gclass262_0, object object_0)
	{
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Started deserializing {0}".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType())), null);
		}
		gclass262_0.Method1382(object_0, this.jsonSerializer2.streamingContext2);
	}

	// Token: 0x06000920 RID: 2336 RVA: 0x00053AB0 File Offset: 0x00051CB0
	private void Method11671(GClass86 gclass86_0, GClass262 gclass262_0, object object_0)
	{
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Finished deserializing {0}".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType())), null);
		}
		gclass262_0.Method1383(object_0, this.jsonSerializer2.streamingContext2);
	}

	// Token: 0x06000921 RID: 2337 RVA: 0x00053B18 File Offset: 0x00051D18
	private object Method11672(IDictionary idictionary_0, GClass86 gclass86_0, GClass266 gclass266_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] string string_0)
	{
		GInterface8 ginterface = idictionary_0 as GInterface8;
		object obj = (ginterface != null) ? ginterface.Value7881 : idictionary_0;
		if (string_0 != null)
		{
			this.Method11665(gclass86_0, string_0, obj);
		}
		this.Method11670(gclass86_0, gclass266_0, obj);
		int depth = gclass86_0.GetDepth();
		if (gclass266_0.GetRecoveredType02514179_5367() == null)
		{
			gclass266_0.SetRecoveredType02514179_5368(this.Method11645(gclass266_0.GetType4177_5365()));
		}
		if (gclass266_0.GetItemContract() == null)
		{
			gclass266_0.SetItemContract(this.Method11645(gclass266_0.GetType4178_5366()));
		}
		GClass470 gclass = gclass266_0.GetItemConverter() ?? this.Method11654(gclass266_0.GetItemContract(), null, gclass266_0, gclass200_0);
		GClass270 gclass2 = gclass266_0.GetRecoveredType02514179_5367() as GClass270;
		GEnum50 genum = (gclass2 != null) ? gclass2.GetRecoveredType206110432_13502() : GEnum50.Empty;
		bool flag = false;
		for (;;)
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.PropertyName)
			{
				if (tokenType == GEnum108.Comment)
				{
					goto IL_2A6;
				}
				if (tokenType != GEnum108.EndObject)
				{
					goto Block_11;
				}
				flag = true;
				goto IL_2A6;
			}
			else
			{
				object obj2 = gclass86_0.GetValue();
				if (this.Method11685(gclass86_0, obj2.ToString()))
				{
					goto IL_2A6;
				}
				try
				{
					try
					{
						if (genum - GEnum50.DateTime > 1)
						{
							if (genum - GEnum50.DateTimeOffset > 1)
							{
								object obj3;
								if (gclass266_0.GetRecoveredType02514179_5367() != null && gclass266_0.GetRecoveredType02514179_5367().flag4)
								{
									Type nonNullableUnderlyingType = gclass266_0.GetRecoveredType02514179_5367().nonNullableUnderlyingType;
									GClass54 gclass3 = this.jsonSerializer2._recoveredType21142968 as GClass54;
									obj3 = GClass275.ParseEnum(nonNullableUnderlyingType, (gclass3 != null) ? gclass3.NamingStrategy : null, obj2.ToString(), false);
								}
								else
								{
									obj3 = this.Method11662(gclass86_0, obj2, CultureInfo.InvariantCulture, gclass266_0.GetRecoveredType02514179_5367(), gclass266_0.GetType4177_5365());
								}
								obj2 = obj3;
							}
							else
							{
								DateTimeOffset dateTimeOffset;
								obj2 = (GClass125.Method2123(obj2.ToString(), gclass86_0.GetDateFormatString(), gclass86_0.Culture, out dateTimeOffset) ? dateTimeOffset : this.Method11662(gclass86_0, obj2, CultureInfo.InvariantCulture, gclass266_0.GetRecoveredType02514179_5367(), gclass266_0.GetType4177_5365()));
							}
						}
						else
						{
							DateTime dateTime;
							obj2 = (GClass125.Method2121(obj2.ToString(), gclass86_0.GetDateTimeZoneHandling(), gclass86_0.GetDateFormatString(), gclass86_0.Culture, out dateTime) ? dateTime : this.Method11662(gclass86_0, obj2, CultureInfo.InvariantCulture, gclass266_0.GetRecoveredType02514179_5367(), gclass266_0.GetType4177_5365()));
						}
					}
					catch (Exception exception_)
					{
						throw GException3.Method1687(gclass86_0, "Could not convert string '{0}' to dictionary key type '{1}'. Create a TypeConverter to convert from the string to the key type object.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetValue(), gclass266_0.GetType4177_5365()), exception_);
					}
					if (!gclass86_0.Method2845(gclass266_0.GetItemContract(), gclass != null))
					{
						throw GException3.Method1687(gclass86_0, "Unexpected end when deserializing object.");
					}
					object value = (gclass == null || !gclass.CanRead) ? this.Method11651(gclass86_0, gclass266_0.GetType4178_5366(), gclass266_0.GetItemContract(), null, gclass266_0, gclass200_0, null) : this.Method11680(gclass, gclass86_0, gclass266_0.GetType4178_5366(), null);
					idictionary_0[obj2] = value;
					goto IL_2A6;
				}
				catch (Exception exception_2)
				{
					if (!base.Method4120(obj, gclass266_0, obj2, gclass86_0 as GInterface5, gclass86_0.Path, exception_2))
					{
						throw;
					}
					this.Method11690(gclass86_0, true, depth);
					goto IL_2A6;
				}
			}
			IL_289:
			if (!gclass86_0.Read())
			{
				break;
			}
			continue;
			IL_2A6:
			if (!flag)
			{
				goto IL_289;
			}
			break;
		}
		goto IL_2D2;
		Block_11:
		throw GException3.Method1687(gclass86_0, "Unexpected token when deserializing object: " + gclass86_0.GetTokenType().ToString());
		IL_2D2:
		if (!flag)
		{
			this.Method11674(gclass86_0, gclass266_0, obj, "Unexpected end when deserializing object.");
		}
		this.Method11671(gclass86_0, gclass266_0, obj);
		return obj;
	}

	// Token: 0x06000922 RID: 2338 RVA: 0x00053E48 File Offset: 0x00052048
	private object Method11673(IList ilist_0, GClass86 gclass86_0, GClass264 gclass264_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] string string_0)
	{
		int arrayRank = gclass264_0.GetUnderlyingType().GetArrayRank();
		if (string_0 != null)
		{
			this.Method11665(gclass86_0, string_0, ilist_0);
		}
		this.Method11670(gclass86_0, gclass264_0, ilist_0);
		GClass262 gclass262_ = this.Method11645(gclass264_0.GetCollectionItemType());
		GClass470 gclass = this.Method11654(gclass262_, null, gclass264_0, gclass200_0);
		int? num = null;
		Stack<IList> stack = new Stack<IList>();
		stack.Push(ilist_0);
		IList list = ilist_0;
		bool flag = false;
		for (;;)
		{
			int depth = gclass86_0.GetDepth();
			if (stack.Count == arrayRank)
			{
				try
				{
					if (!gclass86_0.Method2845(gclass262_, gclass != null))
					{
						goto IL_218;
					}
					GEnum108 tokenType = gclass86_0.GetTokenType();
					if (tokenType != GEnum108.Comment)
					{
						if (tokenType == GEnum108.EndArray)
						{
							stack.Pop();
							list = stack.Peek();
							num = null;
						}
						else
						{
							object value = (gclass == null || !gclass.CanRead) ? this.Method11651(gclass86_0, gclass264_0.GetCollectionItemType(), gclass262_, null, gclass264_0, gclass200_0, null) : this.Method11680(gclass, gclass86_0, gclass264_0.GetCollectionItemType(), null);
							list.Add(value);
						}
					}
				}
				catch (Exception exception_)
				{
					GStruct29 gstruct = gclass86_0.Method2806(depth);
					if (!base.Method4120(ilist_0, gclass264_0, gstruct.number, gclass86_0 as GInterface5, gclass86_0.Path, exception_))
					{
						throw;
					}
					this.Method11690(gclass86_0, true, depth + 1);
					if (num != null)
					{
						int? num2 = num;
						int number = gstruct.number;
						if (num2.GetValueOrDefault() == number & num2 != null)
						{
							throw GException3.Method1687(gclass86_0, "Infinite loop detected from error handling.", exception_);
						}
					}
					num = new int?(gstruct.number);
				}
			}
			else
			{
				if (!gclass86_0.Read())
				{
					goto IL_218;
				}
				GEnum108 tokenType = gclass86_0.GetTokenType();
				if (tokenType != GEnum108.StartArray)
				{
					if (tokenType != GEnum108.Comment)
					{
						if (tokenType != GEnum108.EndArray)
						{
							break;
						}
						stack.Pop();
						if (stack.Count > 0)
						{
							list = stack.Peek();
						}
						else
						{
							flag = true;
						}
					}
				}
				else
				{
					IList list2 = new List<object>();
					list.Add(list2);
					stack.Push(list2);
					list = list2;
				}
			}
			if (flag)
			{
				goto Block_9;
			}
		}
		throw GException3.Method1687(gclass86_0, "Unexpected token when deserializing multidimensional array: " + gclass86_0.GetTokenType().ToString());
		Block_9:
		IL_218:
		if (!flag)
		{
			this.Method11674(gclass86_0, gclass264_0, ilist_0, "Unexpected end when deserializing array.");
		}
		this.Method11671(gclass86_0, gclass264_0, ilist_0);
		return ilist_0;
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x0005409C File Offset: 0x0005229C
	private void Method11674(GClass86 gclass86_0, GClass262 gclass262_0, [GAttribute17(2)] object object_0, string string_0)
	{
		try
		{
			throw GException3.Method1687(gclass86_0, string_0);
		}
		catch (Exception exception_)
		{
			if (!base.Method4120(object_0, gclass262_0, null, gclass86_0 as GInterface5, gclass86_0.Path, exception_))
			{
				throw;
			}
			this.Method11690(gclass86_0, false, 0);
		}
	}

	// Token: 0x06000924 RID: 2340 RVA: 0x000540E8 File Offset: 0x000522E8
	private object Method11675(IList ilist_0, GClass86 gclass86_0, GClass264 gclass264_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] string string_0)
	{
		GInterface9 ginterface = ilist_0 as GInterface9;
		object obj = (ginterface != null) ? ginterface.Value8359 : ilist_0;
		if (string_0 != null)
		{
			this.Method11665(gclass86_0, string_0, obj);
		}
		if (ilist_0.IsFixedSize)
		{
			gclass86_0.Skip();
			return obj;
		}
		this.Method11670(gclass86_0, gclass264_0, obj);
		int depth = gclass86_0.GetDepth();
		if (gclass264_0.GetItemContract() == null)
		{
			gclass264_0.SetItemContract(this.Method11645(gclass264_0.GetCollectionItemType()));
		}
		GClass470 gclass = this.Method11654(gclass264_0.GetItemContract(), null, gclass264_0, gclass200_0);
		int? num = null;
		bool flag = false;
		do
		{
			try
			{
				if (!gclass86_0.Method2845(gclass264_0.GetItemContract(), gclass != null))
				{
					break;
				}
				GEnum108 tokenType = gclass86_0.GetTokenType();
				if (tokenType != GEnum108.Comment)
				{
					if (tokenType == GEnum108.EndArray)
					{
						flag = true;
					}
					else
					{
						object value = (gclass == null || !gclass.CanRead) ? this.Method11651(gclass86_0, gclass264_0.GetCollectionItemType(), gclass264_0.GetItemContract(), null, gclass264_0, gclass200_0, null) : this.Method11680(gclass, gclass86_0, gclass264_0.GetCollectionItemType(), null);
						ilist_0.Add(value);
					}
				}
			}
			catch (Exception exception_)
			{
				GStruct29 gstruct = gclass86_0.Method2806(depth);
				if (!base.Method4120(obj, gclass264_0, gstruct.number, gclass86_0 as GInterface5, gclass86_0.Path, exception_))
				{
					throw;
				}
				this.Method11690(gclass86_0, true, depth + 1);
				if (num != null)
				{
					int? num2 = num;
					int number = gstruct.number;
					if (num2.GetValueOrDefault() == number & num2 != null)
					{
						throw GException3.Method1687(gclass86_0, "Infinite loop detected from error handling.", exception_);
					}
				}
				num = new int?(gstruct.number);
			}
		}
		while (!flag);
		if (!flag)
		{
			this.Method11674(gclass86_0, gclass264_0, obj, "Unexpected end when deserializing array.");
		}
		this.Method11671(gclass86_0, gclass264_0, obj);
		return obj;
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x0005429C File Offset: 0x0005249C
	private object Method11676(GClass86 gclass86_0, GClass267 gclass267_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] string string_0)
	{
		Type underlyingType = gclass267_0.GetUnderlyingType();
		if (!GClass259.IsFullyTrusted())
		{
			string string_ = "Type '{0}' implements ISerializable but cannot be deserialized using the ISerializable interface because the current application is not fully trusted and ISerializable can expose secure data." + Environment.NewLine + "To fix this error either change the environment to be fully trusted, change the application to not deserialize the type, add JsonObjectAttribute to the type or change the JsonSerializer setting ContractResolver to use a new DefaultContractResolver with IgnoreSerializableInterface set to true." + Environment.NewLine;
			string_ = string_.Method6825(CultureInfo.InvariantCulture, underlyingType);
			throw GException3.Method1687(gclass86_0, string_);
		}
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Deserializing {0} using ISerializable constructor.".Method6825(CultureInfo.InvariantCulture, gclass267_0.GetUnderlyingType())), null);
		}
		SerializationInfo serializationInfo = new SerializationInfo(gclass267_0.GetUnderlyingType(), new GClass203(this, gclass267_0, gclass200_0));
		bool flag = false;
		string text;
		do
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.PropertyName)
			{
				if (tokenType != GEnum108.Comment)
				{
					if (tokenType != GEnum108.EndObject)
					{
						goto Block_8;
					}
					flag = true;
				}
			}
			else
			{
				text = gclass86_0.GetValue().ToString();
				if (!gclass86_0.Read())
				{
					goto IL_118;
				}
				serializationInfo.AddValue(text, GClass495.ReadFrom(gclass86_0));
			}
			if (flag)
			{
				break;
			}
		}
		while (gclass86_0.Read());
		goto IL_130;
		Block_8:
		throw GException3.Method1687(gclass86_0, "Unexpected token when deserializing object: " + gclass86_0.GetTokenType().ToString());
		IL_118:
		throw GException3.Method1687(gclass86_0, "Unexpected end when setting {0}'s value.".Method6825(CultureInfo.InvariantCulture, text));
		IL_130:
		if (!flag)
		{
			this.Method11674(gclass86_0, gclass267_0, serializationInfo, "Unexpected end when deserializing object.");
		}
		if (!gclass267_0.isInstantiable)
		{
			throw GException3.Method1687(gclass86_0, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".Method6825(CultureInfo.InvariantCulture, gclass267_0.GetUnderlyingType()));
		}
		if (gclass267_0.RecoveredType10454622 == null)
		{
			throw GException3.Method1687(gclass86_0, "ISerializable type '{0}' does not have a valid constructor. To correctly implement ISerializable a constructor that takes SerializationInfo and StreamingContext parameters should be present.".Method6825(CultureInfo.InvariantCulture, underlyingType));
		}
		object obj = gclass267_0.RecoveredType10454622(new object[]
		{
			serializationInfo,
			this.jsonSerializer2.streamingContext2
		});
		if (string_0 != null)
		{
			this.Method11665(gclass86_0, string_0, obj);
		}
		this.Method11670(gclass86_0, gclass267_0, obj);
		this.Method11671(gclass86_0, gclass267_0, obj);
		return obj;
	}

	// Token: 0x06000926 RID: 2342 RVA: 0x00054478 File Offset: 0x00052678
	[return: GAttribute17(2)]
	internal object Method11677(GClass495 gclass495_0, Type type_0, GClass267 gclass267_0, [GAttribute17(2)] GClass200 gclass200_0)
	{
		GClass262 gclass262_ = this.Method11645(type_0);
		GClass470 gclass = this.Method11654(gclass262_, null, gclass267_0, gclass200_0);
		GClass86 gclass2 = gclass495_0.CreateReader();
		gclass2.SetMaxDepth(this.jsonSerializer2.Method1805());
		gclass2.Method2843();
		if (gclass != null && gclass.CanRead)
		{
			return this.Method11680(gclass, gclass2, type_0, null);
		}
		return this.Method11651(gclass2, type_0, gclass262_, null, gclass267_0, gclass200_0, null);
	}

	// Token: 0x06000927 RID: 2343 RVA: 0x000544DC File Offset: 0x000526DC
	private object Method11678(GClass86 gclass86_0, GClass265 gclass265_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] string string_0)
	{
		if (!gclass265_0.isInstantiable)
		{
			throw GException3.Method1687(gclass86_0, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".Method6825(CultureInfo.InvariantCulture, gclass265_0.GetUnderlyingType()));
		}
		if (gclass265_0.DefaultCreator != null && (!gclass265_0.GetFlag0798_1378() || this.jsonSerializer2._recoveredType14152965 == (GEnum41)1))
		{
			IDynamicMetaObjectProvider dynamicMetaObjectProvider = (IDynamicMetaObjectProvider)gclass265_0.DefaultCreator();
			if (string_0 != null)
			{
				this.Method11665(gclass86_0, string_0, dynamicMetaObjectProvider);
			}
			this.Method11670(gclass86_0, gclass265_0, dynamicMetaObjectProvider);
			int depth = gclass86_0.GetDepth();
			bool flag = false;
			for (;;)
			{
				GEnum108 tokenType = gclass86_0.GetTokenType();
				if (tokenType != GEnum108.PropertyName)
				{
					if (tokenType != GEnum108.EndObject)
					{
						goto Block_8;
					}
					flag = true;
					goto IL_1D9;
				}
				else
				{
					string text = gclass86_0.GetValue().ToString();
					try
					{
						if (!gclass86_0.Read())
						{
							throw GException3.Method1687(gclass86_0, "Unexpected end when setting {0}'s value.".Method6825(CultureInfo.InvariantCulture, text));
						}
						GClass200 gclass = gclass265_0.GetRecoveredType17661570_2298().Method9819(text);
						if (gclass != null && gclass.GetFlag7772_9901() && !gclass.GetFlag7770_9897())
						{
							if (gclass.GetRecoveredType02517763_9877() == null)
							{
								gclass.SetRecoveredType02517763_9878(this.Method11645(gclass.GetType7762_9891()));
							}
							GClass470 gclass470_ = this.Method11654(gclass.GetRecoveredType02517763_9877(), gclass.GetJsonConverter7769_9893(), null, null);
							if (!this.Method11663(gclass, gclass470_, null, gclass200_0, gclass86_0, dynamicMetaObjectProvider))
							{
								gclass86_0.Skip();
							}
						}
						else
						{
							Type type_ = GClass71.IsPrimitiveToken(gclass86_0.GetTokenType()) ? gclass86_0.GetValueType() : typeof(IDynamicMetaObjectProvider);
							GClass262 gclass262_ = this.Method11645(type_);
							GClass470 gclass2 = this.Method11654(gclass262_, null, null, gclass200_0);
							object object_ = (gclass2 == null || !gclass2.CanRead) ? this.Method11651(gclass86_0, type_, gclass262_, null, null, gclass200_0, null) : this.Method11680(gclass2, gclass86_0, type_, null);
							gclass265_0.Method2302(dynamicMetaObjectProvider, text, object_);
						}
						goto IL_1D9;
					}
					catch (Exception exception_)
					{
						if (!base.Method4120(dynamicMetaObjectProvider, gclass265_0, text, gclass86_0 as GInterface5, gclass86_0.Path, exception_))
						{
							throw;
						}
						this.Method11690(gclass86_0, true, depth);
						goto IL_1D9;
					}
				}
				IL_1C3:
				if (!gclass86_0.Read())
				{
					break;
				}
				continue;
				IL_1D9:
				if (!flag)
				{
					goto IL_1C3;
				}
				break;
			}
			goto IL_204;
			Block_8:
			throw GException3.Method1687(gclass86_0, "Unexpected token when deserializing object: " + gclass86_0.GetTokenType().ToString());
			IL_204:
			if (!flag)
			{
				this.Method11674(gclass86_0, gclass265_0, dynamicMetaObjectProvider, "Unexpected end when deserializing object.");
			}
			this.Method11671(gclass86_0, gclass265_0, dynamicMetaObjectProvider);
			return dynamicMetaObjectProvider;
		}
		throw GException3.Method1687(gclass86_0, "Unable to find a default constructor to use for type {0}.".Method6825(CultureInfo.InvariantCulture, gclass265_0.GetUnderlyingType()));
	}

	// Token: 0x06000928 RID: 2344 RVA: 0x00054744 File Offset: 0x00052944
	private object Method11679(GClass86 gclass86_0, GClass268 gclass268_0, [GAttribute17(2)] GClass200 gclass200_0, GDelegate46<object> gdelegate46_0, [GAttribute17(2)] string string_0)
	{
		GClass228.Method12216(gdelegate46_0, "creator");
		bool flag = gclass268_0.Method8961() || this.Method11666(this.jsonSerializer2.defaultValueHandling2, (GEnum17)2);
		Type underlyingType = gclass268_0.GetUnderlyingType();
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			string object_ = string.Join(", ", from gclass200_0 in gclass268_0.RecoveredType17666961
			select gclass200_0.GetText7760_9879());
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Deserializing {0} using creator with parameters: {1}.".Method6825(CultureInfo.InvariantCulture, gclass268_0.GetUnderlyingType(), object_)), null);
		}
		List<GClass105.GClass110> list = this.Method11681(gclass268_0, gclass200_, gclass86_0, underlyingType);
		if (flag)
		{
			using (IEnumerator<GClass200> enumerator = gclass268_0.RecoveredType17666960.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass105.GClass109 gclass = new GClass105.GClass109();
					gclass._recoveredType17829207 = enumerator.Current;
					if (!gclass._recoveredType17829207.GetFlag7770_9897() && list.All(new Func<GClass105.GClass110, bool>(gclass.Method11643)))
					{
						list.Add(new GClass105.GClass110(gclass._recoveredType17829207.GetText7760_9879())
						{
							_recoveredType17829209 = gclass._recoveredType17829207,
							nullable = new GClass105.GEnum28?((GClass105.GEnum28)0)
						});
					}
				}
			}
		}
		object[] array = new object[gclass268_0.RecoveredType17666961.Count];
		foreach (GClass105.GClass110 gclass2 in list)
		{
			if (flag && gclass2._recoveredType17829209 != null && gclass2.nullable == null)
			{
				object value = gclass2.value;
				GClass105.GEnum28 genum;
				if (value != null)
				{
					string text = value as string;
					genum = ((text == null) ? ((GClass105.GEnum28)2) : (GClass105.Method11652(gclass2._recoveredType17829209.GetType7762_9891(), gclass2._recoveredType17829209.GetRecoveredType02517763_9877(), text) ? ((GClass105.GEnum28)1) : ((GClass105.GEnum28)2)));
				}
				else
				{
					genum = (GClass105.GEnum28)1;
				}
				GClass105.GEnum28 value2 = genum;
				gclass2.nullable = new GClass105.GEnum28?(value2);
			}
			GClass200 gclass3 = gclass2._recoveredType17829210;
			if (gclass3 == null && gclass2._recoveredType17829209 != null)
			{
				gclass3 = gclass268_0.RecoveredType17666961.Method6833(new Func<GClass200, string>(GClass105.GClass108.instance.Method11640), gclass2._recoveredType17829209.GetText7766_9885());
			}
			if (gclass3 != null && !gclass3.GetFlag7770_9897())
			{
				if (flag)
				{
					GClass105.GEnum28? nullable = gclass2.nullable;
					if ((nullable.GetValueOrDefault() == (GClass105.GEnum28)0 & nullable != null) || gclass2.nullable.GetValueOrDefault() == (GClass105.GEnum28)1)
					{
						if (gclass3.GetRecoveredType02517763_9877() == null)
						{
							gclass3.SetRecoveredType02517763_9878(this.Method11645(gclass3.GetType7762_9891()));
						}
						if (this.Method11666(gclass3.GetNullable7776_9915().GetValueOrDefault(this.jsonSerializer2.defaultValueHandling2), (GEnum17)2))
						{
							gclass2.value = this.Method11662(gclass86_0, gclass3.Method9907(), CultureInfo.InvariantCulture, gclass3.GetRecoveredType02517763_9877(), gclass3.GetType7762_9891());
						}
					}
				}
				int num = gclass268_0.RecoveredType17666961.IndexOf(gclass3);
				array[num] = gclass2.value;
				gclass2.flag = true;
			}
		}
		object obj = gdelegate46_0(array);
		if (string_0 != null)
		{
			this.Method11665(gclass86_0, string_0, obj);
		}
		this.Method11670(gclass86_0, gclass268_0, obj);
		foreach (GClass105.GClass110 gclass4 in list)
		{
			if (!gclass4.flag && gclass4._recoveredType17829209 != null && !gclass4._recoveredType17829209.GetFlag7770_9897())
			{
				GClass105.GEnum28? nullable = gclass4.nullable;
				if (!(nullable.GetValueOrDefault() == (GClass105.GEnum28)0 & nullable != null))
				{
					GClass200 recoveredType = gclass4._recoveredType17829209;
					object value3 = gclass4.value;
					if (this.Method11667(recoveredType, gclass268_0, value3))
					{
						recoveredType.GetRecoveredType13467767_9887().Method8004(obj, value3);
						gclass4.flag = true;
					}
					else if (!recoveredType.GetFlag7772_9901() && value3 != null)
					{
						GClass262 gclass5 = this.jsonSerializer2._recoveredType21142968.ResolveContract(recoveredType.GetType7762_9891());
						if (gclass5._recoveredType17440783 != (GEnum44)2)
						{
							goto IL_4ED;
						}
						GClass264 gclass6 = (GClass264)gclass5;
						if (gclass6.GetCanDeserialize() && !gclass6.flag5)
						{
							object obj2 = recoveredType.GetRecoveredType13467767_9887().Method8005(obj);
							if (obj2 != null)
							{
								gclass6 = (GClass264)this.Method11646(obj2.GetType());
								object obj3;
								if (!gclass6.GetFlag4646_5831())
								{
									obj3 = (IList)obj2;
								}
								else
								{
									obj3 = gclass6.CreateWrapper(obj2);
								}
								IList list2 = (IList)obj3;
								if (!list2.IsFixedSize)
								{
									object obj4;
									if (!gclass6.GetFlag4646_5831())
									{
										obj4 = (IList)value3;
									}
									else
									{
										obj4 = gclass6.CreateWrapper(value3);
									}
									using (IEnumerator enumerator3 = ((IEnumerable)obj4).GetEnumerator())
									{
										while (enumerator3.MoveNext())
										{
											object value4 = enumerator3.Current;
											list2.Add(value4);
										}
										goto IL_5C1;
									}
									goto IL_4ED;
								}
							}
						}
						IL_5C1:
						gclass4.flag = true;
						continue;
						IL_4ED:
						if (gclass5._recoveredType17440783 != (GEnum44)5)
						{
							goto IL_5C1;
						}
						GClass266 gclass7 = (GClass266)gclass5;
						if (gclass7.flag5)
						{
							goto IL_5C1;
						}
						object obj5 = recoveredType.GetRecoveredType13467767_9887().Method8005(obj);
						if (obj5 != null)
						{
							object obj6;
							if (!gclass7.GetFlag4184_5369())
							{
								obj6 = (IDictionary)obj5;
							}
							else
							{
								obj6 = gclass7.Method5373(obj5);
							}
							IDictionary dictionary = (IDictionary)obj6;
							object obj7;
							if (!gclass7.GetFlag4184_5369())
							{
								obj7 = (IDictionary)value3;
							}
							else
							{
								obj7 = gclass7.Method5373(value3);
							}
							foreach (object obj8 in ((IDictionary)obj7))
							{
								DictionaryEntry dictionaryEntry = (DictionaryEntry)obj8;
								dictionary[dictionaryEntry.Key] = dictionaryEntry.Value;
							}
							goto IL_5C1;
						}
						goto IL_5C1;
					}
				}
			}
		}
		if (gclass268_0.GetRecoveredType12256951_8955() != null)
		{
			foreach (GClass105.GClass110 gclass8 in list)
			{
				if (!gclass8.flag)
				{
					GClass105.GEnum28? nullable = gclass8.nullable;
					if (!(nullable.GetValueOrDefault() == (GClass105.GEnum28)0 & nullable != null))
					{
						gclass268_0.GetRecoveredType12256951_8955()(obj, gclass8.text2, gclass8.value);
					}
				}
			}
		}
		if (flag)
		{
			foreach (GClass105.GClass110 gclass9 in list)
			{
				if (gclass9._recoveredType17829209 != null)
				{
					this.Method11688(obj, gclass86_0, gclass268_0, gclass86_0.GetDepth(), gclass9._recoveredType17829209, gclass9.nullable.GetValueOrDefault(), !gclass9.flag);
				}
			}
		}
		this.Method11671(gclass86_0, gclass268_0, obj);
		return obj;
	}

	// Token: 0x06000929 RID: 2345 RVA: 0x00054EC4 File Offset: 0x000530C4
	[return: GAttribute17(2)]
	private object Method11680(GClass470 gclass470_0, GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0)
	{
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Started deserializing {0} with converter {1}.".Method6825(CultureInfo.InvariantCulture, type_0, gclass470_0.GetType())), null);
		}
		object result = gclass470_0.ReadJson(gclass86_0, type_0, object_0, this.Method11648());
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Finished deserializing {0} with converter {1}.".Method6825(CultureInfo.InvariantCulture, type_0, gclass470_0.GetType())), null);
		}
		return result;
	}

	// Token: 0x0600092A RID: 2346 RVA: 0x00054F78 File Offset: 0x00053178
	private List<GClass105.GClass110> Method11681(GClass268 gclass268_0, [GAttribute17(2)] GClass200 gclass200_0, GClass86 gclass86_0, Type type_0)
	{
		List<GClass105.GClass110> list = new List<GClass105.GClass110>();
		bool flag = false;
		string text;
		for (;;)
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.PropertyName)
			{
				if (tokenType != GEnum108.Comment)
				{
					if (tokenType != GEnum108.EndObject)
					{
						goto Block_18;
					}
					flag = true;
				}
			}
			else
			{
				text = gclass86_0.GetValue().ToString();
				GClass105.GClass110 gclass = new GClass105.GClass110(text)
				{
					_recoveredType17829210 = gclass268_0.RecoveredType17666961.Method9819(text),
					_recoveredType17829209 = gclass268_0.RecoveredType17666960.Method9819(text)
				};
				list.Add(gclass);
				GClass200 gclass2 = gclass._recoveredType17829210 ?? gclass._recoveredType17829209;
				if (gclass2 != null)
				{
					if (!gclass2.GetFlag7770_9897())
					{
						if (gclass2.GetRecoveredType02517763_9877() == null)
						{
							gclass2.SetRecoveredType02517763_9878(this.Method11645(gclass2.GetType7762_9891()));
						}
						GClass470 gclass3 = this.Method11654(gclass2.GetRecoveredType02517763_9877(), gclass2.GetJsonConverter7769_9893(), gclass268_0, gclass200_0);
						if (!gclass86_0.Method2845(gclass2.GetRecoveredType02517763_9877(), gclass3 != null))
						{
							goto IL_21A;
						}
						if (gclass3 != null && gclass3.CanRead)
						{
							gclass.value = this.Method11680(gclass3, gclass86_0, gclass2.GetType7762_9891(), null);
							goto IL_1C2;
						}
						gclass.value = this.Method11651(gclass86_0, gclass2.GetType7762_9891(), gclass2.GetRecoveredType02517763_9877(), gclass2, gclass268_0, gclass200_0, null);
						goto IL_1C2;
					}
					else if (!gclass86_0.Read())
					{
						break;
					}
				}
				else
				{
					if (!gclass86_0.Read())
					{
						goto IL_248;
					}
					if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
					{
						this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Could not find member '{0}' on {1}.".Method6825(CultureInfo.InvariantCulture, text, gclass268_0.GetUnderlyingType())), null);
					}
					if ((gclass268_0.GetNullable6947_8949() ?? this.jsonSerializer2._recoveredType09352961) == (GEnum35)1)
					{
						goto Block_13;
					}
				}
				if (gclass268_0.GetRecoveredType12256951_8955() != null)
				{
					gclass.value = this.Method11687(gclass268_0, gclass200_0, gclass86_0);
				}
				else
				{
					gclass86_0.Skip();
				}
			}
			IL_1C2:
			if (flag)
			{
				goto IL_27D;
			}
			if (!gclass86_0.Read())
			{
				goto Block_16;
			}
		}
		throw GException3.Method1687(gclass86_0, "Unexpected end when setting {0}'s value.".Method6825(CultureInfo.InvariantCulture, text));
		Block_13:
		throw GException3.Method1687(gclass86_0, "Could not find member '{0}' on object of type '{1}'".Method6825(CultureInfo.InvariantCulture, text, type_0.Name));
		Block_16:
		goto IL_27D;
		Block_18:
		throw GException3.Method1687(gclass86_0, "Unexpected token when deserializing object: " + gclass86_0.GetTokenType().ToString());
		IL_21A:
		throw GException3.Method1687(gclass86_0, "Unexpected end when setting {0}'s value.".Method6825(CultureInfo.InvariantCulture, text));
		IL_248:
		throw GException3.Method1687(gclass86_0, "Unexpected end when setting {0}'s value.".Method6825(CultureInfo.InvariantCulture, text));
		IL_27D:
		if (!flag)
		{
			this.Method11674(gclass86_0, gclass268_0, null, "Unexpected end when deserializing object.");
		}
		return list;
	}

	// Token: 0x0600092B RID: 2347 RVA: 0x00055214 File Offset: 0x00053414
	public object Method11682(GClass86 gclass86_0, GClass268 gclass268_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass200 gclass200_1, [GAttribute17(2)] string string_0, out bool bool_0)
	{
		object obj = null;
		if (gclass268_0.RecoveredType10456962 != null)
		{
			if (gclass268_0.RecoveredType17666961.Count > 0)
			{
				bool_0 = true;
				return this.Method11679(gclass86_0, gclass268_0, gclass200_0, gclass268_0.RecoveredType10456962, string_0);
			}
			obj = gclass268_0.RecoveredType10456962(GClass131.GetItemArray2540_3182<object>());
		}
		else if (gclass268_0.DefaultCreator != null && (!gclass268_0.GetFlag0798_1378() || this.jsonSerializer2._recoveredType14152965 == (GEnum41)1 || gclass268_0.RecoveredType10456963 == null))
		{
			obj = gclass268_0.DefaultCreator();
		}
		else if (gclass268_0.RecoveredType10456963 != null)
		{
			bool_0 = true;
			return this.Method11679(gclass86_0, gclass268_0, gclass200_0, gclass268_0.RecoveredType10456963, string_0);
		}
		if (obj != null)
		{
			bool_0 = false;
			return obj;
		}
		if (!gclass268_0.isInstantiable)
		{
			throw GException3.Method1687(gclass86_0, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".Method6825(CultureInfo.InvariantCulture, gclass268_0.GetUnderlyingType()));
		}
		throw GException3.Method1687(gclass86_0, "Unable to find a constructor to use for type {0}. A class should either have a default constructor, one constructor with arguments or a constructor marked with the JsonConstructor attribute.".Method6825(CultureInfo.InvariantCulture, gclass268_0.GetUnderlyingType()));
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x000552FC File Offset: 0x000534FC
	private object Method11683(object object_0, GClass86 gclass86_0, GClass268 gclass268_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] string string_0)
	{
		this.Method11670(gclass86_0, gclass268_0, object_0);
		Dictionary<GClass200, GClass105.GEnum28> dictionary = (gclass268_0.Method8961() || this.Method11666(this.jsonSerializer2.defaultValueHandling2, (GEnum17)2)) ? gclass268_0.RecoveredType17666960.ToDictionary(new Func<GClass200, GClass200>(GClass105.GClass108.instance.Method11641), new Func<GClass200, GClass105.GEnum28>(GClass105.GClass108.instance.Method11642)) : null;
		if (string_0 != null)
		{
			this.Method11665(gclass86_0, string_0, object_0);
		}
		int depth = gclass86_0.GetDepth();
		bool flag = false;
		for (;;)
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			if (tokenType != GEnum108.PropertyName)
			{
				if (tokenType == GEnum108.Comment)
				{
					goto IL_268;
				}
				if (tokenType != GEnum108.EndObject)
				{
					goto Block_8;
				}
				flag = true;
				goto IL_268;
			}
			else
			{
				string text = gclass86_0.GetValue().ToString();
				if (this.Method11685(gclass86_0, text))
				{
					goto IL_268;
				}
				try
				{
					GClass200 gclass = gclass268_0.RecoveredType17666960.Method9819(text);
					if (gclass == null)
					{
						if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
						{
							this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(gclass86_0 as GInterface5, gclass86_0.Path, "Could not find member '{0}' on {1}".Method6825(CultureInfo.InvariantCulture, text, gclass268_0.GetUnderlyingType())), null);
						}
						if ((gclass268_0.GetNullable6947_8949() ?? this.jsonSerializer2._recoveredType09352961) == (GEnum35)1)
						{
							throw GException3.Method1687(gclass86_0, "Could not find member '{0}' on object of type '{1}'".Method6825(CultureInfo.InvariantCulture, text, gclass268_0.GetUnderlyingType().Name));
						}
						if (gclass86_0.Read())
						{
							this.Method11686(gclass268_0, gclass200_0, gclass86_0, text, object_0);
						}
						goto IL_268;
					}
					else
					{
						if (gclass.GetFlag7770_9897() || !this.Method11684(gclass86_0, gclass, object_0))
						{
							if (gclass86_0.Read())
							{
								this.Method11689(gclass86_0, gclass, dictionary);
								this.Method11686(gclass268_0, gclass200_0, gclass86_0, text, object_0);
							}
							goto IL_268;
						}
						if (gclass.GetRecoveredType02517763_9877() == null)
						{
							gclass.SetRecoveredType02517763_9878(this.Method11645(gclass.GetType7762_9891()));
						}
						GClass470 gclass2 = this.Method11654(gclass.GetRecoveredType02517763_9877(), gclass.GetJsonConverter7769_9893(), gclass268_0, gclass200_0);
						if (!gclass86_0.Method2845(gclass.GetRecoveredType02517763_9877(), gclass2 != null))
						{
							throw GException3.Method1687(gclass86_0, "Unexpected end when setting {0}'s value.".Method6825(CultureInfo.InvariantCulture, text));
						}
						this.Method11689(gclass86_0, gclass, dictionary);
						if (!this.Method11663(gclass, gclass2, gclass268_0, gclass200_0, gclass86_0, object_0))
						{
							this.Method11686(gclass268_0, gclass200_0, gclass86_0, text, object_0);
						}
						goto IL_268;
					}
				}
				catch (Exception exception_)
				{
					if (!base.Method4120(object_0, gclass268_0, text, gclass86_0 as GInterface5, gclass86_0.Path, exception_))
					{
						throw;
					}
					this.Method11690(gclass86_0, true, depth);
					goto IL_268;
				}
			}
			IL_24E:
			if (!gclass86_0.Read())
			{
				break;
			}
			continue;
			IL_268:
			if (!flag)
			{
				goto IL_24E;
			}
			break;
		}
		goto IL_293;
		Block_8:
		throw GException3.Method1687(gclass86_0, "Unexpected token when deserializing object: " + gclass86_0.GetTokenType().ToString());
		IL_293:
		if (!flag)
		{
			this.Method11674(gclass86_0, gclass268_0, object_0, "Unexpected end when deserializing object.");
		}
		if (dictionary != null)
		{
			foreach (KeyValuePair<GClass200, GClass105.GEnum28> keyValuePair in dictionary)
			{
				GClass200 key = keyValuePair.Key;
				GClass105.GEnum28 value = keyValuePair.Value;
				this.Method11688(object_0, gclass86_0, gclass268_0, depth, key, value, true);
			}
		}
		this.Method11671(gclass86_0, gclass268_0, object_0);
		return object_0;
	}

	// Token: 0x0600092D RID: 2349 RVA: 0x0005563C File Offset: 0x0005383C
	private bool Method11684(GClass86 gclass86_0, GClass200 gclass200_0, object object_0)
	{
		if (gclass200_0.Predicate7789 == null)
		{
			return true;
		}
		bool flag = gclass200_0.Predicate7789(object_0);
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(null, gclass86_0.Path, "ShouldDeserialize result for property '{0}' on {1}: {2}".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879(), gclass200_0.GetType7764_9881(), flag)), null);
		}
		return flag;
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x000556B4 File Offset: 0x000538B4
	private bool Method11685(GClass86 gclass86_0, string string_0)
	{
		if (this.jsonSerializer2.Method1773() == (GEnum36)1 && (string_0 == "$id" || string_0 == "$ref" || string_0 == "$type" || string_0 == "$values"))
		{
			gclass86_0.Skip();
			return true;
		}
		return false;
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x0005570C File Offset: 0x0005390C
	private void Method11686(GClass268 gclass268_0, [GAttribute17(2)] GClass200 gclass200_0, GClass86 gclass86_0, string string_0, object object_0)
	{
		if (gclass268_0.GetRecoveredType12256951_8955() != null)
		{
			try
			{
				object object_ = this.Method11687(gclass268_0, gclass200_0, gclass86_0);
				gclass268_0.GetRecoveredType12256951_8955()(object_0, string_0, object_);
				return;
			}
			catch (Exception exception_)
			{
				throw GException3.Method1687(gclass86_0, "Error setting value in extension data for type '{0}'.".Method6825(CultureInfo.InvariantCulture, gclass268_0.GetUnderlyingType()), exception_);
			}
		}
		gclass86_0.Skip();
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x0000BC9C File Offset: 0x00009E9C
	[return: GAttribute17(2)]
	private object Method11687(GClass268 gclass268_0, [GAttribute17(2)] GClass200 gclass200_0, GClass86 gclass86_0)
	{
		if (gclass268_0.flag)
		{
			return GClass495.ReadFrom(gclass86_0);
		}
		return this.Method11651(gclass86_0, null, null, null, gclass268_0, gclass200_0, null);
	}

	// Token: 0x06000931 RID: 2353 RVA: 0x00055774 File Offset: 0x00053974
	private void Method11688(object object_0, GClass86 gclass86_0, GClass268 gclass268_0, int int_0, GClass200 gclass200_0, GClass105.GEnum28 genum28_0, bool bool_0)
	{
		if (genum28_0 != (GClass105.GEnum28)0 && genum28_0 != (GClass105.GEnum28)1)
		{
			return;
		}
		try
		{
			GEnum27 genum = (!gclass200_0.GetFlag7770_9897()) ? (gclass200_0.nullable2 ?? gclass268_0.GetNullable6948_8951().GetValueOrDefault()) : ((GEnum27)0);
			if (genum28_0 == (GClass105.GEnum28)0)
			{
				if (genum != (GEnum27)1)
				{
					if (genum != (GEnum27)2)
					{
						if (!bool_0 || gclass200_0.GetFlag7770_9897())
						{
							goto IL_14E;
						}
						if (gclass200_0.GetRecoveredType02517763_9877() == null)
						{
							gclass200_0.SetRecoveredType02517763_9878(this.Method11645(gclass200_0.GetType7762_9891()));
						}
						if (this.Method11666(gclass200_0.GetNullable7776_9915().GetValueOrDefault(this.jsonSerializer2.defaultValueHandling2), (GEnum17)2) && gclass200_0.GetFlag7772_9901())
						{
							gclass200_0.GetRecoveredType13467767_9887().Method8004(object_0, this.Method11662(gclass86_0, gclass200_0.Method9907(), CultureInfo.InvariantCulture, gclass200_0.GetRecoveredType02517763_9877(), gclass200_0.GetType7762_9891()));
							goto IL_14E;
						}
						goto IL_14E;
					}
				}
				throw GException3.Method1687(gclass86_0, "Required property '{0}' not found in JSON.".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879()));
			}
			if (genum28_0 == (GClass105.GEnum28)1)
			{
				if (genum == (GEnum27)2)
				{
					throw GException3.Method1687(gclass86_0, "Required property '{0}' expects a value but got null.".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879()));
				}
				if (genum == (GEnum27)3)
				{
					throw GException3.Method1687(gclass86_0, "Required property '{0}' expects a non-null value.".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879()));
				}
			}
			IL_14E:;
		}
		catch (Exception exception_)
		{
			if (!base.Method4120(object_0, gclass268_0, gclass200_0.GetText7760_9879(), gclass86_0 as GInterface5, gclass86_0.Path, exception_))
			{
				throw;
			}
			this.Method11690(gclass86_0, true, int_0);
		}
	}

	// Token: 0x06000932 RID: 2354 RVA: 0x0005591C File Offset: 0x00053B1C
	private void Method11689(GClass86 gclass86_0, GClass200 gclass200_0, [GAttribute17(new byte[]
	{
		2,
		1
	})] Dictionary<GClass200, GClass105.GEnum28> dictionary_0)
	{
		if (gclass200_0 != null && dictionary_0 != null)
		{
			GEnum108 tokenType = gclass86_0.GetTokenType();
			GClass105.GEnum28 value;
			if (tokenType != GEnum108.String)
			{
				if (tokenType - GEnum108.Null > 1)
				{
					value = (GClass105.GEnum28)2;
				}
				else
				{
					value = (GClass105.GEnum28)1;
				}
			}
			else
			{
				value = (GClass105.Method11652(gclass200_0.GetType7762_9891(), gclass200_0.GetRecoveredType02517763_9877(), (string)gclass86_0.GetValue()) ? ((GClass105.GEnum28)1) : ((GClass105.GEnum28)2));
			}
			dictionary_0[gclass200_0] = value;
		}
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x0000BCBA File Offset: 0x00009EBA
	private void Method11690(GClass86 gclass86_0, bool bool_0, int int_0)
	{
		base.Method4119();
		if (bool_0)
		{
			gclass86_0.Skip();
			while (gclass86_0.GetDepth() > int_0 && gclass86_0.Read())
			{
			}
		}
	}

	// Token: 0x02000106 RID: 262
	[Serializable]
	public sealed class GClass108
	{
		// Token: 0x06000934 RID: 2356 RVA: 0x0000BCDE File Offset: 0x00009EDE
		[GAttribute18(0)]
		internal string Method11639(GClass200 gclass200_0)
		{
			return gclass200_0.GetText7760_9879();
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0000BCDE File Offset: 0x00009EDE
		[GAttribute18(0)]
		[return: GAttribute17(1)]
		internal string Method11640(GClass200 gclass200_0)
		{
			return gclass200_0.GetText7760_9879();
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		[GAttribute18(0)]
		internal GClass200 Method11641(GClass200 gclass200_0)
		{
			return gclass200_0;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x000090C4 File Offset: 0x000072C4
		[GAttribute18(0)]
		internal GClass105.GEnum28 Method11642(GClass200 gclass200_0)
		{
			return (GClass105.GEnum28)0;
		}

		// Token: 0x040004ED RID: 1261
		[GAttribute17(0)]
		public static readonly GClass105.GClass108 instance = new GClass105.GClass108();

		// Token: 0x040004EE RID: 1262
		[GAttribute17(0)]
		public static Func<GClass200, string> func;

		// Token: 0x040004EF RID: 1263
		[GAttribute17(new byte[]
		{
			0,
			0,
			1
		})]
		public static Func<GClass200, string> func2;

		// Token: 0x040004F0 RID: 1264
		[GAttribute17(0)]
		public static Func<GClass200, GClass200> func3;

		// Token: 0x040004F1 RID: 1265
		[GAttribute17(0)]
		public static Func<GClass200, GClass105.GEnum28> func4;
	}

	// Token: 0x02000107 RID: 263
	[GAttribute18(0)]
	public enum GEnum28
	{

	}

	// Token: 0x02000108 RID: 264
	public sealed class GClass109
	{
		// Token: 0x0600093A RID: 2362 RVA: 0x0000BCF5 File Offset: 0x00009EF5
		[GAttribute18(0)]
		internal bool Method11643(GClass105.GClass110 gclass110_0)
		{
			return gclass110_0._recoveredType17829209 != this._recoveredType17829207;
		}

		// Token: 0x040004F3 RID: 1267
		[GAttribute17(0)]
		public GClass200 _recoveredType17829207;
	}

	// Token: 0x02000109 RID: 265
	[GAttribute18(2)]
	[GAttribute17(0)]
	public sealed class GClass110
	{
		// Token: 0x0600093C RID: 2364 RVA: 0x0000BD08 File Offset: 0x00009F08
		[GAttribute18(1)]
		public GClass110(string string_0)
		{
			this.text2 = string_0;
		}

		// Token: 0x040004F4 RID: 1268
		[GAttribute17(1)]
		public readonly string text2;

		// Token: 0x040004F5 RID: 1269
		public GClass200 _recoveredType17829209;

		// Token: 0x040004F6 RID: 1270
		public GClass200 _recoveredType17829210;

		// Token: 0x040004F7 RID: 1271
		public GClass105.GEnum28? nullable;

		// Token: 0x040004F8 RID: 1272
		public object value;

		// Token: 0x040004F9 RID: 1273
		public bool flag;
	}
}
