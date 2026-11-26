using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x02000725 RID: 1829
[Attribute2]
public static class GClass982
{
	// Token: 0x06003608 RID: 13832 RVA: 0x00168F1C File Offset: 0x0016711C
	public static double smethod_0(GClass1142 gclass1142_0, bool bool_0)
	{
		if (!(gclass1142_0.gclass1056_0 is GClass1062) && gclass1142_0.int_0 != 0)
		{
			GClass1143 gclass = (GClass1143)gclass1142_0;
			GClass1143 gclass1143_ = (GClass1143)gclass1142_0.method_1(0);
			double num = Math.Max(1.0, gclass.method_9() / gclass.double_4);
			double num2 = GClass982.smethod_6(gclass);
			double num3 = GClass982.smethod_4(gclass);
			double num4 = GClass982.smethod_7(gclass);
			double num5 = GClass982.smethod_1(gclass1143_, num, num4, num3, num2);
			double num6 = bool_0 ? GClass982.smethod_3(gclass, num3, num2, num, num4) : 0.0;
			double num7 = GClass982.smethod_2(num, num4, gclass.method_6());
			return GClass1147.smethod_4(1.5, new double[]
			{
				num7,
				num6,
				num5
			}) * GClass982.smethod_9(gclass.double_4);
		}
		return 0.0;
	}

	// Token: 0x06003609 RID: 13833 RVA: 0x00168FFC File Offset: 0x001671FC
	private static double smethod_1(GClass1143 gclass1143_0, double double_0, double double_1, double double_2, double double_3)
	{
		double num = Math.Sqrt(double_3);
		if (gclass1143_0 != null)
		{
			num *= GClass1147.smethod_8(gclass1143_0.method_9(), 15.0, 150.0);
		}
		double num2 = GClass1147.smethod_10(double_2 + num, 1.7) * 0.4 * double_1 * double_0;
		num2 = Math.Max(0.0, num2 - 2.5);
		return GClass1147.smethod_10(num2, 0.45) * 2.4;
	}

	// Token: 0x0600360A RID: 13834 RVA: 0x00169088 File Offset: 0x00167288
	private static double smethod_2(double double_0, double double_1, double double_2)
	{
		return GClass1147.smethod_10((500.0 - double_2 + Math.Abs(double_2 - 500.0)) / 2.0, 2.5) / 140000.0 * (double_1 * double_0);
	}

	// Token: 0x0600360B RID: 13835 RVA: 0x001690D8 File Offset: 0x001672D8
	private static double smethod_3(GClass1143 gclass1143_0, double double_0, double double_1, double double_2, double double_3)
	{
		double num = GClass1147.smethod_10(gclass1143_0.method_6(), 2.2) * 0.01;
		double num2 = GClass1147.smethod_10(double_1 + double_0, 3.3) * 3.0;
		double num3 = (num + num2) * double_3 * double_2 * 0.01;
		num3 = GClass1147.smethod_10(num3, 0.4) * 0.28;
		GClass1143 gclass = (GClass1143)gclass1143_0.method_0(0);
		if (gclass1143_0.method_9() == 0.0 && gclass1143_0.method_34((double)gclass.gclass1056_0.int_0, true) == 0.0 && gclass.double_1 > gclass1143_0.double_1 - gclass1143_0.method_6())
		{
			num3 += 700.0000000000001 / GClass1147.smethod_10(gclass1143_0.double_4, 1.5);
		}
		return num3;
	}

	// Token: 0x0600360C RID: 13836 RVA: 0x001691C0 File Offset: 0x001673C0
	private static double smethod_4(GClass1143 gclass1143_0)
	{
		double num = 0.0;
		foreach (GClass1143 gclass in GClass982.smethod_5(gclass1143_0))
		{
			double num2 = gclass1143_0.method_34((double)gclass.gclass1056_0.int_0, false);
			num2 *= GClass1147.smethod_8(gclass.method_9(), 15.0, 150.0);
			double num3 = GClass982.smethod_8(gclass1143_0.double_1 - gclass.double_1);
			num2 *= num3;
			num += num2;
		}
		return num;
	}

	// Token: 0x0600360D RID: 13837 RVA: 0x00027DCD File Offset: 0x00025FCD
	private static IEnumerable<GClass1143> smethod_5(GClass1143 gclass1143_0)
	{
		return new GClass982.GClass983(-2)
		{
			gclass1143_2 = gclass1143_0
		};
	}

	// Token: 0x0600360E RID: 13838 RVA: 0x00169264 File Offset: 0x00167464
	private static double smethod_6(GClass1143 gclass1143_0)
	{
		double num = 0.0;
		GClass1143 gclass = (GClass1143)gclass1143_0.method_1(0);
		while (gclass != null && gclass.double_1 - gclass1143_0.double_1 <= 3000.0 && gclass1143_0.double_1 >= gclass.double_1 - gclass.method_6())
		{
			double num2 = GClass982.smethod_8(gclass.double_1 - gclass1143_0.double_1);
			num += gclass.method_34((double)gclass1143_0.gclass1056_0.int_0, false) * num2;
			gclass = (GClass1143)gclass.method_1(0);
		}
		return num;
	}

	// Token: 0x0600360F RID: 13839 RVA: 0x001692F4 File Offset: 0x001674F4
	private static double smethod_7(GClass1143 gclass1143_0)
	{
		double num = 0.0;
		int num2 = 0;
		double num3 = 0.0;
		GClass1143 gclass = gclass1143_0;
		GClass1143 gclass2 = null;
		GClass1143 gclass3 = null;
		while (num3 < 2000.0)
		{
			GClass1143 gclass4 = (GClass1143)gclass1143_0.method_0(num2);
			if (gclass4 == null)
			{
				break;
			}
			double num4 = 1.0 - GClass1147.smethod_9(gclass4.double_4, 200.0, 2000.0);
			if (gclass4.method_24() != null && gclass1143_0.method_24() != null)
			{
				double val = Math.Abs(gclass1143_0.method_24().Value - gclass4.method_24().Value);
				double num5 = 3.141592653589793;
				if (gclass.method_24() != null && gclass2 != null && gclass2.method_24() != null && gclass3 != null && gclass3.method_24() != null)
				{
					num5 = Math.Abs(gclass2.method_24().Value - gclass4.method_24().Value);
					num5 += Math.Abs(gclass3.method_24().Value - gclass.method_24().Value);
					double num6 = 1.0;
					num6 *= GClass1147.smethod_9(Math.Min(gclass4.method_24().Value, gclass.method_24().Value) * 180.0 / 3.141592653589793, 20.0, 5.0);
					num6 *= GClass1147.smethod_9(Math.Max(gclass4.method_24().Value, gclass.method_24().Value) * 180.0 / 3.141592653589793, 60.0, 120.0);
					num5 = GClass1614.smethod_16(3.141592653589793, 0.1 * num5, num6);
				}
				double num7 = GClass1147.smethod_8(gclass4.method_9(), 0.0, 50.0);
				num += Math.Cos(3.0 * Math.Min(GClass1147.smethod_13(30.0), Math.Min(val, num5) * num7)) * num4;
			}
			num3 = gclass1143_0.double_1 - gclass4.double_1;
			num2++;
			gclass3 = gclass2;
			gclass2 = gclass;
			gclass = gclass4;
		}
		return GClass1614.smethod_19(2.0 / num, 0.2, 1.0);
	}

	// Token: 0x06003610 RID: 13840 RVA: 0x00027DDD File Offset: 0x00025FDD
	private static double smethod_8(double double_0)
	{
		return GClass1614.smethod_19(2.0 - double_0 / 1500.0, 0.0, 1.0);
	}

	// Token: 0x06003611 RID: 13841 RVA: 0x00027E0B File Offset: 0x0002600B
	private static double smethod_9(double double_0)
	{
		return 1.0 / (1.0 - GClass1147.smethod_10(0.8, double_0 / 1000.0));
	}

	// Token: 0x02000726 RID: 1830
	[Attribute2]
	public sealed class GClass983 : IDisposable, IEnumerable, IEnumerator, IEnumerable<GClass1143>, IEnumerator<GClass1143>
	{
		// Token: 0x06003612 RID: 13842 RVA: 0x00027E3A File Offset: 0x0002603A
		[DebuggerHidden]
		public GClass983(int int_3)
		{
			this.int_0 = int_3;
			this.int_1 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06003613 RID: 13843 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void method_0()
		{
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x00027E59 File Offset: 0x00026059
		void IDisposable.Dispose()
		{
			this.method_0();
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x001695D0 File Offset: 0x001677D0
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
				this.int_2++;
			}
			else
			{
				this.int_0 = -1;
				this.int_2 = 0;
			}
			if (this.int_2 < this.gclass1143_1.int_0)
			{
				GClass1143 gclass = (GClass1143)this.gclass1143_1.method_0(this.int_2);
				if (gclass != null && this.gclass1143_1.double_1 - gclass.double_1 <= 3000.0 && gclass.double_1 >= this.gclass1143_1.double_1 - this.gclass1143_1.method_6())
				{
					this.gclass1143_0 = gclass;
					this.int_0 = 1;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x00027E61 File Offset: 0x00026061
		bool IEnumerator.MoveNext()
		{
			return this.method_1();
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x00027E69 File Offset: 0x00026069
		[DebuggerHidden]
		private GClass1143 method_2()
		{
			return this.gclass1143_0;
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06003618 RID: 13848 RVA: 0x00027E71 File Offset: 0x00026071
		GClass1143 IEnumerator<GClass1143>.Current
		{
			get
			{
				return this.method_2();
			}
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void method_3()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x00027E79 File Offset: 0x00026079
		void IEnumerator.Reset()
		{
			this.method_3();
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x00027E69 File Offset: 0x00026069
		[DebuggerHidden]
		private object method_4()
		{
			return this.gclass1143_0;
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600361C RID: 13852 RVA: 0x00027E81 File Offset: 0x00026081
		object IEnumerator.Current
		{
			get
			{
				return this.method_4();
			}
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x0016968C File Offset: 0x0016788C
		[DebuggerHidden]
		private IEnumerator<GClass1143> method_5()
		{
			GClass982.GClass983 gclass;
			if (this.int_0 == -2 && this.int_1 == Thread.CurrentThread.ManagedThreadId)
			{
				this.int_0 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass982.GClass983(0);
			}
			gclass.gclass1143_1 = this.gclass1143_2;
			return gclass;
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x00027E89 File Offset: 0x00026089
		IEnumerator<GClass1143> IEnumerable<GClass1143>.GetEnumerator()
		{
			return this.method_5();
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x00027E89 File Offset: 0x00026089
		[DebuggerHidden]
		private IEnumerator method_6()
		{
			return this.method_5();
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x00027E91 File Offset: 0x00026091
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.method_6();
		}

		// Token: 0x04002819 RID: 10265
		private int int_0;

		// Token: 0x0400281A RID: 10266
		private GClass1143 gclass1143_0;

		// Token: 0x0400281B RID: 10267
		private int int_1;

		// Token: 0x0400281C RID: 10268
		private GClass1143 gclass1143_1;

		// Token: 0x0400281D RID: 10269
		public GClass1143 gclass1143_2;

		// Token: 0x0400281E RID: 10270
		private int int_2;
	}
}
