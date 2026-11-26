using System;
using System.Reflection;
using System.Reflection.Emit;

// Token: 0x020001FF RID: 511
[GAttribute17(0)]
[GAttribute18(1)]
public static class GClass278
{
	// Token: 0x06001027 RID: 4135 RVA: 0x00010A6F File Offset: 0x0000EC6F
	public static void PushInstance(this ILGenerator ilgenerator_0, Type type_0)
	{
		ilgenerator_0.Emit(OpCodes.Ldarg_0);
		if (type_0.Method6714())
		{
			ilgenerator_0.Emit(OpCodes.Unbox, type_0);
			return;
		}
		ilgenerator_0.Emit(OpCodes.Castclass, type_0);
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x00010A9D File Offset: 0x0000EC9D
	public static void PushArrayInstance(this ILGenerator ilgenerator_0, int int_0, int int_1)
	{
		ilgenerator_0.Emit(OpCodes.Ldarg, int_0);
		ilgenerator_0.Emit(OpCodes.Ldc_I4, int_1);
		ilgenerator_0.Emit(OpCodes.Ldelem_Ref);
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x00010AC2 File Offset: 0x0000ECC2
	public static void BoxIfNeeded(this ILGenerator ilgenerator_0, Type type_0)
	{
		if (type_0.Method6714())
		{
			ilgenerator_0.Emit(OpCodes.Box, type_0);
			return;
		}
		ilgenerator_0.Emit(OpCodes.Castclass, type_0);
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00010AE5 File Offset: 0x0000ECE5
	public static void UnboxIfNeeded(this ILGenerator ilgenerator_0, Type type_0)
	{
		if (type_0.Method6714())
		{
			ilgenerator_0.Emit(OpCodes.Unbox_Any, type_0);
			return;
		}
		ilgenerator_0.Emit(OpCodes.Castclass, type_0);
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x00010B08 File Offset: 0x0000ED08
	public static void CallMethod(this ILGenerator ilgenerator_0, MethodInfo methodInfo_0)
	{
		if (!methodInfo_0.IsFinal && methodInfo_0.IsVirtual)
		{
			ilgenerator_0.Emit(OpCodes.Callvirt, methodInfo_0);
			return;
		}
		ilgenerator_0.Emit(OpCodes.Call, methodInfo_0);
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x00010B33 File Offset: 0x0000ED33
	public static void Return(this ILGenerator ilgenerator_0)
	{
		ilgenerator_0.Emit(OpCodes.Ret);
	}
}
