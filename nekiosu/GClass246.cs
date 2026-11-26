using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;

// Token: 0x020001D5 RID: 469
[ComVisible(false)]
public sealed class GClass246
{
	// Token: 0x06000EEA RID: 3818 RVA: 0x0000FDC8 File Offset: 0x0000DFC8
	public GEnum53 GetUndefinedSchemaIdHandling()
	{
		return this.undefinedSchemaIdHandling;
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x0000FDD0 File Offset: 0x0000DFD0
	public void SetUndefinedSchemaIdHandling(GEnum53 genum53_0)
	{
		this.undefinedSchemaIdHandling = genum53_0;
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x0000FDD9 File Offset: 0x0000DFD9
	public GInterface20 GetContractResolver()
	{
		if (this.contractResolver == null)
		{
			return GClass54.GetInstance();
		}
		return this.contractResolver;
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x0000FDEF File Offset: 0x0000DFEF
	public void SetContractResolver(GInterface20 ginterface20_0)
	{
		this.contractResolver = ginterface20_0;
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x0000FDF8 File Offset: 0x0000DFF8
	private GClass154 GetCurrentSchema()
	{
		return this.currentSchema;
	}

	// Token: 0x06000EEF RID: 3823 RVA: 0x0000FE00 File Offset: 0x0000E000
	private void Push(GClass246.GClass247 gclass247_0)
	{
		this.currentSchema = gclass247_0.GetSchema();
		this.iList.Add(gclass247_0);
		this.resolver.GetIList9362_11936().Add(gclass247_0.GetSchema());
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x00061EEC File Offset: 0x000600EC
	private GClass246.GClass247 Pop()
	{
		GClass246.GClass247 result = this.iList[this.iList.Count - 1];
		this.iList.RemoveAt(this.iList.Count - 1);
		GClass246.GClass247 gclass = this.iList.LastOrDefault<GClass246.GClass247>();
		if (gclass != null)
		{
			this.currentSchema = gclass.GetSchema();
			return result;
		}
		this.currentSchema = null;
		return result;
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x0000FE30 File Offset: 0x0000E030
	public GClass154 Method10019(Type type_0)
	{
		return this.Method10019(type_0, new GClass224(), false);
	}

	// Token: 0x06000EF2 RID: 3826 RVA: 0x0000FE3F File Offset: 0x0000E03F
	public GClass154 Method10019(Type type_0, GClass224 gclass224_0)
	{
		return this.Method10019(type_0, gclass224_0, false);
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x0000FE4A File Offset: 0x0000E04A
	public GClass154 Method10019(Type type_0, bool bool_0)
	{
		return this.Method10019(type_0, new GClass224(), bool_0);
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x0000FE59 File Offset: 0x0000E059
	public GClass154 Method10019(Type type_0, GClass224 gclass224_0, bool bool_0)
	{
		GClass228.Method12216(type_0, "type");
		GClass228.Method12216(gclass224_0, "resolver");
		this.resolver = gclass224_0;
		return this.GenerateInternal(type_0, (!bool_0) ? ((GEnum27)2) : ((GEnum27)0), false);
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x00061F50 File Offset: 0x00060150
	private string GetTitle(Type type_0)
	{
		GAttribute0 attribute = GClass259.GetAttribute<GAttribute0>(type_0);
		if (!GClass164.Method6824((attribute != null) ? attribute.Title : null))
		{
			return attribute.Title;
		}
		return null;
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x00061F80 File Offset: 0x00060180
	private string GetDescription(Type type_0)
	{
		GAttribute0 attribute = GClass259.GetAttribute<GAttribute0>(type_0);
		if (!GClass164.Method6824((attribute != null) ? attribute.Description : null))
		{
			return attribute.Description;
		}
		DescriptionAttribute descriptionAttribute = GClass279.Method3911<DescriptionAttribute>(type_0);
		if (descriptionAttribute == null)
		{
			return null;
		}
		return descriptionAttribute.Description;
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x00061FC0 File Offset: 0x000601C0
	private string GetId(Type type_0, bool bool_0)
	{
		GAttribute0 attribute = GClass259.GetAttribute<GAttribute0>(type_0);
		if (!GClass164.Method6824((attribute != null) ? attribute.Id : null))
		{
			return attribute.Id;
		}
		if (bool_0)
		{
			return null;
		}
		GEnum53 genum = this.GetUndefinedSchemaIdHandling();
		string result;
		if (genum != (GEnum53)1)
		{
			if (genum != (GEnum53)2)
			{
				result = null;
			}
			else
			{
				result = type_0.AssemblyQualifiedName;
			}
		}
		else
		{
			result = type_0.FullName;
		}
		return result;
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x00062018 File Offset: 0x00060218
	private GClass154 GenerateInternal(Type type_0, GEnum27 genum27_0, bool bool_0)
	{
		GClass246.GClass248 gclass = new GClass246.GClass248();
		gclass.type = type_0;
		GClass228.Method12216(gclass.type, "type");
		string id = this.GetId(gclass.type, false);
		string id2 = this.GetId(gclass.type, true);
		if (!GClass164.Method6824(id))
		{
			GClass154 gclass2 = this.resolver.Method11938(id);
			if (gclass2 != null)
			{
				if (genum27_0 != (GEnum27)2 && !GClass246.Method10028(gclass2.GetNullable5098_6384(), GEnum109.Null))
				{
					gclass2.SetNullable5098_6385(gclass2.GetNullable5098_6384() | GEnum109.Null);
				}
				if (bool_0 && !gclass2.GetNullable5093_6374().GetValueOrDefault())
				{
					gclass2.SetNullable5093_6375(new bool?(true));
				}
				return gclass2;
			}
		}
		if (this.iList.Any(new Func<GClass246.GClass247, bool>(gclass.MatchesType)))
		{
			throw new GException0("Unresolved circular reference for type '{0}'. Explicitly define an Id for the type using a JsonObject/JsonArray attribute or automatically generate a type Id using the UndefinedSchemaIdHandling property.".Method6825(CultureInfo.InvariantCulture, gclass.type));
		}
		GClass262 gclass3 = this.GetContractResolver().ResolveContract(gclass.type);
		bool flag = (gclass3.Converter ?? gclass3.InternalConverter) != null;
		this.Push(new GClass246.GClass247(gclass.type, new GClass154()));
		if (id2 != null)
		{
			this.GetCurrentSchema().SetText5091_6371(id2);
		}
		if (bool_0)
		{
			this.GetCurrentSchema().SetNullable5093_6375(new bool?(true));
		}
		this.GetCurrentSchema().SetText5092_6373(this.GetTitle(gclass.type));
		this.GetCurrentSchema().SetText5097_6383(this.GetDescription(gclass.type));
		if (flag)
		{
			this.GetCurrentSchema().SetNullable5098_6385(new GEnum109?(GEnum109.Any));
		}
		else
		{
			switch (gclass3._recoveredType17440783)
			{
			case (GEnum44)1:
				this.GetCurrentSchema().SetNullable5098_6385(new GEnum109?(this.AddNullType(GEnum109.Object, genum27_0)));
				this.GetCurrentSchema().SetText5091_6371(this.GetId(gclass.type, false));
				this.GenerateObjectSchema(gclass.type, (GClass268)gclass3);
				break;
			case (GEnum44)2:
			{
				this.GetCurrentSchema().SetNullable5098_6385(new GEnum109?(this.AddNullType(GEnum109.Array, genum27_0)));
				this.GetCurrentSchema().SetText5091_6371(this.GetId(gclass.type, false));
				GAttribute3 attribute = GClass259.GetAttribute<GAttribute3>(gclass.type);
				bool flag2 = attribute == null || attribute.Flag8459;
				Type collectionItemType = GClass279.GetCollectionItemType(gclass.type);
				if (collectionItemType != null)
				{
					this.GetCurrentSchema().SetIList5109_6407(new List<GClass154>());
					this.GetCurrentSchema().GetIList5109_6406().Add(this.GenerateInternal(collectionItemType, (!flag2) ? ((GEnum27)2) : ((GEnum27)0), false));
				}
				break;
			}
			case (GEnum44)3:
				this.GetCurrentSchema().SetNullable5098_6385(new GEnum109?(this.GetJsonSchemaType(gclass.type, genum27_0)));
				if (this.GetCurrentSchema().GetNullable5098_6384().GetValueOrDefault() == GEnum109.Integer && gclass.type.Method6709() && !gclass.type.IsDefined(typeof(FlagsAttribute), true))
				{
					this.GetCurrentSchema().SetIList5119_6427(new List<GClass495>());
					GClass206 enumValuesAndNames = GClass275.GetEnumValuesAndNames(gclass.type);
					for (int i = 0; i < enumValuesAndNames.textArray3.Length; i++)
					{
						ulong value = enumValuesAndNames.numberArray2[i];
						GClass495 item = GClass495.FromObject(Enum.ToObject(gclass.type, value));
						this.GetCurrentSchema().GetIList5119_6426().Add(item);
					}
				}
				break;
			case (GEnum44)4:
			{
				GEnum109 value2 = (!GClass279.IsNullable(gclass3.GetUnderlyingType())) ? GEnum109.String : this.AddNullType(GEnum109.String, genum27_0);
				this.GetCurrentSchema().SetNullable5098_6385(new GEnum109?(value2));
				break;
			}
			case (GEnum44)5:
			{
				this.GetCurrentSchema().SetNullable5098_6385(new GEnum109?(this.AddNullType(GEnum109.Object, genum27_0)));
				Type type;
				Type type_;
				GClass279.GetDictionaryKeyValueTypes(gclass.type, out type, out type_);
				if (type != null && this.GetContractResolver().ResolveContract(type)._recoveredType17440783 == (GEnum44)3)
				{
					this.GetCurrentSchema().SetRecoveredType11435115_6419(this.GenerateInternal(type_, (GEnum27)0, false));
				}
				break;
			}
			case (GEnum44)6:
			case (GEnum44)8:
				this.GetCurrentSchema().SetNullable5098_6385(new GEnum109?(GEnum109.Any));
				break;
			case (GEnum44)7:
				this.GetCurrentSchema().SetNullable5098_6385(new GEnum109?(this.AddNullType(GEnum109.Object, genum27_0)));
				this.GetCurrentSchema().SetText5091_6371(this.GetId(gclass.type, false));
				this.GenerateISerializableContract(gclass.type, (GClass267)gclass3);
				break;
			default:
				throw new GException0("Unexpected contract type: {0}".Method6825(CultureInfo.InvariantCulture, gclass3));
			}
		}
		return this.Pop().GetSchema();
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x0000FE87 File Offset: 0x0000E087
	private GEnum109 AddNullType(GEnum109 genum109_0, GEnum27 genum27_0)
	{
		if (genum27_0 != (GEnum27)2)
		{
			return genum109_0 | GEnum109.Null;
		}
		return genum109_0;
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x000090FA File Offset: 0x000072FA
	private bool Method10028(GEnum17 genum17_0, GEnum17 genum17_1)
	{
		return (genum17_0 & genum17_1) == genum17_1;
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x000624A8 File Offset: 0x000606A8
	private void GenerateObjectSchema(Type type_0, GClass268 gclass268_0)
	{
		this.GetCurrentSchema().SetIDictionary5114_6417(new Dictionary<string, GClass154>());
		foreach (GClass200 gclass in gclass268_0.RecoveredType17666960)
		{
			if (!gclass.GetFlag7770_9897())
			{
				bool flag = gclass.GetNullable7775_9913().GetValueOrDefault() == (GEnum24)1 || this.Method10028(gclass.GetNullable7776_9915().GetValueOrDefault(), (GEnum17)1) || gclass.Predicate7788 != null || gclass.Predicate7790 != null;
				GClass154 gclass2 = this.GenerateInternal(gclass.GetType7762_9891(), gclass.Method9908(), !flag);
				if (gclass.Method9905() != null)
				{
					gclass2.SetJToken5121_6431(GClass495.FromObject(gclass.Method9905()));
				}
				this.GetCurrentSchema().GetIDictionary5114_6416().Add(gclass.GetText7760_9879(), gclass2);
			}
		}
		if (type_0.Method6711())
		{
			this.GetCurrentSchema().SetFlag5117_6423(false);
		}
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x0000FE93 File Offset: 0x0000E093
	private void GenerateISerializableContract(Type type_0, GClass267 gclass267_0)
	{
		this.GetCurrentSchema().SetFlag5117_6423(true);
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x000625AC File Offset: 0x000607AC
	internal static bool Method10028(GEnum109? nullable_0, GEnum109 genum109_0)
	{
		if (nullable_0 == null)
		{
			return true;
		}
		GEnum109? genum = nullable_0 & genum109_0;
		if (genum.GetValueOrDefault() == genum109_0 & genum != null)
		{
			return true;
		}
		if (genum109_0 == GEnum109.Integer)
		{
			uint? num = (uint)(nullable_0 & GEnum109.Float);
			if (num.GetValueOrDefault() == 2U & num != null)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x00062648 File Offset: 0x00060848
	private GEnum109 GetJsonSchemaType(Type type_0, GEnum27 genum27_0)
	{
		GEnum109 genum = GEnum109.None;
		if (genum27_0 != (GEnum27)2 && GClass279.IsNullable(type_0))
		{
			genum = GEnum109.Null;
			if (GClass279.IsNullableType(type_0))
			{
				type_0 = Nullable.GetUnderlyingType(type_0);
			}
		}
		GEnum50 genum2 = GClass111.Method1490(type_0);
		switch (genum2)
		{
		case GEnum50.Empty:
		case GEnum50.Object:
			return genum | GEnum109.String;
		case GEnum50.Char:
			return genum | GEnum109.String;
		case GEnum50.Boolean:
			return genum | GEnum109.Boolean;
		case GEnum50.SByte:
		case GEnum50.Int16:
		case GEnum50.UInt16:
		case GEnum50.Int32:
		case GEnum50.Byte:
		case GEnum50.UInt32:
		case GEnum50.Int64:
		case GEnum50.UInt64:
		case GEnum50.BigInteger:
			return genum | GEnum109.Integer;
		case GEnum50.Single:
		case GEnum50.Double:
		case GEnum50.Decimal:
			return genum | GEnum109.Float;
		case GEnum50.DateTime:
		case GEnum50.DateTimeOffset:
			return genum | GEnum109.String;
		case GEnum50.Guid:
		case GEnum50.TimeSpan:
		case GEnum50.Uri:
		case GEnum50.String:
		case GEnum50.Bytes:
			return genum | GEnum109.String;
		case GEnum50.DBNull:
			return genum | GEnum109.Null;
		}
		throw new GException0("Unexpected type code '{0}' for type '{1}'.".Method6825(CultureInfo.InvariantCulture, genum2, type_0));
	}

	// Token: 0x04000742 RID: 1858
	private GEnum53 undefinedSchemaIdHandling;

	// Token: 0x04000743 RID: 1859
	private GInterface20 contractResolver;

	// Token: 0x04000744 RID: 1860
	private GClass224 resolver;

	// Token: 0x04000745 RID: 1861
	private readonly IList<GClass246.GClass247> iList = new List<GClass246.GClass247>();

	// Token: 0x04000746 RID: 1862
	private GClass154 currentSchema;

	// Token: 0x020001D6 RID: 470
	public sealed class GClass247
	{
		// Token: 0x06000F00 RID: 3840 RVA: 0x0000FEB4 File Offset: 0x0000E0B4
		public GClass247(Type type_0, GClass154 gclass154_0)
		{
			GClass228.Method12216(type_0, "type");
			GClass228.Method12216(gclass154_0, "schema");
			this.targetType = type_0;
			this.schema = gclass154_0;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0000FEE0 File Offset: 0x0000E0E0
		public Type GetTargetType()
		{
			return this.targetType;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0000FEE8 File Offset: 0x0000E0E8
		public GClass154 GetSchema()
		{
			return this.schema;
		}

		// Token: 0x04000747 RID: 1863
		private readonly Type targetType;

		// Token: 0x04000748 RID: 1864
		private readonly GClass154 schema;
	}

	// Token: 0x020001D7 RID: 471
	public sealed class GClass248
	{
		// Token: 0x06000F03 RID: 3843 RVA: 0x0000FEF0 File Offset: 0x0000E0F0
		internal bool MatchesType(GClass246.GClass247 gclass247_0)
		{
			return gclass247_0.GetTargetType() == this.type;
		}

		// Token: 0x04000749 RID: 1865
		public Type type;
	}
}
