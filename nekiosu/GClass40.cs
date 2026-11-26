using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

// Token: 0x02000089 RID: 137
public static class GClass40
{
	// Token: 0x060002DD RID: 733 RVA: 0x00041040 File Offset: 0x0003F240
	public static void InitializeOpCodeTables()
	{
		GClass40.singleByteOpCodes = new OpCode[256];
		GClass40.doubleByteOpCodes = new OpCode[256];
		foreach (FieldInfo fieldInfo in typeof(OpCodes).GetFields())
		{
			if (fieldInfo.FieldType == typeof(OpCode))
			{
				OpCode opCode = (OpCode)fieldInfo.GetValue(null);
				ushort num = (ushort)opCode.Value;
				if (num < 256)
				{
					GClass40.singleByteOpCodes[(int)num] = opCode;
				}
				else
				{
					if ((num & 65280) != 65024)
					{
						throw new Exception("Invalid OpCode.");
					}
					GClass40.doubleByteOpCodes[(int)(num & 255)] = opCode;
				}
			}
		}
	}

	// Token: 0x060002DE RID: 734 RVA: 0x00041104 File Offset: 0x0003F304
	public static string NormalizeTypeName(string string_0)
	{
		string result = string_0;
		if (!(string_0 == "System.string") && !(string_0 == "System.String") && !(string_0 == "String"))
		{
			if (string_0 == "System.Int32" || string_0 == "Int" || string_0 == "Int32")
			{
				result = "int";
			}
		}
		else
		{
			result = "string";
		}
		return result;
	}

	// Token: 0x0400033F RID: 831
	public static Dictionary<int, object> dictionary = new Dictionary<int, object>();

	// Token: 0x04000340 RID: 832
	public static OpCode[] doubleByteOpCodes;

	// Token: 0x04000341 RID: 833
	public static OpCode[] singleByteOpCodes;

	// Token: 0x04000342 RID: 834
	public static Module[] moduleArray = null;
}
