using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using osu_ui;

// Token: 0x02000AD9 RID: 2777
public static class GClass1417
{
	// Token: 0x06004D42 RID: 19778 RVA: 0x00035F03 File Offset: 0x00034103
	private static bool smethod_0(char char_0)
	{
		return (char_0 >= '぀' && char_0 <= 'ゟ') || (char_0 >= '゠' && char_0 <= 'ヿ');
	}

	// Token: 0x06004D43 RID: 19779 RVA: 0x001F1788 File Offset: 0x001EF988
	private static bool smethod_1(char char_0)
	{
		return (char_0 >= '가' && char_0 <= '힯') || (char_0 >= 'ᄀ' && char_0 <= 'ᇿ') || (char_0 >= '㄰' && char_0 <= '㆏') || (char_0 >= '㈀' && char_0 <= '㋿') || (char_0 >= 'ꥠ' && char_0 <= '꥿') || (char_0 >= 'ힰ' && char_0 <= '퟿');
	}

	// Token: 0x06004D44 RID: 19780 RVA: 0x001F17FC File Offset: 0x001EF9FC
	private static bool smethod_2(char char_0)
	{
		return (char_0 >= '一' && char_0 <= '鿿') || (char_0 >= '㐀' && char_0 <= '䷿') || ((int)char_0 >= 131072 && (int)char_0 <= 173791) || (char_0 >= '豈' && char_0 <= '﫿') || ((int)char_0 >= 194560 && (int)char_0 <= 195103);
	}

	// Token: 0x06004D45 RID: 19781 RVA: 0x001F1860 File Offset: 0x001EFA60
	private static bool smethod_3(char char_0)
	{
		return (char_0 >= 'Ѐ' && char_0 <= 'ӿ') || (char_0 >= 'Ԁ' && char_0 <= 'ԯ') || (char_0 >= 'ⷠ' && char_0 <= 'ⷿ') || (char_0 >= 'Ꙁ' && char_0 <= 'ꚟ');
	}

	// Token: 0x06004D46 RID: 19782 RVA: 0x001F18B4 File Offset: 0x001EFAB4
	private static GClass1417.GEnum200 smethod_4(string string_0)
	{
		bool flag = false;
		foreach (char char_ in string_0)
		{
			if (GClass1417.smethod_0(char_))
			{
				return (GClass1417.GEnum200)1;
			}
			if (GClass1417.smethod_1(char_))
			{
				return (GClass1417.GEnum200)2;
			}
			if (GClass1417.smethod_3(char_))
			{
				return (GClass1417.GEnum200)3;
			}
			flag |= GClass1417.smethod_2(char_);
		}
		if (!flag)
		{
			return (GClass1417.GEnum200)0;
		}
		return (GClass1417.GEnum200)4;
	}

	// Token: 0x06004D47 RID: 19783 RVA: 0x001F190C File Offset: 0x001EFB0C
	internal static GClass1380 smethod_5(string string_0, float float_2, GStruct84 gstruct84_0, GStruct88 gstruct88_0, GEnum271 genum271_0, bool bool_0, bool bool_1, bool bool_2, GEnum270 genum270_0, bool bool_3, out GStruct84 gstruct84_1, out RectangleF[] rectangleF_0, GStruct88 gstruct88_1, GStruct88 gstruct88_2, int int_0, bool bool_4, bool bool_5, GEnum272 genum272_0, GStruct86 gstruct86_0, GStruct84 gstruct84_2, GClass1380 gclass1380_0, int int_1, int int_2)
	{
		rectangleF_0 = null;
		if (string_0 == null)
		{
			gstruct84_1 = GStruct84.Zero;
			return null;
		}
		if (GClass1486.gclass1491_154)
		{
			gstruct84_1 = new GStruct84((float)string_0.Length * float_2, float_2);
			return null;
		}
		object obj = GClass1417.object_0;
		GClass1380 result;
		lock (obj)
		{
			try
			{
				using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
				{
					StringFormat stringFormat = new StringFormat();
					try
					{
						if (GClass1417.float_0 == 0f)
						{
							GClass1417.float_0 = 96f / graphics.DpiX;
						}
						float_2 *= GClass1417.float_0;
						GClass1187.gclass1472_0.method_5(GEnum276.NativeText);
						graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
						string text = GClass1417.smethod_12(genum272_0);
						if (text.StartsWith("Aller"))
						{
							string text2 = GClass1417.smethod_9(string_0);
							if (text2 != null)
							{
								text = text2;
							}
						}
						if (int_1 == 0 && int_2 <= 0)
						{
							if (int_2 == -1)
							{
								int_2 = string_0.Length;
							}
						}
						else
						{
							string_0 = string_0.Substring(int_1, int_2);
						}
						if (float_2 < 20f && text.EndsWith(" Light"))
						{
							text = text.Replace(" Light", string.Empty);
						}
						FontStyle fontStyle = FontStyle.Regular;
						if (bool_0)
						{
							if (text.EndsWith(" Light"))
							{
								text = text.Replace(" Light", string.Empty);
							}
							fontStyle |= FontStyle.Bold;
						}
						if (bool_1)
						{
							fontStyle |= FontStyle.Italic;
						}
						if (bool_2)
						{
							fontStyle |= FontStyle.Underline;
						}
						switch (genum270_0)
						{
						case (GEnum270)0:
						case (GEnum270)1:
							stringFormat.Alignment = StringAlignment.Near;
							break;
						case (GEnum270)2:
							stringFormat.Alignment = StringAlignment.Center;
							break;
						case (GEnum270)3:
							stringFormat.Alignment = StringAlignment.Far;
							break;
						}
						if (!GClass1574.smethod_0() && text.StartsWith("Aller"))
						{
							for (char c = '0'; c <= '9'; c += '\u0001')
							{
								string_0 = string_0.Replace(c, c + '');
							}
						}
						Font font = GClass1417.smethod_11(text, float_2 * GClass1417.float_1, fontStyle);
						if (GClass1417.float_1 != 1f)
						{
							gstruct84_0 *= GClass1417.float_1;
						}
						SizeF sizeF;
						try
						{
							if (string_0.Length == 0)
							{
								string_0 = " ";
							}
							sizeF = ((gstruct84_0 != GStruct84.Zero) ? graphics.MeasureString(string_0, font, new SizeF(gstruct84_0.X, gstruct84_0.Y), stringFormat) : graphics.MeasureString(string_0, font));
						}
						catch (InvalidOperationException)
						{
							gstruct84_1 = GStruct84.Zero;
							return null;
						}
						int num = (int)(sizeF.Width + 1f);
						int num2 = (int)(sizeF.Height + 1f);
						if (gstruct84_0.Y != 0f)
						{
							num2 = (int)gstruct84_0.Y;
						}
						if (gstruct84_0.X != 0f && (genum270_0 != (GEnum270)0 || gstruct88_1.A > 0))
						{
							num = (int)gstruct84_0.X;
						}
						if (gstruct84_2 != GStruct84.Zero && gstruct84_0 == GStruct84.Zero)
						{
							num += (int)(gstruct84_2.X * 2f);
							num2 += (int)(gstruct84_2.Y * 2f);
						}
						gstruct84_1 = new GStruct84((float)num, (float)num2);
						float num3 = Math.Max(0.5f, Math.Min(1f, float_2 * GClass1417.float_1 / 14f));
						if (bool_5)
						{
							rectangleF_0 = new RectangleF[string_0.Length];
							int num4 = string_0.Length / 32 + 1;
							for (int i = 0; i < num4; i++)
							{
								int num5 = i * 32;
								int num6 = Math.Min(string_0.Length - num5, 32);
								CharacterRange[] array = new CharacterRange[num6];
								for (int j = 0; j < num6; j++)
								{
									array[j] = new CharacterRange(j + num5, 1);
								}
								stringFormat.SetMeasurableCharacterRanges(array);
								Region[] array2 = graphics.MeasureCharacterRanges(string_0, font, new RectangleF(gstruct84_2.X, gstruct84_2.Y, (gstruct84_0.X == 0f) ? float.PositiveInfinity : gstruct84_0.X, (gstruct84_0.Y == 0f) ? float.PositiveInfinity : gstruct84_0.Y), stringFormat);
								for (int k = 0; k < num6; k++)
								{
									Region region = array2[k];
									rectangleF_0[k + num5] = region.GetBounds(graphics);
								}
							}
						}
						int num8;
						if (bool_4)
						{
							int num7 = 0;
							num8 = 0;
							int l = 0;
							while (l < string_0.Length)
							{
								if (string_0[l++] != ' ')
								{
									break;
								}
								num7++;
							}
							int m = string_0.Length - 1;
							while (m >= l)
							{
								if (string_0[m--] != ' ')
								{
									break;
								}
								num8++;
							}
							if (num7 == string_0.Length)
							{
								num8 += num7;
							}
						}
						else
						{
							Bitmap bitmap = new Bitmap(num, num2, PixelFormat.Format32bppArgb);
							try
							{
								using (Graphics graphics2 = Graphics.FromImage(bitmap))
								{
									graphics2.TextRenderingHint = graphics.TextRenderingHint;
									graphics2.SmoothingMode = SmoothingMode.HighQuality;
									graphics2.InterpolationMode = InterpolationMode.HighQualityBicubic;
									if (gstruct88_1.A > 0)
									{
										if (gstruct86_0 != GStruct86.GetZero())
										{
											GClass1417.smethod_6(graphics2, new Rectangle(0, 0, num, num2), new SolidBrush(GClass1614.smethod_3(gstruct88_1)), gstruct86_0);
											if (int_0 > 0)
											{
												GClass1417.smethod_7(graphics2, new Rectangle(0, 0, num - (int)Math.Ceiling((double)((float)int_0 / 2f)), num2 - (int)Math.Ceiling((double)((float)int_0 / 2f))), new Pen(GClass1614.smethod_3(gstruct88_2), (float)int_0), gstruct86_0);
											}
										}
										else
										{
											graphics2.Clear(GClass1614.smethod_3(gstruct88_1));
											if (int_0 > 0)
											{
												graphics2.DrawRectangle(new Pen(GClass1614.smethod_3(gstruct88_2), (float)int_0), new Rectangle(int_0 / 2, int_0 / 2, num - int_0, num2 - int_0));
											}
										}
									}
									else
									{
										graphics2.Clear(Color.FromArgb(1, (int)gstruct88_0.R, (int)gstruct88_0.G, (int)gstruct88_0.B));
									}
									Brush brush = new SolidBrush(GClass1614.smethod_3(gstruct88_0));
									try
									{
										if (gstruct84_0 != GStruct84.Zero)
										{
											gstruct84_0.X -= gstruct84_2.X * 2f;
											gstruct84_0.Y -= gstruct84_2.Y * 2f;
											if (genum271_0 != (GEnum271)1)
											{
												if (genum271_0 == (GEnum271)2)
												{
													Brush brush2 = GClass1417.brush_1;
													if (gstruct88_1.A == 0 && int_0 == 1 && gstruct88_2.A > 0)
													{
														brush2 = new SolidBrush(GClass1614.smethod_3(gstruct88_2));
													}
													graphics2.DrawString(string_0, font, brush2, new RectangleF(gstruct84_2.X + num3, gstruct84_2.Y + num3, gstruct84_0.X, gstruct84_0.Y), stringFormat);
													graphics2.DrawString(string_0, font, brush2, new RectangleF(gstruct84_2.X + num3, gstruct84_2.Y - num3, gstruct84_0.X, gstruct84_0.Y), stringFormat);
													graphics2.DrawString(string_0, font, brush2, new RectangleF(gstruct84_2.X - num3, gstruct84_2.Y + num3, gstruct84_0.X, gstruct84_0.Y), stringFormat);
													graphics2.DrawString(string_0, font, brush2, new RectangleF(gstruct84_2.X - num3, gstruct84_2.Y - num3, gstruct84_0.X, gstruct84_0.Y), stringFormat);
												}
											}
											else
											{
												graphics2.DrawString(string_0, font, GClass1417.brush_0, new RectangleF(gstruct84_2.X - num3, num3 + gstruct84_2.Y, gstruct84_0.X, gstruct84_0.Y), stringFormat);
												graphics2.DrawString(string_0, font, GClass1417.brush_0, new RectangleF(gstruct84_2.X + num3, num3 + gstruct84_2.Y, gstruct84_0.X, gstruct84_0.Y), stringFormat);
											}
											graphics2.DrawString(string_0, font, brush, new RectangleF(gstruct84_2.X, gstruct84_2.Y, gstruct84_0.X, gstruct84_0.Y), stringFormat);
										}
										else
										{
											if (genum271_0 != (GEnum271)1)
											{
												if (genum271_0 == (GEnum271)2)
												{
													Brush brush3 = GClass1417.brush_1;
													if (gstruct88_1.A == 0 && int_0 == 1 && gstruct88_2.A > 0)
													{
														brush3 = new SolidBrush(GClass1614.smethod_3(gstruct88_2));
													}
													graphics2.DrawString(string_0, font, brush3, gstruct84_2.X + num3, gstruct84_2.Y + num3);
													graphics2.DrawString(string_0, font, brush3, gstruct84_2.X - num3, gstruct84_2.Y + num3);
													graphics2.DrawString(string_0, font, brush3, gstruct84_2.X + num3, gstruct84_2.Y - num3);
													graphics2.DrawString(string_0, font, brush3, gstruct84_2.X - num3, gstruct84_2.Y - num3);
												}
											}
											else
											{
												graphics2.DrawString(string_0, font, GClass1417.brush_0, gstruct84_2.X - num3, gstruct84_2.Y + num3);
												graphics2.DrawString(string_0, font, GClass1417.brush_0, gstruct84_2.X + num3, gstruct84_2.Y + num3);
											}
											graphics2.DrawString(string_0, font, brush, gstruct84_2.X, gstruct84_2.Y);
										}
									}
									finally
									{
										((IDisposable)brush).Dispose();
									}
									gclass1380_0 = GClass1380.smethod_5(bitmap, null);
									gclass1380_0.bool_2 = true;
									return gclass1380_0;
								}
							}
							finally
							{
								((IDisposable)bitmap).Dispose();
							}
						}
						gstruct84_1 = new GStruct84((float)num + (float)num8 * 5.145f * float_2 / 12f, (float)num2);
						result = null;
					}
					finally
					{
						((IDisposable)stringFormat).Dispose();
					}
				}
			}
			catch (Exception)
			{
				gstruct84_1 = GStruct84.Zero;
				result = null;
			}
		}
		return result;
	}

	// Token: 0x06004D48 RID: 19784 RVA: 0x001F2328 File Offset: 0x001F0528
	private static void smethod_6(Graphics graphics_0, Rectangle rectangle_0, Brush brush_2, GStruct86 gstruct86_0)
	{
		using (GraphicsPath graphicsPath = GClass1417.smethod_8(rectangle_0, gstruct86_0))
		{
			graphics_0.FillPath(brush_2, graphicsPath);
		}
	}

	// Token: 0x06004D49 RID: 19785 RVA: 0x001F2364 File Offset: 0x001F0564
	private static void smethod_7(Graphics graphics_0, Rectangle rectangle_0, Pen pen_0, GStruct86 gstruct86_0)
	{
		using (GraphicsPath graphicsPath = GClass1417.smethod_8(rectangle_0, gstruct86_0))
		{
			graphics_0.DrawPath(pen_0, graphicsPath);
		}
	}

	// Token: 0x06004D4A RID: 19786 RVA: 0x001F23A0 File Offset: 0x001F05A0
	private static GraphicsPath smethod_8(Rectangle rectangle_0, GStruct86 gstruct86_0)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = (int)(gstruct86_0.W * 2f);
		graphicsPath.AddLine(rectangle_0.Left + num, rectangle_0.Top, rectangle_0.Right - num, rectangle_0.Top);
		if (num > 0)
		{
			graphicsPath.AddArc(Rectangle.FromLTRB(rectangle_0.Right - num, rectangle_0.Top, rectangle_0.Right, rectangle_0.Top + num), -90f, 90f);
		}
		num = (int)(gstruct86_0.X * 2f);
		graphicsPath.AddLine(rectangle_0.Right, rectangle_0.Top + num, rectangle_0.Right, rectangle_0.Bottom - num);
		if (num > 0)
		{
			graphicsPath.AddArc(Rectangle.FromLTRB(rectangle_0.Right - num, rectangle_0.Bottom - num, rectangle_0.Right, rectangle_0.Bottom), 0f, 90f);
		}
		num = (int)(gstruct86_0.Y * 2f);
		graphicsPath.AddLine(rectangle_0.Right - num, rectangle_0.Bottom, rectangle_0.Left + num, rectangle_0.Bottom);
		if (num > 0)
		{
			graphicsPath.AddArc(Rectangle.FromLTRB(rectangle_0.Left, rectangle_0.Bottom - num, rectangle_0.Left + num, rectangle_0.Bottom), 90f, 90f);
		}
		num = (int)(gstruct86_0.Z * 2f);
		graphicsPath.AddLine(rectangle_0.Left, rectangle_0.Bottom - num, rectangle_0.Left, rectangle_0.Top + num);
		if (num > 0)
		{
			graphicsPath.AddArc(Rectangle.FromLTRB(rectangle_0.Left, rectangle_0.Top, rectangle_0.Left + num, rectangle_0.Top + num), 180f, 90f);
		}
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	// Token: 0x06004D4B RID: 19787 RVA: 0x001F2570 File Offset: 0x001F0770
	private static string smethod_9(string string_0)
	{
		switch (GClass1417.smethod_4(string_0))
		{
		case (GClass1417.GEnum200)1:
			return "Meiryo";
		case (GClass1417.GEnum200)2:
			return "Malgun Gothic";
		case (GClass1417.GEnum200)3:
			return "Tahoma";
		case (GClass1417.GEnum200)4:
		{
			string a = GClass1486.gclass1494_1;
			if (a == "zh-CHS")
			{
				return "Microsoft Yahei";
			}
			if (a == "zh-CHT")
			{
				return "Microsoft JhengHei";
			}
			if (a == "ja")
			{
				return "Meiryo";
			}
			if (!(a == "ko"))
			{
				return "Segoe UI";
			}
			return "Malgun Gothic";
		}
		default:
			return null;
		}
	}

	// Token: 0x06004D4C RID: 19788 RVA: 0x001F260C File Offset: 0x001F080C
	internal static void smethod_10()
	{
		foreach (Font font in GClass1417.dictionary_0.Values)
		{
			font.Dispose();
		}
		GClass1417.dictionary_0.Clear();
	}

	// Token: 0x06004D4D RID: 19789 RVA: 0x001F266C File Offset: 0x001F086C
	private static Font smethod_11(string string_0, float float_2, FontStyle fontStyle_0)
	{
		if (string_0.StartsWith("skin-"))
		{
			string_0 = string_0.Replace("skin-", string.Empty);
			Font font = GClass651.smethod_13(float_2, FontStyle.Regular);
			if (font != null)
			{
				return font;
			}
		}
		string str = string_0;
		string str2 = float_2.ToString();
		int num = (int)fontStyle_0;
		string key = str + str2 + num.ToString();
		Font font2;
		if (GClass1417.dictionary_0.TryGetValue(key, out font2))
		{
			return font2;
		}
		FontFamily fontFamily = GClass1417.smethod_15(string_0, fontStyle_0);
		font2 = ((fontFamily == null) ? new Font(string_0, float_2, fontStyle_0) : new Font(fontFamily, float_2, fontStyle_0));
		return GClass1417.dictionary_0[key] = font2;
	}

	// Token: 0x06004D4E RID: 19790 RVA: 0x001F2704 File Offset: 0x001F0904
	internal static string smethod_12(GEnum272 genum272_0)
	{
		string result;
		switch (genum272_0)
		{
		case (GEnum272)1:
			result = "Aller";
			break;
		case (GEnum272)2:
			result = "Tahoma";
			break;
		case (GEnum272)3:
			result = "FontAwesome";
			break;
		case (GEnum272)4:
			result = "Exo 2.0";
			break;
		case (GEnum272)5:
			result = "Exo 2.0 Black";
			break;
		case (GEnum272)6:
			result = "Exo 2.0 Extra Bold";
			break;
		case (GEnum272)7:
			result = "Exo 2.0 Extra Light";
			break;
		case (GEnum272)8:
			result = "Exo 2.0 Light";
			break;
		case (GEnum272)9:
			result = "Exo 2.0 Medium";
			break;
		case (GEnum272)10:
			result = "Exo 2.0 Semi Bold";
			break;
		case (GEnum272)11:
			result = "Exo 2.0 Thin";
			break;
		case (GEnum272)12:
			result = "skin-taiko";
			break;
		default:
			result = "Aller Light";
			break;
		}
		return result;
	}

	// Token: 0x06004D4F RID: 19791 RVA: 0x001F27B0 File Offset: 0x001F09B0
	internal static void smethod_13()
	{
		GClass1417.smethod_14("FontAwesome", FontStyle.Regular);
		GClass1417.smethod_14("Aller", FontStyle.Regular);
		GClass1417.smethod_14("Aller_Lt", FontStyle.Regular);
		GClass1417.smethod_14("Aller_Bd", FontStyle.Bold);
		GClass1417.smethod_14("Exo2.0-Regular", FontStyle.Regular);
		GClass1417.smethod_14("Exo2.0-Italic", FontStyle.Italic);
		GClass1417.smethod_14("Exo2.0-Bold", FontStyle.Bold);
		GClass1417.smethod_14("Exo2.0-BoldItalic", FontStyle.Bold | FontStyle.Italic);
		GClass1417.smethod_14("Exo2.0-Black", FontStyle.Regular);
		GClass1417.smethod_14("Exo2.0-BlackItalic", FontStyle.Italic);
		GClass1417.smethod_14("Exo2.0-ExtraBold", FontStyle.Regular);
		GClass1417.smethod_14("Exo2.0-ExtraBoldItalic", FontStyle.Italic);
		GClass1417.smethod_14("Exo2.0-ExtraLight", FontStyle.Regular);
		GClass1417.smethod_14("Exo2.0-ExtraLightItalic", FontStyle.Italic);
		GClass1417.smethod_14("Exo2.0-Light", FontStyle.Regular);
		GClass1417.smethod_14("Exo2.0-LightItalic", FontStyle.Italic);
		GClass1417.smethod_14("Exo2.0-Medium", FontStyle.Regular);
		GClass1417.smethod_14("Exo2.0-MediumItalic", FontStyle.Italic);
		GClass1417.smethod_14("Exo2.0-SemiBold", FontStyle.Regular);
		GClass1417.smethod_14("Exo2.0-SemiBoldItalic", FontStyle.Italic);
		GClass1417.smethod_14("Exo2.0-Thin", FontStyle.Regular);
		GClass1417.smethod_14("Exo2.0-ThinItalic", FontStyle.Italic);
	}

	// Token: 0x06004D50 RID: 19792 RVA: 0x001F28B0 File Offset: 0x001F0AB0
	private static void smethod_14(string string_0, FontStyle fontStyle_0)
	{
		if (string_0.StartsWith("res:"))
		{
			string_0 = string_0.Replace("res:", string.Empty);
		}
		PrivateFontCollection privateFontCollection = new PrivateFontCollection();
		try
		{
			byte[] array = (byte[])ResourcesStore.ResourceManager.GetObject(string_0);
			if (array != null && array.Length != 0)
			{
				GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
				IntPtr memory = gchandle.AddrOfPinnedObject();
				privateFontCollection.AddMemoryFont(memory, array.Length);
				gchandle.Free();
			}
		}
		catch
		{
		}
		if (privateFontCollection.Families.Length != 0)
		{
			GStruct181 item = new GStruct181
			{
				fontFamily_0 = privateFontCollection.Families[0],
				fontStyle_0 = fontStyle_0
			};
			GClass1417.list_0.Add(item);
		}
	}

	// Token: 0x06004D51 RID: 19793 RVA: 0x001F2968 File Offset: 0x001F0B68
	private static FontFamily smethod_15(string string_0, FontStyle fontStyle_0)
	{
		if (string_0.StartsWith("res:"))
		{
			string_0 = string_0.Replace("res:", string.Empty);
		}
		FontFamily fontFamily = null;
		FontStyle fontStyle = FontStyle.Regular;
		foreach (GStruct181 gstruct in GClass1417.list_0)
		{
			if (gstruct.fontFamily_0.Name == string_0 && (fontFamily == null || (gstruct.fontStyle_0 & fontStyle_0) > fontStyle))
			{
				fontFamily = gstruct.fontFamily_0;
				fontStyle = (gstruct.fontStyle_0 & fontStyle_0);
			}
		}
		return fontFamily;
	}

	// Token: 0x0400399C RID: 14748
	private static readonly Brush brush_0 = new SolidBrush(Color.FromArgb(100, 0, 0, 0));

	// Token: 0x0400399D RID: 14749
	private static readonly Brush brush_1 = new SolidBrush(Color.FromArgb(160, 20, 20, 20));

	// Token: 0x0400399E RID: 14750
	private static object object_0 = new object();

	// Token: 0x0400399F RID: 14751
	private static List<GStruct181> list_0 = new List<GStruct181>();

	// Token: 0x040039A0 RID: 14752
	private static Dictionary<string, Font> dictionary_0 = new Dictionary<string, Font>();

	// Token: 0x040039A1 RID: 14753
	private static float float_0 = 0f;

	// Token: 0x040039A2 RID: 14754
	internal static float float_1 = 1f;

	// Token: 0x02000ADA RID: 2778
	public enum GEnum200
	{

	}
}
