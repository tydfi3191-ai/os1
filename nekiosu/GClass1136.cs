using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020007AC RID: 1964
public sealed class GClass1136 : GClass1133
{
	// Token: 0x06003952 RID: 14674 RVA: 0x0002715C File Offset: 0x0002535C
	public GClass1136(GClass1051 gclass1051_1) : base(gclass1051_1)
	{
	}

	// Token: 0x06003953 RID: 14675 RVA: 0x0000A9FA File Offset: 0x00008BFA
	protected override GEnum149 GetPlayMode()
	{
		return GEnum149.OsuMania;
	}

	// Token: 0x06003954 RID: 14676 RVA: 0x00029982 File Offset: 0x00027B82
	public override GClass1148[] GetModOptions()
	{
		return GClass1136.smethod_7(this.gclass1051_0.method_2() != GEnum149.OsuMania);
	}

	// Token: 0x06003955 RID: 14677 RVA: 0x0002999A File Offset: 0x00027B9A
	private static GClass1148[] smethod_5()
	{
		return new GClass1148[]
		{
			new GClass1150(GEnum148.DoubleTime),
			new GClass1150(GEnum148.HalfTime),
			new GClass1150(GEnum148.Easy),
			new GClass1150(GEnum148.HardRock)
		};
	}

	// Token: 0x06003956 RID: 14678 RVA: 0x000299CC File Offset: 0x00027BCC
	public static GEnum148 smethod_6()
	{
		return GEnum148.Easy | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.Key9;
	}

	// Token: 0x06003957 RID: 14679 RVA: 0x0017EDA8 File Offset: 0x0017CFA8
	private static GClass1148[] smethod_7(bool bool_1)
	{
		List<GClass1148> list = GClass1136.smethod_5().ToList<GClass1148>();
		if (!bool_1)
		{
			return list.ToArray();
		}
		return list.Concat(new GClass1148[]
		{
			new GClass1150(GEnum148.Key4),
			new GClass1149(new GEnum148[]
			{
				GEnum148.Key4,
				GEnum148.KeyCoop
			}),
			new GClass1150(GEnum148.Key5),
			new GClass1149(new GEnum148[]
			{
				GEnum148.Key5,
				GEnum148.KeyCoop
			}),
			new GClass1150(GEnum148.Key6),
			new GClass1149(new GEnum148[]
			{
				GEnum148.Key6,
				GEnum148.KeyCoop
			}),
			new GClass1150(GEnum148.Key7),
			new GClass1149(new GEnum148[]
			{
				GEnum148.Key7,
				GEnum148.KeyCoop
			}),
			new GClass1150(GEnum148.Key8),
			new GClass1149(new GEnum148[]
			{
				GEnum148.Key8,
				GEnum148.KeyCoop
			}),
			new GClass1150(GEnum148.Key9),
			new GClass1149(new GEnum148[]
			{
				GEnum148.Key9,
				GEnum148.KeyCoop
			})
		}).ToArray<GClass1148>();
	}

	// Token: 0x06003958 RID: 14680 RVA: 0x000299D3 File Offset: 0x00027BD3
	internal override GClass1095 CreateHitObjectManager()
	{
		return new GClass1099(false);
	}

	// Token: 0x06003959 RID: 14681 RVA: 0x0017EEE4 File Offset: 0x0017D0E4
	protected override double Calculate(Dictionary<string, string> dictionary_0)
	{
		GClass1130 gclass = (GClass1130)base.method_10();
		if (dictionary_0 != null)
		{
			dictionary_0.Add("Strain", gclass.double_0.ToString("0.00", GClass1187.numberFormatInfo_0));
			dictionary_0.Add("Hit window 300", Math.Ceiling((double)this.gclass1095_0.int_3 / this.double_0).ToString("0.00", GClass1187.numberFormatInfo_0));
			dictionary_0.Add("Score multiplier", GClass942.smethod_11(this.gclass1095_0.gclass615_0 & ~(GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.Flashlight | GEnum148.FadeIn), GEnum149.OsuMania, this.gclass1051_0).ToString("0.00", GClass1187.numberFormatInfo_0));
		}
		return gclass.double_0;
	}

	// Token: 0x0600395A RID: 14682 RVA: 0x0017EFA0 File Offset: 0x0017D1A0
	private Class96.Class97 method_11()
	{
		if (this.gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			return null;
		}
		GEnum148 genum = this.gclass1095_0.gclass615_0 & GEnum148.KeyMod;
		GEnum148? genum2 = this.nullable_2;
		GEnum148 genum3 = genum;
		if (!(genum2.GetValueOrDefault() == genum3 & genum2 != null))
		{
			this.nullable_2 = new GEnum148?(genum);
			try
			{
				this.class97_0 = Class96.smethod_0(this.gclass1051_0.method_47(this.gclass1051_0.string_16), genum);
			}
			catch (Exception exception_)
			{
				this.class97_0 = null;
				GClass1479.smethod_3(exception_, "lazer's osu!mania conversion of " + this.gclass1051_0.string_16, GEnum206.Runtime);
			}
		}
		return this.class97_0;
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x0600395B RID: 14683 RVA: 0x000299DB File Offset: 0x00027BDB
	private int ObjectCount
	{
		get
		{
			Class96.Class97 @class = this.method_11();
			if (@class == null)
			{
				return this.list_0.Count;
			}
			return @class.list_0.Count;
		}
	}

	// Token: 0x0600395C RID: 14684 RVA: 0x0017F05C File Offset: 0x0017D25C
	protected override GClass1127 CreateDifficultyAttributes(GClass1155[] gclass1155_0)
	{
		GClass1130 result;
		if (this.ObjectCount == 0)
		{
			GClass1130 gclass = new GClass1130();
			gclass.genum148_0 = this.gclass1095_0.gclass615_0;
			result = gclass;
			this.gclass1130_0 = gclass;
			return result;
		}
		GClass1130 gclass2 = new GClass1130();
		gclass2.double_0 = gclass1155_0.OfType<GClass1168>().Single<GClass1168>().DifficultyValue() * 0.018;
		gclass2.genum148_0 = this.gclass1095_0.gclass615_0;
		gclass2.int_0 = this.ObjectCount;
		result = gclass2;
		this.gclass1130_0 = gclass2;
		return result;
	}

	// Token: 0x0600395D RID: 14685 RVA: 0x0017F0E8 File Offset: 0x0017D2E8
	protected override void OnObjectProcessed(GClass1142 gclass1142_0, GClass1155[] gclass1155_0)
	{
		if (this.list_1 == null)
		{
			return;
		}
		int num = this.ObjectCount - 1;
		int num2 = Math.Max(1, num / 400);
		if (gclass1142_0.int_0 % num2 != 0 && gclass1142_0.int_0 != num - 1)
		{
			return;
		}
		base.method_7();
		GClass1056 gclass1056_ = gclass1142_0.gclass1056_0;
		int? num3 = (gclass1056_ != null) ? new int?(gclass1056_.int_1) : null;
		double key = (num3 != null) ? ((double)num3.GetValueOrDefault()) : (gclass1142_0.double_2 * gclass1142_0.double_3);
		this.list_1.Add(new KeyValuePair<double, GClass1130>(key, new GClass1130
		{
			double_0 = gclass1155_0.OfType<GClass1168>().Single<GClass1168>().DifficultyValue() * 0.018,
			genum148_0 = this.gclass1095_0.gclass615_0,
			int_0 = gclass1142_0.int_0 + 2
		}));
	}

	// Token: 0x0600395E RID: 14686 RVA: 0x000299FD File Offset: 0x00027BFD
	protected override GClass1155[] CreateSkills(GEnum148 genum148_0)
	{
		GClass1155[] array = new GClass1155[1];
		int num = 0;
		Class96.Class97 @class = this.method_11();
		array[num] = new GClass1168(genum148_0, (@class != null) ? @class.int_0 : GClass1005.smethod_3(this.gclass1051_0, genum148_0));
		return array;
	}

	// Token: 0x0600395F RID: 14687 RVA: 0x00029A2B File Offset: 0x00027C2B
	protected override bool RequiresReload(GEnum148 genum148_0)
	{
		return (this.gclass1095_0.gclass615_0 & GEnum148.KeyMod) != (genum148_0 & GEnum148.KeyMod);
	}

	// Token: 0x06003960 RID: 14688 RVA: 0x0000BCE6 File Offset: 0x00009EE6
	protected override IEnumerable<GClass1142> SortObjects(IEnumerable<GClass1142> ienumerable_0)
	{
		return ienumerable_0;
	}

	// Token: 0x06003961 RID: 14689 RVA: 0x0017F1D0 File Offset: 0x0017D3D0
	protected override IEnumerable<GClass1142> CreateDifficultyHitObjects()
	{
		Class96.Class97 @class = this.method_11();
		if (@class != null)
		{
			return this.method_12(@class);
		}
		int num = GClass1005.smethod_3(this.gclass1051_0, this.gclass1095_0.gclass615_0);
		List<GClass1142> list = new List<GClass1142>(this.list_0.Count);
		List<GClass1142>[] array = new List<GClass1142>[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = new List<GClass1142>();
		}
		GClass1056[] array2 = (from gclass1056_0 in this.list_0
		orderby gclass1056_0.DifficultyStartTime, gclass1056_0.int_10
		select gclass1056_0).ToArray<GClass1056>();
		Class105<GClass1056>.smethod_0(array2, Comparer<GClass1056>.Create((GClass1056 gclass1056_0, GClass1056 gclass1056_1) => (int)Math.Round(gclass1056_0.DifficultyStartTime) - (int)Math.Round(gclass1056_1.DifficultyStartTime)));
		for (int j = 1; j < array2.Length; j++)
		{
			GClass1069 gclass = (GClass1069)array2[j];
			GClass1144 gclass2 = new GClass1144(array2[j], array2[j - 1], this.double_0, list, array, list.Count, gclass.gclass996_0);
			list.Add(gclass2);
			array[gclass2.columnIndex].Add(gclass2);
		}
		return list;
	}

	// Token: 0x06003962 RID: 14690 RVA: 0x0017F324 File Offset: 0x0017D524
	private IEnumerable<GClass1142> method_12(Class96.Class97 class97_1)
	{
		List<GClass1142> list = new List<GClass1142>(class97_1.list_0.Count);
		List<GClass1142>[] array = new List<GClass1142>[class97_1.int_0];
		for (int i = 0; i < class97_1.int_0; i++)
		{
			array[i] = new List<GClass1142>();
		}
		Class96.Struct8[] array2 = (from <>f__AnonymousType3_0 in class97_1.list_0.Select((Class96.Struct8 struct8_0, int int_0) => new
		{
			gparam_0 = struct8_0,
			gparam_1 = int_0
		})
		orderby <>f__AnonymousType3_0.note.double_0, <>f__AnonymousType3_0.order
		select <>f__AnonymousType3_0.note).ToArray<Class96.Struct8>();
		Class105<Class96.Struct8>.smethod_0(array2, Comparer<Class96.Struct8>.Create((Class96.Struct8 struct8_0, Class96.Struct8 struct8_1) => (int)Math.Round(struct8_0.double_0) - (int)Math.Round(struct8_1.double_0)));
		for (int j = 1; j < array2.Length; j++)
		{
			GClass1144 gclass = new GClass1144(array2[j].double_0, array2[j].double_1, array2[j - 1].double_0, this.double_0, list, array, list.Count, array2[j].int_0);
			list.Add(gclass);
			array[gclass.columnIndex].Add(gclass);
		}
		return list;
	}

	// Token: 0x04002A81 RID: 10881
	internal GClass1130 gclass1130_0;

	// Token: 0x04002A82 RID: 10882
	internal List<KeyValuePair<double, GClass1130>> list_1;

	// Token: 0x04002A83 RID: 10883
	private Class96.Class97 class97_0;

	// Token: 0x04002A84 RID: 10884
	private GEnum148? nullable_2;
}
