using System;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;

// Token: 0x02000191 RID: 401
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass158 : GClass155
{
	// Token: 0x06000D0C RID: 3340 RVA: 0x0000E66D File Offset: 0x0000C86D
	internal static GClass158 GetRecoveredType17897850_9972()
	{
		return GClass158._recoveredType17897850;
	}

	// Token: 0x06000D0D RID: 3341 RVA: 0x0000E674 File Offset: 0x0000C874
	private static DynamicMethod Method9973(string string_0, [GAttribute17(2)] Type type_0, Type[] type_1, Type type_2)
	{
		if (type_2.Method6704())
		{
			return new DynamicMethod(string_0, type_0, type_1, type_2.Module, true);
		}
		return new DynamicMethod(string_0, type_0, type_1, type_2, true);
	}

	// Token: 0x06000D0E RID: 3342 RVA: 0x0005EA08 File Offset: 0x0005CC08
	public override GDelegate46<object> Method9974(MethodBase methodBase_0)
	{
		DynamicMethod dynamicMethod = GClass158.Method9973(methodBase_0.ToString(), typeof(object), new Type[]
		{
			typeof(object[])
		}, methodBase_0.DeclaringType);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		this.Method9976(methodBase_0, ilgenerator, 0);
		return (GDelegate46<object>)dynamicMethod.CreateDelegate(typeof(GDelegate46<object>));
	}

	// Token: 0x06000D0F RID: 3343 RVA: 0x0005EA68 File Offset: 0x0005CC68
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override GDelegate44<T, object> Method9975<[GAttribute17(2)] T>(MethodBase methodBase_0)
	{
		DynamicMethod dynamicMethod = GClass158.Method9973(methodBase_0.ToString(), typeof(object), new Type[]
		{
			typeof(object),
			typeof(object[])
		}, methodBase_0.DeclaringType);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		this.Method9976(methodBase_0, ilgenerator, 1);
		return (GDelegate44<T, object>)dynamicMethod.CreateDelegate(typeof(GDelegate44<T, object>));
	}

	// Token: 0x06000D10 RID: 3344 RVA: 0x0005EAD4 File Offset: 0x0005CCD4
	private void Method9976(MethodBase methodBase_0, ILGenerator ilgenerator_0, int int_0)
	{
		ParameterInfo[] parameters = methodBase_0.GetParameters();
		Label label = ilgenerator_0.DefineLabel();
		ilgenerator_0.Emit(OpCodes.Ldarg, int_0);
		ilgenerator_0.Emit(OpCodes.Ldlen);
		ilgenerator_0.Emit(OpCodes.Ldc_I4, parameters.Length);
		ilgenerator_0.Emit(OpCodes.Beq, label);
		ilgenerator_0.Emit(OpCodes.Newobj, typeof(TargetParameterCountException).GetConstructor(GClass279.typeArray));
		ilgenerator_0.Emit(OpCodes.Throw);
		ilgenerator_0.MarkLabel(label);
		if (!methodBase_0.IsConstructor && !methodBase_0.IsStatic)
		{
			ilgenerator_0.PushInstance(methodBase_0.DeclaringType);
		}
		LocalBuilder local = ilgenerator_0.DeclareLocal(typeof(IConvertible));
		LocalBuilder local2 = ilgenerator_0.DeclareLocal(typeof(object));
		OpCode opcode = (parameters.Length < 256) ? OpCodes.Ldloca_S : OpCodes.Ldloca;
		OpCode opcode2 = (parameters.Length < 256) ? OpCodes.Ldloc_S : OpCodes.Ldloc;
		for (int i = 0; i < parameters.Length; i++)
		{
			ParameterInfo parameterInfo = parameters[i];
			Type type = parameterInfo.ParameterType;
			if (type.IsByRef)
			{
				type = type.GetElementType();
				LocalBuilder local3 = ilgenerator_0.DeclareLocal(type);
				if (!parameterInfo.IsOut)
				{
					ilgenerator_0.PushArrayInstance(int_0, i);
					if (type.Method6714())
					{
						Label label2 = ilgenerator_0.DefineLabel();
						Label label3 = ilgenerator_0.DefineLabel();
						ilgenerator_0.Emit(OpCodes.Brtrue_S, label2);
						ilgenerator_0.Emit(opcode, local3);
						ilgenerator_0.Emit(OpCodes.Initobj, type);
						ilgenerator_0.Emit(OpCodes.Br_S, label3);
						ilgenerator_0.MarkLabel(label2);
						ilgenerator_0.PushArrayInstance(int_0, i);
						ilgenerator_0.UnboxIfNeeded(type);
						ilgenerator_0.Emit(OpCodes.Stloc_S, local3);
						ilgenerator_0.MarkLabel(label3);
					}
					else
					{
						ilgenerator_0.UnboxIfNeeded(type);
						ilgenerator_0.Emit(OpCodes.Stloc_S, local3);
					}
				}
				ilgenerator_0.Emit(opcode, local3);
			}
			else if (type.Method6714())
			{
				ilgenerator_0.PushArrayInstance(int_0, i);
				ilgenerator_0.Emit(OpCodes.Stloc_S, local2);
				Label label4 = ilgenerator_0.DefineLabel();
				Label label5 = ilgenerator_0.DefineLabel();
				ilgenerator_0.Emit(OpCodes.Ldloc_S, local2);
				ilgenerator_0.Emit(OpCodes.Brtrue_S, label4);
				LocalBuilder local4 = ilgenerator_0.DeclareLocal(type);
				ilgenerator_0.Emit(opcode, local4);
				ilgenerator_0.Emit(OpCodes.Initobj, type);
				ilgenerator_0.Emit(opcode2, local4);
				ilgenerator_0.Emit(OpCodes.Br_S, label5);
				ilgenerator_0.MarkLabel(label4);
				if (type.Method6715())
				{
					MethodInfo method = typeof(IConvertible).GetMethod("To" + type.Name, new Type[]
					{
						typeof(IFormatProvider)
					});
					if (method != null)
					{
						Label label6 = ilgenerator_0.DefineLabel();
						ilgenerator_0.Emit(OpCodes.Ldloc_S, local2);
						ilgenerator_0.Emit(OpCodes.Isinst, type);
						ilgenerator_0.Emit(OpCodes.Brtrue_S, label6);
						ilgenerator_0.Emit(OpCodes.Ldloc_S, local2);
						ilgenerator_0.Emit(OpCodes.Isinst, typeof(IConvertible));
						ilgenerator_0.Emit(OpCodes.Stloc_S, local);
						ilgenerator_0.Emit(OpCodes.Ldloc_S, local);
						ilgenerator_0.Emit(OpCodes.Brfalse_S, label6);
						ilgenerator_0.Emit(OpCodes.Ldloc_S, local);
						ilgenerator_0.Emit(OpCodes.Ldnull);
						ilgenerator_0.Emit(OpCodes.Callvirt, method);
						ilgenerator_0.Emit(OpCodes.Br_S, label5);
						ilgenerator_0.MarkLabel(label6);
					}
				}
				ilgenerator_0.Emit(OpCodes.Ldloc_S, local2);
				ilgenerator_0.UnboxIfNeeded(type);
				ilgenerator_0.MarkLabel(label5);
			}
			else
			{
				ilgenerator_0.PushArrayInstance(int_0, i);
				ilgenerator_0.UnboxIfNeeded(type);
			}
		}
		if (methodBase_0.IsConstructor)
		{
			ilgenerator_0.Emit(OpCodes.Newobj, (ConstructorInfo)methodBase_0);
		}
		else
		{
			ilgenerator_0.CallMethod((MethodInfo)methodBase_0);
		}
		Type type2 = methodBase_0.IsConstructor ? methodBase_0.DeclaringType : ((MethodInfo)methodBase_0).ReturnType;
		if (type2 != typeof(void))
		{
			ilgenerator_0.BoxIfNeeded(type2);
		}
		else
		{
			ilgenerator_0.Emit(OpCodes.Ldnull);
		}
		ilgenerator_0.Return();
	}

	// Token: 0x06000D11 RID: 3345 RVA: 0x0005EEE0 File Offset: 0x0005D0E0
	public override Func<T> Method9977<[GAttribute17(2)] T>(Type type_0)
	{
		DynamicMethod dynamicMethod = GClass158.Method9973("Create" + type_0.FullName, typeof(T), GClass279.typeArray, type_0);
		dynamicMethod.InitLocals = true;
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		this.Method9978(type_0, ilgenerator, typeof(T));
		return (Func<T>)dynamicMethod.CreateDelegate(typeof(Func<T>));
	}

	// Token: 0x06000D12 RID: 3346 RVA: 0x0005EF48 File Offset: 0x0005D148
	private void Method9978(Type type_0, ILGenerator ilgenerator_0, Type type_1)
	{
		if (type_0.Method6714())
		{
			ilgenerator_0.DeclareLocal(type_0);
			ilgenerator_0.Emit(OpCodes.Ldloc_0);
			if (type_0 != type_1)
			{
				ilgenerator_0.Emit(OpCodes.Box, type_0);
			}
		}
		else
		{
			ConstructorInfo constructor = type_0.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, GClass279.typeArray, null);
			if (constructor == null)
			{
				throw new ArgumentException("Could not get constructor for {0}.".Method6825(CultureInfo.InvariantCulture, type_0));
			}
			ilgenerator_0.Emit(OpCodes.Newobj, constructor);
		}
		ilgenerator_0.Return();
	}

	// Token: 0x06000D13 RID: 3347 RVA: 0x0005EFC8 File Offset: 0x0005D1C8
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Func<T, object> Method99792<[GAttribute17(2)] T>(PropertyInfo propertyInfo_0)
	{
		DynamicMethod dynamicMethod = GClass158.Method9973("Get" + propertyInfo_0.Name, typeof(object), new Type[]
		{
			typeof(T)
		}, propertyInfo_0.DeclaringType);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		this.Method9980(propertyInfo_0, ilgenerator);
		return (Func<T, object>)dynamicMethod.CreateDelegate(typeof(Func<T, object>));
	}

	// Token: 0x06000D14 RID: 3348 RVA: 0x0005F030 File Offset: 0x0005D230
	private void Method9980(PropertyInfo propertyInfo_0, ILGenerator ilgenerator_0)
	{
		MethodInfo getMethod = propertyInfo_0.GetGetMethod(true);
		if (getMethod == null)
		{
			throw new ArgumentException("Property '{0}' does not have a getter.".Method6825(CultureInfo.InvariantCulture, propertyInfo_0.Name));
		}
		if (!getMethod.IsStatic)
		{
			ilgenerator_0.PushInstance(propertyInfo_0.DeclaringType);
		}
		ilgenerator_0.CallMethod(getMethod);
		ilgenerator_0.BoxIfNeeded(propertyInfo_0.PropertyType);
		ilgenerator_0.Return();
	}

	// Token: 0x06000D15 RID: 3349 RVA: 0x0005F098 File Offset: 0x0005D298
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Func<T, object> Method99792<[GAttribute17(2)] T>(FieldInfo fieldInfo_0)
	{
		if (fieldInfo_0.IsLiteral)
		{
			return new Func<T, object>(new GClass158.GClass201<T>
			{
				_value7849 = fieldInfo_0.GetValue(null)
			}.GetValue7849_9971);
		}
		DynamicMethod dynamicMethod = GClass158.Method9973("Get" + fieldInfo_0.Name, typeof(T), new Type[]
		{
			typeof(object)
		}, fieldInfo_0.DeclaringType);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		this.Method9982(fieldInfo_0, ilgenerator);
		return (Func<T, object>)dynamicMethod.CreateDelegate(typeof(Func<T, object>));
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x0005F128 File Offset: 0x0005D328
	private void Method9982(FieldInfo fieldInfo_0, ILGenerator ilgenerator_0)
	{
		if (!fieldInfo_0.IsStatic)
		{
			ilgenerator_0.PushInstance(fieldInfo_0.DeclaringType);
			ilgenerator_0.Emit(OpCodes.Ldfld, fieldInfo_0);
		}
		else
		{
			ilgenerator_0.Emit(OpCodes.Ldsfld, fieldInfo_0);
		}
		ilgenerator_0.BoxIfNeeded(fieldInfo_0.FieldType);
		ilgenerator_0.Return();
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x0005F178 File Offset: 0x0005D378
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Action<T, object> Method99832<[GAttribute17(2)] T>(FieldInfo fieldInfo_0)
	{
		DynamicMethod dynamicMethod = GClass158.Method9973("Set" + fieldInfo_0.Name, null, new Type[]
		{
			typeof(T),
			typeof(object)
		}, fieldInfo_0.DeclaringType);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		GClass158.Method9984(fieldInfo_0, ilgenerator);
		return (Action<T, object>)dynamicMethod.CreateDelegate(typeof(Action<T, object>));
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x0005F1E4 File Offset: 0x0005D3E4
	internal static void Method9984(FieldInfo fieldInfo_0, ILGenerator ilgenerator_0)
	{
		if (!fieldInfo_0.IsStatic)
		{
			ilgenerator_0.PushInstance(fieldInfo_0.DeclaringType);
		}
		ilgenerator_0.Emit(OpCodes.Ldarg_1);
		ilgenerator_0.UnboxIfNeeded(fieldInfo_0.FieldType);
		if (!fieldInfo_0.IsStatic)
		{
			ilgenerator_0.Emit(OpCodes.Stfld, fieldInfo_0);
		}
		else
		{
			ilgenerator_0.Emit(OpCodes.Stsfld, fieldInfo_0);
		}
		ilgenerator_0.Return();
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x0005F244 File Offset: 0x0005D444
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Action<T, object> Method99832<[GAttribute17(2)] T>(PropertyInfo propertyInfo_0)
	{
		DynamicMethod dynamicMethod = GClass158.Method9973("Set" + propertyInfo_0.Name, null, new Type[]
		{
			typeof(T),
			typeof(object)
		}, propertyInfo_0.DeclaringType);
		ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
		GClass158.Method9986(propertyInfo_0, ilgenerator);
		return (Action<T, object>)dynamicMethod.CreateDelegate(typeof(Action<T, object>));
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x0005F2B0 File Offset: 0x0005D4B0
	internal static void Method9986(PropertyInfo propertyInfo_0, ILGenerator ilgenerator_0)
	{
		MethodInfo setMethod = propertyInfo_0.GetSetMethod(true);
		if (!setMethod.IsStatic)
		{
			ilgenerator_0.PushInstance(propertyInfo_0.DeclaringType);
		}
		ilgenerator_0.Emit(OpCodes.Ldarg_1);
		ilgenerator_0.UnboxIfNeeded(propertyInfo_0.PropertyType);
		ilgenerator_0.CallMethod(setMethod);
		ilgenerator_0.Return();
	}

	// Token: 0x04000662 RID: 1634
	private static readonly GClass158 _recoveredType17897850 = new GClass158();

	// Token: 0x02000192 RID: 402
	public sealed class GClass201<TItem>
	{
		// Token: 0x06000D1D RID: 3357 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		[GAttribute18(0)]
		[return: GAttribute17(2)]
		internal object GetValue7849_9971(TItem gparam_0)
		{
			return this._value7849;
		}

		// Token: 0x04000663 RID: 1635
		[GAttribute17(0)]
		public object _value7849;
	}
}
