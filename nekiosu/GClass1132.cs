using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

// Token: 0x0200084A RID: 2122
public abstract class GClass1132
{
	// Token: 0x06003D92 RID: 15762 RVA: 0x0002C322 File Offset: 0x0002A522
	protected GClass1132(GClass1051 gclass1051_1)
	{
		this.gclass1051_0 = gclass1051_1.method_62();
	}

	// Token: 0x06003D93 RID: 15763
	protected abstract GEnum149 GetPlayMode();

	// Token: 0x06003D94 RID: 15764 RVA: 0x0002C345 File Offset: 0x0002A545
	public virtual GClass1148[] GetModOptions()
	{
		return this.gclass1148_0;
	}

	// Token: 0x06003D95 RID: 15765 RVA: 0x0002C34D File Offset: 0x0002A54D
	public virtual void SetModOptions(GClass1148[] gclass1148_1)
	{
		this.gclass1148_0 = gclass1148_1;
	}

	// Token: 0x06003D96 RID: 15766 RVA: 0x00196464 File Offset: 0x00194664
	public GEnum148[] method_0()
	{
		IEnumerable<GEnum148> ienumerable_ = this.method_3().Select(new Func<GClass1148, GEnum148>(this.method_2));
		return this.method_1(ienumerable_).Distinct<GEnum148>().ToArray<GEnum148>();
	}

	// Token: 0x06003D97 RID: 15767 RVA: 0x0019649C File Offset: 0x0019469C
	private static int smethod_0(GEnum148 genum148_0)
	{
		GEnum148 genum = genum148_0 & GEnum148.KeyMod & ~GEnum148.KeyCoop;
		int num = 0;
		while (genum != GEnum148.None)
		{
			genum &= genum - 1;
			num++;
		}
		return num;
	}

	// Token: 0x06003D98 RID: 15768 RVA: 0x0002C356 File Offset: 0x0002A556
	private IEnumerable<GEnum148> method_1(IEnumerable<GEnum148> ienumerable_0)
	{
		return new GClass1132.GClass1141(-2)
		{
			ienumerable_1 = ienumerable_0
		};
	}

	// Token: 0x06003D99 RID: 15769 RVA: 0x001964CC File Offset: 0x001946CC
	private GEnum148 method_2(GClass1148 gclass1148_1)
	{
		GClass1150 gclass = gclass1148_2 as GClass1150;
		if (gclass != null)
		{
			return gclass.method_0();
		}
		GClass1149 gclass2 = gclass1148_2 as GClass1149;
		if (gclass2 != null)
		{
			return gclass2.method_0().Aggregate(GEnum148.None, (GEnum148 genum148_0, GClass1148 gclass1148_1) => genum148_0 | this.method_2(gclass1148_1));
		}
		throw new InvalidOperationException();
	}

	// Token: 0x06003D9A RID: 15770 RVA: 0x0002C366 File Offset: 0x0002A566
	private GClass1148[] method_3()
	{
		return GClass1132.smethod_3(this.GetModOptions() ?? new GClass1148[0], new GClass1148[0], 0).ToArray<GClass1148>();
	}

	// Token: 0x06003D9B RID: 15771 RVA: 0x0002C389 File Offset: 0x0002A589
	public virtual void ReleaseHitObjectManager()
	{
		GClass1095 gclass = this.gclass1095_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.gclass1095_0 = null;
	}

	// Token: 0x06003D9C RID: 15772 RVA: 0x0002C3A3 File Offset: 0x0002A5A3
	public static GEnum148 smethod_1(GEnum148 genum148_0)
	{
		return genum148_0 & (GClass1135.smethod_6(genum148_0) | GClass1134.smethod_5() | GClass1137.smethod_5() | GClass1136.smethod_6());
	}

	// Token: 0x06003D9D RID: 15773 RVA: 0x00196514 File Offset: 0x00194714
	public static GEnum148 smethod_2(GEnum148 genum148_0, GEnum149 genum149_0, GClass1051 gclass1051_1)
	{
		GEnum148 result;
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			result = (genum148_0 & GClass1134.smethod_5());
			break;
		case GEnum149.CatchTheBeat:
			result = (genum148_0 & GClass1137.smethod_5());
			break;
		case GEnum149.OsuMania:
			result = (GClass1005.smethod_5(gclass1051_1, genum148_0) & GClass1136.smethod_6());
			break;
		default:
			result = (genum148_0 & GClass1135.smethod_6(genum148_0));
			break;
		}
		return result;
	}

	// Token: 0x06003D9E RID: 15774
	internal abstract GClass1095 CreateHitObjectManager();

	// Token: 0x06003D9F RID: 15775 RVA: 0x000090C4 File Offset: 0x000072C4
	protected virtual bool RequiresReload(GEnum148 genum148_0)
	{
		return false;
	}

	// Token: 0x06003DA0 RID: 15776 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void ProcessHitObjects()
	{
	}

	// Token: 0x06003DA1 RID: 15777
	protected abstract double Calculate(Dictionary<string, string> dictionary_0);

	// Token: 0x06003DA2 RID: 15778 RVA: 0x0002C3BF File Offset: 0x0002A5BF
	protected virtual double Method9854()
	{
		return -1.0;
	}

	// Token: 0x06003DA3 RID: 15779
	protected abstract bool Method1820();

	// Token: 0x06003DA4 RID: 15780 RVA: 0x00196564 File Offset: 0x00194764
	private void method_4()
	{
		int num;
		if ((this.gclass1095_0.gclass615_0 & GEnum148.DoubleTime) > GEnum148.None)
		{
			num = 150;
		}
		else
		{
			num = (((this.gclass1095_0.gclass615_0 & GEnum148.HalfTime) <= GEnum148.None) ? 100 : 75);
		}
		this.double_0 = ((this.gclass1123_0 != null) ? GClass1124.smethod_16(this.gclass1095_0.gclass615_0, this.gclass1123_0) : ((double)num / 100.0));
	}

	// Token: 0x06003DA5 RID: 15781 RVA: 0x001965E8 File Offset: 0x001947E8
	private void method_5(GEnum148 genum148_0)
	{
		this.list_0 = null;
		GClass1095 gclass = this.gclass1095_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.gclass1095_0 = this.CreateHitObjectManager();
		if (!this.gclass1051_0.bool_8)
		{
			int int_ = this.gclass1051_0.int_2;
			this.gclass1051_0.method_63();
			this.gclass1051_0.int_2 = int_;
		}
		this.gclass1095_0.gclass1118_0 = this.gclass1118_0;
		this.gclass1095_0.gclass1123_0 = this.gclass1123_0;
		this.gclass1095_0.gclass1116_0 = this.gclass1116_0;
		this.gclass1095_0.method_4(this.gclass1051_0, genum148_0);
		this.method_4();
		this.gclass1095_0.RecalculateDifficulty(false, false, true);
		if (this.gclass1051_0.bool_8)
		{
			this.gclass1095_0.method_35(GEnum217.HitObjects, false, true, true);
			this.list_0 = new List<GClass1056>(this.gclass1095_0.list_3);
			this.ProcessHitObjects();
			if (this.gclass1095_0 is GClass1097)
			{
				this.gclass1095_0.method_25();
				if (this.gclass1116_0 != null && this.gclass1116_0.gclass1115_0 != null)
				{
					this.gclass1095_0.action_0 = delegate()
					{
						this.list_0 = new List<GClass1056>(this.gclass1095_0.list_3);
						this.ProcessHitObjects();
					};
					this.gclass1095_0.method_8();
				}
			}
		}
	}

	// Token: 0x06003DA6 RID: 15782 RVA: 0x0019672C File Offset: 0x0019492C
	private void method_6(GClass1095 gclass1095_1)
	{
		this.gclass1051_0 = gclass1095_1.gclass1051_0;
		if (this.gclass1095_0 != gclass1095_1)
		{
			GClass1095 gclass = this.gclass1095_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
		}
		gclass1095_1.method_28();
		this.gclass1095_0 = this.CreateHitObjectManager();
		this.gclass1095_0.gclass1118_0 = this.gclass1118_0;
		this.gclass1095_0.gclass1123_0 = this.gclass1123_0;
		this.gclass1095_0.method_4(this.gclass1051_0, gclass1095_1.gclass615_0);
		this.method_4();
		this.gclass1095_0.RecalculateDifficulty(false, false, false);
		this.gclass1095_0.method_36(gclass1095_1.list_3);
		this.list_0 = this.gclass1095_0.list_3;
		this.ProcessHitObjects();
		this.gclass1095_0.method_25();
	}

	// Token: 0x06003DA7 RID: 15783 RVA: 0x0002C3CA File Offset: 0x0002A5CA
	protected void method_7()
	{
		if (this.bool_0)
		{
			throw new OperationCanceledException();
		}
	}

	// Token: 0x06003DA8 RID: 15784 RVA: 0x001967F8 File Offset: 0x001949F8
	internal double method_8(GEnum148 genum148_0, Dictionary<string, string> dictionary_0, GClass1095 gclass1095_1)
	{
		if (this.gclass1051_0 == null)
		{
			return -1.0;
		}
		double result;
		try
		{
			if (gclass1095_1 != null)
			{
				this.method_6(gclass1095_1);
				if (this.list_0 == null)
				{
					return 0.0;
				}
			}
			else if (this.list_0 != null && !this.RequiresReload(genum148_0))
			{
				this.gclass1095_0.gclass615_0 = genum148_0;
				this.method_4();
				this.gclass1095_0.RecalculateDifficulty(false, false, false);
			}
			else
			{
				this.method_5(genum148_0);
				if (this.list_0 == null)
				{
					return 0.0;
				}
			}
			if (this.nullable_0 != null || this.nullable_1 != null)
			{
				int windowStart = this.nullable_0.GetValueOrDefault(int.MinValue);
				int windowEnd = this.nullable_1.GetValueOrDefault(int.MaxValue);
				this.list_0 = this.list_0.FindAll((GClass1056 gclass1056_0) => gclass1056_0.int_0 >= windowStart && gclass1056_0.int_0 <= windowEnd);
			}
			result = this.Calculate(dictionary_0);
		}
		catch (Exception)
		{
			result = 0.0;
		}
		return result;
	}

	// Token: 0x06003DA9 RID: 15785 RVA: 0x0002C3DC File Offset: 0x0002A5DC
	internal static IEnumerable<GClass1148> smethod_3(GClass1148[] gclass1148_1, IEnumerable<GClass1148> ienumerable_0, int int_0)
	{
		return new GClass1132.GClass1138(-2)
		{
			gclass1148_2 = gclass1148_1,
			ienumerable_1 = ienumerable_0,
			int_3 = int_0
		};
	}

	// Token: 0x06003DAA RID: 15786 RVA: 0x00196920 File Offset: 0x00194B20
	internal static GClass1153 smethod_4(GClass1148 gclass1148_1)
	{
		GClass1150 gclass = gclass1148_1 as GClass1150;
		if (gclass != null)
		{
			GClass1153 gclass2 = new GClass1153();
			gclass2.method_1(new GClass1150[]
			{
				gclass
			});
			gclass2.method_3(1);
			return gclass2;
		}
		GClass1149 gclass3 = gclass1148_1 as GClass1149;
		if (gclass3 == null)
		{
			throw new InvalidOperationException();
		}
		IEnumerable<GClass1148> enumerable = Enumerable.Empty<GClass1148>();
		int num = 0;
		GClass1148[] array = gclass3.method_0();
		for (int i = 0; i < array.Length; i++)
		{
			GClass1153 gclass4 = GClass1132.smethod_4(array[i]);
			enumerable = enumerable.Concat(gclass4.method_0());
			num += gclass4.method_2();
		}
		GClass1153 gclass5 = new GClass1153();
		gclass5.method_1(enumerable);
		gclass5.method_3(num);
		return gclass5;
	}

	// Token: 0x04002D3C RID: 11580
	internal GClass1051 gclass1051_0;

	// Token: 0x04002D3D RID: 11581
	internal GClass1095 gclass1095_0;

	// Token: 0x04002D3E RID: 11582
	internal List<GClass1056> list_0;

	// Token: 0x04002D3F RID: 11583
	internal double double_0 = 1.0;

	// Token: 0x04002D40 RID: 11584
	internal GClass1118 gclass1118_0;

	// Token: 0x04002D41 RID: 11585
	internal GClass1123 gclass1123_0;

	// Token: 0x04002D42 RID: 11586
	internal GClass1116 gclass1116_0;

	// Token: 0x04002D43 RID: 11587
	private GClass1148[] gclass1148_0;

	// Token: 0x04002D44 RID: 11588
	internal int? nullable_0;

	// Token: 0x04002D45 RID: 11589
	internal int? nullable_1;

	// Token: 0x04002D46 RID: 11590
	internal volatile bool bool_0;

	// Token: 0x0200084B RID: 2123
	public sealed class GClass1138 : IDisposable, IEnumerable, IEnumerator, IEnumerable<GClass1148>, IEnumerator<GClass1148>
	{
		// Token: 0x06003DAD RID: 15789 RVA: 0x0002C423 File Offset: 0x0002A623
		[DebuggerHidden]
		public GClass1138(int int_5)
		{
			this.int_0 = int_5;
			this.int_1 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06003DAE RID: 15790 RVA: 0x001969C0 File Offset: 0x00194BC0
		[DebuggerHidden]
		private void method_0()
		{
			int num = this.int_0;
			if (num == -3 || num == 4)
			{
				try
				{
				}
				finally
				{
					this.method_2();
				}
			}
		}

		// Token: 0x06003DAF RID: 15791 RVA: 0x0002C442 File Offset: 0x0002A642
		void IDisposable.Dispose()
		{
			this.method_0();
		}

		// Token: 0x06003DB0 RID: 15792 RVA: 0x001969F8 File Offset: 0x00194BF8
		private bool method_1()
		{
			bool result;
			try
			{
				switch (this.int_0)
				{
				case 0:
				{
					this.int_0 = -1;
					int num = this.int_2;
					if (num == 0)
					{
						this.gclass1148_0 = new GClass1150(GEnum148.None);
						this.int_0 = 1;
						return true;
					}
					if (num != 1)
					{
						this.gclass1148_0 = new GClass1149(this.ienumerable_0.ToArray<GClass1148>());
						this.int_0 = 3;
						return true;
					}
					this.gclass1148_0 = this.ienumerable_0.Single<GClass1148>();
					this.int_0 = 2;
					return true;
				}
				case 1:
					this.int_0 = -1;
					break;
				case 2:
					this.int_0 = -1;
					break;
				case 3:
					this.int_0 = -1;
					break;
				case 4:
					this.int_0 = -3;
					goto IL_19F;
				default:
					return false;
				}
				this.int_4 = 0;
				IL_D8:
				if (this.int_4 >= this.gclass1148_1.Length)
				{
					return false;
				}
				GClass1132.GClass1139 moveNextClosure = new GClass1132.GClass1139();
				moveNextClosure.gclass1153_0 = GClass1132.smethod_4(this.gclass1148_1[this.int_4]);
				if (!this.ienumerable_0.Any(delegate(GClass1148 gclass1148_0)
				{
					GClass1132.GClass1140 moveNextClosure2 = new GClass1132.GClass1140();
					moveNextClosure2.gclass1148_0 = gclass1148_0;
					return moveNextClosure.gclass1153_0.method_0().Any((GClass1148 gclass1148_0) => moveNextClosure2.gclass1148_0.GetHashCode() == gclass1148_0.GetHashCode());
				}))
				{
					this.ienumerator_0 = GClass1132.smethod_3(this.gclass1148_1.smethod_0(this.int_4 + 1), this.ienumerable_0.Concat(moveNextClosure.gclass1153_0.method_0()), this.int_2 + moveNextClosure.gclass1153_0.method_2()).GetEnumerator();
					this.int_0 = -3;
					goto IL_19F;
				}
				IL_132:
				this.int_4++;
				goto IL_D8;
				IL_19F:
				if (!this.ienumerator_0.MoveNext())
				{
					this.method_2();
					this.ienumerator_0 = null;
					goto IL_132;
				}
				GClass1148 gclass = this.ienumerator_0.Current;
				this.gclass1148_0 = gclass;
				this.int_0 = 4;
				result = true;
			}
			catch
			{
				this.method_0();
				throw;
			}
			return result;
		}

		// Token: 0x06003DB1 RID: 15793 RVA: 0x0002C44A File Offset: 0x0002A64A
		bool IEnumerator.MoveNext()
		{
			return this.method_1();
		}

		// Token: 0x06003DB2 RID: 15794 RVA: 0x0002C452 File Offset: 0x0002A652
		private void method_2()
		{
			this.int_0 = -1;
			if (this.ienumerator_0 != null)
			{
				this.ienumerator_0.Dispose();
			}
		}

		// Token: 0x06003DB3 RID: 15795 RVA: 0x0002C46E File Offset: 0x0002A66E
		[DebuggerHidden]
		private GClass1148 method_3()
		{
			return this.gclass1148_0;
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x0002C476 File Offset: 0x0002A676
		GClass1148 IEnumerator<GClass1148>.Current
		{
			get
			{
				return this.method_3();
			}
		}

		// Token: 0x06003DB5 RID: 15797 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void method_4()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003DB6 RID: 15798 RVA: 0x0002C47E File Offset: 0x0002A67E
		void IEnumerator.Reset()
		{
			this.method_4();
		}

		// Token: 0x06003DB7 RID: 15799 RVA: 0x0002C46E File Offset: 0x0002A66E
		[DebuggerHidden]
		private object method_5()
		{
			return this.gclass1148_0;
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06003DB8 RID: 15800 RVA: 0x0002C486 File Offset: 0x0002A686
		object IEnumerator.Current
		{
			get
			{
				return this.method_5();
			}
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x00196C00 File Offset: 0x00194E00
		[DebuggerHidden]
		private IEnumerator<GClass1148> method_6()
		{
			GClass1132.GClass1138 gclass;
			if (this.int_0 == -2 && this.int_1 == Thread.CurrentThread.ManagedThreadId)
			{
				this.int_0 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass1132.GClass1138(0);
			}
			gclass.gclass1148_1 = this.gclass1148_2;
			gclass.ienumerable_0 = this.ienumerable_1;
			gclass.int_2 = this.int_3;
			return gclass;
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x0002C48E File Offset: 0x0002A68E
		IEnumerator<GClass1148> IEnumerable<GClass1148>.GetEnumerator()
		{
			return this.method_6();
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x0002C48E File Offset: 0x0002A68E
		[DebuggerHidden]
		private IEnumerator method_7()
		{
			return this.method_6();
		}

		// Token: 0x06003DBC RID: 15804 RVA: 0x0002C496 File Offset: 0x0002A696
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.method_7();
		}

		// Token: 0x04002D47 RID: 11591
		private int int_0;

		// Token: 0x04002D48 RID: 11592
		private GClass1148 gclass1148_0;

		// Token: 0x04002D49 RID: 11593
		private int int_1;

		// Token: 0x04002D4A RID: 11594
		private int int_2;

		// Token: 0x04002D4B RID: 11595
		public int int_3;

		// Token: 0x04002D4C RID: 11596
		private IEnumerable<GClass1148> ienumerable_0;

		// Token: 0x04002D4D RID: 11597
		public IEnumerable<GClass1148> ienumerable_1;

		// Token: 0x04002D4E RID: 11598
		private GClass1148[] gclass1148_1;

		// Token: 0x04002D4F RID: 11599
		public GClass1148[] gclass1148_2;

		// Token: 0x04002D50 RID: 11600
		private int int_4;

		// Token: 0x04002D51 RID: 11601
		private IEnumerator<GClass1148> ienumerator_0;
	}

	// Token: 0x0200084E RID: 2126
	public sealed class GClass1139
	{
		// Token: 0x04002D54 RID: 11604
		public GClass1153 gclass1153_0;
	}

	// Token: 0x0200084F RID: 2127
	public sealed class GClass1140
	{
		// Token: 0x04002D55 RID: 11605
		public GClass1148 gclass1148_0;
	}

	// Token: 0x02000850 RID: 2128
	public sealed class GClass1141 : IDisposable, IEnumerable, IEnumerator, IEnumerable<GEnum148>, IEnumerator<GEnum148>
	{
		// Token: 0x06003DC3 RID: 15811 RVA: 0x0002C4B8 File Offset: 0x0002A6B8
		[DebuggerHidden]
		public GClass1141(int int_2)
		{
			this.int_0 = int_2;
			this.int_1 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06003DC4 RID: 15812 RVA: 0x00196CAC File Offset: 0x00194EAC
		[DebuggerHidden]
		private void method_0()
		{
			int num = this.int_0;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					this.method_2();
				}
			}
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x0002C4D7 File Offset: 0x0002A6D7
		void IDisposable.Dispose()
		{
			this.method_0();
		}

		// Token: 0x06003DC6 RID: 15814 RVA: 0x00196CE4 File Offset: 0x00194EE4
		private bool method_1()
		{
			bool result;
			try
			{
				int num = this.int_0;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					this.int_0 = -3;
				}
				else
				{
					this.int_0 = -1;
					this.ienumerator_0 = this.ienumerable_0.GetEnumerator();
					this.int_0 = -3;
				}
				while (this.ienumerator_0.MoveNext())
				{
					GEnum148 genum = this.ienumerator_0.Current;
					if ((genum & (GEnum148.DoubleTime | GEnum148.HalfTime)) != (GEnum148.DoubleTime | GEnum148.HalfTime) && (genum & (GEnum148.Easy | GEnum148.HardRock)) != (GEnum148.Easy | GEnum148.HardRock) && (genum & (GEnum148.Relax | GEnum148.Relax2)) != (GEnum148.Relax | GEnum148.Relax2) && GClass1132.smethod_0(genum) <= 1)
					{
						this.genum148_0 = genum;
						this.int_0 = 1;
						return true;
					}
				}
				this.method_2();
				this.ienumerator_0 = null;
				result = false;
			}
			catch
			{
				this.method_0();
				throw;
			}
			return result;
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x0002C4DF File Offset: 0x0002A6DF
		bool IEnumerator.MoveNext()
		{
			return this.method_1();
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x0002C4E7 File Offset: 0x0002A6E7
		private void method_2()
		{
			this.int_0 = -1;
			if (this.ienumerator_0 != null)
			{
				this.ienumerator_0.Dispose();
			}
		}

		// Token: 0x06003DC9 RID: 15817 RVA: 0x0002C503 File Offset: 0x0002A703
		[DebuggerHidden]
		private GEnum148 method_3()
		{
			return this.genum148_0;
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06003DCA RID: 15818 RVA: 0x0002C50B File Offset: 0x0002A70B
		GEnum148 IEnumerator<GEnum148>.Current
		{
			get
			{
				return this.method_3();
			}
		}

		// Token: 0x06003DCB RID: 15819 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void method_4()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003DCC RID: 15820 RVA: 0x0002C513 File Offset: 0x0002A713
		void IEnumerator.Reset()
		{
			this.method_4();
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x0002C51B File Offset: 0x0002A71B
		[DebuggerHidden]
		private object method_5()
		{
			return this.genum148_0;
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06003DCE RID: 15822 RVA: 0x0002C528 File Offset: 0x0002A728
		object IEnumerator.Current
		{
			get
			{
				return this.method_5();
			}
		}

		// Token: 0x06003DCF RID: 15823 RVA: 0x00196DB8 File Offset: 0x00194FB8
		[DebuggerHidden]
		private IEnumerator<GEnum148> method_6()
		{
			GClass1132.GClass1141 gclass;
			if (this.int_0 == -2 && this.int_1 == Thread.CurrentThread.ManagedThreadId)
			{
				this.int_0 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass1132.GClass1141(0);
			}
			gclass.ienumerable_0 = this.ienumerable_1;
			return gclass;
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x0002C530 File Offset: 0x0002A730
		IEnumerator<GEnum148> IEnumerable<GEnum148>.GetEnumerator()
		{
			return this.method_6();
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x0002C530 File Offset: 0x0002A730
		[DebuggerHidden]
		private IEnumerator method_7()
		{
			return this.method_6();
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x0002C538 File Offset: 0x0002A738
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.method_7();
		}

		// Token: 0x04002D56 RID: 11606
		private int int_0;

		// Token: 0x04002D57 RID: 11607
		private GEnum148 genum148_0;

		// Token: 0x04002D58 RID: 11608
		private int int_1;

		// Token: 0x04002D59 RID: 11609
		private IEnumerable<GEnum148> ienumerable_0;

		// Token: 0x04002D5A RID: 11610
		public IEnumerable<GEnum148> ienumerable_1;

		// Token: 0x04002D5B RID: 11611
		private IEnumerator<GEnum148> ienumerator_0;
	}
}
