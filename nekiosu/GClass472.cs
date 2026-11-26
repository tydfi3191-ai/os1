using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x020000C2 RID: 194
[GAttribute18(1)]
[GAttribute17(0)]
[ComVisible(false)]
public sealed class GClass472 : GClass470
{
	// Token: 0x06000517 RID: 1303 RVA: 0x000458A8 File Offset: 0x00043AA8
	private static Type Method9875(Type type_0)
	{
		GDelegate44<object, object> recoveredType = GClass144.GetRecoveredType07893454_4445().RecoveredType06223468;
		object gparam_ = null;
		object[] array = new object[2];
		array[0] = type_0;
		object arg = ((object[])recoveredType(gparam_, array)).First<object>();
		return (Type)GClass144.GetRecoveredType07893454_4445().GetFunc3463_4448()(arg);
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x000458F0 File Offset: 0x00043AF0
	private static GClass472.GClass85 Method9876(Type type_0)
	{
		GDelegate44<object, object> recoveredType = GClass144.GetRecoveredType07893454_4445().RecoveredType06223469;
		object gparam_ = null;
		object[] array = new object[2];
		array[0] = type_0;
		GClass472.GClass85 gclass = new GClass472.GClass85((GClass170)recoveredType(gparam_, array), new List<GClass472.GClass84>());
		GDelegate44<object, object> recoveredType2 = GClass144.GetRecoveredType07893454_4445().RecoveredType06223468;
		object gparam_2 = null;
		object[] array2 = new object[2];
		array2[0] = type_0;
		foreach (object obj in (object[])recoveredType2(gparam_2, array2))
		{
			int int_ = (int)GClass144.GetRecoveredType07893454_4445().GetFunc3465_4452()(obj);
			string string_ = (string)GClass144.GetRecoveredType07893454_4445().GetFunc3464_4450()(obj);
			PropertyInfo[] propertyInfo_ = (PropertyInfo[])GClass144.GetRecoveredType07893454_4445().RecoveredType06223472(obj, Array.Empty<object>());
			GDelegate44<object, object> recoveredType3 = GClass144.GetRecoveredType07893454_4445().RecoveredType06223470;
			object gparam_3 = null;
			object[] array4 = new object[2];
			array4[0] = obj;
			GClass170 gclass170_ = (GClass170)recoveredType3(gparam_3, array4);
			GDelegate44<object, object> recoveredType4 = GClass144.GetRecoveredType07893454_4445().RecoveredType06223471;
			object gparam_4 = null;
			object[] array5 = new object[2];
			array5[0] = obj;
			GClass472.GClass84 item = new GClass472.GClass84(int_, string_, propertyInfo_, gclass170_, (GClass170)recoveredType4(gparam_4, array5));
			gclass.list2.Add(item);
		}
		return gclass;
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x000459F8 File Offset: 0x00043BF8
	public override void WriteJson(GClass92 gclass92_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		GClass472.GClass82 writeJsonClosure = new GClass472.GClass82();
		if (object_0 == null)
		{
			gclass92_0.WriteNull();
			return;
		}
		GClass54 gclass = gclass102_0.Method1759() as GClass54;
		Type gparam_ = GClass472._recoveredType08387755.Method4701(object_0.GetType());
		GClass472.GClass85 gclass2 = GClass472._recoveredType08387754.Method4701(gparam_);
		writeJsonClosure.number = (int)gclass2._recoveredType13377752.Method7766(new object[]
		{
			object_0
		});
		GClass472.GClass84 gclass3 = gclass2.list2.Single((GClass472.GClass84 gclass84_0) => gclass84_0.number2 == writeJsonClosure.number);
		gclass92_0.WriteStartObject();
		gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName("Case") : "Case");
		gclass92_0.WriteValue(gclass3.text2);
		if (gclass3.propertyInfoArray2 != null && gclass3.propertyInfoArray2.Length != 0)
		{
			object[] array = (object[])gclass3._recoveredType13377750.Method7766(new object[]
			{
				object_0
			});
			gclass92_0.WritePropertyName((gclass != null) ? gclass.GetResolvedPropertyName("Fields") : "Fields");
			gclass92_0.WriteStartArray();
			foreach (object object_ in array)
			{
				gclass102_0.Method3848(gclass92_0, object_);
			}
			gclass92_0.WriteEndArray();
		}
		gclass92_0.WriteEndObject();
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x00045B38 File Offset: 0x00043D38
	[return: GAttribute17(2)]
	public override object ReadJson(GClass86 gclass86_0, Type type_0, [GAttribute17(2)] object object_0, GClass102 gclass102_0)
	{
		GClass472.GClass83 readJsonClosure = new GClass472.GClass83();
		if (gclass86_0.GetTokenType() == GEnum108.Null)
		{
			return null;
		}
		GClass472.GClass84 gclass = null;
		readJsonClosure.text = null;
		GClass497 gclass2 = null;
		gclass86_0.Method2843();
		Func<GClass472.GClass84, bool> <>9__0;
		while (gclass86_0.GetTokenType() == GEnum108.PropertyName)
		{
			string text = gclass86_0.GetValue().ToString();
			if (string.Equals(text, "Case", StringComparison.OrdinalIgnoreCase))
			{
				gclass86_0.Method2843();
				GClass472.GClass85 gclass3 = GClass472._recoveredType08387754.Method4701(type_0);
				readJsonClosure.text = gclass86_0.GetValue().ToString();
				IEnumerable<GClass472.GClass84> list = gclass3.list2;
				Func<GClass472.GClass84, bool> predicate;
				if ((predicate = <>9__0) == null)
				{
					predicate = (<>9__0 = ((GClass472.GClass84 gclass84_0) => gclass84_0.text2 == readJsonClosure.text));
				}
				gclass = list.SingleOrDefault(predicate);
				if (gclass == null)
				{
					throw GException3.Method1687(gclass86_0, "No union type found with the name '{0}'.".Method6825(CultureInfo.InvariantCulture, readJsonClosure.text));
				}
			}
			else
			{
				if (!string.Equals(text, "Fields", StringComparison.OrdinalIgnoreCase))
				{
					throw GException3.Method1687(gclass86_0, "Unexpected property '{0}' found when reading union.".Method6825(CultureInfo.InvariantCulture, text));
				}
				gclass86_0.Method2843();
				if (gclass86_0.GetTokenType() != GEnum108.StartArray)
				{
					throw GException3.Method1687(gclass86_0, "Union fields must been an array.");
				}
				gclass2 = (GClass497)GClass495.ReadFrom(gclass86_0);
			}
			gclass86_0.Method2843();
		}
		if (gclass == null)
		{
			throw GException3.Method1687(gclass86_0, "No '{0}' property with union name found.".Method6825(CultureInfo.InvariantCulture, "Case"));
		}
		object[] array = new object[gclass.propertyInfoArray2.Length];
		if (gclass.propertyInfoArray2.Length != 0 && gclass2 == null)
		{
			throw GException3.Method1687(gclass86_0, "No '{0}' property with union fields found.".Method6825(CultureInfo.InvariantCulture, "Fields"));
		}
		if (gclass2 != null)
		{
			if (gclass.propertyInfoArray2.Length != gclass2.Count)
			{
				throw GException3.Method1687(gclass86_0, "The number of field values does not match the number of properties defined by union '{0}'.".Method6825(CultureInfo.InvariantCulture, readJsonClosure.text));
			}
			for (int i = 0; i < gclass2.Count; i++)
			{
				GClass495 gclass4 = gclass2[i];
				PropertyInfo propertyInfo = gclass.propertyInfoArray2[i];
				array[i] = gclass4.ToObject(propertyInfo.PropertyType, gclass102_0);
			}
		}
		object[] object_ = new object[]
		{
			array
		};
		return gclass._recoveredType13377751.Method7766(object_);
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x00045D60 File Offset: 0x00043F60
	public override bool CanConvert(Type type_0)
	{
		if (typeof(IEnumerable).IsAssignableFrom(type_0))
		{
			return false;
		}
		object[] customAttributes = type_0.GetCustomAttributes(true);
		bool flag = false;
		object[] array = customAttributes;
		int i = 0;
		while (i < array.Length)
		{
			Type type = array[i].GetType();
			if (!(type.FullName == "Microsoft.FSharp.Core.CompilationMappingAttribute"))
			{
				i++;
			}
			else
			{
				GClass144.Method4454(type.Method6708());
				flag = true;
				IL_56:
				if (!flag)
				{
					return false;
				}
				GDelegate44<object, object> recoveredType = GClass144.GetRecoveredType07893454_4445().RecoveredType06223467;
				object gparam_ = null;
				object[] array2 = new object[2];
				array2[0] = type_0;
				return (bool)recoveredType(gparam_, array2);
			}
		}
		goto IL_56;
	}

	// Token: 0x04000403 RID: 1027
	private static readonly GClass151<Type, GClass472.GClass85> _recoveredType08387754 = new GClass151<Type, GClass472.GClass85>(delegate(Type type_0)
	{
		GDelegate44<object, object> recoveredType = GClass144.GetRecoveredType07893454_4445().RecoveredType06223469;
		object gparam_ = null;
		object[] array = new object[2];
		array[0] = type_0;
		GClass472.GClass85 gclass = new GClass472.GClass85((GClass170)recoveredType(gparam_, array), new List<GClass472.GClass84>());
		GDelegate44<object, object> recoveredType2 = GClass144.GetRecoveredType07893454_4445().RecoveredType06223468;
		object gparam_2 = null;
		object[] array2 = new object[2];
		array2[0] = type_0;
		foreach (object obj in (object[])recoveredType2(gparam_2, array2))
		{
			int int_ = (int)GClass144.GetRecoveredType07893454_4445().GetFunc3465_4452()(obj);
			string string_ = (string)GClass144.GetRecoveredType07893454_4445().GetFunc3464_4450()(obj);
			PropertyInfo[] propertyInfo_ = (PropertyInfo[])GClass144.GetRecoveredType07893454_4445().RecoveredType06223472(obj, Array.Empty<object>());
			GDelegate44<object, object> recoveredType3 = GClass144.GetRecoveredType07893454_4445().RecoveredType06223470;
			object gparam_3 = null;
			object[] array4 = new object[2];
			array4[0] = obj;
			GClass170 gclass170_ = (GClass170)recoveredType3(gparam_3, array4);
			GDelegate44<object, object> recoveredType4 = GClass144.GetRecoveredType07893454_4445().RecoveredType06223471;
			object gparam_4 = null;
			object[] array5 = new object[2];
			array5[0] = obj;
			GClass472.GClass84 item = new GClass472.GClass84(int_, string_, propertyInfo_, gclass170_, (GClass170)recoveredType4(gparam_4, array5));
			gclass.list2.Add(item);
		}
		return gclass;
	});

	// Token: 0x04000404 RID: 1028
	private static readonly GClass151<Type, Type> _recoveredType08387755 = new GClass151<Type, Type>(new Func<Type, Type>(GClass472.Method9875));

	// Token: 0x020000C3 RID: 195
	public sealed class GClass82
	{
		// Token: 0x0600051E RID: 1310 RVA: 0x00008FED File Offset: 0x000071ED
		[GAttribute18(0)]
		internal bool Method9873(GClass472.GClass84 gclass84_0)
		{
			return gclass84_0.number2 == this.number;
		}

		// Token: 0x04000405 RID: 1029
		public int number;
	}

	// Token: 0x020000C4 RID: 196
	public sealed class GClass83
	{
		// Token: 0x06000520 RID: 1312 RVA: 0x00008FFD File Offset: 0x000071FD
		[GAttribute18(0)]
		internal bool Method9874(GClass472.GClass84 gclass84_0)
		{
			return gclass84_0.text2 == this.text;
		}

		// Token: 0x04000406 RID: 1030
		[GAttribute17(0)]
		public string text;

		// Token: 0x04000407 RID: 1031
		[GAttribute17(0)]
		public Func<GClass472.GClass84, bool> func;
	}

	// Token: 0x020000C5 RID: 197
	[GAttribute17(0)]
	public sealed class GClass84
	{
		// Token: 0x06000522 RID: 1314 RVA: 0x00009010 File Offset: 0x00007210
		public GClass84(int int_0, string string_0, PropertyInfo[] propertyInfo_0, GClass170 gclass170_0, GClass170 gclass170_1)
		{
			this.number2 = int_0;
			this.text2 = string_0;
			this.propertyInfoArray2 = propertyInfo_0;
			this._recoveredType13377750 = gclass170_0;
			this._recoveredType13377751 = gclass170_1;
		}

		// Token: 0x04000408 RID: 1032
		public readonly int number2;

		// Token: 0x04000409 RID: 1033
		public readonly string text2;

		// Token: 0x0400040A RID: 1034
		public readonly PropertyInfo[] propertyInfoArray2;

		// Token: 0x0400040B RID: 1035
		public readonly GClass170 _recoveredType13377750;

		// Token: 0x0400040C RID: 1036
		public readonly GClass170 _recoveredType13377751;
	}

	// Token: 0x020000C6 RID: 198
	[GAttribute17(0)]
	public sealed class GClass85
	{
		// Token: 0x06000523 RID: 1315 RVA: 0x0000903D File Offset: 0x0000723D
		public GClass85(GClass170 gclass170_0, List<GClass472.GClass84> list_0)
		{
			this._recoveredType13377752 = gclass170_0;
			this.list2 = list_0;
		}

		// Token: 0x0400040D RID: 1037
		public readonly GClass170 _recoveredType13377752;

		// Token: 0x0400040E RID: 1038
		public readonly List<GClass472.GClass84> list2;
	}
}
