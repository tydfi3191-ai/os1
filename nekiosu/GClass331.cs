using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

// Token: 0x0200024E RID: 590
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass331
{
	// Token: 0x06001206 RID: 4614 RVA: 0x00011E01 File Offset: 0x00010001
	public static IEnumerable<string> GetDynamicMemberNames(this IDynamicMetaObjectProvider idynamicMetaObjectProvider_0)
	{
		return idynamicMetaObjectProvider_0.GetMetaObject(Expression.Constant(idynamicMetaObjectProvider_0)).GetDynamicMemberNames();
	}

	// Token: 0x0200024F RID: 591
	[GAttribute17(0)]
	public static class GClass332
	{
		// Token: 0x06001207 RID: 4615 RVA: 0x0006F198 File Offset: 0x0006D398
		private static void EnsureInitialized()
		{
			if (!GClass331.GClass332.isInitialized)
			{
				if (Type.GetType("Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", false) == null)
				{
					throw new InvalidOperationException("Could not resolve type '{0}'. You may need to add a reference to Microsoft.CSharp.dll to work with dynamic types.".Method6825(CultureInfo.InvariantCulture, "Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"));
				}
				GClass331.GClass332.getMemberArgumentInfos = GClass331.GClass332.CreateArgumentInfos(new int[1]);
				GClass331.GClass332.setMemberArgumentInfos = GClass331.GClass332.CreateArgumentInfos(new int[]
				{
					0,
					3
				});
				GClass331.GClass332.LoadBinderFactories();
				GClass331.GClass332.isInitialized = true;
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x0006F208 File Offset: 0x0006D408
		private static object CreateArgumentInfos(int[] int_0)
		{
			Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
			Type type2 = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfoFlags, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
			Array array = Array.CreateInstance(type, int_0.Length);
			for (int i = 0; i < int_0.Length; i++)
			{
				MethodBase method = type.GetMethod("Create", new Type[]
				{
					type2,
					typeof(string)
				});
				object obj = null;
				object[] array2 = new object[2];
				array2[0] = 0;
				object value = method.Invoke(obj, array2);
				array.SetValue(value, i);
			}
			return array;
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x0006F288 File Offset: 0x0006D488
		private static void LoadBinderFactories()
		{
			Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
			Type type2 = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpBinderFlags, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
			Type type3 = Type.GetType("Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", true);
			Type type4 = typeof(IEnumerable<>).MakeGenericType(new Type[]
			{
				type
			});
			MethodInfo method = type3.GetMethod("GetMember", new Type[]
			{
				type2,
				typeof(string),
				typeof(Type),
				type4
			});
			GClass331.GClass332.getMemberBinderFactory = GClass259.GetReflectionDelegateFactory().Method9975<object>(method);
			MethodInfo method2 = type3.GetMethod("SetMember", new Type[]
			{
				type2,
				typeof(string),
				typeof(Type),
				type4
			});
			GClass331.GClass332.setMemberBinderFactory = GClass259.GetReflectionDelegateFactory().Method9975<object>(method2);
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x00011E14 File Offset: 0x00010014
		public static CallSiteBinder CreateGetMemberBinder(string string_0, Type type_0)
		{
			GClass331.GClass332.EnsureInitialized();
			return (CallSiteBinder)GClass331.GClass332.getMemberBinderFactory(null, new object[]
			{
				0,
				string_0,
				type_0,
				GClass331.GClass332.getMemberArgumentInfos
			});
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00011E4A File Offset: 0x0001004A
		public static CallSiteBinder CreateSetMemberBinder(string string_0, Type type_0)
		{
			GClass331.GClass332.EnsureInitialized();
			return (CallSiteBinder)GClass331.GClass332.setMemberBinderFactory(null, new object[]
			{
				0,
				string_0,
				type_0,
				GClass331.GClass332.setMemberArgumentInfos
			});
		}

		// Token: 0x040008D6 RID: 2262
		[GAttribute17(2)]
		private static object getMemberArgumentInfos;

		// Token: 0x040008D7 RID: 2263
		[GAttribute17(2)]
		private static object setMemberArgumentInfos;

		// Token: 0x040008D8 RID: 2264
		[GAttribute17(2)]
		private static GDelegate44<object, object> getMemberBinderFactory;

		// Token: 0x040008D9 RID: 2265
		[GAttribute17(2)]
		private static GDelegate44<object, object> setMemberBinderFactory;

		// Token: 0x040008DA RID: 2266
		private static bool isInitialized;
	}
}
