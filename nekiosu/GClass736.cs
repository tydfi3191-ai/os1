using System;
using System.Security.Cryptography;

// Token: 0x0200089C RID: 2204
public sealed class GClass736 : GClass733
{
	// Token: 0x06003F1E RID: 16158 RVA: 0x001992FC File Offset: 0x001974FC
	public GClass736() : base(true)
	{
		this.Initialize();
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.OnClick), GEnum192.Highest, (GEnum193)1);
	}

	// Token: 0x06003F1F RID: 16159 RVA: 0x0002CF7D File Offset: 0x0002B17D
	internal int method_0()
	{
		return this.int_2;
	}

	// Token: 0x06003F20 RID: 16160 RVA: 0x0002CF85 File Offset: 0x0002B185
	internal void method_1(int int_4)
	{
		if (this.int_2 != int_4)
		{
			this.int_2 = int_4;
			this.Show();
		}
	}

	// Token: 0x06003F21 RID: 16161 RVA: 0x00199390 File Offset: 0x00197590
	private bool OnClick(object object_0, EventArgs eventArgs_0)
	{
		if (this.gclass1360_4 != null && this.gclass1360_4.float_3 == 1f)
		{
			if (this.gclass1360_4.IsHovered())
			{
				GClass1405 gclass = this.gclass1405_1;
				GClass1360 gclass2 = new GClass1360("coins-error", new GStruct84(0f, 0f), (GEnum199)7, GEnum275.Centre, (GEnum196)10)
				{
					float_0 = 0.9f,
					float_2 = 1.4f
				};
				GClass1360 gclass3 = gclass2;
				gclass.method_11(gclass2);
				gclass3.bool_0 = false;
				gclass3.method_15(5000, (GEnum264)18, 0);
				gclass3.method_24(1f, 200, (GEnum264)25);
				this.method_5();
			}
			else
			{
				this.gclass1360_4.method_15(100, (GEnum264)0, 0);
			}
			this.gclass1360_4.bool_0 = false;
			this.gclass1360_4 = null;
			return true;
		}
		return false;
	}

	// Token: 0x06003F22 RID: 16162 RVA: 0x00199464 File Offset: 0x00197664
	internal override void Initialize()
	{
		base.Initialize();
		GClass1405 gclass1405_ = this.gclass1405_0;
		GClass1360 gclass = new GClass1360("coins-buy", new GStruct84(-35f, -10f), (GEnum199)7, GEnum275.Centre, (GEnum196)7)
		{
			float_0 = 0.88f
		};
		GClass1360 gclass1357_ = gclass;
		this.gclass1360_2 = gclass;
		gclass1405_.method_11(gclass1357_);
		GClass1405 gclass1405_2 = this.gclass1405_0;
		GClass1360 gclass2 = new GClass1360("coins-bg", new GStruct84(0f, -10f), (GEnum199)7, GEnum275.Centre, (GEnum196)7)
		{
			float_0 = 0.9f
		};
		gclass1357_ = gclass2;
		this.gclass1360_0 = gclass2;
		gclass1405_2.method_11(gclass1357_);
		GClass1405 gclass1405_3 = this.gclass1405_0;
		GClass1360 gclass3 = new GClass1360("coins", new GStruct84(0f, -15f), (GEnum199)7, GEnum275.Centre, (GEnum196)7)
		{
			float_0 = 0.98f,
			float_2 = 0.55f
		};
		gclass1357_ = gclass3;
		this.gclass1360_1 = gclass3;
		gclass1405_3.method_11(gclass1357_);
		this.gclass1360_2.method_2(new EventHandler(this.method_2));
		this.gclass1360_2.bool_1 = true;
		this.gclass1360_2.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.HotPink, 0, 100);
		GClass1405 gclass1405_4 = this.gclass1405_0;
		GClass1367 gclass4 = new GClass1367(string.Empty, 16f, new GStruct84(0f, 0f), 1f, true, GStruct88.White);
		gclass4.genum196_0 = (GEnum196)7;
		gclass4.genum275_0 = GEnum275.Centre;
		gclass4.method_62(false);
		GClass1367 gclass1357_2 = gclass4;
		this.gclass1367_0 = gclass4;
		gclass1405_4.method_11(gclass1357_2);
		this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass736.GClass1198.coinsOverlayCallbacks.method_0));
		GClass1298 gclass5 = new GClass1298(string.Format(GClass526.string_2 + "/web/coins.php?action=check&u={0}&h={1}&c={2}&cs={3}", new object[]
		{
			GClass1486.gclass1494_23,
			GClass1486.gclass1276_0.method_0(GEnum180.Hashed),
			this.method_0(),
			this.method_7()
		}), Array.Empty<object>());
		gclass5.method_8(new GClass1298.GDelegate105(this.method_4));
		gclass5.Start();
	}

	// Token: 0x06003F23 RID: 16163 RVA: 0x00199660 File Offset: 0x00197860
	private void method_2(object sender, EventArgs e)
	{
		if (this.gclass1360_4 != null)
		{
			this.gclass1360_4.bool_0 = false;
			this.gclass1360_4 = null;
		}
		GClass1405 gclass = this.gclass1405_1;
		GClass1360 gclass2 = new GClass1360("coins-dialog", new GStruct84(0f, 0f), (GEnum199)7, GEnum275.Centre, (GEnum196)10);
		gclass2.float_0 = 0.9f;
		GClass1360 gclass1357_ = gclass2;
		this.gclass1360_4 = gclass2;
		gclass.method_11(gclass1357_);
		this.gclass1360_4.method_2(delegate(object sender, EventArgs e)
		{
		});
		this.gclass1360_4.method_14(100);
		this.gclass1360_4.bool_1 = true;
	}

	// Token: 0x06003F24 RID: 16164 RVA: 0x00199708 File Offset: 0x00197908
	private void Show()
	{
		if (!GClass1187.smethod_6())
		{
			return;
		}
		if (this.int_3 >= 0)
		{
			if (this.int_2 < 5)
			{
				this.gclass1360_2.FadeIn(300, (GEnum264)0, 0);
			}
			this.int_3 = GClass1187.int_2;
			return;
		}
		GClass1187.gclass621_0.method_1(new GDelegate130(this.method_8), 500, false);
	}

	// Token: 0x06003F25 RID: 16165 RVA: 0x0019976C File Offset: 0x0019796C
	private void Hide()
	{
		if (this.int_3 >= 0)
		{
			this.int_3 = -1;
			this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass736.GClass1198.coinsOverlayCallbacks.method_2));
			this.gclass1360_1.method_15(300, (GEnum264)0, 0);
			this.gclass1367_0.method_15(300, (GEnum264)0, 0);
			this.gclass1360_2.method_15(300, (GEnum264)0, 0);
			GClass1187.gclass621_0.method_1(delegate
			{
				this.gclass1360_0.method_15(300, (GEnum264)0, 0);
			}, 200, false);
		}
	}

	// Token: 0x06003F26 RID: 16166 RVA: 0x001997FC File Offset: 0x001979FC
	internal bool method_3()
	{
		if (!GClass1187.smethod_6())
		{
			return true;
		}
		int num = this.method_0();
		this.method_1(num - 1);
		GClass1298 gclass = new GClass1298(string.Format(GClass526.string_2 + "/web/coins.php?action=use&u={0}&h={1}&c={2}&cs={3}", new object[]
		{
			GClass1486.gclass1494_23,
			GClass1486.gclass1276_0.method_0(GEnum180.Hashed),
			this.method_0(),
			this.method_7()
		}), Array.Empty<object>());
		gclass.method_8(new GClass1298.GDelegate105(this.method_4));
		gclass.Start();
		return true;
	}

	// Token: 0x06003F27 RID: 16167 RVA: 0x0019988C File Offset: 0x00197A8C
	private void method_4(GClass1298 gclass1298_0, Exception exception_0)
	{
		GClass736.GClass1199 coinCountResponse = new GClass736.GClass1199();
		coinCountResponse.gclass736_0 = this;
		coinCountResponse.gclass1298_0 = gclass1298_0;
		GClass1187.gclass621_0.method_1(delegate
		{
			coinCountResponse.gclass736_0.method_1(int.Parse(coinCountResponse.gclass1298_0.method_11(), GClass1187.numberFormatInfo_0));
		}, Math.Max(0, GClass570.int_4 - GClass1187.int_2), false);
	}

	// Token: 0x06003F28 RID: 16168 RVA: 0x001998EC File Offset: 0x00197AEC
	internal bool method_5()
	{
		if (!GClass1187.smethod_6())
		{
			return true;
		}
		GClass1298 gclass = new GClass1298(string.Format(GClass526.string_2 + "/web/coins.php?action=recharge&u={0}&h={1}&c={2}&cs={3}", new object[]
		{
			GClass1486.gclass1494_23,
			GClass1486.gclass1276_0.method_0(GEnum180.Hashed),
			this.method_0(),
			this.method_7()
		}), Array.Empty<object>());
		gclass.method_8(new GClass1298.GDelegate105(this.method_4));
		gclass.method_8(new GClass1298.GDelegate105(GClass736.GClass1198.coinsOverlayCallbacks.method_3));
		gclass.Start();
		return true;
	}

	// Token: 0x06003F29 RID: 16169 RVA: 0x00199984 File Offset: 0x00197B84
	internal bool method_6()
	{
		GClass736.GClass1197 gclass = new GClass736.GClass1197();
		if (!GClass1187.smethod_6())
		{
			return true;
		}
		gclass.gclass1360_1 = this.gclass1360_3.Clone();
		gclass.gclass1360_1.gstruct84_1 = GClass1328.gstruct84_0 / GClass1187.gclass1433_0.method_2();
		gclass.gclass1360_1.float_0 = 0.99f;
		gclass.gclass1360_1.method_15(1500, (GEnum264)0, 0);
		this.gclass1405_1.method_11(gclass.gclass1360_1);
		this.gclass1385_0.method_1(gclass.gclass1360_1, new GStruct84?(new GStruct84((float)GClass1545.smethod_2() * 100f, (float)GClass1545.smethod_2() * -100f)), false);
		gclass.gclass1360_0 = this.gclass1360_3.Clone();
		gclass.gclass1360_0.bool_7 = true;
		gclass.gclass1360_0.method_28(new GDelegate130(gclass.method_0));
		gclass.gclass1360_0.method_15(500, (GEnum264)0, 0);
		this.gclass1405_1.method_11(gclass.gclass1360_0);
		GClass1519.smethod_23("coins-earn", 80, (GEnum199)3, false);
		int num = this.method_0();
		this.method_1(num + 1);
		GClass1298 gclass2 = new GClass1298(string.Format(GClass526.string_2 + "/web/coins.php?action=earn&u={0}&h={1}&c={2}&cs={3}", new object[]
		{
			GClass1486.gclass1494_23,
			GClass1486.gclass1276_0.method_0(GEnum180.Hashed),
			this.method_0(),
			this.method_7()
		}), Array.Empty<object>());
		gclass2.method_8(new GClass1298.GDelegate105(this.method_4));
		gclass2.Start();
		return true;
	}

	// Token: 0x06003F2A RID: 16170 RVA: 0x0002CF9D File Offset: 0x0002B19D
	internal override void Draw()
	{
		base.Draw();
		this.gclass1405_1.method_21();
	}

	// Token: 0x06003F2B RID: 16171 RVA: 0x00199B18 File Offset: 0x00197D18
	internal override void Update()
	{
		if (this.int_3 >= 0 && GClass1187.int_2 > this.int_3 + this.int_0)
		{
			this.Hide();
		}
		if (this.gclass1360_2.IsHovered())
		{
			this.Show();
		}
		if (this.gclass1367_0.float_3 == 1f && this.int_2 != this.int_1)
		{
			if (this.int_2 > this.int_1)
			{
				this.int_1++;
			}
			else
			{
				GClass1519.smethod_23("coins-use", 100, (GEnum199)3, false);
				GClass1360 gclass = this.gclass1360_3.Clone();
				gclass.gstruct84_1 = new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 35f);
				gclass.float_2 = 0.5f;
				gclass.float_0 = 0.5f;
				gclass.method_15(1000, (GEnum264)0, 0);
				this.gclass1405_0.method_11(gclass);
				this.gclass1385_0.method_1(gclass, null, false);
				this.int_1--;
			}
			this.gclass1367_0.SetText(this.int_1.ToString(GClass1187.numberFormatInfo_0));
			this.gclass1367_0.method_61((this.int_1 > 0) ? GStruct88.Gray : GStruct88.Red);
			this.Show();
		}
		base.Update();
		this.gclass1385_0.method_2();
	}

	// Token: 0x06003F2C RID: 16172 RVA: 0x00199C80 File Offset: 0x00197E80
	private string method_7()
	{
		string s = GClass1486.gclass1494_23 + this.int_2.ToString() + "osuycoins";
		byte[] array = GClass1547.utf8Encoding_0.GetBytes(s);
		MD5 md5_ = GClass1547.md5_0;
		string result;
		lock (md5_)
		{
			try
			{
				array = GClass1547.md5_0.ComputeHash(array);
				goto IL_67;
			}
			catch (Exception)
			{
				result = "fail";
			}
		}
		return result;
		IL_67:
		char[] array2 = new char[array.Length * 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ToString("x2", GClass1547.numberFormatInfo_0).CopyTo(0, array2, i * 2, 2);
		}
		return new string(array2);
	}

	// Token: 0x06003F2D RID: 16173 RVA: 0x00199D5C File Offset: 0x00197F5C
	private void method_8()
	{
		this.int_3 = GClass1187.int_2;
		this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass736.GClass1198.coinsOverlayCallbacks.method_1));
		this.gclass1360_0.FadeIn(300, (GEnum264)0, 0);
		GClass1187.gclass621_0.method_1(new GDelegate130(this.method_9), 300, false);
	}

	// Token: 0x06003F2E RID: 16174 RVA: 0x00199DC4 File Offset: 0x00197FC4
	private void method_9()
	{
		this.gclass1360_1.FadeIn(300, (GEnum264)0, 0);
		this.gclass1367_0.FadeIn(300, (GEnum264)0, 0);
		if (this.int_2 < 5)
		{
			this.gclass1360_2.FadeIn(300, (GEnum264)0, 0);
		}
	}

	// Token: 0x04002E29 RID: 11817
	private int int_0 = 3000;

	// Token: 0x04002E2A RID: 11818
	private GClass1360 gclass1360_0;

	// Token: 0x04002E2B RID: 11819
	private GClass1360 gclass1360_1;

	// Token: 0x04002E2C RID: 11820
	private GClass1367 gclass1367_0;

	// Token: 0x04002E2D RID: 11821
	private GClass1360 gclass1360_2;

	// Token: 0x04002E2E RID: 11822
	private GClass1385 gclass1385_0 = new GClass1385();

	// Token: 0x04002E2F RID: 11823
	private GClass1360 gclass1360_3 = new GClass1360("coin", new GStruct84(0f, 0f), (GEnum199)7, GEnum275.Centre, (GEnum196)6)
	{
		float_2 = 0.8f
	};

	// Token: 0x04002E30 RID: 11824
	private GClass1405 gclass1405_1 = new GClass1405(true)
	{
		bool_15 = true
	};

	// Token: 0x04002E31 RID: 11825
	private int int_1;

	// Token: 0x04002E32 RID: 11826
	private int int_2 = -1;

	// Token: 0x04002E33 RID: 11827
	private int int_3 = -1;

	// Token: 0x04002E34 RID: 11828
	private GClass1360 gclass1360_4;

	// Token: 0x0200089D RID: 2205
	public sealed class GClass1197
	{
		// Token: 0x06003F30 RID: 16176 RVA: 0x0002CFC5 File Offset: 0x0002B1C5
		internal void method_0()
		{
			this.gclass1360_0.gstruct84_1 = this.gclass1360_1.gstruct84_1;
		}

		// Token: 0x04002E35 RID: 11829
		public GClass1360 gclass1360_0;

		// Token: 0x04002E36 RID: 11830
		public GClass1360 gclass1360_1;
	}

	// Token: 0x0200089E RID: 2206
	[Serializable]
	public sealed class GClass1198
	{
		// Token: 0x06003F32 RID: 16178 RVA: 0x0002CFDD File Offset: 0x0002B1DD
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.float_3 = 0f;
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x0002CFEA File Offset: 0x0002B1EA
		internal void method_1(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_21(new GStruct84(0f, 35f), 500, (GEnum264)1);
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x0002D007 File Offset: 0x0002B207
		internal void method_2(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_21(new GStruct84(0f, -35f), 500, (GEnum264)2);
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x0002D024 File Offset: 0x0002B224
		internal void method_3(GClass1298 gclass1298_0, Exception exception_0)
		{
			GClass1519.smethod_23("coins-recharge", 100, (GEnum199)3, false);
		}

		// Token: 0x04002E37 RID: 11831
		public static readonly GClass736.GClass1198 coinsOverlayCallbacks = new GClass736.GClass1198();

		// Token: 0x04002E38 RID: 11832
		public static Action<GClass1357> action;

		// Token: 0x04002E39 RID: 11833
		public static EventHandler eventHandler;

		// Token: 0x04002E3A RID: 11834
		public static Action<GClass1357> action2;

		// Token: 0x04002E3B RID: 11835
		public static Action<GClass1357> action3;

		// Token: 0x04002E3C RID: 11836
		public static GClass1298.GDelegate105 requestCompletedHandler;
	}

	// Token: 0x0200089F RID: 2207
	public sealed class GClass1199
	{
		// Token: 0x06003F38 RID: 16184 RVA: 0x0002D041 File Offset: 0x0002B241
		internal void Apply()
		{
			this.gclass736_0.method_1(int.Parse(this.gclass1298_0.method_11(), GClass1187.numberFormatInfo_0));
		}

		// Token: 0x04002E3D RID: 11837
		public GClass736 gclass736_0;

		// Token: 0x04002E3E RID: 11838
		public GClass1298 gclass1298_0;
	}
}
