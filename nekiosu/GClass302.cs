using System;
using System.Collections.Generic;
using System.Reflection;

// Token: 0x02000232 RID: 562
public static class GClass302
{
	// Token: 0x06001168 RID: 4456 RVA: 0x0001173D File Offset: 0x0000F93D
	public static bool Method0117(Type type_0)
	{
		return type_0.IsGenericType && !type_0.IsGenericTypeDefinition && type_0.GetGenericTypeDefinition() == GClass302.type6;
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x0001175E File Offset: 0x0000F95E
	public static Type Method0118(Type type_0)
	{
		while (type_0.HasElementType)
		{
			type_0 = type_0.GetElementType();
		}
		return type_0;
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x00011774 File Offset: 0x0000F974
	public static Type Method0119(Type type_0)
	{
		if (type_0.HasElementType && !type_0.IsArray)
		{
			type_0 = type_0.GetElementType();
		}
		return type_0;
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x0006CC00 File Offset: 0x0006AE00
	public static Stack<GStruct48> Method0120(Type type_0)
	{
		Stack<GStruct48> stack = new Stack<GStruct48>();
		Type type = type_0;
		for (;;)
		{
			if (type.IsArray)
			{
				stack.Push(new GStruct48
				{
					number = 0,
					number2 = type.GetArrayRank()
				});
			}
			else if (type.IsByRef)
			{
				stack.Push(new GStruct48
				{
					number = 1
				});
			}
			else
			{
				if (!type.IsPointer)
				{
					break;
				}
				stack.Push(new GStruct48
				{
					number = 2
				});
			}
			type = type.GetElementType();
		}
		return stack;
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0006CC94 File Offset: 0x0006AE94
	public static Stack<GStruct48> Method0121(string string_0)
	{
		string text = string_0;
		Stack<GStruct48> stack = new Stack<GStruct48>();
		for (;;)
		{
			if (text.EndsWith("&", StringComparison.Ordinal))
			{
				stack.Push(new GStruct48
				{
					number = 1
				});
				text = text.Substring(0, text.Length - 1);
			}
			else if (text.EndsWith("*", StringComparison.Ordinal))
			{
				stack.Push(new GStruct48
				{
					number = 2
				});
				text = text.Substring(0, text.Length - 1);
			}
			else if (text.EndsWith("[]", StringComparison.Ordinal))
			{
				stack.Push(new GStruct48
				{
					number = 0,
					number2 = 1
				});
				text = text.Substring(0, text.Length - 2);
			}
			else
			{
				if (!text.EndsWith(",]", StringComparison.Ordinal))
				{
					return stack;
				}
				int num = 1;
				int num2 = -1;
				for (int i = text.Length - 2; i >= 0; i--)
				{
					char c = text[i];
					if (c != ',')
					{
						if (c != '[')
						{
							goto Block_5;
						}
						num2 = i;
						i = -1;
					}
					else
					{
						num++;
					}
				}
				if (num2 < 0)
				{
					goto IL_148;
				}
				text = text.Substring(0, num2);
				stack.Push(new GStruct48
				{
					number = 0,
					number2 = num
				});
			}
		}
		Block_5:
		throw new InvalidOperationException("VM-3012");
		IL_148:
		throw new InvalidOperationException("VM-3014");
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x0006CE00 File Offset: 0x0006B000
	public static Type Method0122(Type type_0, Stack<GStruct48> stack_0)
	{
		Type type = type_0;
		while (stack_0.Count > 0)
		{
			GStruct48 gstruct = stack_0.Pop();
			switch (gstruct.number)
			{
			case 0:
				type = ((gstruct.number2 != 1) ? type.MakeArrayType(gstruct.number2) : type.MakeArrayType());
				break;
			case 1:
				type = type.MakeByRefType();
				break;
			case 2:
				type = type.MakePointerType();
				break;
			}
		}
		return type;
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0006CE70 File Offset: 0x0006B070
	public static int Method0123(Type type_0)
	{
		int result;
		if (GClass302.GClass303.dictionary.TryGetValue(type_0, out result))
		{
			return result;
		}
		if (type_0.IsArray)
		{
			return 5;
		}
		if (!type_0.IsValueType)
		{
			return 16;
		}
		if (type_0.IsSubclassOf(GClass302.type5))
		{
			return 10;
		}
		if (GClass302.Method0117(type_0))
		{
			return 0;
		}
		return 25;
	}

	// Token: 0x040008AB RID: 2219
	public static readonly Type type3 = typeof(object);

	// Token: 0x040008AC RID: 2220
	public static readonly Type type4 = typeof(ValueType);

	// Token: 0x040008AD RID: 2221
	public static readonly Type type5 = typeof(Enum);

	// Token: 0x040008AE RID: 2222
	public static readonly Type type6 = typeof(Nullable<>);

	// Token: 0x040008AF RID: 2223
	public static readonly Type type7 = typeof(void);

	// Token: 0x040008B0 RID: 2224
	public static readonly Assembly assembly = typeof(GClass302).Assembly;

	// Token: 0x02000233 RID: 563
	public static class GClass303
	{
		// Token: 0x040008B1 RID: 2225
		public static readonly Dictionary<Type, int> dictionary = new Dictionary<Type, int>
		{
			{
				typeof(object),
				7
			},
			{
				typeof(byte),
				23
			},
			{
				typeof(sbyte),
				18
			},
			{
				typeof(short),
				20
			},
			{
				typeof(int),
				15
			},
			{
				typeof(long),
				26
			},
			{
				typeof(ushort),
				9
			},
			{
				typeof(uint),
				21
			},
			{
				typeof(ulong),
				17
			},
			{
				typeof(IntPtr),
				22
			},
			{
				typeof(UIntPtr),
				14
			},
			{
				typeof(float),
				24
			},
			{
				typeof(double),
				11
			},
			{
				typeof(bool),
				19
			},
			{
				typeof(char),
				4
			},
			{
				typeof(string),
				2
			}
		};
	}
}
