using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

// Token: 0x020001E9 RID: 489
[GAttribute17(0)]
[GAttribute18(1)]
public static class GClass259
{
	// Token: 0x06000F8E RID: 3982 RVA: 0x0001048A File Offset: 0x0000E68A
	[return: GAttribute17(2)]
	public static T GetAttribute<[GAttribute17(0)] T>(object object_0) where T : Attribute
	{
		return GClass239<T>.Method13842(object_0);
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x000643B8 File Offset: 0x000625B8
	public static bool CanTypeDescriptorConvertString(Type type_0, out TypeConverter typeConverter_0)
	{
		typeConverter_0 = TypeDescriptor.GetConverter(type_0);
		if (typeConverter_0 != null)
		{
			Type type = typeConverter_0.GetType();
			if (!string.Equals(type.FullName, "System.ComponentModel.ComponentConverter", StringComparison.Ordinal) && !string.Equals(type.FullName, "System.ComponentModel.ReferenceConverter", StringComparison.Ordinal) && !string.Equals(type.FullName, "System.Windows.Forms.Design.DataSourceConverter", StringComparison.Ordinal) && type != typeof(TypeConverter))
			{
				return typeConverter_0.CanConvertTo(typeof(string));
			}
		}
		return false;
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x00064438 File Offset: 0x00062638
	[return: GAttribute17(2)]
	public static DataContractAttribute GetDataContractAttribute(Type type_0)
	{
		Type type = type_0;
		while (type != null)
		{
			DataContractAttribute dataContractAttribute = GClass239<DataContractAttribute>.Method13842(type);
			if (dataContractAttribute != null)
			{
				return dataContractAttribute;
			}
			type = type.Method6707();
		}
		return null;
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x00064468 File Offset: 0x00062668
	[return: GAttribute17(2)]
	public static DataMemberAttribute GetDataMemberAttribute(MemberInfo memberInfo_0)
	{
		if (memberInfo_0.Method6702() == MemberTypes.Field)
		{
			return GClass239<DataMemberAttribute>.Method13842(memberInfo_0);
		}
		PropertyInfo propertyInfo = (PropertyInfo)memberInfo_0;
		DataMemberAttribute dataMemberAttribute = GClass239<DataMemberAttribute>.Method13842(propertyInfo);
		if (dataMemberAttribute == null && propertyInfo.IsVirtualProperty())
		{
			Type type = propertyInfo.DeclaringType;
			while (dataMemberAttribute == null && type != null)
			{
				PropertyInfo propertyInfo2 = (PropertyInfo)GClass279.GetMemberInfoFromType(type, propertyInfo);
				if (propertyInfo2 != null && propertyInfo2.IsVirtualProperty())
				{
					dataMemberAttribute = GClass239<DataMemberAttribute>.Method13842(propertyInfo2);
				}
				type = type.Method6707();
			}
		}
		return dataMemberAttribute;
	}

	// Token: 0x06000F92 RID: 3986 RVA: 0x000644E0 File Offset: 0x000626E0
	public static GEnum46 GetObjectMemberSerialization(Type type_0, bool bool_0)
	{
		GAttribute1 attribute = GClass259.GetAttribute<GAttribute1>(type_0);
		if (attribute != null)
		{
			return attribute.RecoveredType19324814;
		}
		if (GClass259.GetDataContractAttribute(type_0) != null)
		{
			return (GEnum46)1;
		}
		if (!bool_0 && GClass259.IsSerializable(type_0))
		{
			return (GEnum46)2;
		}
		return (GEnum46)0;
	}

	// Token: 0x06000F93 RID: 3987 RVA: 0x00064518 File Offset: 0x00062718
	[return: GAttribute17(2)]
	public static GClass470 GetJsonConverter(object object_0)
	{
		GAttribute4 attribute = GClass259.GetAttribute<GAttribute4>(object_0);
		if (attribute != null)
		{
			Func<object[], object> func = GClass259.activatorCache.Method4701(attribute.GetConverterType());
			if (func != null)
			{
				return (GClass470)func(attribute.ConverterParameters);
			}
		}
		return null;
	}

	// Token: 0x06000F94 RID: 3988 RVA: 0x00010492 File Offset: 0x0000E692
	public static GClass470 CreateJsonConverterInstance(Type type_0, [GAttribute17(new byte[]
	{
		2,
		1
	})] object[] object_0)
	{
		return (GClass470)GClass259.activatorCache.Method4701(type_0)(object_0);
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x000104AA File Offset: 0x0000E6AA
	public static GClass254 CreateNamingStrategyInstance(Type type_0, [GAttribute17(new byte[]
	{
		2,
		1
	})] object[] object_0)
	{
		return (GClass254)GClass259.activatorCache.Method4701(type_0)(object_0);
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x000104C2 File Offset: 0x0000E6C2
	[return: GAttribute17(2)]
	public static GClass254 GetContainerNamingStrategy(GAttribute0 gattribute0_0)
	{
		if (gattribute0_0.GetNamingStrategyInstance() == null)
		{
			if (gattribute0_0.NamingStrategyType == null)
			{
				return null;
			}
			gattribute0_0.SetNamingStrategyInstance(GClass259.CreateNamingStrategyInstance(gattribute0_0.NamingStrategyType, gattribute0_0.NamingStrategyParameters));
		}
		return gattribute0_0.GetNamingStrategyInstance();
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x00064558 File Offset: 0x00062758
	[return: GAttribute17(new byte[]
	{
		1,
		2,
		1,
		1
	})]
	private static Func<object[], object> Method4329(Type type_0)
	{
		GClass259.GClass261 gclass = new GClass259.GClass261();
		gclass.type = type_0;
		gclass.func = (GClass279.HasDefaultConstructor(gclass.type, false) ? GClass259.GetReflectionDelegateFactory().Method9977<object>(gclass.type) : null);
		return new Func<object[], object>(gclass.Method4319);
	}

	// Token: 0x06000F98 RID: 3992 RVA: 0x000104F9 File Offset: 0x0000E6F9
	[return: GAttribute17(2)]
	private static Type GetAssociatedMetadataType(Type type_0)
	{
		return GClass259.metadataTypeCache.Method4701(type_0);
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x000645A8 File Offset: 0x000627A8
	[return: GAttribute17(2)]
	private static Type GetAssociatedMetadataTypeFromAttribute(Type type_0)
	{
		foreach (Attribute attribute in GClass279.Method3913(type_0, null, true))
		{
			Type type = attribute.GetType();
			if (string.Equals(type.FullName, "System.ComponentModel.DataAnnotations.MetadataTypeAttribute", StringComparison.Ordinal))
			{
				if (GClass259.metadataClassTypeAccessor == null)
				{
					GClass259.metadataClassTypeAccessor = GClass171.Method7915(type, new string[]
					{
						"MetadataClassType"
					});
				}
				return (Type)GClass259.metadataClassTypeAccessor.Method7912(attribute, "MetadataClassType");
			}
		}
		return null;
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x00064624 File Offset: 0x00062824
	[return: GAttribute17(2)]
	private static T Method4332<[GAttribute17(0)] T>(Type type_0) where T : Attribute
	{
		Type associatedMetadataType = GClass259.GetAssociatedMetadataType(type_0);
		T t;
		if (associatedMetadataType != null)
		{
			t = GClass279.Method3911<T>(associatedMetadataType, true);
			if (t != null)
			{
				return t;
			}
		}
		t = GClass279.Method3911<T>(type_0, true);
		if (t != null)
		{
			return t;
		}
		Type[] interfaces = type_0.GetInterfaces();
		for (int i = 0; i < interfaces.Length; i++)
		{
			t = GClass279.Method3911<T>(interfaces[i], true);
			if (t != null)
			{
				return t;
			}
		}
		return default(T);
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x00064698 File Offset: 0x00062898
	[return: GAttribute17(2)]
	private static T Method4332<[GAttribute17(0)] T>(MemberInfo memberInfo_0) where T : Attribute
	{
		Type associatedMetadataType = GClass259.GetAssociatedMetadataType(memberInfo_0.DeclaringType);
		T t;
		if (associatedMetadataType != null)
		{
			MemberInfo memberInfoFromType = GClass279.GetMemberInfoFromType(associatedMetadataType, memberInfo_0);
			if (memberInfoFromType != null)
			{
				t = GClass279.Method3911<T>(memberInfoFromType, true);
				if (t != null)
				{
					return t;
				}
			}
		}
		t = GClass279.Method3911<T>(memberInfo_0, true);
		if (t != null)
		{
			return t;
		}
		if (memberInfo_0.DeclaringType != null)
		{
			Type[] interfaces = memberInfo_0.DeclaringType.GetInterfaces();
			for (int i = 0; i < interfaces.Length; i++)
			{
				MemberInfo memberInfoFromType2 = GClass279.GetMemberInfoFromType(interfaces[i], memberInfo_0);
				if (memberInfoFromType2 != null)
				{
					t = GClass279.Method3911<T>(memberInfoFromType2, true);
					if (t != null)
					{
						return t;
					}
				}
			}
		}
		return default(T);
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x00010506 File Offset: 0x0000E706
	public static bool IsNonSerializable(object object_0)
	{
		return GClass279.Method3911<NonSerializedAttribute>(object_0, false) != null;
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x00010512 File Offset: 0x0000E712
	public static bool IsSerializable(object object_0)
	{
		return GClass279.Method3911<SerializableAttribute>(object_0, false) != null;
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00064750 File Offset: 0x00062950
	[return: GAttribute17(2)]
	public static T Method4332<[GAttribute17(0)] T>(object object_0) where T : Attribute
	{
		Type type = object_0 as Type;
		if (type != null)
		{
			return GClass259.Method4332<T>(type);
		}
		MemberInfo memberInfo = object_0 as MemberInfo;
		if (memberInfo != null)
		{
			return GClass259.Method4332<T>(memberInfo);
		}
		return GClass279.Method3911<T>(object_0, true);
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x00064788 File Offset: 0x00062988
	[SecuritySafeCritical]
	public static bool UsesDynamicCodeGeneration()
	{
		if (GClass259.nullable == null)
		{
			try
			{
				new ReflectionPermission(ReflectionPermissionFlag.MemberAccess).Demand();
				new ReflectionPermission(ReflectionPermissionFlag.RestrictedMemberAccess).Demand();
				new SecurityPermission(SecurityPermissionFlag.SkipVerification).Demand();
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
				new SecurityPermission(PermissionState.Unrestricted).Demand();
				GClass259.nullable = new bool?(true);
			}
			catch (Exception)
			{
				GClass259.nullable = new bool?(false);
			}
		}
		return GClass259.nullable.GetValueOrDefault();
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x00064810 File Offset: 0x00062A10
	public static bool IsFullyTrusted()
	{
		if (GClass259.fullyTrusted == null)
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			GClass259.fullyTrusted = new bool?(currentDomain.IsHomogenous && currentDomain.IsFullyTrusted);
		}
		return GClass259.fullyTrusted.GetValueOrDefault();
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x0001051E File Offset: 0x0000E71E
	public static GClass155 GetReflectionDelegateFactory()
	{
		if (GClass259.UsesDynamicCodeGeneration())
		{
			return GClass158.GetRecoveredType17897850_9972();
		}
		return GClass157.GetRecoveredType07673403_4375();
	}

	// Token: 0x04000789 RID: 1929
	private static bool? nullable;

	// Token: 0x0400078A RID: 1930
	private static bool? fullyTrusted;

	// Token: 0x0400078B RID: 1931
	[GAttribute17(new byte[]
	{
		1,
		1,
		1,
		2,
		1,
		1
	})]
	private static readonly GClass151<Type, Func<object[], object>> activatorCache = new GClass151<Type, Func<object[], object>>(delegate(Type type_0)
	{
		GClass259.GClass261 gclass = new GClass259.GClass261();
		gclass.type = type_0;
		gclass.func = (GClass279.HasDefaultConstructor(gclass.type, false) ? GClass259.GetReflectionDelegateFactory().Method9977<object>(gclass.type) : null);
		return new Func<object[], object>(gclass.Method4319);
	});

	// Token: 0x0400078C RID: 1932
	[GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	private static readonly GClass151<Type, Type> metadataTypeCache = new GClass151<Type, Type>(new Func<Type, Type>(GClass259.GetAssociatedMetadataTypeFromAttribute));

	// Token: 0x0400078D RID: 1933
	[GAttribute17(2)]
	private static GClass171 metadataClassTypeAccessor;

	// Token: 0x020001EA RID: 490
	[Serializable]
	public sealed class GClass260
	{
		// Token: 0x06000FA3 RID: 4003 RVA: 0x00010564 File Offset: 0x0000E764
		[GAttribute18(0)]
		internal Type Method4318(object object_0)
		{
			if (object_0 == null)
			{
				throw new InvalidOperationException("Cannot pass a null parameter to the constructor.");
			}
			return object_0.GetType();
		}

		// Token: 0x0400078E RID: 1934
		[GAttribute17(0)]
		public static readonly GClass259.GClass260 instance = new GClass259.GClass260();

		// Token: 0x0400078F RID: 1935
		[GAttribute17(0)]
		public static Func<object, Type> func;
	}

	// Token: 0x020001EB RID: 491
	public sealed class GClass261
	{
		// Token: 0x06000FA6 RID: 4006 RVA: 0x00064854 File Offset: 0x00062A54
		internal object Method4319([GAttribute17(new byte[]
		{
			2,
			1
		})] object[] object_0)
		{
			object result;
			try
			{
				if (object_ != null)
				{
					Type[] types = object_.Select(delegate(object object_0)
					{
						if (object_0 == null)
						{
							throw new InvalidOperationException("Cannot pass a null parameter to the constructor.");
						}
						return object_0.GetType();
					}).ToArray<Type>();
					ConstructorInfo constructor = this.type.GetConstructor(types);
					if (!(constructor != null))
					{
						throw new GException0("No matching parameterized constructor found for '{0}'.".Method6825(CultureInfo.InvariantCulture, this.type));
					}
					result = GClass259.GetReflectionDelegateFactory().Method9974(constructor)(object_);
				}
				else
				{
					if (this.func == null)
					{
						throw new GException0("No parameterless constructor defined for '{0}'.".Method6825(CultureInfo.InvariantCulture, this.type));
					}
					result = this.func();
				}
			}
			catch (Exception exception_)
			{
				throw new GException0("Error creating '{0}'.".Method6825(CultureInfo.InvariantCulture, this.type), exception_);
			}
			return result;
		}

		// Token: 0x04000790 RID: 1936
		[GAttribute17(0)]
		public Type type;

		// Token: 0x04000791 RID: 1937
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public Func<object> func;
	}
}
