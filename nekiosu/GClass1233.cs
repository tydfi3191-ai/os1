using System;
using System.Collections.Generic;
using System.Windows.Forms;

// Token: 0x020008D4 RID: 2260
public static class GClass1233
{
	// Token: 0x060040B7 RID: 16567 RVA: 0x0002E4A9 File Offset: 0x0002C6A9
	private static bool smethod_0()
	{
		return (!GClass567.bool_7 || GClass1486.gclass1491_95) && GClass1328.bool_13;
	}

	// Token: 0x060040B8 RID: 16568 RVA: 0x001A248C File Offset: 0x001A068C
	internal static void smethod_1(string string_0, int int_1, GEnum197 genum197_0)
	{
		GClass1233.GClass1237 showMiniMessageClosure = new GClass1233.GClass1237();
		showMiniMessageClosure.string_0 = GClass516.smethod_1(string_0);
		showMiniMessageClosure.int_0 = int_1;
		showMiniMessageClosure.genum197_0 = genum197_0;
		if (showMiniMessageClosure.string_0 == null)
		{
			return;
		}
		GClass1479.smethod_4("Notification: " + showMiniMessageClosure.string_0, GEnum206.Runtime, (GEnum245)1);
		if (GClass1187.bool_6)
		{
			return;
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (GClass1233.gclass1231_0 != null && GClass1233.gclass1231_0.method_0())
			{
				GClass1233.smethod_2();
			}
			GClass1233.gclass1231_0 = new GClass1231(showMiniMessageClosure.string_0, showMiniMessageClosure.int_0, showMiniMessageClosure.genum197_0);
			if (GClass1187.gclass1405_3 != null)
			{
				GClass1187.gclass1405_3.method_13<GClass1360>(GClass1233.gclass1231_0.list_0);
			}
		}, true);
	}

	// Token: 0x060040B9 RID: 16569 RVA: 0x0002E4C5 File Offset: 0x0002C6C5
	internal static void smethod_2()
	{
		GClass1187.gclass621_0.Schedule(new GDelegate130(GClass1233.GClass1235.instance.method_0), false);
	}

	// Token: 0x060040BA RID: 16570 RVA: 0x001A2520 File Offset: 0x001A0720
	internal static void smethod_3(string string_0)
	{
		GClass1233.GClass1238 gclass = new GClass1233.GClass1238();
		gclass.string_0 = string_0;
		GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), true);
	}

	// Token: 0x060040BB RID: 16571 RVA: 0x001A2554 File Offset: 0x001A0754
	internal static void smethod_4(string string_0, GStruct88 gstruct88_0, int int_1, GDelegate130 gdelegate130_0)
	{
		GClass1233.GClass1234 gclass = new GClass1233.GClass1234();
		gclass.string_0 = string_0;
		gclass.int_0 = int_1;
		gclass.gstruct88_0 = gstruct88_0;
		gclass.gdelegate130_0 = gdelegate130_0;
		GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), true);
	}

	// Token: 0x060040BC RID: 16572 RVA: 0x001A259C File Offset: 0x001A079C
	internal static void smethod_5(GClass1451 gclass1451_1)
	{
		GClass1233.GClass1236 gclass = new GClass1233.GClass1236();
		gclass.gclass1451_0 = gclass1451_1;
		GClass1479.smethod_4("Notification: " + gclass.gclass1451_0.string_0, GEnum206.Runtime, (GEnum245)1);
		if (!GClass1187.bool_6 && (GClass1233.gclass1451_0 == null || !(gclass.gclass1451_0.string_0 == GClass1233.gclass1451_0.string_0) || GClass1233.gclass1451_0.method_0() + GClass1233.gclass1451_0.int_0 <= GClass1187.int_2))
		{
			if (!GClass1233.smethod_0())
			{
				if (GClass1233.queue_0.Count < 50 && !GClass1233.smethod_6(gclass.gclass1451_0.string_0))
				{
					GClass1233.queue_0.Enqueue(gclass.gclass1451_0);
				}
				return;
			}
			GClass1233.gclass1451_0 = gclass.gclass1451_0;
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), true);
		}
	}

	// Token: 0x060040BD RID: 16573 RVA: 0x001A2678 File Offset: 0x001A0878
	private static bool smethod_6(string string_0)
	{
		using (Queue<GClass1451>.Enumerator enumerator = GClass1233.queue_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.string_0 == string_0)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060040BE RID: 16574 RVA: 0x001A26D8 File Offset: 0x001A08D8
	internal static void smethod_7()
	{
		if (GClass1233.smethod_0())
		{
			if (GClass1187.int_2 > GClass1233.int_0 + 500 && GClass1233.queue_0.Count > 0)
			{
				GClass1233.int_0 = GClass1187.int_2;
				GClass1233.smethod_5(GClass1233.queue_0.Dequeue());
				return;
			}
		}
		else
		{
			if (GClass1486.gclass1491_95 || !GClass567.bool_7 || GClass1233.int_0 <= 0)
			{
				return;
			}
			GClass1233.int_0 = 0;
			foreach (GClass1357 gclass in GClass1187.gclass1405_3.method_15("notice"))
			{
				GClass1360 gclass2 = (GClass1360)gclass;
				gclass2.bool_0 = false;
				gclass2.method_15(100, (GEnum264)0, 0);
			}
		}
	}

	// Token: 0x060040BF RID: 16575 RVA: 0x0002E4E3 File Offset: 0x0002C6E3
	public static DialogResult smethod_8(string string_0, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		GClass1187.smethod_65(true);
		DialogResult result = MessageBox.Show(string_0, "nekiosu", messageBoxButtons_0, messageBoxIcon_0);
		GClass1187.smethod_65(false);
		return result;
	}

	// Token: 0x04002F4F RID: 12111
	private static readonly Queue<GClass1451> queue_0 = new Queue<GClass1451>();

	// Token: 0x04002F50 RID: 12112
	private static int int_0;

	// Token: 0x04002F51 RID: 12113
	private static GClass1231 gclass1231_0;

	// Token: 0x04002F52 RID: 12114
	private static GClass1451 gclass1451_0;

	// Token: 0x04002F53 RID: 12115
	private static GEnum267 genum267_0 = (GEnum267)1;

	// Token: 0x020008D5 RID: 2261
	public sealed class GClass1234
	{
		// Token: 0x060040C1 RID: 16577 RVA: 0x0002E510 File Offset: 0x0002C710
		internal void method_0()
		{
			GClass1233.smethod_5(new GClass1451(this.string_0, this.int_0, this.gstruct88_0, this.gdelegate130_0));
		}

		// Token: 0x04002F54 RID: 12116
		public string string_0;

		// Token: 0x04002F55 RID: 12117
		public int int_0;

		// Token: 0x04002F56 RID: 12118
		public GStruct88 gstruct88_0;

		// Token: 0x04002F57 RID: 12119
		public GDelegate130 gdelegate130_0;
	}

	// Token: 0x020008D6 RID: 2262
	[Serializable]
	public sealed class GClass1235
	{
		// Token: 0x060040C3 RID: 16579 RVA: 0x0002E534 File Offset: 0x0002C734
		internal void method_0()
		{
			if (GClass1233.gclass1231_0 != null)
			{
				GClass1233.gclass1231_0.method_1();
				GClass1233.gclass1231_0 = null;
			}
		}

		// Token: 0x060040C4 RID: 16580 RVA: 0x0001DD50 File Offset: 0x0001BF50
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Movement;
		}

		// Token: 0x04002F58 RID: 12120
		public static readonly GClass1233.GClass1235 instance = new GClass1233.GClass1235();

		// Token: 0x04002F59 RID: 12121
		public static GDelegate130 voidDelegate;

		// Token: 0x04002F5A RID: 12122
		public static Predicate<GClass1413> predicate;
	}

	// Token: 0x020008D7 RID: 2263
	public sealed class GClass1236
	{
		// Token: 0x060040C7 RID: 16583 RVA: 0x001A27AC File Offset: 0x001A09AC
		internal void method_0()
		{
			GClass1233.GClass1239 CS_0024_003C_003E8__locals2 = new GClass1233.GClass1239();
			List<GClass1357> list = GClass1187.gclass1405_3.method_15("notice");
			foreach (GClass1357 gclass in list)
			{
				GClass1413 gclass2 = gclass.list_0.Find(new Predicate<GClass1413>(GClass1233.GClass1235.instance.method_1));
				if (gclass2 != null)
				{
					gclass.gstruct84_1 = gclass2.gstruct84_1;
					gclass.list_0.Remove(gclass2);
				}
			}
			CS_0024_003C_003E8__locals2.float_0 = this.gclass1451_0.Show();
			list.ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.method_21(new GStruct84(0f, 0f - CS_0024_003C_003E8__locals2.float_0), 800, (GEnum264)27);
			});
			GClass1187.gclass1405_3.method_13<GClass1360>(this.gclass1451_0.list_0);
		}

		// Token: 0x04002F5B RID: 12123
		public GClass1451 gclass1451_0;
	}

	// Token: 0x020008D9 RID: 2265
	public sealed class GClass1237
	{
		// Token: 0x04002F5D RID: 12125
		public string string_0;

		// Token: 0x04002F5E RID: 12126
		public int int_0;

		// Token: 0x04002F5F RID: 12127
		public GEnum197 genum197_0;
	}

	// Token: 0x020008DA RID: 2266
	public sealed class GClass1238
	{
		// Token: 0x060040CC RID: 16588 RVA: 0x0002E583 File Offset: 0x0002C783
		internal void method_0()
		{
			GClass1233.smethod_5(new GClass1451(this.string_0, this.string_0.Length * 100, GStruct88.DarkRed, null));
		}

		// Token: 0x04002F60 RID: 12128
		public string string_0;
	}

	// Token: 0x020008DB RID: 2267
	public sealed class GClass1239
	{
		// Token: 0x04002F61 RID: 12129
		public float float_0;
	}
}
