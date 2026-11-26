using System;

// Token: 0x02000239 RID: 569
public sealed class GClass313 : GClass304
{
	// Token: 0x0600118D RID: 4493 RVA: 0x000118B9 File Offset: 0x0000FAB9
	public GClass313() : base(5)
	{
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x000118C2 File Offset: 0x0000FAC2
	public Array GetArray0212_694()
	{
		return this.array2;
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x000118CA File Offset: 0x0000FACA
	public void SetArray0212_695(Array array_0)
	{
		this.array2 = array_0;
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x000118D3 File Offset: 0x0000FAD3
	public override object Method1135()
	{
		return this.GetArray0212_694();
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x000118DB File Offset: 0x0000FADB
	public override void Method1136(object object_0)
	{
		this.SetArray0212_695((Array)object_0);
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x000118E9 File Offset: 0x0000FAE9
	public override GClass304 Method1138()
	{
		GClass313 gclass = new GClass313();
		gclass.SetArray0212_695(this.array2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x0006D9F4 File Offset: 0x0006BBF4
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		int number0636_ = gclass304_0.GetNumber0636_1112();
		if (number0636_ != 5)
		{
			if (number0636_ != 7)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.SetArray0212_695((Array)((GClass324)gclass304_0).GetValue0650_1133());
		}
		else
		{
			this.SetArray0212_695(((GClass313)gclass304_0).GetArray0212_694());
		}
		return this;
	}

	// Token: 0x040008B8 RID: 2232
	private Array array2;
}
