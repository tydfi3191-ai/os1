using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using OpenTK.Graphics.ES20;

// Token: 0x02000811 RID: 2065
[Attribute2]
internal sealed class Class114 : IDisposable
{
	// Token: 0x06003C1A RID: 15386 RVA: 0x00191568 File Offset: 0x0018F768
	internal Class114(GClass1095 gclass1095_1)
	{
		this.gclass1095_0 = gclass1095_1;
	}

	// Token: 0x06003C1B RID: 15387 RVA: 0x0002B2C1 File Offset: 0x000294C1
	internal void method_0()
	{
		this.bool_0 = true;
		this.bool_1 = false;
	}

	// Token: 0x06003C1C RID: 15388 RVA: 0x0002B2D1 File Offset: 0x000294D1
	internal void Refresh()
	{
		if (!this.bool_1)
		{
			return;
		}
		this.bool_5 = true;
		this.method_11(this.int_7);
	}

	// Token: 0x06003C1D RID: 15389 RVA: 0x001915B8 File Offset: 0x0018F7B8
	internal void method_1()
	{
		if (!GControl1.bool_6 || GClass1187.bool_2 || this.gclass1095_0.gclass1405_0 == null)
		{
			return;
		}
		int num = GClass1519.int_4;
		if (this.bool_0)
		{
			this.method_4(num);
		}
		if (!this.bool_1)
		{
			return;
		}
		if (GClass1187.gclass1433_0.int_0 != this.int_10 || GClass1187.gclass1433_0.int_1 != this.int_11)
		{
			this.method_9();
			this.bool_4 = false;
			this.method_11(this.int_7);
		}
		this.method_7(num);
		bool flag;
		if ((flag = (num < this.int_9 - 1000 || num > this.int_9 + 1000)) || (!this.bool_4 && num + 5000 >= this.method_2()))
		{
			int num2 = this.method_3(num + 10000, 0);
			if (flag || num2 != this.int_7)
			{
				this.method_8(num2);
				this.bool_4 = false;
				this.bool_5 = false;
				this.method_11(this.int_7);
			}
		}
		this.int_9 = num;
		if (!flag && !GClass567.bool_65)
		{
			if (!this.bool_4)
			{
				this.method_13(2500, 12);
				if (this.bool_3 && this.int_12 == this.int_7)
				{
					this.method_12();
					this.method_11(this.method_3(this.method_2() + 5000, this.int_7));
				}
			}
			else if (this.bool_5)
			{
				this.method_13(2500, 12);
				if (this.bool_3 && this.int_12 == this.int_7)
				{
					this.bool_5 = false;
					this.method_12();
					this.method_11(this.method_3(this.method_2() + 5000, this.int_7));
				}
			}
			else if (this.int_7 < this.list_0.Count && num + 5000 >= this.method_2() && this.int_12 > this.int_7)
			{
				while (!this.bool_3)
				{
					this.method_13(2500, 12);
				}
				this.method_8(this.int_12);
				this.method_12();
				this.method_11(this.method_3(this.method_2() + 5000, this.int_7));
			}
			else
			{
				this.method_13(500, 4);
			}
			this.method_14(num);
			return;
		}
	}

	// Token: 0x06003C1E RID: 15390 RVA: 0x0002B2EF File Offset: 0x000294EF
	private int method_2()
	{
		if (this.int_7 >= this.list_0.Count)
		{
			return int.MaxValue;
		}
		return this.list_0[this.int_7].int_0;
	}

	// Token: 0x06003C1F RID: 15391 RVA: 0x00191824 File Offset: 0x0018FA24
	private int method_3(int int_14, int int_15)
	{
		int i = Math.Max(0, int_15);
		int num = this.list_0.Count;
		while (i < num)
		{
			int num2 = (i + num) / 2;
			if (this.list_0[num2].int_0 < int_14)
			{
				i = num2 + 1;
			}
			else
			{
				num = num2;
			}
		}
		return i;
	}

	// Token: 0x06003C20 RID: 15392 RVA: 0x00191870 File Offset: 0x0018FA70
	private void method_4(int int_14)
	{
		this.bool_0 = false;
		GClass1405 gclass1405_ = this.gclass1095_0.gclass1405_0;
		this.list_0 = this.gclass1095_0.list_3;
		if (this.list_0 == null)
		{
			return;
		}
		this.dictionary_0.Clear();
		this.list_1.Clear();
		for (int i = 0; i < this.list_0.Count; i++)
		{
			foreach (GClass1360 gclass in this.list_0[i].list_1)
			{
				if (gclass != null)
				{
					this.dictionary_0[gclass] = i;
				}
			}
		}
		this.int_8 = this.method_3(int_14 + 10000, 0);
		this.int_7 = this.int_8;
		this.method_6(gclass1405_);
		List<GClass1357> list = new List<GClass1357>();
		List<GClass1357> obj = gclass1405_.list_2;
		lock (obj)
		{
			foreach (GClass1357 gclass2 in gclass1405_.list_2)
			{
				int num;
				if (this.dictionary_0.TryGetValue(gclass2, out num))
				{
					if (num >= this.int_7)
					{
						this.list_1.Add(gclass2);
					}
				}
				else if (gclass2.list_0.Count > 0 && Class114.smethod_0(gclass2) > int_14 + 1000)
				{
					list.Add(gclass2);
				}
			}
			HashSet<GClass1357> hashSet = new HashSet<GClass1357>(this.list_1);
			hashSet.UnionWith(list);
			gclass1405_.list_2.RemoveAll(new Predicate<GClass1357>(hashSet.Contains));
		}
		IEnumerable<GClass1357> source = list;
		Func<GClass1357, int> keySelector;
		if ((keySelector = Class114.<>O.<0>__FirstStart) == null)
		{
			keySelector = (Class114.<>O.<0>__FirstStart = new Func<GClass1357, int>(Class114.smethod_0));
		}
		this.list_2 = source.OrderBy(keySelector).ToList<GClass1357>();
		this.int_6 = 0;
		this.class151_0 = new Class114.Class151();
		gclass1405_.method_11(this.class151_0);
		this.method_9();
		this.bool_4 = false;
		this.method_11(this.int_7);
		this.int_9 = int_14;
		this.bool_1 = true;
	}

	// Token: 0x06003C21 RID: 15393 RVA: 0x00191AC0 File Offset: 0x0018FCC0
	private void method_5(int int_14)
	{
		foreach (GClass1360 gclass in this.list_0[int_14].list_1)
		{
			if (gclass != null && this.dictionary_0.ContainsKey(gclass))
			{
				this.gclass1095_0.gclass1405_0.method_11(gclass);
			}
		}
	}

	// Token: 0x06003C22 RID: 15394 RVA: 0x00191B3C File Offset: 0x0018FD3C
	private void method_6(GClass1405 gclass1405_0)
	{
		bool flag = false;
		foreach (GClass1056 gclass in this.list_0)
		{
			GClass1063 gclass2 = gclass as GClass1063;
			if (gclass2 != null)
			{
				float num = GClass1405.smethod_4((float)gclass2.int_0) - GClass1405.smethod_2((float)gclass2.int_0);
				foreach (GClass1360 gclass3 in gclass2.list_1)
				{
					if (gclass3 != null && this.hashSet_0.Add(gclass3))
					{
						gclass3.float_0 += num;
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			return;
		}
		List<GClass1357> obj = gclass1405_0.list_2;
		lock (obj)
		{
			List<GClass1357> collection = (from gclass1357_0 in gclass1405_0.list_2
			orderby gclass1357_0.float_0
			select gclass1357_0).ToList<GClass1357>();
			gclass1405_0.list_2.Clear();
			gclass1405_0.list_2.AddRange(collection);
		}
	}

	// Token: 0x06003C23 RID: 15395 RVA: 0x00191C90 File Offset: 0x0018FE90
	private static int smethod_0(GClass1357 gclass1357_0)
	{
		int num = int.MaxValue;
		foreach (GClass1413 gclass in gclass1357_0.list_0)
		{
			num = Math.Min(num, gclass.int_0);
		}
		return num;
	}

	// Token: 0x06003C24 RID: 15396 RVA: 0x00191CF4 File Offset: 0x0018FEF4
	private void method_7(int int_14)
	{
		while (this.int_6 < this.list_2.Count && Class114.smethod_0(this.list_2[this.int_6]) <= int_14 + 1000)
		{
			this.gclass1095_0.gclass1405_0.method_11(this.list_2[this.int_6]);
			this.int_6++;
		}
	}

	// Token: 0x06003C25 RID: 15397 RVA: 0x00191D68 File Offset: 0x0018FF68
	private void method_8(int int_14)
	{
		int_14 = Math.Max(this.int_8, Math.Min(this.list_0.Count, int_14));
		GClass1405 gclass1405_ = this.gclass1095_0.gclass1405_0;
		if (int_14 > this.int_7)
		{
			for (int i = this.int_7; i < int_14; i++)
			{
				this.method_5(i);
			}
		}
		else if (int_14 < this.int_7)
		{
			HashSet<GClass1357> hashSet = new HashSet<GClass1357>();
			for (int j = int_14; j < this.int_7; j++)
			{
				foreach (GClass1360 gclass in this.list_0[j].list_1)
				{
					if (gclass != null)
					{
						hashSet.Add(gclass);
					}
				}
			}
			List<GClass1357> obj = gclass1405_.list_2;
			lock (obj)
			{
				gclass1405_.list_2.RemoveAll(new Predicate<GClass1357>(hashSet.Contains));
			}
		}
		this.int_7 = int_14;
	}

	// Token: 0x06003C26 RID: 15398 RVA: 0x00191E90 File Offset: 0x00190090
	private void method_9()
	{
		Class114.Class115 @class = this.class115_0;
		if (@class != null)
		{
			@class.method_0();
		}
		Class114.Class115 class2 = this.class115_1;
		if (class2 != null)
		{
			class2.method_0();
		}
		this.int_10 = GClass1187.gclass1433_0.int_0;
		this.int_11 = GClass1187.gclass1433_0.int_1;
		this.class115_0 = this.method_10();
		this.class115_1 = this.method_10();
		this.class151_0.SetTexture(null);
	}

	// Token: 0x06003C27 RID: 15399 RVA: 0x00191F04 File Offset: 0x00190104
	private Class114.Class115 method_10()
	{
		int num = GClass1419.smethod_0(this.int_10);
		int num2 = GClass1419.smethod_0(this.int_11);
		GClass1420 gclass = new GClass1420(num, num2);
		gclass.UploadPixels(new byte[0], 0, 6408);
		gclass.FlushPendingUpload();
		int num3 = Class114.smethod_1();
		int num4 = GL.GenFramebuffer();
		GL.BindFramebuffer(36160, num4);
		GL.FramebufferTexture2D(36160, 36064, 3553, gclass.GetTextureId(), 0);
		GControl1.smethod_20(0);
		GL.BindFramebuffer(36160, num3);
		return new Class114.Class115
		{
			gclass1420_0 = gclass,
			gclass1380_0 = new GClass1380(gclass, null),
			int_0 = num4
		};
	}

	// Token: 0x06003C28 RID: 15400 RVA: 0x00191FAC File Offset: 0x001901AC
	private static int smethod_1()
	{
		int result;
		GL.GetInteger(36006, ref result);
		return result;
	}

	// Token: 0x06003C29 RID: 15401 RVA: 0x0002B320 File Offset: 0x00029520
	private void method_11(int int_14)
	{
		this.int_12 = Math.Min(this.list_0.Count, int_14);
		this.int_13 = 0;
		this.bool_2 = false;
		this.bool_3 = false;
	}

	// Token: 0x06003C2A RID: 15402 RVA: 0x00191FC8 File Offset: 0x001901C8
	private void method_12()
	{
		Class114.Class115 @class = this.class115_1;
		this.class115_1 = this.class115_0;
		this.class115_0 = @class;
		this.class151_0.SetTexture(this.class115_0.gclass1380_0);
		this.bool_4 = true;
		this.int_12 = -1;
	}

	// Token: 0x06003C2B RID: 15403 RVA: 0x00192014 File Offset: 0x00190214
	private void method_13(int int_14, int int_15)
	{
		if (this.int_12 >= 0 && !this.bool_3)
		{
			List<GClass1357> list = new List<GClass1357>();
			List<GClass1058> list2 = new List<GClass1058>();
			int num = 0;
			int num2 = this.int_13;
			while (num2 < this.list_1.Count && list.Count < int_14 && list2.Count < int_15 && num < 40000)
			{
				GClass1357 gclass = this.list_1[num2];
				int num3;
				if (!gclass.method_7() && this.dictionary_0.TryGetValue(gclass, out num3) && num3 >= this.int_12)
				{
					list.Add(gclass);
					GClass1058 gclass2 = this.list_0[num3] as GClass1058;
					if (gclass2 != null && gclass2.gclass1360_2 == gclass)
					{
						list2.Add(gclass2);
					}
				}
				num2++;
				num++;
			}
			GClass1058.bool_18 = true;
			try
			{
				foreach (GClass1058 gclass3 in list2)
				{
					gclass3.PrepareRendering();
				}
			}
			finally
			{
				GClass1058.bool_18 = false;
			}
			Rectangle rectangle_ = GControl1.rectangle_1;
			Rectangle rectangle_2 = GControl1.rectangle_2;
			int num4 = Class114.smethod_1();
			GL.BindFramebuffer(36160, this.class115_1.int_0);
			int width_ = this.class115_1.gclass1420_0.GetWidth_10758();
			int height_ = this.class115_1.gclass1420_0.GetHeight_10756();
			GControl1.smethod_15(new Rectangle?(new Rectangle(0, 0, width_, height_)));
			GControl1.smethod_16(new Rectangle?(new Rectangle(0, height_, width_, -height_)));
			GControl1.smethod_14(null);
			if (!this.bool_2)
			{
				GL.ClearColor(0f, 0f, 0f, 0f);
				GL.Clear(16384);
				this.bool_2 = true;
			}
			GClass1405 gclass1405_ = this.gclass1095_0.gclass1405_0;
			float float_ = gclass1405_.float_1;
			float num5 = gclass1405_.float_0;
			gclass1405_.float_1 = 0f;
			gclass1405_.float_0 = 1f;
			gclass1405_.method_30();
			GL.BlendFuncSeparate(770, 771, 1, 771);
			try
			{
				foreach (GClass1357 gclass4 in list)
				{
					if (gclass4.Update() == (GEnum273)0)
					{
						gclass4.Draw();
					}
				}
			}
			finally
			{
				gclass1405_.float_1 = float_;
				gclass1405_.float_0 = num5;
				gclass1405_.method_31();
				GControl1.smethod_21();
				GL.BindFramebuffer(36160, num4);
				GControl1.smethod_15(new Rectangle?(rectangle_));
				GControl1.smethod_16(new Rectangle?(rectangle_2));
				GControl1.smethod_14(null);
			}
			foreach (GClass1058 gclass5 in list2)
			{
				gclass5.method_32();
				gclass5.method_31();
			}
			this.int_13 = num2;
			if (num2 >= this.list_1.Count)
			{
				this.bool_3 = true;
			}
			return;
		}
	}

	// Token: 0x06003C2C RID: 15404 RVA: 0x00192360 File Offset: 0x00190560
	private void method_14(int int_14)
	{
		int num = this.method_3(int_14 - 2000, 0);
		while (num < this.int_7 && num < this.list_0.Count)
		{
			GClass1056 gclass = this.list_0[num];
			if (gclass.bool_6 && !this.gclass1095_0.list_4.Contains(gclass))
			{
				gclass.PrepareRendering();
			}
			num++;
		}
	}

	// Token: 0x06003C2D RID: 15405 RVA: 0x0002B34E File Offset: 0x0002954E
	public void Dispose()
	{
		Class114.Class115 @class = this.class115_0;
		if (@class != null)
		{
			@class.method_0();
		}
		Class114.Class115 class2 = this.class115_1;
		if (class2 != null)
		{
			class2.method_0();
		}
		this.class115_0 = null;
		this.class115_1 = null;
		this.bool_1 = false;
	}

	// Token: 0x04002C55 RID: 11349
	private const int int_0 = 5000;

	// Token: 0x04002C56 RID: 11350
	private const int int_1 = 500;

	// Token: 0x04002C57 RID: 11351
	private const int int_2 = 2500;

	// Token: 0x04002C58 RID: 11352
	private const int int_3 = 4;

	// Token: 0x04002C59 RID: 11353
	private const int int_4 = 12;

	// Token: 0x04002C5A RID: 11354
	private const int int_5 = 40000;

	// Token: 0x04002C5B RID: 11355
	private const float float_0 = 0.2f;

	// Token: 0x04002C5C RID: 11356
	private readonly GClass1095 gclass1095_0;

	// Token: 0x04002C5D RID: 11357
	private bool bool_0;

	// Token: 0x04002C5E RID: 11358
	private bool bool_1;

	// Token: 0x04002C5F RID: 11359
	private List<GClass1056> list_0;

	// Token: 0x04002C60 RID: 11360
	private readonly Dictionary<GClass1357, int> dictionary_0 = new Dictionary<GClass1357, int>();

	// Token: 0x04002C61 RID: 11361
	private readonly List<GClass1357> list_1 = new List<GClass1357>();

	// Token: 0x04002C62 RID: 11362
	private List<GClass1357> list_2 = new List<GClass1357>();

	// Token: 0x04002C63 RID: 11363
	private int int_6;

	// Token: 0x04002C64 RID: 11364
	private int int_7;

	// Token: 0x04002C65 RID: 11365
	private int int_8;

	// Token: 0x04002C66 RID: 11366
	private int int_9;

	// Token: 0x04002C67 RID: 11367
	private int int_10;

	// Token: 0x04002C68 RID: 11368
	private int int_11;

	// Token: 0x04002C69 RID: 11369
	private Class114.Class115 class115_0;

	// Token: 0x04002C6A RID: 11370
	private Class114.Class115 class115_1;

	// Token: 0x04002C6B RID: 11371
	private Class114.Class151 class151_0;

	// Token: 0x04002C6C RID: 11372
	private int int_12 = -1;

	// Token: 0x04002C6D RID: 11373
	private int int_13;

	// Token: 0x04002C6E RID: 11374
	private bool bool_2;

	// Token: 0x04002C6F RID: 11375
	private bool bool_3;

	// Token: 0x04002C70 RID: 11376
	private bool bool_4;

	// Token: 0x04002C71 RID: 11377
	private bool bool_5;

	// Token: 0x04002C72 RID: 11378
	private readonly HashSet<GClass1357> hashSet_0 = new HashSet<GClass1357>();

	// Token: 0x02000812 RID: 2066
	[Attribute2]
	private sealed class Class115
	{
		// Token: 0x06003C2E RID: 15406 RVA: 0x001923C8 File Offset: 0x001905C8
		internal void method_0()
		{
			if (this.int_0 != -1)
			{
				int id = this.int_0;
				GClass1187.gclass621_0.Schedule(delegate()
				{
					GL.DeleteFramebuffer(id);
				}, false);
			}
			this.int_0 = -1;
			GClass1380 gclass = this.gclass1380_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.gclass1380_0 = null;
			this.gclass1420_0 = null;
		}

		// Token: 0x04002C73 RID: 11379
		internal GClass1420 gclass1420_0;

		// Token: 0x04002C74 RID: 11380
		internal GClass1380 gclass1380_0;

		// Token: 0x04002C75 RID: 11381
		internal int int_0 = -1;
	}

	// Token: 0x02000814 RID: 2068
	[Attribute2]
	private sealed class Class151 : GClass1360
	{
		// Token: 0x06003C32 RID: 15410 RVA: 0x00192430 File Offset: 0x00190630
		internal Class151() : base(null, (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.2f, true, GStruct88.White, null)
		{
			this.bool_6 = false;
		}

		// Token: 0x06003C33 RID: 15411 RVA: 0x00192460 File Offset: 0x00190660
		public override bool Draw()
		{
			if (this.GetTexture() != null && GClass1405.gclass1405_0 != null)
			{
				GClass1405.gclass1405_0.method_29(false);
				GClass1405.gclass1405_0.method_28().method_5();
				GControl1.smethod_22(1, 771);
				bool result = base.Draw();
				GClass1405.gclass1405_0.method_28().method_5();
				GControl1.smethod_22(770, 771);
				return result;
			}
			return false;
		}
	}

	// Token: 0x02000815 RID: 2069
	[Attribute2]
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04002C77 RID: 11383
		public static Func<GClass1357, int> <0>__FirstStart;
	}
}
