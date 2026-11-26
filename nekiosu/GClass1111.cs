using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

// Token: 0x0200081C RID: 2076
[Attribute2]
public static class GClass1111
{
	// Token: 0x06003C6D RID: 15469 RVA: 0x0002B55D File Offset: 0x0002975D
	public static IEnumerable<GStruct125> smethod_0(double double_0, double double_1, double double_2, double double_3, double double_4, int int_0)
	{
		return new GClass1111.GClass1113(-2)
		{
			double_7 = double_0,
			double_9 = double_1,
			double_5 = double_2,
			double_3 = double_3,
			double_1 = double_4,
			int_3 = int_0
		};
	}

	// Token: 0x06003C6E RID: 15470 RVA: 0x0002B592 File Offset: 0x00029792
	private static IEnumerable<GStruct125> smethod_1(int int_0, double double_0, double double_1, bool bool_0, double double_2, double double_3, double double_4)
	{
		return new GClass1111.GClass1112(-2)
		{
			int_3 = int_0,
			double_7 = double_0,
			double_9 = double_1,
			bool_1 = bool_0,
			double_3 = double_2,
			double_1 = double_3,
			double_5 = double_4
		};
	}

	// Token: 0x0200081D RID: 2077
	[Attribute2]
	public sealed class GClass1112 : IDisposable, IEnumerable, IEnumerator, IEnumerable<GStruct125>, IEnumerator<GStruct125>
	{
		// Token: 0x06003C6F RID: 15471 RVA: 0x0002B5CF File Offset: 0x000297CF
		[DebuggerHidden]
		public GClass1112(int int_4)
		{
			this.int_0 = int_4;
			this.int_1 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void method_0()
		{
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x0002B5EE File Offset: 0x000297EE
		void IDisposable.Dispose()
		{
			this.method_0();
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x00193068 File Offset: 0x00191268
		private bool method_1()
		{
			int num = this.int_0;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				this.int_0 = -1;
				this.double_10 += this.double_0;
			}
			else
			{
				this.int_0 = -1;
				this.double_10 = this.double_0;
			}
			if (this.double_10 <= this.double_2 && this.double_10 < this.double_2 - this.double_4)
			{
				double num2 = this.double_10 / this.double_2;
				double num3 = this.bool_0 ? (1.0 - num2) : num2;
				this.gstruct125_0 = new GStruct125
				{
					genum166_0 = (GEnum166)0,
					int_0 = this.int_2,
					double_1 = this.double_6,
					double_0 = this.double_6 + num3 * this.double_8,
					double_2 = num2
				};
				this.int_0 = 1;
				return true;
			}
			return false;
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x0002B5F6 File Offset: 0x000297F6
		bool IEnumerator.MoveNext()
		{
			return this.method_1();
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x0002B5FE File Offset: 0x000297FE
		[DebuggerHidden]
		private GStruct125 method_2()
		{
			return this.gstruct125_0;
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06003C75 RID: 15477 RVA: 0x0002B606 File Offset: 0x00029806
		GStruct125 IEnumerator<GStruct125>.Current
		{
			get
			{
				return this.method_2();
			}
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void method_3()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x0002B60E File Offset: 0x0002980E
		void IEnumerator.Reset()
		{
			this.method_3();
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x0002B616 File Offset: 0x00029816
		[DebuggerHidden]
		private object method_4()
		{
			return this.gstruct125_0;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06003C79 RID: 15481 RVA: 0x0002B623 File Offset: 0x00029823
		object IEnumerator.Current
		{
			get
			{
				return this.method_4();
			}
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x00193158 File Offset: 0x00191358
		[DebuggerHidden]
		private IEnumerator<GStruct125> method_5()
		{
			GClass1111.GClass1112 gclass;
			if (this.int_0 == -2 && this.int_1 == Thread.CurrentThread.ManagedThreadId)
			{
				this.int_0 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass1111.GClass1112(0);
			}
			gclass.int_2 = this.int_3;
			gclass.double_6 = this.double_7;
			gclass.double_8 = this.double_9;
			gclass.bool_0 = this.bool_1;
			gclass.double_2 = this.double_3;
			gclass.double_0 = this.double_1;
			gclass.double_4 = this.double_5;
			return gclass;
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x0002B62B File Offset: 0x0002982B
		IEnumerator<GStruct125> IEnumerable<GStruct125>.GetEnumerator()
		{
			return this.method_5();
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x0002B62B File Offset: 0x0002982B
		[DebuggerHidden]
		private IEnumerator method_6()
		{
			return this.method_5();
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x0002B633 File Offset: 0x00029833
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.method_6();
		}

		// Token: 0x04002C95 RID: 11413
		private int int_0;

		// Token: 0x04002C96 RID: 11414
		private GStruct125 gstruct125_0;

		// Token: 0x04002C97 RID: 11415
		private int int_1;

		// Token: 0x04002C98 RID: 11416
		private double double_0;

		// Token: 0x04002C99 RID: 11417
		public double double_1;

		// Token: 0x04002C9A RID: 11418
		private double double_2;

		// Token: 0x04002C9B RID: 11419
		public double double_3;

		// Token: 0x04002C9C RID: 11420
		private double double_4;

		// Token: 0x04002C9D RID: 11421
		public double double_5;

		// Token: 0x04002C9E RID: 11422
		private bool bool_0;

		// Token: 0x04002C9F RID: 11423
		public bool bool_1;

		// Token: 0x04002CA0 RID: 11424
		private int int_2;

		// Token: 0x04002CA1 RID: 11425
		public int int_3;

		// Token: 0x04002CA2 RID: 11426
		private double double_6;

		// Token: 0x04002CA3 RID: 11427
		public double double_7;

		// Token: 0x04002CA4 RID: 11428
		private double double_8;

		// Token: 0x04002CA5 RID: 11429
		public double double_9;

		// Token: 0x04002CA6 RID: 11430
		private double double_10;
	}

	// Token: 0x0200081E RID: 2078
	[Attribute2]
	public sealed class GClass1113 : IDisposable, IEnumerable, IEnumerator, IEnumerable<GStruct125>, IEnumerator<GStruct125>
	{
		// Token: 0x06003C7E RID: 15486 RVA: 0x0002B63B File Offset: 0x0002983B
		[DebuggerHidden]
		public GClass1113(int int_6)
		{
			this.int_0 = int_6;
			this.int_1 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06003C7F RID: 15487 RVA: 0x001931E8 File Offset: 0x001913E8
		[DebuggerHidden]
		private void method_0()
		{
			int num = this.int_0;
			if (num == -3 || num == 2)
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

		// Token: 0x06003C80 RID: 15488 RVA: 0x0002B65A File Offset: 0x0002985A
		void IDisposable.Dispose()
		{
			this.method_0();
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x00193220 File Offset: 0x00191420
		private bool method_1()
		{
			bool result;
			try
			{
				switch (this.int_0)
				{
				case 0:
					this.int_0 = -1;
					this.double_10 = Math.Min(100000.0, this.double_0);
					this.double_2 = GClass1614.smethod_19(this.double_2, 0.0, this.double_10);
					this.double_11 = this.double_4 * 10.0;
					this.gstruct125_0 = new GStruct125
					{
						genum166_0 = (GEnum166)2,
						int_0 = 0,
						double_1 = this.double_6,
						double_0 = this.double_6,
						double_2 = 0.0
					};
					this.int_0 = 1;
					return true;
				case 1:
					this.int_0 = -1;
					if (this.double_2 == 0.0)
					{
						goto IL_279;
					}
					this.int_5 = 0;
					break;
				case 2:
					this.int_0 = -3;
					goto IL_1A2;
				case 3:
					this.int_0 = -1;
					goto IL_1CC;
				case 4:
					this.int_0 = -1;
					this.gstruct125_0 = new GStruct125
					{
						genum166_0 = (GEnum166)3,
						int_0 = this.int_4,
						double_1 = this.double_6 + (double)(this.int_2 - 1) * this.double_8,
						double_0 = this.double_6 + this.double_12,
						double_2 = (double)(this.int_2 % 2)
					};
					this.int_0 = 5;
					return true;
				case 5:
					this.int_0 = -1;
					return false;
				default:
					return false;
				}
				IL_11A:
				if (this.int_5 >= this.int_2)
				{
					goto IL_279;
				}
				this.double_13 = this.double_6 + (double)this.int_5 * this.double_8;
				bool flag = this.int_5 % 2 == 1;
				IEnumerable<GStruct125> enumerable = GClass1111.smethod_1(this.int_5, this.double_13, this.double_8, flag, this.double_10, this.double_2, this.double_11);
				if (flag)
				{
					enumerable = enumerable.Reverse<GStruct125>();
				}
				this.ienumerator_0 = enumerable.GetEnumerator();
				this.int_0 = -3;
				IL_1A2:
				if (this.ienumerator_0.MoveNext())
				{
					GStruct125 gstruct = this.ienumerator_0.Current;
					this.gstruct125_0 = gstruct;
					this.int_0 = 2;
					return true;
				}
				this.method_2();
				this.ienumerator_0 = null;
				if (this.int_5 < this.int_2 - 1)
				{
					this.gstruct125_0 = new GStruct125
					{
						genum166_0 = (GEnum166)4,
						int_0 = this.int_5,
						double_1 = this.double_6 + (double)this.int_5 * this.double_8,
						double_0 = this.double_13 + this.double_8,
						double_2 = (double)((this.int_5 + 1) % 2)
					};
					this.int_0 = 3;
					return true;
				}
				IL_1CC:
				this.int_5++;
				goto IL_11A;
				IL_279:
				this.double_12 = (double)this.int_2 * this.double_8;
				this.int_4 = this.int_2 - 1;
				double num = this.double_6 + (double)this.int_4 * this.double_8;
				double num2 = Math.Max(this.double_6 + this.double_12 / 2.0, num + this.double_8 + -36.0);
				double num3 = (num2 - num) / this.double_8;
				if (this.int_2 % 2 == 0)
				{
					num3 = 1.0 - num3;
				}
				this.gstruct125_0 = new GStruct125
				{
					genum166_0 = (GEnum166)1,
					int_0 = this.int_4,
					double_1 = num,
					double_0 = num2,
					double_2 = num3
				};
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

		// Token: 0x06003C82 RID: 15490 RVA: 0x0002B662 File Offset: 0x00029862
		bool IEnumerator.MoveNext()
		{
			return this.method_1();
		}

		// Token: 0x06003C83 RID: 15491 RVA: 0x0002B66A File Offset: 0x0002986A
		private void method_2()
		{
			this.int_0 = -1;
			if (this.ienumerator_0 != null)
			{
				this.ienumerator_0.Dispose();
			}
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x0002B686 File Offset: 0x00029886
		[DebuggerHidden]
		private GStruct125 method_3()
		{
			return this.gstruct125_0;
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06003C85 RID: 15493 RVA: 0x0002B68E File Offset: 0x0002988E
		GStruct125 IEnumerator<GStruct125>.Current
		{
			get
			{
				return this.method_3();
			}
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void method_4()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x0002B696 File Offset: 0x00029896
		void IEnumerator.Reset()
		{
			this.method_4();
		}

		// Token: 0x06003C88 RID: 15496 RVA: 0x0002B69E File Offset: 0x0002989E
		[DebuggerHidden]
		private object method_5()
		{
			return this.gstruct125_0;
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06003C89 RID: 15497 RVA: 0x0002B6AB File Offset: 0x000298AB
		object IEnumerator.Current
		{
			get
			{
				return this.method_5();
			}
		}

		// Token: 0x06003C8A RID: 15498 RVA: 0x00193628 File Offset: 0x00191828
		[DebuggerHidden]
		private IEnumerator<GStruct125> method_6()
		{
			GClass1111.GClass1113 gclass;
			if (this.int_0 == -2 && this.int_1 == Thread.CurrentThread.ManagedThreadId)
			{
				this.int_0 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass1111.GClass1113(0);
			}
			gclass.double_6 = this.double_7;
			gclass.double_8 = this.double_9;
			gclass.double_4 = this.double_5;
			gclass.double_2 = this.double_3;
			gclass.double_0 = this.double_1;
			gclass.int_2 = this.int_3;
			return gclass;
		}

		// Token: 0x06003C8B RID: 15499 RVA: 0x0002B6B3 File Offset: 0x000298B3
		IEnumerator<GStruct125> IEnumerable<GStruct125>.GetEnumerator()
		{
			return this.method_6();
		}

		// Token: 0x06003C8C RID: 15500 RVA: 0x0002B6B3 File Offset: 0x000298B3
		[DebuggerHidden]
		private IEnumerator method_7()
		{
			return this.method_6();
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x0002B6BB File Offset: 0x000298BB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.method_7();
		}

		// Token: 0x04002CA7 RID: 11431
		private int int_0;

		// Token: 0x04002CA8 RID: 11432
		private GStruct125 gstruct125_0;

		// Token: 0x04002CA9 RID: 11433
		private int int_1;

		// Token: 0x04002CAA RID: 11434
		private double double_0;

		// Token: 0x04002CAB RID: 11435
		public double double_1;

		// Token: 0x04002CAC RID: 11436
		private double double_2;

		// Token: 0x04002CAD RID: 11437
		public double double_3;

		// Token: 0x04002CAE RID: 11438
		private double double_4;

		// Token: 0x04002CAF RID: 11439
		public double double_5;

		// Token: 0x04002CB0 RID: 11440
		private double double_6;

		// Token: 0x04002CB1 RID: 11441
		public double double_7;

		// Token: 0x04002CB2 RID: 11442
		private double double_8;

		// Token: 0x04002CB3 RID: 11443
		public double double_9;

		// Token: 0x04002CB4 RID: 11444
		private int int_2;

		// Token: 0x04002CB5 RID: 11445
		public int int_3;

		// Token: 0x04002CB6 RID: 11446
		private double double_10;

		// Token: 0x04002CB7 RID: 11447
		private double double_11;

		// Token: 0x04002CB8 RID: 11448
		private double double_12;

		// Token: 0x04002CB9 RID: 11449
		private int int_4;

		// Token: 0x04002CBA RID: 11450
		private int int_5;

		// Token: 0x04002CBB RID: 11451
		private double double_13;

		// Token: 0x04002CBC RID: 11452
		private IEnumerator<GStruct125> ienumerator_0;
	}
}
