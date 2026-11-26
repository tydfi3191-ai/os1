using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200085F RID: 2143
internal sealed class Class117
{
	// Token: 0x06003E1D RID: 15901 RVA: 0x00197720 File Offset: 0x00195920
	internal static double[] smethod_0(GClass1127 gclass1127_0, int int_0)
	{
		double[] array = new double[int_0];
		GClass1129 gclass = gclass1127_0 as GClass1129;
		if (gclass == null)
		{
			GClass1128 gclass2 = gclass1127_0 as GClass1128;
			if (gclass2 == null)
			{
				for (int i = 0; i < int_0; i++)
				{
					array[i] = 1.0;
				}
			}
			else
			{
				Class117.Set(array, 0, gclass2.double_1);
				Class117.Set(array, 1, gclass2.double_2);
				Class117.Set(array, 2, gclass2.double_3);
				Class117.Set(array, 3, gclass2.double_4);
			}
		}
		else
		{
			Class117.Set(array, 0, gclass.double_1);
			Class117.Set(array, 1, gclass.double_3);
			if (gclass.nullable_0 != null)
			{
				Class117.Set(array, 3, gclass.nullable_0.Value);
			}
		}
		if (array.All((double double_0) => double_0 <= 0.0))
		{
			for (int j = 0; j < int_0; j++)
			{
				array[j] = 1.0;
			}
		}
		return array;
	}

	// Token: 0x06003E1E RID: 15902 RVA: 0x0002C8AC File Offset: 0x0002AAAC
	private static void Set(double[] double_3, int int_0, double double_4)
	{
		if (int_0 < double_3.Length && !double.IsNaN(double_4) && !double.IsInfinity(double_4))
		{
			double_3[int_0] = Math.Max(0.0, double_4);
		}
	}

	// Token: 0x06003E1F RID: 15903 RVA: 0x00197818 File Offset: 0x00195A18
	internal Class118 method_0(double[] double_3)
	{
		if (this.list_0.Count != 0 && this.list_1.Count != 0)
		{
			double num = 400.0 * this.double_2;
			double num2 = this.list_0[0];
			int num3 = Math.Max(1, (int)((this.list_0[this.list_0.Count - 1] - num2) / num) + 1);
			double[] array = new double[num3];
			double[][] array2 = new double[this.list_1.Count][];
			for (int i = 0; i < this.list_1.Count; i++)
			{
				array2[i] = new double[num3];
				double[] array3 = this.list_1[i];
				int num4 = 0;
				while (num4 < array3.Length && num4 < this.list_0.Count)
				{
					int num5 = Math.Min(num3 - 1, Math.Max(0, (int)((this.list_0[num4] - num2) / num)));
					if (array3[num4] > array2[i][num5] && !double.IsNaN(array3[num4]))
					{
						array2[i][num5] = array3[num4];
					}
					num4++;
				}
			}
			for (int j = 0; j < num3; j++)
			{
				double num6 = 0.0;
				for (int k = 0; k < this.list_1.Count; k++)
				{
					double num7 = array2[k].Max();
					double num8 = (k < double_3.Length) ? double_3[k] : 0.0;
					if (num7 > 0.0 && num8 > 0.0)
					{
						num6 += Math.Pow(num8 * Math.Sqrt(array2[k][j] / num7), 1.1);
					}
				}
				array[j] = Math.Pow(num6, 0.9090909090909091);
			}
			return new Class118
			{
				double_0 = array,
				double_1 = num2,
				double_2 = this.list_0[this.list_0.Count - 1],
				double_3 = Math.Min(this.double_0, num2),
				double_4 = Math.Max(this.double_1, this.list_0[this.list_0.Count - 1])
			};
		}
		return null;
	}

	// Token: 0x04002D82 RID: 11650
	public readonly List<double> list_0 = new List<double>();

	// Token: 0x04002D83 RID: 11651
	public readonly List<double[]> list_1 = new List<double[]>();

	// Token: 0x04002D84 RID: 11652
	public double double_0;

	// Token: 0x04002D85 RID: 11653
	public double double_1;

	// Token: 0x04002D86 RID: 11654
	public double double_2 = 1.0;
}
