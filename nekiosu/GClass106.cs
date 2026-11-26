using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security;

// Token: 0x0200010B RID: 267
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass106 : GClass104
{
	// Token: 0x06000940 RID: 2368 RVA: 0x0000BD23 File Offset: 0x00009F23
	public GClass106(GClass102 gclass102_0) : base(gclass102_0)
	{
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x00055978 File Offset: 0x00053B78
	[GAttribute18(2)]
	public void Method12834([GAttribute17(1)] GClass92 gclass92_0, object object_0, Type type_0)
	{
		if (gclass92_0 == null)
		{
			throw new ArgumentNullException("jsonWriter");
		}
		this.type3 = type_0;
		this.number2 = this.list.Count + 1;
		GClass262 gclass262_ = this.Method12836(object_0);
		try
		{
			if (this.Method12841(object_0, null, gclass262_, null, null))
			{
				this.Method12844(gclass92_0, object_0);
			}
			else
			{
				this.Method12839(gclass92_0, object_0, gclass262_, null, null, null);
			}
		}
		catch (Exception exception_)
		{
			if (!base.Method4120(null, gclass262_, null, null, gclass92_0.GetPath(), exception_))
			{
				base.Method4119();
				throw;
			}
			this.Method12870(gclass92_0, 0);
		}
		finally
		{
			this.type3 = null;
		}
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x0000BD37 File Offset: 0x00009F37
	private GClass103 Method12835()
	{
		if (this._recoveredType03193201 == null)
		{
			this._recoveredType03193201 = new GClass103(this);
		}
		return this._recoveredType03193201;
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x0000BD53 File Offset: 0x00009F53
	[GAttribute18(2)]
	private GClass262 Method12836(object object_0)
	{
		if (object_0 == null)
		{
			return null;
		}
		return this.Method12837(object_0);
	}

	// Token: 0x06000944 RID: 2372 RVA: 0x0000BD61 File Offset: 0x00009F61
	private GClass262 Method12837(object object_0)
	{
		return this.jsonSerializer2._recoveredType21142968.ResolveContract(object_0.GetType());
	}

	// Token: 0x06000945 RID: 2373 RVA: 0x00055A24 File Offset: 0x00053C24
	private void Method12838(GClass92 gclass92_0, object object_0, GClass270 gclass270_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		if (gclass270_0.GetRecoveredType206110432_13502() == GEnum50.Bytes && this.Method12867((GEnum30)1, gclass270_0, gclass200_0, gclass263_0, gclass200_1))
		{
			gclass92_0.WriteStartObject();
			this.Method12855(gclass92_0, gclass270_0.GetCreatedType());
			gclass92_0.WritePropertyName("$value", false);
			GClass92.WriteValue(gclass92_0, gclass270_0.GetRecoveredType206110432_13502(), object_0);
			gclass92_0.WriteEndObject();
			return;
		}
		GClass92.WriteValue(gclass92_0, gclass270_0.GetRecoveredType206110432_13502(), object_0);
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x00055A8C File Offset: 0x00053C8C
	[GAttribute18(2)]
	private void Method12839([GAttribute17(1)] GClass92 gclass92_0, object object_0, GClass262 gclass262_0, GClass200 gclass200_0, GClass263 gclass263_0, GClass200 gclass200_1)
	{
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		GClass470 gclass;
		if (gclass200_0 != null)
		{
			if ((gclass = gclass200_0.GetJsonConverter7769_9893()) != null)
			{
				goto IL_65;
			}
		}
		if (gclass200_1 != null)
		{
			if ((gclass = gclass200_1.GetJsonConverter7784_9923()) != null)
			{
				goto IL_65;
			}
		}
		if (gclass263_0 != null)
		{
			if ((gclass = gclass263_0.GetItemConverter()) != null)
			{
				goto IL_65;
			}
		}
		if ((gclass = gclass262_0.Converter) == null)
		{
			gclass = (this.jsonSerializer2.Method3855(gclass262_0.GetUnderlyingType()) ?? gclass262_0.InternalConverter);
		}
		IL_65:
		GClass470 gclass2 = gclass;
		if (gclass2 != null && gclass2.CanWrite)
		{
			this.Method12859(gclass92_0, gclass2, object_0, gclass262_0, gclass263_0, gclass200_1);
			return;
		}
		switch (gclass262_0._recoveredType17440783)
		{
		case (GEnum44)1:
			this.Method12850(gclass92_0, object_0, (GClass268)gclass262_0, gclass200_0, gclass263_0, gclass200_1);
			return;
		case (GEnum44)2:
		{
			GClass264 gclass3 = (GClass264)gclass262_0;
			if (!gclass3.GetIsMultidimensionalArray())
			{
				this.Method12860(gclass92_0, (IEnumerable)object_0, gclass3, gclass200_0, gclass263_0, gclass200_1);
				return;
			}
			this.Method12861(gclass92_0, (Array)object_0, gclass3, gclass200_0, gclass263_0, gclass200_1);
			return;
		}
		case (GEnum44)3:
			this.Method12838(gclass92_0, object_0, (GClass270)gclass262_0, gclass200_0, gclass263_0, gclass200_1);
			return;
		case (GEnum44)4:
			this.Method12847(gclass92_0, object_0, (GClass271)gclass262_0);
			return;
		case (GEnum44)5:
		{
			GClass266 gclass4 = (GClass266)gclass262_0;
			IDictionary dictionary = object_0 as IDictionary;
			IDictionary idictionary_;
			if (dictionary == null)
			{
				idictionary_ = gclass4.Method5373(object_0);
			}
			else
			{
				idictionary_ = dictionary;
			}
			this.Method12868(gclass92_0, idictionary_, gclass4, gclass200_0, gclass263_0, gclass200_1);
			return;
		}
		case (GEnum44)6:
			this.Method12865(gclass92_0, (IDynamicMetaObjectProvider)object_0, (GClass265)gclass262_0, gclass200_0, gclass263_0, gclass200_1);
			return;
		case (GEnum44)7:
			this.Method12864(gclass92_0, (ISerializable)object_0, (GClass267)gclass262_0, gclass200_0, gclass263_0, gclass200_1);
			return;
		case (GEnum44)8:
			((GClass495)object_0).WriteTo(gclass92_0, this.jsonSerializer2.Method1756().ToArray<GClass470>());
			return;
		default:
			return;
		}
	}

	// Token: 0x06000947 RID: 2375 RVA: 0x00055C40 File Offset: 0x00053E40
	[GAttribute18(2)]
	private bool? Method12840([GAttribute17(1)] GClass262 gclass262_0, GClass200 gclass200_0, GClass263 gclass263_0, GClass200 gclass200_1)
	{
		bool? result = null;
		if (gclass200_0 != null)
		{
			result = gclass200_0.GetNullable7774_9911();
		}
		if (result == null && gclass200_1 != null)
		{
			result = gclass200_1.GetNullable7785_9925();
		}
		if (result == null && gclass263_0 != null)
		{
			result = gclass263_0.GetItemIsReference();
		}
		if (result == null)
		{
			result = gclass262_0.GetIsReference();
		}
		return result;
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x00055C98 File Offset: 0x00053E98
	[GAttribute18(2)]
	private bool Method12841(object object_0, GClass200 gclass200_0, GClass262 gclass262_0, GClass263 gclass263_0, GClass200 gclass200_1)
	{
		if (object_0 == null)
		{
			return false;
		}
		if (gclass262_0._recoveredType17440783 != (GEnum44)3)
		{
			if (gclass262_0._recoveredType17440783 != (GEnum44)4)
			{
				bool? flag = this.Method12840(gclass262_0, gclass200_0, gclass263_0, gclass200_1);
				if (flag == null)
				{
					flag = ((gclass262_0._recoveredType17440783 != (GEnum44)2) ? new bool?(this.Method12856(this.jsonSerializer2._recoveredType13962959, (GEnum40)1)) : new bool?(this.Method12856(this.jsonSerializer2._recoveredType13962959, (GEnum40)2)));
				}
				return flag.GetValueOrDefault() && this.jsonSerializer2.Method3854().Method11695(this, object_0);
			}
		}
		return false;
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x00055D30 File Offset: 0x00053F30
	[GAttribute18(2)]
	private bool Method12842(object object_0, GClass268 gclass268_0, [GAttribute17(1)] GClass200 gclass200_0)
	{
		return (object_0 != null || base.Method4117(gclass268_0, gclass200_0) != (GEnum24)1) && (!this.Method12856(gclass200_0.GetNullable7776_9915().GetValueOrDefault(this.jsonSerializer2.defaultValueHandling2), (GEnum17)1) || !GClass221.Method11628(object_0, gclass200_0.Method9907()));
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x00055D80 File Offset: 0x00053F80
	[GAttribute18(2)]
	private bool Method12843([GAttribute17(1)] GClass92 gclass92_0, object object_0, GClass200 gclass200_0, GClass262 gclass262_0, GClass263 gclass263_0, GClass200 gclass200_1)
	{
		if (object_0 == null)
		{
			return true;
		}
		if (gclass262_0._recoveredType17440783 != (GEnum44)3)
		{
			if (gclass262_0._recoveredType17440783 != (GEnum44)4)
			{
				GEnum26? genum = null;
				if (gclass200_0 != null)
				{
					genum = gclass200_0.GetNullable7777_9917();
				}
				if (genum == null && gclass200_1 != null)
				{
					genum = gclass200_1.GetNullable7787_9929();
				}
				if (genum == null && gclass263_0 != null)
				{
					genum = gclass263_0.GetItemReferenceLoopHandling();
				}
				if ((this.jsonSerializer2.iEqualityComparer != null) ? this.list.Method3175(object_0, this.jsonSerializer2.iEqualityComparer) : this.list.Contains(object_0))
				{
					string text = "Self referencing loop detected";
					if (gclass200_0 != null)
					{
						text += " for property '{0}'".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879());
					}
					text += " with type '{0}'.".Method6825(CultureInfo.InvariantCulture, object_0.GetType());
					switch (genum.GetValueOrDefault(this.jsonSerializer2.referenceLoopHandling2))
					{
					case (GEnum26)0:
						throw GException3.Method1687(null, gclass92_0.GetContainerPath(), text, null);
					case (GEnum26)1:
						if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
						{
							this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(null, gclass92_0.GetPath(), text + ". Skipping serializing self referenced value."), null);
						}
						return false;
					case (GEnum26)2:
						if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
						{
							this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(null, gclass92_0.GetPath(), text + ". Serializing self referenced value."), null);
						}
						return true;
					}
				}
				return true;
			}
		}
		return true;
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x00055F18 File Offset: 0x00054118
	private void Method12844(GClass92 gclass92_0, object object_0)
	{
		string text = this.Method12845(gclass92_0, object_0);
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(null, gclass92_0.GetPath(), "Writing object reference to Id '{0}' for {1}.".Method6825(CultureInfo.InvariantCulture, text, object_0.GetType())), null);
		}
		gclass92_0.WriteStartObject();
		gclass92_0.WritePropertyName("$ref", false);
		gclass92_0.WriteValue(text);
		gclass92_0.WriteEndObject();
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x00055F94 File Offset: 0x00054194
	private string Method12845(GClass92 gclass92_0, object object_0)
	{
		string result;
		try
		{
			result = this.jsonSerializer2.Method3854().Method11693(this, object_0);
		}
		catch (Exception exception_)
		{
			throw GException3.Method1687(null, gclass92_0.GetContainerPath(), "Error writing object reference for '{0}'.".Method6825(CultureInfo.InvariantCulture, object_0.GetType()), exception_);
		}
		return result;
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x00055FEC File Offset: 0x000541EC
	internal static bool Method12846(object object_0, Type type_0, [GAttribute16(true)] [GAttribute17(2)] out string string_0)
	{
		TypeConverter typeConverter;
		if (GClass259.CanTypeDescriptorConvertString(type_0, out typeConverter))
		{
			string_0 = typeConverter.ConvertToInvariantString(object_0);
			return true;
		}
		Type type = object_0 as Type;
		if (type != null)
		{
			string_0 = type.AssemblyQualifiedName;
			return true;
		}
		string_0 = null;
		return false;
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x00056028 File Offset: 0x00054228
	private void Method12847(GClass92 gclass92_0, object object_0, GClass271 gclass271_0)
	{
		this.Method12848(gclass92_0, gclass271_0, object_0);
		string string_;
		GClass106.Method12846(object_0, gclass271_0.GetUnderlyingType(), out string_);
		gclass92_0.WriteValue(string_);
		this.Method12849(gclass92_0, gclass271_0, object_0);
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x00056060 File Offset: 0x00054260
	private void Method12848(GClass92 gclass92_0, GClass262 gclass262_0, object object_0)
	{
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(null, gclass92_0.GetPath(), "Started serializing {0}".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType())), null);
		}
		gclass262_0.Method1380(object_0, this.jsonSerializer2.streamingContext2);
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x000560C4 File Offset: 0x000542C4
	private void Method12849(GClass92 gclass92_0, GClass262 gclass262_0, object object_0)
	{
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(null, gclass92_0.GetPath(), "Finished serializing {0}".Method6825(CultureInfo.InvariantCulture, gclass262_0.GetUnderlyingType())), null);
		}
		gclass262_0.Method1381(object_0, this.jsonSerializer2.streamingContext2);
	}

	// Token: 0x06000951 RID: 2385 RVA: 0x00056128 File Offset: 0x00054328
	private void Method12850(GClass92 gclass92_0, object object_0, GClass268 gclass268_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		this.Method12848(gclass92_0, gclass268_0, object_0);
		this.list.Add(object_0);
		this.Method12852(gclass92_0, object_0, gclass268_0, gclass200_0, gclass263_0, gclass200_1);
		int top = gclass92_0.GetTop();
		for (int i = 0; i < gclass268_0.RecoveredType17666960.Count; i++)
		{
			GClass200 gclass = gclass268_0.RecoveredType17666960[i];
			try
			{
				GClass262 gclass262_;
				object object_;
				if (this.Method12851(gclass92_0, object_0, gclass268_0, gclass200_0, gclass, out gclass262_, out object_))
				{
					gclass.Method9931(gclass92_0);
					this.Method12839(gclass92_0, object_, gclass262_, gclass, gclass268_0, gclass200_0);
				}
			}
			catch (Exception exception_)
			{
				if (!base.Method4120(object_0, gclass268_0, gclass.GetText7760_9879(), null, gclass92_0.GetContainerPath(), exception_))
				{
					throw;
				}
				this.Method12870(gclass92_0, top);
			}
		}
		GDelegate1 recoveredType11756952_ = gclass268_0.GetRecoveredType11756952_8957();
		IEnumerable<KeyValuePair<object, object>> enumerable = (recoveredType11756952_ != null) ? recoveredType11756952_(object_0) : null;
		if (enumerable != null)
		{
			foreach (KeyValuePair<object, object> keyValuePair in enumerable)
			{
				GClass262 gclass262_2 = this.Method12837(keyValuePair.Key);
				GClass262 gclass262_3 = this.Method12836(keyValuePair.Value);
				bool flag;
				string text = this.Method12869(gclass92_0, keyValuePair.Key, gclass262_2, out flag);
				text = ((gclass268_0.Func6964 != null) ? gclass268_0.Func6964(text) : text);
				if (this.Method12841(keyValuePair.Value, null, gclass262_3, gclass268_0, gclass200_0))
				{
					gclass92_0.WritePropertyName(text);
					this.Method12844(gclass92_0, keyValuePair.Value);
				}
				else if (this.Method12843(gclass92_0, keyValuePair.Value, null, gclass262_3, gclass268_0, gclass200_0))
				{
					gclass92_0.WritePropertyName(text);
					this.Method12839(gclass92_0, keyValuePair.Value, gclass262_3, null, gclass268_0, gclass200_0);
				}
			}
		}
		gclass92_0.WriteEndObject();
		this.list.RemoveAt(this.list.Count - 1);
		this.Method12849(gclass92_0, gclass268_0, object_0);
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x00056310 File Offset: 0x00054510
	private bool Method12851(GClass92 gclass92_0, object object_0, GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_0, GClass200 gclass200_1, [GAttribute16(true)] [GAttribute17(2)] out GClass262 gclass262_0, [GAttribute17(2)] out object object_1)
	{
		if (!gclass200_1.GetFlag7770_9897() && gclass200_1.GetFlag7771_9899() && this.Method12871(gclass92_0, gclass200_1, object_0) && this.Method12872(gclass92_0, gclass200_1, object_0))
		{
			if (gclass200_1.GetRecoveredType02517763_9877() == null)
			{
				gclass200_1.SetRecoveredType02517763_9878(this.jsonSerializer2._recoveredType21142968.ResolveContract(gclass200_1.GetType7762_9891()));
			}
			object_1 = gclass200_1.GetRecoveredType13467767_9887().Method8005(object_0);
			gclass262_0 = (gclass200_1.GetRecoveredType02517763_9877().flag6 ? gclass200_1.GetRecoveredType02517763_9877() : this.Method12836(object_1));
			if (this.Method12842(object_1, gclass263_0 as GClass268, gclass200_1))
			{
				if (this.Method12841(object_1, gclass200_1, gclass262_0, gclass263_0, gclass200_0))
				{
					gclass200_1.Method9931(gclass92_0);
					this.Method12844(gclass92_0, object_1);
					return false;
				}
				if (!this.Method12843(gclass92_0, object_1, gclass200_1, gclass262_0, gclass263_0, gclass200_0))
				{
					return false;
				}
				if (object_1 == null)
				{
					GClass268 gclass = gclass263_0 as GClass268;
					GEnum27 genum = gclass200_1.nullable2 ?? ((gclass != null) ? gclass.GetNullable6948_8951() : null).GetValueOrDefault();
					if (genum == (GEnum27)2)
					{
						throw GException3.Method1687(null, gclass92_0.GetContainerPath(), "Cannot write a null value for property '{0}'. Property requires a value.".Method6825(CultureInfo.InvariantCulture, gclass200_1.GetText7760_9879()), null);
					}
					if (genum == (GEnum27)3)
					{
						throw GException3.Method1687(null, gclass92_0.GetContainerPath(), "Cannot write a null value for property '{0}'. Property requires a non-null value.".Method6825(CultureInfo.InvariantCulture, gclass200_1.GetText7760_9879()), null);
					}
				}
				return true;
			}
		}
		gclass262_0 = null;
		object_1 = null;
		return false;
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x000564A4 File Offset: 0x000546A4
	private void Method12852(GClass92 gclass92_0, object object_0, GClass262 gclass262_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		gclass92_0.WriteStartObject();
		if ((this.Method12840(gclass262_0, gclass200_0, gclass263_0, gclass200_1) ?? this.Method12856(this.jsonSerializer2._recoveredType13962959, (GEnum40)1)) && (gclass200_0 == null || gclass200_0.GetFlag7772_9901() || this.Method12853(gclass263_0, gclass200_0)))
		{
			this.Method12854(gclass92_0, gclass262_0.GetUnderlyingType(), object_0);
		}
		if (this.Method12867((GEnum30)1, gclass262_0, gclass200_0, gclass263_0, gclass200_1))
		{
			this.Method12855(gclass92_0, gclass262_0.GetUnderlyingType());
		}
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x00056530 File Offset: 0x00054730
	private bool Method12853([GAttribute17(2)] GClass263 gclass263_0, GClass200 gclass200_0)
	{
		GClass268 gclass = gclass263_0 as GClass268;
		return gclass != null && gclass.RecoveredType17666961.Contains(gclass200_0.GetText7760_9879());
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x0005655C File Offset: 0x0005475C
	private void Method12854(GClass92 gclass92_0, Type type_0, object object_0)
	{
		string text = this.Method12845(gclass92_0, object_0);
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(null, gclass92_0.GetPath(), "Writing object reference Id '{0}' for {1}.".Method6825(CultureInfo.InvariantCulture, text, type_0)), null);
		}
		gclass92_0.WritePropertyName("$id", false);
		gclass92_0.WriteValue(text);
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x000565C8 File Offset: 0x000547C8
	private void Method12855(GClass92 gclass92_0, Type type_0)
	{
		string typeName = GClass279.GetTypeName(type_0, this.jsonSerializer2._recoveredType19652958, this.jsonSerializer2._recoveredType20112971);
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(null, gclass92_0.GetPath(), "Writing type name '{0}' for {1}.".Method6825(CultureInfo.InvariantCulture, typeName, type_0)), null);
		}
		gclass92_0.WritePropertyName("$type", false);
		gclass92_0.WriteValue(typeName);
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x000090FA File Offset: 0x000072FA
	private bool Method12856(GEnum17 genum17_0, GEnum17 genum17_1)
	{
		return (genum17_0 & genum17_1) == genum17_1;
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x000090FA File Offset: 0x000072FA
	private bool Method12856(GEnum40 genum40_0, GEnum40 genum40_1)
	{
		return (genum40_0 & genum40_1) == genum40_1;
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x000090FA File Offset: 0x000072FA
	private bool Method12856(GEnum30 genum30_0, GEnum30 genum30_1)
	{
		return (genum30_0 & genum30_1) == genum30_1;
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x00056648 File Offset: 0x00054848
	private void Method12859(GClass92 gclass92_0, GClass470 gclass470_0, object object_0, GClass262 gclass262_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_0)
	{
		if (this.Method12841(object_0, null, gclass262_0, gclass263_0, gclass200_0))
		{
			this.Method12844(gclass92_0, object_0);
			return;
		}
		if (this.Method12843(gclass92_0, object_0, null, gclass262_0, gclass263_0, gclass200_0))
		{
			this.list.Add(object_0);
			if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
			{
				this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(null, gclass92_0.GetPath(), "Started serializing {0} with converter {1}.".Method6825(CultureInfo.InvariantCulture, object_0.GetType(), gclass470_0.GetType())), null);
			}
			gclass470_0.WriteJson(gclass92_0, object_0, this.Method12835());
			if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Info)
			{
				this._recoveredType17753200.WriteTrace(TraceLevel.Info, GStruct29.Method3522(null, gclass92_0.GetPath(), "Finished serializing {0} with converter {1}.".Method6825(CultureInfo.InvariantCulture, object_0.GetType(), gclass470_0.GetType())), null);
			}
			this.list.RemoveAt(this.list.Count - 1);
		}
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x00056748 File Offset: 0x00054948
	private void Method12860(GClass92 gclass92_0, IEnumerable ienumerable_0, GClass264 gclass264_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		GInterface9 ginterface = ienumerable_0 as GInterface9;
		object obj = (ginterface != null) ? ginterface.Value8359 : ienumerable_0;
		this.Method12848(gclass92_0, gclass264_0, obj);
		this.list.Add(obj);
		bool flag = this.Method12863(gclass92_0, obj, gclass264_0, gclass200_0, gclass263_0, gclass200_1);
		gclass92_0.WriteStartArray();
		int top = gclass92_0.GetTop();
		int num = 0;
		foreach (object object_ in ienumerable_0)
		{
			try
			{
				GClass262 gclass262_ = gclass264_0.GetFinalItemContract() ?? this.Method12836(object_);
				if (this.Method12841(object_, null, gclass262_, gclass264_0, gclass200_0))
				{
					this.Method12844(gclass92_0, object_);
				}
				else if (this.Method12843(gclass92_0, object_, null, gclass262_, gclass264_0, gclass200_0))
				{
					this.Method12839(gclass92_0, object_, gclass262_, null, gclass264_0, gclass200_0);
				}
			}
			catch (Exception exception_)
			{
				if (!base.Method4120(obj, gclass264_0, num, null, gclass92_0.GetContainerPath(), exception_))
				{
					throw;
				}
				this.Method12870(gclass92_0, top);
			}
			finally
			{
				num++;
			}
		}
		gclass92_0.WriteEndArray();
		if (flag)
		{
			gclass92_0.WriteEndObject();
		}
		this.list.RemoveAt(this.list.Count - 1);
		this.Method12849(gclass92_0, gclass264_0, obj);
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x000568B0 File Offset: 0x00054AB0
	private void Method12861(GClass92 gclass92_0, Array array_0, GClass264 gclass264_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		this.Method12848(gclass92_0, gclass264_0, array_0);
		this.list.Add(array_0);
		bool flag = this.Method12863(gclass92_0, array_0, gclass264_0, gclass200_0, gclass263_0, gclass200_1);
		this.Method12861(gclass92_0, array_0, gclass264_0, gclass200_0, gclass92_0.GetTop(), GClass131.GetItemArray2540_3182<int>());
		if (flag)
		{
			gclass92_0.WriteEndObject();
		}
		this.list.RemoveAt(this.list.Count - 1);
		this.Method12849(gclass92_0, gclass264_0, array_0);
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x00056920 File Offset: 0x00054B20
	private void Method12861(GClass92 gclass92_0, Array array_0, GClass264 gclass264_0, [GAttribute17(2)] GClass200 gclass200_0, int int_0, int[] int_1)
	{
		int num = int_1.Length;
		int[] array = new int[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = int_1[i];
		}
		gclass92_0.WriteStartArray();
		int j = array_0.GetLowerBound(num);
		while (j <= array_0.GetUpperBound(num))
		{
			array[num] = j;
			if (array.Length == array_0.Rank)
			{
				object value = array_0.GetValue(array);
				try
				{
					GClass262 gclass262_ = gclass264_0.GetFinalItemContract() ?? this.Method12836(value);
					if (this.Method12841(value, null, gclass262_, gclass264_0, gclass200_0))
					{
						this.Method12844(gclass92_0, value);
					}
					else if (this.Method12843(gclass92_0, value, null, gclass262_, gclass264_0, gclass200_0))
					{
						this.Method12839(gclass92_0, value, gclass262_, null, gclass264_0, gclass200_0);
					}
					goto IL_E2;
				}
				catch (Exception exception_)
				{
					if (!base.Method4120(array_0, gclass264_0, j, null, gclass92_0.GetContainerPath(), exception_))
					{
						throw;
					}
					this.Method12870(gclass92_0, int_0 + 1);
					goto IL_E2;
				}
				goto IL_D2;
			}
			goto IL_D2;
			IL_E2:
			j++;
			continue;
			IL_D2:
			this.Method12861(gclass92_0, array_0, gclass264_0, gclass200_0, int_0 + 1, array);
			goto IL_E2;
		}
		gclass92_0.WriteEndArray();
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x00056A30 File Offset: 0x00054C30
	private bool Method12863(GClass92 gclass92_0, object object_0, GClass264 gclass264_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		bool flag = (this.Method12840(gclass264_0, gclass200_0, gclass263_0, gclass200_1) ?? this.Method12856(this.jsonSerializer2._recoveredType13962959, (GEnum40)2)) && (gclass200_0 == null || gclass200_0.GetFlag7772_9901() || this.Method12853(gclass263_0, gclass200_0));
		bool flag2 = this.Method12867((GEnum30)2, gclass264_0, gclass200_0, gclass263_0, gclass200_1);
		bool flag3 = flag || flag2;
		if (flag3)
		{
			gclass92_0.WriteStartObject();
			if (flag)
			{
				this.Method12854(gclass92_0, gclass264_0.GetUnderlyingType(), object_0);
			}
			if (flag2)
			{
				this.Method12855(gclass92_0, object_0.GetType());
			}
			gclass92_0.WritePropertyName("$values", false);
		}
		if (gclass264_0.GetItemContract() == null)
		{
			gclass264_0.SetItemContract(this.jsonSerializer2._recoveredType21142968.ResolveContract(gclass264_0.GetCollectionItemType() ?? typeof(object)));
		}
		return flag3;
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x00056B0C File Offset: 0x00054D0C
	[SecuritySafeCritical]
	private void Method12864(GClass92 gclass92_0, ISerializable iserializable_0, GClass267 gclass267_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		if (!GClass259.IsFullyTrusted())
		{
			string text = "Type '{0}' implements ISerializable but cannot be serialized using the ISerializable interface because the current application is not fully trusted and ISerializable can expose secure data." + Environment.NewLine + "To fix this error either change the environment to be fully trusted, change the application to not deserialize the type, add JsonObjectAttribute to the type or change the JsonSerializer setting ContractResolver to use a new DefaultContractResolver with IgnoreSerializableInterface set to true." + Environment.NewLine;
			text = text.Method6825(CultureInfo.InvariantCulture, iserializable_0.GetType());
			throw GException3.Method1687(null, gclass92_0.GetContainerPath(), text, null);
		}
		this.Method12848(gclass92_0, gclass267_0, iserializable_0);
		this.list.Add(iserializable_0);
		this.Method12852(gclass92_0, iserializable_0, gclass267_0, gclass200_0, gclass263_0, gclass200_1);
		SerializationInfo serializationInfo = new SerializationInfo(gclass267_0.GetUnderlyingType(), new FormatterConverter());
		iserializable_0.GetObjectData(serializationInfo, this.jsonSerializer2.streamingContext2);
		foreach (SerializationEntry serializationEntry in serializationInfo)
		{
			GClass262 gclass262_ = this.Method12836(serializationEntry.Value);
			if (this.Method12841(serializationEntry.Value, null, gclass262_, gclass267_0, gclass200_0))
			{
				gclass92_0.WritePropertyName(serializationEntry.Name);
				this.Method12844(gclass92_0, serializationEntry.Value);
			}
			else if (this.Method12843(gclass92_0, serializationEntry.Value, null, gclass262_, gclass267_0, gclass200_0))
			{
				gclass92_0.WritePropertyName(serializationEntry.Name);
				this.Method12839(gclass92_0, serializationEntry.Value, gclass262_, null, gclass267_0, gclass200_0);
			}
		}
		gclass92_0.WriteEndObject();
		this.list.RemoveAt(this.list.Count - 1);
		this.Method12849(gclass92_0, gclass267_0, iserializable_0);
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x00056C5C File Offset: 0x00054E5C
	private void Method12865(GClass92 gclass92_0, IDynamicMetaObjectProvider idynamicMetaObjectProvider_0, GClass265 gclass265_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		this.Method12848(gclass92_0, gclass265_0, idynamicMetaObjectProvider_0);
		this.list.Add(idynamicMetaObjectProvider_0);
		this.Method12852(gclass92_0, idynamicMetaObjectProvider_0, gclass265_0, gclass200_0, gclass263_0, gclass200_1);
		int top = gclass92_0.GetTop();
		for (int i = 0; i < gclass265_0.GetRecoveredType17661570_2298().Count; i++)
		{
			GClass200 gclass = gclass265_0.GetRecoveredType17661570_2298()[i];
			if (gclass.GetFlag7773_9903())
			{
				try
				{
					GClass262 gclass262_;
					object object_;
					if (this.Method12851(gclass92_0, idynamicMetaObjectProvider_0, gclass265_0, gclass200_0, gclass, out gclass262_, out object_))
					{
						gclass.Method9931(gclass92_0);
						this.Method12839(gclass92_0, object_, gclass262_, gclass, gclass265_0, gclass200_0);
					}
				}
				catch (Exception exception_)
				{
					if (!base.Method4120(idynamicMetaObjectProvider_0, gclass265_0, gclass.GetText7760_9879(), null, gclass92_0.GetContainerPath(), exception_))
					{
						throw;
					}
					this.Method12870(gclass92_0, top);
				}
			}
		}
		foreach (string text in idynamicMetaObjectProvider_0.GetDynamicMemberNames())
		{
			object object_2;
			if (gclass265_0.Method2301(idynamicMetaObjectProvider_0, text, out object_2))
			{
				try
				{
					GClass262 gclass262_2 = this.Method12836(object_2);
					if (this.Method12866(object_2) && this.Method12843(gclass92_0, object_2, null, gclass262_2, gclass265_0, gclass200_0))
					{
						string string_ = (gclass265_0.Func1574 != null) ? gclass265_0.Func1574(text) : text;
						gclass92_0.WritePropertyName(string_);
						this.Method12839(gclass92_0, object_2, gclass262_2, null, gclass265_0, gclass200_0);
					}
				}
				catch (Exception exception_2)
				{
					if (!base.Method4120(idynamicMetaObjectProvider_0, gclass265_0, text, null, gclass92_0.GetContainerPath(), exception_2))
					{
						throw;
					}
					this.Method12870(gclass92_0, top);
				}
			}
		}
		gclass92_0.WriteEndObject();
		this.list.RemoveAt(this.list.Count - 1);
		this.Method12849(gclass92_0, gclass265_0, idynamicMetaObjectProvider_0);
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x00056E20 File Offset: 0x00055020
	[GAttribute18(2)]
	private bool Method12866(object object_0)
	{
		return (this.jsonSerializer2.nullValueHandling2 != (GEnum24)1 || object_0 != null) && (!this.Method12856(this.jsonSerializer2.defaultValueHandling2, (GEnum17)1) || (object_0 != null && !GClass221.Method11628(object_0, GClass279.GetDefaultValue(object_0.GetType()))));
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x00056E70 File Offset: 0x00055070
	[GAttribute18(2)]
	private bool Method12867(GEnum30 genum30_0, [GAttribute17(1)] GClass262 gclass262_0, GClass200 gclass200_0, GClass263 gclass263_0, GClass200 gclass200_1)
	{
		GEnum30 genum30_ = ((gclass200_0 != null) ? gclass200_0.GetNullable7779_9921() : null) ?? (((gclass200_1 != null) ? gclass200_1.GetNullable7786_9927() : null) ?? (((gclass263_0 != null) ? gclass263_0.GetItemTypeNameHandling() : null) ?? this.jsonSerializer2.typeNameHandling2));
		if (this.Method12856(genum30_, genum30_0))
		{
			return true;
		}
		if (this.Method12856(genum30_, (GEnum30)4))
		{
			if (gclass200_0 != null)
			{
				if (gclass262_0.nonNullableUnderlyingType != gclass200_0.GetRecoveredType02517763_9877().GetCreatedType())
				{
					return true;
				}
			}
			else if (gclass263_0 != null)
			{
				if (gclass263_0.GetItemContract() == null || gclass262_0.nonNullableUnderlyingType != gclass263_0.GetItemContract().GetCreatedType())
				{
					return true;
				}
			}
			else if (this.type3 != null && this.list.Count == this.number2)
			{
				GClass262 gclass = this.jsonSerializer2._recoveredType21142968.ResolveContract(this.type3);
				if (gclass262_0.nonNullableUnderlyingType != gclass.GetCreatedType())
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x00056FB4 File Offset: 0x000551B4
	private void Method12868(GClass92 gclass92_0, IDictionary idictionary_0, GClass266 gclass266_0, [GAttribute17(2)] GClass200 gclass200_0, [GAttribute17(2)] GClass263 gclass263_0, [GAttribute17(2)] GClass200 gclass200_1)
	{
		GInterface8 ginterface = idictionary_0 as GInterface8;
		object obj = (ginterface != null) ? ginterface.Value7881 : idictionary_0;
		this.Method12848(gclass92_0, gclass266_0, obj);
		this.list.Add(obj);
		this.Method12852(gclass92_0, obj, gclass266_0, gclass200_0, gclass263_0, gclass200_1);
		if (gclass266_0.GetItemContract() == null)
		{
			gclass266_0.SetItemContract(this.jsonSerializer2._recoveredType21142968.ResolveContract(gclass266_0.GetType4178_5366() ?? typeof(object)));
		}
		if (gclass266_0.GetRecoveredType02514179_5367() == null)
		{
			gclass266_0.SetRecoveredType02514179_5368(this.jsonSerializer2._recoveredType21142968.ResolveContract(gclass266_0.GetType4177_5365() ?? typeof(object)));
		}
		int top = gclass92_0.GetTop();
		foreach (object obj2 in idictionary_0)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
			bool bool_;
			string text = this.Method12869(gclass92_0, dictionaryEntry.Key, gclass266_0.GetRecoveredType02514179_5367(), out bool_);
			text = ((gclass266_0.Func4189 != null) ? gclass266_0.Func4189(text) : text);
			try
			{
				object value = dictionaryEntry.Value;
				GClass262 gclass262_ = gclass266_0.GetFinalItemContract() ?? this.Method12836(value);
				if (this.Method12841(value, null, gclass262_, gclass266_0, gclass200_0))
				{
					gclass92_0.WritePropertyName(text, bool_);
					this.Method12844(gclass92_0, value);
				}
				else if (this.Method12843(gclass92_0, value, null, gclass262_, gclass266_0, gclass200_0))
				{
					gclass92_0.WritePropertyName(text, bool_);
					this.Method12839(gclass92_0, value, gclass262_, null, gclass266_0, gclass200_0);
				}
			}
			catch (Exception exception_)
			{
				if (!base.Method4120(obj, gclass266_0, text, null, gclass92_0.GetContainerPath(), exception_))
				{
					throw;
				}
				this.Method12870(gclass92_0, top);
			}
		}
		gclass92_0.WriteEndObject();
		this.list.RemoveAt(this.list.Count - 1);
		this.Method12849(gclass92_0, gclass266_0, obj);
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x000571A8 File Offset: 0x000553A8
	private string Method12869(GClass92 gclass92_0, object object_0, GClass262 gclass262_0, out bool bool_0)
	{
		if (gclass262_0._recoveredType17440783 == (GEnum44)3)
		{
			GClass270 gclass = (GClass270)gclass262_0;
			switch (gclass.GetRecoveredType206110432_13502())
			{
			case GEnum50.Single:
			case GEnum50.SingleNullable:
			{
				float num = (float)object_0;
				bool_0 = false;
				return num.ToString("R", CultureInfo.InvariantCulture);
			}
			case GEnum50.Double:
			case GEnum50.DoubleNullable:
			{
				double num2 = (double)object_0;
				bool_0 = false;
				return num2.ToString("R", CultureInfo.InvariantCulture);
			}
			case GEnum50.DateTime:
			case GEnum50.DateTimeNullable:
			{
				DateTime dateTime_ = GClass125.Method2108((DateTime)object_0, gclass92_0.GetDateTimeZoneHandling());
				bool_0 = false;
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				GClass125.Method2131(stringWriter, dateTime_, gclass92_0.GetDateFormatHandling(), gclass92_0.DateFormatString, gclass92_0.GetCulture());
				return stringWriter.ToString();
			}
			case GEnum50.DateTimeOffset:
			case GEnum50.DateTimeOffsetNullable:
			{
				bool_0 = false;
				StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
				GClass125.Method2136(stringWriter2, (DateTimeOffset)object_0, gclass92_0.GetDateFormatHandling(), gclass92_0.DateFormatString, gclass92_0.GetCulture());
				return stringWriter2.ToString();
			}
			default:
			{
				bool_0 = true;
				string result;
				if (gclass.flag4 && GClass275.Method5804(gclass.nonNullableUnderlyingType, object_0, null, out result))
				{
					return result;
				}
				return Convert.ToString(object_0, CultureInfo.InvariantCulture);
			}
			}
		}
		else
		{
			string result2;
			if (GClass106.Method12846(object_0, object_0.GetType(), out result2))
			{
				bool_0 = true;
				return result2;
			}
			bool_0 = true;
			return object_0.ToString();
		}
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x0000BD79 File Offset: 0x00009F79
	private void Method12870(GClass92 gclass92_0, int int_0)
	{
		base.Method4119();
		if (gclass92_0.GetWriteState() == (GEnum31)5)
		{
			gclass92_0.WriteNull();
		}
		while (gclass92_0.GetTop() > int_0)
		{
			gclass92_0.WriteEnd();
		}
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x000572F4 File Offset: 0x000554F4
	private bool Method12871(GClass92 gclass92_0, GClass200 gclass200_0, object object_0)
	{
		if (gclass200_0.Predicate7788 == null)
		{
			return true;
		}
		bool flag = gclass200_0.Predicate7788(object_0);
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(null, gclass92_0.GetPath(), "ShouldSerialize result for property '{0}' on {1}: {2}".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879(), gclass200_0.GetType7764_9881(), flag)), null);
		}
		return flag;
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x0005736C File Offset: 0x0005556C
	private bool Method12872(GClass92 gclass92_0, GClass200 gclass200_0, object object_0)
	{
		if (gclass200_0.Predicate7790 == null)
		{
			return true;
		}
		bool flag = gclass200_0.Predicate7790(object_0);
		if (this._recoveredType17753200 != null && this._recoveredType17753200.GetLevelFilter() >= TraceLevel.Verbose)
		{
			this._recoveredType17753200.WriteTrace(TraceLevel.Verbose, GStruct29.Method3522(null, gclass92_0.GetPath(), "IsSpecified result for property '{0}' on {1}: {2}".Method6825(CultureInfo.InvariantCulture, gclass200_0.GetText7760_9879(), gclass200_0.GetType7764_9881(), flag)), null);
		}
		return flag;
	}

	// Token: 0x040004FC RID: 1276
	[GAttribute17(2)]
	private Type type3;

	// Token: 0x040004FD RID: 1277
	private int number2;

	// Token: 0x040004FE RID: 1278
	private readonly List<object> list = new List<object>();
}
