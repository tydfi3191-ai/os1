using System;
using System.Threading;

// Token: 0x0200040A RID: 1034
public sealed class GClass734 : GClass733
{
	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06002070 RID: 8304 RVA: 0x0001A41F File Offset: 0x0001861F
	internal bool IsDisposed
	{
		get
		{
			return this.bool_2;
		}
	}

	// Token: 0x06002071 RID: 8305 RVA: 0x0001A429 File Offset: 0x00018629
	public GClass734(GDelegate130 gdelegate130_1, GDelegate69 gdelegate69_1 = null) : base(false)
	{
		GClass1187.bool_19 = true;
		this.gdelegate130_0 = gdelegate130_1;
		this.gdelegate69_0 = gdelegate69_1;
		this.ginterface29_0 = GClass1187.smethod_3(new GDelegate130(this.method_0));
	}

	// Token: 0x06002072 RID: 8306 RVA: 0x000AE33C File Offset: 0x000AC53C
	private void method_0()
	{
		if (!this.bool_2)
		{
			bool bool_ = true;
			try
			{
				this.gdelegate130_0();
			}
			catch (Exception ex)
			{
				bool_ = false;
				this.exception_0 = ex;
			}
			if (!this.bool_2)
			{
				this.method_2(bool_, true);
			}
		}
	}

	// Token: 0x06002073 RID: 8307 RVA: 0x0001A45D File Offset: 0x0001865D
	internal void method_1()
	{
		this.method_2(true, false);
	}

	// Token: 0x06002074 RID: 8308 RVA: 0x000AE390 File Offset: 0x000AC590
	private void method_2(bool bool_3, bool bool_4)
	{
		GClass734.GClass525 gclass = new GClass734.GClass525();
		gclass.gclass734_0 = this;
		gclass.bool_0 = bool_4;
		gclass.bool_1 = bool_3;
		if (!this.bool_1 || gclass.bool_1)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.Finish), false);
		}
	}

	// Token: 0x06002075 RID: 8309 RVA: 0x0001A467 File Offset: 0x00018667
	protected override void Dispose(bool bool_3)
	{
		this.bool_2 = true;
		this.ginterface29_0.Method134352();
		while (!this.ginterface29_0.Method13423())
		{
			Thread.Sleep(50);
		}
		GClass1187.bool_19 = false;
		base.Dispose(bool_3);
	}

	// Token: 0x04001100 RID: 4352
	public bool bool_1;

	// Token: 0x04001101 RID: 4353
	private GDelegate130 gdelegate130_0;

	// Token: 0x04001102 RID: 4354
	private GDelegate69 gdelegate69_0;

	// Token: 0x04001103 RID: 4355
	private GInterface29 ginterface29_0;

	// Token: 0x04001104 RID: 4356
	public Exception exception_0;

	// Token: 0x04001105 RID: 4357
	private volatile bool bool_2;

	// Token: 0x0200040B RID: 1035
	public sealed class GClass525
	{
		// Token: 0x06002076 RID: 8310 RVA: 0x000AE3E0 File Offset: 0x000AC5E0
		internal void Finish()
		{
			if (!this.gclass734_0.bool_2)
			{
				this.gclass734_0.bool_1 = (!(this.gclass734_0.gdelegate69_0 != null & this.bool_0) || this.gclass734_0.gdelegate69_0(this.bool_1));
				if (this.gclass734_0.bool_1)
				{
					GClass1187.bool_19 = false;
				}
			}
		}

		// Token: 0x04001106 RID: 4358
		public GClass734 gclass734_0;

		// Token: 0x04001107 RID: 4359
		public bool bool_0;

		// Token: 0x04001108 RID: 4360
		public bool bool_1;
	}
}
