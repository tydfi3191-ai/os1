using System;
using System.Diagnostics;

// Token: 0x020008A2 RID: 2210
public sealed class GClass737 : GClass733
{
	// Token: 0x06003F3F RID: 16191 RVA: 0x0002D09B File Offset: 0x0002B29B
	internal GClass737() : base(true)
	{
		this.method_1(true);
		this.gclass1467_0 = new GClass1467();
		Debug.Listeners.Remove("Default");
		Debug.Listeners.Add(this.gclass1467_0);
	}

	// Token: 0x06003F40 RID: 16192 RVA: 0x0002D0D6 File Offset: 0x0002B2D6
	internal bool method_0()
	{
		return this.bool_1;
	}

	// Token: 0x06003F41 RID: 16193 RVA: 0x0002D0DE File Offset: 0x0002B2DE
	internal void method_1(bool bool_2)
	{
		this.bool_1 = bool_2;
	}

	// Token: 0x06003F42 RID: 16194 RVA: 0x0002D0E7 File Offset: 0x0002B2E7
	internal void method_2()
	{
		this.method_1(!this.method_0());
		GClass1233.smethod_3("Debug messages are now " + (this.method_0() ? "visible" : "hidden") + ". Press F11 to toggle.");
	}

	// Token: 0x06003F43 RID: 16195 RVA: 0x00199E10 File Offset: 0x00198010
	internal override void Update()
	{
		base.Update();
		if (this.gclass1405_0 != null)
		{
			this.gclass1405_0.float_0 = (this.method_0() > false);
		}
		foreach (string text in this.gclass1467_0.method_0())
		{
			GClass737.GClass1200 gclass = new GClass737.GClass1200();
			if (text != null && text.Length != 0)
			{
				GClass1479.smethod_4(text, GEnum206.Debug, (GEnum245)0);
				GClass1367 gclass2 = new GClass1367(text, 9f, GClass737.gstruct84_0, 1f, true, GStruct88.White);
				gclass2.genum196_0 = (GEnum196)12;
				gclass2.genum275_0 = GEnum275.BottomLeft;
				gclass2.bool_20 = false;
				gclass2.method_57(GClass737.gstruct88_1);
				gclass2.bool_17 = false;
				gclass2.method_62(true);
				gclass.gclass1367_0 = gclass2;
				this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(gclass.method_0));
				if (this.gclass1405_0.list_2.Count > 0 && this.gclass1405_0.list_2[0].gstruct84_1.Y > 480f)
				{
					this.gclass1405_0.Remove(this.gclass1405_0.list_2[0]);
				}
				this.gclass1405_0.method_11(gclass.gclass1367_0);
				GClass1187.gclass621_0.method_1(new GDelegate130(gclass.method_1), gclass.gclass1367_0.GetText().Length * 100, false);
				GClass1187.gclass621_0.method_1(new GDelegate130(gclass.method_2), 320, false);
			}
		}
	}

	// Token: 0x04002E42 RID: 11842
	private static GStruct84 gstruct84_0 = new GStruct84(0f, 0f);

	// Token: 0x04002E43 RID: 11843
	private static GStruct88 gstruct88_0 = new GStruct88(0, 0, 0, 180);

	// Token: 0x04002E44 RID: 11844
	private static GStruct88 gstruct88_1 = new GStruct88(50, 176, byte.MaxValue, 180);

	// Token: 0x04002E45 RID: 11845
	private GClass1467 gclass1467_0;

	// Token: 0x04002E46 RID: 11846
	private bool bool_1;

	// Token: 0x020008A3 RID: 2211
	public sealed class GClass1200
	{
		// Token: 0x06003F45 RID: 16197 RVA: 0x0002D120 File Offset: 0x0002B320
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.gstruct84_1.Y = gclass1357_0.gstruct84_1.Y + (GClass737.gstruct84_0.Y + this.gclass1367_0.GetTextSize().Y / 0.625f / GClass1187.gclass1433_0.method_2());
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x0019A018 File Offset: 0x00198218
		internal void method_1()
		{
			this.gclass1367_0.bool_0 = false;
			this.gclass1367_0.method_15(200, (GEnum264)18, 0);
			this.gclass1367_0.method_19(0f - this.gclass1367_0.GetTextSize().X, 200, (GEnum264)18);
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x0002D15D File Offset: 0x0002B35D
		internal void method_2()
		{
			this.gclass1367_0.method_57(GClass737.gstruct88_0);
		}

		// Token: 0x04002E47 RID: 11847
		public GClass1367 gclass1367_0;
	}
}
