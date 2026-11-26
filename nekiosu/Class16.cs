using System;

// Token: 0x02000948 RID: 2376
internal sealed class Class16 : GClass539
{
	// Token: 0x06004346 RID: 17222 RVA: 0x001B2B70 File Offset: 0x001B0D70
	internal Class16() : base("Profile settings", true)
	{
		Class16.<>c__DisplayClass9_0 CS$<>8__locals1 = new Class16.<>c__DisplayClass9_0();
		CS$<>8__locals1.<>4__this = this;
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f - 230f;
		float num2 = num + 210f;
		float num3 = this.float_0 - 20f;
		bool flag = !GClass516.FullyOffline;
		CS$<>8__locals1.name = (GClass1486.gclass1494_23.GetValue() ?? string.Empty);
		this.method_12("Plays that count", num, ref num3);
		this.method_11("Count my existing osu! scores", "Also count the scores taken over from osu!'s own score list.", GClass1486.gclass1491_7, num, num3);
		num3 += 22f;
		GClass1352 gclass = this.method_11("Allow extra mods", "Count plays with nekiosu's extra mods.", GClass1486.gclass1491_18, num, num3);
		CS$<>8__locals1.extraMods = this.method_13("Choose mods (" + Class16.smethod_0().ToString() + " of 7)", num2, num3, delegate(object sender, EventArgs e)
		{
			this.Close(false);
			GClass1187.smethod_10(new Class14());
		}, 12f);
		CS$<>8__locals1.method_0(GClass1486.gclass1491_18.method_0());
		gclass.method_8(delegate(object object_0, bool bool_0)
		{
			base.method_0(bool_0);
		});
		num3 += 22f;
		this.method_11("Count Relax plays", "Count plays with Relax.", GClass1486.gclass1491_19, num, num3).method_8(delegate(object object_0, bool bool_0)
		{
			if (bool_0 && !GClass1486.gclass1491_24.method_0())
			{
				GClass1486.gclass1491_24.method_1(true);
			}
		});
		this.method_14(num2, num3);
		num3 += 36f;
		this.method_12("Beatmaps that give pp", num, ref num3);
		this.method_11("Ranked", "Ranked and approved beatmaps.", GClass1486.gclass1491_28, num, num3);
		this.method_11("Loved", "Loved beatmaps.", GClass1486.gclass1491_29, num + 160f, num3);
		this.method_11("Qualified", "Beatmaps about to be ranked.", GClass1486.gclass1491_30, num + 320f, num3);
		num3 += 22f;
		this.method_11("Pending, WIP and graveyard", "Submitted beatmaps that are not ranked.", GClass1486.gclass1491_31, num, num3);
		this.method_11("Unknown", "Beatmaps that were never submitted, or whose status was never looked up.", GClass1486.gclass1491_32, num + 320f, num3);
		num3 += 22f;
		if (!flag)
		{
			this.method_15("Fully offline: the statuses are the last ones known until the game is online again.", 10f, num + 16f, num3, Class16.gstruct88_0);
			num3 += 20f;
		}
		num3 += 14f;
		if (flag)
		{
			this.method_12("Ranks", num, ref num3);
			this.method_11("Show my approximate osu!bancho rank", "In the user panel, the results screen and the top plays.", GClass1486.gclass1491_33, num, num3);
			num3 += 22f;
			this.method_11("Show my approximate country rank", "Next to the rank in the Discord bot's answers. Needs a country (below) and the osu! API set up; looked up in your country's ranking on the osu! API.", GClass1486.gclass1491_34, num, num3);
			num3 += 36f;
		}
		this.method_12("Profile", num, ref num3);
		this.method_15("Top plays shown", 12f, num + 16f, num3, GStruct88.White);
		CS$<>8__locals1.shown = this.method_15(string.Empty, 12f, num2, num3, GStruct88.White);
		CS$<>8__locals1.method_1();
		this.method_13("-", num2 + 40f, num3, delegate(object sender, EventArgs e)
		{
			Class16.smethod_1(-100);
			base.method_1();
		}, 16f);
		this.method_13("+", num2 + 60f, num3, delegate(object sender, EventArgs e)
		{
			Class16.smethod_1(100);
			base.method_1();
		}, 16f);
		num3 += 22f;
		bool flag2 = Class78.smethod_1(CS$<>8__locals1.name);
		this.method_15("Profile picture", 12f, num + 16f, num3, GStruct88.White);
		string string_ = flag2 ? "chosen" : "none";
		float num4 = num2 + Class16.Width(this.method_15(string_, 12f, num2, num3, GStruct88.White), string_) + 14f;
		string string_2 = flag2 ? "change" : "add";
		GClass1367 gclass1367_ = this.method_13(string_2, num4, num3, delegate(object sender, EventArgs e)
		{
			Class78.smethod_2(CS$<>8__locals1.name);
			CS$<>8__locals1.<>4__this.Close(false);
			GClass1187.smethod_10(new Class16());
		}, 12f);
		if (flag2)
		{
			this.method_13("remove", num4 + Class16.Width(gclass1367_, string_2) + 14f, num3, delegate(object sender, EventArgs e)
			{
				Class78.Remove(CS$<>8__locals1.name);
				CS$<>8__locals1.<>4__this.Close(false);
				GClass1187.smethod_10(new Class16());
			}, 12f).gstruct88_0 = new GStruct88(byte.MaxValue, 140, 140);
		}
		num3 += 22f;
		this.method_15("Country", 12f, num + 16f, num3, GStruct88.White);
		this.gclass1414_0 = new GClass1414(Class62.smethod_10(CS$<>8__locals1.name) ?? string.Empty, 12f, new GStruct84(num2, num3 + 8f - 8f), 40f, 0.95f, false);
		this.gclass1414_0.int_0 = 2;
		this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
		this.method_15("Two letters, e.g. US (its flag in the Discord bot).", 10f, num2 + 50f, num3, Class16.gstruct88_0);
		base.method_2(delegate(object sender, EventArgs e)
		{
			string text = (CS$<>8__locals1.<>4__this.gclass1414_0.GetText() ?? string.Empty).Trim().ToUpperInvariant();
			if (text == (Class62.smethod_10(CS$<>8__locals1.name) ?? string.Empty))
			{
				return;
			}
			if (text.Length != 0 && !Class57.smethod_0(text))
			{
				GClass1233.smethod_4("\"" + text + "\" is not a country code.", GStruct88.Orange, 5000, null);
				return;
			}
			Class62.smethod_11(CS$<>8__locals1.name, text);
		});
		num3 += 22f;
		this.method_15("McOsu scores", 12f, num + 16f, num3, GStruct88.White);
		this.method_13("import", num2, num3, delegate(object sender, EventArgs e)
		{
			Class72.Start();
		}, 12f);
		this.float_0 = num3 + 8f + 26f;
		base.method_6("Back", GStruct88.Gray, delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_10(new Class13(false));
		}, true, false, true);
	}

	// Token: 0x06004347 RID: 17223 RVA: 0x00030334 File Offset: 0x0002E534
	protected override void Dispose(bool bool_5)
	{
		this.gclass1414_0.Dispose();
		base.Dispose(bool_5);
	}

	// Token: 0x06004348 RID: 17224 RVA: 0x001B30D4 File Offset: 0x001B12D4
	private static int smethod_0()
	{
		int num = 0;
		GClass1491[] array = new GClass1491[]
		{
			GClass1486.gclass1491_9,
			GClass1486.gclass1491_10,
			GClass1486.gclass1491_11,
			GClass1486.gclass1491_12,
			GClass1486.gclass1491_13,
			GClass1486.gclass1491_14,
			GClass1486.gclass1491_15
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].method_0())
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06004349 RID: 17225 RVA: 0x00030348 File Offset: 0x0002E548
	private static void smethod_1(int int_0)
	{
		GClass1486.gclass1493_3.method_6(Math.Max(100, Math.Min(1000, GClass1486.gclass1493_3.method_5() + int_0)));
	}

	// Token: 0x0600434A RID: 17226 RVA: 0x001B3140 File Offset: 0x001B1340
	private GClass1352 method_11(string string_1, string string_2, GClass1491 gclass1491_0, float float_7, float float_8)
	{
		GClass1352 gclass = new GClass1352(string_1, 0.8f, new GStruct84(float_7, float_8), 0.94f, gclass1491_0.method_0(), 0f);
		gclass.method_5(string_2);
		gclass.method_8(delegate(object object_0, bool bool_0)
		{
			gclass1491_0.method_1(bool_0);
		});
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		return gclass;
	}

	// Token: 0x0600434B RID: 17227 RVA: 0x00030371 File Offset: 0x0002E571
	private void method_12(string string_1, float float_7, ref float float_8)
	{
		this.method_15(string_1, 12f, float_7, float_8, Class16.gstruct88_0);
		float_8 += 20f;
	}

	// Token: 0x0600434C RID: 17228 RVA: 0x00030392 File Offset: 0x0002E592
	private GClass1367 method_13(string string_1, float float_7, float float_8, EventHandler eventHandler_3, float float_9 = 12f)
	{
		GClass1367 gclass = this.method_15(string_1, float_9, float_7, float_8, Class16.gstruct88_1);
		gclass.bool_1 = true;
		gclass.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		gclass.method_2(eventHandler_3);
		return gclass;
	}

	// Token: 0x0600434D RID: 17229 RVA: 0x001B31B0 File Offset: 0x001B13B0
	private void method_14(float float_7, float float_8)
	{
		Class16.<>c__DisplayClass16_0 CS$<>8__locals1 = new Class16.<>c__DisplayClass16_0();
		string[] array = new string[]
		{
			"lazer",
			"no relax nerfs",
			"Akatsuki"
		};
		string[] array2 = new string[]
		{
			"osu!lazer's relax pp.",
			"osu!lazer's pp without Relax.",
			"Akatsuki's relax pp."
		};
		float_7 += Class16.Width(this.method_15("Relax pp:", 12f, float_7, float_8, Class16.gstruct88_0), "Relax pp:") + 14f;
		CS$<>8__locals1.choices = new GClass1367[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			int value = i;
			GClass1367 gclass = this.method_13(array[i], float_7, float_8, delegate(object sender, EventArgs e)
			{
				GClass1486.gclass1493_0.method_6(value);
				CS$<>8__locals1.method_0();
			}, 12f);
			gclass.string_0 = array2[i];
			CS$<>8__locals1.choices[i] = gclass;
			float_7 += Class16.Width(gclass, array[i]) + 14f;
		}
		CS$<>8__locals1.method_0();
	}

	// Token: 0x0600434E RID: 17230 RVA: 0x001B32B4 File Offset: 0x001B14B4
	private static float Width(GClass1367 gclass1367_0, string string_1)
	{
		float x = gclass1367_0.GetTextSize().X;
		if (x <= 0f)
		{
			return (float)string_1.Length * 5.5f;
		}
		return x;
	}

	// Token: 0x0600434F RID: 17231 RVA: 0x001B32E4 File Offset: 0x001B14E4
	private GClass1367 method_15(string string_1, float float_7, float float_8, float float_9, GStruct88 gstruct88_2)
	{
		GClass1367 gclass = new GClass1367(string_1, float_7, new GStruct84(float_8, float_9 + 8f), 0.94f, true, gstruct88_2);
		gclass.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(gclass);
		return gclass;
	}

	// Token: 0x04003143 RID: 12611
	private static readonly GStruct88 gstruct88_0 = new GStruct88(170, 176, 192);

	// Token: 0x04003144 RID: 12612
	private static readonly GStruct88 gstruct88_1 = new GStruct88(79, 179, 246);

	// Token: 0x04003145 RID: 12613
	private const float float_1 = 8f;

	// Token: 0x04003146 RID: 12614
	private const float float_2 = 16f;

	// Token: 0x04003147 RID: 12615
	private const float float_3 = 22f;

	// Token: 0x04003148 RID: 12616
	private const float float_4 = 14f;

	// Token: 0x04003149 RID: 12617
	private const float float_5 = 20f;

	// Token: 0x0400314A RID: 12618
	private const float float_6 = 14f;

	// Token: 0x0400314B RID: 12619
	private readonly GClass1414 gclass1414_0;
}
