using System;
using System.Collections.Generic;

// Token: 0x020005E4 RID: 1508
public sealed class GClass902
{
	// Token: 0x06002E70 RID: 11888 RVA: 0x0012299C File Offset: 0x00120B9C
	internal GClass902(GClass572 gclass572_1)
	{
		this.list_0 = new List<GClass902.GClass903>();
		this.stack_0 = new Stack<GClass902.GClass903>();
		this.gclass572_0 = gclass572_1;
		this.method_9();
		this.bool_4 = new bool[5];
	}

	// Token: 0x06002E71 RID: 11889 RVA: 0x000233CE File Offset: 0x000215CE
	private void method_0(bool bool_11)
	{
		if (bool_11 != this.bool_0)
		{
			this.bool_0 = bool_11;
			GDelegate128 gdelegate = this.gdelegate128_0;
			if (gdelegate == null)
			{
				return;
			}
			gdelegate(bool_11);
		}
	}

	// Token: 0x06002E72 RID: 11890 RVA: 0x000233F1 File Offset: 0x000215F1
	private void method_1(bool bool_11)
	{
		if (bool_11 != this.bool_1)
		{
			this.bool_1 = bool_11;
			GDelegate128 gdelegate = this.gdelegate128_1;
			if (gdelegate == null)
			{
				return;
			}
			gdelegate(bool_11);
		}
	}

	// Token: 0x06002E73 RID: 11891 RVA: 0x00023414 File Offset: 0x00021614
	private bool method_2()
	{
		return this.currentHandler != null && this.currentHandler.bool_2 && !this.bool_8 && !this.method_6();
	}

	// Token: 0x06002E74 RID: 11892 RVA: 0x0002343E File Offset: 0x0002163E
	internal void method_3(bool bool_11)
	{
		this.bool_5 = bool_11;
		if (this.currentHandler != null)
		{
			this.currentHandler.method_5(this.bool_5);
		}
	}

	// Token: 0x06002E75 RID: 11893 RVA: 0x00023460 File Offset: 0x00021660
	public bool method_4()
	{
		return this.bool_9;
	}

	// Token: 0x06002E76 RID: 11894 RVA: 0x00023468 File Offset: 0x00021668
	private void method_5(bool bool_11)
	{
		this.bool_9 = bool_11;
	}

	// Token: 0x06002E77 RID: 11895 RVA: 0x00023471 File Offset: 0x00021671
	public bool method_6()
	{
		return this.bool_10;
	}

	// Token: 0x06002E78 RID: 11896 RVA: 0x00023479 File Offset: 0x00021679
	private void method_7(bool bool_11)
	{
		this.bool_10 = bool_11;
	}

	// Token: 0x06002E79 RID: 11897 RVA: 0x00023482 File Offset: 0x00021682
	internal GEnum142 method_8()
	{
		if (this.currentHandler != null)
		{
			return this.currentHandler.method_2();
		}
		return (GEnum142)5;
	}

	// Token: 0x06002E7A RID: 11898 RVA: 0x00023499 File Offset: 0x00021699
	internal void method_9()
	{
		if (this.gclass572_0 != null)
		{
			this.gclass1095_0 = this.gclass572_0.gclass1095_0;
			this.gclass635_0 = this.gclass572_0.gclass635_0;
		}
	}

	// Token: 0x06002E7B RID: 11899 RVA: 0x001229EC File Offset: 0x00120BEC
	internal void method_10(GEnum142 genum142_0, bool bool_11)
	{
		if (this.gclass903_0 != null)
		{
			GClass894 gclass = this.currentHandler;
			if (gclass == null || gclass.method_2() != genum142_0)
			{
				gclass = this.gclass903_0.method_2(genum142_0);
			}
			if (gclass != null)
			{
				gclass.bool_2 = bool_11;
			}
		}
	}

	// Token: 0x06002E7C RID: 11900 RVA: 0x00122A2C File Offset: 0x00120C2C
	private void method_11(GEnum142 genum142_0)
	{
		if (genum142_0 != (GEnum142)5 && this.gclass903_0 != null)
		{
			this.currentHandler = this.gclass903_0.method_2(genum142_0);
			if (this.currentHandler == null)
			{
				this.currentHandler = this.gclass903_0.method_0(genum142_0);
				return;
			}
			this.currentHandler.method_7(this.currentHandler.method_1());
		}
	}

	// Token: 0x06002E7D RID: 11901 RVA: 0x000234C5 File Offset: 0x000216C5
	internal void method_12(GEnum141 genum141_0, GEnum140 genum140_0)
	{
		this.method_13(this.method_8(), genum141_0, genum140_0);
	}

	// Token: 0x06002E7E RID: 11902 RVA: 0x00122A88 File Offset: 0x00120C88
	internal void method_13(GEnum142 genum142_0, GEnum141 genum141_0, GEnum140 genum140_0)
	{
		if (!this.bool_8 && !this.method_6() && this.method_4() && genum142_0 != (GEnum142)5)
		{
			if (this.currentHandler == null || this.currentHandler.method_2() != genum142_0)
			{
				this.method_11(genum142_0);
			}
			if (this.currentHandler.bool_2)
			{
				this.currentHandler.method_5(this.bool_5);
				this.currentHandler.BeginAction(genum141_0, genum140_0);
			}
		}
	}

	// Token: 0x06002E7F RID: 11903 RVA: 0x000234D5 File Offset: 0x000216D5
	internal void method_14(GEnum142 genum142_0, GEnum141 genum141_0, bool? nullable_0)
	{
		this.method_15(genum142_0, genum141_0, (GEnum140)0, nullable_0);
	}

	// Token: 0x06002E80 RID: 11904 RVA: 0x000234E1 File Offset: 0x000216E1
	internal void method_15(GEnum142 genum142_0, GEnum141 genum141_0, GEnum140 genum140_0, bool? nullable_0)
	{
		this.method_18(genum142_0, nullable_0);
		this.method_12(genum141_0, genum140_0);
	}

	// Token: 0x06002E81 RID: 11905 RVA: 0x00122AFC File Offset: 0x00120CFC
	internal void method_16<T>(GEnum142 genum142_0, GEnum141 genum141_0, List<T> list_1)
	{
		this.method_14(genum142_0, genum141_0, null);
		this.method_23<T>(list_1, false);
	}

	// Token: 0x06002E82 RID: 11906 RVA: 0x00122B24 File Offset: 0x00120D24
	internal void method_17(GEnum142 genum142_0, GEnum141 genum141_0, object object_0)
	{
		this.method_14(genum142_0, genum141_0, null);
		this.method_22(object_0, false);
	}

	// Token: 0x06002E83 RID: 11907 RVA: 0x00122B4C File Offset: 0x00120D4C
	internal void method_18(GEnum142 genum142_0, bool? nullable_0)
	{
		if (!this.bool_8 && !this.method_6())
		{
			this.method_29();
			if (genum142_0 != this.method_8() || !this.method_4())
			{
				this.method_5(true);
				if (nullable_0 != null)
				{
					this.method_3(nullable_0.Value);
				}
				this.method_11(genum142_0);
			}
			return;
		}
	}

	// Token: 0x06002E84 RID: 11908 RVA: 0x00122BA8 File Offset: 0x00120DA8
	internal void method_19(bool bool_11, bool bool_12)
	{
		if (this.bool_7 && !this.bool_6 && this.method_4() && this.gclass903_0 != null)
		{
			this.bool_6 = false;
			this.method_5(false);
			try
			{
				if (bool_11)
				{
					if (bool_12)
					{
						this.gclass903_0.method_9();
						if (this.gclass903_0.method_4())
						{
							this.Undo();
						}
					}
					this.method_30();
				}
				else
				{
					this.gclass903_0.method_9();
					if (!this.gclass903_0.method_4())
					{
						this.method_30();
					}
				}
				if (this.list_0.Count > 100)
				{
					while (this.list_0.Count > 100)
					{
						this.list_0.RemoveAt(0);
						this.int_0--;
					}
				}
			}
			catch (Exception exception_)
			{
				GClass1275.smethod_0(new GClass1274(exception_)
				{
					string_0 = "undo states"
				});
			}
			return;
		}
	}

	// Token: 0x06002E85 RID: 11909 RVA: 0x000234F4 File Offset: 0x000216F4
	internal void method_20<T>(List<T> list_1)
	{
		if (this.method_2())
		{
			this.currentHandler.method_11<T>(list_1);
		}
	}

	// Token: 0x06002E86 RID: 11910 RVA: 0x0002350A File Offset: 0x0002170A
	internal void method_21(object object_0)
	{
		if (this.method_2())
		{
			this.currentHandler.method_10(object_0);
		}
	}

	// Token: 0x06002E87 RID: 11911 RVA: 0x00023520 File Offset: 0x00021720
	internal void method_22(object object_0, bool bool_11)
	{
		this.method_24(object_0, (GEnum140)0, bool_11);
	}

	// Token: 0x06002E88 RID: 11912 RVA: 0x0002352B File Offset: 0x0002172B
	internal void method_23<T>(List<T> list_1, bool bool_11)
	{
		this.method_25<T>(list_1, (GEnum140)0, bool_11);
	}

	// Token: 0x06002E89 RID: 11913 RVA: 0x00122CA0 File Offset: 0x00120EA0
	internal void method_24(object object_0, GEnum140 genum140_0, bool bool_11)
	{
		if (!this.method_2())
		{
			return;
		}
		try
		{
			if (bool_11)
			{
				this.currentHandler.ReplaceObjects(object_0, genum140_0);
			}
			else
			{
				this.currentHandler.RecordObjects(object_0, genum140_0);
			}
		}
		catch
		{
		}
	}

	// Token: 0x06002E8A RID: 11914 RVA: 0x00122CEC File Offset: 0x00120EEC
	internal void method_25<T>(List<T> list_1, GEnum140 genum140_0, bool bool_11)
	{
		if (!this.method_2())
		{
			return;
		}
		try
		{
			if (bool_11)
			{
				this.currentHandler.ReplaceObjects<T>(list_1, genum140_0);
			}
			else
			{
				this.currentHandler.RecordObjects<T>(list_1, genum140_0);
			}
		}
		catch
		{
		}
	}

	// Token: 0x06002E8B RID: 11915 RVA: 0x00023536 File Offset: 0x00021736
	internal void method_26()
	{
		if (this.method_2())
		{
			this.currentHandler.MarkCurrentComplete();
		}
	}

	// Token: 0x06002E8C RID: 11916 RVA: 0x00122D38 File Offset: 0x00120F38
	internal void method_27(GClass1058 gclass1058_0, int int_1)
	{
		if (this.method_2() && this.method_8() == (GEnum142)0 && gclass1058_0 != null)
		{
			GClass896 gclass = (GClass896)this.currentHandler;
			GClass896.GClass829 gclass829_ = new GClass896.GClass829(gclass1058_0, int_1);
			gclass.method_22(gclass829_, true);
		}
	}

	// Token: 0x06002E8D RID: 11917 RVA: 0x0002354B File Offset: 0x0002174B
	internal void method_28(GEnum167 genum167_0)
	{
		if (this.method_2() && this.method_8() == (GEnum142)0)
		{
			((GClass896)this.currentHandler).RecordObjects(genum167_0, (GEnum140)0);
		}
	}

	// Token: 0x06002E8E RID: 11918 RVA: 0x00122D74 File Offset: 0x00120F74
	private void method_29()
	{
		if (!this.bool_8 && !this.method_4() && (this.gclass903_0 == null || this.gclass903_0.method_5()))
		{
			this.bool_2 = this.bool_3;
			this.bool_3 = true;
			if (this.bool_1 && this.int_0 >= 0)
			{
				this.method_31();
				this.list_0.RemoveRange(this.int_0, this.list_0.Count - this.int_0);
			}
			this.gclass903_0 = new GClass902.GClass903(this);
			this.int_0 = this.list_0.Count;
			this.list_0.Add(this.gclass903_0);
			this.method_0(true);
			this.method_1(false);
		}
	}

	// Token: 0x06002E8F RID: 11919 RVA: 0x00122E38 File Offset: 0x00121038
	private void method_30()
	{
		if (this.gclass903_0 == null || this.list_0.Count == 0)
		{
			return;
		}
		this.method_5(false);
		if (!this.bool_2)
		{
			this.bool_3 = false;
		}
		this.int_0 = this.list_0.IndexOf(this.gclass903_0);
		this.list_0.Remove(this.gclass903_0);
		this.gclass903_0 = null;
		this.currentHandler = null;
		if (this.list_0.Count > 0)
		{
			if (this.int_0 >= this.list_0.Count)
			{
				this.int_0 = this.list_0.Count - 1;
			}
		}
		else
		{
			this.int_0 = -1;
		}
		this.method_32();
		if (this.int_0 < 0)
		{
			this.method_0(false);
			this.method_1(false);
			return;
		}
		this.gclass903_0 = this.list_0[this.int_0];
		if (this.gclass903_0.method_6())
		{
			this.method_0(true);
			this.method_1(this.int_0 < this.list_0.Count - 1);
			return;
		}
		this.method_0(this.int_0 > 0);
		this.method_1(true);
	}

	// Token: 0x06002E90 RID: 11920 RVA: 0x00122F68 File Offset: 0x00121168
	private void method_31()
	{
		if (this.int_0 >= 0 && this.list_0.Count != 0)
		{
			this.stack_0.Clear();
			int num = this.list_0.Count - 1;
			while (this.int_0 <= num)
			{
				this.stack_0.Push(this.list_0[num]);
				num--;
			}
		}
	}

	// Token: 0x06002E91 RID: 11921 RVA: 0x00122FCC File Offset: 0x001211CC
	private void method_32()
	{
		int num = this.int_0 + 1;
		if (num < this.list_0.Count)
		{
			this.list_0.RemoveRange(num, this.list_0.Count - num);
		}
		while (this.stack_0.Count > 0)
		{
			this.list_0.Add(this.stack_0.Pop());
		}
		if (this.list_0.Count > 0 && this.int_0 < 0)
		{
			this.int_0 = 0;
		}
		this.method_1(this.int_0 >= 0 && this.int_0 < this.list_0.Count);
	}

	// Token: 0x06002E92 RID: 11922 RVA: 0x00023574 File Offset: 0x00021774
	internal void method_33()
	{
		this.list_0.Clear();
		this.stack_0.Clear();
		this.method_0(false);
		this.method_1(false);
	}

	// Token: 0x06002E93 RID: 11923 RVA: 0x00123074 File Offset: 0x00121274
	internal void Undo()
	{
		try
		{
			if (GClass1187.genum113_1 == GEnum113.Edit)
			{
				if (this.gclass572_0.genum134_0 == GEnum134.Compose)
				{
					this.gclass572_0.gclass808_0.method_6(false);
					if (this.gclass572_0.gclass808_0.bool_12 || this.gclass572_0.gclass808_0.method_66())
					{
						this.gclass572_0.bool_12 = true;
						this.gclass572_0.bool_14 = true;
					}
				}
				this.gclass572_0.method_15(true);
			}
			if (this.method_4())
			{
				this.bool_6 = false;
				this.bool_7 = true;
				this.method_19(false, false);
			}
			if (this.int_0 < 0 || this.int_0 >= this.list_0.Count)
			{
				return;
			}
			this.gclass903_0 = this.list_0[this.int_0];
			if (!this.gclass903_0.method_6())
			{
				if (this.int_0 - 1 < 0)
				{
					return;
				}
				this.int_0--;
				this.gclass903_0 = this.list_0[this.int_0];
			}
			this.method_7(true);
			GClass902.GClass903 gclass = this.gclass903_0;
			if (gclass != null)
			{
				gclass.method_8(true);
			}
			this.method_0(this.int_0 > 0);
			this.method_1(true);
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "Fatal error when saving undo state", GEnum206.Runtime);
		}
		this.method_7(false);
	}

	// Token: 0x06002E94 RID: 11924 RVA: 0x001231EC File Offset: 0x001213EC
	internal void Redo()
	{
		if (this.int_0 >= 0 && this.int_0 < this.list_0.Count)
		{
			if (GClass1187.genum113_1 == GEnum113.Edit)
			{
				this.gclass572_0.method_11(true);
			}
			if (this.method_4())
			{
				this.bool_6 = false;
				this.bool_7 = true;
				this.method_19(false, false);
			}
			this.gclass903_0 = this.list_0[this.int_0];
			if (this.gclass903_0.method_6())
			{
				if (this.int_0 + 1 >= this.list_0.Count)
				{
					return;
				}
				this.int_0++;
				this.gclass903_0 = this.list_0[this.int_0];
			}
			this.method_7(true);
			GClass902.GClass903 gclass = this.gclass903_0;
			if (gclass != null)
			{
				gclass.method_8(false);
			}
			this.method_0(true);
			this.method_1(this.int_0 < this.list_0.Count - 1);
			this.method_7(false);
			return;
		}
	}

	// Token: 0x040021F0 RID: 8688
	internal GClass572 gclass572_0;

	// Token: 0x040021F1 RID: 8689
	private List<GClass902.GClass903> list_0;

	// Token: 0x040021F2 RID: 8690
	private Stack<GClass902.GClass903> stack_0;

	// Token: 0x040021F3 RID: 8691
	private GClass902.GClass903 gclass903_0;

	// Token: 0x040021F4 RID: 8692
	private GClass894 currentHandler;

	// Token: 0x040021F5 RID: 8693
	private int int_0 = -1;

	// Token: 0x040021F6 RID: 8694
	internal GClass1095 gclass1095_0;

	// Token: 0x040021F7 RID: 8695
	internal GClass635 gclass635_0;

	// Token: 0x040021F8 RID: 8696
	public GDelegate128 gdelegate128_0;

	// Token: 0x040021F9 RID: 8697
	public GDelegate128 gdelegate128_1;

	// Token: 0x040021FA RID: 8698
	private bool bool_0;

	// Token: 0x040021FB RID: 8699
	private bool bool_1;

	// Token: 0x040021FC RID: 8700
	private bool bool_2;

	// Token: 0x040021FD RID: 8701
	internal bool bool_3;

	// Token: 0x040021FE RID: 8702
	private bool[] bool_4;

	// Token: 0x040021FF RID: 8703
	private bool bool_5;

	// Token: 0x04002200 RID: 8704
	internal bool bool_6;

	// Token: 0x04002201 RID: 8705
	internal bool bool_7 = true;

	// Token: 0x04002202 RID: 8706
	internal bool bool_8;

	// Token: 0x04002203 RID: 8707
	private bool bool_9;

	// Token: 0x04002204 RID: 8708
	private bool bool_10;

	// Token: 0x020005E5 RID: 1509
	public sealed class GClass903
	{
		// Token: 0x06002E95 RID: 11925 RVA: 0x0002359A File Offset: 0x0002179A
		internal GClass903(GClass902 gclass902_1)
		{
			this.gclass902_0 = gclass902_1;
			this.gclass902_0.currentHandler = null;
			this.gclass902_0.method_5(false);
			this.list_0 = new List<GClass894>();
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x000235CC File Offset: 0x000217CC
		internal GClass894 method_0(GEnum142 genum142_0)
		{
			if (this.gclass902_0.bool_4[(int)genum142_0])
			{
				return null;
			}
			this.list_0.Add(GClass894.Create(genum142_0, this.gclass902_0));
			return this.list_0[this.method_7() - 1];
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x00023609 File Offset: 0x00021809
		internal void method_1(GEnum142 genum142_0)
		{
			this.list_0.Remove(this.method_2(genum142_0));
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x001232F0 File Offset: 0x001214F0
		internal GClass894 method_2(GEnum142 genum142_0)
		{
			GClass902.GClass903.GClass905 categoryMatcherForFind = new GClass902.GClass903.GClass905();
			categoryMatcherForFind.genum142_0 = genum142_0;
			return this.list_0.Find((GClass894 gclass894_0) => gclass894_0.method_2() == categoryMatcherForFind.genum142_0);
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x0002361E File Offset: 0x0002181E
		internal GClass894 method_3(int int_0)
		{
			if (this.list_0.Count <= int_0)
			{
				return null;
			}
			return this.list_0[int_0];
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x0002363C File Offset: 0x0002183C
		internal bool method_4()
		{
			return this.list_0.Count > 0;
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x0002364C File Offset: 0x0002184C
		internal bool method_5()
		{
			return this.list_0.Find(new Predicate<GClass894>(GClass902.GClass903.GClass904.instance.method_0)) != null;
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x0002366C File Offset: 0x0002186C
		internal bool method_6()
		{
			return this.list_0.Find((GClass894 gclass894_0) => gclass894_0.method_15(true) > 0) != null;
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x0002369B File Offset: 0x0002189B
		internal int method_7()
		{
			return this.list_0.Count;
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x00123334 File Offset: 0x00121534
		internal void method_8(bool bool_0)
		{
			foreach (GClass894 gclass in this.list_0)
			{
				if (!this.gclass902_0.bool_4[(int)gclass.method_2()])
				{
					GDelegate130 gdelegate = (!bool_0) ? new GDelegate130(gclass.method_21) : new GDelegate130(gclass.method_20);
					try
					{
						gdelegate();
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x001233CC File Offset: 0x001215CC
		internal int method_9()
		{
			int num = 0;
			int num2 = 0;
			for (GClass894 gclass = this.method_3(0); gclass != null; gclass = this.method_3(num))
			{
				gclass.method_19();
				if (!gclass.method_16())
				{
					num2++;
					this.method_1(gclass.method_2());
				}
				else
				{
					num++;
				}
			}
			return num2;
		}

		// Token: 0x04002205 RID: 8709
		internal GClass902 gclass902_0;

		// Token: 0x04002206 RID: 8710
		private List<GClass894> list_0;

		// Token: 0x020005E6 RID: 1510
		[Serializable]
		public sealed class GClass904
		{
			// Token: 0x06002EA0 RID: 11936 RVA: 0x000236A8 File Offset: 0x000218A8
			internal bool method_0(GClass894 gclass894_0)
			{
				return gclass894_0.method_16();
			}

			// Token: 0x04002207 RID: 8711
			public static readonly GClass902.GClass903.GClass904 instance = new GClass902.GClass903.GClass904();

			// Token: 0x04002208 RID: 8712
			public static Predicate<GClass894> cachedHasHistory;

			// Token: 0x04002209 RID: 8713
			public static Predicate<GClass894> cachedHasUndoEntries;
		}

		// Token: 0x020005E7 RID: 1511
		public sealed class GClass905
		{
			// Token: 0x0400220A RID: 8714
			public GEnum142 genum142_0;
		}
	}
}
