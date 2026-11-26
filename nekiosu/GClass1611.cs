using System;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x02000C6B RID: 3179
public sealed class GClass1611
{
	// Token: 0x060054D2 RID: 21714 RVA: 0x00213FE8 File Offset: 0x002121E8
	internal void method_0()
	{
		if (this.object_0 != null)
		{
			ActiveUniformType activeUniformType = this.activeUniformType_0;
			if (activeUniformType == 5124)
			{
				GL.Uniform1(this.int_0, (int)this.object_0);
				return;
			}
			if (activeUniformType == 5126)
			{
				GL.Uniform1(this.int_0, (float)this.object_0);
				return;
			}
			switch (activeUniformType)
			{
			case 35664:
			case 35667:
			case 35671:
				GL.Uniform2(this.int_0, (Vector2)this.object_0);
				return;
			case 35665:
			case 35668:
			case 35672:
				GL.Uniform3(this.int_0, (Vector3)this.object_0);
				return;
			case 35666:
			case 35669:
			case 35673:
				GL.Uniform4(this.int_0, (Vector4)this.object_0);
				return;
			case 35670:
				GL.Uniform1(this.int_0, ((bool)this.object_0 > false) ? 1 : 0);
				return;
			case 35674:
			{
				Matrix2 matrix = (Matrix2)this.object_0;
				GL.UniformMatrix2(this.int_0, false, ref matrix);
				return;
			}
			case 35675:
			{
				Matrix3 matrix2 = (Matrix3)this.object_0;
				GL.UniformMatrix3(this.int_0, false, ref matrix2);
				return;
			}
			case 35676:
			{
				Matrix4 matrix3 = (Matrix4)this.object_0;
				GL.UniformMatrix4(this.int_0, false, ref matrix3);
				return;
			}
			case 35677:
				break;
			case 35678:
				GL.Uniform1(this.int_0, (int)this.object_0);
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x060054D3 RID: 21715 RVA: 0x0021415C File Offset: 0x0021235C
	internal static Type smethod_0(string string_1)
	{
		uint num = GClass1546.smethod_0(string_1);
		if (num <= 1848654106U)
		{
			if (num <= 1107778746U)
			{
				if (num <= 796142685U)
				{
					if (num != 786039938U)
					{
						if (num == 796142685U && string_1 == "Bool")
						{
							return typeof(bool);
						}
						goto IL_269;
					}
					else if (!(string_1 == "SamplerCube"))
					{
						goto IL_269;
					}
				}
				else if (num != 1023890651U)
				{
					if (num == 1107778746U && string_1 == "BoolVec3")
					{
						goto IL_27A;
					}
					goto IL_269;
				}
				else
				{
					if (string_1 == "BoolVec4")
					{
						goto IL_1A3;
					}
					goto IL_269;
				}
			}
			else if (num <= 1283547685U)
			{
				if (num != 1124556365U)
				{
					if (num == 1283547685U && string_1 == "Float")
					{
						return typeof(float);
					}
					goto IL_269;
				}
				else
				{
					if (string_1 == "BoolVec2")
					{
						goto IL_251;
					}
					goto IL_269;
				}
			}
			else if (num != 1747988392U)
			{
				if (num == 1848654106U && string_1 == "IntVec2")
				{
					goto IL_251;
				}
				goto IL_269;
			}
			else
			{
				if (string_1 == "IntVec4")
				{
					goto IL_1A3;
				}
				goto IL_269;
			}
		}
		else if (num <= 3116524483U)
		{
			if (num <= 2344526489U)
			{
				if (num != 1865431725U)
				{
					if (num != 2344526489U || !(string_1 == "Sampler2D"))
					{
						goto IL_269;
					}
				}
				else
				{
					if (string_1 == "IntVec3")
					{
						goto IL_27A;
					}
					goto IL_269;
				}
			}
			else if (num != 3057391147U)
			{
				if (num == 3116524483U && string_1 == "FloatVec4")
				{
					goto IL_1A3;
				}
				goto IL_269;
			}
			else
			{
				if (string_1 == "FloatMat4")
				{
					return typeof(Matrix4);
				}
				goto IL_269;
			}
		}
		else if (num <= 3158056861U)
		{
			if (num != 3141279242U)
			{
				if (num == 3158056861U && string_1 == "FloatMat2")
				{
					return typeof(Matrix2);
				}
				goto IL_269;
			}
			else
			{
				if (string_1 == "FloatMat3")
				{
					return typeof(Matrix3);
				}
				goto IL_269;
			}
		}
		else if (num != 3200412578U)
		{
			if (num != 3217190197U)
			{
				if (num == 4168357374U && string_1 == "Int")
				{
					return typeof(int);
				}
				goto IL_269;
			}
			else
			{
				if (string_1 == "FloatVec2")
				{
					goto IL_251;
				}
				goto IL_269;
			}
		}
		else
		{
			if (!(string_1 == "FloatVec3"))
			{
				goto IL_269;
			}
			goto IL_27A;
		}
		return typeof(int);
		IL_1A3:
		return typeof(Vector4);
		IL_251:
		return typeof(Vector2);
		IL_269:
		throw new NotSupportedException(string.Format("Uniform type {0} is not supported.", string_1));
		IL_27A:
		return typeof(Vector3);
	}

	// Token: 0x0400431E RID: 17182
	internal string string_0;

	// Token: 0x0400431F RID: 17183
	internal Type type_0;

	// Token: 0x04004320 RID: 17184
	internal object object_0;

	// Token: 0x04004321 RID: 17185
	internal int int_0;

	// Token: 0x04004322 RID: 17186
	internal ActiveUniformType activeUniformType_0;
}
