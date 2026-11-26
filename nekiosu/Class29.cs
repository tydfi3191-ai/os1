using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// Token: 0x0200050C RID: 1292
[Attribute2]
internal sealed class Class29 : Class22
{
	// Token: 0x0600278E RID: 10126 RVA: 0x000E595C File Offset: 0x000E3B5C
	internal Class29(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
		class49_1.bool_5 = true;
		class49_1.bool_6 = true;
		class49_1.method_2(Class50.smethod_1("width", "Width", "In game units (the screen is 480 high).", 81.25f, 10f, 2000f, 1f, "0.##"));
		class49_1.method_2(Class50.smethod_1("height", "Height", "In game units (the screen is 480 high).", 43.75f, 5f, 480f, 1f, "0.##"));
		class49_1.method_2(Class50.Colour("played", "Played colour", "The part of the map already played.", new GStruct88(230, 141, 235)));
		class49_1.method_2(Class50.Colour("unplayed", "Unplayed colour", "The part still to come.", new GStruct88(51, 51, 51)));
		class49_1.method_2(Class50.smethod_0("outline", "Outline", "A line along the graph, the area under it darker.", false));
	}

	// Token: 0x0600278F RID: 10127 RVA: 0x000E5A58 File Offset: 0x000E3C58
	internal override void Build()
	{
		this.string_0 = null;
		this.class118_0 = null;
		GStruct84 pivot = base.Pivot;
		this.gclass1360_1 = base.method_0<GClass1360>(new GClass1360(null, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, pivot, 0.9f, true, GStruct88.White, null), true);
		this.gclass1360_0 = base.method_0<GClass1360>(new GClass1360(null, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, pivot, 0.901f, true, GStruct88.White, null), false);
		GClass1360[] array = new GClass1360[]
		{
			this.gclass1360_0,
			this.gclass1360_1
		};
		for (int i = 0; i < array.Length; i++)
		{
			array[i].bool_15 = false;
		}
		this.method_3();
	}

	// Token: 0x06002790 RID: 10128 RVA: 0x000E5AF8 File Offset: 0x000E3CF8
	private void method_3()
	{
		Class118 strainGraph = Class58.StrainGraph;
		float num = GClass1187.gclass1433_0.method_2();
		float num2 = Math.Max(0.05f, this.class49_0.float_0);
		float num3 = this.class49_0.method_6("width");
		float num4 = this.class49_0.method_6("height");
		int num5 = Math.Max(1, (int)Math.Round((double)(num3 * num * num2)));
		int num6 = Math.Max(1, (int)Math.Round((double)(num4 * num * num2)));
		bool flag = this.class49_0.method_5("outline");
		string a = string.Concat(new string[]
		{
			num5.ToString(),
			"x",
			num6.ToString(),
			"/",
			flag.ToString()
		});
		if (a == this.string_0 && strainGraph == this.class118_0)
		{
			return;
		}
		this.string_0 = a;
		this.class118_0 = strainGraph;
		GClass1380 gclass = this.gclass1380_0;
		float num7 = num * num2 * 0.625f;
		this.gclass1380_0 = Class29.smethod_2(strainGraph, num5, num6, num3 / 0.625f, 2f * num7, flag ? (2f * num7) : 0f);
		this.int_0 = num5;
		GStruct84 gstruct84_ = new GStruct84(num3 * num * num2 / (float)num5, num4 * num * num2 / (float)num6);
		foreach (GClass1360 gclass2 in new GClass1360[]
		{
			this.gclass1360_0,
			this.gclass1360_1
		})
		{
			gclass2.SetTexture(this.gclass1380_0);
			gclass2.float_2 = 1f;
			gclass2.float_8 = num2;
			gclass2.gstruct84_2 = gstruct84_;
		}
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.class49_0.method_17();
	}

	// Token: 0x06002791 RID: 10129 RVA: 0x000E5CC4 File Offset: 0x000E3EC4
	internal override void Update()
	{
		if (this.gclass1360_1 == null)
		{
			return;
		}
		this.method_3();
		Class118 @class = this.class118_0;
		this.gclass1360_0.gstruct88_0 = this.class49_0.method_8("played");
		this.gclass1360_1.gstruct88_0 = this.class49_0.method_8("unplayed");
		double num = 0.0;
		if (@class != null)
		{
			double num2 = Math.Max(1.0, @class.double_4 - @class.double_3);
			num = Math.Max(0.0, Math.Min(1.0, ((double)GClass1519.int_4 - @class.double_3) / num2));
		}
		this.gclass1360_0.ResetSourceRectangle();
		this.gclass1360_0.int_3 = (int)Math.Round(num * (double)this.int_0);
		this.gclass1360_0.float_3 = (this.gclass1360_1.float_3 = ((@class != null) ? 1f : 0f));
	}

	// Token: 0x06002792 RID: 10130 RVA: 0x000E5DC0 File Offset: 0x000E3FC0
	protected override void OnSettingChanged(string string_1)
	{
		if (this.gclass1360_1 != null && (string_1 == "width" || string_1 == "height" || string_1 == "outline" || string_1 == "played" || string_1 == "unplayed"))
		{
			this.method_3();
			return;
		}
		base.OnSettingChanged(string_1);
	}

	// Token: 0x06002793 RID: 10131 RVA: 0x0001EC1C File Offset: 0x0001CE1C
	public override void Dispose()
	{
		base.Dispose();
		GClass1380 gclass = this.gclass1380_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.gclass1380_0 = null;
	}

	// Token: 0x06002794 RID: 10132 RVA: 0x000E5E24 File Offset: 0x000E4024
	internal static GClass1380 smethod_2(Class118 class118_1, int int_1, int int_2, float float_1, float float_2, float float_3)
	{
		return Class51.smethod_4(int_1, int_2, delegate(Graphics graphics_0)
		{
			if (class118_1 != null && class118_1.double_0 != null && class118_1.double_0.Length != 0)
			{
				double num;
				Class29.Class36 @class = Class29.smethod_3(class118_1, float_1, out num);
				float num2 = (float)int_2;
				if (float_3 > 0f)
				{
					num2 -= float_3 / 2f;
					float_2 = Math.Max(float_2, float_3 / 2f);
				}
				float num3 = num2 - float_2;
				List<PointF> list = new List<PointF>();
				for (float num4 = 0f; num4 <= (float)int_1; num4 += 0.5f)
				{
					double num5 = Math.Max(@class.method_0((double)(num4 / (float)int_1)), 0.0) / num;
					list.Add(new PointF(num4, (float)int_2 - (float)(num5 * num5 * (double)num3 + (double)float_2)));
				}
				List<PointF> list2 = new List<PointF>
				{
					new PointF(0f, (float)int_2)
				};
				list2.AddRange(list);
				list2.Add(new PointF((float)int_1, (float)int_2));
				using (SolidBrush solidBrush = new SolidBrush((float_3 > 0f) ? Color.FromArgb(128, 128, 128, 128) : Color.White))
				{
					graphics_0.FillPolygon(solidBrush, list2.ToArray());
				}
				if (float_3 > 0f && list.Count > 1)
				{
					using (Pen pen = new Pen(Color.White, float_3)
					{
						StartCap = LineCap.Round,
						EndCap = LineCap.Round,
						LineJoin = LineJoin.Round
					})
					{
						graphics_0.DrawLines(pen, list.ToArray());
					}
				}
				return;
			}
		});
	}

	// Token: 0x06002795 RID: 10133 RVA: 0x000E5E80 File Offset: 0x000E4080
	private static Class29.Class36 smethod_3(Class118 class118_1, float float_1, out double double_0)
	{
		double[] double_ = class118_1.double_0;
		double double_2 = class118_1.double_3;
		double num = Math.Max(class118_1.double_4, class118_1.double_2);
		double num2 = class118_1.double_2 - class118_1.double_1;
		int num3 = Math.Max((int)((num - double_2) / 30000.0 * (200.0 / (double)float_1)), 1);
		List<KeyValuePair<double, double>> list = new List<KeyValuePair<double, double>>
		{
			new KeyValuePair<double, double>(class118_1.double_3 - 0.001, double_[0])
		};
		int num4 = (double_.Length - 1) / num3;
		double_0 = 0.0;
		for (int i = 0; i <= num4; i++)
		{
			double num5 = 0.0;
			for (int j = i * num3; j < Math.Min(double_.Length, i * num3 + num3); j++)
			{
				num5 = Math.Max(num5, double_[j]);
			}
			double_0 = Math.Max(double_0, num5);
			list.Add(new KeyValuePair<double, double>(class118_1.double_1 + (double)i / (double)Math.Max(1, num4) * num2, num5));
		}
		if (class118_1.double_4 > class118_1.double_2)
		{
			list.Add(new KeyValuePair<double, double>(class118_1.double_4, double_[double_.Length - 1]));
		}
		if (double_0 <= 0.0)
		{
			double_0 = 1.0;
		}
		return new Class29.Class36(list);
	}

	// Token: 0x04001C89 RID: 7305
	private const float float_0 = 0.625f;

	// Token: 0x04001C8A RID: 7306
	private GClass1360 gclass1360_0;

	// Token: 0x04001C8B RID: 7307
	private GClass1360 gclass1360_1;

	// Token: 0x04001C8C RID: 7308
	private GClass1380 gclass1380_0;

	// Token: 0x04001C8D RID: 7309
	private string string_0;

	// Token: 0x04001C8E RID: 7310
	private Class118 class118_0;

	// Token: 0x04001C8F RID: 7311
	private int int_0;

	// Token: 0x0200050D RID: 1293
	[Attribute2]
	private sealed class Class36
	{
		// Token: 0x06002796 RID: 10134 RVA: 0x000E5FD4 File Offset: 0x000E41D4
		public Class36(List<KeyValuePair<double, double>> list_4)
		{
			List<KeyValuePair<double, double>> list = new List<KeyValuePair<double, double>>(list_4);
			for (int i = 1; i < list.Count; i++)
			{
				int num = i;
				while (num > 0 && list[num - 1].Key > list[num].Key)
				{
					KeyValuePair<double, double> value = list[num - 1];
					list[num - 1] = list[num];
					list[num] = value;
					num--;
				}
			}
			foreach (KeyValuePair<double, double> item in list)
			{
				if (this.list_0.Count <= 0 || item.Key > this.list_0[this.list_0.Count - 1].Key)
				{
					this.list_0.Add(item);
				}
			}
			if (this.list_0.Count == 1)
			{
				this.list_0.Add(new KeyValuePair<double, double>(this.list_0[0].Key + 1.0, this.list_0[0].Value));
			}
			List<double> list2 = new List<double>();
			List<double> list3 = new List<double>();
			for (int j = 0; j < this.list_0.Count - 1; j++)
			{
				double num2 = this.list_0[j + 1].Key - this.list_0[j].Key;
				this.double_0 += num2;
				list2.Add(num2);
				list3.Add((this.list_0[j + 1].Value - this.list_0[j].Value) / num2);
			}
			this.list_1.Add(list3[0]);
			for (int k = 0; k < list2.Count - 1; k++)
			{
				double num3 = list3[k];
				double num4 = list3[k + 1];
				if (num3 * num4 <= 0.0)
				{
					this.list_1.Add(0.0);
				}
				else
				{
					double num5 = list2[k] + list2[k + 1];
					this.list_1.Add(3.0 * num5 / ((num5 + list2[k + 1]) / num3 + (num5 + list2[k]) / num4));
				}
			}
			this.list_1.Add(list3[list3.Count - 1]);
			for (int l = 0; l < this.list_1.Count - 1; l++)
			{
				double num6 = this.list_1[l];
				double num7 = list3[l];
				double num8 = 1.0 / list2[l];
				double num9 = num6 + this.list_1[l + 1] - num7 - num7;
				this.list_2.Add((num7 - num6 - num9) * num8);
				this.list_3.Add(num9 * num8 * num8);
			}
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000E636C File Offset: 0x000E456C
		public double method_0(double double_1)
		{
			double num = this.list_0[0].Key + this.double_0 * Math.Max(0.0, Math.Min(1.0, double_1));
			int num2 = 0;
			while (num2 < this.list_3.Count && this.list_0[num2].Key < num)
			{
				num2++;
			}
			num2 = Math.Max(0, Math.Min(this.list_3.Count - 1, num2 - 1));
			double num3 = num - this.list_0[num2].Key;
			return this.list_0[num2].Value + this.list_1[num2] * num3 + this.list_2[num2] * num3 * num3 + this.list_3[num2] * num3 * num3 * num3;
		}

		// Token: 0x04001C90 RID: 7312
		private readonly List<KeyValuePair<double, double>> list_0 = new List<KeyValuePair<double, double>>();

		// Token: 0x04001C91 RID: 7313
		private readonly double double_0;

		// Token: 0x04001C92 RID: 7314
		private readonly List<double> list_1 = new List<double>();

		// Token: 0x04001C93 RID: 7315
		private readonly List<double> list_2 = new List<double>();

		// Token: 0x04001C94 RID: 7316
		private readonly List<double> list_3 = new List<double>();
	}
}
