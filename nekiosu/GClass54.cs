using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x02000099 RID: 153
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public class GClass54 : GInterface20
{
	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000349 RID: 841 RVA: 0x00007994 File Offset: 0x00005B94
	// (set) Token: 0x0600034A RID: 842 RVA: 0x0000799C File Offset: 0x00005B9C
	[GAttribute17(2)]
	public GClass254 NamingStrategy
	{
		[GAttribute18(2)]
		get
		{
			return this.namingStrategyValue;
		}
		[GAttribute18(2)]
		set
		{
			this.namingStrategyValue = value;
		}
	}

	// Token: 0x0600034B RID: 843 RVA: 0x000079A5 File Offset: 0x00005BA5
	public GClass54()
	{
		this.SetIgnoreSerializableAttribute(true);
		this.SetBindingFlags(BindingFlags.Instance | BindingFlags.Public);
		this.contractCache = new GClass151<Type, GClass262>(new Func<Type, GClass262>(this.CreateContract));
	}

	// Token: 0x0600034C RID: 844 RVA: 0x000079DF File Offset: 0x00005BDF
	internal static GInterface20 GetInstance()
	{
		return GClass54.instance;
	}

	// Token: 0x0600034D RID: 845 RVA: 0x000079E6 File Offset: 0x00005BE6
	public bool UsesDynamicCodeGeneration()
	{
		return GClass259.UsesDynamicCodeGeneration();
	}

	// Token: 0x0600034E RID: 846 RVA: 0x000079ED File Offset: 0x00005BED
	public BindingFlags GetBindingFlags()
	{
		return this.bindingFlags2;
	}

	// Token: 0x0600034F RID: 847 RVA: 0x000079F5 File Offset: 0x00005BF5
	public void SetBindingFlags(BindingFlags bindingFlags_0)
	{
		this.bindingFlags2 = bindingFlags_0;
	}

	// Token: 0x06000350 RID: 848 RVA: 0x000079FE File Offset: 0x00005BFE
	public bool GetSerializeCompilerGeneratedMembers()
	{
		return this.serializeCompilerGeneratedMembers;
	}

	// Token: 0x06000351 RID: 849 RVA: 0x00007A06 File Offset: 0x00005C06
	public void SetSerializeCompilerGeneratedMembers(bool bool_0)
	{
		this.serializeCompilerGeneratedMembers = bool_0;
	}

	// Token: 0x06000352 RID: 850 RVA: 0x00007A0F File Offset: 0x00005C0F
	public bool GetIgnoreSerializableInterface()
	{
		return this.ignoreSerializableInterface;
	}

	// Token: 0x06000353 RID: 851 RVA: 0x00007A17 File Offset: 0x00005C17
	public void SetIgnoreSerializableInterface(bool bool_0)
	{
		this.ignoreSerializableInterface = bool_0;
	}

	// Token: 0x06000354 RID: 852 RVA: 0x00007A20 File Offset: 0x00005C20
	public bool GetIgnoreSerializableAttribute()
	{
		return this.ignoreSerializableAttribute;
	}

	// Token: 0x06000355 RID: 853 RVA: 0x00007A28 File Offset: 0x00005C28
	public void SetIgnoreSerializableAttribute(bool bool_0)
	{
		this.ignoreSerializableAttribute = bool_0;
	}

	// Token: 0x06000356 RID: 854 RVA: 0x00007A31 File Offset: 0x00005C31
	public bool GetIgnoreIsSpecifiedMembers()
	{
		return this.ignoreIsSpecifiedMembers;
	}

	// Token: 0x06000357 RID: 855 RVA: 0x00007A39 File Offset: 0x00005C39
	public void SetIgnoreIsSpecifiedMembers(bool bool_0)
	{
		this.ignoreIsSpecifiedMembers = bool_0;
	}

	// Token: 0x06000358 RID: 856 RVA: 0x00007A42 File Offset: 0x00005C42
	public bool GetIgnoreShouldSerializeMembers()
	{
		return this.ignoreShouldSerializeMembers;
	}

	// Token: 0x06000359 RID: 857 RVA: 0x00007A4A File Offset: 0x00005C4A
	public void SetIgnoreShouldSerializeMembers(bool bool_0)
	{
		this.ignoreShouldSerializeMembers = bool_0;
	}

	// Token: 0x0600035A RID: 858 RVA: 0x00007A53 File Offset: 0x00005C53
	public virtual GClass262 ResolveContract(Type type_0)
	{
		GClass228.Method12216(type_0, "type");
		return this.contractCache.Method4701(type_0);
	}

	// Token: 0x0600035B RID: 859 RVA: 0x000416A4 File Offset: 0x0003F8A4
	private static bool Method13121(MemberInfo memberInfo_0)
	{
		PropertyInfo propertyInfo = memberInfo_0 as PropertyInfo;
		if (propertyInfo != null)
		{
			return !GClass279.IsIndexedProperty(propertyInfo) && !GClass279.IsByRefLikeType(propertyInfo.PropertyType);
		}
		FieldInfo fieldInfo = memberInfo_0 as FieldInfo;
		return fieldInfo == null || !GClass279.IsByRefLikeType(fieldInfo.FieldType);
	}

	// Token: 0x0600035C RID: 860 RVA: 0x000416F0 File Offset: 0x0003F8F0
	protected virtual List<MemberInfo> GetSerializableMembers(Type type_0)
	{
		bool bool_ = this.GetIgnoreSerializableAttribute();
		GEnum46 objectMemberSerialization = GClass259.GetObjectMemberSerialization(type_0, bool_);
		IEnumerable<MemberInfo> enumerable = GClass279.GetFieldsAndProperties(type_0, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Where(new Func<MemberInfo, bool>(GClass54.GClass60.instance.IsNotIndexedProperty));
		List<MemberInfo> list = new List<MemberInfo>();
		if (objectMemberSerialization != (GEnum46)2)
		{
			DataContractAttribute dataContractAttribute = GClass259.GetDataContractAttribute(type_0);
			IEnumerable<MemberInfo> fieldsAndProperties = GClass279.GetFieldsAndProperties(type_0, this.GetBindingFlags());
			Func<MemberInfo, bool> predicate;
			if ((predicate = GClass54.<>O.<0>__Method13121) == null)
			{
				predicate = (GClass54.<>O.<0>__Method13121 = new Func<MemberInfo, bool>(GClass54.Method13121));
			}
			List<MemberInfo> list2 = fieldsAndProperties.Where(predicate).ToList<MemberInfo>();
			foreach (MemberInfo memberInfo in enumerable)
			{
				if (this.GetSerializeCompilerGeneratedMembers() || !memberInfo.IsDefined(typeof(CompilerGeneratedAttribute), true))
				{
					if (list2.Contains(memberInfo))
					{
						list.Add(memberInfo);
					}
					else if (GClass259.Method4332<GAttribute6>(memberInfo) != null)
					{
						list.Add(memberInfo);
					}
					else if (GClass259.Method4332<GAttribute7>(memberInfo) != null)
					{
						list.Add(memberInfo);
					}
					else if (dataContractAttribute != null && GClass259.Method4332<DataMemberAttribute>(memberInfo) != null)
					{
						list.Add(memberInfo);
					}
					else if (objectMemberSerialization == (GEnum46)2 && memberInfo.Method6702() == MemberTypes.Field)
					{
						list.Add(memberInfo);
					}
				}
			}
			Type type;
			if (type_0.Method6716("System.Data.Objects.DataClasses.EntityObject", false, out type))
			{
				list = list.Where(new Func<MemberInfo, bool>(this.ShouldSerializeEntityMember)).ToList<MemberInfo>();
			}
			if (typeof(Exception).IsAssignableFrom(type_0))
			{
				list = list.Where(new Func<MemberInfo, bool>(GClass54.GClass60.instance.IsNotTargetSite)).ToList<MemberInfo>();
			}
		}
		else
		{
			foreach (MemberInfo memberInfo2 in enumerable)
			{
				FieldInfo fieldInfo = memberInfo2 as FieldInfo;
				if (fieldInfo != null && !fieldInfo.IsStatic)
				{
					list.Add(memberInfo2);
				}
			}
		}
		return list;
	}

	// Token: 0x0600035D RID: 861 RVA: 0x000418E8 File Offset: 0x0003FAE8
	private bool ShouldSerializeEntityMember(MemberInfo memberInfo_0)
	{
		PropertyInfo propertyInfo = memberInfo_0 as PropertyInfo;
		return propertyInfo == null || !propertyInfo.PropertyType.Method6705() || !(propertyInfo.PropertyType.GetGenericTypeDefinition().FullName == "System.Data.Objects.DataClasses.EntityReference`1");
	}

	// Token: 0x0600035E RID: 862 RVA: 0x0004192C File Offset: 0x0003FB2C
	protected virtual GClass268 CreateObjectContract(Type type_0)
	{
		GClass268 gclass = new GClass268(type_0);
		this.InitializeContract(gclass);
		bool bool_ = this.GetIgnoreSerializableAttribute();
		gclass.SetRecoveredType19326946_8948(GClass259.GetObjectMemberSerialization(gclass.nonNullableUnderlyingType, bool_));
		gclass.RecoveredType17666960.Method3166(this.CreateProperties(gclass.nonNullableUnderlyingType, gclass.GetRecoveredType19326946_8947()));
		Func<string, string> func = null;
		GAttribute1 attribute = GClass259.GetAttribute<GAttribute1>(gclass.nonNullableUnderlyingType);
		if (attribute != null)
		{
			gclass.SetNullable6948_8952(attribute.nullable2);
			gclass.SetNullable6949_8954(attribute.nullable3);
			gclass.SetNullable6947_8950(attribute.nullable);
			if (attribute.NamingStrategyType != null)
			{
				func = new Func<string, string>(new GClass54.GClass65
				{
					namingStrategy = GClass259.GetContainerNamingStrategy(attribute)
				}.ResolveName);
			}
		}
		if (func == null)
		{
			func = new Func<string, string>(this.ResolveExtensionDataName);
		}
		gclass.Func6964 = func;
		if (gclass.isInstantiable)
		{
			ConstructorInfo attributeConstructor = this.GetAttributeConstructor(gclass.nonNullableUnderlyingType);
			if (attributeConstructor != null)
			{
				gclass.RecoveredType10456962 = GClass259.GetReflectionDelegateFactory().Method9974(attributeConstructor);
				gclass.RecoveredType17666961.Method3166(this.CreateConstructorParameters(attributeConstructor, gclass.RecoveredType17666960));
			}
			else if (gclass.GetRecoveredType19326946_8947() == (GEnum46)2)
			{
				if (GClass259.IsFullyTrusted())
				{
					gclass.DefaultCreator = new Func<object>(gclass.Method8962);
				}
			}
			else if (gclass.DefaultCreator != null && !gclass.GetFlag0798_1378())
			{
				if (gclass.nonNullableUnderlyingType.Method6714())
				{
					ConstructorInfo parameterizedConstructor = this.GetParameterizedConstructor(gclass.nonNullableUnderlyingType, gclass.RecoveredType17666960);
					if (parameterizedConstructor != null)
					{
						gclass.RecoveredType10456962 = GClass259.GetReflectionDelegateFactory().Method9974(parameterizedConstructor);
						gclass.RecoveredType17666961.Method3166(this.CreateConstructorParameters(parameterizedConstructor, gclass.RecoveredType17666960));
					}
				}
			}
			else
			{
				ConstructorInfo implicitConstructor = this.GetImplicitConstructor(gclass.nonNullableUnderlyingType);
				if (implicitConstructor != null)
				{
					gclass.RecoveredType10456963 = GClass259.GetReflectionDelegateFactory().Method9974(implicitConstructor);
					gclass.RecoveredType17666961.Method3166(this.CreateConstructorParameters(implicitConstructor, gclass.RecoveredType17666960));
				}
			}
		}
		MemberInfo extensionDataMemberForType = this.GetExtensionDataMemberForType(gclass.nonNullableUnderlyingType);
		if (extensionDataMemberForType != null)
		{
			GClass54.SetExtensionDataDelegates(gclass, extensionDataMemberForType);
		}
		if (Array.IndexOf<string>(GClass54.textArray, type_0.FullName) != -1)
		{
			ICollection<GDelegate45> collection = gclass.Method1376();
			GDelegate45 item;
			if ((item = GClass54.<>O.<1>__ThrowUnableToSerialize) == null)
			{
				item = (GClass54.<>O.<1>__ThrowUnableToSerialize = new GDelegate45(GClass54.ThrowUnableToSerialize));
			}
			collection.Add(item);
		}
		return gclass;
	}

	// Token: 0x0600035F RID: 863 RVA: 0x00007A6C File Offset: 0x00005C6C
	private static void ThrowUnableToSerialize(object object_0, StreamingContext streamingContext_0)
	{
		throw new GException3("Unable to serialize instance of '{0}'.".Method6825(CultureInfo.InvariantCulture, object_0.GetType()));
	}

	// Token: 0x06000360 RID: 864 RVA: 0x00041B7C File Offset: 0x0003FD7C
	[return: GAttribute17(2)]
	private MemberInfo GetExtensionDataMemberForType(Type type_0)
	{
		return this.GetClassHierarchy(type_0).SelectMany(new Func<Type, IEnumerable<MemberInfo>>(GClass54.GClass60.instance.GetDeclaredPropertiesAndFields)).LastOrDefault(delegate(MemberInfo memberInfo_0)
		{
			MemberTypes memberTypes = memberInfo_0.Method6702();
			if (memberTypes != MemberTypes.Property && memberTypes != MemberTypes.Field)
			{
				return false;
			}
			if (!memberInfo_0.IsDefined(typeof(GAttribute20), false))
			{
				return false;
			}
			if (!GClass279.CanReadMemberValue(memberInfo_0, true))
			{
				throw new GException0("Invalid extension data attribute on '{0}'. Member '{1}' must have a getter.".Method6825(CultureInfo.InvariantCulture, GClass54.GetClrTypeFullName(memberInfo_0.DeclaringType), memberInfo_0.Name));
			}
			Type type;
			if (GClass279.Method3895(GClass279.GetMemberUnderlyingType(memberInfo_0), typeof(IDictionary<, >), out type))
			{
				Type type2 = type.GetGenericArguments()[0];
				Type type3 = type.GetGenericArguments()[1];
				if (type2.IsAssignableFrom(typeof(string)) && type3.IsAssignableFrom(typeof(GClass495)))
				{
					return true;
				}
			}
			throw new GException0("Invalid extension data attribute on '{0}'. Member '{1}' type must implement IDictionary<string, JToken>.".Method6825(CultureInfo.InvariantCulture, GClass54.GetClrTypeFullName(memberInfo_0.DeclaringType), memberInfo_0.Name));
		});
	}

	// Token: 0x06000361 RID: 865 RVA: 0x00041BCC File Offset: 0x0003FDCC
	private static void SetExtensionDataDelegates(GClass268 gclass268_0, MemberInfo memberInfo_0)
	{
		GClass54.GClass64 gclass = new GClass54.GClass64();
		gclass.memberInfo = memberInfo_0;
		GAttribute20 gattribute = GClass279.Method3911<GAttribute20>(gclass.memberInfo);
		if (gattribute == null)
		{
			return;
		}
		Type memberUnderlyingType = GClass279.GetMemberUnderlyingType(gclass.memberInfo);
		Type type;
		GClass279.Method3895(memberUnderlyingType, typeof(IDictionary<, >), out type);
		Type type2 = type.GetGenericArguments()[0];
		Type type3 = type.GetGenericArguments()[1];
		Type type_ = (!GClass279.IsGenericTypeOf(memberUnderlyingType, typeof(IDictionary<, >))) ? memberUnderlyingType : typeof(Dictionary<, >).MakeGenericType(new Type[]
		{
			type2,
			type3
		});
		gclass.func = GClass259.GetReflectionDelegateFactory().Method99792<object>(gclass.memberInfo);
		if (gattribute.ReadData)
		{
			GClass54.GClass61 gclass2 = new GClass54.GClass61();
			gclass2.extensionDataMember = gclass;
			gclass2.action = (GClass279.CanSetMemberValue(gclass2.extensionDataMember.memberInfo, true, false) ? GClass259.GetReflectionDelegateFactory().Method99832<object>(gclass2.extensionDataMember.memberInfo) : null);
			gclass2.func = GClass259.GetReflectionDelegateFactory().Method9977<object>(type_);
			PropertyInfo property = memberUnderlyingType.GetProperty("Item", BindingFlags.Instance | BindingFlags.Public, null, type3, new Type[]
			{
				type2
			}, null);
			MethodInfo methodInfo = (property != null) ? property.GetSetMethod() : null;
			if (methodInfo == null)
			{
				PropertyInfo property2 = type.GetProperty("Item", BindingFlags.Instance | BindingFlags.Public, null, type3, new Type[]
				{
					type2
				}, null);
				methodInfo = ((property2 != null) ? property2.GetSetMethod() : null);
			}
			gclass2.itemSetter = GClass259.GetReflectionDelegateFactory().Method9975<object>(methodInfo);
			GDelegate47 recoveredType12256951_ = new GDelegate47(gclass2.SetExtensionDataValue);
			gclass268_0.SetRecoveredType12256951_8956(recoveredType12256951_);
		}
		if (gattribute.WriteData)
		{
			GClass54.GClass62 gclass3 = new GClass54.GClass62();
			gclass3.extensionDataMember = gclass;
			ConstructorInfo methodBase_ = typeof(GClass54.GClass57<, >).MakeGenericType(new Type[]
			{
				type2,
				type3
			}).GetConstructors().First<ConstructorInfo>();
			gclass3.enumerableConstructor = GClass259.GetReflectionDelegateFactory().Method9974(methodBase_);
			GDelegate1 recoveredType11756952_ = new GDelegate1(gclass3.GetExtensionDataEnumerable);
			gclass268_0.SetRecoveredType11756952_8958(recoveredType11756952_);
		}
		gclass268_0.Method8960(type3);
	}

	// Token: 0x06000362 RID: 866 RVA: 0x00041DD4 File Offset: 0x0003FFD4
	[return: GAttribute17(2)]
	private ConstructorInfo GetAttributeConstructor(Type type_0)
	{
		IEnumerator<ConstructorInfo> enumerator = type_0.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(new Func<ConstructorInfo, bool>(GClass54.GClass60.instance.HasJsonConstructorAttribute)).GetEnumerator();
		if (enumerator.MoveNext())
		{
			ConstructorInfo result = enumerator.Current;
			if (enumerator.MoveNext())
			{
				throw new GException0("Multiple constructors with the JsonConstructorAttribute.");
			}
			return result;
		}
		else
		{
			if (type_0 == typeof(Version))
			{
				return type_0.GetConstructor(new Type[]
				{
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(int)
				});
			}
			return null;
		}
	}

	// Token: 0x06000363 RID: 867 RVA: 0x00041E7C File Offset: 0x0004007C
	[return: GAttribute17(2)]
	private ConstructorInfo GetParameterizedConstructor(Type type_0, GClass199 gclass199_0)
	{
		IEnumerator<ConstructorInfo> enumerator = ((IEnumerable<ConstructorInfo>)type_0.GetConstructors()).GetEnumerator();
		if (enumerator.MoveNext())
		{
			ConstructorInfo constructorInfo = enumerator.Current;
			if (!enumerator.MoveNext())
			{
				ParameterInfo[] parameters = constructorInfo.GetParameters();
				if (parameters.Length != 0)
				{
					foreach (ParameterInfo parameterInfo in parameters)
					{
						GClass200 matchingProperty = this.GetMatchingProperty(gclass199_0, parameterInfo.Name, parameterInfo.ParameterType);
						if (matchingProperty == null || matchingProperty.GetFlag7772_9901())
						{
							return null;
						}
					}
					return constructorInfo;
				}
			}
		}
		return null;
	}

	// Token: 0x06000364 RID: 868 RVA: 0x00041EFC File Offset: 0x000400FC
	[return: GAttribute17(2)]
	private ConstructorInfo GetImplicitConstructor(Type type_0)
	{
		ConstructorInfo[] constructors = type_0.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
		if (constructors.Length == 1)
		{
			return constructors[0];
		}
		return null;
	}

	// Token: 0x06000365 RID: 869 RVA: 0x00041F20 File Offset: 0x00040120
	protected virtual IList<GClass200> CreateConstructorParameters(ConstructorInfo constructorInfo_0, GClass199 gclass199_0)
	{
		ParameterInfo[] parameters = constructorInfo_0.GetParameters();
		GClass199 gclass = new GClass199(constructorInfo_0.DeclaringType);
		foreach (ParameterInfo parameterInfo in parameters)
		{
			if (parameterInfo.Name != null)
			{
				GClass200 matchingProperty = this.GetMatchingProperty(gclass199_0, parameterInfo.Name, parameterInfo.ParameterType);
				if (matchingProperty != null || parameterInfo.Name != null)
				{
					GClass200 gclass2 = this.CreatePropertyFromConstructorParameter(matchingProperty, parameterInfo);
					if (gclass2 != null)
					{
						gclass.Method9818(gclass2);
					}
				}
			}
		}
		return gclass;
	}

	// Token: 0x06000366 RID: 870 RVA: 0x00041F94 File Offset: 0x00040194
	[return: GAttribute17(2)]
	private GClass200 GetMatchingProperty(GClass199 gclass199_0, string string_0, Type type_0)
	{
		if (string_0 == null)
		{
			return null;
		}
		GClass200 gclass = gclass199_0.Method9819(string_0);
		if (gclass != null && !(gclass.GetType7762_9891() != type_0))
		{
			return gclass;
		}
		return null;
	}

	// Token: 0x06000367 RID: 871 RVA: 0x00041FC4 File Offset: 0x000401C4
	protected virtual GClass200 CreatePropertyFromConstructorParameter([GAttribute17(2)] GClass200 gclass200_0, ParameterInfo parameterInfo_0)
	{
		GClass200 gclass = new GClass200();
		gclass.Method9892(parameterInfo_0.ParameterType);
		gclass.SetRecoveredType13917768_9890(new GClass198(parameterInfo_0));
		bool flag;
		this.SetPropertySettingsFromAttributes(gclass, parameterInfo_0, parameterInfo_0.Name, parameterInfo_0.Member.DeclaringType, (GEnum46)0, out flag);
		gclass.SetFlag7771_9900(false);
		gclass.SetFlag7772_9902(true);
		if (gclass200_0 != null)
		{
			gclass.Method9880((gclass.GetText7760_9879() != parameterInfo_0.Name) ? gclass.GetText7760_9879() : gclass200_0.GetText7760_9879());
			gclass.SetJsonConverter7769_9894(gclass.GetJsonConverter7769_9893() ?? gclass200_0.GetJsonConverter7769_9893());
			if (!gclass.flag2 && gclass200_0.flag2)
			{
				gclass.Method9906(gclass200_0.Method9905());
			}
			GClass200 gclass2 = gclass;
			GEnum27? nullable = gclass.nullable2;
			gclass2.nullable2 = ((nullable != null) ? nullable : gclass200_0.nullable2);
			GClass200 gclass3 = gclass;
			bool? nullable7774_ = gclass.GetNullable7774_9911();
			gclass3.SetNullable7774_9912((nullable7774_ != null) ? nullable7774_ : gclass200_0.GetNullable7774_9911());
			GClass200 gclass4 = gclass;
			GEnum24? nullable7775_ = gclass.GetNullable7775_9913();
			gclass4.SetNullable7775_9914((nullable7775_ != null) ? nullable7775_ : gclass200_0.GetNullable7775_9913());
			GClass200 gclass5 = gclass;
			GEnum17? nullable7776_ = gclass.GetNullable7776_9915();
			gclass5.SetNullable7776_9916((nullable7776_ != null) ? nullable7776_ : gclass200_0.GetNullable7776_9915());
			GClass200 gclass6 = gclass;
			GEnum26? nullable7777_ = gclass.GetNullable7777_9917();
			gclass6.SetNullable7777_9918((nullable7777_ != null) ? nullable7777_ : gclass200_0.GetNullable7777_9917());
			GClass200 gclass7 = gclass;
			GEnum25? nullable7778_ = gclass.GetNullable7778_9919();
			gclass7.SetNullable7778_9920((nullable7778_ != null) ? nullable7778_ : gclass200_0.GetNullable7778_9919());
			GClass200 gclass8 = gclass;
			GEnum30? nullable7779_ = gclass.GetNullable7779_9921();
			gclass8.SetNullable7779_9922((nullable7779_ != null) ? nullable7779_ : gclass200_0.GetNullable7779_9921());
		}
		return gclass;
	}

	// Token: 0x06000368 RID: 872 RVA: 0x00007A88 File Offset: 0x00005C88
	[return: GAttribute17(2)]
	protected virtual GClass470 ResolveContractConverter(Type type_0)
	{
		return GClass259.GetJsonConverter(type_0);
	}

	// Token: 0x06000369 RID: 873 RVA: 0x00007A90 File Offset: 0x00005C90
	private Func<object> GetDefaultCreator(Type type_0)
	{
		return GClass259.GetReflectionDelegateFactory().Method9977<object>(type_0);
	}

	// Token: 0x0600036A RID: 874 RVA: 0x0004215C File Offset: 0x0004035C
	private void InitializeContract(GClass262 gclass262_0)
	{
		GAttribute0 attribute = GClass259.GetAttribute<GAttribute0>(gclass262_0.nonNullableUnderlyingType);
		if (attribute != null)
		{
			gclass262_0.SetIsReference(attribute.isReference);
		}
		else
		{
			DataContractAttribute dataContractAttribute = GClass259.GetDataContractAttribute(gclass262_0.nonNullableUnderlyingType);
			if (dataContractAttribute != null && dataContractAttribute.IsReference)
			{
				gclass262_0.SetIsReference(new bool?(true));
			}
		}
		gclass262_0.Converter = this.ResolveContractConverter(gclass262_0.nonNullableUnderlyingType);
		gclass262_0.InternalConverter = GClass102.Method3855(GClass54.jsonConverterArray, gclass262_0.nonNullableUnderlyingType);
		if (gclass262_0.isInstantiable && (GClass279.HasDefaultConstructor(gclass262_0.GetCreatedType(), true) || gclass262_0.GetCreatedType().Method6714()))
		{
			gclass262_0.DefaultCreator = this.GetDefaultCreator(gclass262_0.GetCreatedType());
			gclass262_0.SetFlag0798_1379(!gclass262_0.GetCreatedType().Method6714() && GClass279.Method3888(gclass262_0.GetCreatedType()) == null);
		}
		this.ResolveCallbackMethods(gclass262_0, gclass262_0.nonNullableUnderlyingType);
	}

	// Token: 0x0600036B RID: 875 RVA: 0x0004223C File Offset: 0x0004043C
	private void ResolveCallbackMethods(GClass262 gclass262_0, Type type_0)
	{
		List<GDelegate45> list;
		List<GDelegate45> list2;
		List<GDelegate45> list3;
		List<GDelegate45> list4;
		List<GDelegate50> list5;
		this.GetCallbackMethodsForType(type_0, out list, out list2, out list3, out list4, out list5);
		if (list != null)
		{
			gclass262_0.Method1376().Method3166(list);
		}
		if (list2 != null)
		{
			gclass262_0.Method1375().Method3166(list2);
		}
		if (list3 != null)
		{
			gclass262_0.Method1374().Method3166(list3);
		}
		if (list4 != null)
		{
			gclass262_0.Method1373().Method3166(list4);
		}
		if (list5 != null)
		{
			gclass262_0.GetOnErrorCallbacks().Method3166(list5);
		}
	}

	// Token: 0x0600036C RID: 876 RVA: 0x000422A8 File Offset: 0x000404A8
	private void GetCallbackMethodsForType(Type type_0, [GAttribute17(new byte[]
	{
		2,
		1
	})] out List<GDelegate45> list_0, [GAttribute17(new byte[]
	{
		2,
		1
	})] out List<GDelegate45> list_1, [GAttribute17(new byte[]
	{
		2,
		1
	})] out List<GDelegate45> list_2, [GAttribute17(new byte[]
	{
		2,
		1
	})] out List<GDelegate45> list_3, [GAttribute17(new byte[]
	{
		2,
		1
	})] out List<GDelegate50> list_4)
	{
		list_0 = null;
		list_1 = null;
		list_2 = null;
		list_3 = null;
		list_4 = null;
		foreach (Type type in this.GetClassHierarchy(type_0))
		{
			MethodInfo methodInfo_ = null;
			MethodInfo methodInfo_2 = null;
			MethodInfo methodInfo_3 = null;
			MethodInfo methodInfo_4 = null;
			MethodInfo methodInfo_5 = null;
			bool flag = GClass54.IsSerializingCallbackIgnored(type);
			bool flag2 = GClass54.IsDeserializedCallbackIgnored(type);
			foreach (MethodInfo methodInfo in type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (!methodInfo.ContainsGenericParameters)
				{
					Type type2 = null;
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (!flag && GClass54.IsValidCallback(methodInfo, parameters, typeof(OnSerializingAttribute), methodInfo_, ref type2))
					{
						list_0 = (list_0 ?? new List<GDelegate45>());
						list_0.Add(GClass262.CreateSerializationCallback(methodInfo));
						methodInfo_ = methodInfo;
					}
					if (GClass54.IsValidCallback(methodInfo, parameters, typeof(OnSerializedAttribute), methodInfo_2, ref type2))
					{
						list_1 = (list_1 ?? new List<GDelegate45>());
						list_1.Add(GClass262.CreateSerializationCallback(methodInfo));
						methodInfo_2 = methodInfo;
					}
					if (GClass54.IsValidCallback(methodInfo, parameters, typeof(OnDeserializingAttribute), methodInfo_3, ref type2))
					{
						list_2 = (list_2 ?? new List<GDelegate45>());
						list_2.Add(GClass262.CreateSerializationCallback(methodInfo));
						methodInfo_3 = methodInfo;
					}
					if (!flag2 && GClass54.IsValidCallback(methodInfo, parameters, typeof(OnDeserializedAttribute), methodInfo_4, ref type2))
					{
						list_3 = (list_3 ?? new List<GDelegate45>());
						list_3.Add(GClass262.CreateSerializationCallback(methodInfo));
						methodInfo_4 = methodInfo;
					}
					if (GClass54.IsValidCallback(methodInfo, parameters, typeof(GAttribute21), methodInfo_5, ref type2))
					{
						list_4 = (list_4 ?? new List<GDelegate50>());
						list_4.Add(GClass262.CreateErrorCallback(methodInfo));
						methodInfo_5 = methodInfo;
					}
				}
			}
		}
	}

	// Token: 0x0600036D RID: 877 RVA: 0x0004249C File Offset: 0x0004069C
	private static bool IsConcurrentOrObservableCollection(Type type_0)
	{
		if (type_0.Method6705())
		{
			string fullName = type_0.GetGenericTypeDefinition().FullName;
			if (fullName == "System.Collections.Concurrent.ConcurrentQueue`1" || fullName == "System.Collections.Concurrent.ConcurrentStack`1" || fullName == "System.Collections.Concurrent.ConcurrentBag`1" || fullName == "System.Collections.Concurrent.ConcurrentDictionary`2" || fullName == "System.Collections.ObjectModel.ObservableCollection`1")
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600036E RID: 878 RVA: 0x00007A9D File Offset: 0x00005C9D
	private static bool IsDeserializedCallbackIgnored(Type type_0)
	{
		return GClass54.IsConcurrentOrObservableCollection(type_0) || type_0.Name == "FSharpSet`1" || type_0.Name == "FSharpMap`2";
	}

	// Token: 0x0600036F RID: 879 RVA: 0x00007A9D File Offset: 0x00005C9D
	private static bool IsSerializingCallbackIgnored(Type type_0)
	{
		return GClass54.IsConcurrentOrObservableCollection(type_0) || type_0.Name == "FSharpSet`1" || type_0.Name == "FSharpMap`2";
	}

	// Token: 0x06000370 RID: 880 RVA: 0x00042504 File Offset: 0x00040704
	private List<Type> GetClassHierarchy(Type type_0)
	{
		List<Type> list = new List<Type>();
		Type type = type_0;
		while (type != null && type != typeof(object))
		{
			list.Add(type);
			type = type.Method6707();
		}
		list.Reverse();
		return list;
	}

	// Token: 0x06000371 RID: 881 RVA: 0x0004254C File Offset: 0x0004074C
	protected virtual GClass266 CreateDictionaryContract(Type type_0)
	{
		GClass266 gclass = new GClass266(type_0);
		this.InitializeContract(gclass);
		GAttribute0 gattribute = GClass259.Method4332<GAttribute0>(type_0);
		if (((gattribute != null) ? gattribute.NamingStrategyType : null) != null)
		{
			gclass.Func4189 = new Func<string, string>(new GClass54.GClass59
			{
				namingStrategy = GClass259.GetContainerNamingStrategy(gattribute)
			}.ResolveName);
		}
		else
		{
			gclass.Func4189 = new Func<string, string>(this.ResolveDictionaryKey);
		}
		ConstructorInfo attributeConstructor = this.GetAttributeConstructor(gclass.nonNullableUnderlyingType);
		if (attributeConstructor != null)
		{
			ParameterInfo[] parameters = attributeConstructor.GetParameters();
			Type type = (!(gclass.GetType4177_5365() != null) || !(gclass.GetType4178_5366() != null)) ? typeof(IDictionary) : typeof(IEnumerable<>).MakeGenericType(new Type[]
			{
				typeof(KeyValuePair<, >).MakeGenericType(new Type[]
				{
					gclass.GetType4177_5365(),
					gclass.GetType4178_5366()
				})
			});
			if (parameters.Length == 0)
			{
				gclass.SetFlag4188_5371(false);
			}
			else
			{
				if (parameters.Length != 1 || !type.IsAssignableFrom(parameters[0].ParameterType))
				{
					throw new GException0("Constructor for '{0}' must have no parameters or a single parameter that implements '{1}'.".Method6825(CultureInfo.InvariantCulture, gclass.GetUnderlyingType(), type));
				}
				gclass.SetFlag4188_5371(true);
			}
			gclass.RecoveredType10454191 = GClass259.GetReflectionDelegateFactory().Method9974(attributeConstructor);
		}
		return gclass;
	}

	// Token: 0x06000372 RID: 882 RVA: 0x000426A4 File Offset: 0x000408A4
	protected virtual GClass264 CreateArrayContract(Type type_0)
	{
		GClass264 gclass = new GClass264(type_0);
		this.InitializeContract(gclass);
		ConstructorInfo attributeConstructor = this.GetAttributeConstructor(gclass.nonNullableUnderlyingType);
		if (attributeConstructor != null)
		{
			ParameterInfo[] parameters = attributeConstructor.GetParameters();
			Type type = (gclass.GetCollectionItemType() != null) ? typeof(IEnumerable<>).MakeGenericType(new Type[]
			{
				gclass.GetCollectionItemType()
			}) : typeof(IEnumerable);
			if (parameters.Length == 0)
			{
				gclass.SetFlag4651_5835(false);
			}
			else
			{
				if (parameters.Length != 1 || !type.IsAssignableFrom(parameters[0].ParameterType))
				{
					throw new GException0("Constructor for '{0}' must have no parameters or a single parameter that implements '{1}'.".Method6825(CultureInfo.InvariantCulture, gclass.GetUnderlyingType(), type));
				}
				gclass.SetFlag4651_5835(true);
			}
			gclass.RecoveredType10454653 = GClass259.GetReflectionDelegateFactory().Method9974(attributeConstructor);
		}
		return gclass;
	}

	// Token: 0x06000373 RID: 883 RVA: 0x00042774 File Offset: 0x00040974
	protected virtual GClass270 CreatePrimitiveContract(Type type_0)
	{
		GClass270 gclass = new GClass270(type_0);
		this.InitializeContract(gclass);
		return gclass;
	}

	// Token: 0x06000374 RID: 884 RVA: 0x00042790 File Offset: 0x00040990
	protected virtual GClass269 CreateLinqContract(Type type_0)
	{
		GClass269 gclass = new GClass269(type_0);
		this.InitializeContract(gclass);
		return gclass;
	}

	// Token: 0x06000375 RID: 885 RVA: 0x000427AC File Offset: 0x000409AC
	protected virtual GClass267 CreateISerializableContract(Type type_0)
	{
		GClass267 gclass = new GClass267(type_0);
		this.InitializeContract(gclass);
		if (gclass.isInstantiable)
		{
			ConstructorInfo constructor = gclass.nonNullableUnderlyingType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(SerializationInfo),
				typeof(StreamingContext)
			}, null);
			if (constructor != null)
			{
				GDelegate46<object> recoveredType = GClass259.GetReflectionDelegateFactory().Method9974(constructor);
				gclass.RecoveredType10454622 = recoveredType;
			}
		}
		return gclass;
	}

	// Token: 0x06000376 RID: 886 RVA: 0x0004281C File Offset: 0x00040A1C
	protected virtual GClass265 CreateDynamicContract(Type type_0)
	{
		GClass265 gclass = new GClass265(type_0);
		this.InitializeContract(gclass);
		GAttribute0 gattribute = GClass259.Method4332<GAttribute0>(type_0);
		if (((gattribute != null) ? gattribute.NamingStrategyType : null) != null)
		{
			GClass54.GClass66 dynamicNameResolver = new GClass54.GClass66();
			dynamicNameResolver.namingStrategy = GClass259.GetContainerNamingStrategy(gattribute);
			gclass.Func1574 = ((string string_0) => dynamicNameResolver.namingStrategy.GetDictionaryKey(string_0));
		}
		else
		{
			gclass.Func1574 = new Func<string, string>(this.ResolveDictionaryKey);
		}
		gclass.GetRecoveredType17661570_2298().Method3166(this.CreateProperties(type_0, (GEnum46)0));
		return gclass;
	}

	// Token: 0x06000377 RID: 887 RVA: 0x000428B0 File Offset: 0x00040AB0
	protected virtual GClass271 CreateStringContract(Type type_0)
	{
		GClass271 gclass = new GClass271(type_0);
		this.InitializeContract(gclass);
		return gclass;
	}

	// Token: 0x06000378 RID: 888 RVA: 0x000428CC File Offset: 0x00040ACC
	protected virtual GClass262 CreateContract(Type type_0)
	{
		Type type = GClass279.GetNonByRefType(type_0);
		if (GClass54.IsJsonPrimitiveType(type))
		{
			return this.CreatePrimitiveContract(type_0);
		}
		type = GClass279.GetNonNullableType(type);
		GAttribute0 attribute = GClass259.GetAttribute<GAttribute0>(type);
		if (attribute is GAttribute1)
		{
			return this.CreateObjectContract(type_0);
		}
		if (attribute is GAttribute3)
		{
			return this.CreateArrayContract(type_0);
		}
		if (attribute is GAttribute2)
		{
			return this.CreateDictionaryContract(type_0);
		}
		if (type == typeof(GClass495) || type.IsSubclassOf(typeof(GClass495)))
		{
			return this.CreateLinqContract(type_0);
		}
		if (GClass131.Method3167(type))
		{
			return this.CreateDictionaryContract(type_0);
		}
		if (typeof(IEnumerable).IsAssignableFrom(type))
		{
			return this.CreateArrayContract(type_0);
		}
		if (GClass54.CanConvertToString(type))
		{
			return this.CreateStringContract(type_0);
		}
		if (!this.GetIgnoreSerializableInterface() && typeof(ISerializable).IsAssignableFrom(type) && GClass259.IsSerializable(type))
		{
			return this.CreateISerializableContract(type_0);
		}
		if (typeof(IDynamicMetaObjectProvider).IsAssignableFrom(type))
		{
			return this.CreateDynamicContract(type_0);
		}
		if (GClass54.IsIConvertible(type))
		{
			return this.CreatePrimitiveContract(type);
		}
		return this.CreateObjectContract(type_0);
	}

	// Token: 0x06000379 RID: 889 RVA: 0x000429F8 File Offset: 0x00040BF8
	internal static bool IsJsonPrimitiveType(Type type_0)
	{
		GEnum50 genum = GClass111.Method1490(type_0);
		return genum != GEnum50.Empty && genum != GEnum50.Object;
	}

	// Token: 0x0600037A RID: 890 RVA: 0x00042A18 File Offset: 0x00040C18
	internal static bool IsIConvertible(Type type_0)
	{
		return (typeof(IConvertible).IsAssignableFrom(type_0) || (GClass279.IsNullableType(type_0) && typeof(IConvertible).IsAssignableFrom(Nullable.GetUnderlyingType(type_0)))) && !typeof(GClass495).IsAssignableFrom(type_0);
	}

	// Token: 0x0600037B RID: 891 RVA: 0x00042A6C File Offset: 0x00040C6C
	internal static bool CanConvertToString(Type type_0)
	{
		TypeConverter typeConverter;
		return GClass259.CanTypeDescriptorConvertString(type_0, out typeConverter) || type_0 == typeof(Type) || type_0.IsSubclassOf(typeof(Type));
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00042AAC File Offset: 0x00040CAC
	private static bool IsValidCallback(MethodInfo methodInfo_0, ParameterInfo[] parameterInfo_0, Type type_0, [GAttribute17(2)] MethodInfo methodInfo_1, [GAttribute17(2)] ref Type type_1)
	{
		if (!methodInfo_0.IsDefined(type_0, false))
		{
			return false;
		}
		if (methodInfo_1 != null)
		{
			throw new GException0("Invalid attribute. Both '{0}' and '{1}' in type '{2}' have '{3}'.".Method6825(CultureInfo.InvariantCulture, methodInfo_0, methodInfo_1, GClass54.GetClrTypeFullName(methodInfo_0.DeclaringType), type_0));
		}
		if (type_1 != null)
		{
			throw new GException0("Invalid Callback. Method '{3}' in type '{2}' has both '{0}' and '{1}'.".Method6825(CultureInfo.InvariantCulture, type_1, type_0, GClass54.GetClrTypeFullName(methodInfo_0.DeclaringType), methodInfo_0));
		}
		if (methodInfo_0.IsVirtual)
		{
			throw new GException0("Virtual Method '{0}' of type '{1}' cannot be marked with '{2}' attribute.".Method6825(CultureInfo.InvariantCulture, methodInfo_0, GClass54.GetClrTypeFullName(methodInfo_0.DeclaringType), type_0));
		}
		if (methodInfo_0.ReturnType != typeof(void))
		{
			throw new GException0("Serialization Callback '{1}' in type '{0}' must return void.".Method6825(CultureInfo.InvariantCulture, GClass54.GetClrTypeFullName(methodInfo_0.DeclaringType), methodInfo_0));
		}
		if (type_0 == typeof(GAttribute21))
		{
			if (parameterInfo_0 == null || parameterInfo_0.Length != 2 || parameterInfo_0[0].ParameterType != typeof(StreamingContext) || parameterInfo_0[1].ParameterType != typeof(GClass489))
			{
				throw new GException0("Serialization Error Callback '{1}' in type '{0}' must have two parameters of type '{2}' and '{3}'.".Method6825(CultureInfo.InvariantCulture, GClass54.GetClrTypeFullName(methodInfo_0.DeclaringType), methodInfo_0, typeof(StreamingContext), typeof(GClass489)));
			}
		}
		else if (parameterInfo_0 == null || parameterInfo_0.Length != 1 || parameterInfo_0[0].ParameterType != typeof(StreamingContext))
		{
			throw new GException0("Serialization Callback '{1}' in type '{0}' must have a single parameter of type '{2}'.".Method6825(CultureInfo.InvariantCulture, GClass54.GetClrTypeFullName(methodInfo_0.DeclaringType), methodInfo_0, typeof(StreamingContext)));
		}
		type_1 = type_0;
		return true;
	}

	// Token: 0x0600037D RID: 893 RVA: 0x00007AD0 File Offset: 0x00005CD0
	internal static string GetClrTypeFullName(Type type_0)
	{
		if (!type_0.Method6706() && type_0.Method6703())
		{
			return "{0}.{1}".Method6825(CultureInfo.InvariantCulture, type_0.Namespace, type_0.Name);
		}
		return type_0.FullName;
	}

	// Token: 0x0600037E RID: 894 RVA: 0x00042C5C File Offset: 0x00040E5C
	protected virtual IList<GClass200> CreateProperties(Type type_0, GEnum46 genum46_0)
	{
		List<MemberInfo> serializableMembers = this.GetSerializableMembers(type_0);
		if (serializableMembers == null)
		{
			throw new GException3("Null collection of serializable members returned.");
		}
		GClass130 gclass = this.GetNameTable();
		GClass199 gclass2 = new GClass199(type_0);
		foreach (MemberInfo memberInfo_ in serializableMembers)
		{
			GClass200 gclass3 = this.CreateProperty(memberInfo_, genum46_0);
			if (gclass3 != null)
			{
				GClass130 obj = gclass;
				lock (obj)
				{
					gclass3.Method9880(gclass.Method7975(gclass3.GetText7760_9879()));
				}
				gclass2.Method9818(gclass3);
			}
		}
		return gclass2.OrderBy(new Func<GClass200, int>(GClass54.GClass60.instance.GetPropertyOrder)).ToList<GClass200>();
	}

	// Token: 0x0600037F RID: 895 RVA: 0x00007B04 File Offset: 0x00005D04
	internal virtual GClass130 GetNameTable()
	{
		return this.nameTable;
	}

	// Token: 0x06000380 RID: 896 RVA: 0x00007B0C File Offset: 0x00005D0C
	protected virtual GInterface12 CreateMemberValueProvider(MemberInfo memberInfo_0)
	{
		if (this.UsesDynamicCodeGeneration())
		{
			return new GClass176(memberInfo_0);
		}
		return new GClass253(memberInfo_0);
	}

	// Token: 0x06000381 RID: 897 RVA: 0x00042D38 File Offset: 0x00040F38
	protected virtual GClass200 CreateProperty(MemberInfo memberInfo_0, GEnum46 genum46_0)
	{
		GClass200 gclass = new GClass200();
		gclass.Method9892(GClass279.GetMemberUnderlyingType(memberInfo_0));
		gclass.SetType7764_9882(memberInfo_0.DeclaringType);
		gclass.SetRecoveredType13467767_9888(this.CreateMemberValueProvider(memberInfo_0));
		gclass.SetRecoveredType13917768_9890(new GClass198(memberInfo_0));
		bool bool_;
		this.SetPropertySettingsFromAttributes(gclass, memberInfo_0, memberInfo_0.Name, memberInfo_0.DeclaringType, genum46_0, out bool_);
		if (genum46_0 != (GEnum46)2)
		{
			gclass.SetFlag7771_9900(GClass279.CanReadMemberValue(memberInfo_0, bool_));
			gclass.SetFlag7772_9902(GClass279.CanSetMemberValue(memberInfo_0, bool_, gclass.GetFlag7773_9903()));
		}
		else
		{
			gclass.SetFlag7771_9900(true);
			gclass.SetFlag7772_9902(true);
		}
		if (!this.GetIgnoreShouldSerializeMembers())
		{
			gclass.Predicate7788 = this.CreateShouldSerializeTest(memberInfo_0);
		}
		if (!this.GetIgnoreIsSpecifiedMembers())
		{
			this.SetPropertyIsSpecifiedActions(gclass, memberInfo_0, bool_);
		}
		return gclass;
	}

	// Token: 0x06000382 RID: 898 RVA: 0x00042DF0 File Offset: 0x00040FF0
	private void SetPropertySettingsFromAttributes(GClass200 gclass200_0, object object_0, string string_0, Type type_0, GEnum46 genum46_0, out bool bool_0)
	{
		bool dataContractAttribute = GClass259.GetDataContractAttribute(type_0) != null;
		MemberInfo memberInfo = object_0 as MemberInfo;
		DataMemberAttribute dataMemberAttribute = (!dataContractAttribute || !(memberInfo != null)) ? null : GClass259.GetDataMemberAttribute(memberInfo);
		GAttribute6 gattribute = GClass259.Method4332<GAttribute6>(object_0);
		bool flag = GClass259.Method4332<GAttribute7>(object_0) != null;
		string string_;
		bool bool_;
		if (gattribute != null && gattribute.PropertyName != null)
		{
			string_ = gattribute.PropertyName;
			bool_ = true;
		}
		else if (dataMemberAttribute != null && dataMemberAttribute.Name != null)
		{
			string_ = dataMemberAttribute.Name;
			bool_ = true;
		}
		else
		{
			string_ = string_0;
			bool_ = false;
		}
		GAttribute0 gattribute2 = GClass259.Method4332<GAttribute0>(type_0);
		GClass254 gclass = (((gattribute != null) ? gattribute.NamingStrategyType : null) != null) ? GClass259.CreateNamingStrategyInstance(gattribute.NamingStrategyType, gattribute.NamingStrategyParameters) : ((!(((gattribute2 != null) ? gattribute2.NamingStrategyType : null) != null)) ? this.NamingStrategy : GClass259.GetContainerNamingStrategy(gattribute2));
		if (gclass != null)
		{
			gclass200_0.Method9880(gclass.GetPropertyName(string_, bool_));
		}
		else
		{
			gclass200_0.Method9880(this.ResolvePropertyName(string_));
		}
		gclass200_0.SetText7766_9886(string_0);
		bool flag2 = false;
		if (gattribute != null)
		{
			gclass200_0.nullable2 = gattribute.required;
			gclass200_0.SetNullable7765_9884(gattribute.order);
			gclass200_0.SetNullable7776_9916(gattribute.defaultValueHandling);
			flag2 = true;
			gclass200_0.SetNullable7775_9914(gattribute.nullValueHandling);
			gclass200_0.SetNullable7777_9918(gattribute.referenceLoopHandling);
			gclass200_0.SetNullable7778_9920(gattribute.objectCreationHandling);
			gclass200_0.SetNullable7779_9922(gattribute.typeNameHandling);
			gclass200_0.SetNullable7774_9912(gattribute.isReference);
			gclass200_0.SetNullable7785_9926(gattribute.itemIsReference);
			gclass200_0.SetJsonConverter7784_9924((gattribute.ItemConverterType != null) ? GClass259.CreateJsonConverterInstance(gattribute.ItemConverterType, gattribute.ItemConverterParameters) : null);
			gclass200_0.SetNullable7787_9930(gattribute.itemReferenceLoopHandling);
			gclass200_0.SetNullable7786_9928(gattribute.itemTypeNameHandling);
		}
		else
		{
			gclass200_0.SetNullable7775_9914(null);
			gclass200_0.SetNullable7777_9918(null);
			gclass200_0.SetNullable7778_9920(null);
			gclass200_0.SetNullable7779_9922(null);
			gclass200_0.SetNullable7774_9912(null);
			gclass200_0.SetNullable7785_9926(null);
			gclass200_0.SetJsonConverter7784_9924(null);
			gclass200_0.SetNullable7787_9930(null);
			gclass200_0.SetNullable7786_9928(null);
			if (dataMemberAttribute != null)
			{
				gclass200_0.nullable2 = new GEnum27?(dataMemberAttribute.IsRequired ? ((GEnum27)1) : ((GEnum27)0));
				gclass200_0.SetNullable7765_9884((dataMemberAttribute.Order != -1) ? new int?(dataMemberAttribute.Order) : null);
				gclass200_0.SetNullable7776_9916((!dataMemberAttribute.EmitDefaultValue) ? new GEnum17?((GEnum17)1) : null);
				flag2 = true;
			}
		}
		if (flag)
		{
			gclass200_0.nullable2 = new GEnum27?((GEnum27)2);
			flag2 = true;
		}
		gclass200_0.SetFlag7773_9904(flag2);
		bool flag3 = GClass259.Method4332<GAttribute5>(object_0) != null || GClass259.Method4332<GAttribute20>(object_0) != null || GClass259.IsNonSerializable(object_0);
		if (genum46_0 != (GEnum46)1)
		{
			bool flag4 = GClass259.Method4332<IgnoreDataMemberAttribute>(object_0) != null;
			gclass200_0.SetFlag7770_9898(flag3 || flag4);
		}
		else
		{
			gclass200_0.SetFlag7770_9898(flag3 || !flag2);
		}
		gclass200_0.SetJsonConverter7769_9894(GClass259.GetJsonConverter(object_0));
		DefaultValueAttribute defaultValueAttribute = GClass259.Method4332<DefaultValueAttribute>(object_0);
		if (defaultValueAttribute != null)
		{
			gclass200_0.Method9906(defaultValueAttribute.Value);
		}
		bool_0 = false;
		if ((this.GetBindingFlags() & BindingFlags.NonPublic) == BindingFlags.NonPublic)
		{
			bool_0 = true;
		}
		if (flag2)
		{
			bool_0 = true;
		}
		if (genum46_0 == (GEnum46)2)
		{
			bool_0 = true;
		}
	}

	// Token: 0x06000383 RID: 899 RVA: 0x0004313C File Offset: 0x0004133C
	[return: GAttribute17(new byte[]
	{
		2,
		1
	})]
	private Predicate<object> CreateShouldSerializeTest(MemberInfo memberInfo_0)
	{
		GClass54.GClass56 gclass = new GClass54.GClass56();
		MethodInfo method = memberInfo_0.DeclaringType.GetMethod("ShouldSerialize" + memberInfo_0.Name, GClass279.typeArray);
		if (!(method == null) && !(method.ReturnType != typeof(bool)))
		{
			gclass.shouldSerializeMethod = GClass259.GetReflectionDelegateFactory().Method9975<object>(method);
			return new Predicate<object>(gclass.ShouldSerialize);
		}
		return null;
	}

	// Token: 0x06000384 RID: 900 RVA: 0x000431B0 File Offset: 0x000413B0
	private void SetPropertyIsSpecifiedActions(GClass200 gclass200_0, MemberInfo memberInfo_0, bool bool_0)
	{
		GClass54.GClass63 gclass = new GClass54.GClass63();
		MemberInfo memberInfo = memberInfo_0.DeclaringType.GetProperty(memberInfo_0.Name + "Specified", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (memberInfo == null)
		{
			memberInfo = memberInfo_0.DeclaringType.GetField(memberInfo_0.Name + "Specified", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		if (!(memberInfo == null) && !(GClass279.GetMemberUnderlyingType(memberInfo) != typeof(bool)))
		{
			gclass.func = GClass259.GetReflectionDelegateFactory().Method99792<object>(memberInfo);
			gclass200_0.Predicate7790 = new Predicate<object>(gclass.IsSpecified);
			if (GClass279.CanSetMemberValue(memberInfo, bool_0, false))
			{
				gclass200_0.Action7791 = GClass259.GetReflectionDelegateFactory().Method99832<object>(memberInfo);
			}
		}
	}

	// Token: 0x06000385 RID: 901 RVA: 0x00007B23 File Offset: 0x00005D23
	protected virtual string ResolvePropertyName(string string_0)
	{
		if (this.NamingStrategy != null)
		{
			return this.NamingStrategy.GetPropertyName(string_0, false);
		}
		return string_0;
	}

	// Token: 0x06000386 RID: 902 RVA: 0x00007B3C File Offset: 0x00005D3C
	protected virtual string ResolveExtensionDataName(string string_0)
	{
		if (this.NamingStrategy != null)
		{
			return this.NamingStrategy.GetExtensionDataName(string_0);
		}
		return string_0;
	}

	// Token: 0x06000387 RID: 903 RVA: 0x00007B54 File Offset: 0x00005D54
	protected virtual string ResolveDictionaryKey(string string_0)
	{
		if (this.NamingStrategy != null)
		{
			return this.NamingStrategy.GetDictionaryKey(string_0);
		}
		return this.ResolvePropertyName(string_0);
	}

	// Token: 0x06000388 RID: 904 RVA: 0x00007B72 File Offset: 0x00005D72
	public string GetResolvedPropertyName(string string_0)
	{
		return this.ResolvePropertyName(string_0);
	}

	// Token: 0x04000365 RID: 869
	private static readonly GInterface20 instance = new GClass54();

	// Token: 0x04000366 RID: 870
	private static readonly string[] textArray = new string[]
	{
		"System.IO.DriveInfo",
		"System.IO.FileInfo",
		"System.IO.DirectoryInfo"
	};

	// Token: 0x04000367 RID: 871
	private static readonly GClass470[] jsonConverterArray = new GClass470[]
	{
		new GClass473(),
		new GClass474(),
		new GClass479(),
		new GClass471(),
		new GClass486(),
		new GClass480(),
		new GClass472(),
		new GClass475(),
		new GClass488(),
		new GClass476()
	};

	// Token: 0x04000368 RID: 872
	private readonly GClass130 nameTable = new GClass130();

	// Token: 0x04000369 RID: 873
	private readonly GClass151<Type, GClass262> contractCache;

	// Token: 0x0400036A RID: 874
	private BindingFlags bindingFlags2;

	// Token: 0x0400036B RID: 875
	private bool serializeCompilerGeneratedMembers;

	// Token: 0x0400036C RID: 876
	private bool ignoreSerializableInterface;

	// Token: 0x0400036D RID: 877
	private bool ignoreSerializableAttribute;

	// Token: 0x0400036E RID: 878
	private bool ignoreIsSpecifiedMembers;

	// Token: 0x0400036F RID: 879
	private bool ignoreShouldSerializeMembers;

	// Token: 0x04000370 RID: 880
	[GAttribute17(2)]
	private GClass254 namingStrategyValue;

	// Token: 0x0200009A RID: 154
	public sealed class GClass56
	{
		// Token: 0x0600038A RID: 906 RVA: 0x00007B7B File Offset: 0x00005D7B
		internal bool ShouldSerialize(object object_0)
		{
			return (bool)this.shouldSerializeMethod(object_0, Array.Empty<object>());
		}

		// Token: 0x04000371 RID: 881
		[GAttribute17(new byte[]
		{
			0,
			1,
			2
		})]
		public GDelegate44<object, object> shouldSerializeMethod;
	}

	// Token: 0x0200009B RID: 155
	[GAttribute18(0)]
	public sealed class GClass57<[GAttribute17(2)] TItem, [GAttribute17(2)] TItem2> : IEnumerable, IEnumerable<KeyValuePair<object, object>>
	{
		// Token: 0x0600038C RID: 908 RVA: 0x00007B93 File Offset: 0x00005D93
		public GClass57([GAttribute17(new byte[]
		{
			1,
			0,
			1,
			1
		})] IEnumerable<KeyValuePair<TItem, TItem2>> ienumerable_0)
		{
			GClass228.Method12216(ienumerable_0, "e");
			this._iEnumerable10192 = ienumerable_0;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00007BAD File Offset: 0x00005DAD
		[return: GAttribute17(new byte[]
		{
			1,
			0,
			1,
			1
		})]
		public IEnumerator<KeyValuePair<object, object>> GetEnumerator()
		{
			return new GClass54.GClass57<TItem, TItem2>.GClass58(0)
			{
				_recoveredType239810190 = this
			};
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00007BBC File Offset: 0x00005DBC
		[GAttribute18(1)]
		private IEnumerator Method13093()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00007BC4 File Offset: 0x00005DC4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method13093();
		}

		// Token: 0x04000372 RID: 882
		[GAttribute17(new byte[]
		{
			1,
			0,
			1,
			1
		})]
		private readonly IEnumerable<KeyValuePair<TItem, TItem2>> _iEnumerable10192;

		// Token: 0x0200009C RID: 156
		public sealed class GClass58 : IDisposable, IEnumerator, IEnumerator<KeyValuePair<object, object>>
		{
			// Token: 0x06000390 RID: 912 RVA: 0x00007BCC File Offset: 0x00005DCC
			[DebuggerHidden]
			public GClass58(int int_0)
			{
				this._number10188 = int_0;
			}

			// Token: 0x06000391 RID: 913 RVA: 0x00043300 File Offset: 0x00041500
			[DebuggerHidden]
			private void Method13088()
			{
				int number = this._number10188;
				if (number == -3 || number == 1)
				{
					try
					{
					}
					finally
					{
						this.Method13089();
					}
				}
			}

			// Token: 0x06000392 RID: 914 RVA: 0x00007BDB File Offset: 0x00005DDB
			void IDisposable.Dispose()
			{
				this.Method13088();
			}

			// Token: 0x06000393 RID: 915 RVA: 0x00043338 File Offset: 0x00041538
			private bool MoveNext()
			{
				bool result;
				try
				{
					int number = this._number10188;
					GClass54.GClass57<TItem, TItem2> recoveredType = this._recoveredType239810190;
					if (number != 0)
					{
						if (number != 1)
						{
							return false;
						}
						this._number10188 = -3;
					}
					else
					{
						this._number10188 = -1;
						this._iEnumerator10191 = recoveredType._iEnumerable10192.GetEnumerator();
						this._number10188 = -3;
					}
					if (this._iEnumerator10191.MoveNext())
					{
						KeyValuePair<TItem, TItem2> keyValuePair = this._iEnumerator10191.Current;
						this._keyValuePair10189 = new KeyValuePair<object, object>(keyValuePair.Key, keyValuePair.Value);
						this._number10188 = 1;
						result = true;
					}
					else
					{
						this.Method13089();
						this._iEnumerator10191 = null;
						result = false;
					}
				}
				catch
				{
					this.Method13088();
					throw;
				}
				return result;
			}

			// Token: 0x06000394 RID: 916 RVA: 0x00007BE3 File Offset: 0x00005DE3
			bool IEnumerator.MoveNext()
			{
				return this.MoveNext();
			}

			// Token: 0x06000395 RID: 917 RVA: 0x00007BEB File Offset: 0x00005DEB
			private void Method13089()
			{
				this._number10188 = -1;
				if (this._iEnumerator10191 != null)
				{
					this._iEnumerator10191.Dispose();
				}
			}

			// Token: 0x06000396 RID: 918 RVA: 0x00007C07 File Offset: 0x00005E07
			[DebuggerHidden]
			[return: GAttribute17(new byte[]
			{
				0,
				1,
				1
			})]
			private KeyValuePair<object, object> GetKeyValuePair10189_13090()
			{
				return this._keyValuePair10189;
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000397 RID: 919 RVA: 0x00007C0F File Offset: 0x00005E0F
			KeyValuePair<object, object> IEnumerator<KeyValuePair<object, object>>.Current
			{
				get
				{
					return this.GetKeyValuePair10189_13090();
				}
			}

			// Token: 0x06000398 RID: 920 RVA: 0x00006E76 File Offset: 0x00005076
			[DebuggerHidden]
			private void Method13091()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000399 RID: 921 RVA: 0x00007C17 File Offset: 0x00005E17
			void IEnumerator.Reset()
			{
				this.Method13091();
			}

			// Token: 0x0600039A RID: 922 RVA: 0x00007C1F File Offset: 0x00005E1F
			[DebuggerHidden]
			private object GetKeyValuePair10189_13092()
			{
				return this._keyValuePair10189;
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600039B RID: 923 RVA: 0x00007C2C File Offset: 0x00005E2C
			object IEnumerator.Current
			{
				get
				{
					return this.GetKeyValuePair10189_13092();
				}
			}

			// Token: 0x04000373 RID: 883
			private int _number10188;

			// Token: 0x04000374 RID: 884
			[GAttribute17(new byte[]
			{
				0,
				1,
				1
			})]
			private KeyValuePair<object, object> _keyValuePair10189;

			// Token: 0x04000375 RID: 885
			public GClass54.GClass57<TItem, TItem2> _recoveredType239810190;

			// Token: 0x04000376 RID: 886
			[GAttribute17(new byte[]
			{
				0,
				0,
				1,
				1
			})]
			private IEnumerator<KeyValuePair<TItem, TItem2>> _iEnumerator10191;
		}
	}

	// Token: 0x0200009D RID: 157
	public sealed class GClass59
	{
		// Token: 0x0600039C RID: 924 RVA: 0x00007C34 File Offset: 0x00005E34
		internal string ResolveName(string string_0)
		{
			return this.namingStrategy.GetDictionaryKey(string_0);
		}

		// Token: 0x04000377 RID: 887
		[GAttribute17(0)]
		public GClass254 namingStrategy;
	}

	// Token: 0x0200009E RID: 158
	[Serializable]
	public sealed class GClass60
	{
		// Token: 0x0600039E RID: 926 RVA: 0x00043400 File Offset: 0x00041600
		[GAttribute18(0)]
		internal bool IsNotIndexedProperty(MemberInfo memberInfo_0)
		{
			PropertyInfo propertyInfo = memberInfo_0 as PropertyInfo;
			return propertyInfo == null || !GClass279.IsIndexedProperty(propertyInfo);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00007C42 File Offset: 0x00005E42
		[GAttribute18(0)]
		internal bool IsNotTargetSite(MemberInfo memberInfo_0)
		{
			return !string.Equals(memberInfo_0.Name, "TargetSite", StringComparison.Ordinal);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00007C58 File Offset: 0x00005E58
		[GAttribute18(0)]
		internal IEnumerable<MemberInfo> GetDeclaredPropertiesAndFields(Type type_0)
		{
			List<MemberInfo> list = new List<MemberInfo>();
			list.Method3166(type_0.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			list.Method3166(type_0.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			return list;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00043424 File Offset: 0x00041624
		[GAttribute18(0)]
		internal bool IsExtensionDataMember(MemberInfo memberInfo_0)
		{
			MemberTypes memberTypes = memberInfo_0.Method6702();
			if (memberTypes != MemberTypes.Property && memberTypes != MemberTypes.Field)
			{
				return false;
			}
			if (!memberInfo_0.IsDefined(typeof(GAttribute20), false))
			{
				return false;
			}
			if (!GClass279.CanReadMemberValue(memberInfo_0, true))
			{
				throw new GException0("Invalid extension data attribute on '{0}'. Member '{1}' must have a getter.".Method6825(CultureInfo.InvariantCulture, GClass54.GetClrTypeFullName(memberInfo_0.DeclaringType), memberInfo_0.Name));
			}
			Type type;
			if (GClass279.Method3895(GClass279.GetMemberUnderlyingType(memberInfo_0), typeof(IDictionary<, >), out type))
			{
				Type type2 = type.GetGenericArguments()[0];
				Type type3 = type.GetGenericArguments()[1];
				if (type2.IsAssignableFrom(typeof(string)) && type3.IsAssignableFrom(typeof(GClass495)))
				{
					return true;
				}
			}
			throw new GException0("Invalid extension data attribute on '{0}'. Member '{1}' type must implement IDictionary<string, JToken>.".Method6825(CultureInfo.InvariantCulture, GClass54.GetClrTypeFullName(memberInfo_0.DeclaringType), memberInfo_0.Name));
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00007C7B File Offset: 0x00005E7B
		[GAttribute18(0)]
		internal bool HasJsonConstructorAttribute(ConstructorInfo constructorInfo_0)
		{
			return constructorInfo_0.IsDefined(typeof(GAttribute19), true);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000434FC File Offset: 0x000416FC
		[GAttribute18(0)]
		internal int GetPropertyOrder(GClass200 gclass200_0)
		{
			return gclass200_0.GetNullable7765_9883().GetValueOrDefault(-1);
		}

		// Token: 0x04000378 RID: 888
		[GAttribute17(0)]
		public static readonly GClass54.GClass60 instance = new GClass54.GClass60();

		// Token: 0x04000379 RID: 889
		[GAttribute17(0)]
		public static Func<MemberInfo, bool> func;

		// Token: 0x0400037A RID: 890
		[GAttribute17(0)]
		public static Func<MemberInfo, bool> func2;

		// Token: 0x0400037B RID: 891
		[GAttribute17(0)]
		public static Func<Type, IEnumerable<MemberInfo>> func3;

		// Token: 0x0400037C RID: 892
		[GAttribute17(0)]
		public static Func<MemberInfo, bool> func4;

		// Token: 0x0400037D RID: 893
		[GAttribute17(0)]
		public static Func<ConstructorInfo, bool> func5;

		// Token: 0x0400037E RID: 894
		[GAttribute17(0)]
		public static Func<GClass200, int> func6;
	}

	// Token: 0x0200009F RID: 159
	public sealed class GClass61
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x00043518 File Offset: 0x00041718
		internal void SetExtensionDataValue(object object_0, string string_0, [GAttribute17(2)] object object_1)
		{
			object obj = this.extensionDataMember.func(object_0);
			if (obj == null)
			{
				if (this.action == null)
				{
					throw new GException3("Cannot set value onto extension data member '{0}'. The extension data collection is null and it cannot be set.".Method6825(CultureInfo.InvariantCulture, this.extensionDataMember.memberInfo.Name));
				}
				obj = this.func();
				this.action(object_0, obj);
			}
			this.itemSetter(obj, new object[]
			{
				string_0,
				object_1
			});
		}

		// Token: 0x0400037F RID: 895
		[GAttribute17(new byte[]
		{
			0,
			1,
			2
		})]
		public Action<object, object> action;

		// Token: 0x04000380 RID: 896
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public Func<object> func;

		// Token: 0x04000381 RID: 897
		[GAttribute17(new byte[]
		{
			0,
			1,
			2
		})]
		public GDelegate44<object, object> itemSetter;

		// Token: 0x04000382 RID: 898
		[GAttribute17(0)]
		public GClass54.GClass64 extensionDataMember;
	}

	// Token: 0x020000A0 RID: 160
	public sealed class GClass62
	{
		// Token: 0x060003A8 RID: 936 RVA: 0x0004359C File Offset: 0x0004179C
		[return: GAttribute17(new byte[]
		{
			2,
			0,
			1,
			1
		})]
		internal IEnumerable<KeyValuePair<object, object>> GetExtensionDataEnumerable(object object_0)
		{
			object obj = this.extensionDataMember.func(object_0);
			if (obj == null)
			{
				return null;
			}
			return (IEnumerable<KeyValuePair<object, object>>)this.enumerableConstructor(new object[]
			{
				obj
			});
		}

		// Token: 0x04000383 RID: 899
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public GDelegate46<object> enumerableConstructor;

		// Token: 0x04000384 RID: 900
		[GAttribute17(0)]
		public GClass54.GClass64 extensionDataMember;
	}

	// Token: 0x020000A1 RID: 161
	public sealed class GClass63
	{
		// Token: 0x060003AA RID: 938 RVA: 0x00007C9A File Offset: 0x00005E9A
		internal bool IsSpecified(object object_0)
		{
			return (bool)this.func(object_0);
		}

		// Token: 0x04000385 RID: 901
		[GAttribute17(new byte[]
		{
			0,
			1,
			1
		})]
		public Func<object, object> func;
	}

	// Token: 0x020000A2 RID: 162
	public sealed class GClass64
	{
		// Token: 0x04000386 RID: 902
		[GAttribute17(new byte[]
		{
			0,
			1,
			2
		})]
		public Func<object, object> func;

		// Token: 0x04000387 RID: 903
		[GAttribute17(0)]
		public MemberInfo memberInfo;
	}

	// Token: 0x020000A3 RID: 163
	public sealed class GClass65
	{
		// Token: 0x060003AD RID: 941 RVA: 0x00007CAD File Offset: 0x00005EAD
		internal string ResolveName(string string_0)
		{
			return this.namingStrategy.GetDictionaryKey(string_0);
		}

		// Token: 0x04000388 RID: 904
		[GAttribute17(0)]
		public GClass254 namingStrategy;
	}

	// Token: 0x020000A4 RID: 164
	public sealed class GClass66
	{
		// Token: 0x060003AF RID: 943 RVA: 0x00007CBB File Offset: 0x00005EBB
		internal string ResolveName(string string_0)
		{
			return this.namingStrategy.GetDictionaryKey(string_0);
		}

		// Token: 0x04000389 RID: 905
		[GAttribute17(0)]
		public GClass254 namingStrategy;
	}

	// Token: 0x020000A5 RID: 165
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x0400038A RID: 906
		public static Func<MemberInfo, bool> <0>__Method13121;

		// Token: 0x0400038B RID: 907
		public static GDelegate45 <1>__ThrowUnableToSerialize;
	}
}
