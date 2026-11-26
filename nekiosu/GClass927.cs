using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Token: 0x02000666 RID: 1638
[Attribute2]
public static class GClass927
{
	// Token: 0x060031A7 RID: 12711 RVA: 0x001432F0 File Offset: 0x001414F0
	public static byte[] smethod_0(GClass934 gclass934_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{\"online_id\":-1,\"mods\":[");
		stringBuilder.Append(string.Join(",", GClass927.smethod_5(gclass934_0)));
		stringBuilder.Append("],\"statistics\":{");
		stringBuilder.Append(string.Join(",", GClass927.smethod_6(gclass934_0)));
		stringBuilder.Append("},\"maximum_statistics\":{");
		stringBuilder.Append(string.Join(",", GClass927.smethod_7(gclass934_0)));
		stringBuilder.Append("},\"client_version\":\"nekiosu\"");
		string text = GClass927.smethod_8(gclass934_0);
		if (text != null)
		{
			stringBuilder.Append(",\"rank\":\"").Append(text).Append('"');
		}
		if (gclass934_0.bool_8)
		{
			stringBuilder.Append(",\"nekiosu_practice_start\":").Append(gclass934_0.nullable_0.GetValueOrDefault(-1).ToString(CultureInfo.InvariantCulture));
			if (gclass934_0.nullable_1 != null)
			{
				stringBuilder.Append(",\"nekiosu_practice_end\":").Append(gclass934_0.nullable_1.Value.ToString(CultureInfo.InvariantCulture));
			}
		}
		if (gclass934_0.float_0 != 0f)
		{
			stringBuilder.Append(",\"nekiosu_pitch\":").Append(gclass934_0.float_0.ToString(CultureInfo.InvariantCulture));
		}
		stringBuilder.Append(",\"user_id\":1,\"pauses\":[]}");
		return GClass286.Compress(new ASCIIEncoding().GetBytes(stringBuilder.ToString()));
	}

	// Token: 0x060031A8 RID: 12712 RVA: 0x00143454 File Offset: 0x00141654
	public static void smethod_1(byte[] byte_0, GClass934 gclass934_0)
	{
		if (byte_0 != null && byte_0.Length != 0)
		{
			try
			{
				GClass499 gclass = GClass499.Parse(new ASCIIEncoding().GetString(GClass286.Decompress(byte_0)));
				GClass501 gclass2 = gclass["nekiosu_pitch"] as GClass501;
				if (gclass2 != null && gclass2.Value != null)
				{
					gclass934_0.float_0 = Convert.ToSingle(gclass2.Value, CultureInfo.InvariantCulture);
				}
				GClass501 gclass3 = gclass["nekiosu_practice_start"] as GClass501;
				if (gclass3 != null && gclass3.Value != null)
				{
					int num = Convert.ToInt32(gclass3.Value, CultureInfo.InvariantCulture);
					gclass934_0.bool_8 = true;
					gclass934_0.nullable_0 = ((num >= 0) ? new int?(num) : null);
					GClass501 gclass4 = gclass["nekiosu_practice_end"] as GClass501;
					if (gclass4 != null && gclass4.Value != null)
					{
						gclass934_0.nullable_1 = new int?(Convert.ToInt32(gclass4.Value, CultureInfo.InvariantCulture));
					}
				}
				GClass497 gclass5 = gclass["mods"] as GClass497;
				if (gclass5 != null)
				{
					bool flag = false;
					foreach (GClass495 gclass6 in gclass5)
					{
						if ((string)gclass6["acronym"] == "CL")
						{
							GClass499 gclass7 = gclass6["settings"] as GClass499;
							if (gclass7 == null)
							{
								goto IL_183;
							}
							GClass501 gclass8 = gclass7["classic_note_lock"] as GClass501;
							if (gclass8 == null)
							{
								goto IL_183;
							}
							object value = gclass8.Value;
							bool flag2;
							int num2;
							if (value is bool)
							{
								flag2 = (bool)value;
								num2 = 1;
							}
							else
							{
								num2 = 0;
							}
							bool flag3 = num2 == 0;
							IL_184:
							flag = (flag3 || flag2);
							continue;
							IL_183:
							flag3 = true;
							goto IL_184;
						}
					}
					gclass934_0.bool_6 = (gclass934_0.genum149_0 == GEnum149.Osu && !flag);
					foreach (GClass495 gclass9 in gclass5)
					{
						if ((string)gclass9["acronym"] == "HD")
						{
							GClass499 gclass10 = gclass9["settings"] as GClass499;
							if (gclass10 != null)
							{
								GClass501 gclass11 = gclass10["only_fade_approach_circles"] as GClass501;
								if (gclass11 != null)
								{
									object value = gclass11.Value;
									if (value is bool)
									{
										bool flag4 = (bool)value;
										gclass934_0.bool_7 = (gclass934_0.genum149_0 == GEnum149.Osu && flag4);
									}
								}
							}
						}
					}
					GClass927.smethod_2(gclass5, gclass934_0);
					foreach (GClass495 gclass12 in gclass5)
					{
						string text = (string)gclass12["acronym"];
						if (!(text == "DT") && !(text == "NC") && !(text == "HT") && !(text == "DC"))
						{
							if (!(text != "DA"))
							{
								Dictionary<GEnum170, float> dictionary = new Dictionary<GEnum170, float>();
								GClass495 gclass13 = gclass12["settings"];
								bool bool_ = false;
								if (gclass13 is GClass499)
								{
									foreach (KeyValuePair<GEnum170, string> keyValuePair in GClass927.keyValuePair_1)
									{
										GClass501 gclass14 = gclass13[keyValuePair.Value] as GClass501;
										if (gclass14 != null && gclass14.Value != null)
										{
											dictionary[keyValuePair.Key] = Convert.ToSingle(gclass14.Value, CultureInfo.InvariantCulture);
										}
									}
									GClass501 gclass15 = gclass13["extended_limits"] as GClass501;
									bool flag5;
									bool flag6;
									if (gclass15 != null)
									{
										object value = gclass15.Value;
										if (value is bool)
										{
											flag5 = (bool)value;
											flag6 = true;
										}
										else
										{
											flag6 = false;
										}
									}
									else
									{
										flag6 = false;
									}
									bool_ = (flag6 && flag5);
								}
								gclass934_0.gclass1118_0 = new GClass1118(dictionary, bool_);
							}
						}
						else
						{
							GClass927.smethod_4(gclass12["settings"], text, gclass934_0);
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return;
		}
	}

	// Token: 0x060031A9 RID: 12713 RVA: 0x001438BC File Offset: 0x00141ABC
	private static void smethod_2(GClass497 gclass497_0, GClass934 gclass934_0)
	{
		if (gclass934_0.genum149_0 != GEnum149.Taiko)
		{
			if (gclass934_0.genum149_0 != GEnum149.CatchTheBeat)
			{
				if (gclass934_0.genum149_0 != GEnum149.Osu)
				{
					return;
				}
				GEnum168? nullable_ = null;
				GEnum169 genum169_ = GEnum169.None;
				GClass1115 gclass1115_ = null;
				foreach (GClass495 gclass in gclass497_0)
				{
					string a = (string)gclass["acronym"];
					if (!(a == "MR"))
					{
						if (!(a == "RD"))
						{
							if (!(a == "AL"))
							{
								if (a == "SG")
								{
									genum169_ = GEnum169.SingleTap;
								}
							}
							else
							{
								genum169_ = GEnum169.Alternate;
							}
						}
						else
						{
							GClass499 gclass2 = gclass["settings"] as GClass499;
							if (gclass2 != null)
							{
								GClass501 gclass3 = gclass2["seed"] as GClass501;
								if (gclass3 != null && gclass3.Value != null)
								{
									float float_ = 7f;
									GClass501 gclass4 = gclass2["angle_sharpness"] as GClass501;
									if (gclass4 != null && gclass4.Value != null)
									{
										float_ = Convert.ToSingle(gclass4.Value, CultureInfo.InvariantCulture);
									}
									gclass1115_ = new GClass1115(Convert.ToInt32(gclass3.Value, CultureInfo.InvariantCulture), float_, 100);
								}
							}
						}
					}
					else
					{
						nullable_ = new GEnum168?(GEnum168.Horizontal);
						GClass499 gclass5 = gclass["settings"] as GClass499;
						if (gclass5 != null)
						{
							GClass501 gclass6 = gclass5["reflection"] as GClass501;
							if (gclass6 != null && gclass6.Value != null)
							{
								string a2 = Convert.ToString(gclass6.Value, CultureInfo.InvariantCulture);
								if (!(a2 == "1") && !string.Equals(a2, "Vertical", StringComparison.OrdinalIgnoreCase))
								{
									if (a2 == "2" || string.Equals(a2, "Both", StringComparison.OrdinalIgnoreCase))
									{
										nullable_ = new GEnum168?(GEnum168.Both);
									}
								}
								else
								{
									nullable_ = new GEnum168?(GEnum168.Vertical);
								}
							}
						}
					}
				}
				GClass1116 gclass7 = new GClass1116(nullable_, genum169_, gclass1115_);
				gclass934_0.gclass1116_0 = (gclass7.IsEmpty ? null : gclass7);
				return;
			}
		}
		GClass927.smethod_3(gclass497_0, gclass934_0);
	}

	// Token: 0x060031AA RID: 12714 RVA: 0x00143AFC File Offset: 0x00141CFC
	private static void smethod_3(GClass497 gclass497_0, GClass934 gclass934_0)
	{
		bool flag = gclass934_0.genum149_0 == GEnum149.Taiko;
		GEnum168? nullable_ = null;
		GClass1115 gclass1115_ = null;
		foreach (GClass495 gclass in gclass497_0)
		{
			string a = (string)gclass["acronym"];
			if (!(a == "SW"))
			{
				if (!(a == "MR"))
				{
					if ((a == "RD" || a == "NRD") && (string)gclass["acronym"] == "RD" == flag)
					{
						GClass499 gclass2 = gclass["settings"] as GClass499;
						if (gclass2 != null)
						{
							GClass501 gclass3 = gclass2["seed"] as GClass501;
							if (gclass3 != null && gclass3.Value != null)
							{
								int int_ = 100;
								GClass501 gclass4 = gclass2["nekiosu_randomness"] as GClass501;
								if (gclass4 != null && gclass4.Value != null)
								{
									int_ = Convert.ToInt32(gclass4.Value, CultureInfo.InvariantCulture);
								}
								gclass1115_ = new GClass1115(Convert.ToInt32(gclass3.Value, CultureInfo.InvariantCulture), 7f, int_);
							}
						}
					}
				}
				else if (!flag)
				{
					nullable_ = new GEnum168?(GEnum168.Horizontal);
				}
			}
			else if (flag)
			{
				nullable_ = new GEnum168?(GEnum168.Horizontal);
			}
		}
		GClass1116 gclass5 = new GClass1116(nullable_, GEnum169.None, gclass1115_);
		gclass934_0.gclass1116_0 = (gclass5.IsEmpty ? null : gclass5);
	}

	// Token: 0x060031AB RID: 12715 RVA: 0x00143CA4 File Offset: 0x00141EA4
	private static void smethod_4(GClass495 gclass495_0, string string_2, GClass934 gclass934_0)
	{
		double num = (string_2 == "DT" || string_2 == "NC") ? 1.5 : 0.75;
		double num2 = num;
		bool flag = string_2 == "DC";
		if (gclass495_0 is GClass499)
		{
			GClass501 gclass = gclass495_0["speed_change"] as GClass501;
			if (gclass != null && gclass.Value != null)
			{
				num2 = Convert.ToDouble(gclass.Value, CultureInfo.InvariantCulture);
			}
			GClass501 gclass2 = gclass495_0["adjust_pitch"] as GClass501;
			if (gclass2 != null)
			{
				object value = gclass2.Value;
				if (value is bool)
				{
					flag = (bool)value;
				}
			}
		}
		if (Math.Abs(num2 - num) > 0.005 || (flag && string_2 != "NC"))
		{
			gclass934_0.gclass1123_0 = new GClass1123(num2, flag && string_2 != "NC");
		}
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x00143D98 File Offset: 0x00141F98
	private static List<string> smethod_5(GClass934 gclass934_0)
	{
		GEnum148 genum = gclass934_0.gclass615_0;
		if ((genum & GEnum148.Nightcore) != GEnum148.None)
		{
			genum &= ~GEnum148.DoubleTime;
		}
		if ((genum & GEnum148.Perfect) != GEnum148.None)
		{
			genum &= ~GEnum148.SuddenDeath;
		}
		if ((genum & GEnum148.Cinema) != GEnum148.None)
		{
			genum &= ~GEnum148.Autoplay;
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<GEnum148, string> keyValuePair in GClass927.keyValuePair_0)
		{
			if ((genum & keyValuePair.Key) != GEnum148.None)
			{
				if ((keyValuePair.Key & (GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Nightcore)) > GEnum148.None && gclass934_0.gclass1123_0 != null)
				{
					string text = "\"speed_change\":" + gclass934_0.gclass1123_0.Rate.ToString("0.0#", CultureInfo.InvariantCulture);
					if (gclass934_0.gclass1123_0.AdjustPitch && keyValuePair.Key != GEnum148.Nightcore)
					{
						text += ",\"adjust_pitch\":true";
					}
					list.Add(string.Concat(new string[]
					{
						"{\"acronym\":\"",
						keyValuePair.Value,
						"\",\"settings\":{",
						text,
						"}}"
					}));
				}
				else if (keyValuePair.Key == GEnum148.Hidden && gclass934_0.bool_7)
				{
					list.Add("{\"acronym\":\"HD\",\"settings\":{\"only_fade_approach_circles\":true}}");
				}
				else
				{
					list.Add("{\"acronym\":\"" + keyValuePair.Value + "\"}");
				}
			}
		}
		if (gclass934_0.gclass1118_0 != null)
		{
			List<string> list2 = new List<string>();
			foreach (KeyValuePair<GEnum170, string> keyValuePair2 in GClass927.keyValuePair_1)
			{
				float? num = gclass934_0.gclass1118_0.Get(keyValuePair2.Key);
				if (num != null)
				{
					list2.Add("\"" + keyValuePair2.Value + "\":" + num.Value.ToString("0.0#", CultureInfo.InvariantCulture));
				}
			}
			if (gclass934_0.gclass1118_0.ExtendedLimits)
			{
				list2.Add("\"extended_limits\":true");
			}
			list.Add("{\"acronym\":\"DA\",\"settings\":{" + string.Join(",", list2) + "}}");
		}
		if (gclass934_0.gclass1116_0 != null && gclass934_0.genum149_0 == GEnum149.Osu)
		{
			if (gclass934_0.gclass1116_0.nullable_0 != null)
			{
				list.Add((gclass934_0.gclass1116_0.nullable_0.Value == GEnum168.Horizontal) ? "{\"acronym\":\"MR\"}" : ("{\"acronym\":\"MR\",\"settings\":{\"reflection\":" + ((int)gclass934_0.gclass1116_0.nullable_0.Value).ToString(CultureInfo.InvariantCulture) + "}}"));
			}
			if (gclass934_0.gclass1116_0.gclass1115_0 != null)
			{
				string text2 = "\"seed\":" + gclass934_0.gclass1116_0.gclass1115_0.int_0.ToString(CultureInfo.InvariantCulture);
				if (!gclass934_0.gclass1116_0.gclass1115_0.HasDefaultSharpness)
				{
					text2 = text2 + ",\"angle_sharpness\":" + gclass934_0.gclass1116_0.gclass1115_0.float_3.ToString("0.0", CultureInfo.InvariantCulture);
				}
				list.Add("{\"acronym\":\"RD\",\"settings\":{" + text2 + "}}");
			}
			if (gclass934_0.gclass1116_0.genum169_1 == GEnum169.Alternate)
			{
				list.Add("{\"acronym\":\"AL\"}");
			}
			else if (gclass934_0.gclass1116_0.genum169_1 == GEnum169.SingleTap)
			{
				list.Add("{\"acronym\":\"SG\"}");
			}
		}
		else if (gclass934_0.gclass1116_0 != null && gclass934_0.genum149_0 == GEnum149.Taiko)
		{
			if (gclass934_0.gclass1116_0.nullable_0 != null)
			{
				list.Add("{\"acronym\":\"SW\"}");
			}
			if (gclass934_0.gclass1116_0.gclass1115_0 != null)
			{
				string text3 = "\"seed\":" + gclass934_0.gclass1116_0.gclass1115_0.int_0.ToString(CultureInfo.InvariantCulture);
				if (!gclass934_0.gclass1116_0.gclass1115_0.HasDefaultStrength)
				{
					text3 = text3 + ",\"nekiosu_randomness\":" + gclass934_0.gclass1116_0.gclass1115_0.int_4.ToString(CultureInfo.InvariantCulture);
				}
				list.Add("{\"acronym\":\"RD\",\"settings\":{" + text3 + "}}");
			}
		}
		else if (gclass934_0.gclass1116_0 != null && gclass934_0.genum149_0 == GEnum149.CatchTheBeat)
		{
			if (gclass934_0.gclass1116_0.nullable_0 != null)
			{
				list.Add("{\"acronym\":\"MR\"}");
			}
			if (gclass934_0.gclass1116_0.gclass1115_0 != null)
			{
				string text4 = "\"seed\":" + gclass934_0.gclass1116_0.gclass1115_0.int_0.ToString(CultureInfo.InvariantCulture);
				if (!gclass934_0.gclass1116_0.gclass1115_0.HasDefaultStrength)
				{
					text4 = text4 + ",\"nekiosu_randomness\":" + gclass934_0.gclass1116_0.gclass1115_0.int_4.ToString(CultureInfo.InvariantCulture);
				}
				list.Add("{\"acronym\":\"NRD\",\"settings\":{" + text4 + "}}");
			}
		}
		list.Add(gclass934_0.bool_6 ? "{\"acronym\":\"CL\",\"settings\":{\"classic_note_lock\":false}}" : "{\"acronym\":\"CL\"}");
		return list;
	}

	// Token: 0x060031AD RID: 12717 RVA: 0x001442A4 File Offset: 0x001424A4
	private static List<string> smethod_6(GClass934 gclass934_0)
	{
		List<string> statistics = new List<string>();
		Action<string, int> action = delegate(string string_0, int int_0)
		{
			if (int_0 != 0)
			{
				statistics.Add("\"" + string_0 + "\":" + int_0.ToString(CultureInfo.InvariantCulture));
			}
		};
		switch (gclass934_0.genum149_0)
		{
		case GEnum149.Taiko:
			action("great", (int)gclass934_0.ushort_1);
			action("ok", (int)gclass934_0.ushort_0);
			break;
		case GEnum149.CatchTheBeat:
			action("great", (int)gclass934_0.ushort_1);
			action("large_tick_hit", (int)gclass934_0.ushort_0);
			action("small_tick_hit", (int)gclass934_0.ushort_2);
			action("small_tick_miss", (int)gclass934_0.ushort_4);
			break;
		case GEnum149.OsuMania:
			action("perfect", (int)gclass934_0.ushort_3);
			action("great", (int)gclass934_0.ushort_1);
			action("good", (int)gclass934_0.ushort_4);
			action("ok", (int)gclass934_0.ushort_0);
			action("meh", (int)gclass934_0.ushort_2);
			break;
		default:
			action("great", (int)gclass934_0.ushort_1);
			action("ok", (int)gclass934_0.ushort_0);
			action("meh", (int)gclass934_0.ushort_2);
			break;
		}
		action("miss", (int)gclass934_0.ushort_5);
		return statistics;
	}

	// Token: 0x060031AE RID: 12718 RVA: 0x001443FC File Offset: 0x001425FC
	private static List<string> smethod_7(GClass934 gclass934_0)
	{
		List<string> list = new List<string>();
		if (gclass934_0.genum149_0 == GEnum149.Osu && gclass934_0.int_1 > 0 && gclass934_0.int_2 > 0)
		{
			int int_ = gclass934_0.int_2;
			list.Add("\"great\":" + int_.ToString(CultureInfo.InvariantCulture));
			if (gclass934_0.int_1 > int_)
			{
				list.Add("\"legacy_combo_increase\":" + (gclass934_0.int_1 - int_).ToString(CultureInfo.InvariantCulture));
			}
			return list;
		}
		return list;
	}

	// Token: 0x060031AF RID: 12719 RVA: 0x00144480 File Offset: 0x00142680
	private static string smethod_8(GClass934 gclass934_0)
	{
		if (!gclass934_0.bool_1)
		{
			return "F";
		}
		string result;
		try
		{
			GEnum146 genum = gclass934_0.CalculateGrade();
			result = ((genum == GEnum146.N) ? null : genum.ToString());
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x0400249F RID: 9375
	public const int int_0 = 30000001;

	// Token: 0x040024A0 RID: 9376
	private static readonly KeyValuePair<GEnum148, string>[] keyValuePair_0 = new KeyValuePair<GEnum148, string>[]
	{
		new KeyValuePair<GEnum148, string>(GEnum148.NoFail, "NF"),
		new KeyValuePair<GEnum148, string>(GEnum148.Easy, "EZ"),
		new KeyValuePair<GEnum148, string>(GEnum148.TouchDevice, "TD"),
		new KeyValuePair<GEnum148, string>(GEnum148.Hidden, "HD"),
		new KeyValuePair<GEnum148, string>(GEnum148.HardRock, "HR"),
		new KeyValuePair<GEnum148, string>(GEnum148.SuddenDeath, "SD"),
		new KeyValuePair<GEnum148, string>(GEnum148.DoubleTime, "DT"),
		new KeyValuePair<GEnum148, string>(GEnum148.Relax, "RX"),
		new KeyValuePair<GEnum148, string>(GEnum148.HalfTime, "HT"),
		new KeyValuePair<GEnum148, string>(GEnum148.Nightcore, "NC"),
		new KeyValuePair<GEnum148, string>(GEnum148.Flashlight, "FL"),
		new KeyValuePair<GEnum148, string>(GEnum148.Autoplay, "AT"),
		new KeyValuePair<GEnum148, string>(GEnum148.SpunOut, "SO"),
		new KeyValuePair<GEnum148, string>(GEnum148.Relax2, "AP"),
		new KeyValuePair<GEnum148, string>(GEnum148.Perfect, "PF"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key1, "1K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key2, "2K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key3, "3K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key4, "4K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key5, "5K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key6, "6K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key7, "7K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key8, "8K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key9, "9K"),
		new KeyValuePair<GEnum148, string>(GEnum148.KeyCoop, "DS"),
		new KeyValuePair<GEnum148, string>(GEnum148.FadeIn, "FI"),
		new KeyValuePair<GEnum148, string>(GEnum148.Random, "RD"),
		new KeyValuePair<GEnum148, string>(GEnum148.Cinema, "CN"),
		new KeyValuePair<GEnum148, string>(GEnum148.Target, "TP"),
		new KeyValuePair<GEnum148, string>(GEnum148.ScoreV2, "SV2"),
		new KeyValuePair<GEnum148, string>(GEnum148.Mirror, "MR")
	};

	// Token: 0x040024A1 RID: 9377
	private static readonly KeyValuePair<GEnum170, string>[] keyValuePair_1 = new KeyValuePair<GEnum170, string>[]
	{
		new KeyValuePair<GEnum170, string>(GEnum170.CircleSize, "circle_size"),
		new KeyValuePair<GEnum170, string>(GEnum170.DrainRate, "drain_rate"),
		new KeyValuePair<GEnum170, string>(GEnum170.OverallDifficulty, "overall_difficulty"),
		new KeyValuePair<GEnum170, string>(GEnum170.ApproachRate, "approach_rate")
	};

	// Token: 0x040024A2 RID: 9378
	private const string string_0 = "nekiosu_randomness";

	// Token: 0x040024A3 RID: 9379
	private const string string_1 = "NRD";
}
