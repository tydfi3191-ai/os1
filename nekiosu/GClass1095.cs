using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// Token: 0x02000804 RID: 2052
[Attribute2]
public abstract class GClass1095 : GClass1094, IDisposable
{
	// Token: 0x06003B7C RID: 15228 RVA: 0x00189900 File Offset: 0x00187B00
	internal virtual void LoadComboColours(bool bool_3)
	{
		this.list_2.Clear();
		for (int i = 1; i <= 8; i++)
		{
			GStruct88 gstruct = GClass651.smethod_18("Combo" + i.ToString(), this.gclass1051_0.method_0());
			if (gstruct.A != 0)
			{
				this.list_2.Add(gstruct);
			}
		}
		if (!bool_3)
		{
			return;
		}
		List<GStruct88> list = new List<GStruct88>();
		foreach (GStruct88 gstruct2 in this.list_2)
		{
			list.Add(new GStruct88(80 + gstruct2.R / 2, 80 + gstruct2.G / 2, 80 + gstruct2.B / 2));
		}
		this.list_2 = list;
	}

	// Token: 0x06003B7D RID: 15229 RVA: 0x0002AE71 File Offset: 0x00029071
	protected virtual bool UsesComboColours()
	{
		return GClass1507.smethod_4().method_2() != GEnum149.Taiko;
	}

	// Token: 0x06003B7E RID: 15230 RVA: 0x001899E0 File Offset: 0x00187BE0
	private static bool smethod_0(List<GClass1056> list_7)
	{
		for (int i = 1; i < list_7.Count; i++)
		{
			if (list_7[i - 1].CompareTo(list_7[i]) > 0)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003B7F RID: 15231 RVA: 0x00189A1C File Offset: 0x00187C1C
	internal void method_0(bool bool_3)
	{
		if (this.list_3 == null)
		{
			this.int_18 = 0;
			return;
		}
		this.int_18 = this.list_3.Count;
		if (bool_3 && !GClass1095.smethod_0(this.list_3))
		{
			GClass1056[] collection = GClass15.StableSortedCopy<GClass1056>(this.list_3);
			this.list_3.Clear();
			this.list_3.AddRange(collection);
		}
		int num = 0;
		int num2 = 0;
		bool flag = false;
		int num3 = -1;
		int count = this.list_2.Count;
		int count2 = this.gclass635_0.list_0.Count;
		for (int i = 0; i < this.int_18; i++)
		{
			GClass1056 gclass = this.list_3[i];
			while (num3 + 1 < count2 && this.gclass635_0.list_0[num3 + 1].int_0 < gclass.int_0)
			{
				num3++;
				gclass.SetNewCombo(true);
			}
			int num4 = this.gclass1051_0.method_0() ? gclass.int_4 : 0;
			if (gclass.HasObjectType(GEnum165.Spinner))
			{
				if (this.gclass1051_0.int_6 <= 8)
				{
					flag = true;
				}
				else if (gclass.IsNewCombo())
				{
					num += num4;
					flag = true;
				}
			}
			else if (!flag && (gclass.genum165_0 & GEnum165.NewCombo) <= (GEnum165)0 && (i != 0 || gclass is GClass1072))
			{
				gclass.SetComboNumber(++num2);
			}
			else
			{
				num2 = 1;
				gclass.SetComboNumber(1);
				num += num4 + 1;
				flag = false;
			}
			if (count > 0 && this.UsesComboColours())
			{
				gclass.SetComboColour(this.list_2[num % count]);
				gclass.int_5 = num % count;
			}
		}
		if (this.int_18 > 0)
		{
			this.list_3[this.int_18 - 1].bool_0 = true;
		}
	}

	// Token: 0x06003B80 RID: 15232 RVA: 0x00189BDC File Offset: 0x00187DDC
	internal void method_1(GClass1056 gclass1056_2)
	{
		int num = this.list_3.IndexOf(gclass1056_2);
		if (num < 0)
		{
			return;
		}
		if (!(gclass1056_2 is GClass1062))
		{
			if (num == 0)
			{
				return;
			}
			num--;
			if (!(this.list_3[num] is GClass1062))
			{
				return;
			}
		}
		for (int i = num; i > 0; i--)
		{
			if (!(this.list_3[i] is GClass1062))
			{
				i++;
				IL_87:
				while (i < this.int_18)
				{
					if (!(this.list_3[i] is GClass1062))
					{
						this.list_3[i].SetNewCombo(true);
						return;
					}
					if (this.list_3[i].IsNewCombo())
					{
						return;
					}
					i++;
				}
				return;
			}
		}
		goto IL_87;
	}

	// Token: 0x06003B81 RID: 15233 RVA: 0x00189C90 File Offset: 0x00187E90
	internal void method_2()
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < this.list_3.Count; i++)
		{
			GClass1056 gclass = this.list_3[i];
			if (!gclass.HasObjectType(GEnum165.Spinner))
			{
				if (flag && !flag2)
				{
					gclass.SetNewCombo(true);
				}
				flag = false;
				flag2 = false;
			}
			else
			{
				flag2 |= gclass.IsNewCombo();
			}
		}
	}

	// Token: 0x06003B82 RID: 15234 RVA: 0x0002AE83 File Offset: 0x00029083
	public bool method_3()
	{
		return this.gclass1056_1 == null || this.gclass1056_1 is GClass1062 || this.gclass1056_1 is GClass1073;
	}

	// Token: 0x06003B83 RID: 15235 RVA: 0x00189CEC File Offset: 0x00187EEC
	internal GClass1095(bool bool_3)
	{
		if (bool_3)
		{
			this.gclass1405_0 = new GClass1405(this.UsesFullWindowCoordinates())
			{
				bool_6 = false
			};
			this.gclass1405_0.method_22();
			List<GClass1095> obj = GClass1095.list_0;
			lock (obj)
			{
				GClass1095.list_0.Add(this);
			}
		}
		if (this.gclass1405_0 != null && GClass1187.genum113_1 != GEnum113.Edit)
		{
			this.gclass1405_0.bool_4 = true;
		}
	}

	// Token: 0x06003B84 RID: 15236 RVA: 0x0002AEAA File Offset: 0x000290AA
	internal void method_4(GClass1051 gclass1051_1, GEnum148 genum148_1)
	{
		this.gclass1051_0 = gclass1051_1;
		this.gclass615_0 = genum148_1;
		this.gclass1083_0 = this.CreateHitObjectFactory();
		this.OnBeatmapChanged();
	}

	// Token: 0x06003B85 RID: 15237 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void OnBeatmapChanged()
	{
	}

	// Token: 0x06003B86 RID: 15238 RVA: 0x0002AED1 File Offset: 0x000290D1
	public override GClass1050 GetBeatmap()
	{
		return this.gclass1051_0;
	}

	// Token: 0x06003B87 RID: 15239 RVA: 0x00189DB0 File Offset: 0x00187FB0
	public override List<GClass1055> CloneHitObjectData()
	{
		List<GClass1055> list = new List<GClass1055>();
		foreach (GClass1056 gclass in this.list_3)
		{
			list.Add(gclass.Clone());
		}
		return list;
	}

	// Token: 0x06003B88 RID: 15240 RVA: 0x000090C4 File Offset: 0x000072C4
	protected virtual bool UsesFullWindowCoordinates()
	{
		return false;
	}

	// Token: 0x06003B89 RID: 15241
	internal abstract GClass1083 CreateHitObjectFactory();

	// Token: 0x06003B8A RID: 15242 RVA: 0x00189E10 File Offset: 0x00188010
	internal void method_5()
	{
		this.int_18 = 0;
		this.int_4 = 0;
		this.int_5 = 0;
		this.list_6.Clear();
		GClass1405 gclass = this.gclass1405_0;
		if (gclass != null)
		{
			gclass.method_14(true);
		}
		if (this.list_3 == null)
		{
			return;
		}
		foreach (GClass1056 gclass2 in this.list_3)
		{
			gclass2.StopHitSounds();
			gclass2.Dispose();
		}
		this.list_3.Clear();
	}

	// Token: 0x06003B8B RID: 15243 RVA: 0x00189EB0 File Offset: 0x001880B0
	public virtual void Dispose()
	{
		Class114 @class = this.class114_0;
		if (@class != null)
		{
			@class.Dispose();
		}
		this.class114_0 = null;
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.Dispose();
			List<GClass1095> obj = GClass1095.list_0;
			lock (obj)
			{
				GClass1095.list_0.Remove(this);
			}
		}
		this.method_5();
		GClass635 gclass = this.gclass635_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		Dictionary<string, string> dictionary = this.dictionary_0;
		if (dictionary != null)
		{
			dictionary.Clear();
		}
		this.list_3 = null;
	}

	// Token: 0x06003B8C RID: 15244 RVA: 0x0002AED9 File Offset: 0x000290D9
	internal void method_6()
	{
		this.gclass1405_0.method_21();
	}

	// Token: 0x06003B8D RID: 15245 RVA: 0x0002AEE7 File Offset: 0x000290E7
	protected internal virtual void PrepareHitObjects()
	{
		if (GClass1187.genum113_1 != GEnum113.Edit)
		{
			this.int_18 = this.list_3.Count;
			this.method_25();
			this.method_9();
			this.method_29(0, -1);
		}
	}

	// Token: 0x06003B8E RID: 15246 RVA: 0x0002AF16 File Offset: 0x00029116
	internal virtual void ResetConversionState()
	{
		this.random_0 = null;
		this.random_1 = null;
	}

	// Token: 0x06003B8F RID: 15247 RVA: 0x00189F50 File Offset: 0x00188150
	internal GEnum223 method_7(GEnum223 genum223_0)
	{
		if (this.gclass1116_0 == null || !(this is GClass1096))
		{
			return genum223_0;
		}
		bool flag = (genum223_0 & (GEnum223.Whistle | GEnum223.Clap)) > GEnum223.None;
		bool flag3;
		if (this.gclass1116_0.gclass1115_0 != null)
		{
			if (this.random_0 == null)
			{
				this.random_0 = new Random(this.gclass1116_0.gclass1115_0.int_0);
				this.random_1 = new Random(this.gclass1116_0.gclass1115_0.int_0 * 31 + 17);
			}
			bool flag2 = this.random_0.Next(2) != 0;
			if (!this.gclass1116_0.gclass1115_0.HasDefaultStrength && this.random_1.Next(100) >= this.gclass1116_0.gclass1115_0.int_4)
			{
				return genum223_0;
			}
			flag3 = flag2;
		}
		else
		{
			if (this.gclass1116_0.nullable_0 == null)
			{
				return genum223_0;
			}
			flag3 = !flag;
		}
		if (flag3 == flag)
		{
			return genum223_0;
		}
		if (!flag3)
		{
			return genum223_0 & ~(GEnum223.Whistle | GEnum223.Clap);
		}
		return genum223_0 | GEnum223.Clap;
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x06003B90 RID: 15248 RVA: 0x0002AF26 File Offset: 0x00029126
	internal GClass971 RandomLayoutForDifficulty
	{
		get
		{
			if (this.gclass1116_0 != null && this.gclass1116_0.gclass1115_0 != null)
			{
				return this.gclass971_0;
			}
			return null;
		}
	}

	// Token: 0x06003B91 RID: 15249 RVA: 0x0002AF45 File Offset: 0x00029145
	internal void method_8()
	{
		this.method_9();
	}

	// Token: 0x06003B92 RID: 15250 RVA: 0x0018A044 File Offset: 0x00188244
	private void method_9()
	{
		if (this.gclass1116_0 != null && this.gclass1116_0.gclass1115_0 != null && !this.bool_2 && this.gclass1051_0 != null && this.gclass1051_0.method_2() == GEnum149.Osu && this is GClass1097)
		{
			GEnum148 genum = this.gclass615_0 & GEnum148.HardRock;
			if (this.gclass971_0 == null || this.genum148_0 != genum || this.gclass1115_0 == null || this.gclass1115_0.int_0 != this.gclass1116_0.gclass1115_0.int_0 || this.gclass1115_0.float_3 != this.gclass1116_0.gclass1115_0.float_3)
			{
				this.bool_2 = true;
				try
				{
					if (this.gclass971_0 != null)
					{
						this.gclass971_0 = null;
						this.method_10();
						this.method_25();
					}
					this.gclass971_0 = GClass971.smethod_0(this, this.gclass1116_0.gclass1115_0.int_0, this.gclass1116_0.gclass1115_0.float_3);
					this.genum148_0 = genum;
					this.gclass1115_0 = this.gclass1116_0.gclass1115_0;
					this.method_10();
					this.method_25();
				}
				finally
				{
					this.bool_2 = false;
				}
			}
			GStruct84 gstruct84_ = new GStruct84(this.float_1, this.float_1);
			foreach (GClass1056 gclass in this.list_3)
			{
				if (gclass.int_6 < this.gclass971_0.gclass972_0.Length && this.gclass971_0.gclass972_0[gclass.int_6] != null)
				{
					gclass.int_3 = this.gclass971_0.gclass972_0[gclass.int_6].int_0;
					gclass.SetPosition(gclass.gstruct84_1 - (float)gclass.int_3 * gstruct84_, true);
				}
			}
			return;
		}
	}

	// Token: 0x06003B93 RID: 15251 RVA: 0x0018A240 File Offset: 0x00188440
	private static List<GStruct84> smethod_1(string string_0, int int_20, int int_21, double double_2, bool bool_3, bool bool_4, GClass971.GClass972 gclass972_0)
	{
		Class86 @class = Class86.smethod_0(string_0, int_20, int_21, double_2, bool_3, bool_4);
		foreach (float f in gclass972_0.list_0)
		{
			if (float.IsNaN(f))
			{
				@class.method_0();
			}
			else
			{
				@class.method_1(f);
			}
		}
		List<GStruct84> list = new List<GStruct84>();
		foreach (GStruct84 gstruct in @class.CalculatedPath)
		{
			if (list.Count == 0 || list[list.Count - 1] != gstruct)
			{
				list.Add(gstruct);
			}
		}
		if (list.Count >= 2 && @class.Distance > 1E-07)
		{
			return list;
		}
		return null;
	}

	// Token: 0x06003B94 RID: 15252 RVA: 0x0018A33C File Offset: 0x0018853C
	private void method_10()
	{
		if (this.action_0 != null)
		{
			this.method_5();
			this.method_35(GEnum217.HitObjects, false, true, true);
			this.int_18 = this.list_3.Count;
			this.action_0();
			return;
		}
		GClass1405 gclass = this.gclass1405_0;
		if (gclass != null)
		{
			gclass.method_1(true);
		}
		this.method_5();
		this.method_35((GEnum217)66, false, false, false);
		this.method_0(false);
		this.int_18 = this.list_3.Count;
		GClass1405 gclass2 = this.gclass1405_0;
		if (gclass2 != null)
		{
			gclass2.method_1(false);
		}
		this.method_11();
	}

	// Token: 0x170002AA RID: 682
	// (get) Token: 0x06003B95 RID: 15253 RVA: 0x0018A3D4 File Offset: 0x001885D4
	internal int StackingPreemptTime
	{
		get
		{
			if (this.int_0 >= 86400000 && this.gclass1051_0 != null)
			{
				return (int)this.GetDifficultyRange((double)this.gclass1051_0.float_0, 1800.0, 1200.0, 450.0);
			}
			return this.int_0;
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x06003B96 RID: 15254 RVA: 0x0002AF4D File Offset: 0x0002914D
	internal bool IsInfiniteApproach
	{
		get
		{
			return this.int_0 >= 86400000;
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x06003B97 RID: 15255 RVA: 0x0002AF5F File Offset: 0x0002915F
	internal int HiddenPreemptTime
	{
		get
		{
			return this.StackingPreemptTime;
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x06003B98 RID: 15256 RVA: 0x0002AF67 File Offset: 0x00029167
	internal int LeadInPreemptTime
	{
		get
		{
			if (!this.IsInfiniteApproach)
			{
				return this.int_0;
			}
			return 1800;
		}
	}

	// Token: 0x06003B99 RID: 15257 RVA: 0x0018A42C File Offset: 0x0018862C
	internal void method_11()
	{
		if (this.gclass1405_0 != null && this.int_0 >= 86400000)
		{
			if (GClass1187.genum113_1 == GEnum113.Play)
			{
				this.gclass1405_0.bool_4 = false;
				this.gclass1405_0.method_2();
				Class155.Apply(this.gclass1405_0, this.gclass1051_0);
				if (this.class114_0 == null)
				{
					this.class114_0 = new Class114(this);
				}
				this.class114_0.method_0();
				return;
			}
		}
	}

	// Token: 0x06003B9A RID: 15258 RVA: 0x0002AF7D File Offset: 0x0002917D
	internal bool method_12()
	{
		return this.int_0 >= 86400000 || (GClass1187.genum113_1 == GEnum113.Play && GClass1486.gclass1491_48.method_0());
	}

	// Token: 0x06003B9B RID: 15259 RVA: 0x0002AFA2 File Offset: 0x000291A2
	internal float method_13(GEnum170 genum170_0, float float_4)
	{
		GClass1118 gclass = this.gclass1118_0;
		if (gclass == null)
		{
			return float_4;
		}
		return gclass.Apply(genum170_0, float_4);
	}

	// Token: 0x06003B9C RID: 15260 RVA: 0x0018A4A0 File Offset: 0x001886A0
	public static void smethod_2(bool bool_3)
	{
		List<GClass1095> obj = GClass1095.list_0;
		lock (obj)
		{
			foreach (GClass1095 gclass in GClass1095.list_0)
			{
				gclass.RecalculateDifficulty(bool_3, true, true);
			}
		}
	}

	// Token: 0x06003B9D RID: 15261 RVA: 0x0018A51C File Offset: 0x0018871C
	public override double GetSliderVelocityAt(int int_20)
	{
		double num = this.gclass1051_0.method_87((double)int_20, true);
		if (num > 0.0)
		{
			return this.double_0 * this.gclass1051_0.double_1 * (1000.0 / num);
		}
		return this.double_0 * this.gclass1051_0.double_1;
	}

	// Token: 0x06003B9E RID: 15262 RVA: 0x0002AFB7 File Offset: 0x000291B7
	public static double smethod_3(double double_2, GEnum148 genum148_1)
	{
		return double_2 * GClass1124.smethod_18(genum148_1);
	}

	// Token: 0x06003B9F RID: 15263 RVA: 0x0002AFC1 File Offset: 0x000291C1
	public static double smethod_4(double double_2)
	{
		return GClass1095.smethod_3(double_2, GClass942.genum148_0);
	}

	// Token: 0x06003BA0 RID: 15264 RVA: 0x0002AFCE File Offset: 0x000291CE
	public static double smethod_5(double double_2, GEnum148 genum148_1)
	{
		return double_2 / GClass1124.smethod_18(genum148_1);
	}

	// Token: 0x06003BA1 RID: 15265 RVA: 0x0002AFD8 File Offset: 0x000291D8
	public static double smethod_6(double double_2)
	{
		return GClass1095.smethod_5(double_2, GClass942.genum148_0);
	}

	// Token: 0x06003BA2 RID: 15266 RVA: 0x0018A578 File Offset: 0x00188778
	public static double smethod_7(double double_2, double double_3, GEnum148 genum148_1)
	{
		if (GClass1187.genum113_1 != GEnum113.Edit && (genum148_1 & GEnum148.Easy) > GEnum148.None)
		{
			double_2 = Math.Max(0.0, double_2 / 2.0);
		}
		if (GClass1187.genum113_1 != GEnum113.Edit && (genum148_1 & GEnum148.HardRock) > GEnum148.None)
		{
			double_2 = Math.Min(10.0, double_2 * double_3);
		}
		return double_2;
	}

	// Token: 0x06003BA3 RID: 15267 RVA: 0x0002AFE5 File Offset: 0x000291E5
	public static double smethod_8(double double_2, double double_3)
	{
		return GClass1095.smethod_7(double_2, double_3, GClass942.genum148_0);
	}

	// Token: 0x06003BA4 RID: 15268 RVA: 0x0002AFF3 File Offset: 0x000291F3
	public override double GetNormalizedDifficulty(double double_2)
	{
		return (GClass1095.smethod_7(double_2, 1.3, this.gclass615_0) - 5.0) / 5.0;
	}

	// Token: 0x06003BA5 RID: 15269 RVA: 0x0018A5D4 File Offset: 0x001887D4
	public override double GetDifficultyRange(double double_2, double double_3, double double_4, double double_5)
	{
		double_2 = GClass1095.smethod_7(double_2, 1.4, this.gclass615_0);
		if (double_2 > 5.0)
		{
			return double_4 + (double_5 - double_4) * (double_2 - 5.0) / 5.0;
		}
		if (double_2 < 5.0)
		{
			return double_4 - (double_4 - double_3) * (5.0 - double_2) / 5.0;
		}
		return double_4;
	}

	// Token: 0x06003BA6 RID: 15270 RVA: 0x0018A650 File Offset: 0x00188850
	internal virtual void RecalculateDifficulty(bool bool_3, bool bool_4, bool bool_5)
	{
		if (this.gclass1051_0 != null)
		{
			this.double_0 = 100.0 * this.gclass1051_0.double_0 / this.gclass1051_0.double_1;
			this.double_1 = Math.Max(1.0, this.GetDifficultyRange((double)this.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 3.0, 5.0, 7.5));
			this.int_1 = (int)this.GetDifficultyRange((double)this.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 200.0, 150.0, 100.0);
			this.int_2 = (int)this.GetDifficultyRange((double)this.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 140.0, 100.0, 60.0);
			this.int_3 = (int)this.GetDifficultyRange((double)this.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 80.0, 50.0, 20.0);
			float num = this.method_13(GEnum170.ApproachRate, this.gclass1051_0.float_0);
			this.int_0 = (GClass1117.smethod_0(num) ? 86400000 : ((int)this.GetDifficultyRange((double)num, 1800.0, 1200.0, 450.0)));
			this.float_3 = (float)((double)(GClass1187.gclass1387_0.method_0() / 8f) * (1.0 - 0.699999988079071 * this.GetNormalizedDifficulty((double)this.method_13(GEnum170.CircleSize, this.gclass1051_0.float_1))));
			this.float_0 = this.float_3 / 2f / GClass1187.gclass1387_0.method_8() * 1.00041f;
			this.int_14 = (int)((float)this.int_0 * 2f / 3f);
			if (bool_4)
			{
				GClass1519.smethod_69(true);
			}
			this.float_2 = this.float_3 / (float)GClass1095.int_9;
			if (this.gclass1405_0 != null)
			{
				this.gclass1405_0.float_4 = this.float_2;
			}
			this.float_1 = this.float_0 / 10f;
			if (bool_3)
			{
				this.method_15(false);
			}
		}
	}

	// Token: 0x06003BA7 RID: 15271 RVA: 0x0018A8A8 File Offset: 0x00188AA8
	internal void method_14(bool bool_3, bool bool_4)
	{
		GClass1095.GClass1090 timingQuery = new GClass1095.GClass1090();
		timingQuery.bool_0 = bool_3;
		timingQuery.int_0 = (int)GClass1519.smethod_78();
		timingQuery.int_1 = (int)((GClass1519.smethod_80().Count - 1 > GClass1519.int_18) ? GClass1519.smethod_80()[GClass1519.int_18 + 1].double_1 : ((double)GClass1519.smethod_8()));
		if (this.list_3 == null)
		{
			return;
		}
		List<GClass1056> list = this.list_3.FindAll((GClass1056 gclass1056_0) => gclass1056_0.int_0 >= timingQuery.int_0 && gclass1056_0.int_1 <= timingQuery.int_1 && gclass1056_0.HasObjectType(GEnum165.Slider) && (!timingQuery.bool_0 || gclass1056_0.IsActive()));
		if (GClass1187.genum113_1 == GEnum113.Edit && list.Count > 0)
		{
			GClass572.gclass572_0.gclass902_0.method_23<GClass1056>(list, false);
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			GClass1058 gclass = (GClass1058)list[i];
			if (bool_4)
			{
				gclass.double_0 = 0.0;
			}
			gclass.RebuildPathAndTiming(true);
		}
	}

	// Token: 0x06003BA8 RID: 15272 RVA: 0x0018A9A0 File Offset: 0x00188BA0
	internal void method_15(bool bool_3)
	{
		if (this.list_3 == null)
		{
			return;
		}
		List<GClass1056> list = this.list_3.FindAll(new Predicate<GClass1056>(GClass1095.GClass1089.Instance.method_0));
		if (GClass1187.genum113_1 == GEnum113.Edit && list.Count > 0)
		{
			GClass572 gclass572_ = GClass572.gclass572_0;
			if (gclass572_ != null)
			{
				GClass902 gclass902_ = gclass572_.gclass902_0;
				if (gclass902_ != null)
				{
					gclass902_.method_23<GClass1056>(list, false);
				}
			}
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			GClass1058 gclass = (GClass1058)list[i];
			if (bool_3)
			{
				gclass.double_0 = 0.0;
			}
			gclass.RebuildPathAndTiming(true);
		}
	}

	// Token: 0x06003BA9 RID: 15273 RVA: 0x0018AA3C File Offset: 0x00188C3C
	internal GClass1056 method_16()
	{
		GClass1056 result = null;
		this.int_5 = 0;
		this.int_4 = 0;
		foreach (GClass1056 gclass in this.list_3)
		{
			if (this.method_17(gclass, true))
			{
				result = gclass;
			}
		}
		return result;
	}

	// Token: 0x06003BAA RID: 15274 RVA: 0x0002B023 File Offset: 0x00029223
	internal bool method_17(GClass1056 gclass1056_2, bool bool_3)
	{
		if (gclass1056_2.GetDuration() > this.int_4)
		{
			if (bool_3)
			{
				this.int_5 = 1;
				this.int_4 = gclass1056_2.GetDuration();
			}
			return true;
		}
		if (bool_3)
		{
			this.int_5++;
		}
		return false;
	}

	// Token: 0x06003BAB RID: 15275 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void AddCircleReplacingContainingObject(GClass1056 gclass1056_2)
	{
	}

	// Token: 0x06003BAC RID: 15276 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void RemoveContainingObject(GClass1056 gclass1056_2)
	{
	}

	// Token: 0x06003BAD RID: 15277 RVA: 0x0018AAA8 File Offset: 0x00188CA8
	internal virtual void AddHitObject(GClass1056 gclass1056_2, bool bool_3, bool bool_4)
	{
		GClass1095.GClass1091 gclass = new GClass1095.GClass1091();
		gclass.gclass1056_0 = gclass1056_2;
		if (bool_3)
		{
			GClass1056 gclass2 = this.list_4.Find(new Predicate<GClass1056>(gclass.method_0));
			if (gclass2 != null)
			{
				this.list_5.Add(gclass2);
				this.method_19(gclass2, false);
			}
		}
		int i = this.list_3.BinarySearch(gclass.gclass1056_0);
		if (i < 0)
		{
			i = ~i;
		}
		if (gclass.gclass1056_0.IsNewCombo() && i > 0)
		{
			this.list_3[i - 1].bool_0 = true;
		}
		while (i < this.list_3.Count)
		{
			if (this.list_3[i].int_0 != gclass.gclass1056_0.int_0)
			{
				break;
			}
			i++;
		}
		this.method_17(gclass.gclass1056_0, true);
		this.list_3.Insert(i, gclass.gclass1056_0);
		this.gclass1056_1 = gclass.gclass1056_0;
		if (bool_4 && this.gclass1405_0 != null)
		{
			this.gclass1405_0.method_13<GClass1360>(gclass.gclass1056_0.list_1);
		}
		this.int_18++;
	}

	// Token: 0x06003BAE RID: 15278 RVA: 0x0018ABC4 File Offset: 0x00188DC4
	internal void method_18(GClass1056[] gclass1056_2)
	{
		foreach (GClass1056 gclass1056_3 in gclass1056_2)
		{
			this.method_19(gclass1056_3, false);
		}
		this.method_0(false);
	}

	// Token: 0x06003BAF RID: 15279 RVA: 0x0018ABF8 File Offset: 0x00188DF8
	internal bool method_19(GClass1056 gclass1056_2, bool bool_3)
	{
		if (gclass1056_2 == null)
		{
			return false;
		}
		this.gclass1405_0.method_19<GClass1360>(gclass1056_2.list_1);
		bool flag = this.list_3.Remove(gclass1056_2);
		if (flag)
		{
			if (gclass1056_2.GetDuration() == this.int_4)
			{
				this.int_5--;
				if (this.int_5 == 0)
				{
					this.method_16();
				}
			}
			this.int_18--;
		}
		this.list_4.Remove(gclass1056_2);
		if (bool_3)
		{
			this.method_0(false);
		}
		if (GClass1187.genum113_1 != GEnum113.Edit)
		{
			gclass1056_2.Dispose();
		}
		return flag;
	}

	// Token: 0x06003BB0 RID: 15280 RVA: 0x0002B05D File Offset: 0x0002925D
	protected internal virtual void AddCircle(GClass1067 gclass1067_0)
	{
		this.AddHitObject(gclass1067_0, false, true);
	}

	// Token: 0x06003BB1 RID: 15281 RVA: 0x0002B05D File Offset: 0x0002925D
	protected internal virtual void AddSpinner(GClass1062 gclass1062_0)
	{
		this.AddHitObject(gclass1062_0, false, true);
	}

	// Token: 0x06003BB2 RID: 15282 RVA: 0x0002B05D File Offset: 0x0002925D
	protected internal virtual void AddSlider(GClass1057 gclass1057_0)
	{
		this.AddHitObject(gclass1057_0, false, true);
	}

	// Token: 0x06003BB3 RID: 15283 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool UsesComboEndJudgements()
	{
		return true;
	}

	// Token: 0x06003BB4 RID: 15284 RVA: 0x0018AC88 File Offset: 0x00188E88
	internal void method_20(GClass1095.GDelegate87 gdelegate87_1)
	{
		GClass1095.GDelegate87 gdelegate = this.gdelegate87_0;
		GClass1095.GDelegate87 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1095.GDelegate87 value = (GClass1095.GDelegate87)Delegate.Combine(gdelegate2, gdelegate87_1);
			gdelegate = Interlocked.CompareExchange<GClass1095.GDelegate87>(ref this.gdelegate87_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06003BB5 RID: 15285 RVA: 0x0018ACC0 File Offset: 0x00188EC0
	internal void method_21(GClass1095.GDelegate87 gdelegate87_1)
	{
		GClass1095.GDelegate87 gdelegate = this.gdelegate87_0;
		GClass1095.GDelegate87 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1095.GDelegate87 value = (GClass1095.GDelegate87)Delegate.Remove(gdelegate2, gdelegate87_1);
			gdelegate = Interlocked.CompareExchange<GClass1095.GDelegate87>(ref this.gdelegate87_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06003BB6 RID: 15286 RVA: 0x0002B068 File Offset: 0x00029268
	protected void method_22(GEnum162 genum162_0, string string_0, GClass1056 gclass1056_2)
	{
		if (this.gdelegate87_0 != null)
		{
			this.gdelegate87_0(genum162_0, string_0, gclass1056_2);
		}
	}

	// Token: 0x06003BB7 RID: 15287 RVA: 0x0018ACF8 File Offset: 0x00188EF8
	internal virtual GEnum162 JudgeHitObject(GClass1056 gclass1056_2)
	{
		if (gclass1056_2.bool_1)
		{
			return (GEnum162)0;
		}
		this.gclass1056_0 = gclass1056_2;
		GEnum162 genum = gclass1056_2.GetOrCalculateJudgement();
		int num = this.list_3.BinarySearch(gclass1056_2);
		this.int_17 = ((num < 0) ? (~num) : num);
		if (genum == (GEnum162)0)
		{
			return genum;
		}
		bool flag = false;
		string text = string.Empty;
		if (GClass567.gclass934_0 != null && (this.gclass615_0 & GEnum148.Perfect) > GEnum148.None)
		{
			GEnum162 genum2 = genum & (GEnum162)520095494;
			if (genum2 - (GEnum162)256 <= 1 || genum2 - (GEnum162)512 <= 2)
			{
				genum = (GEnum162)(-131072);
			}
		}
		GStruct88 white = GStruct88.White;
		int num2 = 0;
		string str;
		if (genum < (GEnum162)0)
		{
			str = "hit0";
		}
		else
		{
			GEnum162 genum3 = genum & (GEnum162)520095494;
			if (genum3 <= (GEnum162)512)
			{
				if (genum3 == (GEnum162)256)
				{
					str = "hit50";
					num2 = 50;
					new GStruct88(byte.MaxValue, 216, 95);
					goto IL_1C2;
				}
				if (genum3 == (GEnum162)512)
				{
					str = "hit100";
					num2 = 100;
					new GStruct88(129, byte.MaxValue, 95);
					goto IL_1C2;
				}
			}
			else
			{
				if (genum3 == (GEnum162)514)
				{
					str = "hit100k";
					num2 = 100;
					new GStruct88(129, byte.MaxValue, 95);
					goto IL_1C2;
				}
				switch (genum3)
				{
				case (GEnum162)1024:
					str = "hit300";
					num2 = 300;
					new GStruct88(69, byte.MaxValue, byte.MaxValue);
					goto IL_1C2;
				case (GEnum162)1026:
					str = "hit300k";
					num2 = 300;
					new GStruct88(69, byte.MaxValue, byte.MaxValue);
					goto IL_1C2;
				case (GEnum162)1028:
					str = "hit300g";
					num2 = 300;
					new GStruct88(69, byte.MaxValue, byte.MaxValue);
					goto IL_1C2;
				}
			}
			str = string.Empty;
		}
		IL_1C2:
		if ((genum & (GEnum162)65536) > (GEnum162)0 && genum > (GEnum162)(-131072))
		{
			text = "k";
		}
		if (genum != (GEnum162)(-131072) && genum != (GEnum162)256)
		{
			if (genum == (GEnum162)512)
			{
				this.int_16++;
			}
		}
		else
		{
			this.int_15++;
		}
		if (this.UsesComboEndJudgements() && num >= 0 && (num == this.int_18 - 1 || (num < this.int_18 - 1 && this.list_3[num + 1].IsNewCombo())))
		{
			flag = true;
			bool flag2 = false;
			if (!(gclass1056_2 is GClass1063))
			{
				for (int i = num; i > -1; i--)
				{
					if (!this.list_3[i].bool_1)
					{
						flag2 = true;
						break;
					}
					if (this.list_3[i].IsNewCombo())
					{
						break;
					}
				}
			}
			if (genum > (GEnum162)0)
			{
				if (this.int_16 == 0 && this.int_15 == 0 && !flag2)
				{
					text = "g";
					genum |= (GEnum162)4;
				}
				else if (this.int_15 == 0 && !flag2)
				{
					text = "k";
					genum |= (GEnum162)2;
				}
				else
				{
					genum |= (GEnum162)1;
				}
			}
			this.int_16 = 0;
			this.int_15 = 0;
		}
		GClass1380 gclass = null;
		GClass1380[] judgementTextures = this.GetJudgementTextures(str + text);
		if (judgementTextures != null)
		{
			gclass = GClass1422.smethod_1("particle" + num2.ToString(), judgementTextures[0].genum199_0, null);
		}
		bool flag3 = false;
		float num3;
		if (GClass567.smethod_0() == GEnum149.Taiko)
		{
			num3 = 0.96f;
		}
		else if (gclass1056_2 is GClass1063)
		{
			num3 = GClass1405.smethod_2((float)(gclass1056_2.int_0 + 20));
		}
		else if (gclass == null && (gclass1056_2 is GClass1076 || gclass1056_2 is GClass1058))
		{
			num3 = GClass1405.smethod_3((float)(2000 + gclass1056_2.int_1 - 4));
		}
		else
		{
			flag3 = true;
			num3 = GClass1405.smethod_2((float)gclass1056_2.int_1);
		}
		GClass1362 gclass2 = new GClass1362(judgementTextures, (GEnum196)1, GEnum275.Centre, (GEnum263)2, gclass1056_2.GetEndPosition(), num3, false, GStruct88.White)
		{
			genum204_0 = GEnum204.LoopOnce
		};
		bool flag4 = gclass2.int_8 == 1;
		if (gclass != null && flag3 && genum > (GEnum162)0)
		{
			GClass1362 gclass3 = (GClass1362)gclass2.Clone();
			gclass3.float_0 = 1f;
			gclass3.bool_7 = true;
			gclass3.float_2 = 0.9f;
			gclass3.list_0.Add(new GClass1413(GEnum201.Scale, 0.6f, 1.1f, GClass1519.int_4, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 0.8), (GEnum264)0));
			gclass3.list_0.Add(new GClass1413(GEnum201.Scale, 1.1f, 0.9f, GClass1519.int_4 + GClass1095.int_11, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 1.2), (GEnum264)0));
			gclass3.list_0.Add(new GClass1413(GEnum201.Scale, 0.9f, 1.05f, GClass1519.int_4, GClass1519.int_4 + GClass1095.int_13 + GClass1095.int_12, (GEnum264)0));
			gclass3.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.5f, GClass1519.int_4 - 16, GClass1519.int_4 + 40, (GEnum264)1));
			gclass3.list_0.Add(new GClass1413(GEnum201.Fade, 0.5f, 0f, GClass1519.int_4 + 40, GClass1519.int_4 + 340, (GEnum264)0));
			this.gclass1405_0.method_11(gclass3);
		}
		if (genum > (GEnum162)0 && GClass1486.gclass1491_75 && this.UsesHitLighting())
		{
			GClass1360 gclass4 = new GClass1360(GClass1422.smethod_1("lighting", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)2, gclass1056_2.GetEndPosition(), 0f, false, gclass1056_2.gstruct88_0, null);
			if (!GClass651.smethod_20())
			{
				int num4;
				int num5;
				if (GClass567.bool_33 && !GClass1486.gclass1491_91)
				{
					if ((num4 = ((!GClass1486.gclass1491_40.method_0()) ? 1 : 0)) != 0)
					{
						num5 = 300;
						goto IL_59A;
					}
				}
				else
				{
					num4 = 0;
				}
				num5 = 600;
				IL_59A:
				int num6 = num5;
				float num7 = (num4 != 0) ? 2f : 1.85f;
				gclass4.list_0.Add(new GClass1413(GEnum201.Scale, 0.8f, num7, GClass1519.int_4, GClass1519.int_4 + num6, (GEnum264)1));
				gclass4.list_0.Add(new GClass1413(GEnum201.Scale, num7, 2.2f, GClass1519.int_4 + num6, GClass1519.int_4 + 1400, (GEnum264)0));
				gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4, GClass1519.int_4 + 1400, (GEnum264)0));
				gclass4.bool_7 = true;
				this.gclass1405_0.method_11(gclass4);
			}
			else
			{
				gclass4.list_0.Add(new GClass1413(GEnum201.Scale, 0.8f, 1.2f, GClass1519.int_4, GClass1519.int_4 + 600, (GEnum264)1));
				gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1519.int_4, GClass1519.int_4 + 200, (GEnum264)0));
				gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + 400, GClass1519.int_4 + 1400, (GEnum264)0));
				gclass4.bool_7 = true;
				this.gclass1405_0.method_11(gclass4);
			}
		}
		if (gclass != null && genum >= (GEnum162)0 && (this.gclass615_0 & GEnum148.Cinema) <= GEnum148.None && GClass567.smethod_0() == GEnum149.Osu)
		{
			this.gclass1405_0.method_11(new GClass1365(150, 70f, 0f, gclass, (GEnum196)1, GEnum275.Centre, (GEnum263)2, gclass1056_2.GetEndPosition(), 0f, true, GStruct88.White)
			{
				bool_7 = true
			});
		}
		bool flag5 = gclass1056_2.HasObjectType(GEnum165.Spinner);
		if (genum == (GEnum162)(-131072) && (!GClass567.bool_10 || GClass1486.gclass1491_22.method_0()) && !GClass567.bool_11)
		{
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1519.int_4, GClass1519.int_4 + GClass1095.int_11, (GEnum264)0));
			if (flag4)
			{
				if (GClass567.gclass934_0 != null && GClass1187.gclass1279_0.genum181_0 != GEnum181.Multiplaying && (this.gclass615_0 & GEnum148.SuddenDeath) > GEnum148.None)
				{
					gclass2.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 6f, GClass1519.int_4, GClass1519.int_4 + 600, (GEnum264)0));
				}
				else
				{
					gclass2.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1f, GClass1519.int_4, GClass1519.int_4 + GClass1095.int_11, (GEnum264)0));
				}
				float num8 = GClass1545.smethod_6(-0.15f, 0.15f);
				if (GClass651.smethod_20() && GClass567.smethod_0() == GEnum149.Osu)
				{
					gclass2.list_0.Add(new GClass1413(GEnum201.Movement, gclass1056_2.GetEndPosition() + new GStruct84(0f, -5f), gclass1056_2.GetEndPosition() + new GStruct84(0f, 40f), GClass1519.int_4, GClass1519.int_4 + GClass1095.int_13 + GClass1095.int_12, (GEnum264)2));
				}
				gclass2.list_0.Add(new GClass1413(GEnum201.Rotation, 0f, num8, GClass1519.int_4, GClass1519.int_4 + GClass1095.int_11, (GEnum264)0));
				gclass2.list_0.Add(new GClass1413(GEnum201.Rotation, num8, num8 * 2f, GClass1519.int_4 + GClass1095.int_11, GClass1519.int_4 + GClass1095.int_13 + GClass1095.int_12, (GEnum264)2));
			}
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + GClass1095.int_13, GClass1519.int_4 + GClass1095.int_13 + GClass1095.int_12, (GEnum264)0));
		}
		else if (genum > (GEnum162)0)
		{
			if (flag5 && !GClass651.smethod_20())
			{
				GClass1360 gclass5 = new GClass1360(GClass1422.smethod_1("spinner-osu", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)2, new GStruct84(320f, 180f), (GClass567.smethod_0() == GEnum149.Osu) ? 0f : num3, false, GStruct88.White, null);
				this.AnimateSpinnerJudgement(gclass5);
				this.gclass1405_0.method_11(gclass5);
			}
			this.AnimateHitJudgement(gclass2, flag4, gclass != null);
		}
		this.OnJudgementSpriteCreated(gclass2);
		this.gclass1405_0.method_11(gclass2);
		if (flag && text.Length == 0)
		{
			text = "b";
		}
		if (this.gdelegate87_0 != null)
		{
			this.gdelegate87_0(genum, text, gclass1056_2);
		}
		if (this.gclass635_0 != null)
		{
			this.gclass635_0.method_21(gclass1056_2);
		}
		return genum;
	}

	// Token: 0x06003BB8 RID: 15288 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void OnJudgementSpriteCreated(GClass1360 gclass1360_0)
	{
	}

	// Token: 0x06003BB9 RID: 15289 RVA: 0x0001EFE8 File Offset: 0x0001D1E8
	public virtual GClass1380[] GetJudgementTextures(string string_0)
	{
		return GClass1422.smethod_4(string_0, (GEnum199)7, true);
	}

	// Token: 0x06003BBA RID: 15290 RVA: 0x0018B714 File Offset: 0x00189914
	protected virtual void AnimateSpinnerJudgement(GClass1360 gclass1360_0)
	{
		gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1519.int_4, GClass1519.int_4 + GClass1095.int_11, (GEnum264)0));
		gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + GClass1095.int_13, GClass1519.int_4 + GClass1095.int_13 + GClass1095.int_12, (GEnum264)0));
		this.gclass1405_0.method_11(gclass1360_0);
	}

	// Token: 0x06003BBB RID: 15291 RVA: 0x0018B794 File Offset: 0x00189994
	protected virtual void AnimateHitJudgement(GClass1360 gclass1360_0, bool bool_3, bool bool_4)
	{
		gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1519.int_4, GClass1519.int_4 + (bool_4 ? 80 : GClass1095.int_11), (GEnum264)0));
		if (bool_3)
		{
			if (!bool_4)
			{
				gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 0.6f, 1.1f, GClass1519.int_4, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 0.8), (GEnum264)0));
				gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 1.1f, 0.9f, GClass1519.int_4 + GClass1095.int_11, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 1.2), (GEnum264)0));
				gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 0.9f, 1f, GClass1519.int_4 + GClass1095.int_11, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 1.4), (GEnum264)0));
			}
			else
			{
				gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 0.9f, 1.05f, GClass1519.int_4, GClass1519.int_4 + GClass1095.int_13 + GClass1095.int_12, (GEnum264)0));
			}
		}
		gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + GClass1095.int_13, GClass1519.int_4 + GClass1095.int_13 + GClass1095.int_12, (GEnum264)0));
	}

	// Token: 0x06003BBC RID: 15292 RVA: 0x0018B904 File Offset: 0x00189B04
	protected virtual void ProcessOverdueJudgement(GClass1056 gclass1056_2)
	{
		if (!GClass1328.bool_25 && GClass1328.smethod_0())
		{
			return;
		}
		if (gclass1056_2.HasObjectType(GEnum165.Slider))
		{
			GClass1058 gclass = (GClass1058)gclass1056_2;
			if (GClass1187.genum113_1 == GEnum113.Play)
			{
				if (gclass.int_0 + this.int_1 < GClass1519.int_4 && !gclass.IsHeadJudged() && GClass1187.genum113_1 == GEnum113.Play)
				{
					this.JudgeHitObject(gclass.gclass1076_0);
				}
				if (gclass._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B() <= GClass1519.int_4 && !gclass.bool_1)
				{
					this.JudgeHitObject(gclass);
					return;
				}
			}
		}
		else if (gclass1056_2.HasObjectType(GEnum165.Spinner))
		{
			if (gclass1056_2._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B() < GClass1519.int_4 && !gclass1056_2.bool_1 && GClass1187.genum113_1 == GEnum113.Play)
			{
				this.JudgeHitObject(gclass1056_2);
				return;
			}
		}
		else if (gclass1056_2.int_1 + this.int_1 < GClass1519.int_4 && !gclass1056_2.bool_1 && GClass1187.genum113_1 == GEnum113.Play)
		{
			this.JudgeHitObject(gclass1056_2);
		}
	}

	// Token: 0x06003BBD RID: 15293 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool UsesHitLighting()
	{
		return true;
	}

	// Token: 0x06003BBE RID: 15294 RVA: 0x0018B9E8 File Offset: 0x00189BE8
	public static void smethod_9(GStruct146 gstruct146_0)
	{
		List<GClass1095> obj = GClass1095.list_0;
		lock (obj)
		{
			if (GClass1095.list_0.Count > 0 && GClass1095.list_0[0].gclass635_0 != null)
			{
				GClass1095.list_0[0].gclass635_0.method_22(gstruct146_0);
			}
		}
	}

	// Token: 0x06003BBF RID: 15295 RVA: 0x0002B080 File Offset: 0x00029280
	internal int method_23()
	{
		if (GClass1187.genum113_1 == GEnum113.Edit && !GClass1486.gclass1491_67)
		{
			return 800;
		}
		return 0;
	}

	// Token: 0x06003BC0 RID: 15296 RVA: 0x0018BA58 File Offset: 0x00189C58
	internal static void smethod_10()
	{
		List<GClass1095> obj = GClass1095.list_0;
		lock (obj)
		{
			foreach (GClass1095 gclass in GClass1095.list_0)
			{
				if (GClass1187.genum113_1 == GEnum113.Edit)
				{
					for (int i = 0; i < gclass.int_18; i++)
					{
						if (gclass.list_3[i].bool_6)
						{
							gclass.list_3[i].PrepareRendering();
						}
					}
				}
				else if (GClass567.bool_36 || GClass1187.genum113_1 != GEnum113.Play)
				{
					foreach (GClass1056 gclass2 in gclass.list_4)
					{
						if (gclass2.bool_6)
						{
							gclass2.PrepareRendering();
						}
					}
					Class114 @class = gclass.class114_0;
					if (@class != null)
					{
						@class.method_1();
					}
				}
			}
		}
	}

	// Token: 0x06003BC1 RID: 15297 RVA: 0x0018BB84 File Offset: 0x00189D84
	internal static void smethod_11()
	{
		List<GClass1095> obj = GClass1095.list_0;
		lock (obj)
		{
			foreach (GClass1095 gclass in GClass1095.list_0)
			{
				foreach (GClass1056 gclass2 in gclass.list_4)
				{
					GClass1058 gclass3 = gclass2 as GClass1058;
					if (gclass3 != null)
					{
						gclass3.method_32();
					}
				}
			}
		}
	}

	// Token: 0x06003BC2 RID: 15298 RVA: 0x0018BC44 File Offset: 0x00189E44
	internal void method_24(bool bool_3)
	{
		this.gclass635_0.method_20(true, bool_3);
		if (!this.gclass635_0.gclass1405_0.bool_4)
		{
			this.gclass635_0.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass1095.GClass1089.Instance.method_1));
			this.gclass635_0.gclass1405_2.list_2.ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.method_10();
			});
			this.gclass635_0.gclass1405_3.list_2.ForEach(new Action<GClass1357>(GClass1095.GClass1089.Instance.method_2));
		}
	}

	// Token: 0x06003BC3 RID: 15299 RVA: 0x0018BCF0 File Offset: 0x00189EF0
	internal void method_25()
	{
		if (this.gclass1051_0.int_6 > 5)
		{
			foreach (GClass1056 gclass in this.list_3)
			{
				GClass1058 gclass2 = gclass as GClass1058;
				if (gclass2 != null)
				{
					gclass2.RebuildPathAndTiming(true);
				}
			}
			this.method_26(0, -1);
			return;
		}
		this.method_27();
	}

	// Token: 0x06003BC4 RID: 15300 RVA: 0x0018BD6C File Offset: 0x00189F6C
	internal void method_26(int int_20, int int_21)
	{
		if (this.gclass1051_0.method_2() != GEnum149.Osu)
		{
			return;
		}
		if (int_21 == -1)
		{
			int_21 = this.int_18 - 1;
		}
		GStruct84 gstruct84_ = new GStruct84(this.float_1, this.float_1);
		float num = (float)this.StackingPreemptTime * this.gclass1051_0.float_5;
		for (int i = int_20; i <= int_21; i++)
		{
			this.list_3[i].int_3 = 0;
		}
		int num2 = int_21;
		for (int j = int_21; j >= int_20; j--)
		{
			int num3 = j;
			for (int k = num3 + 1; k < this.int_18; k++)
			{
				GClass1056 gclass = this.list_3[num3];
				if (gclass is GClass1062)
				{
					break;
				}
				GClass1056 gclass2 = this.list_3[k];
				if (!(gclass2 is GClass1062))
				{
					if ((float)(gclass2.int_0 - gclass.int_1) > num)
					{
						break;
					}
					if (GStruct84.Distance(gclass.gstruct84_1, gclass2.gstruct84_1) < 3f || (gclass is GClass1057 && GStruct84.Distance(gclass.method_0(), gclass2.gstruct84_1) < 3f))
					{
						num3 = k;
						gclass2.int_3 = 0;
					}
				}
			}
			if (num3 > num2)
			{
				num2 = num3;
				if (num2 == this.int_18 - 1)
				{
					break;
				}
			}
		}
		int num4 = int_20;
		for (int l = num2; l > int_20; l--)
		{
			int num5 = l;
			GClass1056 gclass3 = this.list_3[l];
			if (gclass3.int_3 == 0 && !(gclass3 is GClass1062))
			{
				if (gclass3 is GClass1067)
				{
					while (--num5 >= 0)
					{
						GClass1056 gclass4 = this.list_3[num5];
						if (!(gclass4 is GClass1062))
						{
							if ((float)(gclass3.int_0 - gclass4.int_1) > num)
							{
								break;
							}
							if (num5 < num4)
							{
								gclass4.int_3 = 0;
								num4 = num5;
							}
							if (gclass4 is GClass1057 && GStruct84.Distance(gclass4.method_0(), gclass3.gstruct84_1) < 3f)
							{
								int num6 = gclass3.int_3 - gclass4.int_3 + 1;
								for (int m = num5 + 1; m <= l; m++)
								{
									if (GStruct84.Distance(gclass4.method_0(), this.list_3[m].gstruct84_1) < 3f)
									{
										this.list_3[m].int_3 -= num6;
									}
								}
								break;
							}
							if (GStruct84.Distance(gclass4.gstruct84_1, gclass3.gstruct84_1) < 3f)
							{
								gclass4.int_3 = gclass3.int_3 + 1;
								gclass3 = gclass4;
							}
						}
					}
				}
				else if (gclass3 is GClass1057)
				{
					while (--num5 >= int_20)
					{
						GClass1056 gclass5 = this.list_3[num5];
						if (!(gclass5 is GClass1062))
						{
							if ((float)(gclass3.int_0 - gclass5.int_0) > num)
							{
								break;
							}
							if (GStruct84.Distance(gclass5.method_0(), gclass3.gstruct84_1) < 3f)
							{
								gclass5.int_3 = gclass3.int_3 + 1;
								gclass3 = gclass5;
							}
						}
					}
				}
			}
		}
		for (int n = int_20; n <= int_21; n++)
		{
			GClass1056 gclass6 = this.list_3[n];
			gclass6.SetPosition(gclass6.gstruct84_1 - (float)gclass6.int_3 * gstruct84_, true);
		}
	}

	// Token: 0x06003BC5 RID: 15301 RVA: 0x0018C0C8 File Offset: 0x0018A2C8
	private void method_27()
	{
		GStruct84 gstruct84_ = new GStruct84(this.float_1, this.float_1);
		for (int i = 0; i < this.int_18; i++)
		{
			GClass1056 gclass = this.list_3[i];
			if (gclass is GClass1058)
			{
				((GClass1058)gclass).RebuildPathAndTiming(true);
			}
			int int_ = gclass.int_1;
			if (gclass.int_3 == 0 || gclass.HasObjectType(GEnum165.Slider))
			{
				int num = 0;
				float num2 = (float)this.StackingPreemptTime;
				int num3 = i + 1;
				while (num3 < this.int_18 && (float)this.list_3[num3].int_0 - num2 * this.gclass1051_0.float_5 <= (float)int_)
				{
					if (GStruct84.Distance(this.list_3[num3].gstruct84_0, gclass.gstruct84_0) < 3f)
					{
						gclass.int_3++;
						int_ = this.list_3[num3].int_1;
					}
					else if (GStruct84.Distance(this.list_3[num3].gstruct84_0, gclass.GetCurrentPosition()) < 3f)
					{
						num++;
						this.list_3[num3].int_3 -= num;
						int_ = this.list_3[num3].int_1;
					}
					num3++;
				}
			}
			if (gclass.int_3 != 0)
			{
				gclass.SetPosition(gclass.gstruct84_0 - (float)gclass.int_3 * gstruct84_, true);
			}
		}
	}

	// Token: 0x06003BC6 RID: 15302 RVA: 0x0002B09D File Offset: 0x0002929D
	internal void method_28()
	{
		this.list_3.ForEach(new Action<GClass1056>(GClass1095.GClass1089.Instance.method_3));
	}

	// Token: 0x06003BC7 RID: 15303 RVA: 0x0018C254 File Offset: 0x0018A454
	internal void method_29(int int_20, int int_21)
	{
		if (int_21 == -1)
		{
			int_21 = this.int_18 - 1;
		}
		GClass1380[] gclass1380_ = GClass1422.smethod_4("followpoint", (GEnum199)7, true);
		int num = 0;
		for (int i = int_20 + 1; i <= int_21; i++)
		{
			GClass1056 gclass = this.list_3[i];
			if (!gclass.IsNewCombo() && !this.list_3[i - 1].HasObjectType(GEnum165.Spinner) && !this.list_3[i].HasObjectType(GEnum165.Spinner))
			{
				GStruct84 endPosition = this.list_3[i - 1].GetEndPosition();
				int int_22 = this.list_3[i - 1].int_1;
				GStruct84 gstruct84_ = gclass.gstruct84_0;
				int int_23 = gclass.int_0;
				int num2 = (int)GStruct84.Distance(endPosition, gstruct84_);
				GStruct84 gstruct84_2 = gstruct84_ - endPosition;
				int num3 = int_23 - int_22;
				float float_ = (float)Math.Atan2((double)(gstruct84_.Y - endPosition.Y), (double)(gstruct84_.X - endPosition.X));
				for (int j = (int)((double)GClass1095.int_8 * 1.5); j < num2 - GClass1095.int_8; j += GClass1095.int_8)
				{
					float num4 = (float)j / (float)num2;
					GStruct84 gstruct = endPosition + (num4 - 0.1f) * gstruct84_2;
					GStruct84 gstruct2 = endPosition + num4 * gstruct84_2;
					int num5 = (int)((float)int_22 + num4 * (float)num3) - GClass1095.int_10;
					int num6 = (int)((float)int_22 + num4 * (float)num3);
					GClass1362 gclass2;
					if (num < this.list_6.Count)
					{
						gclass2 = this.list_6[num];
						gclass2.gstruct84_1 = gstruct2;
						foreach (GClass1413 gclass3 in gclass2.list_0)
						{
							if (gclass3.genum201_0 == GEnum201.Fade && gclass3.float_1 == 0f)
							{
								gclass3.int_0 = num6;
								gclass3.int_1 = num6 + GClass1095.int_6;
							}
							else
							{
								gclass3.int_0 = num5;
								gclass3.int_1 = num5 + GClass1095.int_6;
							}
							if (gclass3.genum201_0 == GEnum201.Movement)
							{
								gclass3.gstruct84_0 = gstruct;
								gclass3.gstruct84_1 = gstruct2;
							}
						}
						gclass2.method_58();
					}
					else
					{
						gclass2 = new GClass1362(gclass1380_, (GEnum196)1, GEnum275.Centre, (GEnum263)1, gstruct2, 0f, false, GStruct88.White, null);
						gclass2.method_60();
						gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num5, num5 + GClass1095.int_6, (GEnum264)0));
						if (GClass651.smethod_19() && GClass1187.bool_20)
						{
							gclass2.list_0.Add(new GClass1413(GEnum201.Scale, 1.5f, 1f, num5, num5 + GClass1095.int_6, (GEnum264)1));
							gclass2.list_0.Add(new GClass1413(GEnum201.Movement, gstruct, gstruct2, num5, num5 + GClass1095.int_6, (GEnum264)1));
						}
						gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num6, num6 + GClass1095.int_6, (GEnum264)0));
						if (GClass1187.genum113_1 == GEnum113.Edit)
						{
							this.list_6.Add(gclass2);
						}
					}
					gclass2.float_1 = float_;
					this.gclass1405_0.method_11(gclass2);
					num++;
				}
			}
		}
	}

	// Token: 0x06003BC8 RID: 15304 RVA: 0x0018C5AC File Offset: 0x0018A7AC
	public bool method_30()
	{
		GEnum219 genum219_ = this.gclass1051_0.genum219_0;
		return genum219_ != GEnum219.Below && (genum219_ == GEnum219.Above || GClass651.gclass646_0.OverlayAboveNumber);
	}

	// Token: 0x06003BC9 RID: 15305 RVA: 0x0002B0BA File Offset: 0x000292BA
	private void method_31(GClass1056 gclass1056_2)
	{
		gclass1056_2.list_1.ForEach(new Action<GClass1360>(this.gclass1405_0.method_11));
	}

	// Token: 0x06003BCA RID: 15306 RVA: 0x0002B0D8 File Offset: 0x000292D8
	internal bool method_32()
	{
		bool result = this.method_33(true, false);
		this.method_24(false);
		this.gclass635_0.method_24();
		return result;
	}

	// Token: 0x06003BCB RID: 15307 RVA: 0x0018C5E4 File Offset: 0x0018A7E4
	internal bool method_33(bool bool_3, bool bool_4)
	{
		this.ClearBeatmapResources();
		if (bool_3)
		{
			this.gclass1051_0.method_63();
		}
		if (this.gclass635_0 != null)
		{
			this.gclass635_0.Dispose();
		}
		this.gclass635_0 = new GClass635(this);
		if (GClass1187.genum113_1 != GEnum113.Edit)
		{
			this.gclass1405_0.method_1(true);
			this.gclass635_0.gclass1405_0.method_1(true);
			this.gclass635_0.gclass1405_2.method_1(true);
			this.gclass635_0.gclass1405_3.method_1(true);
		}
		this.RecalculateDifficulty(false, true, true);
		if (!this.bool_1)
		{
			if (this.list_1 == null)
			{
				this.list_1 = new List<int>();
			}
			else
			{
				this.list_1.Clear();
			}
		}
		this.bool_1 = false;
		this.method_5();
		bool flag;
		if (flag = this.gclass1051_0.bool_4)
		{
			try
			{
				this.method_35(GEnum217.All, true, bool_4, false);
			}
			catch (Exception ex)
			{
				string str = GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_BeatmapFailLoad);
				if (ex is GException20)
				{
					str += string.Format(GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_StoryboardErrorOnLine), ((GException20)ex).int_0);
				}
				if (GClass1187.genum113_1 == GEnum113.Edit && DialogResult.Yes != GClass1233.smethod_8(str + GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_EditAsNewMap), MessageBoxButtons.YesNo, MessageBoxIcon.Hand))
				{
					GClass1233.smethod_8("osu! will do its best to load what it can of the map...", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				else
				{
					this.method_5();
					flag = false;
				}
			}
		}
		this.method_0(false);
		List<GEnum224> list = new List<GEnum224>();
		foreach (GClass1539 gclass in this.gclass1051_0.list_2)
		{
			if (gclass.genum224_0 > GEnum224.Custom2 && !list.Contains(gclass.genum224_0))
			{
				list.Add(gclass.genum224_0);
			}
		}
		foreach (GClass1056 gclass2 in this.list_3)
		{
			if (gclass2.genum224_0 > GEnum224.Custom2 && !list.Contains(gclass2.genum224_0))
			{
				list.Add(gclass2.genum224_0);
			}
		}
		list.ForEach(delegate(GEnum224 genum224_0)
		{
			GClass1519.smethod_51(genum224_0);
		});
		GClass1519.smethod_52();
		GClass1519.genum225_0 = GEnum225.None;
		if (this.gclass1051_0.int_6 < 4 || !flag)
		{
			GClass1519.smethod_58(this.gclass1051_0.genum225_0, false);
		}
		this.PrepareHitObjects();
		this.gclass635_0.method_25();
		if (GClass1187.genum113_1 != GEnum113.Edit)
		{
			this.gclass1405_0.method_1(false);
			this.method_11();
			this.gclass635_0.gclass1405_1.method_1(false);
			this.gclass635_0.gclass1405_0.method_1(false);
			this.gclass635_0.gclass1405_2.method_1(false);
			this.gclass635_0.gclass1405_3.method_1(false);
		}
		if (GClass1187.genum113_1 == GEnum113.Edit || GClass567.smethod_0() == GEnum149.Osu)
		{
			GClass651.smethod_11(this);
		}
		return flag;
	}

	// Token: 0x06003BCC RID: 15308 RVA: 0x0018C904 File Offset: 0x0018AB04
	internal void method_34(GEnum148 genum148_1)
	{
		this.gclass615_0 = genum148_1;
		this.gclass1405_0.method_1(true);
		this.RecalculateDifficulty(false, false, true);
		List<GClass1357> list = (this.hashSet_0 == null) ? null : this.gclass1405_0.method_17(this.hashSet_0);
		this.method_5();
		this.gclass1083_0.ResetState();
		this.OnHitObjectsReloading();
		this.method_35((GEnum217)66, false, false, false);
		this.method_0(false);
		this.PrepareHitObjects();
		this.gclass1405_0.method_1(false);
		this.method_11();
		if (list != null)
		{
			this.gclass1405_0.method_13<GClass1357>(list);
		}
		GClass651.smethod_11(this);
		this.gclass1056_0 = null;
	}

	// Token: 0x06003BCD RID: 15309 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void OnHitObjectsReloading()
	{
	}

	// Token: 0x06003BCE RID: 15310 RVA: 0x0002B0F4 File Offset: 0x000292F4
	protected virtual void ClearBeatmapResources()
	{
		GClass1519.smethod_107();
		GClass1519.smethod_56();
		GClass651.dictionary_0.Clear();
	}

	// Token: 0x06003BCF RID: 15311 RVA: 0x0018C9AC File Offset: 0x0018ABAC
	internal void method_35(GEnum217 genum217_0, bool bool_3, bool bool_4, bool bool_5)
	{
		GEnum217 genum = GEnum217.Unknown;
		if (bool_3)
		{
			this.gclass1051_0.method_68();
		}
		this.ResetConversionState();
		List<string> list = new List<string>();
		list.Add(this.gclass1051_0.string_16);
		string text = this.gclass1051_0.method_65();
		bool flag;
		if ((flag = this.gclass1051_0.method_50(text)) && (genum217_0 & (GEnum217)288) == GEnum217.Unknown)
		{
			this.bool_0 = true;
		}
		else if (flag)
		{
			GClass1051 gclass = this.gclass1051_0;
			byte[] array = this.gclass1051_0.method_47(text);
			GClass1051 gclass2 = gclass;
			MD5 md5_ = GClass1547.md5_0;
			string text2;
			lock (md5_)
			{
				try
				{
					array = GClass1547.md5_0.ComputeHash(array);
					goto IL_BA;
				}
				catch (Exception)
				{
					text2 = "fail";
				}
			}
			string text3 = text2;
			goto IL_108;
			IL_BA:
			char[] array2 = new char[array.Length * 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array2, i * 2, 2);
			}
			text3 = new string(array2);
			IL_108:
			string string_ = text3;
			gclass2.string_9 = string_;
			this.bool_0 = true;
			list.Add(text);
		}
		bool flag3 = false;
		bool flag4 = false;
		int num = ((GClass1187.genum113_1 == GEnum113.Play || bool_5) && (this.gclass615_0 & GEnum148.HardRock) > GEnum148.None) ? 1 : 0;
		bool flag5 = (byte)num > 0;
		bool flag7;
		bool flag6 = (flag7 = (this is GClass1097)) && this.gclass1116_0 != null && this.gclass1116_0.FlipsHorizontally;
		int num2 = 0;
		flag5 |= (flag7 && this.gclass1116_0 != null && this.gclass1116_0.FlipsVertically);
		this.dictionary_0 = new Dictionary<string, string>();
		for (int j = 0; j < list.Count; j++)
		{
			TextReader textReader = new StreamReader(this.gclass1051_0.method_46(list[j]));
			try
			{
				int num3 = 0;
				string text4 = null;
				bool flag8 = true;
				for (;;)
				{
					if (flag8)
					{
						goto IL_1D85;
					}
					IL_1D8:
					flag8 = true;
					if (text4.Length == 0 || text4.StartsWith(" ") || text4.StartsWith("_") || text4.StartsWith("//"))
					{
						continue;
					}
					try
					{
						if (genum == GEnum217.Events)
						{
							this.method_37(ref text4);
						}
					}
					catch (Exception exception_)
					{
						throw new GException20(num3, exception_);
					}
					if (text4[0] == '[')
					{
						try
						{
							genum = (GEnum217)Enum.Parse(typeof(GEnum217), text4.Trim(new char[]
							{
								'[',
								']'
							}));
							continue;
						}
						catch (Exception)
						{
							continue;
						}
					}
					if ((genum217_0 & genum) <= GEnum217.Unknown)
					{
						continue;
					}
					string[] array3 = text4.Trim().Split(new char[]
					{
						','
					});
					string[] array4 = text4.Trim().Split(new char[]
					{
						':'
					});
					string text5 = string.Empty;
					string text6 = string.Empty;
					if (array4.Length > 1)
					{
						text5 = array4[0].Trim();
						text6 = array4[1].Trim();
					}
					if (genum <= GEnum217.Events)
					{
						switch (genum)
						{
						case GEnum217.General:
							break;
						case GEnum217.Colours:
							if (!flag3)
							{
								flag3 = true;
								for (int k = 1; k <= 8; k++)
								{
									GClass651.dictionary_0["Combo" + k.ToString()] = GStruct88.TransparentWhite;
								}
							}
							if (this.gclass1051_0.method_0() || GClass1187.genum113_1 == GEnum113.Edit)
							{
								string[] array5 = text6.Split(new char[]
								{
									','
								});
								GClass651.dictionary_0[text5] = new GStruct88((byte)Convert.ToInt32(array5[0]), (byte)Convert.ToInt32(array5[1]), (byte)Convert.ToInt32(array5[2]));
								continue;
							}
							continue;
						case (GEnum217)3:
							continue;
						case GEnum217.Editor:
							if (GClass1187.genum113_1 != GEnum113.Edit && !GClass1187.bool_15)
							{
								continue;
							}
							if (text5 == "Bookmarks")
							{
								foreach (string text7 in text6.Split(new char[]
								{
									','
								}))
								{
									if (text7.Length > 0)
									{
										int item = int.Parse(text7);
										if (!this.list_1.Contains(item))
										{
											this.list_1.Add(item);
										}
									}
								}
								continue;
							}
							if (text5 == "DistanceSpacing")
							{
								GClass1486.gclass1492_3.SetValue(Convert.ToDouble(text6, GClass1187.numberFormatInfo_0));
								continue;
							}
							if (text5 == "BeatDivisor")
							{
								GClass1486.gclass1493_6.method_6(Convert.ToInt32(text6, GClass1187.numberFormatInfo_0));
								continue;
							}
							if (text5 == "GridSize")
							{
								GClass1486.gclass1493_7.method_6(Convert.ToInt32(text6, GClass1187.numberFormatInfo_0));
								continue;
							}
							if (text5 == "TimelineZoom")
							{
								this.gclass1051_0.float_6 = (float)Convert.ToDecimal(text6, GClass1187.numberFormatInfo_0);
								continue;
							}
							continue;
						default:
							if (genum != GEnum217.Events)
							{
								continue;
							}
							try
							{
								GClass629 gclass3 = null;
								GEnum119 genum2;
								try
								{
									genum2 = (GEnum119)Enum.Parse(typeof(GEnum119), array3[0]);
								}
								catch (ThreadAbortException)
								{
									return;
								}
								catch
								{
									MessageBox.Show(string.Format(GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_StoryboardErrorOnLine_2), list[j], num3, text4) + GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_StoryboardErrorContent_1));
									continue;
								}
								switch (genum2)
								{
								case GEnum119.Background:
								case GEnum119.Video:
									gclass3 = this.gclass635_0.method_6(array3[2].Trim(new char[]
									{
										'"'
									}), int.Parse(array3[1], GClass1187.numberFormatInfo_0) + this.gclass1051_0.int_18);
									if (gclass3 != null)
									{
										if (gclass3.gclass1360_0 != null && array3.Length > 4)
										{
											GStruct84 gstruct = new GStruct84((float)int.Parse(array3[3]), (float)int.Parse(array3[4]));
											if (gstruct != GStruct84.One)
											{
												gclass3.gclass1360_0.gstruct84_1 = gstruct;
											}
										}
										gclass3.int_1 = num3;
										gclass3.bool_2 = (j == 0);
									}
									break;
								case GEnum119.Break:
									if (j > 0)
									{
										continue;
									}
									gclass3 = new GClass634(int.Parse(array3[1], GClass1187.numberFormatInfo_0) + this.gclass1051_0.int_18, int.Parse(array3[2], GClass1187.numberFormatInfo_0) + this.gclass1051_0.int_18, true);
									gclass3.int_1 = num3;
									gclass3.bool_2 = true;
									if (gclass3.GetDuration() >= 650)
									{
										this.gclass635_0.method_4(gclass3);
									}
									break;
								case GEnum119.Sprite:
									try
									{
										gclass3 = new GClass632(GClass605.smethod_25(array3[3]), new GStruct84(float.Parse(array3[4], GClass1187.numberFormatInfo_0), float.Parse(array3[5], GClass1187.numberFormatInfo_0)), (GEnum275)Enum.Parse(typeof(GEnum275), array3[2]), (GEnum120)Enum.Parse(typeof(GEnum120), array3[1]), this.gclass1051_0.bool_15);
										gclass3.int_1 = num3;
										gclass3.bool_2 = (j == 0);
									}
									catch (Exception)
									{
										continue;
									}
									this.gclass635_0.method_4(gclass3);
									break;
								case GEnum119.Sample:
									try
									{
										string text8 = GClass605.smethod_25(array3[3]);
										gclass3 = new GClass631(GClass1519.smethod_48(text8, false, true, false), text8, int.Parse(array3[1], GClass1187.numberFormatInfo_0) + this.gclass1051_0.int_18, (GEnum120)Enum.Parse(typeof(GEnum120), array3[2]), (array3.Length > 4) ? Math.Min(100, Math.Max(0, int.Parse(array3[4], GClass1187.numberFormatInfo_0))) : 100);
										gclass3.int_1 = num3;
										gclass3.bool_2 = (j == 0);
									}
									catch
									{
									}
									this.gclass635_0.method_4(gclass3);
									break;
								case GEnum119.Animation:
									try
									{
										gclass3 = new GClass630(GClass605.smethod_25(array3[3]), new GStruct84(float.Parse(array3[4], GClass1187.numberFormatInfo_0), float.Parse(array3[5], GClass1187.numberFormatInfo_0)), (GEnum275)Enum.Parse(typeof(GEnum275), array3[2]), (GEnum120)Enum.Parse(typeof(GEnum120), array3[1]), int.Parse(array3[6]), double.Parse(array3[7], GClass1187.numberFormatInfo_0), this.gclass1051_0.bool_15, (GEnum204)((array3.Length > 8) ? Enum.Parse(typeof(GEnum204), array3[8]) : GEnum204.LoopForever));
										gclass3.int_1 = num3;
										gclass3.bool_2 = (j == 0);
									}
									catch
									{
										continue;
									}
									this.gclass635_0.method_4(gclass3);
									break;
								}
								text4 = textReader.ReadLine();
								if (text4 != null)
								{
									this.method_37(ref text4);
									num3++;
									GClass1423 gclass4 = null;
									bool flag9 = false;
									while (text4.Trim().Length > 0)
									{
										if (text4[0] != ' ' && text4[0] != '_')
										{
											break;
										}
										try
										{
											if (GClass635.smethod_0() || genum2 == GEnum119.Video || genum2 == GEnum119.Sprite || genum2 == GEnum119.Animation)
											{
												array3 = text4.Trim(new char[]
												{
													' ',
													'_'
												}).Split(new char[]
												{
													','
												});
												int m = 1;
												int num4 = array3.Length;
												if (text4[1] != ' ' && text4[1] != '_')
												{
													gclass4 = null;
												}
												GEnum264 genum264_ = (GEnum264)0;
												int num5 = 0;
												int num6 = 0;
												int num7 = 0;
												string text9 = array3[0];
												if (!(text9 == "L") && !(text9 == "T"))
												{
													genum264_ = (GEnum264)int.Parse(array3[m++]);
													num5 = int.Parse(array3[m++]) + this.gclass1051_0.int_18;
													if (array3[m].Length == 0)
													{
														num6 = num5;
														m++;
													}
													else
													{
														num6 = int.Parse(array3[m++]) + this.gclass1051_0.int_18;
													}
													num7 = num6 - num5;
												}
												if (num6 > this.gclass635_0.int_0)
												{
													this.gclass635_0.int_0 = num6;
												}
												if (num5 < this.gclass635_0.int_1)
												{
													this.gclass635_0.int_1 = num5;
												}
												bool flag10 = true;
												int num8 = -1;
												while (m < num4)
												{
													if (num8 == m)
													{
														break;
													}
													num8 = m;
													GClass1413 gclass5 = null;
													text9 = array3[0];
													uint num9 = GClass1546.smethod_0(text9);
													if (num9 <= 3356228888U)
													{
														if (num9 <= 736079187U)
														{
															if (num9 != 719301568U)
															{
																if (num9 == 736079187U)
																{
																	if (text9 == "MY")
																	{
																		m -= ((!flag10) ? 1 : 0);
																		bool flag11 = m == num4 - 1;
																		float num10 = float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
																		float num11 = flag11 ? num10 : float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
																		gclass5 = new GClass1413(GEnum201.MovementY, num10, num11, num5, num6, (GEnum264)0);
																	}
																}
															}
															else if (text9 == "MX")
															{
																m -= ((!flag10) ? 1 : 0);
																bool flag12 = m == num4 - 1;
																float num12 = float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
																float num13 = flag12 ? num12 : float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
																gclass5 = new GClass1413(GEnum201.MovementX, num12, num13, num5, num6, (GEnum264)0);
															}
														}
														else if (num9 != 3272340793U)
														{
															if (num9 != 3322673650U)
															{
																if (num9 == 3356228888U)
																{
																	if (text9 == "M")
																	{
																		m -= ((!flag10) ? 2 : 0);
																		bool flag13 = m == num4 - 2;
																		GStruct84 gstruct2 = new GStruct84(float.Parse(array3[m++], GClass1187.numberFormatInfo_0), float.Parse(array3[m++], GClass1187.numberFormatInfo_0));
																		GStruct84 gstruct84_ = flag13 ? gstruct2 : new GStruct84(float.Parse(array3[m++], GClass1187.numberFormatInfo_0), float.Parse(array3[m++], GClass1187.numberFormatInfo_0));
																		gclass5 = new GClass1413(gstruct2, gstruct84_, num5, num6, (GEnum264)0);
																	}
																}
															}
															else if (text9 == "C")
															{
																m -= ((!flag10) ? 3 : 0);
																bool flag14 = m == num4 - 3;
																GStruct88 gstruct3 = new GStruct88(byte.Parse(array3[m++]), byte.Parse(array3[m++]), byte.Parse(array3[m++]));
																GStruct88 gstruct88_ = flag14 ? gstruct3 : new GStruct88(byte.Parse(array3[m++]), byte.Parse(array3[m++]), byte.Parse(array3[m++]));
																gclass5 = new GClass1413(gstruct3, gstruct88_, num5, num6);
															}
														}
														else if (text9 == "F")
														{
															m -= ((!flag10) ? 1 : 0);
															bool flag15 = m == num4 - 1;
															float num14 = float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
															float num15 = flag15 ? num14 : float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
															gclass5 = new GClass1413(GEnum201.Fade, num14, num15, num5, num6, (GEnum264)0);
														}
													}
													else if (num9 <= 3540782697U)
													{
														if (num9 != 3373006507U)
														{
															if (num9 != 3507227459U)
															{
																if (num9 == 3540782697U)
																{
																	if (text9 == "V")
																	{
																		m -= ((!flag10) ? 2 : 0);
																		bool flag16 = m == num4 - 2;
																		GStruct84 gstruct4 = new GStruct84(float.Parse(array3[m++], GClass1187.numberFormatInfo_0), float.Parse(array3[m++], GClass1187.numberFormatInfo_0));
																		GStruct84 gstruct84_2 = flag16 ? gstruct4 : new GStruct84(float.Parse(array3[m++], GClass1187.numberFormatInfo_0), float.Parse(array3[m++], GClass1187.numberFormatInfo_0));
																		gclass5 = new GClass1413(GEnum201.VectorScale, gstruct4, gstruct84_2, num5, num6, (GEnum264)0);
																	}
																}
															}
															else if (text9 == "T")
															{
																GClass640 gclass6 = GClass640.smethod_0(array3[m++]);
																if (array3.Length > 2)
																{
																	num5 = int.Parse(array3[m++]) + this.gclass1051_0.int_18;
																	num6 = int.Parse(array3[m++]) + this.gclass1051_0.int_18;
																}
																if (array3.Length > 4)
																{
																	GEnum121 genum3 = (GEnum121)(-(GEnum121)int.Parse(array3[m++]));
																	if (genum3 != GEnum121.None)
																	{
																		gclass6.method_3(genum3);
																	}
																}
																gclass4 = new GClass1424(gclass6, num5, num6);
																if (((gclass3 != null) ? gclass3.gclass1360_0 : null) != null)
																{
																	gclass3.method_0(gclass4 as GClass1424);
																}
															}
														}
														else if (text9 == "L")
														{
															gclass4 = new GClass1423(int.Parse(array3[m++]) + this.gclass1051_0.int_18, int.Parse(array3[m++]));
															if (((gclass3 != null) ? gclass3.gclass1360_0 : null) != null)
															{
																if (gclass3.gclass1360_0.list_1 == null)
																{
																	gclass3.gclass1360_0.list_1 = new List<GClass1423>();
																}
																gclass3.gclass1360_0.list_1.Add(gclass4);
															}
														}
													}
													else if (num9 != 3574337935U)
													{
														if (num9 != 3591115554U)
														{
															if (num9 == 3607893173U)
															{
																if (text9 == "R")
																{
																	m -= ((!flag10) ? 1 : 0);
																	bool flag17 = m == num4 - 1;
																	float num16 = float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
																	float num17 = flag17 ? num16 : float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
																	gclass5 = new GClass1413(GEnum201.Rotation, num16, num17, num5, num6, (GEnum264)0);
																}
															}
														}
														else if (text9 == "S")
														{
															m -= ((!flag10) ? 1 : 0);
															bool flag18 = m == num4 - 1;
															float num18 = float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
															float num19 = flag18 ? num18 : float.Parse(array3[m++], GClass1187.numberFormatInfo_0);
															gclass5 = new GClass1413(GEnum201.Scale, num18, num19, num5, num6, (GEnum264)0);
														}
													}
													else if (text9 == "P")
													{
														m -= ((!flag10) ? 3 : 0);
														gclass5 = new GClass1413();
														gclass5.int_0 = num5;
														gclass5.int_1 = num6;
														string a = array3[m++];
														if (!(a == "H"))
														{
															if (!(a == "V"))
															{
																if (a == "A")
																{
																	if (gclass3.gclass1360_0 != null && gclass5.method_0() == 0)
																	{
																		gclass3.gclass1360_0.bool_7 = true;
																	}
																	gclass5.genum201_0 = GEnum201.ParameterAdditive;
																}
															}
															else
															{
																if (gclass3.gclass1360_0 != null && gclass5.method_0() == 0)
																{
																	gclass3.gclass1360_0.method_42(true);
																}
																gclass5.genum201_0 = GEnum201.ParameterFlipVertical;
															}
														}
														else
														{
															if (gclass3.gclass1360_0 != null && gclass5.method_0() == 0)
															{
																gclass3.gclass1360_0.method_44(true);
															}
															gclass5.genum201_0 = GEnum201.ParameterFlipHorizontal;
														}
													}
													if (gclass5 != null)
													{
														gclass5.genum264_0 = genum264_;
														if (gclass4 != null)
														{
															gclass4.list_0.Method11157(gclass5);
															if (!flag9 || gclass4.int_1 < gclass3.int_2)
															{
																gclass3.int_2 = gclass4.int_1;
																flag9 = true;
															}
														}
														else if (((gclass3 != null) ? gclass3.gclass1360_0 : null) != null)
														{
															gclass3.gclass1360_0.list_0.Method11157(gclass5);
															if (!flag9 || num5 < gclass3.int_2)
															{
																gclass3.int_2 = num5;
																flag9 = true;
															}
														}
													}
													num5 += num7;
													num6 += num7;
													flag10 = false;
												}
											}
										}
										catch (ThreadAbortException)
										{
										}
										catch (Exception ex)
										{
											MessageBox.Show(string.Format(GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_StoryboardErrorOnLine_2) + "\n\n" + ex.Message, list[j], num3, text4));
										}
										finally
										{
											text4 = textReader.ReadLine();
											this.method_37(ref text4);
											num3++;
										}
									}
									if (gclass3 != null && gclass3.gclass1360_0 != null && this.gclass635_0.gclass1405_0.bool_4 && gclass3.genum119_0 != GEnum119.Background && gclass3.genum119_0 != GEnum119.Video)
									{
										gclass3.gclass1360_0.method_10();
										GEnum120 genum120_ = gclass3.genum120_0;
										if (genum120_ != GEnum120.Background)
										{
											if (genum120_ != GEnum120.Overlay)
											{
												this.gclass635_0.gclass1405_2.method_11(gclass3.gclass1360_0);
											}
											else
											{
												this.gclass635_0.gclass1405_3.method_11(gclass3.gclass1360_0);
											}
										}
										else
										{
											this.gclass635_0.gclass1405_0.method_11(gclass3.gclass1360_0);
										}
									}
									flag8 = false;
								}
								continue;
							}
							catch (Exception exception_2)
							{
								throw new GException20(num3, exception_2);
							}
							break;
						}
						if (text5 == "EditorBookmarks")
						{
							foreach (string text10 in text6.Split(new char[]
							{
								','
							}))
							{
								if (text10.Length > 0)
								{
									int item2 = int.Parse(text10);
									if (!this.list_1.Contains(item2))
									{
										this.list_1.Add(item2);
									}
								}
							}
							continue;
						}
						if (text5 == "EditorDistanceSpacing")
						{
							GClass1486.gclass1492_3.SetValue(Convert.ToDouble(text6, GClass1187.numberFormatInfo_0));
							continue;
						}
						if (text5 == "StoryFireInFront")
						{
							this.gclass1051_0.bool_14 = (text6[0] == '1');
							continue;
						}
						if (text5 == "UseSkinSprites")
						{
							this.gclass1051_0.bool_15 = (text6[0] == '1');
							continue;
						}
						continue;
					}
					else if (genum != GEnum217.HitObjects)
					{
						if (genum != GEnum217.Variables)
						{
							continue;
						}
						string[] array7 = text4.Split(new char[]
						{
							'='
						});
						if (array7.Length == 2)
						{
							this.dictionary_0.Add(array7[0], array7[1]);
							continue;
						}
						continue;
					}
					else
					{
						if (j > 0)
						{
							continue;
						}
						if (!flag4)
						{
							this.LoadComboColours(false);
							flag4 = true;
						}
						try
						{
							GEnum165 genum165_ = (GEnum165)(GClass610.smethod_2(array3[3], int.MaxValue, bool_4) & -113);
							GEnum223 genum4 = (GEnum223)GClass610.smethod_2(array3[4], int.MaxValue, bool_4);
							int num20 = (int)Math.Max(0f, Math.Min(512f, GClass610.smethod_0(array3[0], 131072f, bool_4)));
							int num21 = (int)Math.Max(0f, Math.Min(512f, GClass610.smethod_0(array3[1], 131072f, bool_4)));
							GStruct84 gstruct84_3 = new GStruct84((float)(flag6 ? (512 - num20) : num20), (float)(flag5 ? (384 - num21) : num21));
							int num22 = num2++;
							GClass971.GClass972 gclass7 = (this.gclass971_0 == null || num22 >= this.gclass971_0.gclass972_0.Length) ? null : this.gclass971_0.gclass972_0[num22];
							GStruct84 gstruct84_4 = gstruct84_3;
							if (gclass7 != null && !gclass7.bool_0)
							{
								gstruct84_3 = gclass7.gstruct84_0;
							}
							int num23 = (int)GClass610.smethod_1(array3[2], 2147483647.0, bool_4) + this.gclass1051_0.int_18;
							int num24 = Convert.ToInt32(array3[3], GClass1187.numberFormatInfo_0) >> 4 & 7;
							bool flag19 = genum165_.smethod_0(GEnum165.NewCombo);
							GEnum225 genum225_ = GEnum225.None;
							GEnum225 genum225_2 = GEnum225.None;
							GEnum224 genum224_ = GEnum224.Default;
							string string_2 = string.Empty;
							int num25 = 0;
							if (genum165_.smethod_0(GEnum165.Normal))
							{
								if (array3.Length > 5 && array3[5].Length > 0)
								{
									string[] array8 = array3[5].Split(new char[]
									{
										':'
									});
									genum225_ = (GEnum225)Convert.ToInt32(array8[0]);
									genum225_2 = (GEnum225)Convert.ToInt32(array8[1]);
									genum224_ = (GEnum224)((array8.Length > 2) ? Convert.ToInt32(array8[2]) : 0);
									num25 = ((array8.Length > 3) ? GClass1614.smethod_17(int.Parse(array8[3]), 0, 100) : 0);
									string_2 = ((array8.Length > 4) ? array8[4] : string.Empty);
								}
								GClass1067 gclass8 = this.gclass1083_0.CreateCircle(gstruct84_3, num23, this.method_3() || flag19, genum4, flag19 ? num24 : 0, genum225_, genum225_2, genum224_, num25, string_2);
								gclass8.int_6 = num22;
								gclass8.bool_4 = flag19;
								this.AddCircle(gclass8);
							}
							else if (genum165_.smethod_0(GEnum165.Slider))
							{
								GEnum167 genum167_ = GEnum167.Catmull;
								int num26 = 0;
								double num27 = 0.0;
								List<GStruct84> list2 = new List<GStruct84>();
								List<GEnum223> list3 = null;
								string[] array9 = array3[5].Split(new char[]
								{
									'|'
								});
								for (int n = 0; n < array9.Length; n++)
								{
									if (array9[n].Length == 1)
									{
										string a2 = array9[n];
										if (!(a2 == "C"))
										{
											if (!(a2 == "B"))
											{
												if (!(a2 == "L"))
												{
													if (a2 == "P")
													{
														genum167_ = GEnum167.PerfectCurve;
													}
												}
												else
												{
													genum167_ = GEnum167.Linear;
												}
											}
											else
											{
												genum167_ = GEnum167.Bezier;
											}
										}
										else
										{
											genum167_ = GEnum167.Catmull;
										}
									}
									else
									{
										string[] array10 = array9[n].Split(new char[]
										{
											':'
										});
										GStruct84 item3 = new GStruct84((float)((int)(flag6 ? (512.0 - GClass610.smethod_1(array10[0], 131072.0, bool_4)) : GClass610.smethod_1(array10[0], 131072.0, bool_4))), (float)((int)(flag5 ? (384.0 - GClass610.smethod_1(array10[1], 131072.0, bool_4)) : GClass610.smethod_1(array10[1], 131072.0, bool_4))));
										list2.Add(item3);
									}
								}
								num26 = GClass610.smethod_2(array3[6], int.MaxValue, bool_4);
								if (num26 > 9000)
								{
									throw new ArgumentOutOfRangeException(GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_ErrorTooManyRepeats));
								}
								if (array3.Length > 7)
								{
									num27 = GClass610.smethod_1(array3[7], 2147483647.0, bool_4);
								}
								if (array3.Length > 8 && array3[8].Length > 0)
								{
									string[] array11 = array3[8].Split(new char[]
									{
										'|'
									});
									if (array11.Length != 0)
									{
										list3 = new List<GEnum223>();
										int num28 = Math.Min(array11.Length, num26 + 1);
										int num29;
										for (num29 = 0; num29 < num28; num29++)
										{
											int item4;
											int.TryParse(array11[num29], out item4);
											list3.Add((GEnum223)item4);
										}
										while (num29 < num26 + 1)
										{
											list3.Add(genum4);
											num29++;
										}
									}
								}
								List<GEnum225> list4 = new List<GEnum225>();
								List<GEnum225> list5 = new List<GEnum225>();
								if (array3.Length > 9 && array3[9].Length > 0)
								{
									string[] array12 = array3[9].Split(new char[]
									{
										'|'
									});
									if (array12.Length != 0)
									{
										string[] array13 = array12;
										for (int num30 = 0; num30 < array13.Length; num30++)
										{
											string[] array14 = array13[num30].Split(new char[]
											{
												':'
											});
											list4.Add((GEnum225)Convert.ToInt32(array14[0]));
											list5.Add((GEnum225)Convert.ToInt32(array14[1]));
										}
									}
								}
								if (list3 != null)
								{
									if (list4.Count > num26 + 1)
									{
										list4.RemoveRange(num26 + 1, list4.Count - num26 - 1);
									}
									else
									{
										for (int num31 = list4.Count; num31 <= num26; num31++)
										{
											list4.Add(GEnum225.None);
										}
									}
									if (list5.Count > num26 + 1)
									{
										list5.RemoveRange(num26 + 1, list5.Count - num26 - 1);
									}
									else
									{
										for (int num32 = list5.Count; num32 <= num26; num32++)
										{
											list5.Add(GEnum225.None);
										}
									}
								}
								if (array3.Length > 10)
								{
									string[] array15 = array3[10].Split(new char[]
									{
										':'
									});
									genum225_ = (GEnum225)Convert.ToInt32(array15[0]);
									genum225_2 = (GEnum225)Convert.ToInt32(array15[1]);
									genum224_ = (GEnum224)((array15.Length > 2) ? Convert.ToInt32(array15[2]) : 0);
									num25 = ((array15.Length > 3) ? GClass1614.smethod_17(int.Parse(array15[3]), 0, 100) : 0);
									string_2 = ((array15.Length > 4) ? array15[4] : string.Empty);
								}
								if (gclass7 != null)
								{
									List<GStruct84> list6 = GClass1095.smethod_1(array3[5], num20, num21, num27, flag6, flag5, gclass7);
									if (list6 != null)
									{
										list2.Clear();
										foreach (GStruct84 gstruct84_5 in list6)
										{
											list2.Add(gstruct84_3 + gstruct84_5);
										}
										genum167_ = GEnum167.Linear;
									}
									else
									{
										for (int num33 = 0; num33 < list2.Count; num33++)
										{
											list2[num33] = gstruct84_3 + gclass7.method_0(list2[num33] - gstruct84_4);
										}
									}
								}
								GClass1057 gclass9 = this.gclass1083_0.CreateSlider(gstruct84_3, num23, this.method_3() || flag19, genum4, genum167_, num26, num27, list2, list3, flag19 ? num24 : 0, genum225_, genum225_2, list4, list5, genum224_, num25, string_2);
								gclass9.int_6 = num22;
								gclass9.bool_4 = flag19;
								gclass9.string_0 = array3[5];
								gclass9.int_7 = num20;
								gclass9.int_8 = num21;
								gclass9.double_2 = ((array3.Length > 7) ? GClass610.smethod_1(array3[7], 2147483647.0, false) : 0.0);
								this.AddSlider(gclass9);
							}
							else if (genum165_.smethod_0(GEnum165.Spinner))
							{
								if (array3.Length > 6)
								{
									string[] array16 = array3[6].Split(new char[]
									{
										':'
									});
									genum225_ = (GEnum225)Convert.ToInt32(array16[0]);
									genum225_2 = (GEnum225)Convert.ToInt32(array16[1]);
									genum224_ = (GEnum224)((array16.Length > 2) ? Convert.ToInt32(array16[2]) : 0);
									num25 = ((array16.Length > 3) ? GClass1614.smethod_17(int.Parse(array16[3]), 0, 100) : 0);
									string_2 = ((array16.Length > 4) ? array16[4] : string.Empty);
								}
								int num34 = (int)GClass610.smethod_1(array3[5], 2147483647.0, bool_4);
								if (!bool_4)
								{
									num34 = Math.Min(GClass1519.smethod_8() - 50, num34);
								}
								GClass1062 gclass10 = this.gclass1083_0.CreateSpinner(num23, num34 + this.gclass1051_0.int_18, genum4, genum225_, genum225_2, genum224_, num25, string_2);
								gclass10.SetNewCombo(genum165_.smethod_0(GEnum165.NewCombo));
								gclass10.int_6 = num22;
								gclass10.bool_4 = flag19;
								this.AddSpinner(gclass10);
							}
							else if (genum165_.smethod_0(GEnum165.Hold))
							{
								int int_ = num23;
								if (array3.Length > 5 && array3[5].Length > 0)
								{
									string[] array17 = array3[5].Split(new char[]
									{
										':'
									});
									int_ = (int)GClass610.smethod_1(array17[0], 2147483647.0, bool_4);
									if (array17.Length > 1)
									{
										genum225_ = (GEnum225)GClass610.smethod_2(array17[1], int.MaxValue, bool_4);
										genum225_2 = (GEnum225)GClass610.smethod_2(array17[2], int.MaxValue, bool_4);
									}
									if (array17.Length > 3)
									{
										genum224_ = (GEnum224)GClass610.smethod_2(array17[3], int.MaxValue, bool_4);
									}
									num25 = ((array17.Length > 4) ? GClass1614.smethod_17(GClass610.smethod_2(array17[4], int.MaxValue, bool_4), 0, 100) : 0);
									string_2 = ((array17.Length > 5) ? array17[5] : string.Empty);
								}
								GClass1067 gclass11 = this.gclass1083_0.CreateHold(gstruct84_3, num23, int_, this.method_3() || flag19, genum4, flag19 ? num24 : 0, genum225_, genum225_2, genum224_, num25, string_2);
								if (gclass11 != null)
								{
									this.AddCircle(gclass11);
								}
							}
							continue;
						}
						catch
						{
							if (!bool_4)
							{
								throw;
							}
							continue;
						}
					}
					IL_1D85:
					text4 = textReader.ReadLine();
					if (text4 != null)
					{
						num3++;
						goto IL_1D8;
					}
					break;
				}
			}
			finally
			{
				((IDisposable)textReader).Dispose();
			}
			if (!flag4)
			{
				this.LoadComboColours(false);
			}
		}
	}

	// Token: 0x06003BD0 RID: 15312 RVA: 0x0018E90C File Offset: 0x0018CB0C
	internal void method_36(List<GClass1056> list_7)
	{
		foreach (GClass1056 gclass in list_7)
		{
			if (gclass.HasObjectType(GEnum165.Normal))
			{
				GClass1067 gclass1067_ = this.gclass1083_0.CreateCircle(gclass.gstruct84_0, gclass.int_0, gclass.IsNewCombo(), gclass.genum223_0, gclass.int_4, gclass.genum225_0, gclass.genum225_1, gclass.genum224_0, gclass.int_12, gclass.string_1);
				this.AddCircle(gclass1067_);
			}
			else if (gclass.HasObjectType(GEnum165.Slider))
			{
				GClass1058 gclass2 = gclass as GClass1058;
				GClass1057 gclass1057_ = this.gclass1083_0.CreateSlider(gclass.gstruct84_0, gclass.int_0, gclass.IsNewCombo(), gclass.genum223_0, gclass2.genum167_0, gclass2.int_2, gclass.double_0, new List<GStruct84>(gclass2.list_5), gclass2.list_10, gclass.int_4, gclass.genum225_0, gclass.genum225_1, gclass2.list_11, gclass2.list_12, gclass.genum224_0, gclass.int_12, gclass.string_1);
				this.AddSlider(gclass1057_);
			}
			else if (gclass.HasObjectType(GEnum165.Spinner))
			{
				GClass1062 gclass3 = this.gclass1083_0.CreateSpinner(gclass.int_0, gclass.int_1, gclass.genum223_0, gclass.genum225_0, gclass.genum225_1, gclass.genum224_0, gclass.int_12, gclass.string_1);
				gclass3.SetNewCombo(gclass.HasObjectType(GEnum165.NewCombo));
				this.AddSpinner(gclass3);
			}
			else if (gclass.HasObjectType(GEnum165.Hold))
			{
				GClass1067 gclass4 = this.gclass1083_0.CreateHold(gclass.gstruct84_0, gclass.int_0, gclass.int_1, gclass.IsNewCombo(), gclass.genum223_0, gclass.int_4, gclass.genum225_0, gclass.genum225_1, gclass.genum224_0, gclass.int_12, gclass.string_1);
				if (gclass4 != null)
				{
					this.AddCircle(gclass4);
				}
			}
		}
	}

	// Token: 0x06003BD1 RID: 15313 RVA: 0x0018EB24 File Offset: 0x0018CD24
	private void method_37(ref string string_0)
	{
		if (this.dictionary_0 != null && string_0.IndexOf('$') >= 0)
		{
			foreach (KeyValuePair<string, string> keyValuePair in this.dictionary_0)
			{
				string_0 = string_0.Replace(keyValuePair.Key, keyValuePair.Value);
			}
			return;
		}
	}

	// Token: 0x06003BD2 RID: 15314 RVA: 0x0018EBA0 File Offset: 0x0018CDA0
	internal static List<GClass1539> smethod_12(GClass1051 gclass1051_1, string string_0, out bool bool_3, bool bool_4)
	{
		List<GClass1539> list = bool_4 ? null : new List<GClass1539>();
		if (!string_0.Contains("NaN") && !string_0.Contains("Infinity"))
		{
			string[] array = string_0.Split(new char[]
			{
				'\n'
			});
			bool_3 = true;
			foreach (string text in array)
			{
				if (text.Trim().Length != 0)
				{
					GClass1539 gclass = GClass1095.smethod_13(text, gclass1051_1.int_18, gclass1051_1.int_16, gclass1051_1.genum225_0);
					if (gclass == null)
					{
						bool_3 = false;
						return null;
					}
					if (!bool_4)
					{
						list.Add(gclass);
					}
				}
			}
			return list;
		}
		bool_3 = false;
		return null;
	}

	// Token: 0x06003BD3 RID: 15315 RVA: 0x0018EC3C File Offset: 0x0018CE3C
	internal static GClass1539 smethod_13(string string_0, int int_20, int int_21, GEnum225 genum225_0)
	{
		GClass1539 result;
		try
		{
			string[] array = string_0.Split(new char[]
			{
				','
			});
			if (array.Length > 2)
			{
				int genum227_ = (array.Length > 7) ? Convert.ToInt32(array[7], GClass1187.numberFormatInfo_0) : 0;
				result = new GClass1539(double.Parse(array[0].Trim(), GClass1187.numberFormatInfo_0) + (double)int_20, double.Parse(array[1].Trim(), GClass1187.numberFormatInfo_0), (GEnum226)((array[2][0] == '0') ? 4 : int.Parse(array[2])), (GEnum225)int.Parse(array[3]), (GEnum224)((array.Length > 4) ? int.Parse(array[4]) : 0), (array.Length > 5) ? int.Parse(array[5]) : int_21, array.Length <= 6 || array[6][0] == '1', (GEnum227)genum227_);
			}
			else if (array.Length == 2)
			{
				result = new GClass1539(double.Parse(array[0].Trim(), GClass1187.numberFormatInfo_0) + (double)int_20, double.Parse(array[1].Trim(), GClass1187.numberFormatInfo_0), (GEnum226)4, genum225_0, GClass1519.smethod_60(), 100, true, (GEnum227)0);
			}
			else
			{
				result = null;
			}
		}
		catch (FormatException)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06003BD4 RID: 15316 RVA: 0x0018ED60 File Offset: 0x0018CF60
	internal bool method_38(bool bool_3, bool bool_4, bool bool_5, bool bool_6)
	{
		this.method_28();
		this.gclass635_0.method_15();
		GClass1051 gclass = this.gclass1051_0;
		gclass.int_6 = 14;
		StringWriter stringWriter = new StringWriter();
		StringBuilder stringBuilder;
		try
		{
			string str = "osu file format v";
			int num = gclass.int_6;
			stringWriter.WriteLine(str + num.ToString());
			stringWriter.WriteLine();
			stringWriter.WriteLine("[General]");
			stringWriter.WriteLine("AudioFilename: " + Path.GetFileName(gclass.string_6));
			string str2 = "AudioLeadIn: ";
			num = gclass.int_1;
			stringWriter.WriteLine(str2 + num.ToString());
			stringWriter.WriteLine("PreviewTime: " + GClass1519.smethod_96().ToString());
			string str3 = "Countdown: ";
			num = (int)gclass.genum216_0;
			stringWriter.WriteLine(str3 + num.ToString());
			stringWriter.WriteLine("SampleSet: " + ((GClass1519.genum225_0 <= GEnum225.Drum) ? GClass1519.genum225_0 : GEnum225.None).ToString());
			stringWriter.WriteLine("StackLeniency: " + gclass.float_5.ToString(GClass1187.numberFormatInfo_0));
			stringWriter.WriteLine("Mode: " + ((int)gclass.method_2()).ToString());
			stringWriter.WriteLine("LetterboxInBreaks: " + (gclass.bool_11 ? "1" : "0"));
			if (!gclass.bool_14)
			{
				stringWriter.WriteLine("StoryFireInFront: 0");
			}
			if (gclass.bool_15)
			{
				stringWriter.WriteLine("UseSkinSprites: 1");
			}
			if (gclass.bool_0)
			{
				stringWriter.WriteLine("AlwaysShowPlayfield: 1");
			}
			if (gclass.genum219_0 != GEnum219.NoChange)
			{
				stringWriter.WriteLine("OverlayPosition: " + gclass.genum219_0.ToString());
			}
			if (!string.IsNullOrEmpty(gclass.string_18))
			{
				stringWriter.WriteLine("SkinPreference:" + gclass.string_18);
			}
			if (gclass.bool_22)
			{
				stringWriter.WriteLine("EpilepsyWarning: 1");
			}
			if (gclass.int_9 > 0)
			{
				TextWriter textWriter = stringWriter;
				string str4 = "CountdownOffset: ";
				int num2 = gclass.int_9;
				textWriter.WriteLine(str4 + num2.ToString());
			}
			if (gclass.method_2() == GEnum149.OsuMania)
			{
				stringWriter.WriteLine("SpecialStyle: " + (gclass.bool_16 ? "1" : "0"));
			}
			stringWriter.WriteLine("WidescreenStoryboard: " + (gclass.bool_12 ? "1" : "0"));
			if (gclass.bool_17)
			{
				stringWriter.WriteLine("SamplesMatchPlaybackRate: 1");
			}
			stringWriter.WriteLine();
			stringWriter.WriteLine("[Editor]");
			if (this.list_1.Count > 0)
			{
				string text = string.Empty;
				foreach (int num3 in this.list_1)
				{
					text = text + num3.ToString() + ",";
				}
				text = text.Trim(new char[]
				{
					','
				});
				stringWriter.WriteLine("Bookmarks: " + text);
			}
			TextWriter textWriter2 = stringWriter;
			string str5 = "DistanceSpacing: ";
			GClass1492 gclass1492_ = GClass1486.gclass1492_3;
			textWriter2.WriteLine(str5 + ((gclass1492_ != null) ? gclass1492_.ToString() : null));
			TextWriter textWriter3 = stringWriter;
			string str6 = "BeatDivisor: ";
			GClass1493 gclass1493_ = GClass1486.gclass1493_6;
			textWriter3.WriteLine(str6 + ((gclass1493_ != null) ? gclass1493_.ToString() : null));
			TextWriter textWriter4 = stringWriter;
			string str7 = "GridSize: ";
			GClass1493 gclass1493_2 = GClass1486.gclass1493_7;
			textWriter4.WriteLine(str7 + ((gclass1493_2 != null) ? gclass1493_2.ToString() : null));
			stringWriter.WriteLine("TimelineZoom: " + gclass.float_6.ToString(GClass1187.numberFormatInfo_0));
			stringWriter.WriteLine();
			stringWriter.WriteLine("[Metadata]");
			stringWriter.WriteLine("Title:" + gclass.string_3);
			stringWriter.WriteLine("TitleUnicode:" + gclass.string_4);
			stringWriter.WriteLine("Artist:" + gclass.string_0);
			stringWriter.WriteLine("ArtistUnicode:" + gclass.string_1);
			stringWriter.WriteLine("Creator:" + gclass.string_12);
			stringWriter.WriteLine("Version:" + gclass.string_21);
			stringWriter.WriteLine("Source:" + gclass.string_20);
			stringWriter.WriteLine("Tags:" + gclass.string_2);
			string str8 = "BeatmapID:";
			num = gclass.int_2;
			stringWriter.WriteLine(str8 + num.ToString());
			string str9 = "BeatmapSetID:";
			num = gclass.int_3;
			stringWriter.WriteLine(str9 + num.ToString());
			stringWriter.WriteLine();
			stringWriter.WriteLine("[Difficulty]");
			stringWriter.WriteLine("HPDrainRate:" + gclass.float_2.ToString(GClass1187.numberFormatInfo_0));
			stringWriter.WriteLine("CircleSize:" + gclass.float_1.ToString(GClass1187.numberFormatInfo_0));
			stringWriter.WriteLine("OverallDifficulty:" + gclass.float_3.ToString(GClass1187.numberFormatInfo_0));
			stringWriter.WriteLine("ApproachRate:" + gclass.float_0.ToString(GClass1187.numberFormatInfo_0));
			stringWriter.WriteLine("SliderMultiplier:" + gclass.double_0.ToString(GClass1187.numberFormatInfo_0));
			stringWriter.WriteLine("SliderTickRate:" + gclass.double_1.ToString(GClass1187.numberFormatInfo_0));
			stringWriter.WriteLine();
			this.method_39(stringWriter, true);
			stringWriter.WriteLine();
			if (this.gclass1051_0.list_2.Count > 0)
			{
				stringWriter.WriteLine("[TimingPoints]");
				stringWriter.WriteLine(GClass1095.smethod_14(this.gclass1051_0.list_2));
			}
			if (gclass.bool_6)
			{
				stringWriter.WriteLine();
				stringWriter.WriteLine("[Colours]");
				foreach (KeyValuePair<string, GStruct88> keyValuePair in GClass651.dictionary_0)
				{
					if (keyValuePair.Value.A != 0)
					{
						stringWriter.WriteLine("{0} : {1},{2},{3}", new object[]
						{
							keyValuePair.Key,
							keyValuePair.Value.R,
							keyValuePair.Value.G,
							keyValuePair.Value.B
						});
					}
				}
			}
			stringWriter.WriteLine();
			stringWriter.WriteLine("[HitObjects]");
			this.method_2();
			this.method_0(true);
			foreach (GClass1056 gclass2 in this.list_3)
			{
				if (gclass2.int_0 <= GClass1519.smethod_8() && gclass2.int_0 >= 0)
				{
					string text2 = string.Empty;
					if (gclass2.HasObjectType(GEnum165.Slider))
					{
						text2 = ",";
						GClass1058 gclass3 = (GClass1058)gclass2;
						if (gclass3.double_0 == 0.0)
						{
							continue;
						}
						text2 = text2 + gclass3.genum167_1.ToString().Substring(0, 1) + "|";
						for (int i = 1; i < gclass3.list_5.Count; i++)
						{
							GStruct84 gstruct = gclass3.list_5[i];
							text2 = string.Concat(new string[]
							{
								text2,
								((int)gstruct.X).ToString(),
								":",
								((int)gstruct.Y).ToString(),
								"|"
							});
						}
						text2 = text2.Trim(new char[]
						{
							'|'
						});
						string str10 = text2;
						string str11 = ",";
						num = gclass3.int_2;
						text2 = str10 + str11 + num.ToString();
						text2 = text2 + "," + gclass3.double_0.ToString(GClass1187.numberFormatInfo_0);
						if (!gclass3.bool_14)
						{
							text2 += ",";
							for (int j = 0; j < gclass3.list_10.Count; j++)
							{
								text2 = text2 + ((int)gclass3.list_10[j]).ToString() + "|";
							}
							text2 = text2.Trim(new char[]
							{
								'|'
							});
							text2 += ",";
							for (int k = 0; k < gclass3.list_11.Count; k++)
							{
								text2 = string.Concat(new string[]
								{
									text2,
									((int)gclass3.list_11[k]).ToString(),
									":",
									((int)gclass3.list_12[k]).ToString(),
									"|"
								});
							}
							text2 = text2.Trim(new char[]
							{
								'|'
							});
							text2 += string.Format(",{0}:{1}:{2}:{3}:{4}", new object[]
							{
								(int)gclass2.genum225_0,
								(int)gclass2.genum225_1,
								(int)gclass2.genum224_0,
								gclass2.int_12,
								gclass2.string_1
							});
						}
					}
					else if (gclass2.HasObjectType(GEnum165.Spinner))
					{
						text2 = string.Format(",{0},{1}:{2}:{3}:{4}:{5}", new object[]
						{
							gclass2.int_1,
							(int)gclass2.genum225_0,
							(int)gclass2.genum225_1,
							(int)gclass2.genum224_0,
							gclass2.int_12,
							gclass2.string_1
						});
					}
					else if (gclass2.HasObjectType(GEnum165.Normal))
					{
						text2 = string.Format(",{0}:{1}:{2}:{3}:{4}", new object[]
						{
							(int)gclass2.genum225_0,
							(int)gclass2.genum225_1,
							(int)gclass2.genum224_0,
							gclass2.int_12,
							gclass2.string_1
						});
					}
					else if (gclass2.HasObjectType(GEnum165.Hold))
					{
						text2 = string.Format(",{0}:{1}:{2}:{3}:{4}:{5}", new object[]
						{
							gclass2.int_1,
							(int)gclass2.genum225_0,
							(int)gclass2.genum225_1,
							(int)gclass2.genum224_0,
							gclass2.int_12,
							gclass2.string_1
						});
					}
					string[] array = new string[10];
					array[0] = ((int)gclass2.gstruct84_0.X).ToString();
					array[1] = ",";
					array[2] = ((int)gclass2.gstruct84_0.Y).ToString();
					array[3] = ",";
					string[] array2 = array;
					num = gclass2.int_0;
					array2[4] = num.ToString();
					array2[5] = ",";
					array2[6] = ((int)(gclass2.genum165_0 | (GEnum165)((gclass2.int_4 & 7) << 4))).ToString();
					array2[7] = ",";
					num = (int)gclass2.genum223_0;
					array2[8] = num.ToString();
					array2[9] = text2;
					stringWriter.WriteLine(string.Concat(array2));
				}
			}
			stringBuilder = stringWriter.GetStringBuilder();
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
		string text3 = GClass1547.smethod_0(gclass.method_66());
		string s = stringBuilder.ToString();
		byte[] array3 = GClass1547.utf8Encoding_0.GetBytes(s);
		MD5 md5_ = GClass1547.md5_0;
		string text4;
		lock (md5_)
		{
			try
			{
				array3 = GClass1547.md5_0.ComputeHash(array3);
				goto IL_BF9;
			}
			catch (Exception)
			{
				text4 = "fail";
			}
		}
		string text5 = text4;
		goto IL_C47;
		IL_BF9:
		char[] array4 = new char[array3.Length * 2];
		for (int l = 0; l < array3.Length; l++)
		{
			array3[l].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array4, l * 2, 2);
		}
		text5 = new string(array4);
		IL_C47:
		string value = text5;
		bool flag2 = !text3.Equals(value);
		if (bool_5)
		{
			return flag2;
		}
		if (bool_3)
		{
			if (text3.Equals(value))
			{
				return true;
			}
			if (GClass1187.bool_15)
			{
				if (DialogResult.OK != MessageBox.Show(GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_TestModeDirtyDialog), "nekiosu", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
				{
					return false;
				}
			}
			else
			{
				DialogResult dialogResult = MessageBox.Show(bool_6 ? "osu! has encountered a problem and needs to close. Would you like to save?" : GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_SaveChangesDialog), "nekiosu", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Cancel)
				{
					return false;
				}
				if (dialogResult == DialogResult.No)
				{
					return true;
				}
			}
		}
		bool flag3 = false;
		string string_ = gclass.string_16;
		string string_2 = gclass.method_66();
		string text6 = gclass.method_64();
		if (bool_4 || text6.ToLower() != gclass.string_16.ToLower())
		{
			if (File.Exists(gclass.method_42() + "\\" + text6) && MessageBox.Show(GClass1311.smethod_0(GEnum116.HitObjectManager_LoadSave_FileAlreadyExistsDialog), "nekiosu", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) == DialogResult.No)
			{
				return false;
			}
			gclass.string_16 = text6;
			if (!bool_4)
			{
				flag3 = true;
			}
		}
		if (gclass.bool_10)
		{
			gclass.method_58();
		}
		try
		{
			string tempFileName = Path.GetTempFileName();
			File.WriteAllText(tempFileName, stringBuilder.ToString());
			File.Delete(gclass.method_66());
			File.Move(tempFileName, gclass.method_66());
		}
		catch (Exception)
		{
			GClass1233.smethod_3("Unable to write to file " + gclass.string_16);
			gclass.string_16 = string_;
			return false;
		}
		if (flag3)
		{
			GClass605.smethod_19(string_2);
		}
		if (this.gclass635_0.list_1.Find((GClass629 gclass629_0) => !gclass629_0.bool_2) != null)
		{
			StringWriter stringWriter2 = new StringWriter();
			try
			{
				if (this.dictionary_0 != null && this.dictionary_0.Count > 0)
				{
					stringWriter2.WriteLine("[Variables]");
					foreach (KeyValuePair<string, string> keyValuePair2 in this.dictionary_0)
					{
						stringWriter2.WriteLine("{0}={1}", keyValuePair2.Key, keyValuePair2.Value);
					}
					stringWriter2.WriteLine();
				}
				this.method_39(stringWriter2, false);
				stringBuilder = stringWriter2.GetStringBuilder();
			}
			finally
			{
				((IDisposable)stringWriter2).Dispose();
			}
			string text7 = stringBuilder.ToString();
			foreach (KeyValuePair<string, string> keyValuePair3 in this.dictionary_0)
			{
				text7 = text7.Replace("," + keyValuePair3.Value, "," + keyValuePair3.Key);
			}
			bool flag;
			try
			{
				string text8 = Path.Combine(gclass.bool_10 ? gclass.method_51() : gclass.method_42(), gclass.method_65());
				string tempFileName2 = Path.GetTempFileName();
				File.WriteAllText(tempFileName2, text7);
				File.Delete(text8);
				File.Move(tempFileName2, text8);
				goto IL_F3A;
			}
			catch
			{
				GClass1233.smethod_3("Unable to write to file " + gclass.method_65());
				flag = false;
			}
			return flag;
			IL_F3A:
			if (this.gclass1051_0.genum215_0 > (GEnum215)1)
			{
				this.gclass1051_0.bool_18 = flag2;
			}
		}
		else
		{
			File.Delete(Path.Combine(gclass.bool_10 ? gclass.method_51() : gclass.method_42(), gclass.method_65()));
		}
		GClass1187.smethod_82(Path.GetFileName(gclass.string_16));
		gclass.method_29();
		if (bool_4)
		{
			gclass.string_8 = null;
		}
		gclass.method_63();
		GClass1519.smethod_69(false);
		return true;
	}

	// Token: 0x06003BD5 RID: 15317 RVA: 0x0018FE24 File Offset: 0x0018E024
	private void method_39(StringWriter stringWriter_0, bool bool_3)
	{
		GClass1095.GClass1092 gclass = new GClass1095.GClass1092();
		gclass.bool_0 = bool_3;
		stringWriter_0.WriteLine("[Events]");
		stringWriter_0.WriteLine("//Background and Video events");
		foreach (GClass629 gclass2 in this.gclass635_0.list_1.FindAll(new Predicate<GClass629>(gclass.method_0)))
		{
			if (gclass2.genum119_0 <= GEnum119.Video)
			{
				this.method_40(gclass2, stringWriter_0);
			}
		}
		if (gclass.bool_0)
		{
			stringWriter_0.WriteLine("//Break Periods");
			foreach (GClass634 gclass3 in this.gclass635_0.list_0)
			{
				stringWriter_0.WriteLine("{0},{1},{2}", (int)gclass3.genum119_0, gclass3.int_2, gclass3.int_0);
			}
		}
		for (int i = 0; i < this.gclass635_0.list_3.Length; i++)
		{
			stringWriter_0.WriteLine("//Storyboard Layer {0} ({1})", i, (GEnum120)i);
			foreach (GClass629 gclass4 in this.gclass635_0.list_3[i].FindAll(new Predicate<GClass629>(gclass.method_1)))
			{
				GEnum119 genum119_ = gclass4.genum119_0;
				if (genum119_ == GEnum119.Sprite || genum119_ == GEnum119.Animation)
				{
					this.method_40(gclass4, stringWriter_0);
				}
			}
		}
		stringWriter_0.WriteLine("//Storyboard Sound Samples");
		foreach (GClass631 gclass5 in this.gclass635_0.list_2.FindAll(new Predicate<GClass631>(gclass.method_2)))
		{
			stringWriter_0.WriteLine("{0},{1},{2},\"{3}\",{4}", new object[]
			{
				gclass5.genum119_0,
				gclass5.int_2,
				(int)gclass5.genum120_0,
				GClass605.smethod_17(gclass5.string_0),
				gclass5.int_3
			});
		}
		this.gclass635_0.list_1.ForEach(new Action<GClass629>(GClass1095.GClass1089.Instance.method_4));
	}

	// Token: 0x06003BD6 RID: 15318 RVA: 0x001900C8 File Offset: 0x0018E2C8
	private void method_40(GClass629 gclass629_0, StringWriter stringWriter_0)
	{
		GClass1360 gclass1360_ = gclass629_0.gclass1360_0;
		if (gclass1360_ != null)
		{
			gclass1360_.list_0.Sort();
		}
		GClass630 gclass = gclass629_0 as GClass630;
		switch (gclass629_0.genum119_0)
		{
		case GEnum119.Background:
			stringWriter_0.WriteLine("{0},{1},\"{2}\",{3},{4}", new object[]
			{
				(int)gclass629_0.genum119_0,
				gclass629_0.int_2,
				GClass605.smethod_17(gclass629_0.string_0),
				(gclass629_0.gclass1360_0 != null) ? gclass629_0.gclass1360_0.gstruct84_1.X.ToString(GClass1187.numberFormatInfo_0) : "0",
				(gclass629_0.gclass1360_0 != null) ? gclass629_0.gclass1360_0.gstruct84_1.Y.ToString(GClass1187.numberFormatInfo_0) : "0"
			});
			break;
		case GEnum119.Video:
			stringWriter_0.WriteLine("{0},{1},\"{2}\"", gclass629_0.genum119_0, gclass629_0.int_2, gclass629_0.string_0);
			break;
		case GEnum119.Sprite:
			stringWriter_0.WriteLine("{0},{1},{2},\"{3}\",{4},{5}", new object[]
			{
				gclass629_0.genum119_0,
				gclass629_0.genum120_0,
				gclass629_0.gclass1360_0.genum275_0,
				gclass629_0.string_0,
				gclass629_0.gclass1360_0.gstruct84_0.X.ToString(GClass1187.numberFormatInfo_0),
				gclass629_0.gclass1360_0.gstruct84_0.Y.ToString(GClass1187.numberFormatInfo_0)
			});
			break;
		case GEnum119.Animation:
			stringWriter_0.WriteLine("{0},{1},{2},\"{3}\",{4},{5},{6},{7},{8}", new object[]
			{
				gclass629_0.genum119_0,
				gclass629_0.genum120_0,
				gclass629_0.gclass1360_0.genum275_0,
				gclass629_0.string_0,
				gclass629_0.gclass1360_0.gstruct84_0.X.ToString(GClass1187.numberFormatInfo_0),
				gclass629_0.gclass1360_0.gstruct84_0.Y.ToString(GClass1187.numberFormatInfo_0),
				gclass.gclass1362_0.int_8,
				gclass.double_0.ToString(GClass1187.numberFormatInfo_0),
				gclass.gclass1362_0.genum204_0
			});
			break;
		}
		if (gclass629_0.gclass1360_0 != null)
		{
			if (gclass629_0.gclass1360_0.list_1 != null)
			{
				foreach (GClass1423 gclass2 in gclass629_0.gclass1360_0.list_1)
				{
					stringWriter_0.WriteLine(" L,{0},{1}", gclass2.int_1, gclass2.int_0);
					gclass2.list_0.Sort();
					foreach (GClass1413 gclass3 in gclass2.list_0)
					{
						if (gclass3.byte_0 != 149)
						{
							if (gclass3.method_0() == 0)
							{
								stringWriter_0.Write("  {0},{1},{2},,", GClass1095.smethod_15(gclass3.genum201_0), (int)gclass3.genum264_0, gclass3.int_0);
							}
							else
							{
								stringWriter_0.Write("  {0},{1},{2},{3},", new object[]
								{
									GClass1095.smethod_15(gclass3.genum201_0),
									(int)gclass3.genum264_0,
									gclass3.int_0,
									gclass3.int_1
								});
							}
							this.method_41(stringWriter_0, gclass3);
							stringWriter_0.WriteLine();
						}
					}
				}
			}
			foreach (GClass1413 gclass4 in gclass629_0.gclass1360_0.list_0)
			{
				if (!gclass4.bool_1 && gclass4.byte_0 != 149)
				{
					if (gclass4.method_0() == 0)
					{
						stringWriter_0.Write(" {0},{1},{2},,", GClass1095.smethod_15(gclass4.genum201_0), (int)gclass4.genum264_0, gclass4.int_0);
					}
					else
					{
						stringWriter_0.Write(" {0},{1},{2},{3},", new object[]
						{
							GClass1095.smethod_15(gclass4.genum201_0),
							(int)gclass4.genum264_0,
							gclass4.int_0,
							gclass4.int_1
						});
					}
					this.method_41(stringWriter_0, gclass4);
					stringWriter_0.WriteLine();
				}
			}
		}
		if (gclass629_0.dictionary_0.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<GEnum121, List<GClass1424>> keyValuePair in gclass629_0.dictionary_0)
		{
			foreach (GClass1424 gclass5 in keyValuePair.Value)
			{
				if (gclass5.int_2 == 0)
				{
					stringWriter_0.Write(" T,{0}", gclass5.gclass640_0);
				}
				else
				{
					stringWriter_0.Write(" T,{0},{1},{2}", gclass5.gclass640_0, gclass5.int_3, gclass5.int_2);
				}
				if (gclass5.gclass640_0.method_0())
				{
					stringWriter_0.WriteLine(",{0}", (int)(GEnum121.None - gclass5.gclass640_0.method_1()));
				}
				else
				{
					stringWriter_0.WriteLine();
				}
				gclass5.list_0.Sort();
				foreach (GClass1413 gclass6 in gclass5.list_0)
				{
					if (gclass6.byte_0 != 149)
					{
						if (gclass6.method_0() == 0)
						{
							stringWriter_0.Write("  {0},{1},{2},,", GClass1095.smethod_15(gclass6.genum201_0), (int)gclass6.genum264_0, gclass6.int_0);
						}
						else
						{
							stringWriter_0.Write("  {0},{1},{2},{3},", new object[]
							{
								GClass1095.smethod_15(gclass6.genum201_0),
								(int)gclass6.genum264_0,
								gclass6.int_0,
								gclass6.int_1
							});
						}
						this.method_41(stringWriter_0, gclass6);
						stringWriter_0.WriteLine();
					}
				}
			}
		}
	}

	// Token: 0x06003BD7 RID: 15319 RVA: 0x001907F8 File Offset: 0x0018E9F8
	internal static string smethod_14(List<GClass1539> list_7)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (GClass1539 gclass in list_7)
		{
			if (gclass.double_0 != 0.0)
			{
				stringBuilder.AppendFormat(GClass1187.numberFormatInfo_0, "{0},{1},{2},{3},{4},{5},{6},{7}\r\n", new object[]
				{
					gclass.double_1,
					gclass.double_0,
					(int)gclass.genum226_0,
					(int)gclass.genum225_0,
					(int)gclass.genum224_0,
					gclass.int_0,
					gclass.method_0() ? "1" : "0",
					(int)gclass.genum227_0
				});
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06003BD8 RID: 15320 RVA: 0x001908F8 File Offset: 0x0018EAF8
	private static string smethod_15(GEnum201 genum201_0)
	{
		string result;
		if (genum201_0 != GEnum201.MovementX)
		{
			if (genum201_0 != GEnum201.MovementY)
			{
				result = genum201_0.ToString().Substring(0, 1);
			}
			else
			{
				result = "MY";
			}
		}
		else
		{
			result = "MX";
		}
		return result;
	}

	// Token: 0x06003BD9 RID: 15321 RVA: 0x0019093C File Offset: 0x0018EB3C
	private void method_41(StringWriter stringWriter_0, GClass1413 gclass1413_0)
	{
		GEnum201 genum201_ = gclass1413_0.genum201_0;
		if (genum201_ <= GEnum201.ParameterFlipHorizontal)
		{
			if (genum201_ <= GEnum201.Rotation)
			{
				switch (genum201_)
				{
				case GEnum201.Movement:
					goto IL_16A;
				case GEnum201.Fade:
				case GEnum201.Scale:
					goto IL_225;
				case GEnum201.Movement | GEnum201.Fade:
					break;
				default:
					if (genum201_ != GEnum201.Rotation)
					{
						return;
					}
					goto IL_225;
				}
			}
			else if (genum201_ != GEnum201.Colour)
			{
				if (genum201_ != GEnum201.ParameterFlipHorizontal)
				{
					return;
				}
				stringWriter_0.Write("H");
				return;
			}
			else
			{
				if (gclass1413_0.gstruct88_0 == gclass1413_0.gstruct88_1)
				{
					stringWriter_0.Write("{0},{1},{2}", gclass1413_0.gstruct88_0.R, gclass1413_0.gstruct88_0.G, gclass1413_0.gstruct88_0.B);
					return;
				}
				stringWriter_0.Write("{0},{1},{2},{3},{4},{5}", new object[]
				{
					gclass1413_0.gstruct88_0.R,
					gclass1413_0.gstruct88_0.G,
					gclass1413_0.gstruct88_0.B,
					gclass1413_0.gstruct88_1.R,
					gclass1413_0.gstruct88_1.G,
					gclass1413_0.gstruct88_1.B
				});
				return;
			}
		}
		else if (genum201_ <= GEnum201.MovementX)
		{
			if (genum201_ == GEnum201.ParameterFlipVertical)
			{
				stringWriter_0.Write("V");
				return;
			}
			if (genum201_ != GEnum201.MovementX)
			{
				return;
			}
			goto IL_225;
		}
		else
		{
			if (genum201_ == GEnum201.MovementY)
			{
				goto IL_225;
			}
			if (genum201_ == GEnum201.VectorScale)
			{
				goto IL_16A;
			}
			if (genum201_ != GEnum201.ParameterAdditive)
			{
				return;
			}
			stringWriter_0.Write("A");
		}
		return;
		IL_16A:
		if (gclass1413_0.gstruct84_0 == gclass1413_0.gstruct84_1)
		{
			stringWriter_0.Write("{0},{1}", gclass1413_0.gstruct84_0.X.ToString(GClass1187.numberFormatInfo_0), gclass1413_0.gstruct84_0.Y.ToString(GClass1187.numberFormatInfo_0));
			return;
		}
		stringWriter_0.Write("{0},{1},{2},{3}", new object[]
		{
			gclass1413_0.gstruct84_0.X.ToString(GClass1187.numberFormatInfo_0),
			gclass1413_0.gstruct84_0.Y.ToString(GClass1187.numberFormatInfo_0),
			gclass1413_0.gstruct84_1.X.ToString(GClass1187.numberFormatInfo_0),
			gclass1413_0.gstruct84_1.Y.ToString(GClass1187.numberFormatInfo_0)
		});
		return;
		IL_225:
		if (gclass1413_0.float_0 == gclass1413_0.float_1)
		{
			stringWriter_0.Write("{0}", gclass1413_0.float_0.ToString(GClass1187.numberFormatInfo_0));
			return;
		}
		stringWriter_0.Write("{0},{1}", gclass1413_0.float_0.ToString(GClass1187.numberFormatInfo_0), gclass1413_0.float_1.ToString(GClass1187.numberFormatInfo_0));
	}

	// Token: 0x06003BDA RID: 15322 RVA: 0x0002B10A File Offset: 0x0002930A
	internal GClass1056 method_42()
	{
		if (this.int_18 > 0)
		{
			return this.list_3[this.int_18 - 1];
		}
		return null;
	}

	// Token: 0x06003BDB RID: 15323 RVA: 0x0002B12A File Offset: 0x0002932A
	internal GClass1056 method_43(int int_20)
	{
		if (int_20 >= 0 && int_20 < this.int_18)
		{
			return this.list_3[int_20];
		}
		return null;
	}

	// Token: 0x06003BDC RID: 15324 RVA: 0x0002B147 File Offset: 0x00029347
	internal GClass1056 method_44(GClass634 gclass634_0)
	{
		return this.list_3[this.method_56(gclass634_0)];
	}

	// Token: 0x06003BDD RID: 15325 RVA: 0x0002B15B File Offset: 0x0002935B
	internal GClass1056 method_45(GClass634 gclass634_0)
	{
		return this.list_3[this.method_54(gclass634_0)];
	}

	// Token: 0x06003BDE RID: 15326 RVA: 0x0002B16F File Offset: 0x0002936F
	internal virtual GClass1056 GetFirstGameplayHitObject()
	{
		if (this.int_18 <= 0)
		{
			return null;
		}
		return this.list_3[0];
	}

	// Token: 0x06003BDF RID: 15327 RVA: 0x0002A5BF File Offset: 0x000287BF
	internal virtual int GetReplayOpenUntil(GClass1056 gclass1056_2)
	{
		return gclass1056_2.int_1;
	}

	// Token: 0x06003BE0 RID: 15328 RVA: 0x0002B188 File Offset: 0x00029388
	internal virtual GClass1056 GetLastGameplayHitObject()
	{
		if (this.int_18 <= 0)
		{
			return null;
		}
		return this.list_3[this.int_18 - 1];
	}

	// Token: 0x06003BE1 RID: 15329 RVA: 0x00190BC4 File Offset: 0x0018EDC4
	internal GClass1056 method_46(int int_20, int int_21, float float_4, bool bool_3, Predicate<GClass1056> predicate_0)
	{
		if (this.list_4.Count == 0)
		{
			return null;
		}
		GStruct84 gstruct = new GStruct84((float)int_20, (float)int_21);
		GClass1056 gclass = null;
		int num = 0;
		foreach (GClass1056 gclass2 in this.list_4)
		{
			if ((predicate_0 != null || gclass2.IsActive()) && (predicate_0 == null || predicate_0(gclass2)))
			{
				int num2 = Math.Min(Math.Abs(gclass2.int_0 - GClass1519.int_4), Math.Abs(gclass2.int_1 - GClass1519.int_4));
				if (gclass == null || num2 <= num)
				{
					if (GStruct84.DistanceSquared(gstruct, bool_3 ? gclass2.gstruct84_1 : gclass2.gstruct84_0) >= float_4 * float_4 && GStruct84.DistanceSquared(gstruct, bool_3 ? gclass2.method_1() : gclass2.GetCurrentPosition()) >= float_4 * float_4)
					{
						GClass1058 gclass3 = gclass2 as GClass1058;
						if (((gclass3 != null) ? gclass3.list_6 : null) == null)
						{
							continue;
						}
						using (List<GClass1612>.Enumerator enumerator2 = gclass3.list_6.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								GClass1612 gclass4 = enumerator2.Current;
								GStruct84 gstruct2 = gclass4.gstruct84_0;
								if (gclass4.bool_1)
								{
									gstruct2 = gclass4.method_4(gstruct);
								}
								if (bool_3)
								{
									gstruct2 -= gclass3.gstruct84_0 - gclass3.gstruct84_1;
								}
								if (GStruct84.Distance(gstruct, gstruct2) < float_4)
								{
									gclass = gclass2;
									num = num2;
									break;
								}
							}
							continue;
						}
					}
					gclass = gclass2;
					num = num2;
				}
			}
		}
		return gclass;
	}

	// Token: 0x06003BE2 RID: 15330 RVA: 0x0002B1A8 File Offset: 0x000293A8
	internal GClass1056 method_47(float float_4, float float_5, bool bool_3)
	{
		return this.method_48(float_4, float_5, bool_3, this.float_0);
	}

	// Token: 0x06003BE3 RID: 15331 RVA: 0x00190D9C File Offset: 0x0018EF9C
	internal GClass1056 method_48(float float_4, float float_5, bool bool_3, float float_6)
	{
		bool flag = !GClass1328.smethod_0() && bool_3;
		GStruct84 gstruct84_ = new GStruct84(float_4, float_5);
		foreach (GClass1056 gclass in this.list_4)
		{
			if ((!flag || gclass.bool_7) && gclass.HitTest(gstruct84_, bool_3, float_6))
			{
				return gclass;
			}
		}
		return null;
	}

	// Token: 0x06003BE4 RID: 15332 RVA: 0x00190E20 File Offset: 0x0018F020
	internal int method_49(int int_20, int int_21, int int_22, bool bool_3)
	{
		int num = int_21 - 1;
		bool flag = false;
		if (bool_3)
		{
			int_22 = int_20 - int_22;
		}
		if (num >= this.int_18)
		{
			return -1;
		}
		bool flag2 = num >= 0;
		while (flag2 && !flag)
		{
			GClass1056 gclass = this.list_3[num];
			if ((flag2 = (gclass.int_0 >= int_22)) && !(flag = (int_20 <= gclass.int_1 && int_20 >= gclass.int_0)))
			{
				num--;
				flag2 = (num >= 0);
			}
		}
		if (!flag)
		{
			return -1;
		}
		return num;
	}

	// Token: 0x06003BE5 RID: 15333 RVA: 0x00190EA4 File Offset: 0x0018F0A4
	internal int method_50(int int_20, int int_21)
	{
		int num = int_20;
		int result = -1;
		int num2 = int_21;
		while (num2 != -1)
		{
			num2 = this.method_49(int_20, num2, this.int_4, true);
			if (num2 >= 0)
			{
				GClass1056 gclass = this.list_3[num2];
				if (gclass.int_1 > num)
				{
					num = gclass.int_1;
					result = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x06003BE6 RID: 15334 RVA: 0x00190EF4 File Offset: 0x0018F0F4
	internal int method_51(int int_20)
	{
		bool flag;
		return this.method_52(int_20, out flag);
	}

	// Token: 0x06003BE7 RID: 15335 RVA: 0x00190F0C File Offset: 0x0018F10C
	internal int method_52(int int_20, out bool bool_3)
	{
		int num = this.method_53(new GClass1082(this, int_20));
		bool_3 = (num >= 0);
		if (!bool_3)
		{
			num = ~num;
		}
		return num;
	}

	// Token: 0x06003BE8 RID: 15336 RVA: 0x0002B1B9 File Offset: 0x000293B9
	internal int method_53(GClass1056 gclass1056_2)
	{
		return this.list_3.BinarySearch(gclass1056_2);
	}

	// Token: 0x06003BE9 RID: 15337 RVA: 0x00190F38 File Offset: 0x0018F138
	internal int method_54(GClass634 gclass634_0)
	{
		int num = gclass634_0.GetDuration() / 2 + gclass634_0.int_2;
		int num2 = this.list_3.BinarySearch(new GClass1082(this, num));
		if (num2 < 0)
		{
			num2 = ~num2;
		}
		return num2;
	}

	// Token: 0x06003BEA RID: 15338 RVA: 0x00190F70 File Offset: 0x0018F170
	internal bool method_55(GClass1056 gclass1056_2, bool bool_3)
	{
		GClass1095.GClass1093 gapQuery = new GClass1095.GClass1093();
		gapQuery.gclass1056_0 = gclass1056_2;
		int num = this.list_3.FindIndex((GClass1056 gclass1056_0) => gclass1056_0 == gapQuery.gclass1056_0);
		if (num <= 0)
		{
			return bool_3;
		}
		gapQuery.int_1 = this.list_3[num].int_0;
		gapQuery.int_0 = this.list_3[num - 1].int_1;
		return this.gclass635_0.list_0.Find(new Predicate<GClass634>(gapQuery.method_0)) != null;
	}

	// Token: 0x06003BEB RID: 15339 RVA: 0x0002B1C7 File Offset: 0x000293C7
	internal int method_56(GClass634 gclass634_0)
	{
		return this.method_54(gclass634_0) - 1;
	}

	// Token: 0x06003BEC RID: 15340 RVA: 0x0002B1D2 File Offset: 0x000293D2
	internal void method_57()
	{
		this.RebuildTimeWindowObjects();
		this.UpdateTimeWindowObjects();
	}

	// Token: 0x06003BED RID: 15341 RVA: 0x00191018 File Offset: 0x0018F218
	internal virtual void RebuildTimeWindowObjects()
	{
		GClass572 gclass572_ = GClass572.gclass572_0;
		this.int_18 = this.list_3.Count;
		int num = (gclass572_ != null || !this.IsInfiniteApproach) ? this.int_0 : this.LeadInPreemptTime;
		int val = GClass1519.int_4 - ((gclass572_ == null || GClass1486.gclass1491_67) ? num : this.method_23());
		int num2 = GClass1519.int_4 + num;
		if (gclass572_ != null)
		{
			val = Math.Min(val, gclass572_.int_5);
			num2 = Math.Max(num2, gclass572_.int_6);
		}
		int num3 = this.list_3.BinarySearch(new GClass1082(this, val));
		if (num3 < 0)
		{
			num3 = ~num3;
		}
		int num4 = num3;
		while (num4 < this.int_18 - 1 && this.list_3[num4].int_0 <= num2)
		{
			num4++;
		}
		if (num3 == this.int_18)
		{
			this.list_4.Clear();
			if (gclass572_ != null)
			{
				this.gclass1405_0.list_2.Clear();
			}
			return;
		}
		this.list_4 = this.list_3.GetRange(num3, 1 + num4 - num3);
		if (gclass572_ == null)
		{
			return;
		}
		this.gclass1405_0.list_2.Clear();
		this.list_4.ForEach(new Action<GClass1056>(this.method_31));
		if (this.gclass1051_0.method_2() == GEnum149.Osu)
		{
			if (GClass1486.gclass1491_69)
			{
				this.method_26(num3, num4);
			}
			if (GClass1486.gclass1491_68)
			{
				this.method_29(num3, num4);
			}
		}
		foreach (GClass1056 gclass in gclass572_.gclass808_0.list_1)
		{
			if (!this.list_4.Contains(gclass))
			{
				if (gclass.HasObjectType(GEnum165.Slider))
				{
					GClass1058 gclass2 = gclass as GClass1058;
					GClass1076 gclass3 = gclass2.gclass1076_0;
					this.gclass1405_0.method_11(gclass3.gclass1360_3);
					if (gclass2.method_8().Count > 1)
					{
						gclass3 = gclass2.method_8()[1];
						this.gclass1405_0.method_11(gclass3.gclass1360_3);
					}
				}
				else
				{
					GClass1076 gclass4 = gclass as GClass1076;
					if (gclass4 != null)
					{
						this.gclass1405_0.method_11(gclass4.gclass1360_3);
					}
				}
			}
		}
	}

	// Token: 0x06003BEE RID: 15342 RVA: 0x00191268 File Offset: 0x0018F468
	internal virtual void UpdateTimeWindowObjects()
	{
		foreach (GClass1056 gclass in this.list_4)
		{
			gclass.Update();
			this.ProcessOverdueJudgement(gclass);
		}
	}

	// Token: 0x04002BFA RID: 11258
	internal int int_4;

	// Token: 0x04002BFB RID: 11259
	internal int int_5;

	// Token: 0x04002BFC RID: 11260
	internal bool bool_0;

	// Token: 0x04002BFD RID: 11261
	internal static List<GClass1095> list_0 = new List<GClass1095>();

	// Token: 0x04002BFE RID: 11262
	internal static readonly int int_6 = 400;

	// Token: 0x04002BFF RID: 11263
	internal static readonly int int_7 = 240;

	// Token: 0x04002C00 RID: 11264
	internal static readonly int int_8 = 32;

	// Token: 0x04002C01 RID: 11265
	internal static readonly int int_9 = 128;

	// Token: 0x04002C02 RID: 11266
	internal static readonly int int_10 = 800;

	// Token: 0x04002C03 RID: 11267
	internal static readonly int int_11 = 120;

	// Token: 0x04002C04 RID: 11268
	internal static readonly int int_12 = 600;

	// Token: 0x04002C05 RID: 11269
	internal static readonly int int_13 = 500;

	// Token: 0x04002C06 RID: 11270
	internal GClass1051 gclass1051_0;

	// Token: 0x04002C07 RID: 11271
	internal GClass615<GEnum148> gclass615_0;

	// Token: 0x04002C08 RID: 11272
	internal float float_2;

	// Token: 0x04002C09 RID: 11273
	internal float float_3;

	// Token: 0x04002C0A RID: 11274
	internal List<int> list_1;

	// Token: 0x04002C0B RID: 11275
	internal bool bool_1;

	// Token: 0x04002C0C RID: 11276
	internal List<GStruct88> list_2 = new List<GStruct88>();

	// Token: 0x04002C0D RID: 11277
	public int int_14;

	// Token: 0x04002C0E RID: 11278
	internal int int_15;

	// Token: 0x04002C0F RID: 11279
	internal int int_16;

	// Token: 0x04002C10 RID: 11280
	internal int int_17;

	// Token: 0x04002C11 RID: 11281
	internal GClass635 gclass635_0;

	// Token: 0x04002C12 RID: 11282
	protected internal GClass1083 gclass1083_0;

	// Token: 0x04002C13 RID: 11283
	internal List<GClass1056> list_3 = new List<GClass1056>();

	// Token: 0x04002C14 RID: 11284
	internal int int_18;

	// Token: 0x04002C15 RID: 11285
	internal List<GClass1056> list_4 = new List<GClass1056>();

	// Token: 0x04002C16 RID: 11286
	internal List<GClass1056> list_5 = new List<GClass1056>();

	// Token: 0x04002C17 RID: 11287
	internal GClass1056 gclass1056_0;

	// Token: 0x04002C18 RID: 11288
	internal GClass1405 gclass1405_0;

	// Token: 0x04002C19 RID: 11289
	private Dictionary<string, string> dictionary_0;

	// Token: 0x04002C1A RID: 11290
	internal GClass1005 gclass1005_0;

	// Token: 0x04002C1B RID: 11291
	private List<GClass1362> list_6 = new List<GClass1362>();

	// Token: 0x04002C1C RID: 11292
	private GClass1095.GDelegate87 gdelegate87_0;

	// Token: 0x04002C1D RID: 11293
	private GClass1056 gclass1056_1;

	// Token: 0x04002C1E RID: 11294
	internal GClass1118 gclass1118_0;

	// Token: 0x04002C1F RID: 11295
	internal GClass1123 gclass1123_0;

	// Token: 0x04002C20 RID: 11296
	internal GClass1116 gclass1116_0;

	// Token: 0x04002C21 RID: 11297
	private Random random_0;

	// Token: 0x04002C22 RID: 11298
	private Random random_1;

	// Token: 0x04002C23 RID: 11299
	private GClass971 gclass971_0;

	// Token: 0x04002C24 RID: 11300
	private GEnum148 genum148_0;

	// Token: 0x04002C25 RID: 11301
	private GClass1115 gclass1115_0;

	// Token: 0x04002C26 RID: 11302
	private bool bool_2;

	// Token: 0x04002C27 RID: 11303
	internal Action action_0;

	// Token: 0x04002C28 RID: 11304
	internal const int int_19 = 86400000;

	// Token: 0x04002C29 RID: 11305
	internal Class114 class114_0;

	// Token: 0x04002C2A RID: 11306
	internal HashSet<GClass1357> hashSet_0;

	// Token: 0x02000805 RID: 2053
	[Attribute2]
	[Serializable]
	public sealed class GClass1089
	{
		// Token: 0x06003BF0 RID: 15344 RVA: 0x0002B1E0 File Offset: 0x000293E0
		internal bool method_0(GClass1056 gclass1056_0)
		{
			return gclass1056_0.HasObjectType(GEnum165.Slider);
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x0002B1E9 File Offset: 0x000293E9
		internal void method_1(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_10();
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x0002B1E9 File Offset: 0x000293E9
		internal void method_2(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_10();
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x00020D4E File Offset: 0x0001EF4E
		internal void method_3(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x0002B1F1 File Offset: 0x000293F1
		internal void method_4(GClass629 gclass629_0)
		{
			gclass629_0.int_1 = 0;
		}

		// Token: 0x04002C2B RID: 11307
		public static readonly GClass1095.GClass1089 Instance = new GClass1095.GClass1089();

		// Token: 0x04002C2C RID: 11308
		public static Predicate<GClass1056> predicate;

		// Token: 0x04002C2D RID: 11309
		public static Action<GClass1357> action;

		// Token: 0x04002C2E RID: 11310
		public static Action<GClass1357> action2;

		// Token: 0x04002C2F RID: 11311
		public static Action<GClass1357> action3;

		// Token: 0x04002C30 RID: 11312
		public static Action<GClass1056> action4;

		// Token: 0x04002C31 RID: 11313
		public static Action<GEnum224> action5;

		// Token: 0x04002C32 RID: 11314
		public static Predicate<GClass629> predicate2;

		// Token: 0x04002C33 RID: 11315
		public static Action<GClass629> action6;
	}

	// Token: 0x02000806 RID: 2054
	[Attribute2]
	public sealed class GClass1090
	{
		// Token: 0x04002C34 RID: 11316
		public int int_0;

		// Token: 0x04002C35 RID: 11317
		public int int_1;

		// Token: 0x04002C36 RID: 11318
		public bool bool_0;
	}

	// Token: 0x02000807 RID: 2055
	[Attribute2]
	public sealed class GClass1091
	{
		// Token: 0x06003BF8 RID: 15352 RVA: 0x0002B206 File Offset: 0x00029406
		internal bool method_0(GClass1056 gclass1056_1)
		{
			return gclass1056_1.int_0 == this.gclass1056_0.int_0;
		}

		// Token: 0x04002C37 RID: 11319
		public GClass1056 gclass1056_0;
	}

	// Token: 0x02000808 RID: 2056
	// (Invoke) Token: 0x06003BFB RID: 15355
	[Attribute2]
	public delegate void GDelegate87(GEnum162 genum162_0, string string_0, GClass1056 gclass1056_0);

	// Token: 0x02000809 RID: 2057
	[Attribute2]
	public sealed class GClass1092
	{
		// Token: 0x06003BFE RID: 15358 RVA: 0x0002B21B File Offset: 0x0002941B
		internal bool method_0(GClass629 gclass629_0)
		{
			return (gclass629_0.bool_1 && gclass629_0.bool_2) == this.bool_0;
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x0002B236 File Offset: 0x00029436
		internal bool method_1(GClass629 gclass629_0)
		{
			return gclass629_0.bool_2 == this.bool_0;
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x0002B236 File Offset: 0x00029436
		internal bool method_2(GClass631 gclass631_0)
		{
			return gclass631_0.bool_2 == this.bool_0;
		}

		// Token: 0x04002C38 RID: 11320
		public bool bool_0;
	}

	// Token: 0x0200080A RID: 2058
	[Attribute2]
	public sealed class GClass1093
	{
		// Token: 0x06003C02 RID: 15362 RVA: 0x0002B246 File Offset: 0x00029446
		internal bool method_0(GClass634 gclass634_0)
		{
			return gclass634_0.int_2 > this.int_0 && gclass634_0.int_0 < this.int_1;
		}

		// Token: 0x04002C39 RID: 11321
		public GClass1056 gclass1056_0;

		// Token: 0x04002C3A RID: 11322
		public int int_0;

		// Token: 0x04002C3B RID: 11323
		public int int_1;
	}
}
