using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

// Token: 0x02000CA6 RID: 3238
[ComVisible(false)]
[SuppressUnmanagedCodeSecurity]
public sealed class GClass1631
{
	// Token: 0x0600565E RID: 22110 RVA: 0x00218284 File Offset: 0x00216484
	public GClass1631()
	{
		this.string_11 = string.Empty;
		this.string_2 = string.Empty;
		this.string_0 = string.Empty;
		this.string_1 = string.Empty;
		this.string_13 = string.Empty;
		this.string_4 = string.Empty;
		this.string_9 = string.Empty;
		this.string_12 = string.Empty;
		this.string_6 = string.Empty;
		this.string_7 = string.Empty;
		this.string_5 = string.Empty;
		this.string_10 = string.Empty;
		this.string_3 = string.Empty;
		this.string_8 = string.Empty;
		this.arrayList_1 = new ArrayList();
		this.arrayList_0 = new ArrayList();
		this.gclass1621_0 = new GClass1621();
	}

	// Token: 0x0600565F RID: 22111 RVA: 0x00218354 File Offset: 0x00216554
	public GClass1631(string string_14)
	{
		this.string_11 = string.Empty;
		this.string_2 = string.Empty;
		this.string_0 = string.Empty;
		this.string_1 = string.Empty;
		this.string_13 = string.Empty;
		this.string_4 = string.Empty;
		this.string_9 = string.Empty;
		this.string_12 = string.Empty;
		this.string_6 = string.Empty;
		this.string_7 = string.Empty;
		this.string_5 = string.Empty;
		this.string_10 = string.Empty;
		this.string_3 = string.Empty;
		this.string_8 = string.Empty;
		this.arrayList_1 = new ArrayList();
		this.arrayList_0 = new ArrayList();
		this.gclass1621_0 = new GClass1621();
		this.string_8 = string_14;
		this.string_11 = Path.GetFileNameWithoutExtension(string_14);
	}

	// Token: 0x06005660 RID: 22112 RVA: 0x00218438 File Offset: 0x00216638
	public GClass1631(string string_14, bool bool_0)
	{
		this.string_11 = string.Empty;
		this.string_2 = string.Empty;
		this.string_0 = string.Empty;
		this.string_1 = string.Empty;
		this.string_13 = string.Empty;
		this.string_4 = string.Empty;
		this.string_9 = string.Empty;
		this.string_12 = string.Empty;
		this.string_6 = string.Empty;
		this.string_7 = string.Empty;
		this.string_5 = string.Empty;
		this.string_10 = string.Empty;
		this.string_3 = string.Empty;
		this.string_8 = string.Empty;
		this.arrayList_1 = new ArrayList();
		this.arrayList_0 = new ArrayList();
		this.gclass1621_0 = new GClass1621();
		this.string_8 = string_14;
		if (bool_0)
		{
			this.string_11 = Path.GetFileNameWithoutExtension(string_14);
		}
	}

	// Token: 0x06005661 RID: 22113 RVA: 0x0021851C File Offset: 0x0021671C
	internal bool method_0(string string_14)
	{
		if (string_14 == null)
		{
			return false;
		}
		bool flag = false;
		string text = string.Empty;
		string[] array = string_14.Trim().Split(new char[]
		{
			'=',
			':'
		}, 2);
		if (array.Length != 2)
		{
			if (!this.arrayList_0.Contains(string_14) && string_14 != string.Empty)
			{
				this.arrayList_0.Add(string_14);
			}
			return flag;
		}
		if (this.method_1(array[0].Trim()) != null)
		{
			this.int_1++;
			array[0] = array[0].Trim() + this.int_1.ToString();
		}
		try
		{
			this.arrayList_0.Add(array[0].Trim() + "=" + array[1].Trim());
		}
		catch
		{
		}
		string text2 = array[0].ToLower().Trim();
		uint num = GClass467.Method0301(text2);
		if (num <= 2472024882U)
		{
			if (num <= 1333443158U)
			{
				if (num <= 772060872U)
				{
					if (num <= 455929684U)
					{
						if (num <= 231034112U)
						{
							if (num != 192097854U)
							{
								if (num == 231034112U && text2 == "inam")
								{
									goto IL_F3A;
								}
								return flag;
							}
							else
							{
								if (text2 == "streamurl")
								{
									text = array[1].Trim(new char[]
									{
										'\'',
										'"'
									});
									if (text != string.Empty)
									{
										this.string_4 = text;
										flag = true;
									}
									return flag;
								}
								return flag;
							}
						}
						else if (num != 330216824U)
						{
							if (num != 355560749U)
							{
								if (num != 455929684U || !(text2 == "talb"))
								{
									return flag;
								}
							}
							else
							{
								if (text2 == "beatsperminute")
								{
									goto IL_AAE;
								}
								return flag;
							}
						}
						else
						{
							if (text2 == "tempo")
							{
								goto IL_AAE;
							}
							return flag;
						}
					}
					else if (num <= 572804318U)
					{
						if (num != 532403852U)
						{
							if (num == 572804318U && text2 == "artist")
							{
								goto IL_10A7;
							}
							return flag;
						}
						else
						{
							if (text2 == "icy-url")
							{
								text = array[1].Trim();
								if (text != string.Empty)
								{
									this.string_4 = text;
									flag = true;
								}
								return flag;
							}
							return flag;
						}
					}
					else if (num != 577722853U)
					{
						if (num != 737799129U)
						{
							if (num == 772060872U && text2 == "encodedby")
							{
								goto IL_C3A;
							}
							return flag;
						}
						else
						{
							if (text2 == "tyer")
							{
								goto IL_F09;
							}
							return flag;
						}
					}
					else
					{
						if (text2 == "ignr")
						{
							goto IL_848;
						}
						return flag;
					}
				}
				else if (num <= 879019937U)
				{
					if (num <= 837046592U)
					{
						if (num != 812657147U)
						{
							if (num == 837046592U && text2 == "ieng")
							{
								goto IL_CB3;
							}
							return flag;
						}
						else
						{
							if (text2 == "tdrl")
							{
								goto IL_F09;
							}
							return flag;
						}
					}
					else if (num != 840467959U)
					{
						if (num != 841388516U)
						{
							if (num == 879019937U && text2 == "remixer")
							{
								goto IL_1077;
							}
							return flag;
						}
						else
						{
							if (text2 == "tit2")
							{
								goto IL_F3A;
							}
							return flag;
						}
					}
					else
					{
						if (text2 == "tcop")
						{
							goto IL_F6B;
						}
						return flag;
					}
				}
				else if (num <= 890800816U)
				{
					if (num != 879704937U)
					{
						if (num == 890800816U && text2 == "tcom")
						{
							goto IL_CB3;
						}
						return flag;
					}
					else
					{
						if (text2 == "description")
						{
							goto IL_FD8;
						}
						return flag;
					}
				}
				else if (num != 941133673U)
				{
					if (num != 1205918082U)
					{
						if (num == 1333443158U && text2 == "author")
						{
							goto IL_10A7;
						}
						return flag;
					}
					else
					{
						if (text2 == "tpub")
						{
							goto IL_B79;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "tcon")
					{
						goto IL_848;
					}
					return flag;
				}
			}
			else if (num <= 1986820544U)
			{
				if (num <= 1694181484U)
				{
					if (num <= 1366625991U)
					{
						if (num != 1333525265U)
						{
							if (num == 1366625991U && text2 == "tool")
							{
								goto IL_C3A;
							}
							return flag;
						}
						else
						{
							if (text2 == "trck")
							{
								goto IL_101F;
							}
							return flag;
						}
					}
					else if (num != 1483081738U)
					{
						if (num != 1575106246U)
						{
							if (num != 1694181484U || !(text2 == "album"))
							{
								return flag;
							}
						}
						else
						{
							if (text2 == "bpm")
							{
								goto IL_AAE;
							}
							return flag;
						}
					}
					else if (!(text2 == "iprd"))
					{
						return flag;
					}
				}
				else if (num <= 1738982494U)
				{
					if (num != 1733853966U)
					{
						if (num == 1738982494U && text2 == "comment")
						{
							goto IL_FD8;
						}
						return flag;
					}
					else
					{
						if (text2 == "icy-genre")
						{
							goto IL_E69;
						}
						return flag;
					}
				}
				else if (num != 1881263816U)
				{
					if (num != 1931596673U)
					{
						if (num == 1986820544U && text2 == "genre")
						{
							goto IL_E69;
						}
						return flag;
					}
					else
					{
						if (text2 == "tp2")
						{
							goto IL_1077;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "tp1")
					{
						goto IL_10A7;
					}
					return flag;
				}
			}
			else if (num <= 2318775059U)
			{
				if (num <= 2183777184U)
				{
					if (num != 2067622972U)
					{
						if (num != 2183777184U || !(text2 == "icy-name"))
						{
							return flag;
						}
					}
					else
					{
						if (text2 == "track")
						{
							goto IL_101F;
						}
						return flag;
					}
				}
				else if (num != 2228000106U)
				{
					if (num != 2233903452U)
					{
						if (num == 2318775059U && text2 == "composer")
						{
							goto IL_CB3;
						}
						return flag;
					}
					else
					{
						if (text2 == "tracknum")
						{
							goto IL_101F;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "writer")
					{
						goto IL_CB3;
					}
					return flag;
				}
			}
			else if (num <= 2421692025U)
			{
				if (num != 2349015378U)
				{
					if (num != 2390354663U)
					{
						if (num == 2421692025U && text2 == "isrf")
						{
							goto IL_C3A;
						}
						return flag;
					}
					else
					{
						if (text2 == "wm/provider")
						{
							goto IL_F6B;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "wm/albumartist")
					{
						goto IL_1077;
					}
					return flag;
				}
			}
			else if (num != 2434060901U)
			{
				if (num != 2453864966U)
				{
					if (num == 2472024882U && text2 == "isrc")
					{
						goto IL_B79;
					}
					return flag;
				}
				else
				{
					if (text2 == "wm/beatsperminute")
					{
						goto IL_AAE;
					}
					return flag;
				}
			}
			else if (!(text2 == "wm/albumtitle"))
			{
				return flag;
			}
		}
		else if (num <= 3171021908U)
		{
			if (num <= 2678536424U)
			{
				if (num <= 2585629624U)
				{
					if (num <= 2550397100U)
					{
						if (num != 2482856090U)
						{
							if (num == 2550397100U && text2 == "tda")
							{
								goto IL_F09;
							}
							return flag;
						}
						else
						{
							if (text2 == "wm/publisher")
							{
								goto IL_B79;
							}
							return flag;
						}
					}
					else if (num != 2553523123U)
					{
						if (num != 2556802313U)
						{
							if (num == 2585629624U && text2 == "trk")
							{
								goto IL_101F;
							}
							return flag;
						}
						else
						{
							if (text2 == "title")
							{
								goto IL_F3A;
							}
							return flag;
						}
					}
					else
					{
						if (text2 == "itch")
						{
							goto IL_C3A;
						}
						return flag;
					}
				}
				else if (num <= 2616374743U)
				{
					if (num != 2592838589U)
					{
						if (num == 2616374743U && text2 == "tcm")
						{
							goto IL_CB3;
						}
						return flag;
					}
					else
					{
						if (text2 == "wm/author")
						{
							goto IL_10A7;
						}
						return flag;
					}
				}
				else if (num != 2649929981U)
				{
					if (num != 2667001790U)
					{
						if (num == 2678536424U && text2 == "orchestra")
						{
							goto IL_1077;
						}
						return flag;
					}
					else if (!(text2 == "tal"))
					{
						return flag;
					}
				}
				else
				{
					if (text2 == "tco")
					{
						goto IL_848;
					}
					return flag;
				}
			}
			else if (num <= 2821943313U)
			{
				if (num <= 2712905244U)
				{
					if (num != 2700262838U)
					{
						if (num == 2712905244U && text2 == "tbpm")
						{
							goto IL_AAE;
						}
						return flag;
					}
					else
					{
						if (text2 == "tcr")
						{
							goto IL_F6B;
						}
						return flag;
					}
				}
				else if (num != 2736922385U)
				{
					if (num != 2767520409U)
					{
						if (num == 2821943313U && text2 == "tye")
						{
							goto IL_F09;
						}
						return flag;
					}
					else
					{
						if (text2 == "tbp")
						{
							goto IL_AAE;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "tpb")
					{
						goto IL_B79;
					}
					return flag;
				}
			}
			else if (num <= 3075725865U)
			{
				if (num != 2923983231U)
				{
					if (num != 2927578396U)
					{
						if (num == 3075725865U && text2 == "wm/encodedby")
						{
							goto IL_C3A;
						}
						return flag;
					}
					else
					{
						if (text2 == "year")
						{
							goto IL_F09;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "publisher")
					{
						goto IL_B79;
					}
					return flag;
				}
			}
			else if (num != 3104697662U)
			{
				if (num != 3162467117U)
				{
					if (num == 3171021908U && text2 == "ten")
					{
						goto IL_C3A;
					}
					return flag;
				}
				else
				{
					if (text2 == "isbj")
					{
						goto IL_1077;
					}
					return flag;
				}
			}
			else
			{
				if (text2 == "copyright")
				{
					goto IL_F6B;
				}
				return flag;
			}
		}
		else
		{
			if (num <= 3609456715U)
			{
				if (num <= 3445080013U)
				{
					if (num <= 3239277205U)
					{
						if (num != 3238484687U)
						{
							if (num == 3239277205U && text2 == "tenc")
							{
								goto IL_C3A;
							}
							return flag;
						}
						else
						{
							if (text2 == "albumartist")
							{
								goto IL_1077;
							}
							return flag;
						}
					}
					else if (num != 3347325063U)
					{
						if (num != 3437799904U)
						{
							if (num == 3445080013U && text2 == "tracknumber")
							{
								goto IL_101F;
							}
							return flag;
						}
						else
						{
							if (text2 == "wm/composer")
							{
								goto IL_CB3;
							}
							return flag;
						}
					}
					else
					{
						if (!(text2 == "currentbitrate"))
						{
							return flag;
						}
						text = array[1].Trim();
						if (!(text != string.Empty))
						{
							return flag;
						}
						try
						{
							this.int_2 = int.Parse(text) / 1000;
							return flag;
						}
						catch
						{
							return flag;
						}
					}
				}
				bool result;
				if (num <= 3522494505U)
				{
					if (num != 3483336282U)
					{
						if (num != 3522494505U || !(text2 == "streamtitle"))
						{
							return flag;
						}
						text = array[1].Trim(new char[]
						{
							'\'',
							'"'
						});
						if (!(text != string.Empty))
						{
							return flag;
						}
						int num2 = text.IndexOf(" - ");
						if (num2 > 0 && num2 + 3 < text.Length)
						{
							this.string_2 = text.Substring(0, num2).Trim();
							this.string_11 = text.Substring(num2 + 3).Trim();
						}
						else
						{
							this.string_11 = text;
						}
						return true;
					}
					else
					{
						if (text2 == "ensemble")
						{
							goto IL_1077;
						}
						return flag;
					}
				}
				else if (num != 3543308881U)
				{
					if (num != 3564297305U)
					{
						if (num != 3609456715U || !(text2 == "icy-br"))
						{
							return flag;
						}
						text = array[1].Trim();
						if (!(text != string.Empty))
						{
							return flag;
						}
						try
						{
							this.int_2 = int.Parse(text);
							result = true;
						}
						catch
						{
							result = flag;
						}
					}
					else
					{
						if (text2 == "date")
						{
							goto IL_F09;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "wm/genre")
					{
						goto IL_E69;
					}
					return flag;
				}
				return result;
			}
			if (num <= 3969640727U)
			{
				if (num <= 3730857219U)
				{
					if (num != 3694889220U)
					{
						if (num == 3730857219U && text2 == "icrd")
						{
							goto IL_F09;
						}
						return flag;
					}
					else
					{
						if (text2 == "icmt")
						{
							goto IL_FD8;
						}
						return flag;
					}
				}
				else if (num != 3829404362U)
				{
					if (num != 3945499333U)
					{
						if (num == 3969640727U && text2 == "wm/year")
						{
							goto IL_F09;
						}
						return flag;
					}
					else
					{
						if (text2 == "tt2")
						{
							goto IL_F3A;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "icop")
					{
						goto IL_F6B;
					}
					return flag;
				}
			}
			else if (num <= 4114788297U)
			{
				if (num != 4002128452U)
				{
					if (num != 4052603614U)
					{
						if (num == 4114788297U && text2 == "comm")
						{
							goto IL_FD8;
						}
						return flag;
					}
					else
					{
						if (text2 == "com")
						{
							goto IL_FD8;
						}
						return flag;
					}
				}
				else
				{
					if (text2 == "wm/tracknumber")
					{
						goto IL_101F;
					}
					return flag;
				}
			}
			else if (num != 4139338383U)
			{
				if (num != 4156116002U)
				{
					if (num == 4185316089U && text2 == "iart")
					{
						goto IL_10A7;
					}
					return flag;
				}
				else
				{
					if (text2 == "tpe2")
					{
						goto IL_1077;
					}
					return flag;
				}
			}
			else
			{
				if (!(text2 == "tpe1"))
				{
					return flag;
				}
				goto IL_10A7;
			}
		}
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_0 = text;
			flag = true;
		}
		return flag;
		IL_848:
		text = array[1].Trim();
		if (!(text != string.Empty))
		{
			return flag;
		}
		string[] array2 = text.Split(new char[1]);
		if (array2 != null && array2.Length != 0)
		{
			for (int i = 0; i < array2.Length; i++)
			{
				string text3 = array2[i].Trim();
				if (!(text3 == "RX") && !(text3 == "(RX)"))
				{
					if (!(text3 == "CR") && !(text3 == "(CR)"))
					{
						if (text3.IndexOf('(') < text3.LastIndexOf(')') && text3.Length > 2)
						{
							int num3 = text3.IndexOf('(');
							int num4 = text3.LastIndexOf(')');
							text = text3.Substring(num3 + 1, num4 - num3 - 1);
							try
							{
								array2[i] = Enum.GetName(typeof(GEnum112), int.Parse(text));
								if (array2[i] == null)
								{
									array2[i] = text3;
								}
								goto IL_9EF;
							}
							catch
							{
								array2[i] = text3;
								goto IL_9EF;
							}
						}
						array2[i] = text3;
						if (text3.Length < 4)
						{
							bool flag2 = true;
							text2 = text3;
							int j = 0;
							while (j < text2.Length)
							{
								if (char.IsNumber(text2[j]))
								{
									j++;
								}
								else
								{
									flag2 = false;
									IL_9A1:
									if (flag2)
									{
										try
										{
											array2[i] = Enum.GetName(typeof(GEnum112), int.Parse(text3));
											if (array2[i] == null)
											{
												array2[i] = text3;
											}
											goto IL_9EF;
										}
										catch
										{
											goto IL_9EF;
										}
										goto IL_9D9;
									}
									goto IL_9EF;
								}
							}
							goto IL_9A1;
						}
						goto IL_9EF;
					}
					IL_9D9:
					array2[i] = "Cover";
				}
				else
				{
					array2[i] = "Remix";
				}
				IL_9EF:;
			}
			this.string_9 = string.Join(", ", array2);
		}
		else
		{
			this.string_9 = text;
		}
		return true;
		IL_AAE:
		text = array[1].Trim();
		if (!(text != string.Empty))
		{
			return flag;
		}
		if (text.ToUpper().EndsWith("BPM"))
		{
			text = text.Substring(0, text.Length - 3).Trim().Trim(new char[]
			{
				'0'
			});
		}
		this.string_3 = text;
		return true;
		IL_B79:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_10 = text;
			flag = true;
		}
		return flag;
		IL_C3A:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_7 = text;
			flag = true;
		}
		return flag;
		IL_CB3:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_5 = text;
			flag = true;
		}
		return flag;
		IL_E69:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_9 = text;
			flag = true;
		}
		return flag;
		IL_F09:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_13 = text;
			flag = true;
		}
		return flag;
		IL_F3A:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_11 = text;
			flag = true;
		}
		return flag;
		IL_F6B:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_6 = text;
			flag = true;
		}
		return flag;
		IL_FD8:
		text = array[1].Trim();
		if (text != string.Empty && this.int_0 == 0)
		{
			this.string_4 = text;
			flag = true;
			this.int_0++;
		}
		return flag;
		IL_101F:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_12 = text;
			flag = true;
		}
		return flag;
		IL_1077:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_1 = text;
			flag = true;
		}
		return flag;
		IL_10A7:
		text = array[1].Trim();
		if (text != string.Empty)
		{
			this.string_2 = text;
			flag = true;
		}
		return flag;
	}

	// Token: 0x06005662 RID: 22114 RVA: 0x00219630 File Offset: 0x00217830
	public string method_1(string string_14)
	{
		if (string_14 != null)
		{
			string result;
			try
			{
				foreach (object obj in this.arrayList_0)
				{
					string text = (string)obj;
					if (text.StartsWith(string_14))
					{
						string[] array = text.Split(new char[]
						{
							'=',
							':'
						}, 2);
						if (array.Length == 2)
						{
							return array[1].Trim();
						}
					}
				}
				result = null;
			}
			catch
			{
				goto IL_79;
			}
			return result;
		}
		IL_79:
		return null;
	}

	// Token: 0x06005663 RID: 22115 RVA: 0x0003ACF2 File Offset: 0x00038EF2
	internal void Reset()
	{
		this.int_1 = 0;
		this.int_0 = 0;
		this.arrayList_0.Clear();
	}

	// Token: 0x06005664 RID: 22116 RVA: 0x002196D4 File Offset: 0x002178D4
	public override string ToString()
	{
		string text = this.string_2;
		if (text == string.Empty)
		{
			text = this.string_1;
		}
		if (text == string.Empty && this.string_11 != string.Empty)
		{
			return this.string_11;
		}
		if (text != string.Empty && this.string_11 == string.Empty)
		{
			return text;
		}
		if (text != string.Empty && this.string_11 != string.Empty)
		{
			return string.Format("{0} - {1}", text, this.string_11);
		}
		return Path.GetFileNameWithoutExtension(this.string_8);
	}

	// Token: 0x06005665 RID: 22117 RVA: 0x00219780 File Offset: 0x00217980
	public bool method_2(IntPtr intptr_0, bool bool_0)
	{
		if (intptr_0 == IntPtr.Zero)
		{
			return false;
		}
		bool flag = false;
		this.Reset();
		bool flag2 = true;
		int num = 0;
		IntPtr intPtr = intptr_0;
		UTF8Encoding utf8Encoding = new UTF8Encoding();
		while (flag2)
		{
			string text;
			if (bool_0)
			{
				intPtr = new IntPtr(intPtr.ToInt64() + (long)num);
				text = Marshal.PtrToStringAnsi(intPtr);
				byte[] array = new byte[text.Length];
				Marshal.Copy(intPtr, array, 0, text.Length);
				num = text.Length + 1;
				text = utf8Encoding.GetString(array);
			}
			else
			{
				text = Marshal.PtrToStringAnsi(new IntPtr(intPtr.ToInt64() + (long)num));
				num += text.Length + 1;
			}
			if (text.Length != 0)
			{
				string[] array2 = text.Split(new char[]
				{
					';'
				});
				if (array2.Length != 0)
				{
					foreach (string text2 in array2)
					{
						flag |= this.method_0(text2.Trim());
					}
				}
				if (text.StartsWith("StreamTitle"))
				{
					flag2 = false;
				}
			}
			else
			{
				flag2 = false;
			}
		}
		return flag;
	}

	// Token: 0x06005666 RID: 22118 RVA: 0x0003AD0D File Offset: 0x00038F0D
	public string[] method_3()
	{
		return (string[])this.arrayList_0.ToArray(typeof(string));
	}

	// Token: 0x040043B6 RID: 17334
	private int int_0;

	// Token: 0x040043B7 RID: 17335
	private int int_1;

	// Token: 0x040043B8 RID: 17336
	public string string_0;

	// Token: 0x040043B9 RID: 17337
	public string string_1;

	// Token: 0x040043BA RID: 17338
	public string string_2;

	// Token: 0x040043BB RID: 17339
	public int int_2;

	// Token: 0x040043BC RID: 17340
	public string string_3;

	// Token: 0x040043BD RID: 17341
	public GClass1621 gclass1621_0;

	// Token: 0x040043BE RID: 17342
	public string string_4;

	// Token: 0x040043BF RID: 17343
	public string string_5;

	// Token: 0x040043C0 RID: 17344
	public string string_6;

	// Token: 0x040043C1 RID: 17345
	public double double_0;

	// Token: 0x040043C2 RID: 17346
	public string string_7;

	// Token: 0x040043C3 RID: 17347
	public string string_8;

	// Token: 0x040043C4 RID: 17348
	public string string_9;

	// Token: 0x040043C5 RID: 17349
	private ArrayList arrayList_0;

	// Token: 0x040043C6 RID: 17350
	private ArrayList arrayList_1;

	// Token: 0x040043C7 RID: 17351
	public string string_10;

	// Token: 0x040043C8 RID: 17352
	public string string_11;

	// Token: 0x040043C9 RID: 17353
	public string string_12;

	// Token: 0x040043CA RID: 17354
	public string string_13;
}
