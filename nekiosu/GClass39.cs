using System;
using System.Reflection;
using System.Reflection.Emit;

// Token: 0x02000088 RID: 136
public sealed class GClass39
{
	// Token: 0x060002D2 RID: 722 RVA: 0x000074E6 File Offset: 0x000056E6
	public OpCode GetOpCode()
	{
		return this.instructionOpCode;
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x000074EE File Offset: 0x000056EE
	public void SetOpCode(OpCode opCode_0)
	{
		this.instructionOpCode = opCode_0;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x000074F7 File Offset: 0x000056F7
	public object GetOperand()
	{
		return this.operand;
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x000074FF File Offset: 0x000056FF
	public void SetOperand(object object_0)
	{
		this.operand = object_0;
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00007508 File Offset: 0x00005708
	public byte[] GetRawBytes()
	{
		return this.rawBytes;
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00007510 File Offset: 0x00005710
	public void SetRawBytes(byte[] byte_0)
	{
		this.rawBytes = byte_0;
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00007519 File Offset: 0x00005719
	public int GetOffset()
	{
		return this.offset;
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x00007521 File Offset: 0x00005721
	public void SetOffset(int int_0)
	{
		this.offset = int_0;
	}

	// Token: 0x060002DA RID: 730 RVA: 0x00040CD8 File Offset: 0x0003EED8
	public string FormatInstruction()
	{
		string text = string.Empty;
		string str = text;
		string str2 = this.FormatOffset((long)this.offset);
		string str3 = " : ";
		OpCode opCode = this.instructionOpCode;
		text = str + str2 + str3 + opCode.ToString();
		if (this.operand != null)
		{
			switch (this.instructionOpCode.OperandType)
			{
			case OperandType.InlineBrTarget:
			case OperandType.ShortInlineBrTarget:
				return text + " " + this.FormatOffset((long)((int)this.operand));
			case OperandType.InlineField:
			{
				FieldInfo fieldInfo = (FieldInfo)this.operand;
				return string.Concat(new string[]
				{
					text,
					" ",
					GClass40.NormalizeTypeName(fieldInfo.FieldType.ToString()),
					" ",
					GClass40.NormalizeTypeName(fieldInfo.ReflectedType.ToString()),
					"::",
					fieldInfo.Name
				});
			}
			case OperandType.InlineI:
			case OperandType.InlineI8:
			case OperandType.InlineR:
			case OperandType.ShortInlineI:
			case OperandType.ShortInlineR:
				return text + this.operand.ToString();
			case OperandType.InlineMethod:
				try
				{
					MethodInfo methodInfo = (MethodInfo)this.operand;
					text += " ";
					if (!methodInfo.IsStatic)
					{
						text += "instance ";
					}
					return string.Concat(new string[]
					{
						text,
						GClass40.NormalizeTypeName(methodInfo.ReturnType.ToString()),
						" ",
						GClass40.NormalizeTypeName(methodInfo.ReflectedType.ToString()),
						"::",
						methodInfo.Name,
						"()"
					});
				}
				catch
				{
					try
					{
						ConstructorInfo constructorInfo = (ConstructorInfo)this.operand;
						text += " ";
						if (!constructorInfo.IsStatic)
						{
							text += "instance ";
						}
						text = string.Concat(new string[]
						{
							text,
							"void ",
							GClass40.NormalizeTypeName(constructorInfo.ReflectedType.ToString()),
							"::",
							constructorInfo.Name,
							"()"
						});
					}
					catch
					{
					}
					return text;
				}
				break;
			case OperandType.InlineNone:
			case OperandType.InlinePhi:
			case (OperandType)8:
			case OperandType.InlineSig:
			case OperandType.InlineSwitch:
			case OperandType.InlineVar:
				goto IL_2B6;
			case OperandType.InlineString:
				break;
			case OperandType.InlineTok:
				return (!(this.operand is Type)) ? (text + "not supported") : (text + ((Type)this.operand).FullName);
			case OperandType.InlineType:
				return text + " " + GClass40.NormalizeTypeName(this.operand.ToString());
			case OperandType.ShortInlineVar:
				return text + this.operand.ToString();
			default:
				goto IL_2B6;
			}
			return (!(this.operand.ToString() == "\r\n")) ? (text + " \"" + this.operand.ToString() + "\"") : (text + " \"\\r\\n\"");
			IL_2B6:
			text += "not supported";
		}
		return text;
	}

	// Token: 0x060002DB RID: 731 RVA: 0x0004100C File Offset: 0x0003F20C
	private string FormatOffset(long long_0)
	{
		string text = long_0.ToString();
		int num = 0;
		while (text.Length < 4)
		{
			text = "0" + text;
			num++;
		}
		return text;
	}

	// Token: 0x0400033B RID: 827
	private OpCode instructionOpCode;

	// Token: 0x0400033C RID: 828
	private object operand;

	// Token: 0x0400033D RID: 829
	private byte[] rawBytes;

	// Token: 0x0400033E RID: 830
	private int offset;
}
