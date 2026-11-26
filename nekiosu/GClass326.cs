using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

// Token: 0x02000248 RID: 584
[GAttribute17(0)]
[GAttribute18(1)]
public static class GClass326
{
	// Token: 0x060011F0 RID: 4592 RVA: 0x0006EDC8 File Offset: 0x0006CFC8
	internal static bool Method7896(Type type_0, Type type_1, [GAttribute16(true)] [GAttribute17(2)] out Type type_2, [GAttribute16(true)] [GAttribute17(new byte[]
	{
		2,
		1
	})] out GDelegate46<object> gdelegate46_0)
	{
		if (type_0.Method6705())
		{
			GClass326.GClass327 gclass = new GClass326.GClass327();
			Type genericTypeDefinition = type_0.GetGenericTypeDefinition();
			gclass.text = genericTypeDefinition.FullName;
			GClass326.GClass329 gclass2 = GClass326.iList.FirstOrDefault(new Func<GClass326.GClass329, bool>(gclass.Method7886));
			if (gclass2 != null)
			{
				Type type = genericTypeDefinition.Method6708().GetType(gclass2.GetText6106_7891());
				Type type2 = genericTypeDefinition.Method6708().GetType(gclass2.GetText6107_7893());
				if (type != null && type2 != null)
				{
					MethodInfo methodInfo = type2.GetMethods().FirstOrDefault((MethodInfo methodInfo_0) => methodInfo_0.Name == "CreateRange" && methodInfo_0.GetParameters().Length == 1);
					if (methodInfo != null)
					{
						type_2 = type.MakeGenericType(new Type[]
						{
							type_1
						});
						MethodInfo methodBase_ = methodInfo.MakeGenericMethod(new Type[]
						{
							type_1
						});
						gdelegate46_0 = GClass259.GetReflectionDelegateFactory().Method9974(methodBase_);
						return true;
					}
				}
			}
		}
		type_2 = null;
		gdelegate46_0 = null;
		return false;
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x0006EEC4 File Offset: 0x0006D0C4
	internal static bool Method7897(Type type_0, Type type_1, Type type_2, [GAttribute17(2)] [GAttribute16(true)] out Type type_3, [GAttribute16(true)] [GAttribute17(new byte[]
	{
		2,
		1
	})] out GDelegate46<object> gdelegate46_0)
	{
		if (type_0.Method6705())
		{
			GClass326.GClass330 gclass = new GClass326.GClass330();
			Type genericTypeDefinition = type_0.GetGenericTypeDefinition();
			gclass.text = genericTypeDefinition.FullName;
			GClass326.GClass329 gclass2 = GClass326.iList2.FirstOrDefault(new Func<GClass326.GClass329, bool>(gclass.Method7895));
			if (gclass2 != null)
			{
				Type type = genericTypeDefinition.Method6708().GetType(gclass2.GetText6106_7891());
				Type type2 = genericTypeDefinition.Method6708().GetType(gclass2.GetText6107_7893());
				if (type != null && type2 != null)
				{
					MethodInfo methodInfo = type2.GetMethods().FirstOrDefault(delegate(MethodInfo methodInfo_0)
					{
						ParameterInfo[] parameters = methodInfo_0.GetParameters();
						return methodInfo_0.Name == "CreateRange" && parameters.Length == 1 && parameters[0].ParameterType.Method6705() && parameters[0].ParameterType.GetGenericTypeDefinition() == typeof(IEnumerable<>);
					});
					if (methodInfo != null)
					{
						type_3 = type.MakeGenericType(new Type[]
						{
							type_1,
							type_2
						});
						MethodInfo methodBase_ = methodInfo.MakeGenericMethod(new Type[]
						{
							type_1,
							type_2
						});
						gdelegate46_0 = GClass259.GetReflectionDelegateFactory().Method9974(methodBase_);
						return true;
					}
				}
			}
		}
		type_3 = null;
		gdelegate46_0 = null;
		return false;
	}

	// Token: 0x040008C9 RID: 2249
	private static readonly IList<GClass326.GClass329> iList = new List<GClass326.GClass329>
	{
		new GClass326.GClass329("System.Collections.Immutable.IImmutableList`1", "System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableList"),
		new GClass326.GClass329("System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableList"),
		new GClass326.GClass329("System.Collections.Immutable.IImmutableQueue`1", "System.Collections.Immutable.ImmutableQueue`1", "System.Collections.Immutable.ImmutableQueue"),
		new GClass326.GClass329("System.Collections.Immutable.ImmutableQueue`1", "System.Collections.Immutable.ImmutableQueue`1", "System.Collections.Immutable.ImmutableQueue"),
		new GClass326.GClass329("System.Collections.Immutable.IImmutableStack`1", "System.Collections.Immutable.ImmutableStack`1", "System.Collections.Immutable.ImmutableStack"),
		new GClass326.GClass329("System.Collections.Immutable.ImmutableStack`1", "System.Collections.Immutable.ImmutableStack`1", "System.Collections.Immutable.ImmutableStack"),
		new GClass326.GClass329("System.Collections.Immutable.IImmutableSet`1", "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableHashSet"),
		new GClass326.GClass329("System.Collections.Immutable.ImmutableSortedSet`1", "System.Collections.Immutable.ImmutableSortedSet`1", "System.Collections.Immutable.ImmutableSortedSet"),
		new GClass326.GClass329("System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableHashSet"),
		new GClass326.GClass329("System.Collections.Immutable.ImmutableArray`1", "System.Collections.Immutable.ImmutableArray`1", "System.Collections.Immutable.ImmutableArray")
	};

	// Token: 0x040008CA RID: 2250
	private static readonly IList<GClass326.GClass329> iList2 = new List<GClass326.GClass329>
	{
		new GClass326.GClass329("System.Collections.Immutable.IImmutableDictionary`2", "System.Collections.Immutable.ImmutableDictionary`2", "System.Collections.Immutable.ImmutableDictionary"),
		new GClass326.GClass329("System.Collections.Immutable.ImmutableSortedDictionary`2", "System.Collections.Immutable.ImmutableSortedDictionary`2", "System.Collections.Immutable.ImmutableSortedDictionary"),
		new GClass326.GClass329("System.Collections.Immutable.ImmutableDictionary`2", "System.Collections.Immutable.ImmutableDictionary`2", "System.Collections.Immutable.ImmutableDictionary")
	};

	// Token: 0x02000249 RID: 585
	public sealed class GClass327
	{
		// Token: 0x060011F3 RID: 4595 RVA: 0x00011D52 File Offset: 0x0000FF52
		[GAttribute18(0)]
		internal bool Method7886(GClass326.GClass329 gclass329_0)
		{
			return gclass329_0.GetText6105_7889() == this.text;
		}

		// Token: 0x040008CB RID: 2251
		[GAttribute17(0)]
		public string text;
	}

	// Token: 0x0200024A RID: 586
	[Serializable]
	public sealed class GClass328
	{
		// Token: 0x060011F5 RID: 4597 RVA: 0x00011D65 File Offset: 0x0000FF65
		[GAttribute18(0)]
		internal bool Method7887(MethodInfo methodInfo_0)
		{
			return methodInfo_0.Name == "CreateRange" && methodInfo_0.GetParameters().Length == 1;
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x0006F13C File Offset: 0x0006D33C
		[GAttribute18(0)]
		internal bool Method7888(MethodInfo methodInfo_0)
		{
			ParameterInfo[] parameters = methodInfo_0.GetParameters();
			return methodInfo_0.Name == "CreateRange" && parameters.Length == 1 && parameters[0].ParameterType.Method6705() && parameters[0].ParameterType.GetGenericTypeDefinition() == typeof(IEnumerable<>);
		}

		// Token: 0x040008CC RID: 2252
		[GAttribute17(0)]
		public static readonly GClass326.GClass328 instance = new GClass326.GClass328();

		// Token: 0x040008CD RID: 2253
		[GAttribute17(0)]
		public static Func<MethodInfo, bool> func;

		// Token: 0x040008CE RID: 2254
		[GAttribute17(0)]
		public static Func<MethodInfo, bool> func2;
	}

	// Token: 0x0200024B RID: 587
	[GAttribute17(0)]
	public sealed class GClass329
	{
		// Token: 0x060011F9 RID: 4601 RVA: 0x00011D92 File Offset: 0x0000FF92
		public GClass329(string string_0, string string_1, string string_2)
		{
			this.SetText6105_7890(string_0);
			this.SetText6106_7892(string_1);
			this.SetText6107_7894(string_2);
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x00011DAF File Offset: 0x0000FFAF
		public string GetText6105_7889()
		{
			return this.text4;
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x00011DB7 File Offset: 0x0000FFB7
		public void SetText6105_7890(string string_0)
		{
			this.text4 = string_0;
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		public string GetText6106_7891()
		{
			return this.text5;
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00011DC8 File Offset: 0x0000FFC8
		public void SetText6106_7892(string string_0)
		{
			this.text5 = string_0;
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00011DD1 File Offset: 0x0000FFD1
		public string GetText6107_7893()
		{
			return this.text6;
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x00011DD9 File Offset: 0x0000FFD9
		public void SetText6107_7894(string string_0)
		{
			this.text6 = string_0;
		}

		// Token: 0x040008CF RID: 2255
		private string text4;

		// Token: 0x040008D0 RID: 2256
		private string text5;

		// Token: 0x040008D1 RID: 2257
		private string text6;
	}

	// Token: 0x0200024C RID: 588
	public sealed class GClass330
	{
		// Token: 0x06001200 RID: 4608 RVA: 0x00011DE2 File Offset: 0x0000FFE2
		[GAttribute18(0)]
		internal bool Method7895(GClass326.GClass329 gclass329_0)
		{
			return gclass329_0.GetText6105_7889() == this.text;
		}

		// Token: 0x040008D2 RID: 2258
		[GAttribute17(0)]
		public string text;
	}
}
