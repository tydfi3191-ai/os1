using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000A06 RID: 2566
internal sealed class Class143
{
	// Token: 0x0600476F RID: 18287 RVA: 0x001D0800 File Offset: 0x001CEA00
	internal static Class143 Default()
	{
		Class143.<>c__DisplayClass12_0 CS$<>8__locals1;
		CS$<>8__locals1.settings = new Class143();
		Class143.smethod_1(Class143.Enum18.Grade, 0, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Mods, 0, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Score, 0, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Accuracy, 0, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.ScoreDate, 0, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Pp, 1, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Combo, 1, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Hitresults, 1, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Length, 2, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Cs, 2, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Ar, 2, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Od, 2, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Hp, 2, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Bpm, 2, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.Mapper, byte.MaxValue, ref CS$<>8__locals1);
		Class143.smethod_1(Class143.Enum18.MapRankedDate, byte.MaxValue, ref CS$<>8__locals1);
		return CS$<>8__locals1.settings;
	}

	// Token: 0x06004770 RID: 18288 RVA: 0x001D08C0 File Offset: 0x001CEAC0
	internal Class143 Clone()
	{
		Class143 @class = (Class143)base.MemberwiseClone();
		@class.list_0 = (from class144_0 in this.list_0
		select class144_0.Clone()).ToList<Class143.Class144>();
		return @class;
	}

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06004771 RID: 18289 RVA: 0x0003281A File Offset: 0x00030A1A
	internal static Class143 Current
	{
		get
		{
			if (Class143.class143_0 == null)
			{
				Class143.class143_0 = (Class143.smethod_0() ?? Class143.Default());
			}
			return Class143.class143_0;
		}
	}

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x06004772 RID: 18290 RVA: 0x0003283B File Offset: 0x00030A3B
	private static string FilePath
	{
		get
		{
			return GClass515.smethod_1("nekiosu.scoreembed.json");
		}
	}

	// Token: 0x06004773 RID: 18291 RVA: 0x001D0910 File Offset: 0x001CEB10
	internal static void Save(Class143 class143_1)
	{
		Class143.class143_0 = class143_1.Clone();
		try
		{
			GClass499 gclass = new GClass499();
			gclass["values"] = new GClass497(class143_1.list_0.Select(delegate(Class143.Class144 class144_0)
			{
				GClass499 gclass3 = new GClass499();
				gclass3["kind"] = class144_0.enum18_0.ToString();
				gclass3["y"] = class144_0.byte_0;
				gclass3["max"] = class144_0.bool_0;
				gclass3["if_fc"] = class144_0.bool_1;
				gclass3["max_if_fc"] = class144_0.bool_2;
				gclass3["max_combo"] = class144_0.bool_3;
				gclass3["full_hits"] = class144_0.bool_4;
				gclass3["text"] = class144_0.bool_5;
				gclass3["with_status"] = class144_0.bool_6;
				return gclass3;
			}));
			gclass["show_artist"] = class143_1.bool_0;
			gclass["show_stars_in_title"] = class143_1.bool_1;
			gclass["image"] = class143_1.enum19_0.ToString();
			gclass["pagination"] = class143_1.bool_2;
			GClass499 gclass2 = gclass;
			File.WriteAllText(Class143.FilePath, gclass2.ToString(), new UTF8Encoding(false));
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving the score embed format", GEnum206.Runtime);
		}
	}

	// Token: 0x06004774 RID: 18292 RVA: 0x001D0A00 File Offset: 0x001CEC00
	private static Class143 smethod_0()
	{
		Class143 result;
		try
		{
			if (!File.Exists(Class143.FilePath))
			{
				result = null;
			}
			else
			{
				GClass499 gclass = GClass499.Parse(File.ReadAllText(Class143.FilePath));
				Class143.Enum19 @enum;
				Class143 @class = new Class143
				{
					bool_0 = ((bool?)gclass["show_artist"]).GetValueOrDefault(true),
					bool_1 = ((bool?)gclass["show_stars_in_title"]).GetValueOrDefault(true),
					enum19_0 = (Enum.TryParse<Class143.Enum19>((string)gclass["image"], out @enum) ? @enum : Class143.Enum19.Thumbnail),
					bool_2 = ((bool?)gclass["pagination"]).GetValueOrDefault(true)
				};
				foreach (GClass495 gclass2 in ((gclass["values"] as GClass497) ?? new GClass497()))
				{
					Class143.Enum18 kind;
					if (Enum.TryParse<Class143.Enum18>((string)gclass2["kind"], out kind) && !@class.list_0.Any((Class143.Class144 class144_0) => class144_0.enum18_0 == kind))
					{
						@class.list_0.Add(new Class143.Class144
						{
							enum18_0 = kind,
							byte_0 = ((byte?)gclass2["y"]).GetValueOrDefault(1),
							bool_0 = ((bool?)gclass2["max"]).GetValueOrDefault(true),
							bool_1 = ((bool?)gclass2["if_fc"]).GetValueOrDefault(true),
							bool_2 = ((bool?)gclass2["max_if_fc"]).GetValueOrDefault(true),
							bool_3 = ((bool?)gclass2["max_combo"]).GetValueOrDefault(true),
							bool_4 = ((bool?)gclass2["full_hits"]).GetValueOrDefault(),
							bool_5 = ((bool?)gclass2["text"]).GetValueOrDefault(),
							bool_6 = ((bool?)gclass2["with_status"]).GetValueOrDefault(true)
						});
					}
				}
				bool flag = @class.list_0.Count > 0 && @class.list_0[0].byte_0 == 0;
				int num = 1;
				while (num < @class.list_0.Count && flag)
				{
					flag = (@class.list_0[num - 1].byte_0 <= @class.list_0[num].byte_0);
					num++;
				}
				result = (flag ? @class : null);
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading the score embed format", GEnum206.Runtime);
			result = null;
		}
		return result;
	}

	// Token: 0x06004776 RID: 18294 RVA: 0x0003286F File Offset: 0x00030A6F
	[CompilerGenerated]
	internal static void smethod_1(Class143.Enum18 enum18_0, byte byte_2, ref Class143.<>c__DisplayClass12_0 <>c__DisplayClass12_0_0)
	{
		<>c__DisplayClass12_0_0.settings.list_0.Add(new Class143.Class144
		{
			enum18_0 = enum18_0,
			byte_0 = byte_2
		});
	}

	// Token: 0x04003450 RID: 13392
	internal const byte byte_0 = 0;

	// Token: 0x04003451 RID: 13393
	internal const byte byte_1 = 255;

	// Token: 0x04003452 RID: 13394
	public List<Class143.Class144> list_0 = new List<Class143.Class144>();

	// Token: 0x04003453 RID: 13395
	public bool bool_0 = true;

	// Token: 0x04003454 RID: 13396
	public bool bool_1 = true;

	// Token: 0x04003455 RID: 13397
	public Class143.Enum19 enum19_0;

	// Token: 0x04003456 RID: 13398
	public bool bool_2 = true;

	// Token: 0x04003457 RID: 13399
	private const string string_0 = "nekiosu.scoreembed.json";

	// Token: 0x04003458 RID: 13400
	private static Class143 class143_0;

	// Token: 0x02000A07 RID: 2567
	internal enum Enum18
	{
		// Token: 0x0400345A RID: 13402
		Grade,
		// Token: 0x0400345B RID: 13403
		Mods,
		// Token: 0x0400345C RID: 13404
		Score,
		// Token: 0x0400345D RID: 13405
		Accuracy,
		// Token: 0x0400345E RID: 13406
		ScoreDate,
		// Token: 0x0400345F RID: 13407
		Pp,
		// Token: 0x04003460 RID: 13408
		Combo,
		// Token: 0x04003461 RID: 13409
		Hitresults,
		// Token: 0x04003462 RID: 13410
		Ratio,
		// Token: 0x04003463 RID: 13411
		Stars,
		// Token: 0x04003464 RID: 13412
		Length,
		// Token: 0x04003465 RID: 13413
		Ar,
		// Token: 0x04003466 RID: 13414
		Cs,
		// Token: 0x04003467 RID: 13415
		Hp,
		// Token: 0x04003468 RID: 13416
		Od,
		// Token: 0x04003469 RID: 13417
		Bpm,
		// Token: 0x0400346A RID: 13418
		CountObjects,
		// Token: 0x0400346B RID: 13419
		CountSliders,
		// Token: 0x0400346C RID: 13420
		CountSpinners,
		// Token: 0x0400346D RID: 13421
		MapRankedDate,
		// Token: 0x0400346E RID: 13422
		Mapper
	}

	// Token: 0x02000A08 RID: 2568
	internal enum Enum19
	{
		// Token: 0x04003470 RID: 13424
		Thumbnail,
		// Token: 0x04003471 RID: 13425
		Image,
		// Token: 0x04003472 RID: 13426
		Hide,
		// Token: 0x04003473 RID: 13427
		ImageWithStrains
	}

	// Token: 0x02000A09 RID: 2569
	internal sealed class Class144
	{
		// Token: 0x06004777 RID: 18295 RVA: 0x00032894 File Offset: 0x00030A94
		public Class143.Class144 Clone()
		{
			return (Class143.Class144)base.MemberwiseClone();
		}

		// Token: 0x04003474 RID: 13428
		public Class143.Enum18 enum18_0;

		// Token: 0x04003475 RID: 13429
		public byte byte_0;

		// Token: 0x04003476 RID: 13430
		public bool bool_0 = true;

		// Token: 0x04003477 RID: 13431
		public bool bool_1 = true;

		// Token: 0x04003478 RID: 13432
		public bool bool_2 = true;

		// Token: 0x04003479 RID: 13433
		public bool bool_3 = true;

		// Token: 0x0400347A RID: 13434
		public bool bool_4;

		// Token: 0x0400347B RID: 13435
		public bool bool_5;

		// Token: 0x0400347C RID: 13436
		public bool bool_6 = true;
	}
}
