using System;

// Token: 0x02000454 RID: 1108
public sealed class GClass643 : GClass640
{
	// Token: 0x06002209 RID: 8713 RVA: 0x000B64C0 File Offset: 0x000B46C0
	internal GClass643(string string_0)
	{
		string text = string_0;
		GEnum225 genum;
		if (GClass1542.smethod_0<GEnum225>(text, out genum) && genum != GEnum225.None)
		{
			this.genum225_0 = genum;
			this.bool_0 = true;
			text = text.Substring(this.genum225_0.ToString().Length, text.Length - this.genum225_0.ToString().Length);
			if (GClass1542.smethod_0<GEnum225>(text, out genum) && genum != GEnum225.None)
			{
				this.genum225_1 = genum;
				this.bool_1 = true;
				text = text.Substring(this.genum225_1.ToString().Length, text.Length - this.genum225_1.ToString().Length);
			}
		}
		GEnum223 genum2;
		if (GClass1542.smethod_0<GEnum223>(text, out genum2) && genum2 != GEnum223.None && genum2 != GEnum223.Normal)
		{
			this.genum223_0 = genum2;
			text = text.Substring(this.genum223_0.ToString().Length, text.Length - this.genum223_0.ToString().Length);
		}
		int num;
		if (int.TryParse(text, out num))
		{
			this.genum224_0 = (GEnum224)num;
			this.bool_2 = true;
		}
		if (this.genum223_0 != GEnum223.None && this.bool_0 && !this.bool_1)
		{
			this.genum225_1 = this.genum225_0;
			this.genum225_0 = GEnum225.All;
			this.bool_0 = false;
			this.bool_1 = true;
		}
		if (!this.ToString().Equals(this.GetDefaultGroup().ToString() + string_0))
		{
			throw new Exception("Invalid hitsound trigger description after " + this.ToString());
		}
	}

	// Token: 0x0600220A RID: 8714 RVA: 0x00009E06 File Offset: 0x00008006
	internal override GEnum121 GetDefaultGroup()
	{
		return GEnum121.HitSound;
	}

	// Token: 0x0600220B RID: 8715 RVA: 0x0001B2FB File Offset: 0x000194FB
	internal override void Attach(GClass629 gclass629_0, GClass1424 gclass1424_0, GClass1360 gclass1360_0)
	{
		GClass635.smethod_9(new GDelegate72(new GClass643.GClass627
		{
			gclass643_0 = this,
			gclass629_0 = gclass629_0,
			gclass1424_0 = gclass1424_0,
			gclass1360_0 = gclass1360_0
		}.method_0));
	}

	// Token: 0x0600220C RID: 8716 RVA: 0x000B6674 File Offset: 0x000B4874
	public override string ToString()
	{
		string text = this.GetDefaultGroup().ToString();
		if (this.bool_0)
		{
			text += this.genum225_0.ToString();
		}
		if (this.bool_1)
		{
			text += this.genum225_1.ToString();
		}
		if (this.genum223_0 != GEnum223.None)
		{
			text += this.genum223_0.ToString();
		}
		if (this.bool_2)
		{
			string str = text;
			int num = (int)this.genum224_0;
			text = str + num.ToString();
		}
		return text;
	}

	// Token: 0x0400176D RID: 5997
	internal GEnum223 genum223_0;

	// Token: 0x0400176E RID: 5998
	internal GEnum225 genum225_0 = GEnum225.All;

	// Token: 0x0400176F RID: 5999
	internal GEnum225 genum225_1 = GEnum225.All;

	// Token: 0x04001770 RID: 6000
	internal GEnum224 genum224_0;

	// Token: 0x04001771 RID: 6001
	internal bool bool_0;

	// Token: 0x04001772 RID: 6002
	internal bool bool_1;

	// Token: 0x04001773 RID: 6003
	internal bool bool_2;

	// Token: 0x02000455 RID: 1109
	public sealed class GClass627
	{
		// Token: 0x0600220D RID: 8717 RVA: 0x000B6714 File Offset: 0x000B4914
		internal void method_0(GStruct146 gstruct146_0)
		{
			if ((this.gclass643_0.genum225_0 == GEnum225.All || gstruct146_0.genum225_0 == this.gclass643_0.genum225_0) && (this.gclass643_0.genum225_1 == GEnum225.All || gstruct146_0.genum225_1 == this.gclass643_0.genum225_1 || (gstruct146_0.genum225_1 == GEnum225.None && gstruct146_0.genum225_0 == this.gclass643_0.genum225_1)) && (this.gclass643_0.genum223_0 == GEnum223.None || gstruct146_0.genum223_0.smethod_1(this.gclass643_0.genum223_0)) && (!this.gclass643_0.bool_2 || gstruct146_0.genum224_0 == this.gclass643_0.genum224_0))
			{
				this.gclass643_0.method_2(this.gclass629_0, this.gclass1424_0, this.gclass1360_0, false);
			}
		}

		// Token: 0x04001774 RID: 6004
		public GClass643 gclass643_0;

		// Token: 0x04001775 RID: 6005
		public GClass629 gclass629_0;

		// Token: 0x04001776 RID: 6006
		public GClass1424 gclass1424_0;

		// Token: 0x04001777 RID: 6007
		public GClass1360 gclass1360_0;
	}
}
