using System;
using System.Collections.Generic;

// Token: 0x020004E3 RID: 1251
[Attribute2]
public sealed class GClass576 : GClass562
{
	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06002659 RID: 9817 RVA: 0x0001E08E File Offset: 0x0001C28E
	internal GClass1405 Layer
	{
		get
		{
			return this.gclass1405_0;
		}
	}

	// Token: 0x0600265A RID: 9818 RVA: 0x0001E096 File Offset: 0x0001C296
	public GClass576() : base(GClass1187.gclass1187_0)
	{
		this.gclass1405_0 = new GClass1405(true);
		this.Initialize();
	}

	// Token: 0x0600265B RID: 9819 RVA: 0x0001E0C0 File Offset: 0x0001C2C0
	protected override void Dispose(bool bool_0)
	{
		this.gclass1405_0.Dispose();
		base.Dispose(bool_0);
	}

	// Token: 0x0600265C RID: 9820 RVA: 0x000DC1A0 File Offset: 0x000DA3A0
	public override void Initialize()
	{
		int num = GClass1187.gclass1433_0.method_1() / 2 - 40;
		GClass1360 gclass1357_ = new GClass1360(GClass1422.smethod_1("inputoverlay-background", (GEnum199)7, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)GClass1187.gclass1433_0.method_0(), (float)num))
		{
			float_1 = 1.5707964f,
			gstruct84_2 = new GStruct84(1.05f, 1f),
			bool_0 = true,
			float_0 = 0.9f
		};
		this.gclass1405_0.method_11(gclass1357_);
		float num2 = 0f;
		foreach (object obj in Enum.GetValues(typeof(GClass576.GEnum127)))
		{
			GClass576.GEnum127 genum127_ = (GClass576.GEnum127)obj;
			GStruct84 gstruct84_ = new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 15), (float)num + 19f + num2);
			GClass576.GClass706 gclass = new GClass576.GClass706(genum127_, gstruct84_);
			this.list_0.Add(gclass);
			this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
			num2 += 29.5f;
		}
		base.Initialize();
	}

	// Token: 0x0600265D RID: 9821 RVA: 0x0001E0D4 File Offset: 0x0001C2D4
	public override void Draw()
	{
		this.gclass1405_0.method_21();
		base.Draw();
	}

	// Token: 0x0600265E RID: 9822 RVA: 0x000DC2D0 File Offset: 0x000DA4D0
	public override void Update()
	{
		bool flag = GClass1328.smethod_0() || !GClass1486.gclass1491_88;
		GEnum149 genum = GClass567.smethod_0();
		if (genum != GEnum149.Osu)
		{
			if (genum == GEnum149.CatchTheBeat)
			{
				GClass727 gclass = GClass567.gclass567_0.gclass722_0 as GClass727;
				this.method_0(GClass576.GEnum127.K1, gclass.bool_5);
				this.method_0(GClass576.GEnum127.K2, gclass.bool_6);
				this.method_0(GClass576.GEnum127.M1, gclass.bool_4);
			}
		}
		else
		{
			this.method_0(GClass576.GEnum127.M1, flag && GClass1328.bool_3 && !GClass1328.bool_5);
			this.method_0(GClass576.GEnum127.M2, flag && GClass1328.bool_18 && !GClass1328.bool_20);
			this.method_0(GClass576.GEnum127.K1, GClass1328.bool_3 && GClass1328.bool_5);
			this.method_0(GClass576.GEnum127.K2, GClass1328.bool_18 && GClass1328.bool_20);
		}
		base.Update();
	}

	// Token: 0x0600265F RID: 9823 RVA: 0x000DC3AC File Offset: 0x000DA5AC
	private void method_0(GClass576.GEnum127 genum127_0, bool bool_0)
	{
		GClass576.GClass708 buttonFinder = new GClass576.GClass708();
		buttonFinder.genum127_0 = genum127_0;
		GClass576.GClass706 gclass = this.list_0.Find((GClass576.GClass706 gclass706_0) => gclass706_0.genum127_0 == buttonFinder.genum127_0);
		if (gclass == null)
		{
			return;
		}
		gclass.method_1(bool_0);
	}

	// Token: 0x04001B40 RID: 6976
	private GClass1405 gclass1405_0;

	// Token: 0x04001B41 RID: 6977
	private List<GClass576.GClass706> list_0 = new List<GClass576.GClass706>();

	// Token: 0x020004E4 RID: 1252
	[Attribute2]
	public sealed class GClass706
	{
		// Token: 0x06002660 RID: 9824 RVA: 0x000DC3F8 File Offset: 0x000DA5F8
		public GClass706(GClass576.GEnum127 genum127_1, GStruct84 gstruct84_0)
		{
			this.genum127_0 = genum127_1;
			this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("inputoverlay-key", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_0)
			{
				bool_0 = true,
				float_0 = 0.98f
			};
			this.list_0.Add(this.gclass1360_0);
			if (!GClass1187.bool_6)
			{
				if (string.IsNullOrEmpty(this.method_0()))
				{
					this.gclass1360_0.gstruct88_0 = GStruct88.LightGray;
					this.gclass1360_0.float_3 = 0.5f;
					return;
				}
				GClass1367 gclass = new GClass1367(this.method_0(), 12f, gstruct84_0, 1f, true, GClass651.HudSkin.Colours["InputOverlayText"]);
				gclass.genum275_0 = GEnum275.Centre;
				gclass.method_61(GStruct88.White);
				this.gclass1360_1 = gclass;
				this.list_0.Add(this.gclass1360_1);
				this.gclass1368_0 = new GClass1368(string.Empty, "scoreentry", 1f, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_0, 1f, true, GClass651.HudSkin.Colours["InputOverlayText"], true, (GEnum199)7);
				this.gclass1368_0.float_3 = 0f;
				this.list_0.Add(this.gclass1368_0);
			}
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x000DC57C File Offset: 0x000DA77C
		private string method_0()
		{
			if (GClass567.smethod_0() != GEnum149.CatchTheBeat)
			{
				return this.genum127_0.ToString();
			}
			string result;
			switch (this.genum127_0)
			{
			case GClass576.GEnum127.K1:
				result = "L";
				break;
			case GClass576.GEnum127.K2:
				result = "R";
				break;
			case GClass576.GEnum127.M1:
				result = "D";
				break;
			default:
				result = string.Empty;
				break;
			}
			return result;
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x000DC5DC File Offset: 0x000DA7DC
		internal void method_1(bool bool_1)
		{
			if (this.bool_0 == bool_1)
			{
				return;
			}
			this.bool_0 = bool_1;
			if (this.bool_0)
			{
				if (!GClass1187.bool_6)
				{
					this.gclass1360_1.method_15(100, (GEnum264)0, 0);
					this.gclass1368_0.FadeIn(100, (GEnum264)0, 0);
				}
				if (!GClass635.bool_1 && !GClass567.bool_6 && !GClass567.bool_23)
				{
					this.int_0++;
				}
				if (!GClass1187.bool_6)
				{
					this.gclass1368_0.SetText(this.int_0.ToString());
				}
				GClass576.GEnum127 genum = this.genum127_0;
				if (genum > GClass576.GEnum127.K2)
				{
					if (genum - GClass576.GEnum127.M1 <= 1)
					{
						this.gclass1360_0.method_38(this.gstruct88_2, 0, false, (GEnum264)0);
					}
				}
				else
				{
					this.gclass1360_0.method_38(this.gstruct88_1, 0, false, (GEnum264)0);
				}
				this.list_0.ForEach(new Action<GClass1360>(GClass576.GClass706.GClass707.inputKeyCallbacks.method_0));
				return;
			}
			this.gclass1360_0.method_38(this.gstruct88_0, 100, false, (GEnum264)0);
			this.list_0.ForEach(delegate(GClass1360 gclass1360_2)
			{
				gclass1360_2.list_0.Add(new GClass1413(GEnum201.Scale, this.gclass1360_0.float_2, 1f, GClass1187.int_2, GClass1187.int_2 + 160, (GEnum264)1));
			});
		}

		// Token: 0x04001B42 RID: 6978
		private GStruct88 gstruct88_0 = GStruct88.White;

		// Token: 0x04001B43 RID: 6979
		private GStruct88 gstruct88_1 = new GStruct88(byte.MaxValue, 222, 0);

		// Token: 0x04001B44 RID: 6980
		private GStruct88 gstruct88_2 = new GStruct88(248, 0, 158);

		// Token: 0x04001B45 RID: 6981
		internal List<GClass1360> list_0 = new List<GClass1360>();

		// Token: 0x04001B46 RID: 6982
		internal GClass1360 gclass1360_0;

		// Token: 0x04001B47 RID: 6983
		internal GClass1360 gclass1360_1;

		// Token: 0x04001B48 RID: 6984
		internal GClass1368 gclass1368_0;

		// Token: 0x04001B49 RID: 6985
		internal int int_0;

		// Token: 0x04001B4A RID: 6986
		internal GClass576.GEnum127 genum127_0;

		// Token: 0x04001B4B RID: 6987
		private bool bool_0;

		// Token: 0x020004E5 RID: 1253
		[Attribute2]
		[Serializable]
		public sealed class GClass707
		{
			// Token: 0x06002664 RID: 9828 RVA: 0x000DC6F0 File Offset: 0x000DA8F0
			internal void method_0(GClass1360 gclass1360_0)
			{
				gclass1360_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass576.GClass706.GClass707.inputKeyCallbacks.method_1));
				gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 0.8f, GClass1187.int_2, GClass1187.int_2 + 160, (GEnum264)1));
			}

			// Token: 0x06002665 RID: 9829 RVA: 0x0001D37E File Offset: 0x0001B57E
			internal bool method_1(GClass1413 gclass1413_0)
			{
				return gclass1413_0.genum201_0 == GEnum201.Scale;
			}

			// Token: 0x04001B4C RID: 6988
			public static readonly GClass576.GClass706.GClass707 inputKeyCallbacks = new GClass576.GClass706.GClass707();

			// Token: 0x04001B4D RID: 6989
			public static Predicate<GClass1413> predicate;

			// Token: 0x04001B4E RID: 6990
			public static Action<GClass1360> action;
		}
	}

	// Token: 0x020004E6 RID: 1254
	[Attribute2]
	public sealed class GClass708
	{
		// Token: 0x04001B4F RID: 6991
		public GClass576.GEnum127 genum127_0;
	}

	// Token: 0x020004E7 RID: 1255
	[Attribute2]
	public enum GEnum127
	{
		// Token: 0x04001B51 RID: 6993
		K1,
		// Token: 0x04001B52 RID: 6994
		K2,
		// Token: 0x04001B53 RID: 6995
		M1,
		// Token: 0x04001B54 RID: 6996
		M2
	}
}
