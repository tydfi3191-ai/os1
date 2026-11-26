using System;

// Token: 0x02000269 RID: 617
public class GClass347
{
	// Token: 0x060012B5 RID: 4789 RVA: 0x0006FBC0 File Offset: 0x0006DDC0
	public GClass347()
	{
		this.flag6 = false;
		this._recoveredType16945793 = (GEnum59)2;
		this.flag5 = false;
		this._recoveredType18075791 = GClass364._recoveredType18073841;
		this._recoveredType13395790 = (GEnum58)3;
		this.flag4 = false;
		this.flag3 = false;
		this.flag2 = false;
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x0006FC10 File Offset: 0x0006DE10
	public GClass347(GClass347 gclass347_0)
	{
		this.flag2 = gclass347_0.GetFlag5787_7488();
		this.flag3 = gclass347_0.GetFlag5788_7490();
		this.flag4 = gclass347_0.GetFlag5789_7492();
		this._recoveredType13395790 = gclass347_0.GetRecoveredType13395790_7494();
		this._recoveredType18075791 = gclass347_0.GetRecoveredType18075791_7496();
		this._recoveredType16945793 = gclass347_0.GetRecoveredType16945793_7500();
		this.flag5 = gclass347_0.GetFlag5792_7498();
		this.flag6 = gclass347_0.GetFlag5794_7502();
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x0001221D File Offset: 0x0001041D
	protected void Method7487()
	{
		if (this.flag7)
		{
			throw new NotSupportedException("This is a readonly instance and set is not supported");
		}
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x00012232 File Offset: 0x00010432
	public virtual bool GetFlag5787_7488()
	{
		return this.flag2;
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x0001223A File Offset: 0x0001043A
	public virtual void Method7489(bool bool_0)
	{
		this.Method7487();
		this.flag2 = bool_0;
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x00012249 File Offset: 0x00010449
	public virtual bool GetFlag5788_7490()
	{
		return this.flag3;
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x00012251 File Offset: 0x00010451
	public virtual void Method7491(bool bool_0)
	{
		this.Method7487();
		this.flag3 = bool_0;
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x00012260 File Offset: 0x00010460
	public virtual bool GetFlag5789_7492()
	{
		return this.flag4;
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x00012268 File Offset: 0x00010468
	public virtual void Method7493(bool bool_0)
	{
		this.Method7487();
		this.flag4 = bool_0;
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x00012277 File Offset: 0x00010477
	public virtual GEnum58 GetRecoveredType13395790_7494()
	{
		return this._recoveredType13395790;
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x0001227F File Offset: 0x0001047F
	public virtual void Method7495(GEnum58 genum58_0)
	{
		this.Method7487();
		this._recoveredType13395790 = genum58_0;
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x0001228E File Offset: 0x0001048E
	public virtual GDelegate53 GetRecoveredType18075791_7496()
	{
		return this._recoveredType18075791;
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x00012296 File Offset: 0x00010496
	public virtual void Method7497(GDelegate53 gdelegate53_0)
	{
		this.Method7487();
		this._recoveredType18075791 = gdelegate53_0;
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x000122A5 File Offset: 0x000104A5
	public virtual bool GetFlag5792_7498()
	{
		return this.flag5;
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x000122AD File Offset: 0x000104AD
	public virtual void Method7499(bool bool_0)
	{
		this.Method7487();
		this.flag5 = bool_0;
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x000122BC File Offset: 0x000104BC
	public virtual GEnum59 GetRecoveredType16945793_7500()
	{
		return this._recoveredType16945793;
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x000122C4 File Offset: 0x000104C4
	public virtual void SetRecoveredType16945793_7501(GEnum59 genum59_0)
	{
		this._recoveredType16945793 = genum59_0;
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x000122CD File Offset: 0x000104CD
	public virtual bool GetFlag5794_7502()
	{
		return this.flag6;
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x000122D5 File Offset: 0x000104D5
	public virtual void Method7503(bool bool_0)
	{
		this.Method7487();
		this.flag6 = bool_0;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x000122E4 File Offset: 0x000104E4
	public GClass347 Method7504()
	{
		return new GClass347(this)
		{
			flag7 = true
		};
	}

	// Token: 0x040008F9 RID: 2297
	private bool flag2;

	// Token: 0x040008FA RID: 2298
	private bool flag3;

	// Token: 0x040008FB RID: 2299
	private bool flag4;

	// Token: 0x040008FC RID: 2300
	private GEnum58 _recoveredType13395790;

	// Token: 0x040008FD RID: 2301
	private GDelegate53 _recoveredType18075791;

	// Token: 0x040008FE RID: 2302
	private bool flag5;

	// Token: 0x040008FF RID: 2303
	private GEnum59 _recoveredType16945793;

	// Token: 0x04000900 RID: 2304
	private bool flag6;

	// Token: 0x04000901 RID: 2305
	protected bool flag7;
}
