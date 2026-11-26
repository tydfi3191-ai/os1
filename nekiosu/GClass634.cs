using System;

// Token: 0x02000585 RID: 1413
public sealed class GClass634 : GClass629, IComparable<GClass634>
{
	// Token: 0x06002BB8 RID: 11192 RVA: 0x0010CE04 File Offset: 0x0010B004
	internal GClass634(int int_3, int int_4, bool bool_5 = true)
	{
		this.genum119_0 = GEnum119.Break;
		if (!bool_5)
		{
			int_3 += 200;
			int_4 -= GClass572.gclass572_0.gclass1095_0.int_0;
		}
		this.int_2 = int_3;
		this.int_0 = int_4;
		this.bool_0 = true;
	}

	// Token: 0x06002BB9 RID: 11193 RVA: 0x00021469 File Offset: 0x0001F669
	internal override void SetStartTime(int int_3)
	{
		this.int_2 = int_3;
	}

	// Token: 0x06002BBA RID: 11194 RVA: 0x00021472 File Offset: 0x0001F672
	internal override void SetEndTime(int int_3)
	{
		this.int_0 = int_3;
	}

	// Token: 0x06002BBB RID: 11195 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool LoadTextures()
	{
		return false;
	}

	// Token: 0x06002BBC RID: 11196 RVA: 0x0002147B File Offset: 0x0001F67B
	internal override GClass629 Clone()
	{
		return new GClass634(this.int_2, this.int_0, true)
		{
			bool_3 = this.bool_3,
			bool_4 = this.bool_4
		};
	}

	// Token: 0x06002BBD RID: 11197 RVA: 0x000214A7 File Offset: 0x0001F6A7
	internal int method_3(int int_3)
	{
		return this.int_2 - int_3;
	}

	// Token: 0x06002BBE RID: 11198 RVA: 0x000214B1 File Offset: 0x0001F6B1
	internal int method_4(int int_3)
	{
		return int_3 - this.int_0;
	}

	// Token: 0x06002BBF RID: 11199 RVA: 0x0010CE54 File Offset: 0x0010B054
	internal void method_5(int int_3)
	{
		int num = this.method_3(int_3);
		if (this.bool_3 && num > 200)
		{
			if (num > 5000)
			{
				this.SetStartTime(int_3 + 5000);
				return;
			}
		}
		else
		{
			this.bool_3 = false;
			this.SetStartTime(int_3 + 200);
		}
	}

	// Token: 0x06002BC0 RID: 11200 RVA: 0x0010CEA4 File Offset: 0x0010B0A4
	internal void method_6(int int_3)
	{
		int num = this.method_4(int_3);
		if (this.bool_4 && num > GClass572.gclass572_0.gclass1095_0.int_0)
		{
			if (num > 5000)
			{
				this.SetEndTime(int_3 - 5000);
				return;
			}
		}
		else
		{
			this.bool_4 = false;
			this.SetEndTime(int_3 - GClass572.gclass572_0.gclass1095_0.int_0);
		}
	}

	// Token: 0x06002BC1 RID: 11201 RVA: 0x000214BB File Offset: 0x0001F6BB
	internal bool method_7(int int_3, int int_4, bool bool_5)
	{
		this.method_5(int_3);
		this.method_6(int_4);
		return this.method_8(int_3, int_4, bool_5);
	}

	// Token: 0x06002BC2 RID: 11202 RVA: 0x0010CF08 File Offset: 0x0010B108
	internal bool method_8(int int_3, int int_4, bool bool_5)
	{
		if (this.GetDuration() < 50)
		{
			GClass1095 gclass1095_ = GClass572.gclass572_0.gclass1095_0;
			int num = this.method_3(int_3);
			int num2 = this.method_4(int_4);
			int num3 = 50 - this.GetDuration();
			if (bool_5)
			{
				int num4;
				if (num > 200)
				{
					num4 = num - 200;
					if (num4 >= num3)
					{
						this.bool_3 = (num4 != num3);
						this.SetStartTime(this.int_2 - num3);
						return true;
					}
					this.bool_3 = false;
					this.SetStartTime(int_3 + 200);
					num3 -= num4;
				}
				if (num2 <= 0)
				{
					return false;
				}
				num4 = num2 - gclass1095_.int_0;
				if (num4 >= num3)
				{
					this.bool_4 = (num4 != num3);
					this.SetEndTime(this.int_0 + num3);
					return true;
				}
			}
			else
			{
				int num5;
				if (num2 > gclass1095_.int_0)
				{
					num5 = num2 - gclass1095_.int_0;
					if (num5 >= num3)
					{
						this.bool_4 = (num5 != num3);
						this.SetEndTime(this.int_0 + num3);
						return true;
					}
					this.bool_4 = false;
					this.SetEndTime(int_4 - GClass572.gclass572_0.gclass1095_0.int_0);
					num3 -= num5;
				}
				num5 = num - 200;
				if (num5 >= num3)
				{
					this.bool_3 = (num5 != num3);
					this.SetStartTime(this.int_2 - num3);
					return true;
				}
			}
			this.method_5(int_3);
			this.method_6(int_4);
			return this.int_2 <= int_4 && this.int_0 >= int_3;
		}
		return true;
	}

	// Token: 0x06002BC3 RID: 11203 RVA: 0x000214D4 File Offset: 0x0001F6D4
	internal bool method_9(bool bool_5, bool bool_6)
	{
		return this.method_10(bool_5, false, true, bool_6);
	}

	// Token: 0x06002BC4 RID: 11204 RVA: 0x0010D07C File Offset: 0x0010B27C
	internal bool method_10(bool bool_5, bool bool_6, bool bool_7, bool bool_8)
	{
		GClass572 gclass572_ = GClass572.gclass572_0;
		if (gclass572_ == null)
		{
			throw new InvalidOperationException("Method can only be called from the Editor");
		}
		GClass1095 gclass1095_ = gclass572_.gclass1095_0;
		if (gclass572_.genum134_0 == GEnum134.Compose)
		{
			gclass572_.gclass808_0.method_64();
		}
		int num;
		int num2;
		bool flag;
		if ((flag = gclass572_.method_6(this, out num, out num2)) && (flag = gclass572_.method_4(num, num2, bool_7)))
		{
			if (bool_8)
			{
				gclass572_.gclass902_0.method_18((GEnum142)2, null);
				gclass572_.gclass902_0.method_12((GEnum141)0, (GEnum140)2304);
				gclass572_.gclass902_0.method_22(this, false);
			}
			int num3 = num + 200;
			int num4 = num2 - gclass1095_.int_0;
			if (bool_6)
			{
				this.bool_3 = (this.int_2 != num3);
				this.bool_4 = (this.int_0 != num4);
			}
			else
			{
				if (!this.bool_3)
				{
					this.SetStartTime(num3);
				}
				if (!this.bool_4)
				{
					this.SetEndTime(num4);
				}
			}
			if (this.int_2 < num3)
			{
				this.bool_3 = false;
				this.SetStartTime(num3);
			}
			if (this.GetDuration() >= 0 && (this.int_0 > num4 || num3 > this.int_0))
			{
				this.bool_4 = false;
				this.SetEndTime(num4);
			}
			flag = this.method_7(num, num2, !bool_5);
		}
		if (!flag)
		{
			gclass572_.method_20(this, bool_8);
			return false;
		}
		return true;
	}

	// Token: 0x06002BC5 RID: 11205 RVA: 0x0001B682 File Offset: 0x00019882
	public int CompareTo(GClass634 other)
	{
		return this.int_2.CompareTo(other.int_2);
	}

	// Token: 0x04002005 RID: 8197
	public bool bool_3;

	// Token: 0x04002006 RID: 8198
	public bool bool_4;
}
