using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Windows.Forms;

// Token: 0x02000B5E RID: 2910
public sealed class GClass1051 : GClass1050, IComparable<GClass1051>, GInterface53
{
	// Token: 0x06005032 RID: 20530 RVA: 0x00037D30 File Offset: 0x00035F30
	internal bool method_0()
	{
		if (!this.bool_27)
		{
			return !this.bool_24 && !GClass1486.gclass1491_78;
		}
		return !this.bool_24;
	}

	// Token: 0x06005033 RID: 20531 RVA: 0x001FFD3C File Offset: 0x001FDF3C
	public GClass1051()
	{
		for (int i = 0; i < this.dictionary_0.Length; i++)
		{
			this.dictionary_0[i] = new Dictionary<int, float>();
		}
	}

	// Token: 0x06005034 RID: 20532 RVA: 0x001FFE44 File Offset: 0x001FE044
	internal GClass1051(string string_23)
	{
		this.string_16 = Path.GetFileName(string_23);
		this.method_43(Path.GetDirectoryName(string_23));
		this.method_63();
	}

	// Token: 0x06005035 RID: 20533 RVA: 0x00037D5B File Offset: 0x00035F5B
	internal bool method_1()
	{
		return GClass1187.genum113_1 == GEnum113.Edit || GClass1187.gclass563_0 is GClass568;
	}

	// Token: 0x06005036 RID: 20534 RVA: 0x00037D74 File Offset: 0x00035F74
	internal GEnum149 method_2()
	{
		return this.genum149_0;
	}

	// Token: 0x06005037 RID: 20535 RVA: 0x00037D7C File Offset: 0x00035F7C
	internal void method_3(GEnum149 genum149_2)
	{
		if (Enum.IsDefined(typeof(GEnum149), genum149_2))
		{
			this.genum149_0 = genum149_2;
			return;
		}
		this.genum149_0 = GEnum149.Osu;
	}

	// Token: 0x06005038 RID: 20536 RVA: 0x00037DA4 File Offset: 0x00035FA4
	public int CompareTo(GClass1051 other)
	{
		return this.string_16.CompareTo(other.string_16);
	}

	// Token: 0x06005039 RID: 20537 RVA: 0x001FFF4C File Offset: 0x001FE14C
	internal void method_4()
	{
		string str = this.string_0;
		string text = (this.string_21.Length > 0) ? (" [" + this.string_21 + "]") : string.Empty;
		if (this.string_0.Length > 0)
		{
			this.string_19 = str + " - " + this.string_3;
			str = ((this.string_20.Length > 0) ? (this.string_20 + " (" + this.string_0 + ")") : this.string_0);
			this.string_13 = this.string_19 + text;
			this.string_14 = str + " - " + this.string_3 + text;
		}
		else if (this.string_3.Length > 0)
		{
			this.string_19 = this.string_3;
			this.string_13 = this.string_3 + text;
			this.string_14 = this.string_13;
		}
		else
		{
			this.string_19 = Path.GetFileName(this.string_16);
			this.string_13 = this.string_19;
			this.string_14 = this.string_13;
		}
		if (!string.IsNullOrEmpty(this.string_10))
		{
			this.string_13 = this.string_13 + " (" + this.string_10 + ")";
			this.string_14 = this.string_14 + " (" + this.string_10 + ")";
		}
		if (this.string_3.Length > 0)
		{
			this.string_15 = this.string_3 + text;
			return;
		}
		this.string_15 = Path.GetFileName(this.string_16);
	}

	// Token: 0x0600503A RID: 20538 RVA: 0x00037DB7 File Offset: 0x00035FB7
	internal void method_5()
	{
		GClass1187.smethod_52(string.Format(GClass1285.smethod_5(), this.int_2));
	}

	// Token: 0x0600503B RID: 20539 RVA: 0x00037DD3 File Offset: 0x00035FD3
	internal void method_6()
	{
		GClass1187.smethod_52(string.Format(GClass1285.smethod_1(), this.int_3, this.int_2));
	}

	// Token: 0x0600503C RID: 20540 RVA: 0x00037DFA File Offset: 0x00035FFA
	public override string ToString()
	{
		return this.string_13;
	}

	// Token: 0x0600503D RID: 20541 RVA: 0x00037E02 File Offset: 0x00036002
	internal void method_7()
	{
		this.double_2 = 0.0;
	}

	// Token: 0x0600503E RID: 20542 RVA: 0x00037E13 File Offset: 0x00036013
	internal string method_8()
	{
		if (GClass1486.gclass1491_103 && !string.IsNullOrEmpty(this.string_4))
		{
			return this.string_4;
		}
		return this.string_3;
	}

	// Token: 0x0600503F RID: 20543 RVA: 0x00037E3B File Offset: 0x0003603B
	internal string method_9()
	{
		if (GClass1486.gclass1491_103 && !string.IsNullOrEmpty(this.string_1))
		{
			return this.string_1;
		}
		return this.string_0;
	}

	// Token: 0x06005040 RID: 20544 RVA: 0x002000F4 File Offset: 0x001FE2F4
	internal string method_10()
	{
		if (GClass1486.gclass1491_103 && !string.IsNullOrEmpty(this.string_1) && !string.IsNullOrEmpty(this.string_4))
		{
			return this.string_1 + " - " + this.string_4;
		}
		return this.string_19;
	}

	// Token: 0x06005041 RID: 20545 RVA: 0x00200144 File Offset: 0x001FE344
	internal string method_11()
	{
		if (GClass1486.gclass1491_103 && !string.IsNullOrEmpty(this.string_1) && !string.IsNullOrEmpty(this.string_4))
		{
			string text = (this.string_20.Length > 0) ? (this.string_20 + " (" + this.string_1 + ")") : this.string_1;
			string text2 = string.Empty;
			if (!string.IsNullOrEmpty(this.string_10))
			{
				text2 = " (" + this.string_10 + ")";
			}
			return string.Concat(new string[]
			{
				text,
				" - ",
				this.string_4,
				(this.string_21.Length > 0) ? (" [" + this.string_21 + "]") : string.Empty,
				text2
			});
		}
		return this.string_14;
	}

	// Token: 0x06005042 RID: 20546 RVA: 0x00200234 File Offset: 0x001FE434
	internal GEnum132 method_12()
	{
		double num = this.method_17(this.method_2(), GEnum148.None);
		if (num < 2.0)
		{
			return GEnum132.Easy;
		}
		if (num < 2.7)
		{
			return GEnum132.Normal;
		}
		if (num < 4.0)
		{
			return GEnum132.Hard;
		}
		if (num < 5.3)
		{
			return GEnum132.Insane;
		}
		if (num < 6.5)
		{
			return GEnum132.Expert;
		}
		return GEnum132.ExpertPlus;
	}

	// Token: 0x06005043 RID: 20547 RVA: 0x00200298 File Offset: 0x001FE498
	internal double method_13()
	{
		return (double)((this.float_2 + this.float_3 + this.float_1 + GClass1614.smethod_18((float)this.int_12 / (float)this.int_10 * 8f, 0f, 16f)) / 38f * 5f);
	}

	// Token: 0x06005044 RID: 20548 RVA: 0x002002EC File Offset: 0x001FE4EC
	internal int method_14()
	{
		return (int)Math.Round((double)((this.float_2 + this.float_3 + this.float_1 + GClass1614.smethod_18((float)this.int_12 / (float)this.int_10 * 8f, 0f, 16f)) / 38f * 5f));
	}

	// Token: 0x06005045 RID: 20549 RVA: 0x00200348 File Offset: 0x001FE548
	internal double method_15()
	{
		if (this.double_2 > 0.0)
		{
			return this.double_2;
		}
		int num = (int)(this.ushort_0 + 2 * this.ushort_1 + 3 * this.ushort_2);
		double num2 = (double)num / (double)this.int_10;
		if (num != 0 && this.list_2.Count != 0)
		{
			double num3 = ((double)((float)this.ushort_1 / (float)num) >= 0.1) ? (((double)(this.float_2 + this.float_3 + this.float_1) + Math.Max(0.0, Math.Min(4.0, 1000.0 / this.list_2[0].double_0 * this.double_0 - 1.5) * 2.5)) * 0.75) : ((double)(this.float_2 + this.float_3 + this.float_1));
			double val = (num3 > 21.0) ? ((Math.Min(num3, 30.0) / 3.0 * 4.0 + Math.Min(20.0 - 0.032 * Math.Pow(num2 - 5.0, 4.0), 20.0)) / 10.0) : ((num2 >= 2.5) ? ((Math.Min(num3, 18.0) / 18.0 * 10.0 + Math.Min(40.0 - 40.0 / Math.Pow(5.0, 3.5) * Math.Pow(Math.Min(num2, 5.0) - 5.0, 4.0), 40.0)) / 10.0) : ((num2 >= 1.0) ? ((Math.Min(num3, 18.0) / 18.0 * 10.0 + Math.Min(25.0 * (num2 - 1.0), 40.0)) / 10.0) : (Math.Min(num3, 18.0) / 18.0 * 10.0 / 10.0 + 0.25)));
			this.double_2 = Math.Min(5.0, val);
			return this.double_2;
		}
		return 0.0;
	}

	// Token: 0x06005046 RID: 20550 RVA: 0x00200624 File Offset: 0x001FE824
	public GClass1132 method_16(GEnum149 genum149_2)
	{
		GClass1132 result;
		switch (genum149_2)
		{
		case GEnum149.Taiko:
			result = new GClass1134(this);
			break;
		case GEnum149.CatchTheBeat:
			result = new GClass1137(this);
			break;
		case GEnum149.OsuMania:
			result = new GClass1136(this);
			break;
		default:
			result = new GClass1135(this);
			break;
		}
		return result;
	}

	// Token: 0x06005047 RID: 20551 RVA: 0x00037E63 File Offset: 0x00036063
	public double method_17(GEnum149 genum149_2, GEnum148 genum148_2)
	{
		genum148_2 = GClass1132.smethod_2(genum148_2, genum149_2, this);
		if (!this.dictionary_0[(int)genum149_2].ContainsKey((int)genum148_2))
		{
			return 0.0;
		}
		return (double)this.dictionary_0[(int)genum149_2][(int)genum148_2];
	}

	// Token: 0x06005048 RID: 20552 RVA: 0x00200668 File Offset: 0x001FE868
	internal void method_18(GEnum149 genum149_2, GEnum148 genum148_2, double double_6)
	{
		genum148_2 = GClass1132.smethod_2(genum148_2, genum149_2, this);
		Dictionary<int, float> obj = this.dictionary_0[(int)genum149_2];
		lock (obj)
		{
			this.dictionary_0[(int)genum149_2][(int)genum148_2] = (float)double_6;
		}
	}

	// Token: 0x06005049 RID: 20553 RVA: 0x002006C0 File Offset: 0x001FE8C0
	internal void method_19(GEnum149 genum149_2, Dictionary<int, float> dictionary_1)
	{
		Dictionary<int, float> dictionary = this.dictionary_0[(int)genum149_2];
		Dictionary<int, float> obj = dictionary;
		lock (obj)
		{
			foreach (KeyValuePair<int, float> keyValuePair in dictionary_1)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value;
			}
		}
	}

	// Token: 0x0600504A RID: 20554 RVA: 0x00200748 File Offset: 0x001FE948
	internal void method_20(GEnum149 genum149_2)
	{
		Dictionary<int, float> dictionary = this.dictionary_0[(int)genum149_2];
		Dictionary<int, float> obj = dictionary;
		lock (obj)
		{
			foreach (int key in new List<int>(dictionary.Keys))
			{
				dictionary[key] = 0f - Math.Abs(dictionary[key]);
			}
		}
	}

	// Token: 0x0600504B RID: 20555 RVA: 0x00037E98 File Offset: 0x00036098
	internal void method_21()
	{
		this.method_22(this.method_37());
	}

	// Token: 0x0600504C RID: 20556 RVA: 0x00037EA6 File Offset: 0x000360A6
	internal void method_22(GEnum149 genum149_2)
	{
		this.method_19(genum149_2, this.method_26(genum149_2));
	}

	// Token: 0x0600504D RID: 20557 RVA: 0x002007E4 File Offset: 0x001FE9E4
	internal void method_23(GClass1095 gclass1095_0)
	{
		GClass1132 gclass = this.method_16(this.method_2());
		this.method_18(this.method_2(), gclass1095_0.gclass615_0, gclass.method_8(gclass1095_0.gclass615_0, null, gclass1095_0));
	}

	// Token: 0x0600504E RID: 20558 RVA: 0x00037EB6 File Offset: 0x000360B6
	public void method_24(GClass364 gclass364_0, GEnum59 genum59_0, GDelegate130 gdelegate130_0)
	{
		this.method_25(gclass364_0, genum59_0, this.method_37(), gdelegate130_0);
	}

	// Token: 0x0600504F RID: 20559 RVA: 0x00200828 File Offset: 0x001FEA28
	public void method_25(GClass364 gclass364_0, GEnum59 genum59_0, GEnum149 genum149_2, GDelegate130 gdelegate130_0)
	{
		GClass1051.GClass1500 difficultyCalculationJob = new GClass1051.GClass1500();
		difficultyCalculationJob.gclass1051_0 = this;
		difficultyCalculationJob.gdelegate130_0 = gdelegate130_0;
		difficultyCalculationJob.gclass364_0 = gclass364_0;
		difficultyCalculationJob.genum149_0 = genum149_2;
		if (!this.method_34(difficultyCalculationJob.genum149_0))
		{
			difficultyCalculationJob.gdelegate130_0();
			return;
		}
		List<int> obj = GClass1051.list_0;
		lock (obj)
		{
			if (GClass1051.list_0.Contains(this.int_2))
			{
				difficultyCalculationJob.gdelegate130_0();
				return;
			}
		}
		difficultyCalculationJob.ginterface29_0 = null;
		difficultyCalculationJob.ginterface29_0 = difficultyCalculationJob.gclass364_0.Method36622(delegate()
		{
			GClass1051.GClass1501 gclass = new GClass1051.GClass1501();
			gclass.gclass1500_0 = difficultyCalculationJob;
			while (GClass1187.genum113_1 == GEnum113.Play)
			{
				Thread.Sleep(1000);
			}
			GClass1552 gclass2 = GClass1187.gclass621_0.method_1(new GDelegate130(difficultyCalculationJob.method_0), (int)GClass1051.timeSpan_0.TotalMilliseconds, false);
			GClass1051 obj2 = difficultyCalculationJob.gclass1051_0;
			lock (obj2)
			{
				difficultyCalculationJob.gclass1051_0.bool_20 = true;
			}
			GClass1479.smethod_4(string.Format("({0}) difficulty calculation started.", difficultyCalculationJob.gclass1051_0.int_2), GEnum206.Runtime, (GEnum245)1);
			gclass.dictionary_0 = difficultyCalculationJob.gclass1051_0.method_26(difficultyCalculationJob.genum149_0);
			GClass1479.smethod_4(string.Format("({0}) difficulty calculation completed.", difficultyCalculationJob.gclass1051_0.int_2), GEnum206.Runtime, (GEnum245)1);
			obj2 = difficultyCalculationJob.gclass1051_0;
			lock (obj2)
			{
				difficultyCalculationJob.gclass1051_0.bool_20 = false;
			}
			gclass2.Cancel();
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}, genum59_0);
	}

	// Token: 0x06005050 RID: 20560 RVA: 0x00200920 File Offset: 0x001FEB20
	public Dictionary<int, float> method_26(GEnum149 genum149_2)
	{
		GClass1132 gclass = this.method_16(genum149_2);
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (GEnum148 key in gclass.method_0())
		{
			dictionary[(int)key] = (float)gclass.method_8(key, null, null);
		}
		gclass.ReleaseHitObjectManager();
		return dictionary;
	}

	// Token: 0x06005051 RID: 20561 RVA: 0x00200970 File Offset: 0x001FEB70
	internal double method_27()
	{
		if (this.double_3 > 0.0)
		{
			return this.double_3;
		}
		float num = (this.int_10 != 0) ? ((float)this.int_10) : 10000f;
		if (this.method_2() == GEnum149.OsuMania)
		{
			this.double_3 = ((double)(this.float_2 + this.float_1) / 1.5 + (double)Math.Max((float)this.int_12 / num * 9f, 0f)) / 38.0 * 5.0 / 1.5;
		}
		else
		{
			this.double_3 = ((double)(this.float_2 + GClass1614.smethod_18(this.float_0, 4f, 7f)) / 1.5 + (double)Math.Max((float)this.int_12 / num * 9f, 0f)) / 38.0 * 5.0 / 1.15;
		}
		this.double_3 = Math.Min(this.double_3, 12.0);
		return this.double_3;
	}

	// Token: 0x06005052 RID: 20562 RVA: 0x00200A9C File Offset: 0x001FEC9C
	internal double method_28()
	{
		if (this.double_4 > 0.0)
		{
			return this.double_4;
		}
		if (this.list_2 != null && this.list_2.Count != 0)
		{
			double num = (this.int_10 == 0) ? ((this.list_2[this.list_2.Count - 1].double_1 + 1.0) / 1000.0) : ((double)this.int_10);
			float num2 = (float)this.ushort_0 + (float)this.ushort_1 * 1.2f;
			if (num2 == 0f)
			{
				this.double_4 = 0.0;
			}
			else
			{
				this.double_4 = Math.Min((double)(this.float_2 / 14f + this.float_3 / 12f) + (double)num2 / num / 2.3 * Math.Pow(1.04, (double)(this.float_1 - 3f)), 5.0);
			}
			return this.double_4;
		}
		return 0.0;
	}

	// Token: 0x06005053 RID: 20563 RVA: 0x00200BB8 File Offset: 0x001FEDB8
	internal void method_29()
	{
		this.double_4 = 0.0;
		this.double_3 = 0.0;
		this.double_2 = 0.0;
		Dictionary<int, float>[] array = this.dictionary_0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Clear();
		}
	}

	// Token: 0x06005054 RID: 20564 RVA: 0x00200C10 File Offset: 0x001FEE10
	internal double method_30()
	{
		double? num = this.method_31();
		if (num != null)
		{
			return num.Value;
		}
		bool flag;
		double? num2 = Class157.Get(this, out flag);
		if (num2 != null)
		{
			this.double_5 = num2.Value;
			return num2.Value;
		}
		if (flag && this.double_5 > 0.0)
		{
			return this.double_5;
		}
		this.double_5 = Math.Abs(this.method_17(this.method_37(), GClass1119.smethod_1(this.method_37(), GClass942.genum148_0)));
		return this.double_5;
	}

	// Token: 0x06005055 RID: 20565 RVA: 0x00200CA4 File Offset: 0x001FEEA4
	private double? method_31()
	{
		GEnum148 genum = GClass942.genum148_0;
		if (GClass1187.genum113_1 == GEnum113.SelectPlay && Class95.smethod_0(genum) && Class95.Current != GEnum152.NoNerfs && this.method_37() == GEnum149.Osu)
		{
			if (this == GClass1507.smethod_4())
			{
				GClass1127 gclass = Class82.smethod_4(this, GEnum149.Osu, GClass1119.smethod_1(GEnum149.Osu, genum), GClass1117.smethod_2(GEnum149.Osu), GClass1124.smethod_15(genum), null);
				if (gclass != null)
				{
					return new double?(Class82.StarRating(gclass));
				}
				return null;
			}
		}
		return null;
	}

	// Token: 0x06005056 RID: 20566 RVA: 0x00200D20 File Offset: 0x001FEF20
	internal double method_32(bool bool_29)
	{
		double? num = Class157.smethod_0(this);
		if (num != null)
		{
			return num.Value;
		}
		return Math.Abs(this.method_17(this.method_37(), GClass1119.smethod_1(this.method_37(), GClass942.genum148_0)));
	}

	// Token: 0x06005057 RID: 20567 RVA: 0x00037EC7 File Offset: 0x000360C7
	internal double method_33()
	{
		if (this.method_2() == GEnum149.OsuMania)
		{
			return this.method_28();
		}
		return this.method_15();
	}

	// Token: 0x06005058 RID: 20568 RVA: 0x00037EDF File Offset: 0x000360DF
	internal bool method_34(GEnum149 genum149_2)
	{
		if (!this.dictionary_0[(int)genum149_2].ContainsKey(0))
		{
			return !this.bool_20;
		}
		return this.dictionary_0[(int)genum149_2][0] < 0f && !this.bool_20;
	}

	// Token: 0x06005059 RID: 20569 RVA: 0x00037F1B File Offset: 0x0003611B
	internal bool method_35()
	{
		return this.method_34(this.method_37());
	}

	// Token: 0x0600505A RID: 20570 RVA: 0x00200D68 File Offset: 0x001FEF68
	internal double method_36()
	{
		double num = this.method_30();
		if (num >= 0.0)
		{
			return num;
		}
		return this.method_33();
	}

	// Token: 0x0600505B RID: 20571 RVA: 0x00037F29 File Offset: 0x00036129
	internal GEnum149 method_37()
	{
		if (this.method_2() != GEnum149.Osu)
		{
			return this.method_2();
		}
		return GClass567.smethod_0();
	}

	// Token: 0x0600505C RID: 20572 RVA: 0x00200D90 File Offset: 0x001FEF90
	internal string method_38()
	{
		double value = GClass1095.smethod_8((double)GClass1117.smethod_3(GEnum170.CircleSize, this.float_1), 1.3);
		double value2 = GClass1095.smethod_8((double)GClass1117.smethod_3(GEnum170.DrainRate, this.float_2), 1.4);
		double num = GClass1095.smethod_8((double)GClass1117.smethod_3(GEnum170.ApproachRate, this.float_0), 1.4);
		double num2 = GClass1095.smethod_8((double)GClass1117.smethod_3(GEnum170.OverallDifficulty, this.float_3), 1.4);
		GEnum149 genum = this.method_37();
		double num3 = GClass1124.smethod_18(GClass942.genum148_0);
		if (num3 != 1.0)
		{
			if (genum == GEnum149.Osu || genum == GEnum149.CatchTheBeat)
			{
				num = GClass1051.smethod_0(num, num3);
			}
			if (genum == GEnum149.Osu)
			{
				num2 = (80.0 - (80.0 - 6.0 * num2) / num3) / 6.0;
			}
			else if (genum == GEnum149.Taiko)
			{
				num2 = (50.0 - (50.0 - 3.0 * num2) / num3) / 3.0;
			}
		}
		string text = string.Empty;
		double num4 = this.method_30();
		switch (genum)
		{
		case GEnum149.Osu:
		case GEnum149.CatchTheBeat:
			text += "CS:{0:0.##} AR:{1} ";
			break;
		case GEnum149.OsuMania:
			text += "Keys:{0:0} ";
			break;
		}
		text += "OD:{2:0.##} HP:{3:0.##} ";
		if (num4 >= 0.0)
		{
			text += "Star Rating: {4:0.##}★";
		}
		string text2 = GClass1117.smethod_0(GClass1117.smethod_3(GEnum170.ApproachRate, this.float_0)) ? "-inf" : Math.Round(num, 2).ToString("0.##", CultureInfo.CurrentCulture);
		string text3 = string.Format(text, new object[]
		{
			(genum == GEnum149.OsuMania) ? ((double)GClass1005.smethod_2(this)) : Math.Round(value, 2),
			text2,
			Math.Round(num2, 2),
			Math.Round(value2, 2),
			GClass1614.smethod_20(num4, 2U)
		});
		if (this.int_14 != 0 || this.int_13 != 0)
		{
			text3 = text3 + "\n" + string.Format(GClass1311.smethod_0(GEnum116.SongSelection_CustomOffset), new object[]
			{
				(this.int_14 > 0) ? "+" : string.Empty,
				this.int_14,
				(this.int_13 > 0) ? "+" : string.Empty,
				this.int_13
			});
		}
		return text3;
	}

	// Token: 0x0600505D RID: 20573 RVA: 0x0020102C File Offset: 0x001FF22C
	private static double smethod_0(double double_6, double double_7)
	{
		double num = ((double_6 > 5.0) ? (1200.0 - 750.0 * (double_6 - 5.0) / 5.0) : (1200.0 + 600.0 * (5.0 - double_6) / 5.0)) / double_7;
		if (num <= 1200.0)
		{
			return 5.0 + (1200.0 - num) / 150.0;
		}
		return 5.0 - (num - 1200.0) / 120.0;
	}

	// Token: 0x0600505E RID: 20574 RVA: 0x002010E8 File Offset: 0x001FF2E8
	internal string method_39()
	{
		string result = string.Empty;
		switch (this.method_37())
		{
		case GEnum149.Taiko:
		{
			GClass1096 gclass = new GClass1096(false);
			gclass.gclass1118_0 = GClass1117.smethod_2(this.method_37());
			gclass.gclass1123_0 = GClass1124.smethod_15(GClass942.genum148_0);
			gclass.method_4(this, GClass942.genum148_0);
			gclass.RecalculateDifficulty(false, false, true);
			result = string.Format(GClass1311.smethod_0(GEnum116.SongSelection_DifficultyInfo_Tooltip_Taiko), GClass1095.smethod_6((double)gclass.int_3 - 0.5), GClass1095.smethod_6((double)gclass.int_2 - 0.5));
			gclass.Dispose();
			break;
		}
		case GEnum149.CatchTheBeat:
		{
			GClass1100 gclass2 = new GClass1100(false);
			gclass2.gclass1118_0 = GClass1117.smethod_2(this.method_37());
			gclass2.gclass1123_0 = GClass1124.smethod_15(GClass942.genum148_0);
			gclass2.method_4(this, GClass942.genum148_0);
			gclass2.RecalculateDifficulty(false, false, true);
			result = string.Format(GClass1311.smethod_0(GEnum116.SongSelection_DifficultyInfo_Tooltip_CatchTheBeat), GClass1095.smethod_6((double)gclass2.int_0), gclass2.float_0);
			gclass2.Dispose();
			break;
		}
		case GEnum149.OsuMania:
		{
			GClass1099 gclass3 = new GClass1099(false);
			gclass3.gclass1118_0 = GClass1117.smethod_2(this.method_37());
			gclass3.gclass1123_0 = GClass1124.smethod_15(GClass942.genum148_0);
			gclass3.method_4(this, GClass942.genum148_0);
			gclass3.RecalculateDifficulty(false, false, false);
			result = string.Format(GClass1311.smethod_0(GEnum116.SongSelection_DifficultyInfo_Tooltip_Mania), new object[]
			{
				GClass1095.smethod_6((double)gclass3.int_21 + 0.5),
				GClass1095.smethod_6((double)gclass3.int_3 + 0.5),
				GClass1095.smethod_6((double)gclass3.int_22 + 0.5),
				GClass1095.smethod_6((double)gclass3.int_2 + 0.5),
				GClass1095.smethod_6((double)gclass3.int_1 + 0.5)
			});
			gclass3.Dispose();
			break;
		}
		default:
		{
			GClass1097 gclass4 = new GClass1097(false);
			gclass4.gclass1118_0 = GClass1117.smethod_2(this.method_37());
			gclass4.gclass1123_0 = GClass1124.smethod_15(GClass942.genum148_0);
			gclass4.method_4(this, GClass942.genum148_0);
			gclass4.RecalculateDifficulty(false, false, true);
			result = string.Format(GClass1311.smethod_0(GEnum116.SongSelection_DifficultyInfo_Tooltip_Osu), new object[]
			{
				GClass1095.smethod_6((double)gclass4.int_0),
				GClass1095.smethod_6((double)gclass4.int_3 - 0.5),
				GClass1095.smethod_6((double)gclass4.int_2 - 0.5),
				GClass1095.smethod_6((double)gclass4.int_1 - 0.5),
				gclass4.double_1,
				gclass4.float_0
			});
			gclass4.Dispose();
			break;
		}
		}
		return result;
	}

	// Token: 0x0600505F RID: 20575 RVA: 0x00037F3F File Offset: 0x0003613F
	internal bool method_40()
	{
		return this.bool_1;
	}

	// Token: 0x06005060 RID: 20576 RVA: 0x00037F47 File Offset: 0x00036147
	internal void method_41(bool bool_29)
	{
		this.bool_1 = bool_29;
	}

	// Token: 0x06005061 RID: 20577 RVA: 0x00037F50 File Offset: 0x00036150
	internal string method_42()
	{
		return Path.Combine(GClass1507.string_0, this.string_11);
	}

	// Token: 0x06005062 RID: 20578 RVA: 0x00201404 File Offset: 0x001FF604
	internal void method_43(string string_23)
	{
		string_23 = GClass605.smethod_16(string_23);
		if (string_23.LastIndexOf(Path.DirectorySeparatorChar) >= 0)
		{
			int num = string_23.IndexOf(GClass1507.string_0);
			if (num >= 0)
			{
				string_23 = string_23.Substring(num + GClass1507.string_0.Length);
			}
		}
		this.string_11 = string_23.Trim(new char[]
		{
			Path.DirectorySeparatorChar
		});
	}

	// Token: 0x06005063 RID: 20579 RVA: 0x00201468 File Offset: 0x001FF668
	internal Stream method_44()
	{
		if (!this.method_40())
		{
			return null;
		}
		if (this.method_53() == null || this.method_56(this.string_6))
		{
			return this.method_46(this.string_6);
		}
		Stream stream = this.method_53().method_21(this.string_6);
		if (stream == null)
		{
			this.method_41(false);
			return null;
		}
		return stream;
	}

	// Token: 0x06005064 RID: 20580 RVA: 0x00037F62 File Offset: 0x00036162
	internal Stream method_45()
	{
		return this.method_46(this.string_16);
	}

	// Token: 0x06005065 RID: 20581 RVA: 0x002014C4 File Offset: 0x001FF6C4
	internal Stream method_46(string string_23)
	{
		Stream result;
		try
		{
			if (this.method_53() == null)
			{
				string_23 = Path.Combine(this.method_42(), string_23);
				if (!File.Exists(string_23))
				{
					result = null;
				}
				else
				{
					result = File.OpenRead(string_23);
				}
			}
			else if (this.method_56(string_23))
			{
				result = File.OpenRead(Path.Combine(this.method_51(), string_23));
			}
			else
			{
				result = this.method_53().method_21(string_23);
			}
		}
		catch (Exception arg)
		{
			GClass1479.smethod_4(string.Format("{0} could not be loaded.\n{1}", string_23, arg), GEnum206.Runtime, (GEnum245)1);
			result = null;
		}
		return result;
	}

	// Token: 0x06005066 RID: 20582 RVA: 0x00201554 File Offset: 0x001FF754
	internal byte[] method_47(string string_23)
	{
		byte[] array = null;
		if (this.method_53() != null && !this.method_53().method_30(1, false))
		{
			return null;
		}
		try
		{
			using (Stream stream = this.method_46(string_23))
			{
				if (stream != null)
				{
					array = new byte[stream.Length];
					stream.Read(array, 0, array.Length);
					stream.Close();
				}
			}
		}
		finally
		{
			if (this.method_53() != null)
			{
				this.method_53().method_31();
			}
		}
		return array;
	}

	// Token: 0x06005067 RID: 20583 RVA: 0x002015E4 File Offset: 0x001FF7E4
	internal bool method_48(string string_23, string string_24)
	{
		if (string_23 == string_24)
		{
			return true;
		}
		if (this.bool_10)
		{
			return false;
		}
		bool result;
		try
		{
			result = GClass605.smethod_15(Path.Combine(this.method_42(), string_23), Path.Combine(this.method_42(), string_24), true);
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06005068 RID: 20584 RVA: 0x00037F70 File Offset: 0x00036170
	internal void method_49(string string_23)
	{
		if (this.bool_10)
		{
			this.method_53().method_28(string_23);
			this.method_53().Save();
			return;
		}
		GClass1515.smethod_1(Path.Combine(this.method_42(), string_23));
	}

	// Token: 0x06005069 RID: 20585 RVA: 0x00037FA5 File Offset: 0x000361A5
	internal bool method_50(string string_23)
	{
		if (string.IsNullOrEmpty(string_23))
		{
			return false;
		}
		if (this.method_53() == null)
		{
			return File.Exists(Path.Combine(this.method_42(), string_23));
		}
		return this.method_53().method_19(string_23) || this.method_56(string_23);
	}

	// Token: 0x0600506A RID: 20586 RVA: 0x00037FE2 File Offset: 0x000361E2
	internal string method_51()
	{
		if (this.string_22 == null)
		{
			return null;
		}
		if (!Directory.Exists(this.string_22))
		{
			this.string_22 = null;
			return null;
		}
		return this.string_22;
	}

	// Token: 0x0600506B RID: 20587 RVA: 0x0003800A File Offset: 0x0003620A
	internal void method_52(string string_23)
	{
		this.string_22 = string_23;
	}

	// Token: 0x0600506C RID: 20588 RVA: 0x00201640 File Offset: 0x001FF840
	internal GClass1322 method_53()
	{
		if (!this.bool_10)
		{
			return null;
		}
		if (!this.bool_21 && this.gclass1322_0 != null)
		{
			return this.gclass1322_0;
		}
		GClass1322 gclass = GClass1325.smethod_0(this.method_42());
		if (this.gclass1322_0 == null && !this.bool_21)
		{
			if (gclass == null)
			{
				string text = this.method_42().Replace(".osz2", string.Empty) + ".osz2";
				if (!File.Exists(text))
				{
					return null;
				}
				gclass = GClass1325.smethod_0(text);
				if (gclass == null)
				{
					this.bool_21 = false;
					return null;
				}
				this.method_43(text);
				this.bool_10 = true;
			}
			this.bool_21 = true;
			this.gclass1322_0 = gclass;
			return this.gclass1322_0;
		}
		this.gclass1322_0 = gclass;
		return gclass;
	}

	// Token: 0x0600506D RID: 20589 RVA: 0x00038013 File Offset: 0x00036213
	internal void method_54(GClass1322 gclass1322_1)
	{
		if (gclass1322_1 != null)
		{
			this.gclass1322_0 = gclass1322_1;
			this.bool_10 = true;
		}
	}

	// Token: 0x0600506E RID: 20590 RVA: 0x002016F8 File Offset: 0x001FF8F8
	internal void method_55()
	{
		try
		{
			string text = Path.Combine(this.method_42(), this.string_16);
			File.Delete(text);
			File.Move(text + "_", text);
			string text2 = this.string_8;
			List<string> list = GClass1496.smethod_3(text2);
			this.method_63();
			if (list != null && list.Count > 0)
			{
				foreach (string string_ in list)
				{
					GClass1496.smethod_10(string_, text2);
					GClass1496.smethod_8(string_, this.string_8);
				}
			}
			this.method_29();
			if (GClass1187.gclass563_0 is GClass565)
			{
				((GClass565)GClass1187.gclass563_0).method_31(this, (GEnum59)2);
			}
		}
		catch
		{
		}
	}

	// Token: 0x0600506F RID: 20591 RVA: 0x00038026 File Offset: 0x00036226
	internal bool method_56(string string_23)
	{
		return this.method_1() && this.method_51() != null && File.Exists(Path.Combine(this.method_51(), string_23));
	}

	// Token: 0x06005070 RID: 20592 RVA: 0x002017D4 File Offset: 0x001FF9D4
	internal GClass1322 method_57(string string_23, bool bool_29)
	{
		GClass1051.GClass1502 packageImportState = new GClass1051.GClass1502();
		packageImportState.gclass1051_0 = this;
		packageImportState.bool_0 = bool_29;
		packageImportState.string_0 = string_23;
		if (this.int_3 <= 0)
		{
			throw new InvalidOperationException("Cannot convert a map to osz2 which does not have a Beatmapset ID.");
		}
		if (this.bool_10)
		{
			return null;
		}
		try
		{
			GClass1507.fileSystemWatcher_0.EnableRaisingEvents = false;
			if (!GClass605.smethod_19(packageImportState.string_0))
			{
				GClass1479.smethod_4("Submission Error: Could not delete existing osz2 file.", GEnum206.Runtime, (GEnum245)1);
				return null;
			}
			packageImportState.gclass1322_0 = GClass1325.smethod_1(packageImportState.string_0, true, false);
			if (packageImportState.gclass1322_0 == null)
			{
				return null;
			}
			if (!packageImportState.gclass1322_0.method_30(50, false))
			{
				return null;
			}
			try
			{
				packageImportState.gclass1322_0.method_24(this.method_42(), true);
				packageImportState.gclass1322_0.method_23(GEnum188.BeatmapSetID, Convert.ToString(this.int_3));
				packageImportState.gclass1322_0.method_23(GEnum188.Artist, this.string_0);
				packageImportState.gclass1322_0.method_23(GEnum188.Creator, this.string_12);
				packageImportState.gclass1322_0.method_23(GEnum188.Source, this.string_20);
				packageImportState.gclass1322_0.method_23(GEnum188.Title, this.string_3);
				packageImportState.gclass1322_0.method_23(GEnum188.TitleUnicode, this.string_4);
				packageImportState.gclass1322_0.method_23(GEnum188.ArtistUnicode, this.string_1);
				packageImportState.gclass1322_0.method_23(GEnum188.Tags, this.string_2);
			}
			catch
			{
				packageImportState.gclass1322_0.Close();
				return null;
			}
			string path = this.method_42();
			GClass1507.list_0.FindAll(new Predicate<GClass1051>(packageImportState.method_0)).ForEach(delegate(GClass1051 gclass1051_0)
			{
				if (packageImportState.bool_0)
				{
					gclass1051_0.method_43(packageImportState.string_0);
					gclass1051_0.string_16 = Path.GetFileName(gclass1051_0.string_16);
					gclass1051_0.string_6 = Path.GetFileName(gclass1051_0.string_6);
					gclass1051_0.gclass1322_0 = packageImportState.gclass1322_0;
					gclass1051_0.bool_10 = true;
				}
				packageImportState.gclass1322_0.method_18(gclass1051_0.string_16, gclass1051_0.int_2);
			});
			packageImportState.gclass1322_0.Save(false);
			if (!this.method_42().EndsWith(GClass1507.string_0) & packageImportState.bool_0)
			{
				GClass1519.smethod_102();
				Directory.Delete(path, true);
			}
		}
		finally
		{
			GClass1507.fileSystemWatcher_0.EnableRaisingEvents = true;
		}
		return packageImportState.gclass1322_0;
	}

	// Token: 0x06005071 RID: 20593 RVA: 0x00201A68 File Offset: 0x001FFC68
	internal string method_58()
	{
		if (!this.bool_10)
		{
			return null;
		}
		string text = this.method_51();
		if (text == null)
		{
			text = Path.Combine(GClass527.smethod_3(), "Data", "e", string.Format("{0} - {1}", this.int_3, this.string_3));
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		this.method_52(text);
		return this.method_51();
	}

	// Token: 0x06005072 RID: 20594 RVA: 0x00201AD8 File Offset: 0x001FFCD8
	internal string method_59(string string_23, bool bool_29)
	{
		byte[] array = this.method_47(string_23);
		if (array == null)
		{
			return null;
		}
		this.method_58();
		string text = Path.Combine(this.method_51(), string_23);
		if (File.Exists(text) && !bool_29)
		{
			return text;
		}
		string result;
		try
		{
			File.WriteAllBytes(text, array);
			result = text;
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06005073 RID: 20595 RVA: 0x00201B38 File Offset: 0x001FFD38
	internal bool method_60(GClass1051.GEnum214 genum214_0, bool bool_29)
	{
		bool result = true;
		this.method_58();
		if (!this.method_53().method_30(100, false))
		{
			return false;
		}
		try
		{
			foreach (GStruct136 gstruct in this.method_53().method_29())
			{
				string text = gstruct.method_0();
				if (!GClass1322.smethod_7(text) && !GClass1322.smethod_5(text))
				{
					string text2 = Path.Combine(this.method_51(), text);
					string directoryName = Path.GetDirectoryName(text2);
					if (!Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					if (File.Exists(text2))
					{
						DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(text2);
						FileInfo fileInfo = new FileInfo(text2);
						long num = 0L;
						long num2 = 0L;
						try
						{
							num = lastWriteTimeUtc.ToFileTime();
							num2 = gstruct.method_10().ToFileTime();
						}
						catch
						{
						}
						if (Math.Abs(num2 - num) < 200000000L && fileInfo.Length == (long)(gstruct.method_2() - 4))
						{
							continue;
						}
						switch (genum214_0)
						{
						case (GClass1051.GEnum214)0:
						{
							FileColissionDialog fileColissionDialog = new FileColissionDialog(text2, (int)fileInfo.Length, fileInfo.LastWriteTime, Path.Combine(this.method_42(), text), gstruct.method_2(), gstruct.method_10().ToLocalTime());
							try
							{
								if (fileColissionDialog.ShowDialog(GClass1187.smethod_0()) != DialogResult.Ignore)
								{
									switch (fileColissionDialog.method_0())
									{
									case (FileColissionDialog.GEnum177)2:
										genum214_0 = (GClass1051.GEnum214)1;
										break;
									case (FileColissionDialog.GEnum177)3:
										continue;
									case (FileColissionDialog.GEnum177)4:
										genum214_0 = (GClass1051.GEnum214)3;
										continue;
									}
									goto IL_1B5;
								}
								continue;
							}
							finally
							{
								((IDisposable)fileColissionDialog).Dispose();
							}
							break;
						}
						case (GClass1051.GEnum214)1:
							goto IL_1B5;
						case (GClass1051.GEnum214)2:
							break;
						case (GClass1051.GEnum214)3:
							continue;
						default:
							goto IL_1B5;
						}
						if (gstruct.method_10() < lastWriteTimeUtc)
						{
							continue;
						}
					}
					else if (bool_29)
					{
						continue;
					}
					IL_1B5:
					using (Stream stream = this.method_53().method_21(text))
					{
						if (stream.Length == 0L)
						{
							File.WriteAllBytes(text2, new byte[0]);
						}
						else
						{
							using (FileStream fileStream = File.Create(text2, (int)stream.Length, FileOptions.WriteThrough))
							{
								byte[] array = new byte[stream.Length];
								stream.Read(array, 0, array.Length);
								fileStream.Write(array, 0, array.Length);
								fileStream.Flush();
							}
						}
					}
					try
					{
						File.SetCreationTimeUtc(text2, gstruct.method_8());
						File.SetLastWriteTimeUtc(text2, gstruct.method_10());
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
			result = false;
		}
		finally
		{
			this.method_53().method_31();
		}
		return result;
	}

	// Token: 0x06005074 RID: 20596 RVA: 0x0003804B File Offset: 0x0003624B
	internal void method_61()
	{
		GClass1325.smethod_2(this.gclass1322_0);
		this.gclass1322_0 = null;
	}

	// Token: 0x06005075 RID: 20597 RVA: 0x00201E9C File Offset: 0x0020009C
	internal GClass1051 method_62()
	{
		if (!string.IsNullOrEmpty(this.string_16) && !string.IsNullOrEmpty(this.method_42()))
		{
			GClass1051 result;
			try
			{
				result = new GClass1051(Path.Combine(this.method_42(), this.string_16));
			}
			catch (Exception arg)
			{
				GClass1479.smethod_4(string.Format("({0}) difficulty calculation failed during construction ({1}).", this.int_2, arg), GEnum206.Runtime, (GEnum245)1);
				result = null;
			}
			return result;
		}
		return null;
	}

	// Token: 0x06005076 RID: 20598 RVA: 0x00201F14 File Offset: 0x00200114
	internal bool method_63()
	{
		List<GClass1539> list = new List<GClass1539>();
		bool flag;
		if (flag = (GClass1519.smethod_10() == this))
		{
			GClass1519.smethod_68();
			GClass1519.smethod_61(GEnum224.Default);
		}
		this.int_15 = -1;
		this.int_1 = 0;
		this.int_12 = 0;
		this.int_10 = 0;
		this.ushort_1 = 0;
		this.ushort_0 = 0;
		this.ushort_2 = 0;
		this.int_6 = 14;
		this.int_18 = 0;
		this.float_5 = 0.7f;
		this.genum216_0 = (GEnum216)1;
		this.genum219_0 = GEnum219.NoChange;
		this.bool_6 = false;
		this.string_7 = null;
		this.method_3(GEnum149.Osu);
		this.genum225_0 = GEnum225.Normal;
		this.bool_9 = false;
		bool flag2 = false;
		if (this.bool_10)
		{
			if (this.method_53() == null)
			{
				return false;
			}
			if (this.int_3 <= 0)
			{
				this.int_3 = Convert.ToInt32(this.method_53().method_20(GEnum188.BeatmapSetID));
			}
			this.string_3 = this.method_53().method_20(GEnum188.Title);
			this.method_52(Path.Combine(GClass527.smethod_3(), "Data", "e", string.Format("{0} - {1}", this.int_3, this.string_3)));
		}
		using (Stream stream = this.method_45())
		{
			if (stream != null)
			{
				this.bool_4 = true;
				StreamReader streamReader = new StreamReader(stream);
				try
				{
					this.method_68();
					this.dateTime_1 = ((this.string_11 != null) ? File.GetLastWriteTimeUtc(this.bool_10 ? this.method_42() : this.method_66()) : DateTime.MinValue);
					GEnum217 genum = GEnum217.Unknown;
					int num = -1;
					int num2 = -1;
					int num3 = -1;
					string text = string.Empty;
					string text2 = string.Empty;
					int num4 = 0;
					char[] separator = new char[]
					{
						','
					};
					int num5 = 0;
					try
					{
						if (!streamReader.EndOfStream)
						{
							string text3 = streamReader.ReadLine();
							if (text3.IndexOf("osu file format") == 0)
							{
								this.int_6 = int.Parse(text3.Remove(0, text3.LastIndexOf('v') + 1));
								if (flag)
								{
									GClass1519.smethod_61((this.int_6 < 4) ? GEnum224.Custom1 : GEnum224.Default);
								}
								int num6;
								if (this.int_6 < 5)
								{
									if (GClass1187.genum113_1 == GEnum113.Edit)
									{
										num6 = 24;
										goto IL_206;
									}
								}
								num6 = 0;
								IL_206:
								this.int_18 = num6;
							}
						}
						while (!streamReader.EndOfStream)
						{
							string text4 = streamReader.ReadLine().Trim();
							num5++;
							if (text4.Length != 0)
							{
								string text5 = string.Empty;
								string text6 = string.Empty;
								if (genum != GEnum217.HitObjects)
								{
									int num7 = text4.IndexOf(':');
									if (num7 >= 0)
									{
										text5 = text4.Remove(num7).Trim();
										text6 = text4.Remove(0, num7 + 1).Trim();
									}
									else if (text4[0] == '[')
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
										catch
										{
											continue;
										}
									}
								}
								if (genum <= GEnum217.Metadata)
								{
									if (genum != GEnum217.General)
									{
										if (genum != GEnum217.Colours)
										{
											if (genum == GEnum217.Metadata)
											{
												uint num8 = GClass1546.smethod_0(text5);
												if (num8 <= 1992138944U)
												{
													if (num8 <= 1573770551U)
													{
														if (num8 != 617902505U)
														{
															if (num8 == 1573770551U)
															{
																if (text5 == "Version")
																{
																	this.string_21 = text6;
																}
															}
														}
														else if (text5 == "Title")
														{
															this.string_3 = text6;
														}
													}
													else if (num8 != 1642243064U)
													{
														if (num8 != 1711094138U)
														{
															if (num8 == 1992138944U)
															{
																if (text5 == "Tags")
																{
																	this.string_2 = text6;
																}
															}
														}
														else if (text5 == "BeatmapSetID" && this.int_3 == -1)
														{
															this.int_3 = Convert.ToInt32(text6);
														}
													}
													else if (text5 == "Source")
													{
														this.string_20 = text6;
													}
												}
												else if (num8 <= 2490816510U)
												{
													if (num8 != 2258803444U)
													{
														if (num8 == 2490816510U)
														{
															if (text5 == "Artist")
															{
																this.string_0 = text6;
															}
														}
													}
													else if (text5 == "TitleUnicode")
													{
														this.string_4 = text6;
													}
												}
												else if (num8 != 3198710089U)
												{
													if (num8 != 3382753380U)
													{
														if (num8 == 4291165879U)
														{
															if (text5 == "Creator")
															{
																this.string_12 = text6;
															}
														}
													}
													else if (text5 == "BeatmapID" && this.int_2 == 0)
													{
														this.int_2 = Convert.ToInt32(text6);
													}
												}
												else if (text5 == "ArtistUnicode")
												{
													this.string_1 = text6;
												}
											}
										}
										else
										{
											this.bool_6 = true;
										}
									}
									else
									{
										uint num8 = GClass1546.smethod_0(text5);
										if (num8 <= 2167992445U)
										{
											if (num8 <= 1192550549U)
											{
												if (num8 <= 749010473U)
												{
													if (num8 != 277247333U)
													{
														if (num8 == 749010473U)
														{
															if (text5 == "WidescreenStoryboard")
															{
																this.bool_12 = (text6[0] == '1');
															}
														}
													}
													else if (text5 == "AudioHash")
													{
														this.string_5 = text6;
													}
												}
												else if (num8 != 906899804U)
												{
													if (num8 != 1037595928U)
													{
														if (num8 == 1192550549U)
														{
															if (text5 == "SpecialStyle")
															{
																this.bool_16 = (text6[0] == '1');
															}
														}
													}
													else if (text5 == "AudioLeadIn")
													{
														this.int_1 = int.Parse(text6);
													}
												}
												else if (text5 == "AudioFilename" && text6.Length > 0)
												{
													this.string_6 = text6;
												}
											}
											else if (num8 <= 1397651250U)
											{
												if (num8 != 1392113653U)
												{
													if (num8 == 1397651250U)
													{
														if (text5 == "Mode")
														{
															this.method_3((GEnum149)int.Parse(text6));
														}
													}
												}
												else if (text5 == "SkinPreference")
												{
													this.string_18 = text6;
												}
											}
											else if (num8 != 1454601404U)
											{
												if (num8 != 1665405120U)
												{
													if (num8 == 2167992445U)
													{
														if (text5 == "SampleSet")
														{
															this.genum225_0 = (GEnum225)Enum.Parse(typeof(GEnum225), text6);
															if (flag)
															{
																GClass1519.genum225_0 = this.genum225_0;
															}
														}
													}
												}
												else if (text5 == "Countdown")
												{
													this.genum216_0 = (GEnum216)int.Parse(text6);
												}
											}
											else if (text5 == "EpilepsyWarning")
											{
												this.bool_22 = (text6[0] == '1');
											}
										}
										else if (num8 <= 3353878245U)
										{
											if (num8 <= 2369465937U)
											{
												if (num8 != 2299751581U)
												{
													if (num8 == 2369465937U)
													{
														if (text5 == "SampleVolume")
														{
															this.int_16 = int.Parse(text6);
														}
													}
												}
												else if (text5 == "CustomSamples" && flag)
												{
													GClass1519.smethod_61((text6[0] == '1') ? GEnum224.Custom1 : GEnum224.Default);
												}
											}
											else if (num8 != 2576849862U)
											{
												if (num8 != 2801293904U)
												{
													if (num8 == 3353878245U)
													{
														if (text5 == "AlwaysShowPlayfield")
														{
															this.bool_0 = (text6[0] == '1');
														}
													}
												}
												else if (text5 == "OverlayPosition")
												{
													this.genum219_0 = (GEnum219)Enum.Parse(typeof(GEnum219), text6, true);
												}
											}
											else if (text5 == "PreviewTime")
											{
												this.int_15 = int.Parse(text6);
											}
										}
										else if (num8 <= 3492706485U)
										{
											if (num8 != 3491551619U)
											{
												if (num8 == 3492706485U)
												{
													if (text5 == "TimelineZoom")
													{
														this.float_6 = float.Parse(text6);
													}
												}
											}
											else if (text5 == "CountdownOffset")
											{
												this.int_9 = Math.Max(Math.Min(int.Parse(text6), 3), 0);
											}
										}
										else if (num8 != 3513966430U)
										{
											if (num8 != 3626434118U)
											{
												if (num8 == 4088792625U)
												{
													if (text5 == "LetterboxInBreaks")
													{
														this.bool_11 = (text6[0] == '1');
													}
												}
											}
											else if (text5 == "StackLeniency")
											{
												this.float_5 = Math.Max(0f, Math.Min(1f, float.Parse(text6, GClass1187.numberFormatInfo_0)));
											}
										}
										else if (text5 == "SamplesMatchPlaybackRate")
										{
											this.bool_17 = (text6[0] == '1');
										}
									}
								}
								else if (genum <= GEnum217.Events)
								{
									if (genum != GEnum217.TimingPoints)
									{
										if (genum == GEnum217.Events)
										{
											char c = char.ToUpper(text4[0]);
											switch (c)
											{
											case '0':
											{
												string[] array = text4.Split(new char[]
												{
													','
												});
												this.string_7 = array[2].Trim(new char[]
												{
													'"'
												});
												break;
											}
											case '1':
												break;
											case '2':
											{
												string[] array2 = text4.Split(new char[]
												{
													','
												});
												num4 += int.Parse(array2[2]) - int.Parse(array2[1]);
												break;
											}
											case '3':
											{
												string[] array3 = text4.Split(new char[]
												{
													','
												});
												this.gstruct88_0 = new GStruct88(byte.Parse(array3[2]), byte.Parse(array3[3]), byte.Parse(array3[4]));
												break;
											}
											default:
												if (c == 'S')
												{
													if (this.string_7 == null && char.ToUpper(text4[1]) == 'P')
													{
														string[] array4 = text4.Split(new char[]
														{
															','
														});
														this.string_7 = array4[3].Trim(new char[]
														{
															'"'
														});
													}
												}
												break;
											}
										}
									}
									else
									{
										GClass1539 gclass = GClass1095.smethod_13(text4, this.int_18, this.int_16, this.genum225_0);
										if (gclass != null)
										{
											list.Add(gclass);
										}
									}
								}
								else if (genum != GEnum217.HitObjects)
								{
									if (genum == GEnum217.Difficulty)
									{
										if (!(text5 == "HPDrainRate"))
										{
											if (!(text5 == "CircleSize"))
											{
												if (!(text5 == "OverallDifficulty"))
												{
													if (!(text5 == "SliderMultiplier"))
													{
														if (!(text5 == "SliderTickRate"))
														{
															if (text5 == "ApproachRate")
															{
																if (this.int_6 >= 13)
																{
																	this.float_0 = Math.Min(10f, Math.Max(0f, float.Parse(text6, GClass1187.numberFormatInfo_0)));
																}
																else
																{
																	this.float_0 = (float)Math.Min(10, Math.Max(0, byte.Parse(text6)));
																}
																flag2 = true;
															}
														}
														else
														{
															this.double_1 = Math.Max(0.5, Math.Min(8.0, double.Parse(text6, GClass1187.numberFormatInfo_0)));
														}
													}
													else
													{
														this.double_0 = Math.Max(0.4, Math.Min(3.6, double.Parse(text6, GClass1187.numberFormatInfo_0)));
													}
												}
												else
												{
													if (this.int_6 >= 13)
													{
														this.float_3 = Math.Min(10f, Math.Max(0f, float.Parse(text6, GClass1187.numberFormatInfo_0)));
													}
													else
													{
														this.float_3 = (float)Math.Min(10, Math.Max(0, byte.Parse(text6)));
													}
													if (!flag2)
													{
														this.float_0 = this.float_3;
													}
												}
											}
											else if (this.int_6 >= 13)
											{
												if (this.method_2() == GEnum149.OsuMania)
												{
													this.float_1 = Math.Min(18f, Math.Max(1f, float.Parse(text6, GClass1187.numberFormatInfo_0)));
												}
												else
												{
													this.float_1 = Math.Min(10f, Math.Max(0f, float.Parse(text6, GClass1187.numberFormatInfo_0)));
												}
											}
											else
											{
												this.float_1 = (float)Math.Min(10, Math.Max(0, byte.Parse(text6)));
											}
										}
										else if (this.int_6 >= 13)
										{
											this.float_2 = Math.Min(10f, Math.Max(0f, float.Parse(text6, GClass1187.numberFormatInfo_0)));
										}
										else
										{
											this.float_2 = (float)Math.Min(10, Math.Max(0, byte.Parse(text6)));
										}
									}
								}
								else
								{
									string[] array5 = text4.Split(separator, 7);
									if (num == -1)
									{
										num = (int)GClass610.smethod_1(array5[2], 2147483647.0, false);
									}
									int num9 = Convert.ToInt32(array5[3]) & 139;
									if (num9 <= 2)
									{
										if (num9 != 1)
										{
											if (num9 == 2)
											{
												this.ushort_1 += 1;
												text = array5[2];
												text2 = text;
											}
										}
										else
										{
											this.ushort_0 += 1;
											text = array5[2];
											text2 = text;
										}
									}
									else if (num9 != 8)
									{
										if (num9 == 128)
										{
											this.ushort_1 += 1;
											text = array5[5].Split(new char[]
											{
												':'
											})[0];
											text2 = text;
										}
									}
									else
									{
										this.ushort_2 += 1;
										text = array5[2];
										text2 = array5[5];
									}
									this.int_12++;
								}
							}
						}
					}
					catch (Exception arg)
					{
						GClass1479.smethod_4(string.Format("An error occurred while processing {0} at line {1}\n{2}", this.string_16, num5, arg), GEnum206.Runtime, (GEnum245)1);
						GClass1233.smethod_1("Processing beatmap's headers failed.  This map is likely corrupt!", 3000, (GEnum197)0);
					}
					if (this.int_3 <= 0 && this.genum215_0 != (GEnum215)1 && this.string_11 != null)
					{
						string[] array6 = this.string_11.Split(new char[]
						{
							Path.DirectorySeparatorChar
						})[0].Split(new char[]
						{
							' '
						});
						if (array6.Length != 0 && !int.TryParse(array6[0], out this.int_3))
						{
							this.int_3 = -1;
						}
					}
					this.method_4();
					if (text.Length > 0)
					{
						num2 = (int)GClass610.smethod_1(text, 2147483647.0, false);
					}
					if (text2.Length > 0)
					{
						num3 = (int)GClass610.smethod_1(text2, 2147483647.0, false);
					}
					this.int_10 = (num2 - num - num4) / 1000;
					this.int_11 = (num3 - num - num4) / 1000;
					this.method_41(this.method_50(this.string_6));
					this.int_17 = num3;
					this.list_2 = list;
					this.method_7();
					this.bool_8 = true;
					return true;
				}
				finally
				{
					((IDisposable)streamReader).Dispose();
				}
			}
			this.bool_4 = false;
			this.genum216_0 = (GEnum216)0;
			this.int_3 = -1;
			this.int_2 = 0;
			this.list_2 = list;
			return false;
		}
		return true;
	}

	// Token: 0x06005077 RID: 20599 RVA: 0x00202F08 File Offset: 0x00201108
	internal string method_64()
	{
		return GClass605.smethod_1(((this.string_0.Length > 0) ? (this.string_0 + " - " + this.string_3) : Path.GetFileNameWithoutExtension(this.string_6)) + ((this.string_12.Length > 0) ? (" (" + this.string_12 + ")") : string.Empty) + ((this.string_21.Length > 0) ? (" [" + this.string_21 + "]") : string.Empty) + ".osu");
	}

	// Token: 0x06005078 RID: 20600 RVA: 0x00202FAC File Offset: 0x002011AC
	internal string method_65()
	{
		return GClass605.smethod_1(((this.string_0.Length > 0) ? (this.string_0 + " - " + this.string_3) : Path.GetFileNameWithoutExtension(this.string_6)) + ((this.string_12.Length > 0) ? (" (" + this.string_12 + ")") : string.Empty) + ".osb");
	}

	// Token: 0x06005079 RID: 20601 RVA: 0x00203024 File Offset: 0x00201224
	internal string method_66()
	{
		if (!this.bool_10)
		{
			return Path.Combine(this.method_42(), this.string_16);
		}
		if (this.method_51() != null && this.method_1())
		{
			return Path.Combine(this.method_51(), this.string_16);
		}
		return this.string_16;
	}

	// Token: 0x0600507A RID: 20602 RVA: 0x00203074 File Offset: 0x00201274
	public void ReadFrom(GClass1288 gclass1288_0)
	{
		try
		{
			if (GClass1507.int_0 >= 20160408 && GClass1507.int_0 < 20191106)
			{
				gclass1288_0.ReadInt32();
			}
			this.method_67(gclass1288_0);
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "beatmap database read failure", GEnum206.Runtime);
		}
	}

	// Token: 0x0600507B RID: 20603 RVA: 0x002030C8 File Offset: 0x002012C8
	private void method_67(GClass1288 gclass1288_0)
	{
		this.string_0 = gclass1288_0.ReadString();
		if (GClass1507.int_0 >= GClass526.int_0)
		{
			this.string_1 = gclass1288_0.ReadString();
		}
		this.string_3 = gclass1288_0.ReadString();
		if (GClass1507.int_0 >= GClass526.int_0)
		{
			this.string_4 = gclass1288_0.ReadString();
		}
		this.string_12 = gclass1288_0.ReadString();
		this.string_21 = gclass1288_0.ReadString();
		this.string_6 = gclass1288_0.ReadString();
		this.string_8 = gclass1288_0.ReadString();
		this.string_16 = gclass1288_0.ReadString();
		this.genum215_0 = (GEnum215)gclass1288_0.ReadByte();
		this.ushort_0 = gclass1288_0.ReadUInt16();
		this.ushort_1 = gclass1288_0.ReadUInt16();
		this.ushort_2 = gclass1288_0.ReadUInt16();
		this.dateTime_1 = gclass1288_0.method_2();
		this.float_0 = gclass1288_0.ReadSingle();
		this.float_1 = gclass1288_0.ReadSingle();
		this.float_2 = gclass1288_0.ReadSingle();
		this.float_3 = gclass1288_0.ReadSingle();
		this.double_0 = gclass1288_0.ReadDouble();
		for (int i = 0; i < 4; i++)
		{
			Dictionary<int, float> dictionary;
			if (GClass1507.int_0 < 20250107)
			{
				IEnumerable<KeyValuePair<int, double>> source = gclass1288_0.method_4<int, double>() as Dictionary<int, double>;
				dictionary = new Dictionary<int, float>();
				foreach (KeyValuePair<int, double> keyValuePair in source.ToArray<KeyValuePair<int, double>>())
				{
					if (GClass1132.smethod_1((GEnum148)keyValuePair.Key) == (GEnum148)keyValuePair.Key)
					{
						dictionary[keyValuePair.Key] = (float)keyValuePair.Value;
					}
				}
			}
			else
			{
				dictionary = (gclass1288_0.method_4<int, float>() as Dictionary<int, float>);
			}
			if (GClass1507.int_0 < GClass1051.int_0[i])
			{
				foreach (KeyValuePair<int, float> keyValuePair2 in dictionary.ToList<KeyValuePair<int, float>>())
				{
					dictionary[keyValuePair2.Key] = 0f - Math.Abs(keyValuePair2.Value);
				}
			}
			this.dictionary_0[i] = dictionary;
		}
		this.int_10 = gclass1288_0.ReadInt32();
		this.int_17 = gclass1288_0.ReadInt32();
		this.int_15 = gclass1288_0.ReadInt32();
		this.list_2 = (List<GClass1539>)gclass1288_0.method_3<GClass1539>(false);
		this.int_2 = gclass1288_0.ReadInt32();
		this.int_3 = gclass1288_0.ReadInt32();
		this.int_5 = gclass1288_0.ReadInt32();
		this.genum146_1 = (GEnum146)gclass1288_0.ReadByte();
		this.genum146_0 = (GEnum146)gclass1288_0.ReadByte();
		this.genum146_2 = (GEnum146)gclass1288_0.ReadByte();
		this.genum146_3 = (GEnum146)gclass1288_0.ReadByte();
		this.int_14 = (int)gclass1288_0.ReadInt16();
		this.float_5 = gclass1288_0.ReadSingle();
		this.method_3((GEnum149)gclass1288_0.ReadByte());
		this.string_20 = gclass1288_0.ReadString();
		this.string_2 = gclass1288_0.ReadString();
		this.int_13 = (int)gclass1288_0.ReadInt16();
		this.string_17 = gclass1288_0.ReadString();
		this.bool_13 = gclass1288_0.ReadBoolean();
		this.dateTime_0 = gclass1288_0.method_2();
		this.bool_10 = gclass1288_0.ReadBoolean();
		this.method_43(gclass1288_0.ReadString());
		this.long_0 = gclass1288_0.ReadInt64();
		this.bool_23 = gclass1288_0.ReadBoolean();
		this.bool_24 = gclass1288_0.ReadBoolean();
		this.bool_25 = gclass1288_0.ReadBoolean();
		this.bool_26 = gclass1288_0.ReadBoolean();
		this.bool_27 = gclass1288_0.ReadBoolean();
		this.int_8 = gclass1288_0.ReadInt32();
		this.int_19 = (int)gclass1288_0.ReadByte();
		this.int_12 = (int)(this.ushort_0 + this.ushort_2 + this.ushort_1);
		this.bool_4 = (this.string_8 != null);
		this.method_41(true);
		this.method_4();
	}

	// Token: 0x0600507C RID: 20604 RVA: 0x00203474 File Offset: 0x00201674
	public void WriteTo(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write(this.string_0);
		gclass1289_0.Write(this.string_1);
		gclass1289_0.Write(this.string_3);
		gclass1289_0.Write(this.string_4);
		gclass1289_0.Write(this.string_12);
		gclass1289_0.Write(this.string_21);
		gclass1289_0.Write(this.string_6);
		gclass1289_0.Write(this.string_8);
		gclass1289_0.Write(this.string_16);
		gclass1289_0.Write((byte)this.genum215_0);
		gclass1289_0.Write(this.ushort_0);
		gclass1289_0.Write(this.ushort_1);
		gclass1289_0.Write(this.ushort_2);
		gclass1289_0.method_0(this.dateTime_1);
		gclass1289_0.Write(this.float_0);
		gclass1289_0.Write(this.float_1);
		gclass1289_0.Write(this.float_2);
		gclass1289_0.Write(this.float_3);
		gclass1289_0.Write(this.double_0);
		for (int i = 0; i < 4; i++)
		{
			Dictionary<int, float> obj = this.dictionary_0[i];
			Dictionary<int, float> idictionary_;
			lock (obj)
			{
				idictionary_ = new Dictionary<int, float>(this.dictionary_0[i]);
			}
			gclass1289_0.method_2<int, float>(idictionary_);
		}
		gclass1289_0.Write(this.int_10);
		gclass1289_0.Write(this.int_17);
		gclass1289_0.Write(this.int_15);
		gclass1289_0.method_1<GClass1539>(this.method_82());
		gclass1289_0.Write(this.int_2);
		gclass1289_0.Write(this.int_3);
		gclass1289_0.Write(this.int_5);
		gclass1289_0.Write((byte)this.genum146_1);
		gclass1289_0.Write((byte)this.genum146_0);
		gclass1289_0.Write((byte)this.genum146_2);
		gclass1289_0.Write((byte)this.genum146_3);
		gclass1289_0.Write((short)this.int_14);
		gclass1289_0.Write(this.float_5);
		gclass1289_0.Write((byte)this.method_2());
		gclass1289_0.Write(this.string_20);
		gclass1289_0.Write(this.string_2);
		gclass1289_0.Write((short)this.int_13);
		gclass1289_0.Write(this.string_17);
		gclass1289_0.Write(this.bool_13);
		gclass1289_0.method_0(this.dateTime_0);
		gclass1289_0.Write(this.bool_10);
		gclass1289_0.Write(this.string_11);
		gclass1289_0.Write(this.long_0);
		gclass1289_0.Write(this.bool_23);
		gclass1289_0.Write(this.bool_24);
		gclass1289_0.Write(this.bool_25);
		gclass1289_0.Write(this.bool_26);
		gclass1289_0.Write(this.bool_27);
		gclass1289_0.Write(this.int_8);
		gclass1289_0.Write((byte)this.int_19);
	}

	// Token: 0x0600507D RID: 20605 RVA: 0x00203728 File Offset: 0x00201928
	internal void method_68()
	{
		byte[] array = this.method_47(this.string_16);
		MD5 md5_ = GClass1547.md5_0;
		string text;
		lock (md5_)
		{
			try
			{
				array = GClass1547.md5_0.ComputeHash(array);
				goto IL_47;
			}
			catch (Exception)
			{
				text = "fail";
			}
		}
		string text2 = text;
		goto IL_8E;
		IL_47:
		char[] array2 = new char[array.Length * 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array2, i * 2, 2);
		}
		text2 = new string(array2);
		IL_8E:
		string text3 = text2;
		if (text3 == this.string_8)
		{
			return;
		}
		bool flag2 = GClass1507.smethod_11(this);
		List<string> list = GClass1496.smethod_3(this.string_8);
		if (list != null && list.Count > 0)
		{
			foreach (string string_ in list)
			{
				GClass1496.smethod_10(string_, this.string_8);
				GClass1496.smethod_8(string_, text3);
			}
		}
		this.string_8 = text3;
		if (flag2)
		{
			GClass1507.smethod_15(this);
		}
	}

	// Token: 0x0600507E RID: 20606 RVA: 0x0003805F File Offset: 0x0003625F
	internal bool method_69()
	{
		return this.genum215_0 > (GEnum215)0 && this.genum215_0 < (GEnum215)3;
	}

	// Token: 0x0600507F RID: 20607 RVA: 0x00203878 File Offset: 0x00201A78
	internal GEnum146 method_70()
	{
		GEnum146 result;
		switch (GClass567.smethod_0())
		{
		case GEnum149.Osu:
			result = this.genum146_1;
			break;
		case GEnum149.Taiko:
			result = this.genum146_2;
			break;
		case GEnum149.CatchTheBeat:
			result = this.genum146_0;
			break;
		case GEnum149.OsuMania:
			result = this.genum146_3;
			break;
		default:
			result = GEnum146.N;
			break;
		}
		return result;
	}

	// Token: 0x06005080 RID: 20608 RVA: 0x002038CC File Offset: 0x00201ACC
	internal void method_71(GEnum146 genum146_4)
	{
		switch (GClass567.smethod_0())
		{
		case GEnum149.Osu:
			this.genum146_1 = genum146_4;
			return;
		case GEnum149.Taiko:
			this.genum146_2 = genum146_4;
			return;
		case GEnum149.CatchTheBeat:
			this.genum146_0 = genum146_4;
			return;
		case GEnum149.OsuMania:
			this.genum146_3 = genum146_4;
			return;
		default:
			return;
		}
	}

	// Token: 0x06005081 RID: 20609 RVA: 0x00038075 File Offset: 0x00036275
	internal bool method_72()
	{
		return this.gclass1298_0 != null || this.bool_28;
	}

	// Token: 0x06005082 RID: 20610 RVA: 0x00203918 File Offset: 0x00201B18
	private void method_73(GEnum149 genum149_2, GEnum148? nullable_1)
	{
		List<GClass934> list = GClass928.smethod_2(this.string_8, genum149_2);
		if (list == null)
		{
			return;
		}
		GClass934 best = null;
		foreach (GClass934 gclass in list)
		{
			GEnum148 genum = gclass.gclass615_0;
			if (Class62.smethod_24(gclass) && gclass.bool_1 && (genum & (GEnum148.Relax | GEnum148.Autoplay | GEnum148.Relax2 | GEnum148.Random | GEnum148.Cinema | GEnum148.Target | GEnum148.KeyCoop | GEnum148.ScoreV2)) <= GEnum148.None && !gclass.bool_6 && gclass.gclass1116_0 == null && gclass.gclass1123_0 == null && (gclass.gclass1118_0 == null || gclass.gclass1118_0.IsEmpty) && (nullable_1 == null || (genum & (GEnum148.NoFail | GEnum148.Easy | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Flashlight | GEnum148.SpunOut | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.FadeIn | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2)) == (nullable_1.Value & (GEnum148.NoFail | GEnum148.Easy | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Flashlight | GEnum148.SpunOut | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.FadeIn | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2))) && (best == null || gclass.GetScore() > best.GetScore()))
			{
				best = gclass;
			}
		}
		if (best == null)
		{
			return;
		}
		best = (GClass934)best.Clone();
		best.int_3 = 0;
		int count = this.list_1.Count;
		GClass934 gclass2 = this.list_1.Find((GClass934 gclass934_0) => gclass934_0.string_1 == best.string_1);
		if (gclass2 != null)
		{
			if (gclass2.GetScore() >= best.GetScore())
			{
				this.gclass934_0 = gclass2;
				return;
			}
			this.list_1.Remove(gclass2);
		}
		int num = this.list_1.FindIndex((GClass934 gclass934_0) => gclass934_0.GetScore() < best.GetScore());
		bool flag = count < 100;
		if (num >= 0 || flag)
		{
			this.list_1.Insert((num >= 0) ? num : this.list_1.Count, best);
			if (this.list_1.Count > Math.Max(count, 1) && !flag)
			{
				this.list_1.RemoveAt(this.list_1.Count - 1);
			}
			for (int i = 0; i < this.list_1.Count; i++)
			{
				this.list_1[i].int_3 = i + 1;
			}
		}
		this.gclass934_0 = best;
	}

	// Token: 0x06005083 RID: 20611 RVA: 0x00203B68 File Offset: 0x00201D68
	private void method_74()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		GClass934 top = this.list_1[0];
		Dictionary<long, double> obj = GClass1297.dictionary_0;
		double reported;
		lock (obj)
		{
			if (!GClass1297.dictionary_0.TryGetValue(top.long_0, out reported))
			{
				return;
			}
		}
		Action log = null;
		log = delegate()
		{
			double? num = Class82.Get(top, this, log);
			if (num != null)
			{
				GClass1479.smethod_4(string.Format(GClass1187.numberFormatInfo_0, "pp check: beatmap {0}, {1} {2}x mods {3}: local {4:0.00}, online {5:0.00}", new object[]
				{
					this.int_2,
					top.string_1,
					top.int_0,
					(int)top.gclass615_0,
					num.Value,
					reported
				}), GEnum206.Runtime, (GEnum245)2);
			}
		};
		log();
	}

	// Token: 0x06005084 RID: 20612 RVA: 0x00203C14 File Offset: 0x00201E14
	private void method_75(bool bool_29, GEnum218 genum218_1, GDelegate124 gdelegate124_1)
	{
		GClass1051.<>c__DisplayClass196_0 CS$<>8__locals1 = new GClass1051.<>c__DisplayClass196_0();
		CS$<>8__locals1.<>4__this = this;
		if (gdelegate124_1 != null)
		{
			this.method_78(gdelegate124_1);
		}
		if (this.bool_28 && !bool_29)
		{
			return;
		}
		this.list_1.Clear();
		this.genum218_0 = genum218_1;
		GClass1051.gclass1051_0 = this;
		CS$<>8__locals1.playMode = this.method_37();
		GClass1051.genum149_1 = CS$<>8__locals1.playMode;
		CS$<>8__locals1.selectedMods = ((genum218_1 == GEnum218.SelectedMod) ? new GEnum148?(GClass942.genum148_0) : null);
		GClass1051.<>c__DisplayClass196_0 CS$<>8__locals2 = CS$<>8__locals1;
		int generation = this.int_20 + 1;
		this.int_20 = generation;
		CS$<>8__locals2.generation = generation;
		this.bool_28 = true;
		GClass1187.gclass621_0.method_1(delegate
		{
			if (CS$<>8__locals1.generation != CS$<>8__locals1.<>4__this.int_20)
			{
				return;
			}
			if (GClass1051.gclass1051_0 == CS$<>8__locals1.<>4__this)
			{
				if (GClass1051.genum149_1 == CS$<>8__locals1.playMode)
				{
					GClass1297.smethod_7(CS$<>8__locals1.<>4__this, CS$<>8__locals1.playMode, CS$<>8__locals1.selectedMods, delegate(List<string> list_0, int int_0, string string_0)
					{
						if (CS$<>8__locals1.generation != CS$<>8__locals1.<>4__this.int_20)
						{
							return;
						}
						CS$<>8__locals1.<>4__this.bool_28 = false;
						CS$<>8__locals1.<>4__this.list_1.Clear();
						CS$<>8__locals1.<>4__this.gclass934_0 = null;
						if (list_0 == null)
						{
							GClass1233.smethod_3(string_0 ?? "Scores could not be retrieved.");
						}
						else
						{
							CS$<>8__locals1.<>4__this.int_4 = int_0;
							foreach (string string_ in list_0)
							{
								try
								{
									GClass934 score = GClass941.smethod_0(CS$<>8__locals1.playMode, string_, CS$<>8__locals1.<>4__this);
									if (CS$<>8__locals1.<>4__this.list_1.Find((GClass934 gclass934_0) => gclass934_0.string_1 == score.string_1) == null)
									{
										CS$<>8__locals1.<>4__this.list_1.Add(score);
									}
								}
								catch (Exception)
								{
								}
							}
							CS$<>8__locals1.<>4__this.method_74();
							CS$<>8__locals1.<>4__this.method_73(CS$<>8__locals1.playMode, CS$<>8__locals1.selectedMods);
						}
						CS$<>8__locals1.<>4__this.method_81();
					});
					return;
				}
			}
			CS$<>8__locals1.<>4__this.bool_28 = false;
		}, bool_29 ? 0 : 400, false);
	}

	// Token: 0x06005085 RID: 20613 RVA: 0x00203CD4 File Offset: 0x00201ED4
	internal void method_76(bool bool_29, bool bool_30, GEnum218 genum218_1, GDelegate124 gdelegate124_1)
	{
		GClass1051.GClass1503 gclass = new GClass1051.GClass1503();
		gclass.gclass1051_0 = this;
		if (GClass1187.smethod_6())
		{
			if (gdelegate124_1 != null)
			{
				this.method_78(gdelegate124_1);
			}
			if (this.gclass1298_0 == null || bool_30)
			{
				this.list_1.Clear();
				this.genum218_0 = genum218_1;
				GClass1051.gclass1051_0 = this;
				gclass.genum149_0 = this.method_37();
				GClass1051.genum149_1 = gclass.genum149_0;
				string text = string.Empty;
				if (this.method_53() != null)
				{
					text = (BitConverter.ToString(this.method_53().method_4()) + BitConverter.ToString(this.method_53().method_0())).Replace("-", string.Empty);
				}
				int num = 400;
				if (genum218_1 != GEnum218.Friends)
				{
					if (genum218_1 == GEnum218.Country)
					{
						num = 1000;
					}
				}
				else
				{
					num = 1000;
				}
				string[] array = new string[23];
				array[0] = GClass526.string_2;
				array[1] = "/web/osu-osz2-getscores.php?s=";
				array[2] = (bool_29 ? "0" : "1");
				array[3] = "&vv=4&v=";
				int num2 = (int)genum218_1;
				array[4] = num2.ToString();
				array[5] = "&c=";
				array[6] = this.string_8;
				array[7] = "&f=";
				array[8] = GClass605.smethod_8(Path.GetFileName(this.string_16));
				array[9] = "&m=";
				num2 = (int)gclass.genum149_0;
				array[10] = num2.ToString();
				array[11] = "&i=";
				array[12] = this.int_3.ToString();
				array[13] = "&mods=";
				num2 = (int)GClass942.genum148_0;
				array[14] = num2.ToString();
				array[15] = "&h=";
				array[16] = text;
				array[17] = "&a=";
				array[18] = (GClass1187.bool_22 ? "1" : "0");
				array[19] = "&us=";
				array[20] = GClass1486.gclass1494_23;
				array[21] = "&ha=";
				array[22] = GClass1486.gclass1276_0.method_0(GEnum180.Hashed);
				string string_ = string.Concat(array);
				gclass.gclass1298_0 = new GClass1298(string_, Array.Empty<object>());
				gclass.gclass1298_0.method_8(new GClass1298.GDelegate105(this.method_77));
				GClass1298 gclass2 = this.gclass1298_0;
				if (gclass2 != null)
				{
					gclass2.method_17();
				}
				this.gclass1298_0 = gclass.gclass1298_0;
				GClass1187.gclass621_0.method_1(new GDelegate130(gclass.method_0), (!bool_30) ? num : 0, false);
			}
			return;
		}
		if (GClass1297.smethod_1(this, genum218_1))
		{
			this.method_75(bool_30, genum218_1, gdelegate124_1);
			return;
		}
		if (gdelegate124_1 != null)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				gdelegate124_1(this);
			}, false);
		}
	}

	// Token: 0x06005086 RID: 20614 RVA: 0x00203F7C File Offset: 0x0020217C
	private void method_77(GClass1298 gclass1298_1, Exception exception_0)
	{
		this.gclass1298_0 = null;
		if (exception_0 != null)
		{
			return;
		}
		this.bool_9 = false;
		try
		{
			string[] array = gclass1298_1.method_11().Split(new char[]
			{
				'\n'
			});
			this.list_1.Clear();
			if (array.Length != 0)
			{
				this.bool_18 = false;
				string[] array2 = array[0].Split(new char[]
				{
					'|'
				});
				bool.TryParse(array2[1], out this.bool_3);
				string a = array2[0];
				if (!(a == "-1"))
				{
					if (!(a == "0"))
					{
						if (!(a == "1"))
						{
							if (!(a == "3"))
							{
								if (!(a == "4"))
								{
									if (!(a == "5"))
									{
										this.genum215_0 = (GEnum215)4;
									}
									else
									{
										this.genum215_0 = (GEnum215)7;
									}
								}
								else
								{
									this.genum215_0 = (GEnum215)6;
								}
							}
							else
							{
								this.genum215_0 = (GEnum215)5;
							}
						}
						else
						{
							this.genum215_0 = (GEnum215)0;
							this.bool_18 = true;
						}
					}
					else
					{
						this.genum215_0 = (GEnum215)2;
					}
				}
				else
				{
					this.genum215_0 = (GEnum215)1;
					this.bool_9 = true;
				}
				if (array2.Length > 2)
				{
					int.TryParse(array2[2], out this.int_2);
					int.TryParse(array2[3], out this.int_3);
					int.TryParse(array2[4], out this.int_4);
					if (array2.Length > 5)
					{
						int.TryParse(array2[5], out this.int_7);
					}
					if (array2.Length > 6)
					{
						this.string_10 = array2[6];
						if (!string.IsNullOrEmpty(this.string_10))
						{
							this.method_4();
						}
					}
					if (array2.Length > 7)
					{
						bool.TryParse(array2[7], out this.bool_5);
					}
				}
			}
			if (array.Length > 1 && array[1].Length > 0)
			{
				int num = int.Parse(array[1]);
				if (num != this.int_13 && this.int_14 != 0)
				{
					GClass1233.smethod_1(string.Concat(new string[]
					{
						"New online offset available.  Adjusting overall local offset from ",
						this.int_14.ToString(),
						" to ",
						num.ToString(),
						"."
					}), 2000, (GEnum197)0);
					this.int_14 = 0;
				}
				this.int_13 = num;
				this.string_17 = array[2].Replace('|', '\n');
				this.float_4 = float.Parse(array[3], GClass1187.numberFormatInfo_0);
			}
			if (array.Length > 4)
			{
				if (array[4].Length > 0)
				{
					this.gclass934_0 = GClass941.smethod_0(this.method_37(), array[4], this);
					if (this.dateTime_0 == DateTime.MinValue)
					{
						this.dateTime_0 = this.gclass934_0.dateTime_0;
					}
				}
				else
				{
					this.gclass934_0 = null;
				}
				int i = 5;
				while (i < array.Length)
				{
					GClass1051.GClass1504 gclass = new GClass1051.GClass1504();
					if (array[i].Length != 0)
					{
						gclass.gclass934_0 = GClass941.smethod_0(this.method_37(), array[i], this);
						GClass934 gclass2 = this.list_1.Find(new Predicate<GClass934>(gclass.method_0));
						if (gclass2 == null)
						{
							goto IL_2E4;
						}
						if (gclass2.int_3 <= 0)
						{
							this.list_1.Remove(gclass2);
							goto IL_2E4;
						}
						IL_2F6:
						i++;
						continue;
						IL_2E4:
						this.list_1.Add(gclass.gclass934_0);
						goto IL_2F6;
					}
					break;
				}
				this.list_1.Sort(new Comparison<GClass934>(GClass1051.GClass1499.instance.method_1));
			}
		}
		catch
		{
			GClass1233.smethod_3("Scores could not be retrieved.");
		}
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_81), false);
	}

	// Token: 0x06005087 RID: 20615 RVA: 0x002042EC File Offset: 0x002024EC
	internal void method_78(GDelegate124 gdelegate124_1)
	{
		GDelegate124 gdelegate = this.gdelegate124_0;
		GDelegate124 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate124 value = (GDelegate124)Delegate.Combine(gdelegate2, gdelegate124_1);
			gdelegate = Interlocked.CompareExchange<GDelegate124>(ref this.gdelegate124_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06005088 RID: 20616 RVA: 0x00038087 File Offset: 0x00036287
	internal void method_79()
	{
		GClass1298 gclass = this.gclass1298_0;
		if (gclass != null)
		{
			gclass.method_17();
		}
		this.gclass1298_0 = null;
		this.int_20++;
		this.bool_28 = false;
		this.gdelegate124_0 = null;
	}

	// Token: 0x06005089 RID: 20617 RVA: 0x000380BD File Offset: 0x000362BD
	internal void method_80()
	{
		this.genum146_0 = GEnum146.N;
		this.genum146_2 = GEnum146.N;
		this.genum146_1 = GEnum146.N;
		this.genum146_3 = GEnum146.N;
	}

	// Token: 0x0600508A RID: 20618 RVA: 0x000380DF File Offset: 0x000362DF
	private void method_81()
	{
		GDelegate124 gdelegate = this.gdelegate124_0;
		if (gdelegate != null)
		{
			gdelegate(this);
		}
		this.gdelegate124_0 = null;
	}

	// Token: 0x0600508B RID: 20619 RVA: 0x000380FA File Offset: 0x000362FA
	internal List<GClass1539> method_82()
	{
		if (this.list_2 == null)
		{
			return null;
		}
		return this.list_2.FindAll(new Predicate<GClass1539>(GClass1051.GClass1499.instance.method_0));
	}

	// Token: 0x0600508C RID: 20620 RVA: 0x00204324 File Offset: 0x00202524
	internal double method_83()
	{
		List<GClass1539> list = this.list_2;
		if (list == null || list.Count == 0)
		{
			return 0.0;
		}
		double num = 5000.0;
		foreach (GClass1539 gclass in list)
		{
			if (gclass.method_0() && gclass.double_0 < num)
			{
				num = gclass.double_0;
			}
		}
		if (num == 0.0)
		{
			return 0.0;
		}
		return 60000.0 / num;
	}

	// Token: 0x0600508D RID: 20621 RVA: 0x002043CC File Offset: 0x002025CC
	internal GStruct85 method_84()
	{
		List<GClass1539> list = this.list_2;
		if (list != null && list.Count != 0)
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = (double)this.int_17;
			double num4 = 0.0;
			Dictionary<double, int> dictionary = new Dictionary<double, int>();
			for (int i = list.Count - 1; i >= 0; i--)
			{
				GClass1539 gclass = list[i];
				if (gclass.method_0())
				{
					num4 = gclass.double_0;
				}
				if (num4 != 0.0 && gclass.double_1 <= num3 && (gclass.method_0() || i <= 0))
				{
					if (num4 < num)
					{
						num = num4;
					}
					if (num4 > num2)
					{
						num2 = num4;
					}
					if (dictionary.ContainsKey(num4))
					{
						Dictionary<double, int> dictionary2 = dictionary;
						double key = num4;
						dictionary2[key] += (int)(num3 - ((i == 0) ? 0.0 : gclass.double_1));
					}
					else
					{
						dictionary[num4] = (int)(num3 - ((i == 0) ? 0.0 : gclass.double_1));
					}
					num3 = gclass.double_1;
				}
			}
			int num5 = 0;
			double num6 = 0.0;
			foreach (KeyValuePair<double, int> keyValuePair in dictionary)
			{
				if (keyValuePair.Value > num5)
				{
					num5 = keyValuePair.Value;
					num6 = keyValuePair.Key;
				}
			}
			return new GStruct85((float)Math.Round(60000.0 / num2), (float)Math.Round(60000.0 / num), (float)Math.Round(60000.0 / num6));
		}
		return GStruct85.Zero;
	}

	// Token: 0x0600508E RID: 20622 RVA: 0x002045A8 File Offset: 0x002027A8
	internal static string smethod_1(GStruct85 gstruct85_0)
	{
		if (gstruct85_0.X == gstruct85_0.Y)
		{
			return gstruct85_0.X.ToString("0");
		}
		return string.Format("{0:0}-{1:0} ({2:0})", gstruct85_0.X, gstruct85_0.Y, gstruct85_0.Z);
	}

	// Token: 0x0600508F RID: 20623 RVA: 0x00204600 File Offset: 0x00202800
	internal double method_85(double double_6)
	{
		if (this.list_2 != null && this.list_2.Count != 0)
		{
			int num = 0;
			for (int i = 0; i < this.list_2.Count; i++)
			{
				if (this.list_2[i].method_0() && this.list_2[i].double_1 <= double_6)
				{
					num = i;
				}
			}
			double double_7 = this.list_2[num].double_0;
			double num2 = this.list_2[num].double_1;
			if (num == 0 && double_7 > 0.0)
			{
				while (num2 > 0.0)
				{
					num2 -= double_7;
				}
			}
			return num2;
		}
		return 0.0;
	}

	// Token: 0x06005090 RID: 20624 RVA: 0x002046BC File Offset: 0x002028BC
	internal double method_86(double double_6)
	{
		if (this.list_2 != null && this.list_2.Count != 0)
		{
			int index = 0;
			for (int i = 0; i < this.list_2.Count; i++)
			{
				if (this.list_2[i].method_0() && this.list_2[i].double_1 <= double_6)
				{
					index = i;
				}
			}
			return this.list_2[index].double_1;
		}
		return 0.0;
	}

	// Token: 0x06005091 RID: 20625 RVA: 0x0020473C File Offset: 0x0020293C
	internal double method_87(double double_6, bool bool_29)
	{
		if (this.list_2 != null && this.list_2.Count != 0)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < this.list_2.Count; i++)
			{
				if ((double)((int)this.list_2[i].double_1) <= double_6)
				{
					if (this.list_2[i].method_0())
					{
						num = i;
					}
					else
					{
						num2 = i;
					}
				}
			}
			double num3 = 1.0;
			if (bool_29 && num2 > num && this.list_2[num2].double_0 < 0.0)
			{
				double num4;
				if (this.method_2() != GEnum149.Taiko)
				{
					if (this.method_2() != GEnum149.OsuMania)
					{
						num4 = (double)this.list_2[num2].method_4();
						goto IL_CB;
					}
				}
				num4 = (double)this.list_2[num2].method_5();
				IL_CB:
				num3 = num4;
			}
			return this.list_2[num].double_0 * num3;
		}
		return 0.0;
	}

	// Token: 0x06005092 RID: 20626 RVA: 0x00204834 File Offset: 0x00202A34
	internal float method_88(double double_6)
	{
		GClass1539 gclass = this.method_89(double_6);
		if (gclass == null)
		{
			return 1f;
		}
		if (this.method_2() != GEnum149.Taiko)
		{
			if (this.method_2() != GEnum149.OsuMania)
			{
				return gclass.method_4();
			}
		}
		return gclass.method_5();
	}

	// Token: 0x06005093 RID: 20627 RVA: 0x00204874 File Offset: 0x00202A74
	internal GClass1539 method_89(double double_6)
	{
		if (this.list_2 != null && this.list_2.Count != 0)
		{
			GClass1539 gclass = null;
			for (int i = 0; i < this.list_2.Count; i++)
			{
				GClass1539 gclass2 = this.list_2[i];
				if (gclass2.double_1 <= double_6)
				{
					gclass = gclass2;
				}
			}
			if (gclass == null)
			{
				gclass = this.list_2[0];
			}
			return gclass;
		}
		return null;
	}

	// Token: 0x06005094 RID: 20628 RVA: 0x002048DC File Offset: 0x00202ADC
	internal GClass1539 method_90(double double_6)
	{
		if (this.list_2 != null && this.list_2.Count != 0)
		{
			GClass1539 gclass = null;
			foreach (GClass1539 gclass2 in this.list_2)
			{
				if (gclass2.double_1 > double_6)
				{
					break;
				}
				if (gclass2.method_0())
				{
					gclass = gclass2;
				}
			}
			GClass1539 result;
			if ((result = gclass) == null)
			{
				result = this.list_2.FirstOrDefault((GClass1539 gclass1539_0) => gclass1539_0.method_0());
			}
			return result;
		}
		return null;
	}

	// Token: 0x06005095 RID: 20629 RVA: 0x00038121 File Offset: 0x00036321
	internal GClass1539 method_91(double double_6)
	{
		return GClass1051.smethod_2(double_6, this.list_2);
	}

	// Token: 0x06005096 RID: 20630 RVA: 0x0020498C File Offset: 0x00202B8C
	internal static GClass1539 smethod_2(double double_6, List<GClass1539> list_3)
	{
		if (list_3 == null || list_3.Count == 0)
		{
			return null;
		}
		GClass1539 item = new GClass1539(double_6, 0.0);
		int num = list_3.BinarySearch(item);
		if (num < 0)
		{
			num = ~num;
		}
		if (num <= 1)
		{
			return list_3[0];
		}
		return list_3[num - 1];
	}

	// Token: 0x04003CB0 RID: 15536
	private static readonly int[] int_0 = new int[]
	{
		20260630,
		20260630,
		20260630,
		20231214
	};

	// Token: 0x04003CB1 RID: 15537
	private static readonly TimeSpan timeSpan_0 = TimeSpan.FromMinutes(1.0);

	// Token: 0x04003CB2 RID: 15538
	private static readonly List<int> list_0 = new List<int>();

	// Token: 0x04003CB3 RID: 15539
	private GClass1322 gclass1322_0;

	// Token: 0x04003CB4 RID: 15540
	internal bool bool_0;

	// Token: 0x04003CB5 RID: 15541
	internal string string_5;

	// Token: 0x04003CB6 RID: 15542
	internal string string_6;

	// Token: 0x04003CB7 RID: 15543
	internal int int_1;

	// Token: 0x04003CB8 RID: 15544
	private bool bool_1 = true;

	// Token: 0x04003CB9 RID: 15545
	internal GStruct88 gstruct88_0;

	// Token: 0x04003CBA RID: 15546
	internal string string_7;

	// Token: 0x04003CBB RID: 15547
	internal string string_8;

	// Token: 0x04003CBC RID: 15548
	internal string string_9 = string.Empty;

	// Token: 0x04003CBD RID: 15549
	internal int int_2;

	// Token: 0x04003CBE RID: 15550
	internal bool bool_2;

	// Token: 0x04003CBF RID: 15551
	internal bool bool_3;

	// Token: 0x04003CC0 RID: 15552
	internal bool bool_4;

	// Token: 0x04003CC1 RID: 15553
	internal int int_3 = -1;

	// Token: 0x04003CC2 RID: 15554
	internal int int_4;

	// Token: 0x04003CC3 RID: 15555
	internal int int_5;

	// Token: 0x04003CC4 RID: 15556
	internal int int_6;

	// Token: 0x04003CC5 RID: 15557
	internal bool bool_5;

	// Token: 0x04003CC6 RID: 15558
	internal string string_10;

	// Token: 0x04003CC7 RID: 15559
	internal int int_7;

	// Token: 0x04003CC8 RID: 15560
	internal int int_8;

	// Token: 0x04003CC9 RID: 15561
	internal string string_11;

	// Token: 0x04003CCA RID: 15562
	internal GEnum216 genum216_0;

	// Token: 0x04003CCB RID: 15563
	internal int int_9;

	// Token: 0x04003CCC RID: 15564
	internal ushort ushort_0;

	// Token: 0x04003CCD RID: 15565
	internal ushort ushort_1;

	// Token: 0x04003CCE RID: 15566
	internal ushort ushort_2;

	// Token: 0x04003CCF RID: 15567
	internal string string_12 = string.Empty;

	// Token: 0x04003CD0 RID: 15568
	internal bool bool_6;

	// Token: 0x04003CD1 RID: 15569
	internal bool bool_7;

	// Token: 0x04003CD2 RID: 15570
	internal DateTime dateTime_0;

	// Token: 0x04003CD3 RID: 15571
	internal DateTime dateTime_1;

	// Token: 0x04003CD4 RID: 15572
	internal GEnum225 genum225_0;

	// Token: 0x04003CD5 RID: 15573
	internal string string_13;

	// Token: 0x04003CD6 RID: 15574
	internal string string_14;

	// Token: 0x04003CD7 RID: 15575
	internal string string_15;

	// Token: 0x04003CD8 RID: 15576
	internal int int_10;

	// Token: 0x04003CD9 RID: 15577
	internal int int_11;

	// Token: 0x04003CDA RID: 15578
	private double double_2;

	// Token: 0x04003CDB RID: 15579
	private double double_3;

	// Token: 0x04003CDC RID: 15580
	private double double_4;

	// Token: 0x04003CDD RID: 15581
	private Dictionary<int, float>[] dictionary_0 = new Dictionary<int, float>[Enum.GetNames(typeof(GEnum149)).Length];

	// Token: 0x04003CDE RID: 15582
	internal string string_16 = string.Empty;

	// Token: 0x04003CDF RID: 15583
	internal bool bool_8;

	// Token: 0x04003CE0 RID: 15584
	internal bool bool_9;

	// Token: 0x04003CE1 RID: 15585
	internal bool bool_10;

	// Token: 0x04003CE2 RID: 15586
	internal bool bool_11;

	// Token: 0x04003CE3 RID: 15587
	internal bool bool_12;

	// Token: 0x04003CE4 RID: 15588
	internal bool bool_13;

	// Token: 0x04003CE5 RID: 15589
	internal int int_12;

	// Token: 0x04003CE6 RID: 15590
	internal string string_17 = string.Empty;

	// Token: 0x04003CE7 RID: 15591
	internal int int_13;

	// Token: 0x04003CE8 RID: 15592
	internal GClass934 gclass934_0;

	// Token: 0x04003CE9 RID: 15593
	internal float float_4;

	// Token: 0x04003CEA RID: 15594
	internal List<GClass934> list_1 = new List<GClass934>();

	// Token: 0x04003CEB RID: 15595
	internal GEnum218 genum218_0;

	// Token: 0x04003CEC RID: 15596
	internal int int_14;

	// Token: 0x04003CED RID: 15597
	internal GEnum146 genum146_0 = GEnum146.N;

	// Token: 0x04003CEE RID: 15598
	internal GEnum146 genum146_1 = GEnum146.N;

	// Token: 0x04003CEF RID: 15599
	internal GEnum146 genum146_2 = GEnum146.N;

	// Token: 0x04003CF0 RID: 15600
	internal GEnum146 genum146_3 = GEnum146.N;

	// Token: 0x04003CF1 RID: 15601
	private GEnum149 genum149_0;

	// Token: 0x04003CF2 RID: 15602
	internal int int_15;

	// Token: 0x04003CF3 RID: 15603
	internal int int_16 = 100;

	// Token: 0x04003CF4 RID: 15604
	internal string string_18 = string.Empty;

	// Token: 0x04003CF5 RID: 15605
	internal string string_19;

	// Token: 0x04003CF6 RID: 15606
	internal string string_20 = string.Empty;

	// Token: 0x04003CF7 RID: 15607
	internal float float_5;

	// Token: 0x04003CF8 RID: 15608
	internal bool bool_14 = true;

	// Token: 0x04003CF9 RID: 15609
	internal GEnum215 genum215_0;

	// Token: 0x04003CFA RID: 15610
	internal float float_6 = 1f;

	// Token: 0x04003CFB RID: 15611
	internal int int_17;

	// Token: 0x04003CFC RID: 15612
	internal bool bool_15;

	// Token: 0x04003CFD RID: 15613
	internal string string_21 = string.Empty;

	// Token: 0x04003CFE RID: 15614
	internal int int_18;

	// Token: 0x04003CFF RID: 15615
	internal bool bool_16;

	// Token: 0x04003D00 RID: 15616
	internal int int_19;

	// Token: 0x04003D01 RID: 15617
	internal bool bool_17;

	// Token: 0x04003D02 RID: 15618
	internal List<GClass1539> list_2 = new List<GClass1539>();

	// Token: 0x04003D03 RID: 15619
	private string string_22;

	// Token: 0x04003D04 RID: 15620
	internal long long_0;

	// Token: 0x04003D05 RID: 15621
	internal bool bool_18;

	// Token: 0x04003D06 RID: 15622
	internal bool bool_19;

	// Token: 0x04003D07 RID: 15623
	private bool bool_20;

	// Token: 0x04003D08 RID: 15624
	private bool bool_21;

	// Token: 0x04003D09 RID: 15625
	private GClass1298 gclass1298_0;

	// Token: 0x04003D0A RID: 15626
	private static GClass1051 gclass1051_0;

	// Token: 0x04003D0B RID: 15627
	private static GEnum149 genum149_1;

	// Token: 0x04003D0C RID: 15628
	private GDelegate124 gdelegate124_0;

	// Token: 0x04003D0D RID: 15629
	internal GEnum219 genum219_0;

	// Token: 0x04003D0E RID: 15630
	public bool bool_22;

	// Token: 0x04003D0F RID: 15631
	public bool bool_23;

	// Token: 0x04003D10 RID: 15632
	public bool bool_24;

	// Token: 0x04003D11 RID: 15633
	public bool bool_25;

	// Token: 0x04003D12 RID: 15634
	public bool bool_26;

	// Token: 0x04003D13 RID: 15635
	public bool bool_27;

	// Token: 0x04003D14 RID: 15636
	public int? nullable_0;

	// Token: 0x04003D15 RID: 15637
	public object object_0 = true;

	// Token: 0x04003D16 RID: 15638
	private double double_5;

	// Token: 0x04003D17 RID: 15639
	private bool bool_28;

	// Token: 0x04003D18 RID: 15640
	private int int_20;

	// Token: 0x04003D19 RID: 15641
	private const GEnum148 genum148_0 = GEnum148.NoFail | GEnum148.Easy | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Flashlight | GEnum148.SpunOut | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.FadeIn | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2;

	// Token: 0x04003D1A RID: 15642
	private const GEnum148 genum148_1 = GEnum148.Relax | GEnum148.Autoplay | GEnum148.Relax2 | GEnum148.Random | GEnum148.Cinema | GEnum148.Target | GEnum148.KeyCoop | GEnum148.ScoreV2;

	// Token: 0x02000B5F RID: 2911
	[Serializable]
	public sealed class GClass1499
	{
		// Token: 0x06005098 RID: 20632 RVA: 0x0002521A File Offset: 0x0002341A
		internal bool method_0(GClass1539 gclass1539_0)
		{
			return gclass1539_0.method_0();
		}

		// Token: 0x06005099 RID: 20633 RVA: 0x002049DC File Offset: 0x00202BDC
		internal int method_1(GClass934 gclass934_0, GClass934 gclass934_1)
		{
			int num = gclass934_1.GetScore().CompareTo(gclass934_0.GetScore());
			if (num != 0)
			{
				return num;
			}
			num = gclass934_0.dateTime_0.CompareTo(gclass934_1.dateTime_0);
			if (num != 0)
			{
				return num;
			}
			return gclass934_0.long_0.CompareTo(gclass934_1.long_0);
		}

		// Token: 0x04003D1B RID: 15643
		public static readonly GClass1051.GClass1499 instance = new GClass1051.GClass1499();

		// Token: 0x04003D1C RID: 15644
		public static Predicate<GClass1539> cachedIsTimingChange;

		// Token: 0x04003D1D RID: 15645
		public static Func<GClass1539, bool> cachedIsTimingChangeFunc;

		// Token: 0x04003D1E RID: 15646
		public static Comparison<GClass934> cachedCompareScores;
	}

	// Token: 0x02000B60 RID: 2912
	public sealed class GClass1500
	{
		// Token: 0x0600509C RID: 20636 RVA: 0x00204A2C File Offset: 0x00202C2C
		internal void method_0()
		{
			GClass1051 obj = this.gclass1051_0;
			lock (obj)
			{
				this.gclass1051_0.bool_20 = false;
			}
			this.gdelegate130_0();
			if (this.ginterface29_0 != null && !this.ginterface29_0.Method13423() && !this.ginterface29_0.Method13424() && !this.gclass364_0.GetIsShuttingDown())
			{
				this.ginterface29_0.Method134352();
				if (this.gclass1051_0.int_2 != 0)
				{
					List<int> list_ = GClass1051.list_0;
					lock (list_)
					{
						GClass1051.list_0.Add(this.gclass1051_0.int_2);
					}
				}
				GClass1479.smethod_4(string.Format("({0}) difficulty calculation timed out.", this.gclass1051_0.int_2), GEnum206.Runtime, (GEnum245)1);
				return;
			}
		}

		// Token: 0x04003D1F RID: 15647
		public GClass1051 gclass1051_0;

		// Token: 0x04003D20 RID: 15648
		public GDelegate130 gdelegate130_0;

		// Token: 0x04003D21 RID: 15649
		public GInterface29 ginterface29_0;

		// Token: 0x04003D22 RID: 15650
		public GClass364 gclass364_0;

		// Token: 0x04003D23 RID: 15651
		public GEnum149 genum149_0;
	}

	// Token: 0x02000B61 RID: 2913
	public sealed class GClass1501
	{
		// Token: 0x0600509E RID: 20638 RVA: 0x00038170 File Offset: 0x00036370
		internal void method_0()
		{
			this.gclass1500_0.gclass1051_0.method_19(this.gclass1500_0.genum149_0, this.dictionary_0);
			this.gclass1500_0.gdelegate130_0();
		}

		// Token: 0x04003D24 RID: 15652
		public Dictionary<int, float> dictionary_0;

		// Token: 0x04003D25 RID: 15653
		public GClass1051.GClass1500 gclass1500_0;
	}

	// Token: 0x02000B62 RID: 2914
	public enum GEnum214
	{

	}

	// Token: 0x02000B63 RID: 2915
	public sealed class GClass1502
	{
		// Token: 0x060050A0 RID: 20640 RVA: 0x000381A3 File Offset: 0x000363A3
		internal bool method_0(GClass1051 gclass1051_1)
		{
			return gclass1051_1.string_11 == this.gclass1051_0.string_11;
		}

		// Token: 0x04003D27 RID: 15655
		public GClass1051 gclass1051_0;

		// Token: 0x04003D28 RID: 15656
		public bool bool_0;

		// Token: 0x04003D29 RID: 15657
		public string string_0;

		// Token: 0x04003D2A RID: 15658
		public GClass1322 gclass1322_0;
	}

	// Token: 0x02000B64 RID: 2916
	public sealed class GClass1503
	{
		// Token: 0x060050A2 RID: 20642 RVA: 0x00204B2C File Offset: 0x00202D2C
		internal void method_0()
		{
			if (!this.gclass1298_0.method_2())
			{
				if (GClass1051.gclass1051_0 == this.gclass1051_0)
				{
					if (GClass1051.genum149_1 == this.genum149_0)
					{
						this.gclass1298_0.Start();
						return;
					}
				}
				this.gclass1051_0.gclass1298_0 = null;
				return;
			}
		}

		// Token: 0x04003D2B RID: 15659
		public GClass1298 gclass1298_0;

		// Token: 0x04003D2C RID: 15660
		public GClass1051 gclass1051_0;

		// Token: 0x04003D2D RID: 15661
		public GEnum149 genum149_0;
	}

	// Token: 0x02000B65 RID: 2917
	public sealed class GClass1504
	{
		// Token: 0x060050A4 RID: 20644 RVA: 0x000381BB File Offset: 0x000363BB
		internal bool method_0(GClass934 gclass934_1)
		{
			return gclass934_1.string_1 == this.gclass934_0.string_1;
		}

		// Token: 0x04003D2E RID: 15662
		public GClass934 gclass934_0;
	}
}
