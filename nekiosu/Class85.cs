using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

// Token: 0x020006E7 RID: 1767
internal sealed class Class85
{
	// Token: 0x0600347B RID: 13435 RVA: 0x0015A31C File Offset: 0x0015851C
	internal Class85(GClass1051 gclass1051_0)
	{
		foreach (IGrouping<double, GClass1539> grouping in from gclass1539_0 in gclass1051_0.list_2 ?? new List<GClass1539>()
		group gclass1539_0 by gclass1539_0.double_1 into igrouping_0
		orderby igrouping_0.Key
		select igrouping_0)
		{
			GClass1539 gclass = grouping.LastOrDefault((GClass1539 gclass1539_0) => !gclass1539_0.method_0()) ?? grouping.First<GClass1539>();
			this.method_1(grouping.Key, gclass.method_2(), 1.0);
			this.list_3.Add(grouping.Key);
			this.list_4.Add((gclass.double_0 < 0.0) ? Math.Min(10.0, Math.Max(0.1, 100.0 / -gclass.double_0)) : 1.0);
		}
		double num = 1.0;
		foreach (double double_ in Class85.smethod_0(gclass1051_0))
		{
			double num2 = this.method_3(double_);
			if (num2 != num)
			{
				num = num2;
				int num3 = this.method_2(double_);
				this.method_1(double_, num3 >= 0 && this.list_1[num3], num2);
			}
		}
	}

	// Token: 0x0600347C RID: 13436 RVA: 0x0015A52C File Offset: 0x0015872C
	internal double method_0(double double_0)
	{
		int num = this.method_2(double_0);
		if (num >= 0)
		{
			return Math.Min(10.0, Math.Max(0.01, this.list_2[num]));
		}
		return 1.0;
	}

	// Token: 0x0600347D RID: 13437 RVA: 0x0015A578 File Offset: 0x00158778
	private void method_1(double double_0, bool bool_0, double double_1)
	{
		int num = this.method_2(double_0);
		bool flag = num >= 0 && this.list_1[num];
		double num2 = (num >= 0) ? this.list_2[num] : 1.0;
		if (flag == bool_0 && num2 == double_1)
		{
			return;
		}
		if (num >= 0 && this.list_0[num] == double_0)
		{
			this.list_1[num] = bool_0;
			this.list_2[num] = double_1;
			return;
		}
		this.list_0.Insert(num + 1, double_0);
		this.list_1.Insert(num + 1, bool_0);
		this.list_2.Insert(num + 1, double_1);
	}

	// Token: 0x0600347E RID: 13438 RVA: 0x0015A620 File Offset: 0x00158820
	private int method_2(double double_0)
	{
		int num = this.list_0.BinarySearch(double_0);
		if (num >= 0)
		{
			while (num + 1 < this.list_0.Count)
			{
				if (this.list_0[num + 1] != double_0)
				{
					break;
				}
				num++;
			}
			return num;
		}
		return ~num - 1;
	}

	// Token: 0x0600347F RID: 13439 RVA: 0x0015A670 File Offset: 0x00158870
	private double method_3(double double_0)
	{
		int num = this.list_3.BinarySearch(double_0);
		num = ((num >= 0) ? num : (~num - 1));
		if (num >= 0)
		{
			return this.list_4[num];
		}
		return 1.0;
	}

	// Token: 0x06003480 RID: 13440 RVA: 0x0015A6B0 File Offset: 0x001588B0
	private static List<double> smethod_0(GClass1051 gclass1051_0)
	{
		List<double> list = new List<double>();
		byte[] array;
		List<double> result;
		try
		{
			array = gclass1051_0.method_47(gclass1051_0.string_16);
			goto IL_1C;
		}
		catch (Exception)
		{
			result = list;
		}
		return result;
		IL_1C:
		if (array == null)
		{
			return list;
		}
		bool flag = false;
		using (StringReader stringReader = new StringReader(Encoding.UTF8.GetString(array)))
		{
			string text;
			while ((text = stringReader.ReadLine()) != null)
			{
				text = text.Trim();
				if (text.StartsWith("[", StringComparison.Ordinal))
				{
					flag = (text == "[HitObjects]");
				}
				else if (flag && text.Length != 0 && !text.StartsWith("//", StringComparison.Ordinal))
				{
					string[] array2 = text.Split(new char[]
					{
						','
					});
					int num;
					double item;
					if (array2.Length > 3 && int.TryParse(array2[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out num) && (num & 2) != 0 && double.TryParse(array2[2], NumberStyles.Float, CultureInfo.InvariantCulture, out item))
					{
						list.Add(item);
					}
				}
			}
		}
		return (from <>f__AnonymousType4_0 in list.Select((double double_0, int int_0) => new
		{
			gparam_0 = double_0,
			gparam_1 = int_0
		})
		orderby <>f__AnonymousType4_0.time, <>f__AnonymousType4_0.order
		select <>f__AnonymousType4_0.time).ToList<double>();
	}

	// Token: 0x040026FE RID: 9982
	private readonly List<double> list_0 = new List<double>();

	// Token: 0x040026FF RID: 9983
	private readonly List<bool> list_1 = new List<bool>();

	// Token: 0x04002700 RID: 9984
	private readonly List<double> list_2 = new List<double>();

	// Token: 0x04002701 RID: 9985
	private readonly List<double> list_3 = new List<double>();

	// Token: 0x04002702 RID: 9986
	private readonly List<double> list_4 = new List<double>();
}
