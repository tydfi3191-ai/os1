using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;

// Token: 0x02000200 RID: 512
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass279
{
	// Token: 0x0600102E RID: 4142 RVA: 0x00065B10 File Offset: 0x00063D10
	public static bool IsVirtualProperty(this PropertyInfo propertyInfo_0)
	{
		GClass228.Method12216(propertyInfo_0, "propertyInfo");
		MethodInfo methodInfo = propertyInfo_0.GetGetMethod(true);
		if (methodInfo != null && methodInfo.IsVirtual)
		{
			return true;
		}
		methodInfo = propertyInfo_0.GetSetMethod(true);
		return methodInfo != null && methodInfo.IsVirtual;
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00065B60 File Offset: 0x00063D60
	[return: GAttribute17(2)]
	public static MethodInfo GetPropertyBaseDefinition(this PropertyInfo propertyInfo_0)
	{
		GClass228.Method12216(propertyInfo_0, "propertyInfo");
		MethodInfo getMethod = propertyInfo_0.GetGetMethod(true);
		if (getMethod != null)
		{
			return getMethod.GetBaseDefinition();
		}
		MethodInfo setMethod = propertyInfo_0.GetSetMethod(true);
		if (setMethod == null)
		{
			return null;
		}
		return setMethod.GetBaseDefinition();
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x00065BA4 File Offset: 0x00063DA4
	public static bool HasPublicAccessor(PropertyInfo propertyInfo_0)
	{
		MethodInfo getMethod = propertyInfo_0.GetGetMethod();
		if (getMethod != null && getMethod.IsPublic)
		{
			return true;
		}
		MethodInfo setMethod = propertyInfo_0.GetSetMethod();
		return setMethod != null && setMethod.IsPublic;
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x00010B4C File Offset: 0x0000ED4C
	[GAttribute18(2)]
	public static Type GetObjectType(object object_0)
	{
		if (object_0 == null)
		{
			return null;
		}
		return object_0.GetType();
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x00065BE8 File Offset: 0x00063DE8
	public static string GetTypeName(Type type_0, GEnum47 genum47_0, [GAttribute17(2)] GInterface19 ginterface19_0)
	{
		string fullyQualifiedTypeName = GClass279.GetFullyQualifiedTypeName(type_0, ginterface19_0);
		string result;
		if (genum47_0 != (GEnum47)0)
		{
			if (genum47_0 != (GEnum47)1)
			{
				throw new ArgumentOutOfRangeException();
			}
			result = fullyQualifiedTypeName;
		}
		else
		{
			result = GClass279.RemoveAssemblyDetails(fullyQualifiedTypeName);
		}
		return result;
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x00065C18 File Offset: 0x00063E18
	private static string GetFullyQualifiedTypeName(Type type_0, [GAttribute17(2)] GInterface19 ginterface19_0)
	{
		if (ginterface19_0 != null)
		{
			string text;
			string str;
			ginterface19_0.BindToName(type_0, out text, out str);
			return str + ((text == null) ? string.Empty : (", " + text));
		}
		return type_0.AssemblyQualifiedName;
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x00065C58 File Offset: 0x00063E58
	private static string RemoveAssemblyDetails(string string_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (char c in string_0)
		{
			if (c != ',')
			{
				if (c != '[')
				{
					if (c != ']')
					{
						flag3 = false;
						if (!flag2)
						{
							stringBuilder.Append(c);
						}
					}
					else
					{
						flag = false;
						flag2 = false;
						flag3 = false;
						stringBuilder.Append(c);
					}
				}
				else
				{
					flag = false;
					flag2 = false;
					flag3 = true;
					stringBuilder.Append(c);
				}
			}
			else if (flag3)
			{
				stringBuilder.Append(c);
			}
			else if (!flag)
			{
				flag = true;
				stringBuilder.Append(c);
			}
			else
			{
				flag2 = true;
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x00010B59 File Offset: 0x0000ED59
	public static bool HasDefaultConstructor(Type type_0, bool bool_0)
	{
		GClass228.Method12216(type_0, "t");
		return type_0.Method6714() || GClass279.Method3888(type_0, bool_0) != null;
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x00010B7D File Offset: 0x0000ED7D
	[return: GAttribute17(2)]
	public static ConstructorInfo Method3888(Type type_0)
	{
		return GClass279.Method3888(type_0, false);
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x00065D00 File Offset: 0x00063F00
	[return: GAttribute17(2)]
	public static ConstructorInfo Method3888(Type type_0, bool bool_0)
	{
		BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
		if (bool_0)
		{
			bindingFlags |= BindingFlags.NonPublic;
		}
		return type_0.GetConstructors(bindingFlags).SingleOrDefault(new Func<ConstructorInfo, bool>(GClass279.GClass280.instance.IsParameterless));
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x00010B86 File Offset: 0x0000ED86
	public static bool IsNullable(Type type_0)
	{
		GClass228.Method12216(type_0, "t");
		return !type_0.Method6714() || GClass279.IsNullableType(type_0);
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x00010BA3 File Offset: 0x0000EDA3
	public static bool IsNullableType(Type type_0)
	{
		GClass228.Method12216(type_0, "t");
		return type_0.Method6705() && type_0.GetGenericTypeDefinition() == typeof(Nullable<>);
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x00010BCF File Offset: 0x0000EDCF
	public static Type GetNonNullableType(Type type_0)
	{
		if (!GClass279.IsNullableType(type_0))
		{
			return type_0;
		}
		return Nullable.GetUnderlyingType(type_0);
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x00010BE1 File Offset: 0x0000EDE1
	public static Type GetNonByRefType(Type type_0)
	{
		if (type_0.IsByRef && type_0.HasElementType)
		{
			return type_0.GetElementType();
		}
		return type_0;
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00010BFB File Offset: 0x0000EDFB
	public static bool IsGenericTypeOf(Type type_0, Type type_1)
	{
		return type_0.Method6705() && type_0.GetGenericTypeDefinition() == type_1;
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x00065D34 File Offset: 0x00063F34
	public static bool Method3895(Type type_0, Type type_1)
	{
		Type type;
		return GClass279.Method3895(type_0, type_1, out type);
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x00065D4C File Offset: 0x00063F4C
	public static bool Method3895(Type type_0, Type type_1, [GAttribute16(true)] [GAttribute17(2)] out Type type_2)
	{
		GClass228.Method12216(type_0, "type");
		GClass228.Method12216(type_1, "genericInterfaceDefinition");
		if (type_1.Method6704() && type_1.Method6706())
		{
			if (type_0.Method6704() && type_0.Method6705())
			{
				Type genericTypeDefinition = type_0.GetGenericTypeDefinition();
				if (type_1 == genericTypeDefinition)
				{
					type_2 = type_0;
					return true;
				}
			}
			foreach (Type type in type_0.GetInterfaces())
			{
				if (type.Method6705())
				{
					Type genericTypeDefinition2 = type.GetGenericTypeDefinition();
					if (type_1 == genericTypeDefinition2)
					{
						type_2 = type;
						return true;
					}
				}
			}
			type_2 = null;
			return false;
		}
		throw new ArgumentNullException("'{0}' is not a generic interface definition.".Method6825(CultureInfo.InvariantCulture, type_1));
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x00065DF8 File Offset: 0x00063FF8
	public static bool Method3897(Type type_0, Type type_1)
	{
		Type type;
		return GClass279.Method3897(type_0, type_1, out type);
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x00065E10 File Offset: 0x00064010
	public static bool Method3897(Type type_0, Type type_1, [GAttribute17(2)] out Type type_2)
	{
		GClass228.Method12216(type_0, "type");
		GClass228.Method12216(type_1, "genericClassDefinition");
		if (!type_1.Method6710() || !type_1.Method6706())
		{
			throw new ArgumentNullException("'{0}' is not a generic class definition.".Method6825(CultureInfo.InvariantCulture, type_1));
		}
		return GClass279.InheritsGenericDefinitionInternal(type_0, type_1, out type_2);
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x00065E64 File Offset: 0x00064064
	private static bool InheritsGenericDefinitionInternal(Type type_0, Type type_1, [GAttribute17(2)] out Type type_2)
	{
		Type type = type_0;
		while (!type.Method6705() || !(type_1 == type.GetGenericTypeDefinition()))
		{
			type = type.Method6707();
			if (!(type != null))
			{
				type_2 = null;
				return false;
			}
		}
		type_2 = type;
		return true;
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x00065EAC File Offset: 0x000640AC
	[return: GAttribute17(2)]
	public static Type GetCollectionItemType(Type type_0)
	{
		GClass228.Method12216(type_0, "type");
		if (type_0.IsArray)
		{
			return type_0.GetElementType();
		}
		Type type;
		if (GClass279.Method3895(type_0, typeof(IEnumerable<>), out type))
		{
			if (type.Method6706())
			{
				throw new Exception("Type {0} is not a collection.".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			return type.GetGenericArguments()[0];
		}
		else
		{
			if (!typeof(IEnumerable).IsAssignableFrom(type_0))
			{
				throw new Exception("Type {0} is not a collection.".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			return null;
		}
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x00065F38 File Offset: 0x00064138
	[GAttribute18(2)]
	public static void GetDictionaryKeyValueTypes([GAttribute17(1)] Type type_0, out Type type_1, out Type type_2)
	{
		GClass228.Method12216(type_0, "dictionaryType");
		Type type;
		if (GClass279.Method3895(type_0, typeof(IDictionary<, >), out type))
		{
			if (type.Method6706())
			{
				throw new Exception("Type {0} is not a dictionary.".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			Type[] genericArguments = type.GetGenericArguments();
			type_1 = genericArguments[0];
			type_2 = genericArguments[1];
			return;
		}
		else
		{
			if (!typeof(IDictionary).IsAssignableFrom(type_0))
			{
				throw new Exception("Type {0} is not a dictionary.".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			type_1 = null;
			type_2 = null;
			return;
		}
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x00065FC4 File Offset: 0x000641C4
	public static Type GetMemberUnderlyingType(MemberInfo memberInfo_0)
	{
		GClass228.Method12216(memberInfo_0, "member");
		MemberTypes memberTypes = memberInfo_0.Method6702();
		if (memberTypes <= MemberTypes.Field)
		{
			if (memberTypes == MemberTypes.Event)
			{
				return ((EventInfo)memberInfo_0).EventHandlerType;
			}
			if (memberTypes == MemberTypes.Field)
			{
				return ((FieldInfo)memberInfo_0).FieldType;
			}
		}
		else
		{
			if (memberTypes == MemberTypes.Method)
			{
				return ((MethodInfo)memberInfo_0).ReturnType;
			}
			if (memberTypes == MemberTypes.Property)
			{
				return ((PropertyInfo)memberInfo_0).PropertyType;
			}
		}
		throw new ArgumentException("MemberInfo must be of type FieldInfo, PropertyInfo, EventInfo or MethodInfo", "#=zg1aVhiQ=");
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00066044 File Offset: 0x00064244
	public static bool IsByRefLikeType(Type type_0)
	{
		if (!type_0.Method6714())
		{
			return false;
		}
		Attribute[] array = GClass279.Method3913(type_0, null, false);
		for (int i = 0; i < array.Length; i++)
		{
			if (string.Equals(array[i].GetType().FullName, "System.Runtime.CompilerServices.IsByRefLikeAttribute", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00010C13 File Offset: 0x0000EE13
	public static bool IsIndexedProperty(PropertyInfo propertyInfo_0)
	{
		GClass228.Method12216(propertyInfo_0, "property");
		return propertyInfo_0.GetIndexParameters().Length != 0;
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x00066090 File Offset: 0x00064290
	[return: GAttribute17(2)]
	public static object GetMemberValue(MemberInfo memberInfo_0, object object_0)
	{
		GClass228.Method12216(memberInfo_0, "member");
		GClass228.Method12216(object_0, "target");
		MemberTypes memberTypes = memberInfo_0.Method6702();
		if (memberTypes == MemberTypes.Field)
		{
			return ((FieldInfo)memberInfo_0).GetValue(object_0);
		}
		if (memberTypes != MemberTypes.Property)
		{
			throw new ArgumentException("MemberInfo '{0}' is not of type FieldInfo or PropertyInfo".Method6825(CultureInfo.InvariantCulture, memberInfo_0.Name), "#=zg1aVhiQ=");
		}
		object value;
		try
		{
			value = ((PropertyInfo)memberInfo_0).GetValue(object_0, null);
		}
		catch (TargetParameterCountException innerException)
		{
			throw new ArgumentException("MemberInfo '{0}' has index parameters".Method6825(CultureInfo.InvariantCulture, memberInfo_0.Name), innerException);
		}
		return value;
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x00066130 File Offset: 0x00064330
	public static void SetMemberValue(MemberInfo memberInfo_0, object object_0, [GAttribute17(2)] object object_1)
	{
		GClass228.Method12216(memberInfo_0, "member");
		GClass228.Method12216(object_0, "target");
		MemberTypes memberTypes = memberInfo_0.Method6702();
		if (memberTypes == MemberTypes.Field)
		{
			((FieldInfo)memberInfo_0).SetValue(object_0, object_1);
			return;
		}
		if (memberTypes != MemberTypes.Property)
		{
			throw new ArgumentException("MemberInfo '{0}' must be of type FieldInfo or PropertyInfo".Method6825(CultureInfo.InvariantCulture, memberInfo_0.Name), "#=zg1aVhiQ=");
		}
		((PropertyInfo)memberInfo_0).SetValue(object_0, object_1, null);
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x000661A0 File Offset: 0x000643A0
	public static bool CanReadMemberValue(MemberInfo memberInfo_0, bool bool_0)
	{
		MemberTypes memberTypes = memberInfo_0.Method6702();
		if (memberTypes == MemberTypes.Field)
		{
			FieldInfo fieldInfo = (FieldInfo)memberInfo_0;
			return bool_0 || fieldInfo.IsPublic;
		}
		if (memberTypes != MemberTypes.Property)
		{
			return false;
		}
		PropertyInfo propertyInfo = (PropertyInfo)memberInfo_0;
		return propertyInfo.CanRead && (bool_0 || propertyInfo.GetGetMethod(bool_0) != null);
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x000661FC File Offset: 0x000643FC
	public static bool CanSetMemberValue(MemberInfo memberInfo_0, bool bool_0, bool bool_1)
	{
		MemberTypes memberTypes = memberInfo_0.Method6702();
		if (memberTypes == MemberTypes.Field)
		{
			FieldInfo fieldInfo = (FieldInfo)memberInfo_0;
			return !fieldInfo.IsLiteral && (!fieldInfo.IsInitOnly || bool_1) && (bool_0 || fieldInfo.IsPublic);
		}
		if (memberTypes != MemberTypes.Property)
		{
			return false;
		}
		PropertyInfo propertyInfo = (PropertyInfo)memberInfo_0;
		return propertyInfo.CanWrite && (bool_0 || propertyInfo.GetSetMethod(bool_0) != null);
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00066270 File Offset: 0x00064470
	public static List<MemberInfo> GetFieldsAndProperties(Type type_0, BindingFlags bindingFlags_0)
	{
		List<MemberInfo> list = new List<MemberInfo>();
		list.AddRange(GClass279.GetAllFields(type_0, bindingFlags_0));
		list.AddRange(GClass279.GetAllProperties(type_0, bindingFlags_0));
		List<MemberInfo> list2 = new List<MemberInfo>(list.Count);
		foreach (IGrouping<string, MemberInfo> grouping in list.GroupBy(new Func<MemberInfo, string>(GClass279.GClass280.instance.GetMemberName)))
		{
			if (grouping.Count<MemberInfo>() == 1)
			{
				list2.Add(grouping.First<MemberInfo>());
			}
			else
			{
				List<MemberInfo> list3 = new List<MemberInfo>();
				using (IEnumerator<MemberInfo> enumerator2 = grouping.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						GClass279.GClass283 gclass = new GClass279.GClass283();
						gclass.targetMember = enumerator2.Current;
						if (list3.Count == 0)
						{
							list3.Add(gclass.targetMember);
						}
						else if ((!GClass279.IsOverriddenGenericMember(gclass.targetMember, bindingFlags_0) || gclass.targetMember.Name == "Item") && !list3.Any(new Func<MemberInfo, bool>(gclass.MatchesDeclaringType)))
						{
							list3.Add(gclass.targetMember);
						}
					}
				}
				list2.AddRange(list3);
			}
		}
		return list2;
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x000663C4 File Offset: 0x000645C4
	private static bool IsOverriddenGenericMember(MemberInfo memberInfo_0, BindingFlags bindingFlags_0)
	{
		if (memberInfo_0.Method6702() != MemberTypes.Property)
		{
			return false;
		}
		PropertyInfo propertyInfo = (PropertyInfo)memberInfo_0;
		if (!propertyInfo.IsVirtualProperty())
		{
			return false;
		}
		Type declaringType = propertyInfo.DeclaringType;
		if (!declaringType.Method6705())
		{
			return false;
		}
		Type genericTypeDefinition = declaringType.GetGenericTypeDefinition();
		if (genericTypeDefinition == null)
		{
			return false;
		}
		MemberInfo[] member = genericTypeDefinition.GetMember(propertyInfo.Name, bindingFlags_0);
		return member.Length != 0 && GClass279.GetMemberUnderlyingType(member[0]).IsGenericParameter;
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x00010C2A File Offset: 0x0000EE2A
	[return: GAttribute17(2)]
	public static T Method3911<[GAttribute17(0)] T>(object object_0) where T : Attribute
	{
		return GClass279.Method3911<T>(object_0, true);
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00066438 File Offset: 0x00064638
	[return: GAttribute17(2)]
	public static T Method3911<[GAttribute17(0)] T>(object object_0, bool bool_0) where T : Attribute
	{
		T[] array = GClass279.Method3913<T>(object_0, bool_0);
		if (array == null)
		{
			return default(T);
		}
		return GClass14.ArrayFirstOrDefault<T>(array);
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x00066460 File Offset: 0x00064660
	public static T[] Method3913<[GAttribute17(0)] T>(object object_0, bool bool_0) where T : Attribute
	{
		Attribute[] array = GClass279.Method3913(object_0, typeof(T), bool_0);
		T[] array2 = array as T[];
		if (array2 != null)
		{
			return array2;
		}
		return array.Cast<T>().ToArray<T>();
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x00066498 File Offset: 0x00064698
	public static Attribute[] Method3913(object object_0, [GAttribute17(2)] Type type_0, bool bool_0)
	{
		GClass228.Method12216(object_0, "attributeProvider");
		Type type = object_0 as Type;
		if (type != null)
		{
			return ((type_0 != null) ? type.GetCustomAttributes(type_0, bool_0) : type.GetCustomAttributes(bool_0)).Cast<Attribute>().ToArray<Attribute>();
		}
		Assembly assembly = object_0 as Assembly;
		if (assembly == null)
		{
			MemberInfo memberInfo = object_0 as MemberInfo;
			if (memberInfo == null)
			{
				Module module = object_0 as Module;
				if (module == null)
				{
					ParameterInfo parameterInfo = object_0 as ParameterInfo;
					if (parameterInfo == null)
					{
						ICustomAttributeProvider customAttributeProvider = (ICustomAttributeProvider)object_0;
						return (Attribute[])((type_0 != null) ? customAttributeProvider.GetCustomAttributes(type_0, bool_0) : customAttributeProvider.GetCustomAttributes(bool_0));
					}
					if (!(type_0 != null))
					{
						return Attribute.GetCustomAttributes(parameterInfo, bool_0);
					}
					return Attribute.GetCustomAttributes(parameterInfo, type_0, bool_0);
				}
				else
				{
					if (!(type_0 != null))
					{
						return Attribute.GetCustomAttributes(module, bool_0);
					}
					return Attribute.GetCustomAttributes(module, type_0, bool_0);
				}
			}
			else
			{
				if (!(type_0 != null))
				{
					return Attribute.GetCustomAttributes(memberInfo, bool_0);
				}
				return Attribute.GetCustomAttributes(memberInfo, type_0, bool_0);
			}
		}
		else
		{
			if (!(type_0 != null))
			{
				return Attribute.GetCustomAttributes(assembly);
			}
			return Attribute.GetCustomAttributes(assembly, type_0);
		}
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x000665A0 File Offset: 0x000647A0
	[return: GAttribute17(new byte[]
	{
		0,
		2,
		1
	})]
	public static GStruct31<string, string> SplitFullyQualifiedTypeName(string string_0)
	{
		int? assemblyDelimiterIndex = GClass279.GetAssemblyDelimiterIndex(string_0);
		string gparam_;
		string gparam_2;
		if (assemblyDelimiterIndex != null)
		{
			gparam_ = string_0.Method6845(0, assemblyDelimiterIndex.GetValueOrDefault());
			gparam_2 = string_0.Method6845(assemblyDelimiterIndex.GetValueOrDefault() + 1, string_0.Length - assemblyDelimiterIndex.GetValueOrDefault() - 1);
		}
		else
		{
			gparam_ = string_0;
			gparam_2 = null;
		}
		return new GStruct31<string, string>(gparam_2, gparam_);
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x000665FC File Offset: 0x000647FC
	private static int? GetAssemblyDelimiterIndex(string string_0)
	{
		int num = 0;
		for (int i = 0; i < string_0.Length; i++)
		{
			char c = string_0[i];
			if (c != ',')
			{
				if (c != '[')
				{
					if (c == ']')
					{
						num--;
					}
				}
				else
				{
					num++;
				}
			}
			else if (num == 0)
			{
				return new int?(i);
			}
		}
		return null;
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x00066654 File Offset: 0x00064854
	[return: GAttribute17(2)]
	public static MemberInfo GetMemberInfoFromType(Type type_0, MemberInfo memberInfo_0)
	{
		if (memberInfo_0.Method6702() == MemberTypes.Property)
		{
			PropertyInfo propertyInfo = (PropertyInfo)memberInfo_0;
			Type[] types = (from parameterInfo_0 in propertyInfo.GetIndexParameters()
			select parameterInfo_0.ParameterType).ToArray<Type>();
			return type_0.GetProperty(propertyInfo.Name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, propertyInfo.PropertyType, types, null);
		}
		return type_0.GetMember(memberInfo_0.Name, memberInfo_0.Method6702(), BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).SingleOrDefault<MemberInfo>();
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00010C33 File Offset: 0x0000EE33
	public static IEnumerable<FieldInfo> GetAllFields(Type type_0, BindingFlags bindingFlags_0)
	{
		GClass228.Method12216(type_0, "targetType");
		List<MemberInfo> list = new List<MemberInfo>(type_0.GetFields(bindingFlags_0));
		GClass279.AddInheritedPrivateFields(list, type_0, bindingFlags_0);
		return list.Cast<FieldInfo>();
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x000666D4 File Offset: 0x000648D4
	private static void AddInheritedPrivateFields(IList<MemberInfo> ilist_0, Type type_0, BindingFlags bindingFlags_0)
	{
		Type type = type_0;
		if ((bindingFlags_0 & BindingFlags.NonPublic) != BindingFlags.Default)
		{
			BindingFlags bindingAttr = bindingFlags_0.RemoveFlag(BindingFlags.Public);
			while ((type = type.Method6707()) != null)
			{
				IEnumerable<FieldInfo> ienumerable_ = type.GetFields(bindingAttr).Where(new Func<FieldInfo, bool>(GClass279.GClass280.instance.IsPrivateField));
				ilist_0.Method3166(ienumerable_);
			}
		}
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x00066728 File Offset: 0x00064928
	public static IEnumerable<PropertyInfo> GetAllProperties(Type type_0, BindingFlags bindingFlags_0)
	{
		GClass228.Method12216(type_0, "targetType");
		List<PropertyInfo> list = new List<PropertyInfo>(type_0.GetProperties(bindingFlags_0));
		if (type_0.Method6704())
		{
			foreach (Type type in type_0.GetInterfaces())
			{
				list.AddRange(type.GetProperties(bindingFlags_0));
			}
		}
		GClass279.AddInheritedProperties(list, type_0, bindingFlags_0);
		for (int j = 0; j < list.Count; j++)
		{
			PropertyInfo propertyInfo = list[j];
			if (propertyInfo.DeclaringType != type_0)
			{
				PropertyInfo value = (PropertyInfo)GClass279.GetMemberInfoFromType(propertyInfo.DeclaringType, propertyInfo);
				list[j] = value;
			}
		}
		return list;
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x00010C59 File Offset: 0x0000EE59
	public static BindingFlags RemoveFlag(this BindingFlags bindingFlags_0, BindingFlags bindingFlags_1)
	{
		if ((bindingFlags_0 & bindingFlags_1) != bindingFlags_1)
		{
			return bindingFlags_0;
		}
		return bindingFlags_0 ^ bindingFlags_1;
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x000667D4 File Offset: 0x000649D4
	private static void AddInheritedProperties(IList<PropertyInfo> ilist_0, Type type_0, BindingFlags bindingFlags_0)
	{
		Type type = type_0;
		while ((type = type.Method6707()) != null)
		{
			PropertyInfo[] properties = type.GetProperties(bindingFlags_0);
			for (int i = 0; i < properties.Length; i++)
			{
				PropertyInfo targetProperty = properties[i];
				GClass279.GClass281 propertyNameMatcher = new GClass279.GClass281();
				propertyNameMatcher.targetProperty = targetProperty;
				if (propertyNameMatcher.targetProperty.IsVirtualProperty())
				{
					GClass279.GClass282 virtualPropertyMatcher = new GClass279.GClass282();
					virtualPropertyMatcher.nameMatcher = propertyNameMatcher;
					GClass279.GClass282 virtualPropertyMatcher2 = virtualPropertyMatcher;
					MethodInfo propertyBaseDefinition = virtualPropertyMatcher.nameMatcher.targetProperty.GetPropertyBaseDefinition();
					if (propertyBaseDefinition == null)
					{
						goto IL_146;
					}
					Type declaringType;
					if ((declaringType = propertyBaseDefinition.DeclaringType) == null)
					{
						goto IL_146;
					}
					IL_15D:
					virtualPropertyMatcher2.type = declaringType;
					if (ilist_0.Method3174(delegate(PropertyInfo propertyInfo_0)
					{
						if (propertyInfo_0.Name == virtualPropertyMatcher.nameMatcher.targetProperty.Name && propertyInfo_0.IsVirtualProperty())
						{
							MethodInfo propertyBaseDefinition2 = propertyInfo_0.GetPropertyBaseDefinition();
							Type declaringType2;
							if (propertyBaseDefinition2 != null)
							{
								if ((declaringType2 = propertyBaseDefinition2.DeclaringType) != null)
								{
									goto IL_46;
								}
							}
							declaringType2 = propertyInfo_0.DeclaringType;
							IL_46:
							return declaringType2.IsAssignableFrom(virtualPropertyMatcher.type);
						}
						return false;
					}) == -1)
					{
						ilist_0.Add(virtualPropertyMatcher.nameMatcher.targetProperty);
						goto IL_18F;
					}
					goto IL_18F;
					IL_146:
					declaringType = virtualPropertyMatcher.nameMatcher.targetProperty.DeclaringType;
					goto IL_15D;
				}
				if (!GClass279.HasPublicAccessor(propertyNameMatcher.targetProperty))
				{
					int num = ilist_0.Method3174(new Func<PropertyInfo, bool>(propertyNameMatcher.MatchesName));
					if (num == -1)
					{
						ilist_0.Add(propertyNameMatcher.targetProperty);
					}
					else if (!GClass279.HasPublicAccessor(ilist_0[num]))
					{
						ilist_0[num] = propertyNameMatcher.targetProperty;
					}
				}
				else if (ilist_0.Method3174((PropertyInfo propertyInfo_0) => propertyInfo_0.Name == propertyNameMatcher.targetProperty.Name && propertyInfo_0.DeclaringType == propertyNameMatcher.targetProperty.DeclaringType) == -1)
				{
					ilist_0.Add(propertyNameMatcher.targetProperty);
				}
				IL_18F:;
			}
		}
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x00066990 File Offset: 0x00064B90
	public static bool IsMethodOverridden(Type type_0, Type type_1, string string_0)
	{
		GClass279.GClass284 gclass = new GClass279.GClass284();
		gclass.text = string_0;
		gclass.type = type_1;
		return type_0.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Any(new Func<MethodInfo, bool>(gclass.IsOverrideOfType));
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x000669CC File Offset: 0x00064BCC
	[return: GAttribute17(2)]
	public static object GetDefaultValue(Type type_0)
	{
		if (!type_0.Method6714())
		{
			return null;
		}
		GEnum50 genum = GClass111.Method1490(type_0);
		switch (genum)
		{
		case GEnum50.Char:
		case GEnum50.SByte:
		case GEnum50.Int16:
		case GEnum50.UInt16:
		case GEnum50.Int32:
		case GEnum50.Byte:
		case GEnum50.UInt32:
			return 0;
		case GEnum50.CharNullable:
		case GEnum50.BooleanNullable:
		case GEnum50.SByteNullable:
		case GEnum50.Int16Nullable:
		case GEnum50.UInt16Nullable:
		case GEnum50.Int32Nullable:
		case GEnum50.ByteNullable:
		case GEnum50.UInt32Nullable:
		case GEnum50.Int64Nullable:
		case GEnum50.UInt64Nullable:
		case GEnum50.SingleNullable:
		case GEnum50.DoubleNullable:
		case GEnum50.DateTimeNullable:
		case GEnum50.DateTimeOffsetNullable:
		case GEnum50.DecimalNullable:
			break;
		case GEnum50.Boolean:
			return false;
		case GEnum50.Int64:
		case GEnum50.UInt64:
			return 0L;
		case GEnum50.Single:
			return 0f;
		case GEnum50.Double:
			return 0.0;
		case GEnum50.DateTime:
			return default(DateTime);
		case GEnum50.DateTimeOffset:
			return default(DateTimeOffset);
		case GEnum50.Decimal:
			return 0m;
		case GEnum50.Guid:
			return default(Guid);
		default:
			if (genum == GEnum50.BigInteger)
			{
				return default(BigInteger);
			}
			break;
		}
		if (GClass279.IsNullable(type_0))
		{
			return null;
		}
		return Activator.CreateInstance(type_0);
	}

	// Token: 0x040007DA RID: 2010
	public static readonly Type[] typeArray = Type.EmptyTypes;

	// Token: 0x02000201 RID: 513
	[Serializable]
	public sealed class GClass280
	{
		// Token: 0x0600105B RID: 4187 RVA: 0x00010C66 File Offset: 0x0000EE66
		[GAttribute18(0)]
		internal bool IsParameterless(ConstructorInfo constructorInfo_0)
		{
			return !GClass14.ArrayHasItems<ParameterInfo>(constructorInfo_0.GetParameters());
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x00010C76 File Offset: 0x0000EE76
		[GAttribute18(0)]
		internal string GetMemberName(MemberInfo memberInfo_0)
		{
			return memberInfo_0.Name;
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00010C7E File Offset: 0x0000EE7E
		[GAttribute18(0)]
		internal Type GetParameterType(ParameterInfo parameterInfo_0)
		{
			return parameterInfo_0.ParameterType;
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00010C86 File Offset: 0x0000EE86
		[GAttribute18(0)]
		internal bool IsPrivateField(FieldInfo fieldInfo_0)
		{
			return fieldInfo_0.IsPrivate;
		}

		// Token: 0x040007DB RID: 2011
		[GAttribute17(0)]
		public static readonly GClass279.GClass280 instance = new GClass279.GClass280();

		// Token: 0x040007DC RID: 2012
		[GAttribute17(0)]
		public static Func<ConstructorInfo, bool> constructorFilter;

		// Token: 0x040007DD RID: 2013
		[GAttribute17(0)]
		public static Func<MemberInfo, string> memberNameSelector;

		// Token: 0x040007DE RID: 2014
		[GAttribute17(0)]
		public static Func<ParameterInfo, Type> parameterTypeSelector;

		// Token: 0x040007DF RID: 2015
		[GAttribute17(0)]
		public static Func<FieldInfo, bool> privateFieldFilter;
	}

	// Token: 0x02000202 RID: 514
	public sealed class GClass281
	{
		// Token: 0x06001061 RID: 4193 RVA: 0x00010C9A File Offset: 0x0000EE9A
		[GAttribute18(0)]
		internal bool MatchesName(PropertyInfo propertyInfo_0)
		{
			return propertyInfo_0.Name == this.targetProperty.Name;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00010CB2 File Offset: 0x0000EEB2
		[GAttribute18(0)]
		internal bool MatchesNameAndDeclaringType(PropertyInfo propertyInfo_0)
		{
			return propertyInfo_0.Name == this.targetProperty.Name && propertyInfo_0.DeclaringType == this.targetProperty.DeclaringType;
		}

		// Token: 0x040007E0 RID: 2016
		[GAttribute17(0)]
		public PropertyInfo targetProperty;
	}

	// Token: 0x02000203 RID: 515
	public sealed class GClass282
	{
		// Token: 0x06001064 RID: 4196 RVA: 0x00066B04 File Offset: 0x00064D04
		[GAttribute18(0)]
		internal bool MatchesVirtualPropertyOnType(PropertyInfo propertyInfo_0)
		{
			if (propertyInfo_0.Name == this.nameMatcher.targetProperty.Name && propertyInfo_0.IsVirtualProperty())
			{
				MethodInfo propertyBaseDefinition = propertyInfo_0.GetPropertyBaseDefinition();
				Type declaringType;
				if (propertyBaseDefinition != null)
				{
					if ((declaringType = propertyBaseDefinition.DeclaringType) != null)
					{
						goto IL_41;
					}
				}
				declaringType = propertyInfo_0.DeclaringType;
				IL_41:
				return declaringType.IsAssignableFrom(this.type);
			}
			return false;
		}

		// Token: 0x040007E1 RID: 2017
		[GAttribute17(0)]
		public Type type;

		// Token: 0x040007E2 RID: 2018
		[GAttribute17(0)]
		public GClass279.GClass281 nameMatcher;
	}

	// Token: 0x02000204 RID: 516
	public sealed class GClass283
	{
		// Token: 0x06001066 RID: 4198 RVA: 0x00010CE4 File Offset: 0x0000EEE4
		[GAttribute18(0)]
		internal bool MatchesDeclaringType(MemberInfo memberInfo_0)
		{
			return memberInfo_0.DeclaringType == this.targetMember.DeclaringType;
		}

		// Token: 0x040007E3 RID: 2019
		[GAttribute17(0)]
		public MemberInfo targetMember;
	}

	// Token: 0x02000205 RID: 517
	public sealed class GClass284
	{
		// Token: 0x06001068 RID: 4200 RVA: 0x00010CFC File Offset: 0x0000EEFC
		[GAttribute18(0)]
		internal bool IsOverrideOfType(MethodInfo methodInfo_0)
		{
			return methodInfo_0.Name == this.text && methodInfo_0.DeclaringType != this.type && methodInfo_0.GetBaseDefinition().DeclaringType == this.type;
		}

		// Token: 0x040007E4 RID: 2020
		[GAttribute17(0)]
		public string text;

		// Token: 0x040007E5 RID: 2021
		[GAttribute17(0)]
		public Type type;
	}
}
