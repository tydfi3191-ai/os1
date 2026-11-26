using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

// Token: 0x0200022D RID: 557
public sealed class GClass301
{
	// Token: 0x0600113F RID: 4415 RVA: 0x0006BBF4 File Offset: 0x00069DF4
	public GClass301(MethodBase methodBase_0)
	{
		this.sourceMethod = methodBase_0;
		byte[] array = (methodBase_0.GetMethodBody() != null) ? methodBase_0.GetMethodBody().GetILAsByteArray() : null;
		if (array != null)
		{
			this.ilBytes = array;
			this.DecodeInstructions(methodBase_0.Module);
		}
	}

	// Token: 0x06001140 RID: 4416 RVA: 0x0006BC40 File Offset: 0x00069E40
	private int ReadInt16(byte[] byte_0, ref int int_0)
	{
		byte[] array = this.ilBytes;
		int num = int_0;
		int_0 = num + 1;
		int num2 = array[num];
		byte[] array2 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		return num2 | array2[num] << 8;
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x0006BC70 File Offset: 0x00069E70
	private ushort ReadUInt16(byte[] byte_0, ref int int_0)
	{
		byte[] array = this.ilBytes;
		int num = int_0;
		int_0 = num + 1;
		ushort num2 = array[num];
		byte[] array2 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		return num2 | array2[num] << 8;
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x0006BCA4 File Offset: 0x00069EA4
	private int ReadInt32(byte[] byte_0, ref int int_0)
	{
		byte[] array = this.ilBytes;
		int num = int_0;
		int_0 = num + 1;
		int num2 = array[num];
		byte[] array2 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		int num3 = num2 | array2[num] << 8;
		byte[] array3 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		int num4 = num3 | array3[num] << 16;
		byte[] array4 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		return num4 | array4[num] << 24;
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x0006BCFC File Offset: 0x00069EFC
	private ulong ReadUInt64(byte[] byte_0, ref int int_0)
	{
		byte[] array = this.ilBytes;
		int num = int_0;
		int_0 = num + 1;
		long num2 = array[num];
		byte[] array2 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		long num3 = num2 | array2[num] << 8;
		byte[] array3 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		long num4 = num3 | array3[num] << 16;
		byte[] array4 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		long num5 = num4 | array4[num] << 24;
		byte[] array5 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		long num6 = num5 | array5[num];
		byte[] array6 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		long num7 = num6 | array6[num] << 8;
		byte[] array7 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		long num8 = num7 | array7[num] << 16;
		byte[] array8 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		return (ulong)(num8 | array8[num] << 24);
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x0006BDA4 File Offset: 0x00069FA4
	private double ReadDouble(byte[] byte_0, ref int int_0)
	{
		byte[] array = this.ilBytes;
		int num = int_0;
		int_0 = num + 1;
		double num2 = array[num];
		byte[] array2 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		double num3 = num2 | array2[num] << 8;
		byte[] array3 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		double num4 = num3 | array3[num] << 16;
		byte[] array4 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		double num5 = num4 | array4[num] << 24;
		byte[] array5 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		double num6 = num5 | array5[num];
		byte[] array6 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		double num7 = num6 | array6[num] << 8;
		byte[] array7 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		double num8 = num7 | array7[num] << 16;
		byte[] array8 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		return num8 | array8[num] << 24;
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x0006BE4C File Offset: 0x0006A04C
	private sbyte ReadSByte(byte[] byte_0, ref int int_0)
	{
		byte[] array = this.ilBytes;
		int num = int_0;
		int_0 = num + 1;
		return array[num];
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x0006BE6C File Offset: 0x0006A06C
	private byte ReadByte(byte[] byte_0, ref int int_0)
	{
		byte[] array = this.ilBytes;
		int num = int_0;
		int_0 = num + 1;
		return array[num];
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x0006BE8C File Offset: 0x0006A08C
	private float ReadSingle(byte[] byte_0, ref int int_0)
	{
		byte[] array = this.ilBytes;
		int num = int_0;
		int_0 = num + 1;
		float num2 = array[num];
		byte[] array2 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		float num3 = num2 | array2[num] << 8;
		byte[] array3 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		float num4 = num3 | array3[num] << 16;
		byte[] array4 = this.ilBytes;
		num = int_0;
		int_0 = num + 1;
		return num4 | array4[num] << 24;
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x0006BEE8 File Offset: 0x0006A0E8
	private void DecodeInstructions(Module module_0)
	{
		byte[] array = this.ilBytes;
		int i = 0;
		this.list = new List<GClass39>();
		while (i < array.Length)
		{
			GClass39 gclass = new GClass39();
			OpCode opCode = OpCodes.Nop;
			ushort num = (ushort)array[i++];
			if (num != 254)
			{
				opCode = GClass40.singleByteOpCodes[(int)num];
			}
			else
			{
				num = (ushort)array[i++];
				opCode = GClass40.doubleByteOpCodes[(int)num];
				num |= 65024;
			}
			gclass.SetOpCode(opCode);
			gclass.SetOffset(i - 1);
			int num2 = 0;
			switch (opCode.OperandType)
			{
			case OperandType.InlineBrTarget:
				num2 = this.ReadInt32(array, ref i);
				num2 += i;
				gclass.SetOperand(num2);
				break;
			case OperandType.InlineField:
				num2 = this.ReadInt32(array, ref i);
				if (this.sourceMethod is ConstructorInfo)
				{
					gclass.SetOperand(module_0.ResolveField(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), null));
				}
				else
				{
					gclass.SetOperand(module_0.ResolveField(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), this.sourceMethod.GetGenericArguments()));
				}
				break;
			case OperandType.InlineI:
				gclass.SetOperand(this.ReadInt32(array, ref i));
				break;
			case OperandType.InlineI8:
				gclass.SetOperand(this.ReadUInt64(array, ref i));
				break;
			case OperandType.InlineMethod:
				num2 = this.ReadInt32(array, ref i);
				try
				{
					if (this.sourceMethod is ConstructorInfo)
					{
						gclass.SetOperand(module_0.ResolveMethod(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), null));
					}
					else
					{
						gclass.SetOperand(module_0.ResolveMethod(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), this.sourceMethod.GetGenericArguments()));
					}
					break;
				}
				catch
				{
					if (this.sourceMethod is ConstructorInfo)
					{
						gclass.SetOperand(module_0.ResolveMember(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), null));
					}
					else
					{
						gclass.SetOperand(module_0.ResolveMember(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), this.sourceMethod.GetGenericArguments()));
					}
					break;
				}
				goto IL_262;
			case OperandType.InlineNone:
				goto IL_262;
			case OperandType.InlinePhi:
			case (OperandType)8:
				goto IL_491;
			case OperandType.InlineR:
				gclass.SetOperand(this.ReadDouble(array, ref i));
				break;
			case OperandType.InlineSig:
				num2 = this.ReadInt32(array, ref i);
				gclass.SetOperand(module_0.ResolveSignature(num2));
				break;
			case OperandType.InlineString:
				num2 = this.ReadInt32(array, ref i);
				gclass.SetOperand(module_0.ResolveString(num2));
				break;
			case OperandType.InlineSwitch:
			{
				int num3 = this.ReadInt32(array, ref i);
				int[] array2 = new int[num3];
				for (int j = 0; j < num3; j++)
				{
					array2[j] = this.ReadInt32(array, ref i);
				}
				int[] array3 = new int[num3];
				for (int k = 0; k < num3; k++)
				{
					array3[k] = i + array2[k];
				}
				break;
			}
			case OperandType.InlineTok:
				num2 = this.ReadInt32(array, ref i);
				try
				{
					if (this.sourceMethod is ConstructorInfo)
					{
						gclass.SetOperand(module_0.ResolveType(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), null));
					}
					else
					{
						gclass.SetOperand(module_0.ResolveType(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), this.sourceMethod.GetGenericArguments()));
					}
					break;
				}
				catch
				{
					break;
				}
				goto IL_38E;
			case OperandType.InlineType:
				goto IL_38E;
			case OperandType.InlineVar:
				gclass.SetOperand(this.ReadUInt16(array, ref i));
				break;
			case OperandType.ShortInlineBrTarget:
				gclass.SetOperand((int)this.ReadSByte(array, ref i) + i);
				break;
			case OperandType.ShortInlineI:
				gclass.SetOperand(this.ReadSByte(array, ref i));
				break;
			case OperandType.ShortInlineR:
				gclass.SetOperand(this.ReadSingle(array, ref i));
				break;
			case OperandType.ShortInlineVar:
				gclass.SetOperand(this.ReadByte(array, ref i));
				break;
			default:
				goto IL_491;
			}
			IL_480:
			this.list.Add(gclass);
			continue;
			IL_262:
			gclass.SetOperand(null);
			goto IL_480;
			IL_38E:
			num2 = this.ReadInt32(array, ref i);
			if (this.sourceMethod is MethodInfo)
			{
				gclass.SetOperand(module_0.ResolveType(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), this.sourceMethod.GetGenericArguments()));
				goto IL_480;
			}
			if (this.sourceMethod is ConstructorInfo)
			{
				gclass.SetOperand(module_0.ResolveType(num2, this.sourceMethod.DeclaringType.GetGenericArguments(), null));
				goto IL_480;
			}
			gclass.SetOperand(module_0.ResolveType(num2));
			goto IL_480;
			IL_491:
			throw new Exception("Unknown operand type.");
		}
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x0006C3B0 File Offset: 0x0006A5B0
	public object ResolveTypeFromAssemblies(Module module_0, int int_0)
	{
		AssemblyName[] array = GClass325.Method4364(module_0.Assembly);
		for (int i = 0; i < array.Length; i++)
		{
			Module[] modules = Assembly.Load(array[i]).GetModules();
			for (int j = 0; j < modules.Length; j++)
			{
				try
				{
					return modules[j].ResolveType(int_0);
				}
				catch
				{
				}
			}
		}
		return null;
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x0006C418 File Offset: 0x0006A618
	public string GetDisassembly()
	{
		string text = string.Empty;
		if (this.list != null)
		{
			for (int i = 0; i < this.list.Count; i++)
			{
				text = text + this.list[i].FormatInstruction() + "\n";
			}
		}
		return text;
	}

	// Token: 0x040008A4 RID: 2212
	public List<GClass39> list;

	// Token: 0x040008A5 RID: 2213
	protected byte[] ilBytes;

	// Token: 0x040008A6 RID: 2214
	private MethodBase sourceMethod;
}
