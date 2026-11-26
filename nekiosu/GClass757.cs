using System;

// Token: 0x02000569 RID: 1385
public sealed class GClass757 : IDisposable
{
	// Token: 0x06002A60 RID: 10848 RVA: 0x000FCEC8 File Offset: 0x000FB0C8
	public GClass757(string string_0)
	{
		this.gclass1367_0 = new GClass1367(string.Empty, 14f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 1f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.Centre;
		this.gclass1405_1.method_11(new GClass1360(GClass1422.smethod_1("beatmapimport-top", (GEnum199)1, null), (GEnum196)7, GEnum275.TopCentre, (GEnum263)0, GStruct84.Zero)
		{
			bool_0 = true
		});
		if (GClass1187.gclass1433_0.method_0() > 860)
		{
			this.gclass1405_1.method_11(new GClass1360(GClass1422.smethod_1("beatmapimport-top", (GEnum199)1, null), (GEnum196)7, GEnum275.TopCentre, (GEnum263)0, GStruct84.Zero)
			{
				bool_0 = true,
				float_0 = 0.9f,
				gstruct84_2 = new GStruct84(2f, 1f)
			});
		}
		this.gclass1360_0 = GClass757.smethod_0(new GStruct88(byte.MaxValue, 96, 171));
		this.gclass1360_0.method_14(2000);
		GClass1360 gclass = this.gclass1360_0;
		gclass.gstruct84_1.Y = gclass.gstruct84_1.Y + 70f;
		this.gclass1405_1.method_11(this.gclass1360_0);
		this.method_1(string_0);
	}

	// Token: 0x06002A61 RID: 10849 RVA: 0x000FD024 File Offset: 0x000FB224
	public static GClass1360 smethod_0(GStruct88 gstruct88_0)
	{
		return new GClass1360(GClass1422.smethod_1("beatmapimport-spinner", (GEnum199)1, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 1f, true, gstruct88_0, null)
		{
			list_0 = 
			{
				new GClass1413(GEnum201.Rotation, 0f, 6.2831855f, GClass1187.int_2, GClass1187.int_2 + 1500, (GEnum264)0)
				{
					bool_0 = true
				},
				new GClass1413(GEnum201.Scale, 0.5f, 1.3f, GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)1),
				new GClass1413(GEnum201.Scale, 1.3f, 0.9f, GClass1187.int_2 + 200, GClass1187.int_2 + 400, (GEnum264)2),
				new GClass1413(GEnum201.Scale, 0.9f, 1f, GClass1187.int_2 + 400, GClass1187.int_2 + 500, (GEnum264)1)
			}
		};
	}

	// Token: 0x06002A62 RID: 10850 RVA: 0x000208C4 File Offset: 0x0001EAC4
	public void Dispose()
	{
		this.method_0(true);
	}

	// Token: 0x06002A63 RID: 10851 RVA: 0x000208CD File Offset: 0x0001EACD
	protected void method_0(bool bool_1)
	{
		this.gclass1405_0.Dispose();
		this.gclass1405_1.Dispose();
	}

	// Token: 0x06002A64 RID: 10852 RVA: 0x000FD118 File Offset: 0x000FB318
	public void method_1(string string_0)
	{
		GClass757.GClass758 gclass = new GClass757.GClass758();
		gclass.gclass757_0 = this;
		gclass.string_0 = string_0;
		if (this.bool_0)
		{
			this.bool_0 = false;
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
		}
	}

	// Token: 0x06002A65 RID: 10853 RVA: 0x000208E5 File Offset: 0x0001EAE5
	public void method_2()
	{
		this.gclass1405_0.method_21();
		this.gclass1405_1.method_21();
		this.bool_0 = true;
	}

	// Token: 0x04001F05 RID: 7941
	private GClass1367 gclass1367_0;

	// Token: 0x04001F06 RID: 7942
	private GClass1405 gclass1405_0 = new GClass1405(true);

	// Token: 0x04001F07 RID: 7943
	private GClass1405 gclass1405_1 = new GClass1405(true);

	// Token: 0x04001F08 RID: 7944
	private bool bool_0 = true;

	// Token: 0x04001F09 RID: 7945
	private GClass1360 gclass1360_0;

	// Token: 0x0200056A RID: 1386
	public sealed class GClass758
	{
		// Token: 0x06002A66 RID: 10854 RVA: 0x000FD160 File Offset: 0x000FB360
		internal void method_0()
		{
			GClass1367 gclass = (GClass1367)this.gclass757_0.gclass1367_0.Clone();
			gclass.SetText(this.string_0);
			this.gclass757_0.gclass1405_0.method_11(gclass);
			foreach (GClass1357 gclass2 in this.gclass757_0.gclass1405_0.list_2)
			{
				GClass1360 gclass3 = (GClass1360)gclass2;
				if (gclass3.gstruct84_1.Y < 0f)
				{
					gclass3.list_0.Clear();
					gclass3.bool_0 = false;
				}
				else if ((double)gclass3.float_3 > 0.01)
				{
					gclass3.method_21(new GStruct84(0f, -20f), 500, (GEnum264)0);
					gclass3.method_15(10000, (GEnum264)0, 0);
					gclass3.bool_0 = false;
				}
			}
		}

		// Token: 0x04001F0A RID: 7946
		public GClass757 gclass757_0;

		// Token: 0x04001F0B RID: 7947
		public string string_0;
	}
}
