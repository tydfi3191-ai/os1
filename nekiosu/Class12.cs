using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x020004DE RID: 1246
[Attribute2]
internal sealed class Class12 : GClass539
{
	// Token: 0x1700024F RID: 591
	// (get) Token: 0x0600263E RID: 9790 RVA: 0x0001DF8A File Offset: 0x0001C18A
	internal static bool IsOpen
	{
		get
		{
			return Class12.int_0 > 0;
		}
	}

	// Token: 0x0600263F RID: 9791 RVA: 0x000DB364 File Offset: 0x000D9564
	internal Class12(List<Class152.Class153> list_4 = null) : base("Gamma by AR", true)
	{
		Class12.int_0++;
		this.list_2.Sort(delegate(Class152.Class153 class153_0, Class152.Class153 class153_1)
		{
			int num2 = Math.Min(class153_0.double_0, class153_0.double_1).CompareTo(Math.Min(class153_1.double_0, class153_1.double_1));
			if (num2 == 0)
			{
				return Math.Max(class153_0.double_0, class153_0.double_1).CompareTo(Math.Max(class153_1.double_0, class153_1.double_1));
			}
			return num2;
		});
		Class152.Set(this.list_2);
		if (list_4 != null)
		{
			this.list_2.AddRange(list_4);
		}
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		for (int i = 0; i < this.list_2.Count; i++)
		{
			this.method_11(i, num);
			this.float_0 += 30f;
		}
		if (this.list_2.Count < 6)
		{
			GClass1367 gclass = new GClass1367("add range", 14f, new GStruct84(num - 250f, this.float_0), 0.94f, true, GStruct88.Gray);
			gclass.genum275_0 = GEnum275.CentreLeft;
			gclass.bool_1 = true;
			gclass.gclass1413_1 = new GClass1413(GStruct88.Gray, GStruct88.White, 0, 100);
			gclass.method_2(delegate(object sender, EventArgs e)
			{
				this.list_2.Add(new Class152.Class153
				{
					double_0 = double.NaN,
					double_1 = double.NaN,
					double_2 = 1.0
				});
				this.method_12();
			});
			this.gclass1405_0.method_11(gclass);
			this.float_0 += 30f;
		}
		this.gclass1367_0 = new GClass1367(string.Empty, 14f, new GStruct84(0f, this.float_0), GStruct84.Zero, 0.94f, true, GStruct88.White, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		};
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.float_0 += 35f;
		base.method_6("Back", GStruct88.Gray, null, true, false, true);
		base.method_2(delegate(object sender, EventArgs e)
		{
			Class12.int_0 = Math.Max(0, Class12.int_0 - 1);
			if (!this.bool_6)
			{
				Class152.Set(this.list_2);
			}
		});
		this.Refresh();
	}

	// Token: 0x06002640 RID: 9792 RVA: 0x000DB550 File Offset: 0x000D9750
	private void method_11(int int_1, float float_1)
	{
		Class152.Class153 @class = this.list_2[int_1];
		GClass1367 gclass = new GClass1367("AR", 16f, new GStruct84(float_1 - 250f, this.float_0), 0.94f, true, GStruct88.White);
		gclass.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(gclass);
		Class12.Class19 row = new Class12.Class19();
		row.gclass1414_0 = new GClass1414(double.IsNaN(@class.double_0) ? string.Empty : Class152.smethod_3(@class.double_0), 14f, new GStruct84(float_1 - 220f, this.float_0 - 9f), 55f, 0.95f, false);
		row.gclass1414_0.int_0 = 6;
		this.gclass1405_0.method_13<GClass1360>(row.gclass1414_0.list_0);
		GClass1367 gclass2 = new GClass1367("to", 14f, new GStruct84(float_1 - 157f, this.float_0), 0.94f, true, GStruct88.LightGray);
		gclass2.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(gclass2);
		row.gclass1414_1 = new GClass1414(double.IsNaN(@class.double_1) ? string.Empty : Class152.smethod_3(@class.double_1), 14f, new GStruct84(float_1 - 135f, this.float_0 - 9f), 55f, 0.95f, false);
		row.gclass1414_1.int_0 = 6;
		this.gclass1405_0.method_13<GClass1360>(row.gclass1414_1.list_0);
		row.gclass1401_0 = new GClass1401(this.gclass1405_0, 0.1, 3.0, @class.double_2, new GStruct84(float_1 - 55f, this.float_0), 160);
		row.gclass1401_0.double_5 = 0.05;
		this.list_1.Add(row.gclass1401_0);
		row.gclass1401_0.gdelegate116_0 = delegate(bool bool_0)
		{
			this.list_2[int_1].double_2 = Math.Round(row.gclass1401_0.double_1 * 20.0) / 20.0;
			Class152.Set(this.list_2);
			this.Refresh();
		};
		row.gclass1367_0 = new GClass1367(string.Empty, 16f, new GStruct84(float_1 + 120f, this.float_0), 0.94f, true, GStruct88.White);
		row.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(row.gclass1367_0);
		GClass1367 gclass3 = new GClass1367("remove", 14f, new GStruct84(float_1 + 175f, this.float_0), 0.94f, true, GStruct88.Gray);
		gclass3.genum275_0 = GEnum275.CentreLeft;
		gclass3.bool_1 = true;
		gclass3.gclass1413_1 = new GClass1413(GStruct88.Gray, GStruct88.White, 0, 100);
		gclass3.method_2(delegate(object sender, EventArgs e)
		{
			this.list_2.RemoveAt(int_1);
			Class152.Set(this.list_2);
			this.method_12();
		});
		this.gclass1405_0.method_11(gclass3);
		GClass1367 gclass4 = new GClass1367("reset", 14f, new GStruct84(float_1 + 232f, this.float_0), 0.94f, true, GStruct88.Gray);
		gclass4.genum275_0 = GEnum275.CentreLeft;
		gclass4.bool_1 = true;
		gclass4.gclass1413_1 = new GClass1413(GStruct88.Gray, GStruct88.White, 0, 100);
		gclass4.method_2(delegate(object sender, EventArgs e)
		{
			this.list_2[int_1].double_2 = 1.0;
			row.gclass1401_0.method_22(1.0, true, true);
			Class152.Set(this.list_2);
			this.Refresh();
		});
		this.gclass1405_0.method_11(gclass4);
		this.list_3.Add(row);
	}

	// Token: 0x06002641 RID: 9793 RVA: 0x000DB904 File Offset: 0x000D9B04
	private void method_12()
	{
		this.bool_6 = true;
		GClass1187.smethod_10(new Class12(this.list_2.FindAll((Class152.Class153 class153_0) => double.IsNaN(class153_0.double_0) || double.IsNaN(class153_0.double_1))));
		this.Close(false);
	}

	// Token: 0x06002642 RID: 9794 RVA: 0x000DB954 File Offset: 0x000D9B54
	private void Refresh()
	{
		for (int i = 0; i < this.list_3.Count; i++)
		{
			this.list_3[i].gclass1367_0.SetText(this.list_2[i].double_2.ToString("0.00", CultureInfo.InvariantCulture));
		}
		double? num = Class152.smethod_2();
		this.gclass1367_0.SetText((num != null) ? ("This map: AR " + Class152.smethod_3(num.Value) + ", gamma " + Class152.smethod_0().ToString("0.00", CultureInfo.InvariantCulture)) : "This map has no AR to go by");
	}

	// Token: 0x06002643 RID: 9795 RVA: 0x000DBA00 File Offset: 0x000D9C00
	public override void Update()
	{
		base.Update();
		bool flag;
		if ((flag = (GClass1340.smethod_1() == GEnum103.Pressed)) && this.bool_0)
		{
			if (!this.bool_5)
			{
				Class12.Class19 @class = this.list_3.Find((Class12.Class19 class19_0) => class19_0.gclass1401_0.method_24());
				this.gclass1401_0 = ((@class != null) ? @class.gclass1401_0 : null);
			}
		}
		else
		{
			this.gclass1401_0 = null;
		}
		GClass1401 gclass = this.gclass1401_0;
		if (gclass != null)
		{
			gclass.method_26();
		}
		this.bool_5 = flag;
		bool flag2 = false;
		for (int i = 0; i < this.list_3.Count; i++)
		{
			flag2 = (flag2 | Class12.smethod_0(this.list_3[i].gclass1414_0, ref this.list_2[i].double_0) | Class12.smethod_0(this.list_3[i].gclass1414_1, ref this.list_2[i].double_1));
		}
		if (flag2)
		{
			Class152.Set(this.list_2);
			this.Refresh();
		}
	}

	// Token: 0x06002644 RID: 9796 RVA: 0x000DBB0C File Offset: 0x000D9D0C
	private static bool smethod_0(GClass1414 gclass1414_0, ref double double_0)
	{
		double num;
		if (!double.TryParse((gclass1414_0.GetText() ?? string.Empty).Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out num) || double.IsNaN(num) || double.IsInfinity(num))
		{
			return false;
		}
		num = Math.Max(-100.0, Math.Min(13.0, Math.Round(num, 2)));
		if (Math.Abs(num - double_0) < 0.001)
		{
			return false;
		}
		double_0 = num;
		return true;
	}

	// Token: 0x06002645 RID: 9797 RVA: 0x0001DF94 File Offset: 0x0001C194
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		return !this.list_3.Exists((Class12.Class19 class19_0) => class19_0.gclass1414_0.method_0() || class19_0.gclass1414_1.method_0()) && base.OnKeyDown(genum104_0);
	}

	// Token: 0x06002646 RID: 9798 RVA: 0x000DBB9C File Offset: 0x000D9D9C
	protected override void Dispose(bool bool_7)
	{
		foreach (Class12.Class19 @class in this.list_3)
		{
			@class.gclass1414_0.Dispose();
			@class.gclass1414_1.Dispose();
		}
		base.Dispose(bool_7);
	}

	// Token: 0x04001B2B RID: 6955
	private static int int_0;

	// Token: 0x04001B2C RID: 6956
	private readonly List<Class152.Class153> list_2 = Class152.Get();

	// Token: 0x04001B2D RID: 6957
	private readonly List<Class12.Class19> list_3 = new List<Class12.Class19>();

	// Token: 0x04001B2E RID: 6958
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04001B2F RID: 6959
	private GClass1401 gclass1401_0;

	// Token: 0x04001B30 RID: 6960
	private bool bool_5;

	// Token: 0x04001B31 RID: 6961
	private bool bool_6;

	// Token: 0x020004DF RID: 1247
	[Attribute2]
	private sealed class Class19
	{
		// Token: 0x04001B32 RID: 6962
		public GClass1414 gclass1414_0;

		// Token: 0x04001B33 RID: 6963
		public GClass1414 gclass1414_1;

		// Token: 0x04001B34 RID: 6964
		public GClass1401 gclass1401_0;

		// Token: 0x04001B35 RID: 6965
		public GClass1367 gclass1367_0;
	}
}
