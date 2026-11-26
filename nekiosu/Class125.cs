using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020009C5 RID: 2501
internal static class Class125
{
	// Token: 0x060045FE RID: 17918 RVA: 0x001C471C File Offset: 0x001C291C
	internal static GClass497 smethod_0()
	{
		return new GClass497
		{
			Class125.smethod_1("ping", "Check whether nekiosu is running"),
			Class138.smethod_0(null),
			Class138.smethod_0(new GEnum149?(GEnum149.Taiko)),
			Class138.smethod_0(new GEnum149?(GEnum149.OsuMania)),
			Class138.smethod_0(new GEnum149?(GEnum149.CatchTheBeat)),
			Class145.smethod_0(false),
			Class145.smethod_0(true),
			Class135.smethod_0(),
			Class134.smethod_0(),
			Class134.smethod_1(),
			Class132.smethod_0(),
			Class131.smethod_0(),
			Class131.smethod_1(),
			Class141.smethod_0()
		};
	}

	// Token: 0x060045FF RID: 17919 RVA: 0x001C47F0 File Offset: 0x001C29F0
	internal static GClass499 smethod_1(string string_0, string string_1)
	{
		GClass499 gclass = new GClass499();
		gclass["name"] = string_0;
		gclass["description"] = string_1;
		gclass["type"] = 1;
		gclass["integration_types"] = new GClass497(new object[]
		{
			0,
			1
		});
		gclass["contexts"] = new GClass497(new object[]
		{
			0,
			1,
			2
		});
		return gclass;
	}

	// Token: 0x06004600 RID: 17920 RVA: 0x00031C30 File Offset: 0x0002FE30
	internal static GClass499 smethod_2(int int_5, string string_0, string string_1)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = int_5;
		gclass["name"] = string_0;
		gclass["description"] = string_1;
		return gclass;
	}

	// Token: 0x06004601 RID: 17921 RVA: 0x001C4890 File Offset: 0x001C2A90
	internal static GClass499 smethod_3(bool bool_0 = true)
	{
		GClass499 gclass = Class125.smethod_2(3, "mode", "Specify a gamemode");
		GClass497 gclass2 = new GClass497();
		string[] array2;
		if (!bool_0)
		{
			string[] array = new string[3];
			array[0] = "osu";
			array[1] = "taiko";
			array2 = array;
			array[2] = "ctb";
		}
		else
		{
			string[] array3 = new string[4];
			array3[0] = "osu";
			array3[1] = "taiko";
			array3[2] = "ctb";
			array2 = array3;
			array3[3] = "mania";
		}
		foreach (string string_ in array2)
		{
			GClass497 gclass3 = gclass2;
			GClass499 gclass4 = new GClass499();
			gclass4["name"] = string_;
			gclass4["value"] = string_;
			gclass3.Add(gclass4);
		}
		gclass["choices"] = gclass2;
		return gclass;
	}

	// Token: 0x06004602 RID: 17922 RVA: 0x00031C6A File Offset: 0x0002FE6A
	internal static GEnum149 Mode(Dictionary<string, GClass495> dictionary_0)
	{
		return Class126.smethod_39(Class125.Text(dictionary_0, "mode"), GEnum149.Osu);
	}

	// Token: 0x06004603 RID: 17923 RVA: 0x001C4950 File Offset: 0x001C2B50
	internal static GClass499 smethod_4()
	{
		GClass499 gclass = Class125.smethod_2(3, "grade", "Consider only scores with this grade");
		gclass["choices"] = new GClass497(new string[]
		{
			"SS",
			"S",
			"A",
			"B",
			"C",
			"D",
			"F"
		}.Select(delegate(string string_0)
		{
			GClass499 gclass2 = new GClass499();
			gclass2["name"] = string_0;
			gclass2["value"] = string_0.ToLowerInvariant();
			return gclass2;
		}));
		return gclass;
	}

	// Token: 0x06004604 RID: 17924 RVA: 0x001C49E4 File Offset: 0x001C2BE4
	internal static Dictionary<string, GClass495> Options(GClass499 gclass499_0)
	{
		Dictionary<string, GClass495> dictionary = new Dictionary<string, GClass495>(StringComparer.Ordinal);
		foreach (GClass495 gclass in ((gclass499_0.SelectToken("data.options") as GClass497) ?? new GClass497()))
		{
			dictionary[(string)gclass["name"]] = gclass["value"];
		}
		return dictionary;
	}

	// Token: 0x06004605 RID: 17925 RVA: 0x001C4A6C File Offset: 0x001C2C6C
	internal static string Text(Dictionary<string, GClass495> dictionary_0, string string_0)
	{
		GClass495 gclass495_;
		if (!dictionary_0.TryGetValue(string_0, out gclass495_))
		{
			return null;
		}
		return (string)gclass495_;
	}

	// Token: 0x06004606 RID: 17926 RVA: 0x001C4A8C File Offset: 0x001C2C8C
	internal static bool? smethod_5(Dictionary<string, GClass495> dictionary_0, string string_0)
	{
		GClass495 gclass495_;
		if (!dictionary_0.TryGetValue(string_0, out gclass495_))
		{
			return null;
		}
		return (bool?)gclass495_;
	}

	// Token: 0x06004607 RID: 17927 RVA: 0x001C4AB4 File Offset: 0x001C2CB4
	internal static double? smethod_6(Dictionary<string, GClass495> dictionary_0, string string_0)
	{
		GClass495 gclass495_;
		if (!dictionary_0.TryGetValue(string_0, out gclass495_))
		{
			return null;
		}
		return (double?)gclass495_;
	}

	// Token: 0x06004608 RID: 17928 RVA: 0x001C4ADC File Offset: 0x001C2CDC
	internal static void smethod_7(GClass499 gclass499_0)
	{
		int valueOrDefault = ((int?)gclass499_0["type"]).GetValueOrDefault();
		if (valueOrDefault != 3)
		{
			if (valueOrDefault != 5)
			{
				if (valueOrDefault != 2)
				{
					return;
				}
				string text = (string)gclass499_0.SelectToken("data.name");
				if (text != null)
				{
					switch (text.Length)
					{
					case 2:
					{
						char c = text[1];
						if (c != 'b')
						{
							if (c != 'c')
							{
								switch (c)
								{
								case 'l':
									if (!(text == "rl"))
									{
										return;
									}
									Class131.smethod_3(gclass499_0);
									return;
								case 'm':
									if (!(text == "rm"))
									{
										return;
									}
									Class138.smethod_1(gclass499_0, new GEnum149?(GEnum149.OsuMania));
									return;
								case 'n':
								case 'o':
								case 'q':
								case 'r':
									break;
								case 'p':
									if (!(text == "pp"))
									{
										return;
									}
									Class134.smethod_6(gclass499_0);
									return;
								case 's':
									if (!(text == "rs"))
									{
										return;
									}
									Class138.smethod_1(gclass499_0, null);
									return;
								case 't':
									if (!(text == "rt"))
									{
										return;
									}
									Class138.smethod_1(gclass499_0, new GEnum149?(GEnum149.Taiko));
									return;
								default:
									return;
								}
							}
							else
							{
								if (!(text == "rc"))
								{
									return;
								}
								Class138.smethod_1(gclass499_0, new GEnum149?(GEnum149.CatchTheBeat));
								return;
							}
						}
						else
						{
							if (!(text == "rb"))
							{
								return;
							}
							Class145.smethod_1(gclass499_0, true);
							return;
						}
						break;
					}
					case 3:
						if (!(text == "top"))
						{
							return;
						}
						Class145.smethod_1(gclass499_0, false);
						return;
					case 4:
						if (!(text == "ping"))
						{
							return;
						}
						Class124.smethod_10(gclass499_0, Class125.smethod_8("nekiosu is running."));
						return;
					case 5:
					case 8:
					case 9:
						break;
					case 6:
						if (!(text == "whatif"))
						{
							return;
						}
						Class134.smethod_8(gclass499_0);
						return;
					case 7:
					{
						char c = text[0];
						if (c != 'b')
						{
							if (c != 'n')
							{
								if (c != 'p')
								{
									return;
								}
								if (!(text == "profile"))
								{
									return;
								}
								Class135.smethod_1(gclass499_0);
								return;
							}
							else
							{
								if (!(text == "nochoke"))
								{
									return;
								}
								Class132.smethod_1(gclass499_0);
								return;
							}
						}
						else
						{
							if (!(text == "builder"))
							{
								return;
							}
							Class141.smethod_1(gclass499_0);
						}
						break;
					}
					case 10:
						if (!(text == "mostplayed"))
						{
							return;
						}
						Class131.smethod_2(gclass499_0);
						return;
					default:
						return;
					}
				}
				return;
			}
		}
		string text2 = (string)gclass499_0.SelectToken("data.custom_id");
		if (text2 != null && text2.StartsWith("pg:", StringComparison.Ordinal))
		{
			Class129.smethod_3(gclass499_0, text2);
			return;
		}
		if (text2 != null && text2.StartsWith("eb:", StringComparison.Ordinal))
		{
			Class141.smethod_14(gclass499_0, text2);
		}
	}

	// Token: 0x06004609 RID: 17929 RVA: 0x00031C7D File Offset: 0x0002FE7D
	internal static GClass499 smethod_8(string string_0)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 4;
		string key = "data";
		GClass499 gclass2 = new GClass499();
		gclass2["content"] = string_0;
		gclass[key] = gclass2;
		return gclass;
	}

	// Token: 0x0600460A RID: 17930 RVA: 0x001C4D5C File Offset: 0x001C2F5C
	internal static GClass499 smethod_9(string string_0)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 4;
		string key = "data";
		GClass499 gclass2 = new GClass499();
		gclass2["content"] = string_0;
		gclass2["flags"] = 64;
		gclass[key] = gclass2;
		return gclass;
	}

	// Token: 0x0400333D RID: 13117
	private const int int_0 = 2;

	// Token: 0x0400333E RID: 13118
	private const int int_1 = 3;

	// Token: 0x0400333F RID: 13119
	private const int int_2 = 5;

	// Token: 0x04003340 RID: 13120
	private const int int_3 = 4;

	// Token: 0x04003341 RID: 13121
	private const int int_4 = 64;
}
