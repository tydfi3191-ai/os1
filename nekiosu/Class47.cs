using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

// Token: 0x0200053C RID: 1340
[Attribute2]
internal static class Class47
{
	// Token: 0x17000262 RID: 610
	// (get) Token: 0x06002939 RID: 10553 RVA: 0x0001FB04 File Offset: 0x0001DD04
	private static GEnum149 Mode
	{
		get
		{
			return GClass567.smethod_0();
		}
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x0600293A RID: 10554 RVA: 0x0001FB0B File Offset: 0x0001DD0B
	private static string FilePath
	{
		get
		{
			return GClass515.smethod_1(Class47.smethod_0(Class47.Mode));
		}
	}

	// Token: 0x0600293B RID: 10555 RVA: 0x0001FB1C File Offset: 0x0001DD1C
	private static string smethod_0(GEnum149 genum149_1)
	{
		switch (genum149_1)
		{
		case GEnum149.Taiko:
			return "nekiosu.hud.taiko.ini";
		case GEnum149.CatchTheBeat:
			return "nekiosu.hud.catch.ini";
		case GEnum149.OsuMania:
			return "nekiosu.hud.mania.ini";
		default:
			return "nekiosu.hud.ini";
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x0600293C RID: 10556 RVA: 0x0001FB49 File Offset: 0x0001DD49
	private static Dictionary<string, Class47.Class48> Entries
	{
		get
		{
			if (Class47.dictionary_0 == null || Class47.genum149_0 != Class47.Mode)
			{
				Class47.genum149_0 = Class47.Mode;
				Class47.dictionary_0 = Class47.smethod_5();
			}
			return Class47.dictionary_0;
		}
	}

	// Token: 0x0600293D RID: 10557 RVA: 0x000F4B88 File Offset: 0x000F2D88
	internal static void Apply(Class49 class49_0)
	{
		Class47.Class48 @class;
		if (!Class47.Entries.TryGetValue(class49_0.string_0, out @class))
		{
			return;
		}
		class49_0.enum4_1 = @class.enum4_0;
		class49_0.gstruct84_1 = @class.gstruct84_0;
		class49_0.float_0 = @class.float_0;
		class49_0.bool_1 = @class.bool_0;
		class49_0.enum6_0 = @class.enum6_0;
		class49_0.bool_2 = @class.bool_1;
		class49_0.enum5_0 = @class.enum5_0;
		class49_0.float_1 = @class.float_1;
		class49_0.bool_3 = @class.bool_2;
		class49_0.bool_4 = @class.bool_3;
		class49_0.float_2 = @class.float_2;
		class49_0.gstruct88_0 = @class.gstruct88_0;
		class49_0.int_0 = @class.int_0;
		class49_0.dictionary_0.Clear();
		foreach (KeyValuePair<string, string> keyValuePair in @class.dictionary_0)
		{
			class49_0.dictionary_0[keyValuePair.Key] = keyValuePair.Value;
		}
	}

	// Token: 0x0600293E RID: 10558 RVA: 0x000F4CAC File Offset: 0x000F2EAC
	internal static void smethod_1(Class49 class49_0)
	{
		if (class49_0.IsDefault && !class49_0.IsExtraInstance)
		{
			Class47.Entries.Remove(class49_0.string_0);
			return;
		}
		Class47.Class48 @class = new Class47.Class48
		{
			string_0 = class49_0.string_1,
			enum4_0 = class49_0.enum4_1,
			gstruct84_0 = class49_0.gstruct84_1,
			float_0 = class49_0.float_0,
			bool_0 = class49_0.bool_1,
			enum6_0 = class49_0.enum6_0,
			bool_1 = class49_0.bool_2,
			enum5_0 = class49_0.enum5_0,
			float_1 = class49_0.float_1,
			bool_2 = class49_0.bool_3,
			bool_3 = class49_0.bool_4,
			float_2 = class49_0.float_2,
			gstruct88_0 = class49_0.gstruct88_0,
			int_0 = class49_0.int_0
		};
		foreach (KeyValuePair<string, string> keyValuePair in class49_0.dictionary_0)
		{
			@class.dictionary_0[keyValuePair.Key] = keyValuePair.Value;
		}
		Class47.Entries[class49_0.string_0] = @class;
	}

	// Token: 0x0600293F RID: 10559 RVA: 0x0001FB77 File Offset: 0x0001DD77
	internal static void Remove(string string_1)
	{
		Class47.Entries.Remove(string_1);
	}

	// Token: 0x06002940 RID: 10560 RVA: 0x0001FB85 File Offset: 0x0001DD85
	internal static bool smethod_2(string string_1)
	{
		return Class47.Entries.ContainsKey(string_1);
	}

	// Token: 0x06002941 RID: 10561 RVA: 0x000F4DF4 File Offset: 0x000F2FF4
	internal static List<string> smethod_3(string string_1)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Class47.Class48> keyValuePair in Class47.Entries)
		{
			if (string.Equals(keyValuePair.Value.string_0 ?? Class49.smethod_0(keyValuePair.Key), string_1, StringComparison.OrdinalIgnoreCase) && !string.Equals(keyValuePair.Key, string_1, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(keyValuePair.Key);
			}
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	// Token: 0x06002942 RID: 10562 RVA: 0x000F4E94 File Offset: 0x000F3094
	internal static void Save()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<string, Class47.Class48> entries = Class47.Entries;
			stringBuilder.AppendLine("# nekiosu HUD layout. Offsets are in game units (480 high) from the anchor, x to the right and y down.");
			foreach (KeyValuePair<string, Class47.Class48> keyValuePair in entries)
			{
				Class47.Class48 value = keyValuePair.Value;
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("[" + keyValuePair.Key + "]");
				if (!string.Equals(value.string_0 ?? Class49.smethod_0(keyValuePair.Key), keyValuePair.Key, StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.AppendLine("Type = " + value.string_0);
				}
				stringBuilder.AppendLine("Anchor = " + value.enum4_0.ToString());
				stringBuilder.AppendLine("X = " + value.gstruct84_0.X.ToString("0.##", CultureInfo.InvariantCulture));
				stringBuilder.AppendLine("Y = " + value.gstruct84_0.Y.ToString("0.##", CultureInfo.InvariantCulture));
				stringBuilder.AppendLine("Scale = " + value.float_0.ToString("0.###", CultureInfo.InvariantCulture));
				stringBuilder.AppendLine("Visible = " + (value.bool_0 ? "1" : "0"));
				if (value.enum5_0 != Enum5.Default)
				{
					stringBuilder.AppendLine("Origin = " + value.enum5_0.ToString());
				}
				if (value.float_1 != 0f)
				{
					stringBuilder.AppendLine("Rotation = " + value.float_1.ToString("0.##", CultureInfo.InvariantCulture));
				}
				if (value.bool_2)
				{
					stringBuilder.AppendLine("FlipX = 1");
				}
				if (value.bool_3)
				{
					stringBuilder.AppendLine("FlipY = 1");
				}
				if (value.float_2 != 1f)
				{
					stringBuilder.AppendLine("Opacity = " + value.float_2.ToString("0.###", CultureInfo.InvariantCulture));
				}
				if (value.gstruct88_0 != GStruct88.White)
				{
					stringBuilder.AppendLine("Colour = " + Class50.smethod_4(value.gstruct88_0));
				}
				if (value.int_0 != 0)
				{
					stringBuilder.AppendLine("Order = " + value.int_0.ToString(CultureInfo.InvariantCulture));
				}
				if (value.bool_1)
				{
					stringBuilder.AppendLine("FixedAnchor = 1");
				}
				if (value.enum6_0 != Enum6.Follow)
				{
					stringBuilder.AppendLine("WithoutInterface = " + value.enum6_0.ToString());
				}
				foreach (KeyValuePair<string, string> keyValuePair2 in value.dictionary_0)
				{
					stringBuilder.AppendLine("Setting." + keyValuePair2.Key + " = " + (keyValuePair2.Value ?? string.Empty).Replace("\r", " ").Replace("\n", " "));
				}
			}
			File.WriteAllText(Class47.FilePath, stringBuilder.ToString(), new UTF8Encoding(false));
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving the HUD layout", GEnum206.Runtime);
		}
	}

	// Token: 0x06002943 RID: 10563 RVA: 0x0001FB92 File Offset: 0x0001DD92
	internal static void smethod_4()
	{
		Class47.dictionary_0 = null;
	}

	// Token: 0x06002944 RID: 10564 RVA: 0x000F5250 File Offset: 0x000F3450
	private static Dictionary<string, Class47.Class48> smethod_5()
	{
		Dictionary<string, Class47.Class48> dictionary = new Dictionary<string, Class47.Class48>(StringComparer.OrdinalIgnoreCase);
		try
		{
			string path = File.Exists(Class47.FilePath) ? Class47.FilePath : GClass515.smethod_1(Class47.smethod_0(GEnum149.Osu));
			if (!File.Exists(path))
			{
				return dictionary;
			}
			Class47.Class48 @class = null;
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length != 0 && !text.StartsWith("#", StringComparison.Ordinal))
				{
					if (text.StartsWith("[", StringComparison.Ordinal) && text.EndsWith("]", StringComparison.Ordinal))
					{
						string text2 = text.Substring(1, text.Length - 2).Trim();
						@class = new Class47.Class48
						{
							enum4_0 = Enum4.TopLeft,
							string_0 = Class49.smethod_0(text2)
						};
						dictionary[text2] = @class;
					}
					else
					{
						int num = text.IndexOf('=');
						if (@class != null && num >= 0)
						{
							string text3 = text.Substring(0, num).Trim();
							string text4 = text.Substring(num + 1).Trim();
							if (text3.StartsWith("Setting.", StringComparison.OrdinalIgnoreCase))
							{
								@class.dictionary_0[text3.Substring("Setting.".Length)] = text4;
							}
							else
							{
								float num2;
								float.TryParse(text4, NumberStyles.Float, CultureInfo.InvariantCulture, out num2);
								bool flag = text4 == "1" || text4.Equals("true", StringComparison.OrdinalIgnoreCase);
								string text5 = text3.ToLowerInvariant();
								if (text5 != null)
								{
									int length = text5.Length;
									switch (length)
									{
									case 1:
									{
										char c = text5[0];
										if (c == 'x')
										{
											@class.gstruct84_0.X = num2;
											goto IL_4EC;
										}
										if (c != 'y')
										{
											goto IL_4EC;
										}
										@class.gstruct84_0.Y = num2;
										goto IL_4EC;
									}
									case 2:
									case 3:
									case 9:
									case 10:
										goto IL_4EC;
									case 4:
										if (text5 == "type" && text4.Length > 0)
										{
											@class.string_0 = text4;
											goto IL_4EC;
										}
										goto IL_4EC;
									case 5:
									{
										char c = text5[0];
										if (c <= 'f')
										{
											if (c != 'c')
											{
												if (c != 'f')
												{
													goto IL_4EC;
												}
												if (text5 == "flipx")
												{
													@class.bool_2 = flag;
													goto IL_4EC;
												}
												if (text5 == "flipy")
												{
													@class.bool_3 = flag;
													goto IL_4EC;
												}
												goto IL_4EC;
											}
											else if (!(text5 == "color"))
											{
												goto IL_4EC;
											}
										}
										else if (c != 'o')
										{
											if (c != 's')
											{
												goto IL_4EC;
											}
											if (text5 == "scale")
											{
												@class.float_0 = ((num2 > 0.05f) ? Math.Min(num2, 10f) : 1f);
												goto IL_4EC;
											}
											goto IL_4EC;
										}
										else
										{
											if (text5 == "order")
											{
												@class.int_0 = (int)num2;
												goto IL_4EC;
											}
											goto IL_4EC;
										}
										break;
									}
									case 6:
									{
										char c = text5[0];
										if (c != 'a')
										{
											if (c != 'c')
											{
												if (c != 'o')
												{
													goto IL_4EC;
												}
												Enum5 @enum;
												if (text5 == "origin" && Enum.TryParse<Enum5>(text4, true, out @enum) && Enum.IsDefined(typeof(Enum5), @enum))
												{
													@class.enum5_0 = @enum;
													goto IL_4EC;
												}
												goto IL_4EC;
											}
											else if (!(text5 == "colour"))
											{
												goto IL_4EC;
											}
										}
										else
										{
											Enum4 enum2;
											if (text5 == "anchor" && Enum.TryParse<Enum4>(text4, true, out enum2) && Enum.IsDefined(typeof(Enum4), enum2))
											{
												@class.enum4_0 = enum2;
												goto IL_4EC;
											}
											goto IL_4EC;
										}
										break;
									}
									case 7:
									{
										char c = text5[0];
										if (c != 'o')
										{
											if (c != 'v')
											{
												goto IL_4EC;
											}
											if (text5 == "visible")
											{
												@class.bool_0 = (text4 != "0" && !text4.Equals("false", StringComparison.OrdinalIgnoreCase));
												goto IL_4EC;
											}
											goto IL_4EC;
										}
										else
										{
											if (text5 == "opacity")
											{
												@class.float_2 = Math.Max(0f, Math.Min(1f, num2));
												goto IL_4EC;
											}
											goto IL_4EC;
										}
										break;
									}
									case 8:
										if (text5 == "rotation")
										{
											@class.float_1 = Class49.smethod_15(num2);
											goto IL_4EC;
										}
										goto IL_4EC;
									case 11:
										if (text5 == "fixedanchor")
										{
											@class.bool_1 = flag;
											goto IL_4EC;
										}
										goto IL_4EC;
									default:
									{
										if (length != 16)
										{
											goto IL_4EC;
										}
										Enum6 enum3;
										if (text5 == "withoutinterface" && Enum.TryParse<Enum6>(text4, true, out enum3) && Enum.IsDefined(typeof(Enum6), enum3))
										{
											@class.enum6_0 = enum3;
											goto IL_4EC;
										}
										goto IL_4EC;
									}
									}
									GStruct88 gstruct88_;
									if (Class50.smethod_5(text4, out gstruct88_))
									{
										@class.gstruct88_0 = gstruct88_;
									}
								}
							}
						}
					}
				}
				IL_4EC:;
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading the HUD layout", GEnum206.Runtime);
		}
		return dictionary;
	}

	// Token: 0x04001DCB RID: 7627
	private const string string_0 = "Setting.";

	// Token: 0x04001DCC RID: 7628
	private static Dictionary<string, Class47.Class48> dictionary_0;

	// Token: 0x04001DCD RID: 7629
	private static GEnum149 genum149_0;

	// Token: 0x0200053D RID: 1341
	[Attribute2]
	internal sealed class Class48
	{
		// Token: 0x04001DCE RID: 7630
		public string string_0;

		// Token: 0x04001DCF RID: 7631
		public Enum4 enum4_0;

		// Token: 0x04001DD0 RID: 7632
		public GStruct84 gstruct84_0;

		// Token: 0x04001DD1 RID: 7633
		public float float_0 = 1f;

		// Token: 0x04001DD2 RID: 7634
		public bool bool_0 = true;

		// Token: 0x04001DD3 RID: 7635
		public Enum6 enum6_0;

		// Token: 0x04001DD4 RID: 7636
		public bool bool_1;

		// Token: 0x04001DD5 RID: 7637
		public Enum5 enum5_0;

		// Token: 0x04001DD6 RID: 7638
		public float float_1;

		// Token: 0x04001DD7 RID: 7639
		public bool bool_2;

		// Token: 0x04001DD8 RID: 7640
		public bool bool_3;

		// Token: 0x04001DD9 RID: 7641
		public float float_2 = 1f;

		// Token: 0x04001DDA RID: 7642
		public GStruct88 gstruct88_0 = GStruct88.White;

		// Token: 0x04001DDB RID: 7643
		public int int_0;

		// Token: 0x04001DDC RID: 7644
		public readonly Dictionary<string, string> dictionary_0 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}
}
