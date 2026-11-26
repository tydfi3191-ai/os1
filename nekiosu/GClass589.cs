using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000BB4 RID: 2996
public sealed class GClass589 : GClass531
{
	// Token: 0x0600527A RID: 21114 RVA: 0x0020C2C8 File Offset: 0x0020A4C8
	internal GClass589(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
		GClass589.gclass1405_0.method_22();
		GClass589.gclass1405_0.bool_15 = true;
		GClass1413 gclass1413_ = new GClass1413(GEnum201.Scale, 1f, 1.2f, 0, 100, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1
		};
		GClass1413 gclass1413_2 = new GClass1413(GEnum201.Scale, 1.1f, 1.2f, 0, 100, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1
		};
		GClass1369 gclass = new GClass1369(GEnum265.step_backward, 14f, new GStruct84(136f, 11f))
		{
			genum196_0 = (GEnum196)8,
			object_0 = "b"
		};
		gclass.bool_1 = true;
		gclass.string_0 = "Previous track";
		gclass.gclass1413_0 = gclass1413_2;
		gclass.method_34(new EventHandler(this.method_0));
		gclass.gclass1413_1 = gclass1413_;
		gclass.method_2(delegate(object sender, EventArgs e)
		{
			if (GClass589.smethod_0())
			{
				GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
				GClass1233.smethod_1("<< Prev", 1000, (GEnum197)0);
				if (GClass589.stack_1.Count > 0 && GClass1507.smethod_4() != null)
				{
					GClass589.stack_0.Push(GClass1507.smethod_4().string_8);
					GClass1507.SetCurrentBeatmap(GClass1507.smethod_7(GClass589.stack_1.Pop()));
				}
				GClass589.smethod_5(false, false);
				this.bool_0 = false;
			}
		});
		GClass589.gclass1405_0.method_11(gclass);
		gclass = new GClass1369(GEnum265.play, 14f, new GStruct84(116f, 11f))
		{
			genum196_0 = (GEnum196)8,
			object_0 = "b"
		};
		gclass.bool_1 = true;
		gclass.string_0 = "Play";
		gclass.gclass1413_0 = gclass1413_2;
		gclass.method_34(new EventHandler(this.method_0));
		gclass.gclass1413_1 = gclass1413_;
		gclass.method_2(new EventHandler(this.method_8));
		GClass589.gclass1405_0.method_11(gclass);
		gclass = new GClass1369(GEnum265.pause, 14f, new GStruct84(96f, 11f))
		{
			genum196_0 = (GEnum196)8,
			object_0 = "b"
		};
		gclass.bool_1 = true;
		gclass.string_0 = "Pause";
		gclass.gclass1413_0 = gclass1413_2;
		gclass.method_34(new EventHandler(this.method_0));
		gclass.gclass1413_1 = gclass1413_;
		gclass.method_2(new EventHandler(this.method_7));
		GClass589.gclass1405_0.method_11(gclass);
		gclass = new GClass1369(GEnum265.stop, 14f, new GStruct84(76f, 11f))
		{
			genum196_0 = (GEnum196)8,
			object_0 = "b"
		};
		gclass.bool_1 = true;
		gclass.string_0 = "Stop the music!";
		gclass.gclass1413_0 = gclass1413_2;
		gclass.method_34(new EventHandler(this.method_0));
		gclass.gclass1413_1 = gclass1413_;
		gclass.method_2(new EventHandler(this.method_5));
		GClass589.gclass1405_0.method_11(gclass);
		gclass = new GClass1369(GEnum265.step_forward, 14f, new GStruct84(56f, 11f))
		{
			genum196_0 = (GEnum196)8,
			object_0 = "b"
		};
		gclass.bool_1 = true;
		gclass.string_0 = "Next track";
		gclass.gclass1413_0 = gclass1413_2;
		gclass.gclass1413_1 = gclass1413_;
		gclass.method_34(new EventHandler(this.method_0));
		gclass.method_2(new EventHandler(this.method_4));
		GClass589.gclass1405_0.method_11(gclass);
		gclass = new GClass1369(GEnum265.info, 14f, new GStruct84(36f, 11f))
		{
			genum196_0 = (GEnum196)8,
			object_0 = "b"
		};
		gclass.bool_1 = true;
		gclass.string_0 = "View song info";
		gclass.gclass1413_0 = gclass1413_2;
		gclass.method_34(new EventHandler(this.method_0));
		gclass.gclass1413_1 = gclass1413_;
		gclass.method_2(new EventHandler(this.method_3));
		GClass589.gclass1405_0.method_11(gclass);
		gclass = new GClass1369(GEnum265.bars, 14f, new GStruct84(16f, 11f))
		{
			genum196_0 = (GEnum196)8,
			object_0 = "b"
		};
		gclass.bool_1 = true;
		gclass.string_0 = "Jump To window";
		gclass.gclass1413_0 = gclass1413_2;
		gclass.method_34(new EventHandler(this.method_0));
		gclass.gclass1413_1 = gclass1413_;
		gclass.method_2(new EventHandler(this.method_6));
		GClass589.gclass1405_0.method_11(gclass);
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(143f, 20f), 0.96f, true, new GStruct88(20, 20, 20, 128), "b");
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.gstruct84_2 = new GStruct84(134f, 3f);
		this.gclass1360_0.gclass1413_1 = new GClass1413(new GStruct88(20, 20, 20, 128), new GStruct88(60, 60, 60, 128), 0, 100);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.string_0 = "Click to seek to a specific point in the song.";
		this.gclass1360_0.method_2(new EventHandler(this.method_2));
		this.gclass1360_0.bool_7 = true;
		GClass589.gclass1405_0.method_11(this.gclass1360_0);
		this.gclass1360_1 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(143f, 20f), 0.97f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128), "b");
		this.gclass1360_1.float_2 = 1.6f;
		this.gclass1360_1.gstruct84_2 = new GStruct84(0f, 3f);
		this.gclass1360_1.bool_7 = true;
		GClass589.gclass1405_0.method_11(this.gclass1360_1);
		GClass1595.smethod_0(delegate(object object_0, GEnum104 genum104_0)
		{
			if (GClass589.smethod_0() && !GClass1595.bool_2 && !GClass1595.bool_0 && !GClass1595.bool_1)
			{
				if (GClass1187.genum113_1 == GEnum113.Menu)
				{
					if (genum104_0 <= GEnum104.C)
					{
						if (genum104_0 == GEnum104.Left)
						{
							goto IL_8C;
						}
						if (genum104_0 != GEnum104.Right)
						{
							if (genum104_0 != GEnum104.C)
							{
								goto IL_A9;
							}
							this.method_7(null, null);
							return true;
						}
					}
					else
					{
						if (genum104_0 == GEnum104.J)
						{
							this.method_6(null, null);
							return true;
						}
						if (genum104_0 == GEnum104.R)
						{
							GClass589.smethod_5(true, false);
							return true;
						}
						switch (genum104_0)
						{
						case GEnum104.V:
							break;
						case GEnum104.W:
						case GEnum104.Y:
							goto IL_A9;
						case GEnum104.X:
							this.method_8(null, null);
							return true;
						case GEnum104.Z:
							goto IL_8C;
						default:
							goto IL_A9;
						}
					}
					this.method_4(null, null);
					return true;
					IL_8C:
					this.method_9(null, null);
					return true;
				}
				IL_A9:
				switch (genum104_0)
				{
				case GEnum104.F1:
					this.method_9(null, null);
					return true;
				case GEnum104.F2:
					this.method_8(null, null);
					return true;
				case GEnum104.F3:
					this.method_7(null, null);
					return true;
				case GEnum104.F4:
					if (!GClass1595.bool_1)
					{
						this.method_5(null, null);
						return true;
					}
					break;
				case GEnum104.F5:
					this.method_4(null, null);
					return true;
				case GEnum104.F6:
					this.method_6(null, null);
					return true;
				}
				return false;
			}
			return false;
		});
	}

	// Token: 0x0600527B RID: 21115 RVA: 0x000C8C74 File Offset: 0x000C6E74
	private void method_0(object sender, EventArgs e)
	{
		GClass1519.smethod_19(null, "click-short", 1f, false);
	}

	// Token: 0x0600527C RID: 21116 RVA: 0x00039233 File Offset: 0x00037433
	internal static bool smethod_0()
	{
		return GClass589.gclass1405_0.float_0 > 0f;
	}

	// Token: 0x0600527D RID: 21117 RVA: 0x0020C830 File Offset: 0x0020AA30
	internal static void smethod_1(bool bool_2)
	{
		int num = (bool_2 > false) ? 1 : 0;
		if ((float)num != GClass589.gclass1405_0.float_0)
		{
			GClass589.gclass1405_0.float_0 = (float)num;
			GClass589.smethod_10(false);
		}
	}

	// Token: 0x0600527E RID: 21118 RVA: 0x00039246 File Offset: 0x00037446
	internal static void smethod_2()
	{
		if (!GClass1187.bool_6)
		{
			GClass589.gclass1405_0.method_21();
		}
	}

	// Token: 0x0600527F RID: 21119 RVA: 0x0020C864 File Offset: 0x0020AA64
	public override void Update()
	{
		if (GClass589.smethod_0())
		{
			if (GClass1519.genum277_0 == (GEnum277)1)
			{
				this.bool_0 = false;
			}
			if (!this.bool_0)
			{
				GClass589.smethod_3();
			}
			if (GClass1519.smethod_8() > 0)
			{
				this.gclass1360_1.gstruct84_2 = new GStruct84(Math.Max(0f, (float)GClass1519.int_4 / (float)GClass1519.smethod_8()) * 134f, 3f);
			}
			base.Update();
		}
	}

	// Token: 0x06005280 RID: 21120 RVA: 0x0020C8D4 File Offset: 0x0020AAD4
	internal bool method_1(object object_0, GEnum104 genum104_0)
	{
		if (GClass589.smethod_0() && !GClass1595.bool_2 && !GClass1595.bool_0 && !GClass1595.bool_1)
		{
			if (GClass1187.genum113_1 == GEnum113.Menu)
			{
				if (genum104_0 <= GEnum104.C)
				{
					if (genum104_0 == GEnum104.Left)
					{
						goto IL_8C;
					}
					if (genum104_0 != GEnum104.Right)
					{
						if (genum104_0 != GEnum104.C)
						{
							goto IL_A9;
						}
						this.method_7(null, null);
						return true;
					}
				}
				else
				{
					if (genum104_0 == GEnum104.J)
					{
						this.method_6(null, null);
						return true;
					}
					if (genum104_0 == GEnum104.R)
					{
						GClass589.smethod_5(true, false);
						return true;
					}
					switch (genum104_0)
					{
					case GEnum104.V:
						break;
					case GEnum104.W:
					case GEnum104.Y:
						goto IL_A9;
					case GEnum104.X:
						this.method_8(null, null);
						return true;
					case GEnum104.Z:
						goto IL_8C;
					default:
						goto IL_A9;
					}
				}
				this.method_4(null, null);
				return true;
				IL_8C:
				this.method_9(null, null);
				return true;
			}
			IL_A9:
			switch (genum104_0)
			{
			case GEnum104.F1:
				this.method_9(null, null);
				return true;
			case GEnum104.F2:
				this.method_8(null, null);
				return true;
			case GEnum104.F3:
				this.method_7(null, null);
				return true;
			case GEnum104.F4:
				if (!GClass1595.bool_1)
				{
					this.method_5(null, null);
					return true;
				}
				break;
			case GEnum104.F5:
				this.method_4(null, null);
				return true;
			case GEnum104.F6:
				this.method_6(null, null);
				return true;
			}
			return false;
		}
		return false;
	}

	// Token: 0x06005281 RID: 21121 RVA: 0x0020C9F4 File Offset: 0x0020ABF4
	private void method_2(object sender, EventArgs e)
	{
		if (GClass589.smethod_0())
		{
			GClass589.gclass1405_0.method_26();
			GClass1519.smethod_3((int)(Math.Min(1f, (GClass1328.gstruct84_0.X - this.gclass1360_0.gstruct84_3.X) / GClass1187.gclass1433_0.method_2() / 134f) * (float)GClass1519.smethod_8()), false, false);
		}
	}

	// Token: 0x06005282 RID: 21122 RVA: 0x0003925A File Offset: 0x0003745A
	private void method_3(object sender, EventArgs e)
	{
		if (GClass589.smethod_0())
		{
			GClass589.smethod_10(true);
			GClass1233.smethod_1("Song Info will be " + (GClass1486.gclass1491_94 ? "permanently displayed." : "temporarily displayed."), 1000, (GEnum197)0);
		}
	}

	// Token: 0x06005283 RID: 21123 RVA: 0x0020CA58 File Offset: 0x0020AC58
	private void method_4(object sender, EventArgs e)
	{
		if (GClass589.smethod_0())
		{
			GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			GClass1233.smethod_1(">> Next", 1000, (GEnum197)0);
			if (GClass589.stack_0.Count > 0)
			{
				GClass589.stack_1.Push(GClass1507.smethod_4().string_8);
				GClass1507.SetCurrentBeatmap(GClass1507.smethod_7(GClass589.stack_0.Pop()));
				GClass589.smethod_5(false, false);
			}
			else
			{
				GClass589.smethod_5(true, false);
			}
			this.bool_0 = false;
		}
	}

	// Token: 0x06005284 RID: 21124 RVA: 0x0020CAE4 File Offset: 0x0020ACE4
	private void method_5(object sender, EventArgs e)
	{
		if (GClass589.smethod_0())
		{
			GClass1233.smethod_1("Stop Playing", 1000, (GEnum197)0);
			GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			GClass1519.smethod_4();
			this.bool_0 = true;
		}
	}

	// Token: 0x06005285 RID: 21125 RVA: 0x0020CB30 File Offset: 0x0020AD30
	private void method_6(object sender, EventArgs e)
	{
		GClass589.GClass1535 gclass = new GClass589.GClass1535();
		gclass.gclass589_0 = this;
		if (!GClass589.smethod_0())
		{
			return;
		}
		if (GClass1187.gclass539_0 is GClass555)
		{
			GClass1187.gclass539_0.Close(false);
			return;
		}
		GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
		if (GClass1187.gclass582_0.method_17())
		{
			GClass1187.gclass582_0.method_18(false);
		}
		gclass.gclass555_0 = new GClass555();
		gclass.gclass555_0.method_2(new EventHandler(gclass.method_0));
		GClass1187.smethod_10(gclass.gclass555_0);
	}

	// Token: 0x06005286 RID: 21126 RVA: 0x0020CBC8 File Offset: 0x0020ADC8
	private void method_7(object sender, EventArgs e)
	{
		if (GClass589.smethod_0())
		{
			GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			GClass1233.smethod_1(GClass1519.smethod_9() ? "Unpause" : "Pause", 1000, (GEnum197)0);
			this.bool_0 = GClass1519.smethod_106();
		}
	}

	// Token: 0x06005287 RID: 21127 RVA: 0x0020CC20 File Offset: 0x0020AE20
	private void method_8(object sender, EventArgs e)
	{
		if (GClass589.smethod_0())
		{
			GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			GClass1233.smethod_1("Play", 1000, (GEnum197)0);
			if (GClass1519.smethod_9())
			{
				GClass1519.smethod_106();
			}
			else
			{
				GClass1519.Pause();
			}
			this.bool_0 = false;
		}
	}

	// Token: 0x06005288 RID: 21128 RVA: 0x0020CC78 File Offset: 0x0020AE78
	private void method_9(object sender, EventArgs e)
	{
		if (GClass589.smethod_0())
		{
			GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			GClass1233.smethod_1("<< Prev", 1000, (GEnum197)0);
			if (GClass589.stack_1.Count > 0 && GClass1507.smethod_4() != null)
			{
				GClass589.stack_0.Push(GClass1507.smethod_4().string_8);
				GClass1507.SetCurrentBeatmap(GClass1507.smethod_7(GClass589.stack_1.Pop()));
			}
			GClass589.smethod_5(false, false);
			this.bool_0 = false;
		}
	}

	// Token: 0x06005289 RID: 21129 RVA: 0x0020CD00 File Offset: 0x0020AF00
	internal static void smethod_3()
	{
		if (GClass1519.genum277_0 == (GEnum277)0 && (GClass1519.gclass1531_0 == null || GClass1519.gclass1531_0.GetPosition() > GClass1519.gclass1531_0.double_0 * 0.95) && GClass1519.bool_0 && GClass1507.list_0.Count > 0 && GClass1187.genum102_0 == (GEnum102)2)
		{
			GClass589.smethod_5(true, false);
		}
	}

	// Token: 0x0600528A RID: 21130 RVA: 0x0020CD60 File Offset: 0x0020AF60
	private static bool smethod_4(GClass1051 gclass1051_0)
	{
		bool result;
		using (Stream stream = gclass1051_0.method_44())
		{
			result = (stream != null);
		}
		return result;
	}

	// Token: 0x0600528B RID: 21131 RVA: 0x0020CD98 File Offset: 0x0020AF98
	internal static void smethod_5(bool bool_2, bool bool_3)
	{
		if (GClass1507.list_0.Count > 0)
		{
			List<GClass1051> list = (GClass589.list_0.Count == 0) ? GClass1507.list_0 : GClass589.list_0;
			int int_ = (GClass589.list_0.Count == 0) ? (list.Count - 1) : list.Count;
			GClass1051 gclass = list[GClass1545.smethod_1(0, int_)];
			int num = 0;
			while (num++ < 100 && ((GClass1507.smethod_4() != null && gclass.string_19 == GClass1507.smethod_4().string_19) || !gclass.method_40() || !GClass589.smethod_4(gclass)))
			{
				gclass = list[GClass1545.smethod_1(0, int_)];
			}
			GClass589.smethod_6(gclass, bool_2, bool_3);
		}
	}

	// Token: 0x0600528C RID: 21132 RVA: 0x0020CE4C File Offset: 0x0020B04C
	internal static void smethod_6(GClass1051 gclass1051_0, bool bool_2, bool bool_3)
	{
		if (GClass1507.smethod_4() == null || bool_2)
		{
			if (GClass1507.smethod_4() != null)
			{
				GClass589.stack_1.Push(GClass1507.smethod_4().string_8);
			}
			GClass1507.SetCurrentBeatmap(gclass1051_0);
		}
		try
		{
			GClass1519.smethod_105(GClass1507.smethod_4(), true, bool_3 || (!GClass1486.gclass1491_138 && (GClass1519.gclass1531_0 == null || GClass1519.smethod_10() == null || string.IsNullOrEmpty(GClass1519.smethod_10().string_11))), true);
		}
		catch (GException25)
		{
		}
		GClass589.smethod_10(false);
	}

	// Token: 0x0600528D RID: 21133 RVA: 0x00039296 File Offset: 0x00037496
	internal static void smethod_7(GClass1051 gclass1051_0)
	{
		GClass589.stack_1.Push(gclass1051_0.string_8);
	}

	// Token: 0x0600528E RID: 21134 RVA: 0x000392A8 File Offset: 0x000374A8
	internal static void smethod_8(GClass1051 gclass1051_0)
	{
		GClass589.list_0.Add(gclass1051_0);
	}

	// Token: 0x0600528F RID: 21135 RVA: 0x000392B5 File Offset: 0x000374B5
	internal static void smethod_9()
	{
		GClass589.list_0.Clear();
	}

	// Token: 0x06005290 RID: 21136 RVA: 0x0020CEE4 File Offset: 0x0020B0E4
	private static void smethod_10(bool bool_2)
	{
		if (GClass1507.smethod_4() == null)
		{
			return;
		}
		if (!GClass589.bool_1)
		{
			GClass589.gclass1405_0.method_15("b").ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.method_18(gclass1357_0.gstruct84_0, 100, (GEnum264)1);
			});
			GClass589.gclass1405_0.method_15("np").ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.method_15(60, (GEnum264)0, 0);
			});
			return;
		}
		if (bool_2)
		{
			GClass1486.gclass1491_94.method_1(!GClass1486.gclass1491_94);
		}
		GClass589.gclass1405_0.method_18("np");
		string text = GClass1507.smethod_4().method_10();
		if (text == null)
		{
			return;
		}
		GClass1367 gclass = new GClass1367(text, 14f, GStruct84.Zero, GStruct84.Zero, 0.999f, GClass1486.gclass1491_94, GStruct88.White, false);
		gclass.genum196_0 = (GEnum196)8;
		gclass.object_0 = "np";
		bool flag = false;
		float x;
		while ((x = gclass.GetTextSize().X) > 350f)
		{
			gclass.SetText(gclass.GetText().Substring(0, gclass.GetText().Length - 1));
			flag = true;
		}
		if (flag)
		{
			gclass.SetText(gclass.GetText() + "...");
		}
		GClass1413 gclass2 = new GClass1413(new GStruct84(-80f + x, 0f), new GStruct84(10f + x, 0f), GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0);
		gclass2.genum264_0 = (GEnum264)1;
		GClass1413 gclass3 = new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0);
		gclass2.genum264_0 = (GEnum264)1;
		GClass1413 gclass4 = gclass2.method_1();
		gclass4.int_0 = GClass1187.int_2 + 6000;
		gclass4.int_1 = GClass1187.int_2 + 8000;
		GClass1413 gclass5 = gclass3.method_1();
		gclass5.int_0 = GClass1187.int_2 + 6000;
		gclass5.int_1 = GClass1187.int_2 + 8000;
		gclass.list_0.Add(gclass2);
		gclass.list_0.Add(gclass3);
		if (!GClass1486.gclass1491_94)
		{
			gclass.list_0.Add(gclass4);
			gclass.list_0.Add(gclass5);
		}
		gclass.gstruct84_5 = new GStruct84(0f, -2f);
		GClass589.gclass1405_0.method_11(gclass);
		GClass1360 gclass6 = new GClass1360(GClass1422.smethod_1("menu-np", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(620f, 0f), 0.998f, GClass1486.gclass1491_94, GStruct88.White, "np");
		gclass6.gstruct84_5 = new GStruct84(100f, 0f);
		gclass6.list_0.Add(gclass2);
		gclass6.list_0.Add(gclass3);
		if (!GClass1486.gclass1491_94)
		{
			gclass6.list_0.Add(gclass4);
			gclass6.list_0.Add(gclass5);
		}
		GClass589.gclass1405_0.method_11(gclass6);
		GStruct84 gstruct84_ = new GStruct84(0f, 20f);
		foreach (GClass1357 gclass7 in GClass589.gclass1405_0.method_15("b"))
		{
			GClass1360 gclass8 = (GClass1360)gclass7;
			gclass8.list_0.Clear();
			gclass2 = new GClass1413(gclass8.gstruct84_1, gclass8.gstruct84_0 + gstruct84_, GClass1187.int_2, GClass1187.int_2 + 400, (GEnum264)0);
			gclass3 = gclass2.method_1();
			gclass3.gstruct84_1 = gclass8.gstruct84_0;
			gclass3.int_0 = GClass1187.int_2 + 7600;
			gclass3.int_1 = GClass1187.int_2 + 8000;
			gclass8.list_0.Add(gclass2);
			if (!GClass1486.gclass1491_94)
			{
				gclass8.list_0.Add(gclass3);
			}
		}
	}

	// Token: 0x04003ECD RID: 16077
	private static readonly Stack<string> stack_0 = new Stack<string>();

	// Token: 0x04003ECE RID: 16078
	private static readonly Stack<string> stack_1 = new Stack<string>();

	// Token: 0x04003ECF RID: 16079
	private static List<GClass1051> list_0 = new List<GClass1051>();

	// Token: 0x04003ED0 RID: 16080
	internal static readonly GClass1405 gclass1405_0 = new GClass1405(true);

	// Token: 0x04003ED1 RID: 16081
	private readonly GClass1360 gclass1360_0;

	// Token: 0x04003ED2 RID: 16082
	private readonly GClass1360 gclass1360_1;

	// Token: 0x04003ED3 RID: 16083
	private bool bool_0;

	// Token: 0x04003ED4 RID: 16084
	private static bool bool_1 = true;

	// Token: 0x02000BB5 RID: 2997
	[Serializable]
	public sealed class GClass1534
	{
		// Token: 0x04003ED5 RID: 16085
		public static readonly GClass589.GClass1534 instance = new GClass589.GClass1534();

		// Token: 0x04003ED6 RID: 16086
		public static Action<GClass1357> action;

		// Token: 0x04003ED7 RID: 16087
		public static Action<GClass1357> action2;
	}

	// Token: 0x02000BB6 RID: 2998
	public sealed class GClass1535
	{
		// Token: 0x06005296 RID: 21142 RVA: 0x000392FE File Offset: 0x000374FE
		internal void method_0(object sender, EventArgs e)
		{
			if (this.gclass555_0.gclass1051_0 != null)
			{
				this.gclass589_0.bool_0 = false;
			}
		}

		// Token: 0x04003ED8 RID: 16088
		public GClass555 gclass555_0;

		// Token: 0x04003ED9 RID: 16089
		public GClass589 gclass589_0;
	}
}
