using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

// Token: 0x02000166 RID: 358
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass171
{
	// Token: 0x1700009A RID: 154
	// (get) Token: 0x06000C2A RID: 3114 RVA: 0x0000DE9A File Offset: 0x0000C09A
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public GDelegate46<object> RecoveredType10456129
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this._recoveredType10456127;
		}
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x0000DEA2 File Offset: 0x0000C0A2
	private GClass171([GAttribute17(new byte[]
	{
		2,
		1
	})] GDelegate46<object> gdelegate46_0)
	{
		this.iDictionary = new Dictionary<string, GClass216>();
		this._recoveredType10456127 = gdelegate46_0;
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x0000DEBC File Offset: 0x0000C0BC
	public IDictionary<string, GClass216> GetIDictionary6128_7911()
	{
		return this.iDictionary;
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x0000DEC4 File Offset: 0x0000C0C4
	[return: GAttribute17(2)]
	public object Method7912(object object_0, string string_0)
	{
		return this.GetIDictionary6128_7911()[string_0].Func8083(object_0);
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x0000DEDD File Offset: 0x0000C0DD
	public void Method7913(object object_0, string string_0, [GAttribute17(2)] object object_1)
	{
		this.GetIDictionary6128_7911()[string_0].Action8084(object_0, object_1);
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x0000DEF7 File Offset: 0x0000C0F7
	public Type Method7914(string string_0)
	{
		return this.GetIDictionary6128_7911()[string_0].GetType8080_10336();
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x0000DF0A File Offset: 0x0000C10A
	public static GClass171 Method7915(Type type_0, string[] string_0)
	{
		return GClass171.Method7915(type_0, null, string_0);
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x0005D56C File Offset: 0x0005B76C
	public static GClass171 Method7915(Type type_0, [GAttribute17(2)] MethodBase methodBase_0, string[] string_0)
	{
		GClass155 reflectionDelegateFactory = GClass259.GetReflectionDelegateFactory();
		GDelegate46<object> gdelegate46_ = null;
		if (methodBase_0 != null)
		{
			gdelegate46_ = reflectionDelegateFactory.Method9974(methodBase_0);
		}
		else if (GClass279.HasDefaultConstructor(type_0, false))
		{
			gdelegate46_ = new GDelegate46<object>(new GClass171.GClass173
			{
				func = reflectionDelegateFactory.Method9977<object>(type_0)
			}.Method7909);
		}
		GClass171 gclass = new GClass171(gdelegate46_);
		int i = 0;
		while (i < string_0.Length)
		{
			string text = string_0[i];
			MemberInfo[] member = type_0.GetMember(text, BindingFlags.Instance | BindingFlags.Public);
			if (member.Length != 1)
			{
				throw new ArgumentException("Expected a single member with the name '{0}'.".Method6825(CultureInfo.InvariantCulture, text));
			}
			MemberInfo memberInfo = member.Single<MemberInfo>();
			GClass216 gclass2 = new GClass216();
			MemberTypes memberTypes = memberInfo.Method6702();
			if (memberTypes == MemberTypes.Field)
			{
				goto IL_152;
			}
			if (memberTypes != MemberTypes.Method)
			{
				if (memberTypes == MemberTypes.Property)
				{
					goto IL_152;
				}
				throw new ArgumentException("Unexpected member type '{0}' for member '{1}'.".Method6825(CultureInfo.InvariantCulture, memberInfo.Method6702(), memberInfo.Name));
			}
			else
			{
				MethodInfo methodInfo = (MethodInfo)memberInfo;
				if (methodInfo.IsPublic)
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == 0 && methodInfo.ReturnType != typeof(void))
					{
						gclass2.Func8083 = new Func<object, object>(new GClass171.GClass174
						{
							_recoveredType06226126 = reflectionDelegateFactory.Method9975<object>(methodInfo)
						}.Method7910);
					}
					else if (parameters.Length == 1 && methodInfo.ReturnType == typeof(void))
					{
						gclass2.Action8084 = new Action<object, object>(new GClass171.GClass172
						{
							_recoveredType06226124 = reflectionDelegateFactory.Method9975<object>(methodInfo)
						}.Method7908);
					}
				}
			}
			IL_185:
			gclass2.SetType8080_10337(GClass279.GetMemberUnderlyingType(memberInfo));
			gclass.GetIDictionary6128_7911()[text] = gclass2;
			i++;
			continue;
			IL_152:
			if (GClass279.CanReadMemberValue(memberInfo, false))
			{
				gclass2.Func8083 = reflectionDelegateFactory.Method99792<object>(memberInfo);
			}
			if (GClass279.CanSetMemberValue(memberInfo, false, false))
			{
				gclass2.Action8084 = reflectionDelegateFactory.Method99832<object>(memberInfo);
				goto IL_185;
			}
			goto IL_185;
		}
		return gclass;
	}

	// Token: 0x040005F7 RID: 1527
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private readonly GDelegate46<object> _recoveredType10456127;

	// Token: 0x040005F8 RID: 1528
	private readonly IDictionary<string, GClass216> iDictionary;

	// Token: 0x02000167 RID: 359
	public sealed class GClass172
	{
		// Token: 0x06000C32 RID: 3122 RVA: 0x0000DF14 File Offset: 0x0000C114
		internal void Method7908(object object_0, [GAttribute17(2)] object object_1)
		{
			this._recoveredType06226124(object_0, new object[]
			{
				object_1
			});
		}

		// Token: 0x040005F9 RID: 1529
		[GAttribute17(new byte[]
		{
			0,
			1,
			2
		})]
		public GDelegate44<object, object> _recoveredType06226124;
	}

	// Token: 0x02000168 RID: 360
	public sealed class GClass173
	{
		// Token: 0x06000C34 RID: 3124 RVA: 0x0000DF2D File Offset: 0x0000C12D
		internal object Method7909([GAttribute17(new byte[]
		{
			1,
			2
		})] object[] object_0)
		{
			return this.func();
		}

		// Token: 0x040005FA RID: 1530
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public Func<object> func;
	}

	// Token: 0x02000169 RID: 361
	public sealed class GClass174
	{
		// Token: 0x06000C36 RID: 3126 RVA: 0x0000DF3A File Offset: 0x0000C13A
		[return: GAttribute17(2)]
		internal object Method7910(object object_0)
		{
			return this._recoveredType06226126(object_0, Array.Empty<object>());
		}

		// Token: 0x040005FB RID: 1531
		[GAttribute17(new byte[]
		{
			0,
			1,
			2
		})]
		public GDelegate44<object, object> _recoveredType06226126;
	}
}
