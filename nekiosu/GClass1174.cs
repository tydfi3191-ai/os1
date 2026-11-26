using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000868 RID: 2152
public static class GClass1174
{
	// Token: 0x06003E44 RID: 15940 RVA: 0x00197CBC File Offset: 0x00195EBC
	public static Dictionary<GClass1146, double> smethod_0(List<GClass1146> list_0, double double_0)
	{
		GClass1174.GClass1176 gclass = new GClass1174.GClass1176();
		List<double> list = (from double_0 in (from gclass1146_0 in list_0
		select gclass1146_0.double_0).Distinct<double>()
		orderby double_0
		select double_0).ToList<double>();
		List<List<double>> list2 = new List<List<double>>();
		List<double> list3 = null;
		foreach (double num in list)
		{
			if (list3 != null && Math.Abs(num - list3[0]) <= double_)
			{
				list3.Add(num);
			}
			else
			{
				list3 = new List<double>
				{
					num
				};
				list2.Add(list3);
			}
		}
		gclass.dictionary_0 = new Dictionary<double, double>();
		foreach (List<double> list4 in list2)
		{
			list4.Sort();
			int num2 = list4.Count / 2;
			double value = (list4.Count % 2 == 1) ? list4[num2] : ((list4[num2 - 1] + list4[num2]) / 2.0);
			foreach (double key in list4)
			{
				gclass.dictionary_0[key] = value;
			}
		}
		return list_0.ToDictionary(new Func<GClass1146, GClass1146>(GClass1174.GClass1175.instance.method_0), new Func<GClass1146, double>(gclass.method_0));
	}

	// Token: 0x02000869 RID: 2153
	[Serializable]
	public sealed class GClass1175
	{
		// Token: 0x06003E45 RID: 15941 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		internal GClass1146 method_0(GClass1146 gclass1146_0)
		{
			return gclass1146_0;
		}

		// Token: 0x04002D98 RID: 11672
		public static readonly GClass1174.GClass1175 instance = new GClass1174.GClass1175();

		// Token: 0x04002D99 RID: 11673
		public static Func<GClass1146, double> func;

		// Token: 0x04002D9A RID: 11674
		public static Func<double, double> func2;

		// Token: 0x04002D9B RID: 11675
		public static Func<GClass1146, GClass1146> func3;
	}

	// Token: 0x0200086A RID: 2154
	public sealed class GClass1176
	{
		// Token: 0x06003E48 RID: 15944 RVA: 0x00197E98 File Offset: 0x00196098
		internal double method_0(GClass1146 gclass1146_0)
		{
			double result;
			if (!this.dictionary_0.TryGetValue(gclass1146_0.double_0, out result))
			{
				return gclass1146_0.double_0;
			}
			return result;
		}

		// Token: 0x04002D9C RID: 11676
		public Dictionary<double, double> dictionary_0;
	}
}
