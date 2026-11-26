using System;

// Token: 0x0200002F RID: 47
public sealed class GClass27
{
	// Token: 0x0600010C RID: 268 RVA: 0x0003E41C File Offset: 0x0003C61C
	static GClass27()
	{
		GClass27._recoveredType01460507 = new GClass27(0, GClass27.numberArray5, false);
		GClass27._recoveredType01460507.number6 = 0;
		GClass27._recoveredType01460508 = GClass27.Method0837(1UL);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x0003E480 File Offset: 0x0003C680
	public GClass27(int int_0, int[] int_1, bool bool_0)
	{
		if (!bool_0)
		{
			this.number5 = int_0;
			this.numberArray6 = int_1;
			return;
		}
		int num = 0;
		while (num < int_1.Length && int_1[num] == 0)
		{
			num++;
		}
		if (num == int_1.Length)
		{
			this.number5 = 0;
			this.numberArray6 = GClass27.numberArray5;
			return;
		}
		this.number5 = int_0;
		if (num == 0)
		{
			this.numberArray6 = int_1;
			return;
		}
		this.numberArray6 = new int[int_1.Length - num];
		Array.Copy(int_1, num, this.numberArray6, 0, this.numberArray6.Length);
	}

	// Token: 0x0600010E RID: 270 RVA: 0x000070A0 File Offset: 0x000052A0
	public GClass27(int int_0, byte[] byte_0) : this(int_0, byte_0, 0, byte_0.Length)
	{
	}

	// Token: 0x0600010F RID: 271 RVA: 0x0003E510 File Offset: 0x0003C710
	public GClass27(int int_0, byte[] byte_0, int int_1, int int_2)
	{
		if (int_0 == 0)
		{
			this.number5 = 0;
			this.numberArray6 = GClass27.numberArray5;
			return;
		}
		this.numberArray6 = GClass27.Method0810(byte_0, int_1, int_2);
		this.number5 = ((this.numberArray6.Length >= 1) ? int_0 : 0);
	}

	// Token: 0x06000110 RID: 272 RVA: 0x000070AE File Offset: 0x000052AE
	public int[] GetNumberArray0510_808()
	{
		return this.numberArray6;
	}

	// Token: 0x06000111 RID: 273 RVA: 0x000070B6 File Offset: 0x000052B6
	private static int Method0809(int int_0)
	{
		return (int_0 + 8 - 1) / 8;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x0003E564 File Offset: 0x0003C764
	private static int[] Method0810(byte[] byte_0, int int_0, int int_1)
	{
		int num = int_0 + int_1;
		int num2 = int_0;
		while (num2 < num && byte_0[num2] == 0)
		{
			num2++;
		}
		if (num2 >= num)
		{
			return GClass27.numberArray5;
		}
		int num3 = (num - num2 + 3) / 4;
		int num4 = (num - num2) % 4;
		if (num4 == 0)
		{
			num4 = 4;
		}
		if (num3 < 1)
		{
			return GClass27.numberArray5;
		}
		int[] array = new int[num3];
		int num5 = 0;
		int num6 = 0;
		for (int i = num2; i < num; i++)
		{
			num5 <<= 8;
			num5 |= (int)(byte_0[i] & byte.MaxValue);
			num4--;
			if (num4 <= 0)
			{
				array[num6] = num5;
				num6++;
				num4 = 4;
				num5 = 0;
			}
		}
		if (num6 < array.Length)
		{
			array[num6] = num5;
		}
		return array;
	}

	// Token: 0x06000113 RID: 275 RVA: 0x0003E60C File Offset: 0x0003C80C
	private static int Method0811(int int_0, int int_1, int[] int_2)
	{
		while (int_1 < int_2.Length)
		{
			if (int_2[int_1] != 0)
			{
				int num = 32 * (int_2.Length - int_1 - 1);
				int int_3 = int_2[int_1];
				return num + GClass27.Method0813(int_3);
			}
			int_1++;
		}
		return 0;
	}

	// Token: 0x06000114 RID: 276 RVA: 0x000070BF File Offset: 0x000052BF
	public int Method0812()
	{
		if (this.number6 == -1)
		{
			this.number6 = ((this.number5 != 0) ? GClass27.Method0811(this.number5, 0, this.numberArray6) : 0);
		}
		return this.number6;
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0003E644 File Offset: 0x0003C844
	private static int Method0813(int int_0)
	{
		uint num = (uint)int_0 >> 24;
		if (num != 0U)
		{
			return (int)(24 + GClass27.byteArray2[(int)num]);
		}
		num = (uint)int_0 >> 16;
		if (num != 0U)
		{
			return (int)(16 + GClass27.byteArray2[(int)num]);
		}
		num = (uint)int_0 >> 8;
		if (num != 0U)
		{
			return (int)(8 + GClass27.byteArray2[(int)num]);
		}
		return (int)GClass27.byteArray2[int_0];
	}

	// Token: 0x06000116 RID: 278 RVA: 0x000070F3 File Offset: 0x000052F3
	public int Method0814(object object_0)
	{
		return this.Method0817((GClass27)object_0);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00007101 File Offset: 0x00005301
	private static int Method0815(int int_0, int[] int_1, int int_2, int[] int_3)
	{
		while (int_0 != int_1.Length && int_1[int_0] == 0)
		{
			int_0++;
		}
		while (int_2 != int_3.Length && int_3[int_2] == 0)
		{
			int_2++;
		}
		return GClass27.Method0816(int_0, int_1, int_2, int_3);
	}

	// Token: 0x06000118 RID: 280 RVA: 0x0003E690 File Offset: 0x0003C890
	private static int Method0816(int int_0, int[] int_1, int int_2, int[] int_3)
	{
		int num = int_1.Length - int_3.Length - (int_0 - int_2);
		if (num == 0)
		{
			while (int_0 < int_1.Length)
			{
				uint num2 = (uint)int_1[int_0++];
				uint num3 = (uint)int_3[int_2++];
				if (num2 != num3)
				{
					if (num2 >= num3)
					{
						return 1;
					}
					return -1;
				}
			}
			return 0;
		}
		if (num >= 0)
		{
			return 1;
		}
		return -1;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0003E6DC File Offset: 0x0003C8DC
	public int Method0817(GClass27 gclass27_0)
	{
		if (this.number5 < gclass27_0.number5)
		{
			return -1;
		}
		if (this.number5 > gclass27_0.number5)
		{
			return 1;
		}
		if (this.number5 != 0)
		{
			return this.number5 * GClass27.Method0816(0, this.numberArray6, 0, gclass27_0.numberArray6);
		}
		return 0;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x0003E730 File Offset: 0x0003C930
	public override bool Equals(object obj)
	{
		if (obj == this)
		{
			return true;
		}
		GClass27 gclass = obj as GClass27;
		return gclass != null && this.number5 == gclass.number5 && this.Method0818(gclass);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x0003E768 File Offset: 0x0003C968
	public override int GetHashCode()
	{
		int num = this.numberArray6.Length;
		if (this.numberArray6.Length != 0)
		{
			num ^= this.numberArray6[0];
			if (this.numberArray6.Length > 1)
			{
				num ^= this.numberArray6[this.numberArray6.Length - 1];
			}
		}
		return num;
	}

	// Token: 0x0600011C RID: 284 RVA: 0x0003E7B4 File Offset: 0x0003C9B4
	private bool Method0818(GClass27 gclass27_0)
	{
		if (this.numberArray6.Length != gclass27_0.numberArray6.Length)
		{
			return false;
		}
		for (int i = 0; i < this.numberArray6.Length; i++)
		{
			if (this.numberArray6[i] != gclass27_0.numberArray6[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600011D RID: 285 RVA: 0x0003E800 File Offset: 0x0003CA00
	public GClass27 Method0819(GClass27 gclass27_0, GClass27 gclass27_1)
	{
		if (gclass27_1.Equals(GClass27._recoveredType01460508))
		{
			return GClass27._recoveredType01460507;
		}
		if (gclass27_0.number5 == 0)
		{
			return GClass27._recoveredType01460508;
		}
		if (this.number5 == 0)
		{
			return GClass27._recoveredType01460507;
		}
		GClass27 gclass = this;
		if (!gclass27_0.Equals(GClass27._recoveredType01460508))
		{
			gclass = GClass27.Method0820(gclass, gclass27_0.numberArray6[0], gclass27_1);
		}
		return gclass;
	}

	// Token: 0x0600011E RID: 286 RVA: 0x0003E85C File Offset: 0x0003CA5C
	private static GClass27 Method0820(GClass27 gclass27_0, int int_0, GClass27 gclass27_1)
	{
		int num = gclass27_1.numberArray6.Length;
		int num2 = 32 * num;
		bool bool_ = gclass27_1.Method0812() + 2 <= num2;
		uint uint_ = (uint)gclass27_1.Method0822();
		gclass27_0 = gclass27_0.Method0829(num2).Method0840(gclass27_1);
		int[] int_ = new int[num + 1];
		int[] array = gclass27_0.numberArray6;
		if (array.Length < num)
		{
			int[] array2 = new int[num];
			Buffer.BlockCopy(array, 0, array2, num - array.Length, array.Length * 4);
			array = array2;
		}
		int[] array3 = GClass27.Method0841(array);
		GClass27.Method0825(int_, array3, gclass27_1.numberArray6, uint_, bool_);
		int[] array4 = GClass27.Method0827(int_0);
		int num3 = array4[0];
		int num4 = num3 >> 8;
		num4--;
		int num5 = 1;
		while ((num3 = array4[num5++]) != -1)
		{
			int num6 = num4 + 1;
			for (int i = 0; i < num6; i++)
			{
				GClass27.Method0825(int_, array3, gclass27_1.numberArray6, uint_, bool_);
			}
			GClass27.Method0824(int_, array3, array, gclass27_1.numberArray6, uint_, bool_);
			num4 = num3 >> 8;
		}
		for (int j = 0; j < num4; j++)
		{
			GClass27.Method0825(int_, array3, gclass27_1.numberArray6, uint_, bool_);
		}
		GClass27.Method0823(array3, gclass27_1.numberArray6, uint_);
		return new GClass27(1, array3, true);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x0003E99C File Offset: 0x0003CB9C
	private static int Method0821(int int_0)
	{
		int num = int_0 + ((int_0 + 1 & 4) << 1);
		num *= 2 - int_0 * num;
		num *= 2 - int_0 * num;
		return num * (2 - int_0 * num);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0003E9CC File Offset: 0x0003CBCC
	private int Method0822()
	{
		if (this.number7 != 0)
		{
			return this.number7;
		}
		int int_ = -this.numberArray6[this.numberArray6.Length - 1];
		return this.number7 = GClass27.Method0821(int_);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x0003EA0C File Offset: 0x0003CC0C
	private static void Method0823(int[] int_0, int[] int_1, uint uint_0)
	{
		int num = int_1.Length;
		for (int i = num - 1; i >= 0; i--)
		{
			uint num2 = (uint)int_0[num - 1];
			ulong num3 = (ulong)(num2 * uint_0);
			ulong num4 = num3 * (ulong)int_1[num - 1] + (ulong)num2;
			num4 >>= 32;
			for (int j = num - 2; j >= 0; j--)
			{
				num4 += num3 * (ulong)int_1[j] + (ulong)int_0[j];
				int_0[j + 1] = (int)num4;
				num4 >>= 32;
			}
			int_0[0] = (int)num4;
		}
		if (GClass27.Method0815(0, int_0, 0, int_1) >= 0)
		{
			GClass27.Method0833(0, int_0, 0, int_1);
		}
	}

	// Token: 0x06000122 RID: 290 RVA: 0x0003EA9C File Offset: 0x0003CC9C
	private static void Method0824(int[] int_0, int[] int_1, int[] int_2, int[] int_3, uint uint_0, bool bool_0)
	{
		int num = int_3.Length;
		if (num == 1)
		{
			int_1[0] = (int)GClass27.Method0826((uint)int_1[0], (uint)int_2[0], (uint)int_3[0], uint_0);
			return;
		}
		uint num2 = (uint)int_2[num - 1];
		ulong num3 = (ulong)int_1[num - 1];
		ulong num4 = num3 * (ulong)num2;
		ulong num5 = (ulong)((int)num4 * (int)uint_0);
		ulong num6 = num5 * (ulong)int_3[num - 1];
		num4 += (ulong)((uint)num6);
		num4 = (num4 >> 32) + (num6 >> 32);
		for (int i = num - 2; i >= 0; i--)
		{
			ulong num7 = num3 * (ulong)int_2[i];
			num6 = num5 * (ulong)int_3[i];
			num4 += (num7 & 4294967295UL) + (ulong)((uint)num6);
			int_0[i + 2] = (int)num4;
			num4 = (num4 >> 32) + (num7 >> 32) + (num6 >> 32);
		}
		int_0[1] = (int)num4;
		int num8 = (int)(num4 >> 32);
		for (int j = num - 2; j >= 0; j--)
		{
			uint num9 = (uint)int_0[num];
			ulong num10 = (ulong)int_1[j];
			ulong num11 = num10 * (ulong)num2;
			ulong num12 = (num11 & 4294967295UL) + (ulong)num9;
			ulong num13 = (ulong)((int)num12 * (int)uint_0);
			ulong num14 = num13 * (ulong)int_3[num - 1];
			num12 += (ulong)((uint)num14);
			num12 = (num12 >> 32) + (num11 >> 32) + (num14 >> 32);
			for (int k = num - 2; k >= 0; k--)
			{
				num11 = num10 * (ulong)int_2[k];
				num14 = num13 * (ulong)int_3[k];
				num12 += (num11 & 4294967295UL) + (ulong)((uint)num14) + (ulong)int_0[k + 1];
				int_0[k + 2] = (int)num12;
				num12 = (num12 >> 32) + (num11 >> 32) + (num14 >> 32);
			}
			num12 += (ulong)num8;
			int_0[1] = (int)num12;
			num8 = (int)(num12 >> 32);
		}
		int_0[0] = num8;
		if (!bool_0 && GClass27.Method0815(0, int_0, 0, int_3) >= 0)
		{
			GClass27.Method0833(0, int_0, 0, int_3);
		}
		Array.Copy(int_0, 1, int_1, 0, num);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x0003EC68 File Offset: 0x0003CE68
	private static void Method0825(int[] int_0, int[] int_1, int[] int_2, uint uint_0, bool bool_0)
	{
		int num = int_2.Length;
		if (num == 1)
		{
			uint num2 = (uint)int_1[0];
			int_1[0] = (int)GClass27.Method0826(num2, num2, (uint)int_2[0], uint_0);
			return;
		}
		ulong num3 = (ulong)int_1[num - 1];
		ulong num4 = num3 * num3;
		ulong num5 = (ulong)((int)num4 * (int)uint_0);
		ulong num6 = num5 * (ulong)int_2[num - 1];
		num4 += (ulong)((uint)num6);
		num4 = (num4 >> 32) + (num6 >> 32);
		for (int i = num - 2; i >= 0; i--)
		{
			ulong num7 = num3 * (ulong)int_1[i];
			num6 = num5 * (ulong)int_2[i];
			num4 += (num6 & 4294967295UL) + (ulong)((ulong)((int)num7) << 1);
			int_0[i + 2] = (int)num4;
			num4 = (num4 >> 32) + (num7 >> 31) + (num6 >> 32);
		}
		int_0[1] = (int)num4;
		int num8 = (int)(num4 >> 32);
		for (int j = num - 2; j >= 0; j--)
		{
			uint num9 = (uint)int_0[num];
			ulong num10 = (ulong)(num9 * uint_0);
			ulong num11 = num10 * (ulong)int_2[num - 1] + (ulong)num9;
			num11 >>= 32;
			for (int k = num - 2; k > j; k--)
			{
				num11 += num10 * (ulong)int_2[k] + (ulong)int_0[k + 1];
				int_0[k + 2] = (int)num11;
				num11 >>= 32;
			}
			ulong num12 = (ulong)int_1[j];
			ulong num13 = num12 * num12;
			ulong num14 = num10 * (ulong)int_2[j];
			num11 += (num13 & 4294967295UL) + (ulong)((uint)num14) + (ulong)int_0[j + 1];
			int_0[j + 2] = (int)num11;
			num11 = (num11 >> 32) + (num13 >> 32) + (num14 >> 32);
			for (int l = j - 1; l >= 0; l--)
			{
				ulong num15 = num12 * (ulong)int_1[l];
				ulong num16 = num10 * (ulong)int_2[l];
				num11 += (num16 & 4294967295UL) + (ulong)((ulong)((int)num15) << 1) + (ulong)int_0[l + 1];
				int_0[l + 2] = (int)num11;
				num11 = (num11 >> 32) + (num15 >> 31) + (num16 >> 32);
			}
			num11 += (ulong)num8;
			int_0[1] = (int)num11;
			num8 = (int)(num11 >> 32);
		}
		int_0[0] = num8;
		if (!bool_0 && GClass27.Method0815(0, int_0, 0, int_2) >= 0)
		{
			GClass27.Method0833(0, int_0, 0, int_2);
		}
		Array.Copy(int_0, 1, int_1, 0, num);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x0003EE88 File Offset: 0x0003D088
	private static uint Method0826(uint uint_0, uint uint_1, uint uint_2, uint uint_3)
	{
		ulong num = (ulong)uint_0 * (ulong)uint_1;
		uint num2 = (uint)((int)num * (int)uint_3);
		ulong num3 = (ulong)uint_2;
		ulong num4 = num3 * (ulong)num2;
		num += (ulong)((uint)num4);
		num = (num >> 32) + (num4 >> 32);
		if (num > num3)
		{
			num -= num3;
		}
		return (uint)num;
	}

	// Token: 0x06000125 RID: 293 RVA: 0x0003EEC4 File Offset: 0x0003D0C4
	private static int[] Method0827(int int_0)
	{
		int num = GClass27.Method0813(int_0);
		int[] array = new int[num + 2];
		int num2 = 0;
		int i = 33 - num;
		int_0 <<= i;
		int num3 = 0;
		while (i < 32)
		{
			if (int_0 < 0)
			{
				array[num2++] = (1 | num3 << 8);
				num3 = 0;
			}
			else
			{
				num3++;
			}
			int_0 <<= 1;
			i++;
		}
		array[num2++] = (1 | num3 << 8);
		array[num2] = -1;
		return array;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x0003EF34 File Offset: 0x0003D134
	private static int[] Method0828(int[] int_0, int int_1)
	{
		int num = (int)((uint)int_1 >> 5);
		int num2 = int_1 & 31;
		int num3 = int_0.Length;
		int[] array;
		if (num2 == 0)
		{
			array = new int[num3 + num];
			int_0.CopyTo(array, 0);
		}
		else
		{
			int num4 = 0;
			int num5 = 32 - num2;
			int num6 = (int)((uint)int_0[0] >> num5);
			if (num6 != 0)
			{
				array = new int[num3 + num + 1];
				array[num4++] = num6;
			}
			else
			{
				array = new int[num3 + num];
			}
			int num7 = int_0[0];
			for (int i = 0; i < num3 - 1; i++)
			{
				int num8 = int_0[i + 1];
				array[num4++] = (num7 << num2 | (int)((uint)num8 >> num5));
				num7 = num8;
			}
			array[num4] = int_0[num3 - 1] << num2;
		}
		return array;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x0003EFEC File Offset: 0x0003D1EC
	private GClass27 Method0829(int int_0)
	{
		if (this.number5 == 0 || this.numberArray6.Length == 0)
		{
			return GClass27._recoveredType01460507;
		}
		if (int_0 == 0)
		{
			return this;
		}
		GClass27 gclass = new GClass27(this.number5, GClass27.Method0828(this.numberArray6, int_0), true);
		if (this.number6 != -1)
		{
			gclass.number6 = this.number6 + int_0;
		}
		return gclass;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x0003F048 File Offset: 0x0003D248
	private static void Method0830(int int_0, int[] int_1, int int_2)
	{
		/*
An exception occurred when decompiling this method (06000128)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void GClass27::Method0830(System.Int32,System.Int32[],System.Int32)

 ---> System.InvalidCastException: Unable to cast object of type 'ICSharpCode.NRefactory.CSharp.ParenthesizedExpression' to type 'ICSharpCode.NRefactory.CSharp.BinaryOperatorExpression'.
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformByteCode(ILExpression byteCode) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 640
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformExpression(ILExpression expr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 414
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 270
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 254
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformNode(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 295
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.TransformBlock(ILBlock block) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 254
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 151
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0003F0EC File Offset: 0x0003D2EC
	private static void Method0831(int int_0, int[] int_1)
	{
		int num = int_1.Length;
		int num2 = int_1[num - 1];
		while (--num > int_0)
		{
			int num3 = int_1[num - 1];
			int_1[num] = (int)((uint)num2 >> 1 | (uint)((uint)num3 << 31));
			num2 = num3;
		}
		int_1[int_0] = (int)((uint)int_1[int_0] >> 1);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00007133 File Offset: 0x00005333
	public int GetNumber0511_832()
	{
		return this.number5;
	}

	// Token: 0x0600012B RID: 299 RVA: 0x0003F12C File Offset: 0x0003D32C
	private static int[] Method0833(int int_0, int[] int_1, int int_2, int[] int_3)
	{
		int num = int_1.Length;
		int num2 = int_3.Length;
		int num3 = 0;
		do
		{
			long num4 = ((long)int_1[--num] & 4294967295L) - ((long)int_3[--num2] & 4294967295L) + (long)num3;
			int_1[num] = (int)num4;
			num3 = (int)(num4 >> 63);
		}
		while (num2 > int_2);
		if (num3 != 0)
		{
			int num6;
			do
			{
				int num5 = --num;
				num6 = int_1[num5] - 1;
				int_1[num5] = num6;
			}
			while (num6 == -1);
		}
		return int_1;
	}

	// Token: 0x0600012C RID: 300 RVA: 0x0003F198 File Offset: 0x0003D398
	public byte[] Method0834()
	{
		if (this.number5 == 0)
		{
			return new byte[0];
		}
		byte[] array = new byte[GClass27.Method0809(this.Method0812())];
		this.Method0836(array, 0);
		return array;
	}

	// Token: 0x0600012D RID: 301 RVA: 0x0000713B File Offset: 0x0000533B
	public int Method0835()
	{
		return this.Method0836(null, 0);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x0003F1D0 File Offset: 0x0003D3D0
	public int Method0836(byte[] byte_0, int int_0)
	{
		if (this.number5 == 0)
		{
			return 0;
		}
		int num = GClass27.Method0809(this.Method0812());
		if (byte_0 == null)
		{
			return num;
		}
		int i = this.numberArray6.Length;
		int num2 = int_0 + num;
		if (num2 > byte_0.Length)
		{
			throw new IndexOutOfRangeException();
		}
		while (i > 1)
		{
			uint num3 = (uint)this.numberArray6[--i];
			byte_0[--num2] = (byte)num3;
			byte_0[--num2] = (byte)(num3 >> 8);
			byte_0[--num2] = (byte)(num3 >> 16);
			byte_0[--num2] = (byte)(num3 >> 24);
		}
		uint num4;
		for (num4 = (uint)this.numberArray6[0]; num4 > 255U; num4 >>= 8)
		{
			byte_0[--num2] = (byte)num4;
		}
		byte_0[num2 - 1] = (byte)num4;
		return num;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x0003F280 File Offset: 0x0003D480
	private static GClass27 Method0837(ulong ulong_0)
	{
		int num = (int)(ulong_0 >> 32);
		int num2 = (int)ulong_0;
		if (num != 0)
		{
			return new GClass27(1, new int[]
			{
				num,
				num2
			}, false);
		}
		if (num2 != 0)
		{
			return new GClass27(1, new int[]
			{
				num2
			}, false);
		}
		return GClass27._recoveredType01460507;
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00007145 File Offset: 0x00005345
	public static GClass27 Method0838(ulong ulong_0)
	{
		return GClass27.Method0837(ulong_0);
	}

	// Token: 0x06000131 RID: 305 RVA: 0x0003F2CC File Offset: 0x0003D4CC
	private static int[] Method0839(int[] int_0, int[] int_1)
	{
		int num = 0;
		while (num < int_0.Length && int_0[num] == 0)
		{
			num++;
		}
		int num2 = 0;
		while (num2 < int_1.Length && int_1[num2] == 0)
		{
			num2++;
		}
		int num3 = GClass27.Method0816(num, int_0, num2, int_1);
		if (num3 > 0)
		{
			int num4 = GClass27.Method0811(1, num2, int_1);
			int num5 = GClass27.Method0811(1, num, int_0);
			int num6 = num5 - num4;
			int num7 = 0;
			int num8 = num4;
			int[] array;
			if (num6 > 0)
			{
				array = GClass27.Method0828(int_1, num6);
				num8 += num6;
			}
			else
			{
				int num9 = int_1.Length - num2;
				array = new int[num9];
				Array.Copy(int_1, num2, array, 0, num9);
			}
			for (;;)
			{
				if (num8 < num5)
				{
					goto IL_92;
				}
				if (GClass27.Method0816(num, int_0, num7, array) >= 0)
				{
					goto IL_92;
				}
				IL_E4:
				num6 = num8 - num5;
				if (num6 == 1)
				{
					uint num10 = (uint)array[num7] >> 1;
					uint num11 = (uint)int_0[num];
					if (num10 > num11)
					{
						num6++;
					}
				}
				if (num6 < 2)
				{
					GClass27.Method0831(num7, array);
					num8--;
				}
				else
				{
					GClass27.Method0830(num7, array, num6);
					num8 -= num6;
				}
				while (array[num7] == 0)
				{
					num7++;
				}
				continue;
				IL_92:
				GClass27.Method0833(num, int_0, num7, array);
				while (int_0[num] == 0)
				{
					if (++num == int_0.Length)
					{
						return int_0;
					}
				}
				num5 = 32 * (int_0.Length - num - 1) + GClass27.Method0813(int_0[num]);
				if (num5 > num4)
				{
					goto IL_E4;
				}
				if (num5 < num4)
				{
					return int_0;
				}
				num3 = GClass27.Method0816(num, int_0, num2, int_1);
				if (num3 > 0)
				{
					goto IL_E4;
				}
				goto IL_161;
			}
			return int_0;
		}
		IL_161:
		if (num3 == 0)
		{
			Array.Clear(int_0, num, int_0.Length - num);
		}
		return int_0;
	}

	// Token: 0x06000132 RID: 306 RVA: 0x0003F44C File Offset: 0x0003D64C
	private GClass27 Method0840(GClass27 gclass27_0)
	{
		if (this.number5 == 0)
		{
			return GClass27._recoveredType01460507;
		}
		if (GClass27.Method0816(0, this.numberArray6, 0, gclass27_0.numberArray6) < 0)
		{
			return this;
		}
		int[] array = (int[])this.numberArray6.Clone();
		array = GClass27.Method0839(array, gclass27_0.numberArray6);
		return new GClass27(this.number5, array, true);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x0003F4AC File Offset: 0x0003D6AC
	private static int[] Method0841(int[] int_0)
	{
		int[] array = new int[int_0.Length];
		Buffer.BlockCopy(int_0, 0, array, 0, int_0.Length * 4);
		return array;
	}

	// Token: 0x04000071 RID: 113
	private static readonly int[] numberArray5 = new int[0];

	// Token: 0x04000072 RID: 114
	public static readonly GClass27 _recoveredType01460507;

	// Token: 0x04000073 RID: 115
	public static readonly GClass27 _recoveredType01460508;

	// Token: 0x04000074 RID: 116
	private static readonly byte[] byteArray2 = new byte[]
	{
		0,
		1,
		2,
		2,
		3,
		3,
		3,
		3,
		4,
		4,
		4,
		4,
		4,
		4,
		4,
		4,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		5,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		6,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		7,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8,
		8
	};

	// Token: 0x04000075 RID: 117
	private int[] numberArray6;

	// Token: 0x04000076 RID: 118
	private int number5;

	// Token: 0x04000077 RID: 119
	private int number6 = -1;

	// Token: 0x04000078 RID: 120
	private int number7;
}
