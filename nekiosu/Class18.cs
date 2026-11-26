using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020004C3 RID: 1219
[Attribute2]
internal static class Class18
{
	// Token: 0x060024FA RID: 9466 RVA: 0x0001D395 File Offset: 0x0001B595
	internal static void Reset()
	{
		Class18.smethod_0();
		GClass1422.smethod_10();
	}

	// Token: 0x060024FB RID: 9467 RVA: 0x000CC6E8 File Offset: 0x000CA8E8
	private static void smethod_0()
	{
		foreach (GClass1380 gclass in Class18.list_0)
		{
			gclass.gclass1380_0 = null;
		}
		Class18.list_0.Clear();
	}

	// Token: 0x060024FC RID: 9468 RVA: 0x0001D3A1 File Offset: 0x0001B5A1
	private static void smethod_1(GClass1051 gclass1051_0)
	{
		string string_ = (!gclass1051_0.method_0() || string.IsNullOrEmpty(gclass1051_0.string_18)) ? null : gclass1051_0.string_18;
		GClass1422.bool_1 = true;
		GClass651.smethod_9(string_, false);
	}

	// Token: 0x060024FD RID: 9469 RVA: 0x000CC744 File Offset: 0x000CA944
	private static int smethod_2()
	{
		Class18.smethod_0();
		List<GClass1380> list = GClass1422.smethod_9();
		list.AddRange(GClass1422.smethod_2());
		foreach (KeyValuePair<string, GClass1380> keyValuePair in GClass1422.smethod_3())
		{
			list.Add(keyValuePair.Value);
		}
		HashSet<GClass1380> hashSet = new HashSet<GClass1380>();
		foreach (GClass1380 gclass in list)
		{
			string text = (gclass != null) ? gclass.string_1 : null;
			if (text != null && hashSet.Add(gclass) && !Class18.smethod_3(text) && (gclass.genum199_0 != (GEnum199)1 || !text.StartsWith("score-", StringComparison.OrdinalIgnoreCase)))
			{
				GClass1380 gclass2 = Class18.smethod_4(text, (GEnum199)7);
				if (gclass2 != null && gclass2 != gclass && gclass2.gclass1380_0 == null)
				{
					gclass.gclass1380_0 = gclass2;
					Class18.list_0.Add(gclass);
				}
			}
		}
		return Class18.list_0.Count;
	}

	// Token: 0x060024FE RID: 9470 RVA: 0x0001D3CE File Offset: 0x0001B5CE
	private static bool smethod_3(string string_0)
	{
		return string_0 != null && string_0.StartsWith("cursor", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x060024FF RID: 9471 RVA: 0x000CC874 File Offset: 0x000CAA74
	private static GClass1380 smethod_4(string string_0, GEnum199 genum199_2)
	{
		if (string_0 == null)
		{
			return null;
		}
		GClass1380 gclass = GClass1422.smethod_1(string_0, genum199_2, null);
		if (gclass != null)
		{
			return gclass;
		}
		int num = string_0.LastIndexOf('-');
		int num2;
		if (num > 0 && int.TryParse(string_0.Substring(num + 1), out num2))
		{
			string text = string_0.Substring(0, num);
			return GClass1422.smethod_1(text + "-0", genum199_2, null) ?? GClass1422.smethod_1(text, genum199_2, null);
		}
		return null;
	}

	// Token: 0x06002500 RID: 9472 RVA: 0x000CC8DC File Offset: 0x000CAADC
	internal static void Apply(GClass567 gclass567_0, bool bool_0)
	{
		GClass1051 gclass = GClass1507.smethod_4();
		GClass1095 objects = (gclass567_0 != null) ? gclass567_0.gclass1095_0 : null;
		if (gclass != null && objects != null)
		{
			try
			{
				gclass.bool_24 = bool_0;
				GClass651.bool_0 = bool_0;
				int num = 0;
				Class18.smethod_0();
				Class18.smethod_1(gclass);
				HashSet<GClass1360> hashSet_ = new HashSet<GClass1360>();
				if (objects.list_3 != null)
				{
					foreach (GClass1056 gclass2 in objects.list_3)
					{
						foreach (GClass1360 gclass1360_ in gclass2.list_1)
						{
							num += Class18.smethod_6(gclass1360_, hashSet_, true);
						}
					}
				}
				foreach (GClass1405 gclass1405_ in new GClass1405[]
				{
					objects.gclass1405_0,
					gclass567_0.gclass1405_4,
					gclass567_0.gclass1405_3
				})
				{
					num += Class18.smethod_5(gclass1405_, hashSet_, true);
				}
				foreach (GClass1405 gclass1405_2 in new GClass1405[]
				{
					gclass567_0.gclass1405_7,
					gclass567_0.gclass1405_8,
					gclass567_0.gclass1405_2,
					gclass567_0.gclass1405_10
				})
				{
					num += Class18.smethod_5(gclass1405_2, hashSet_, false);
				}
				GClass651.dictionary_0.Clear();
				if (gclass.method_0())
				{
					Class18.smethod_8(gclass);
				}
				objects.LoadComboColours(false);
				Class18.smethod_9(objects, gclass);
				GClass651.smethod_11(objects);
				GClass1187.gclass621_0.Schedule(delegate()
				{
					if (objects.list_3 == null)
					{
						return;
					}
					foreach (GClass1056 gclass3 in objects.list_3)
					{
						GClass1058 gclass4 = gclass3 as GClass1058;
						if (gclass4 != null)
						{
							gclass4.method_32();
						}
					}
				}, true);
				GClass651.smethod_12(true);
				int num2 = Class18.smethod_2();
				GClass1479.smethod_4(string.Concat(new string[]
				{
					"Beatmap skin ",
					bool_0 ? "off" : "on",
					" during the play: ",
					num.ToString(),
					" sprite(s) changed, ",
					num2.ToString(),
					" picture(s) redirected."
				}), GEnum206.Runtime, (GEnum245)2);
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "switching the beatmap skin during a play", GEnum206.Runtime);
			}
			return;
		}
	}

	// Token: 0x06002501 RID: 9473 RVA: 0x000CCB6C File Offset: 0x000CAD6C
	private static int smethod_5(GClass1405 gclass1405_0, HashSet<GClass1360> hashSet_0, bool bool_0)
	{
		if (gclass1405_0 == null)
		{
			return 0;
		}
		int num = 0;
		GClass1357[] array = gclass1405_0.list_2.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			GClass1360 gclass = array[i] as GClass1360;
			if (gclass != null)
			{
				num += Class18.smethod_6(gclass, hashSet_0, bool_0);
			}
		}
		return num;
	}

	// Token: 0x06002502 RID: 9474 RVA: 0x000CCBB4 File Offset: 0x000CADB4
	private static int smethod_6(GClass1360 gclass1360_0, HashSet<GClass1360> hashSet_0, bool bool_0)
	{
		if (gclass1360_0 == null || gclass1360_0 is GClass1367 || !hashSet_0.Add(gclass1360_0))
		{
			return 0;
		}
		GClass1362 gclass = gclass1360_0 as GClass1362;
		if (gclass != null)
		{
			GClass1380[] array = gclass.method_53();
			if (array != null && array.Length != 0)
			{
				GClass1380 gclass2 = array[0];
				if (((gclass2 != null) ? gclass2.string_1 : null) != null)
				{
					if (bool_0 || array[0].genum199_0 != (GEnum199)1)
					{
						string string_ = array[0].string_1;
						bool flag;
						GClass1380[] array2 = GClass1422.smethod_4((flag = string_.EndsWith("-0", StringComparison.Ordinal)) ? string_.Substring(0, string_.Length - 2) : ((array.Length <= 1 || !string_.EndsWith("0", StringComparison.Ordinal)) ? string_ : string_.Substring(0, string_.Length - 1)), (GEnum199)7, flag || array.Length == 1);
						if (array2 != null && array2.Length != 0 && !Class18.smethod_7(array, array2))
						{
							gclass.method_54(array2);
							return 1;
						}
						return 0;
					}
				}
			}
			return 0;
		}
		GClass1380 gclass1380_ = gclass1360_0.gclass1380_0;
		if (gclass1380_ != null && gclass1380_.string_1 != null)
		{
			if (bool_0 || gclass1380_.genum199_0 != (GEnum199)1)
			{
				GClass1380 gclass3 = GClass1422.smethod_1(gclass1380_.string_1, (GEnum199)7, null);
				if (gclass3 != null)
				{
					if (gclass3 != gclass1380_)
					{
						gclass1360_0.SetTexture(gclass3);
						return 1;
					}
				}
				return 0;
			}
		}
		return 0;
	}

	// Token: 0x06002503 RID: 9475 RVA: 0x000CCCFC File Offset: 0x000CAEFC
	private static bool smethod_7(GClass1380[] gclass1380_0, GClass1380[] gclass1380_1)
	{
		if (gclass1380_0.Length != gclass1380_1.Length)
		{
			return false;
		}
		for (int i = 0; i < gclass1380_0.Length; i++)
		{
			if (gclass1380_0[i] != gclass1380_1[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002504 RID: 9476 RVA: 0x000CCD30 File Offset: 0x000CAF30
	private static void smethod_8(GClass1051 gclass1051_0)
	{
		string text;
		using (Stream stream = gclass1051_0.method_46(gclass1051_0.string_16))
		{
			if (stream != null)
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					text = streamReader.ReadToEnd();
					goto IL_3D;
				}
			}
			return;
		}
		IL_3D:
		bool flag = false;
		bool flag2 = false;
		string[] array = text.Split(new char[]
		{
			'\n'
		});
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.StartsWith("[", StringComparison.Ordinal))
			{
				flag = text2.Equals("[Colours]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				int num = text2.IndexOf(':');
				if (flag && num > 0)
				{
					string text3 = text2.Substring(0, num).Trim();
					string[] array2 = text2.Substring(num + 1).Split(new char[]
					{
						','
					});
					byte byte_;
					byte byte_2;
					byte byte_3;
					if (array2.Length >= 3 && byte.TryParse(array2[0].Trim(), out byte_) && byte.TryParse(array2[1].Trim(), out byte_2) && byte.TryParse(array2[2].Trim(), out byte_3))
					{
						if (text3.StartsWith("Combo", StringComparison.OrdinalIgnoreCase) && !flag2)
						{
							flag2 = true;
							for (int j = 1; j <= 8; j++)
							{
								GClass651.dictionary_0["Combo" + j.ToString()] = GStruct88.TransparentWhite;
							}
						}
						GClass651.dictionary_0[text3] = new GStruct88(byte_, byte_2, byte_3);
					}
				}
			}
		}
	}

	// Token: 0x06002505 RID: 9477 RVA: 0x000CCED8 File Offset: 0x000CB0D8
	private static void smethod_9(GClass1095 gclass1095_0, GClass1051 gclass1051_0)
	{
		List<GClass1056> list_ = gclass1095_0.list_3;
		int count = gclass1095_0.list_2.Count;
		if (list_ != null && count != 0)
		{
			bool flag = gclass1051_0.method_0();
			int num = 0;
			bool flag2 = false;
			for (int i = 0; i < list_.Count; i++)
			{
				GClass1056 gclass = list_[i];
				int num2 = flag ? gclass.int_4 : 0;
				if (gclass.HasObjectType(GEnum165.Spinner))
				{
					if (gclass1051_0.int_6 <= 8)
					{
						flag2 = true;
					}
					else if (gclass.IsNewCombo())
					{
						num += num2;
						flag2 = true;
					}
				}
				else if (flag2 || (gclass.genum165_0 & GEnum165.NewCombo) > (GEnum165)0 || (i == 0 && !(gclass is GClass1072)))
				{
					num += num2 + 1;
					flag2 = false;
				}
				gclass.SetComboColour(gclass1095_0.list_2[num % count]);
				gclass.int_5 = num % count;
			}
			return;
		}
	}

	// Token: 0x040019F5 RID: 6645
	private const GEnum199 genum199_0 = (GEnum199)7;

	// Token: 0x040019F6 RID: 6646
	private const GEnum199 genum199_1 = (GEnum199)1;

	// Token: 0x040019F7 RID: 6647
	private static readonly List<GClass1380> list_0 = new List<GClass1380>();
}
