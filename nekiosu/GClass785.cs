using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

// Token: 0x02000581 RID: 1409
public sealed class GClass785
{
	// Token: 0x06002BA5 RID: 11173 RVA: 0x0010BBF8 File Offset: 0x00109DF8
	internal GClass785(GClass572 gclass572_1)
	{
		this.gclass572_0 = gclass572_1;
		this.gclass1102_0 = (gclass572_1.gclass1095_0 as GClass1102);
		this.gclass635_0 = gclass572_1.gclass635_0;
		this.dictionary_0 = new Dictionary<string, string>();
		this.dictionary_1 = new Dictionary<string, double>();
		this.dictionary_2 = new Dictionary<string, bool>();
		this.dictionary_3 = new Dictionary<string, bool>();
		this.list_0 = new List<GClass787>();
		this.list_1 = new List<string>();
		this.gclass1067_0 = new GClass1067[10];
	}

	// Token: 0x06002BA6 RID: 11174 RVA: 0x0010BC9C File Offset: 0x00109E9C
	public void Reset()
	{
		this.dictionary_0.Clear();
		this.dictionary_1.Clear();
		this.dictionary_2.Clear();
		this.dictionary_3.Clear();
		this.list_0.Clear();
		this.list_1.Clear();
	}

	// Token: 0x06002BA7 RID: 11175 RVA: 0x0010BCEC File Offset: 0x00109EEC
	internal bool method_0(string string_2, string string_3)
	{
		string_2 = GClass605.smethod_16(string_2);
		this.string_0 = Path.GetDirectoryName(string_2);
		GClass1507.smethod_4().float_1 = 1f;
		try
		{
			FileStream fileStream = new FileStream(string_2, FileMode.Open);
			try
			{
				StreamReader streamReader = new StreamReader(fileStream, Encoding.GetEncoding(string_3));
				try
				{
					while (!streamReader.EndOfStream)
					{
						string text = streamReader.ReadLine();
						if (text.IndexOf('#') >= 0)
						{
							text = text.Substring(1);
							if (text.IndexOf(':') > 0)
							{
								string[] array = text.Split(new char[]
								{
									':'
								});
								if (array.Length == 2)
								{
									array[0] = array[0].Trim();
									array[1] = array[1].Trim();
									if (array[0].Length == 5)
									{
										if (!this.method_6(array))
										{
											this.list_1.Add(text);
											continue;
										}
										continue;
									}
								}
							}
							int num = text.IndexOf(' ');
							if (num > 0)
							{
								string[] array2 = new string[]
								{
									text.Substring(0, num).Trim().ToUpper(),
									text.Substring(num).Trim()
								};
								if (array2[0].StartsWith("BPM") && array2[0].Length == 5)
								{
									string key = array2[0].Substring(3, 2);
									this.dictionary_1.Add(key, double.Parse(array2[1], GClass1187.numberFormatInfo_0));
								}
								else if (array2[0].StartsWith("WAV") && array2[0].Length == 5)
								{
									string key2 = array2[0].Substring(3, 2);
									this.dictionary_0.Add(key2, this.method_2(array2[1]));
								}
								else
								{
									string a = array2[0];
									uint num2 = GClass1546.smethod_0(a);
									if (num2 <= 1448407380U)
									{
										if (num2 <= 572932585U)
										{
											if (num2 != 564828971U)
											{
												if (num2 == 572932585U)
												{
													if (a == "TITLE" && this.bool_3)
													{
														GClass1507.smethod_4().string_3 = array2[1];
														GClass1507.smethod_4().string_4 = array2[1];
													}
												}
											}
											else if (a == "STAGEFILE" && this.bool_2)
											{
												GClass1507.smethod_4().string_7 = array2[1];
												this.method_3(array2[1]);
											}
										}
										else if (num2 != 1256569747U)
										{
											if (num2 == 1448407380U)
											{
												if (a == "LNOBJ")
												{
													this.string_1 = array2[1];
												}
											}
										}
										else if (a == "PLAYLEVEL" && this.bool_3)
										{
											GClass1507.smethod_4().string_21 = "Lv." + array2[1];
										}
									}
									else if (num2 <= 2727826214U)
									{
										if (num2 != 1999365726U)
										{
											if (num2 == 2727826214U)
											{
												if (a == "BPM")
												{
													GClass787 gclass = new GClass787();
													gclass.double_2 = double.Parse(array2[1], GClass1187.numberFormatInfo_0);
													this.list_0.Add(gclass);
												}
											}
										}
										else if (a == "ARTIST" && this.bool_3)
										{
											GClass1507.smethod_4().string_0 = array2[1];
											GClass1507.smethod_4().string_1 = array2[1];
										}
									}
									else if (num2 != 2851012967U)
									{
										if (num2 != 3175681408U)
										{
											if (num2 == 4156219207U)
											{
												if (a == "LNTYPE")
												{
													this.int_0 = int.Parse(array2[1], GClass1187.numberFormatInfo_0);
												}
											}
										}
										else if (a == "PLAYER" && int.Parse(array2[1]) != 1)
										{
											MessageBox.Show("Can not convert 2 player style bms file.");
											return false;
										}
									}
									else if (a == "RANK" && this.bool_3)
									{
										int num3 = int.Parse(array2[1], GClass1187.numberFormatInfo_0);
										GClass1507.smethod_4().float_2 = (float)((byte)Math.Max(4, Math.Min(9, 9 - num3 * 2)));
										GClass1507.smethod_4().float_3 = GClass1507.smethod_4().float_2;
									}
								}
							}
						}
					}
				}
				finally
				{
					((IDisposable)streamReader).Dispose();
				}
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
			this.list_0.Sort();
			this.method_1();
			byte b = (byte)Math.Round((double)GClass1507.smethod_4().float_1);
			if ((b == 6 || b == 8) && !GClass1507.smethod_4().bool_16)
			{
				GClass1507.smethod_4().float_1 = (float)(b - 1);
			}
			this.bool_4 = !GClass1507.smethod_4().bool_16;
			for (int i = 0; i < this.list_1.Count; i++)
			{
				string[] array3 = this.list_1[i].Split(new char[]
				{
					':'
				});
				if (array3.Length == 2)
				{
					array3[0] = array3[0].Trim();
					array3[1] = array3[1].Trim();
					if (array3[0].Length == 5)
					{
						this.method_8(array3);
					}
				}
			}
			for (int j = 0; j < this.gclass1067_0.Length; j++)
			{
				if (this.gclass1067_0[j] != null)
				{
					IL_660:
					throw new Exception("Something wrong with the bms");
				}
			}
			List<GClass1539> list = new List<GClass1539>(this.list_0.Count);
			for (int k = 0; k < this.list_0.Count; k++)
			{
				GClass787 gclass2 = this.list_0[k];
				GClass1539 item = new GClass1539((double)((int)gclass2.double_1), gclass2.bool_0 ? (60000.0 / gclass2.double_2) : -100.0, (GEnum226)(gclass2.double_3 * 4.0), GEnum225.None, GEnum224.Default, 70, gclass2.bool_0, (GEnum227)0);
				list.Add(item);
			}
			GClass1519.smethod_81(list);
			if (!this.bool_0)
			{
				foreach (KeyValuePair<string, bool> keyValuePair in this.dictionary_2)
				{
					this.method_3(keyValuePair.Key);
				}
			}
			if (!this.bool_1)
			{
				using (Dictionary<string, bool>.Enumerator enumerator = this.dictionary_3.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, bool> keyValuePair2 = enumerator.Current;
						this.method_3(keyValuePair2.Key);
					}
					goto IL_66B;
				}
				goto IL_660;
			}
			IL_66B:;
		}
		catch (Exception)
		{
			MessageBox.Show("Convert failed");
			return false;
		}
		return true;
	}

	// Token: 0x06002BA8 RID: 11176 RVA: 0x0010C3F8 File Offset: 0x0010A5F8
	private void method_1()
	{
		GClass787 gclass = this.list_0[0].Clone();
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GClass787 gclass2 = this.list_0[i];
			gclass2.double_1 = ((double)gclass2.int_0 + gclass2.double_0 - ((double)gclass.int_0 + gclass.double_0)) * (240000.0 / gclass.double_2) * gclass.double_3 + gclass.double_1;
			gclass.double_1 = gclass2.double_1;
			gclass.int_0 = gclass2.int_0;
			gclass.double_0 = gclass2.double_0;
			if (gclass2.double_2 != -1.0)
			{
				gclass.double_2 = gclass2.double_2;
			}
			else
			{
				gclass2.double_2 = gclass.double_2;
			}
			if (gclass2.double_3 != gclass.double_3)
			{
				gclass.double_3 = gclass2.double_3;
			}
		}
	}

	// Token: 0x06002BA9 RID: 11177 RVA: 0x0010C4EC File Offset: 0x0010A6EC
	private string method_2(string string_2)
	{
		if (Regex.IsMatch(string_2, "\\.(mp3|wav|ogg)$"))
		{
			return string_2;
		}
		string text = ".ogg";
		for (int i = 0; i < 3; i++)
		{
			if (i != 1)
			{
				if (i == 2)
				{
					text = ".mp3";
				}
			}
			else
			{
				text = ".wav";
			}
			if (File.Exists(this.string_0 + string_2 + text))
			{
				return string_2 + text;
			}
		}
		return string.Empty;
	}

	// Token: 0x06002BAA RID: 11178 RVA: 0x0010C554 File Offset: 0x0010A754
	private void method_3(string string_2)
	{
		string text = Path.Combine(this.string_0, string_2);
		string text2 = Path.Combine(GClass1507.smethod_4().method_42(), string_2);
		if (!File.Exists(text2) && File.Exists(text))
		{
			File.Copy(text, text2, true);
		}
	}

	// Token: 0x06002BAB RID: 11179 RVA: 0x000213DA File Offset: 0x0001F5DA
	private int[] method_4(string string_2)
	{
		return new int[]
		{
			int.Parse(string_2.Substring(0, 3)),
			int.Parse(string_2.Substring(3, 2))
		};
	}

	// Token: 0x06002BAC RID: 11180 RVA: 0x0010C598 File Offset: 0x0010A798
	private List<string> method_5(string string_2)
	{
		int i = 0;
		List<string> list = new List<string>(string_2.Length / 2);
		while (i < string_2.Length - 1)
		{
			list.Add(string_2.Substring(i, 2));
			i += 2;
		}
		return list;
	}

	// Token: 0x06002BAD RID: 11181 RVA: 0x0010C5D8 File Offset: 0x0010A7D8
	private bool method_6(string[] string_2)
	{
		int[] array = this.method_4(string_2[0]);
		List<string> list = this.method_5(string_2[1]);
		int num = array[1];
		switch (num)
		{
		case 2:
		{
			GClass785.GClass786 measureEventFinder = new GClass785.GClass786();
			measureEventFinder.int_0 = array[0];
			GClass787 gclass = this.list_0.Find((GClass787 gclass787_0) => gclass787_0.int_0 == measureEventFinder.int_0 && gclass787_0.double_0 == 0.0 && !gclass787_0.bool_0);
			if (gclass == null)
			{
				GClass787 gclass2 = new GClass787();
				gclass2.double_3 = double.Parse(string_2[1], GClass1187.numberFormatInfo_0);
				gclass2.int_0 = measureEventFinder.int_0;
				gclass2.double_0 = 0.0;
				gclass2.bool_0 = false;
				this.list_0.Add(gclass2);
			}
			else
			{
				gclass.double_3 = double.Parse(string_2[1], GClass1187.numberFormatInfo_0);
			}
			GClass787 gclass3 = new GClass787();
			gclass3.int_0 = measureEventFinder.int_0 + 1;
			gclass3.double_0 = 0.0;
			gclass3.bool_0 = false;
			this.list_0.Add(gclass3);
			return true;
		}
		case 3:
			for (int i = 0; i < list.Count; i++)
			{
				if (!(list[i] == "00"))
				{
					GClass787 gclass4 = new GClass787();
					gclass4.int_0 = array[0];
					gclass4.double_0 = (double)i / (double)list.Count;
					gclass4.double_2 = (double)Convert.ToInt32(list[i], 16);
					this.list_0.Add(gclass4);
				}
			}
			return true;
		case 4:
		case 5:
		case 6:
		case 7:
		case 9:
		case 10:
		case 17:
			break;
		case 8:
			for (int j = 0; j < list.Count; j++)
			{
				double double_;
				if (!(list[j] == "00") && this.dictionary_1.TryGetValue(list[j], out double_))
				{
					GClass787 gclass5 = new GClass787();
					gclass5.int_0 = array[0];
					gclass5.double_0 = (double)j / (double)list.Count;
					gclass5.double_2 = double_;
					this.list_0.Add(gclass5);
				}
			}
			return true;
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 18:
		case 19:
		{
			int num2 = (array[1] != 16) ? ((array[1] < 16) ? (array[1] - 10) : (array[1] - 12)) : 0;
			if ((double)num2 >= Math.Round((double)GClass1507.smethod_4().float_1))
			{
				GClass1507.smethod_4().float_1 = (float)((byte)(num2 + 1));
			}
			if (num2 == 0)
			{
				GClass1507.smethod_4().bool_16 = true;
			}
			return false;
		}
		default:
			if (num - 51 <= 5 || num - 58 <= 1)
			{
				int num3 = (array[1] != 56) ? ((array[1] < 56) ? (array[1] - 50) : (array[1] - 52)) : 0;
				if ((double)num3 >= Math.Round((double)GClass1507.smethod_4().float_1))
				{
					GClass1507.smethod_4().float_1 = (float)((byte)(num3 + 1));
				}
				if (num3 == 0)
				{
					GClass1507.smethod_4().bool_16 = true;
				}
				return false;
			}
			break;
		}
		return false;
	}

	// Token: 0x06002BAE RID: 11182 RVA: 0x0010C8E0 File Offset: 0x0010AAE0
	private double method_7(int int_1, double double_0)
	{
		GClass787 gclass = new GClass787();
		gclass.int_0 = int_1;
		gclass.double_0 = double_0;
		int num = this.list_0.BinarySearch(gclass);
		if (num < 0)
		{
			num = ~num;
		}
		if (num > this.list_0.Count)
		{
			num = this.list_0.Count;
		}
		GClass787 gclass2 = this.list_0[(num != 0) ? (num - 1) : 0];
		return ((double)gclass.int_0 + gclass.double_0 - ((double)gclass2.int_0 + gclass2.double_0)) * (240000.0 / gclass2.double_2) * gclass2.double_3 + gclass2.double_1;
	}

	// Token: 0x06002BAF RID: 11183 RVA: 0x0010C980 File Offset: 0x0010AB80
	private void method_8(string[] string_2)
	{
		int[] array = this.method_4(string_2[0]);
		List<string> list = this.method_5(string_2[1]);
		int num = array[1];
		if (num <= 16)
		{
			if (num != 1)
			{
				if (num - 11 > 5)
				{
					return;
				}
				goto IL_218;
			}
			else if (!this.bool_1)
			{
				for (int i = 0; i < list.Count; i++)
				{
					string key;
					if (!(list[i] == "00") && this.dictionary_0.TryGetValue(list[i], out key))
					{
						GClass631 gclass = new GClass631(-1, key, (int)this.method_7(array[0], (double)i / (double)list.Count), GEnum120.Background, 70);
						gclass.bool_2 = true;
						this.gclass635_0.method_4(gclass);
						this.dictionary_3[key] = true;
					}
				}
				return;
			}
		}
		else
		{
			if (num - 18 <= 1)
			{
				goto IL_218;
			}
			if (num - 51 > 5 && num - 58 > 1)
			{
				return;
			}
			if (this.int_0 == 1)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (!(list[j] == "00"))
					{
						int num2 = (array[1] != 56) ? ((array[1] < 56) ? (array[1] - 50) : (array[1] - 52)) : 0;
						if (this.bool_4)
						{
							num2--;
						}
						if (this.gclass1067_0[num2] != null)
						{
							this.gclass1067_0[num2].int_1 = (int)this.method_7(array[0], (double)j / (double)list.Count);
							this.gclass1067_0[num2] = null;
						}
						else
						{
							GClass1079 gclass2 = new GClass1079(this.gclass1102_0, new GStruct84((float)this.method_9(num2), 192f), (int)this.method_7(array[0], (double)j / (double)list.Count), false, false, false, false, 0);
							string empty = string.Empty;
							if (this.dictionary_0.TryGetValue(list[j], out empty) && !this.bool_0)
							{
								this.dictionary_2[empty] = true;
								gclass2.string_1 = empty;
							}
							else
							{
								gclass2.int_12 = 1;
							}
							this.gclass1102_0.AddHitObject(gclass2, true, true);
							this.gclass1067_0[num2] = gclass2;
						}
					}
				}
			}
		}
		return;
		IL_218:
		for (int k = 0; k < list.Count; k++)
		{
			if (!(list[k] == "00"))
			{
				int num3 = (array[1] != 16) ? ((array[1] < 16) ? (array[1] - 10) : (array[1] - 12)) : 0;
				if (this.bool_4)
				{
					num3--;
				}
				if (this.int_0 == 2 && list[k] == this.string_1 && this.gclass1067_0[num3] != null)
				{
					this.gclass1067_0[num3].int_1 = (int)this.method_7(array[0], (double)k / (double)list.Count);
					this.gclass1067_0[num3].genum165_0 = GEnum165.Hold;
					this.gclass1067_0[num3] = null;
				}
				else
				{
					GClass1076 gclass3 = new GClass1076(this.gclass1102_0, new GStruct84((float)this.method_9(num3), 192f), (int)this.method_7(array[0], (double)k / (double)list.Count), false, false, false, false, 0);
					string empty2 = string.Empty;
					if (this.dictionary_0.TryGetValue(list[k], out empty2) && !this.bool_0)
					{
						this.dictionary_2[empty2] = true;
						gclass3.string_1 = empty2;
					}
					else
					{
						gclass3.int_12 = 1;
					}
					this.gclass1102_0.AddHitObject(gclass3, true, true);
					if (this.int_0 == 2)
					{
						this.gclass1067_0[num3] = gclass3;
					}
				}
			}
		}
	}

	// Token: 0x06002BB0 RID: 11184 RVA: 0x0010CD18 File Offset: 0x0010AF18
	private int method_9(int int_1)
	{
		int num = (int)Math.Round((double)GClass1507.smethod_4().float_1);
		return (int)(((int_1 >= num) ? ((float)int_1 - 0.5f) : (0.5f + (float)int_1)) * (512f / (float)num));
	}

	// Token: 0x04001FEB RID: 8171
	private GClass572 gclass572_0;

	// Token: 0x04001FEC RID: 8172
	private GClass1102 gclass1102_0;

	// Token: 0x04001FED RID: 8173
	private GClass635 gclass635_0;

	// Token: 0x04001FEE RID: 8174
	internal bool bool_0;

	// Token: 0x04001FEF RID: 8175
	internal bool bool_1;

	// Token: 0x04001FF0 RID: 8176
	internal bool bool_2;

	// Token: 0x04001FF1 RID: 8177
	internal bool bool_3;

	// Token: 0x04001FF2 RID: 8178
	internal bool bool_4;

	// Token: 0x04001FF3 RID: 8179
	private Dictionary<string, string> dictionary_0;

	// Token: 0x04001FF4 RID: 8180
	private Dictionary<string, double> dictionary_1;

	// Token: 0x04001FF5 RID: 8181
	private Dictionary<string, bool> dictionary_2;

	// Token: 0x04001FF6 RID: 8182
	private Dictionary<string, bool> dictionary_3;

	// Token: 0x04001FF7 RID: 8183
	private List<GClass787> list_0;

	// Token: 0x04001FF8 RID: 8184
	private GClass1067[] gclass1067_0;

	// Token: 0x04001FF9 RID: 8185
	private List<string> list_1;

	// Token: 0x04001FFA RID: 8186
	private string string_0 = string.Empty;

	// Token: 0x04001FFB RID: 8187
	private string string_1 = string.Empty;

	// Token: 0x04001FFC RID: 8188
	private int int_0 = 1;

	// Token: 0x02000582 RID: 1410
	public sealed class GClass786
	{
		// Token: 0x04001FFD RID: 8189
		public int int_0;
	}
}
