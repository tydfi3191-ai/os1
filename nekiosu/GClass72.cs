using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x020000B1 RID: 177
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public static class GClass72
{
	// Token: 0x06000473 RID: 1139 RVA: 0x0000861E File Offset: 0x0000681E
	public static GInterface6<GClass495> Ancestors<[GAttribute17(0)] T>(this IEnumerable<T> ienumerable_0) where T : GClass495
	{
		GClass228.Method12216(ienumerable_0, "source");
		return ienumerable_0.SelectMany(new Func<T, IEnumerable<GClass495>>(GClass72.GClass76<T>._recoveredType10234577.Method5737)).Method5764();
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x00008646 File Offset: 0x00006846
	public static GInterface6<GClass495> AncestorsAndSelf<[GAttribute17(0)] T>(this IEnumerable<T> ienumerable_0) where T : GClass495
	{
		GClass228.Method12216(ienumerable_0, "source");
		return ienumerable_0.SelectMany((T gparam_0) => gparam_0.AncestorsAndSelf()).Method5764();
	}

	// Token: 0x06000475 RID: 1141 RVA: 0x0000867D File Offset: 0x0000687D
	public static GInterface6<GClass495> Method5750<[GAttribute17(0)] T>(this IEnumerable<T> ienumerable_0) where T : GClass496
	{
		GClass228.Method12216(ienumerable_0, "source");
		return ienumerable_0.SelectMany(new Func<T, IEnumerable<GClass495>>(GClass72.GClass80<T>._recoveredType10274589.Method5747)).Method5764();
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x000086A5 File Offset: 0x000068A5
	public static GInterface6<GClass495> Method5751<[GAttribute17(0)] T>(this IEnumerable<T> ienumerable_0) where T : GClass496
	{
		GClass228.Method12216(ienumerable_0, "source");
		return ienumerable_0.SelectMany(new Func<T, IEnumerable<GClass495>>(GClass72.GClass78<T>._recoveredType10254585.Method5745)).Method5764();
	}

	// Token: 0x06000477 RID: 1143 RVA: 0x000086CD File Offset: 0x000068CD
	public static GInterface6<GClass500> Properties(this IEnumerable<GClass499> ienumerable_0)
	{
		GClass228.Method12216(ienumerable_0, "source");
		return ienumerable_0.SelectMany((GClass499 gclass499_0) => gclass499_0.Properties()).Method5764<GClass500>();
	}

	// Token: 0x06000478 RID: 1144 RVA: 0x00008704 File Offset: 0x00006904
	public static GInterface6<GClass495> Method5753(this IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] object object_0)
	{
		return ienumerable_0.Method5753(object_0).Method5764();
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x00008712 File Offset: 0x00006912
	public static GInterface6<GClass495> Method5753(this IEnumerable<GClass495> ienumerable_0)
	{
		return ienumerable_0.Method5753(null);
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x0000871B File Offset: 0x0000691B
	[return: GAttribute17(new byte[]
	{
		1,
		2
	})]
	public static IEnumerable<U> Method5753<[GAttribute17(2)] U>(this IEnumerable<GClass495> ienumerable_0, object object_0)
	{
		return ienumerable_0.Method5753(object_0);
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x00008724 File Offset: 0x00006924
	[return: GAttribute17(new byte[]
	{
		1,
		2
	})]
	public static IEnumerable<U> Method5753<[GAttribute17(2)] U>(this IEnumerable<GClass495> ienumerable_0)
	{
		return ienumerable_0.Method5753(null);
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x0000872D File Offset: 0x0000692D
	[GAttribute18(2)]
	public static U Method5757<U>([GAttribute17(1)] this IEnumerable<GClass495> ienumerable_0)
	{
		return ienumerable_0.Method5757<GClass495, U>();
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x00008735 File Offset: 0x00006935
	[return: GAttribute17(2)]
	public static U Method5757<[GAttribute17(0)] T, [GAttribute17(2)] U>(this IEnumerable<T> ienumerable_0) where T : GClass495
	{
		GClass228.Method12216(ienumerable_0, "value");
		GClass495 gclass = ienumerable_0 as GClass495;
		if (gclass == null)
		{
			throw new ArgumentException("Source value must be a JToken.");
		}
		return gclass.Method5762<GClass495, U>();
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x0000875C File Offset: 0x0000695C
	[return: GAttribute17(new byte[]
	{
		1,
		2
	})]
	internal static IEnumerable<U> Method5753<[GAttribute17(0)] T, [GAttribute17(2)] U>(this IEnumerable<T> ienumerable_0, [GAttribute17(2)] object object_0) where T : GClass495
	{
		return new GClass72.GClass75<T, U>(-2)
		{
			_iEnumerable4572 = ienumerable_0,
			_value4574 = object_0
		};
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x00008773 File Offset: 0x00006973
	public static GInterface6<GClass495> Method5760<[GAttribute17(0)] T>(this IEnumerable<T> ienumerable_0) where T : GClass495
	{
		return ienumerable_0.Method5760<T, GClass495>().Method5764();
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x00008780 File Offset: 0x00006980
	[return: GAttribute17(new byte[]
	{
		1,
		2
	})]
	public static IEnumerable<U> Method5760<[GAttribute17(0)] T, [GAttribute17(2)] U>(this IEnumerable<T> ienumerable_0) where T : GClass495
	{
		GClass228.Method12216(ienumerable_0, "source");
		return ienumerable_0.SelectMany((T gparam_0) => gparam_0.Children()).Method5762<GClass495, U>();
	}

	// Token: 0x06000481 RID: 1153 RVA: 0x000087B7 File Offset: 0x000069B7
	[return: GAttribute17(new byte[]
	{
		1,
		2
	})]
	internal static IEnumerable<U> Method5762<[GAttribute17(0)] T, [GAttribute17(2)] U>(this IEnumerable<T> ienumerable_0) where T : GClass495
	{
		return new GClass72.GClass77<T, U>(-2)
		{
			_iEnumerable4583 = ienumerable_0
		};
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x000445B4 File Offset: 0x000427B4
	[GAttribute18(2)]
	internal static U Method5762<[GAttribute17(0)] T, U>([GAttribute17(1)] this T gparam_0) where T : GClass495
	{
		if (gparam_0 == null)
		{
			return default(U);
		}
		if (gparam_0 is U)
		{
			U result = gparam_0 as U;
			if (typeof(U) != typeof(IComparable) && typeof(U) != typeof(IFormattable))
			{
				return result;
			}
		}
		GClass501 gclass = gparam_0 as GClass501;
		if (gclass == null)
		{
			throw new InvalidCastException("Cannot cast {0} to {1}.".Method6825(CultureInfo.InvariantCulture, gparam_0.GetType(), typeof(T)));
		}
		object value = gclass.Value;
		if (value is U)
		{
			return (U)((object)value);
		}
		Type type = typeof(U);
		if (GClass279.IsNullableType(type))
		{
			if (gclass.Value == null)
			{
				return default(U);
			}
			type = Nullable.GetUnderlyingType(type);
		}
		return (U)((object)Convert.ChangeType(gclass.Value, type, CultureInfo.InvariantCulture));
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x000087C7 File Offset: 0x000069C7
	public static GInterface6<GClass495> Method5764(this IEnumerable<GClass495> ienumerable_0)
	{
		return ienumerable_0.Method5764<GClass495>();
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x000446C0 File Offset: 0x000428C0
	public static GInterface6<T> Method5764<[GAttribute17(0)] T>(this IEnumerable<T> ienumerable_0) where T : GClass495
	{
		if (ienumerable_0 == null)
		{
			return null;
		}
		GInterface6<T> ginterface = ienumerable_0 as GInterface6<T>;
		if (ginterface != null)
		{
			return ginterface;
		}
		return new GStruct34<T>(ienumerable_0);
	}

	// Token: 0x020000B2 RID: 178
	[Serializable]
	public sealed class GClass73
	{
		// Token: 0x06000485 RID: 1157 RVA: 0x000087CF File Offset: 0x000069CF
		[GAttribute18(0)]
		internal IEnumerable<GClass500> Method5726(GClass499 gclass499_0)
		{
			return gclass499_0.Properties();
		}

		// Token: 0x040003C2 RID: 962
		[GAttribute17(0)]
		public static readonly GClass72.GClass73 instance = new GClass72.GClass73();

		// Token: 0x040003C3 RID: 963
		[GAttribute17(0)]
		public static Func<GClass499, IEnumerable<GClass500>> func;
	}

	// Token: 0x020000B3 RID: 179
	[Serializable]
	public sealed class GClass74<TItem> where TItem : GClass495
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x000087E3 File Offset: 0x000069E3
		[GAttribute18(0)]
		internal IEnumerable<GClass495> Method5727(TItem gparam_0)
		{
			return gparam_0.AncestorsAndSelf();
		}

		// Token: 0x040003C4 RID: 964
		[GAttribute17(0)]
		public static readonly GClass72.GClass74<TItem> _recoveredType10214566 = new GClass72.GClass74<TItem>();

		// Token: 0x040003C5 RID: 965
		[GAttribute17(0)]
		public static Func<TItem, IEnumerable<GClass495>> _func4567;
	}

	// Token: 0x020000B4 RID: 180
	public sealed class GClass75<TItem, TItem2> : IDisposable, IEnumerable, IEnumerator, IEnumerable<TItem2>, IEnumerator<TItem2> where TItem : GClass495
	{
		// Token: 0x0600048B RID: 1163 RVA: 0x000087FC File Offset: 0x000069FC
		[DebuggerHidden]
		public GClass75(int int_0)
		{
			this._number4568 = int_0;
			this._number4570 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000446EC File Offset: 0x000428EC
		[DebuggerHidden]
		private void Method5728()
		{
			int number = this._number4568;
			switch (number)
			{
			case -5:
			case 3:
				break;
			case -4:
			case -3:
			case 1:
			case 2:
				try
				{
					if (number == -4 || number == 2)
					{
						try
						{
						}
						finally
						{
							this.Method5730();
						}
					}
					return;
				}
				finally
				{
					this.Method5729();
				}
				break;
			case -2:
			case -1:
			case 0:
				return;
			default:
				return;
			}
			try
			{
			}
			finally
			{
				this.Method5731();
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000881B File Offset: 0x00006A1B
		void IDisposable.Dispose()
		{
			this.Method5728();
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00044780 File Offset: 0x00042980
		private bool MoveNext()
		{
			bool result;
			try
			{
				switch (this._number4568)
				{
				case 0:
					this._number4568 = -1;
					GClass228.Method12216(this._iEnumerable4571, "source");
					if (this._value4573 == null)
					{
						this._iEnumerator4575 = this._iEnumerable4571.GetEnumerator();
						this._number4568 = -3;
						goto IL_EC;
					}
					this._iEnumerator4575 = this._iEnumerable4571.GetEnumerator();
					this._number4568 = -5;
					break;
				case 1:
					this._number4568 = -3;
					goto IL_EC;
				case 2:
					this._number4568 = -4;
					goto IL_91;
				case 3:
					this._number4568 = -5;
					break;
				default:
					return false;
				}
				while (this._iEnumerator4575.MoveNext())
				{
					GClass495 gclass = this._iEnumerator4575.Current[this._value4573];
					if (gclass != null)
					{
						this._item4569 = gclass.Method5762<GClass495, TItem2>();
						this._number4568 = 3;
						return true;
					}
				}
				this.Method5731();
				this._iEnumerator4575 = null;
				goto IL_18E;
				IL_91:
				if (this._iEnumerator4576.MoveNext())
				{
					GClass495 gparam_ = this._iEnumerator4576.Current;
					this._item4569 = gparam_.Method5762<GClass495, TItem2>();
					this._number4568 = 2;
					return true;
				}
				this.Method5730();
				this._iEnumerator4576 = null;
				IL_EC:
				if (this._iEnumerator4575.MoveNext())
				{
					TItem titem = this._iEnumerator4575.Current;
					GClass501 gclass2 = titem as GClass501;
					if (gclass2 == null)
					{
						this._iEnumerator4576 = titem.Children().GetEnumerator();
						this._number4568 = -4;
						goto IL_91;
					}
					this._item4569 = gclass2.Method5762<GClass501, TItem2>();
					this._number4568 = 1;
					return true;
				}
				else
				{
					this.Method5729();
					this._iEnumerator4575 = null;
				}
				IL_18E:
				result = false;
			}
			catch
			{
				this.Method5728();
				throw;
			}
			return result;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00008823 File Offset: 0x00006A23
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000882B File Offset: 0x00006A2B
		private void Method5729()
		{
			this._number4568 = -1;
			if (this._iEnumerator4575 != null)
			{
				this._iEnumerator4575.Dispose();
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00008847 File Offset: 0x00006A47
		private void Method5730()
		{
			this._number4568 = -3;
			if (this._iEnumerator4576 != null)
			{
				this._iEnumerator4576.Dispose();
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000882B File Offset: 0x00006A2B
		private void Method5731()
		{
			this._number4568 = -1;
			if (this._iEnumerator4575 != null)
			{
				this._iEnumerator4575.Dispose();
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00008864 File Offset: 0x00006A64
		[DebuggerHidden]
		[return: GAttribute17(2)]
		private TItem2 GetItem4569_5732()
		{
			return this._item4569;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0000886C File Offset: 0x00006A6C
		TItem2 IEnumerator<!1>.Current
		{
			get
			{
				return this.GetItem4569_5732();
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method5733()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00008874 File Offset: 0x00006A74
		void IEnumerator.Reset()
		{
			this.Method5733();
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0000887C File Offset: 0x00006A7C
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetItem4569_5734()
		{
			return this._item4569;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00008889 File Offset: 0x00006A89
		object IEnumerator.Current
		{
			get
			{
				return this.GetItem4569_5734();
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00044960 File Offset: 0x00042B60
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<TItem2> Method5735()
		{
			GClass72.GClass75<TItem, TItem2> gclass;
			if (this._number4568 == -2 && this._number4570 == Thread.CurrentThread.ManagedThreadId)
			{
				this._number4568 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass72.GClass75<TItem, TItem2>(0);
			}
			gclass._iEnumerable4571 = this._iEnumerable4572;
			gclass._value4573 = this._value4574;
			return gclass;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00008891 File Offset: 0x00006A91
		IEnumerator<TItem2> IEnumerable<!1>.GetEnumerator()
		{
			return this.Method5735();
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00008891 File Offset: 0x00006A91
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method5736()
		{
			return this.Method5735();
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00008899 File Offset: 0x00006A99
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method5736();
		}

		// Token: 0x040003C6 RID: 966
		private int _number4568;

		// Token: 0x040003C7 RID: 967
		[GAttribute17(2)]
		private TItem2 _item4569;

		// Token: 0x040003C8 RID: 968
		private int _number4570;

		// Token: 0x040003C9 RID: 969
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<TItem> _iEnumerable4571;

		// Token: 0x040003CA RID: 970
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<TItem> _iEnumerable4572;

		// Token: 0x040003CB RID: 971
		[GAttribute17(0)]
		private object _value4573;

		// Token: 0x040003CC RID: 972
		[GAttribute17(0)]
		public object _value4574;

		// Token: 0x040003CD RID: 973
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<TItem> _iEnumerator4575;

		// Token: 0x040003CE RID: 974
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> _iEnumerator4576;
	}

	// Token: 0x020000B5 RID: 181
	[Serializable]
	public sealed class GClass76<TItem> where TItem : GClass495
	{
		// Token: 0x0600049D RID: 1181 RVA: 0x000088A1 File Offset: 0x00006AA1
		[GAttribute18(0)]
		internal IEnumerable<GClass495> Method5737(TItem gparam_0)
		{
			return gparam_0.Ancestors();
		}

		// Token: 0x040003CF RID: 975
		[GAttribute17(0)]
		public static readonly GClass72.GClass76<TItem> _recoveredType10234577 = new GClass72.GClass76<TItem>();

		// Token: 0x040003D0 RID: 976
		[GAttribute17(0)]
		public static Func<TItem, IEnumerable<GClass495>> _func4578;
	}

	// Token: 0x020000B6 RID: 182
	public sealed class GClass77<TItem, TItem2> : IDisposable, IEnumerable, IEnumerator, IEnumerable<!1>, IEnumerator<!1> where TItem : GClass495
	{
		// Token: 0x060004A0 RID: 1184 RVA: 0x000088BA File Offset: 0x00006ABA
		[DebuggerHidden]
		public GClass77(int int_0)
		{
			this._number4579 = int_0;
			this._number4581 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000449B4 File Offset: 0x00042BB4
		[DebuggerHidden]
		private void Method5738()
		{
			int number = this._number4579;
			if (number == -3 || number == 1)
			{
				try
				{
				}
				finally
				{
					this.Method5739();
				}
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000088D9 File Offset: 0x00006AD9
		void IDisposable.Dispose()
		{
			this.Method5738();
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000449EC File Offset: 0x00042BEC
		private bool MoveNext()
		{
			bool result;
			try
			{
				int number = this._number4579;
				if (number != 0)
				{
					if (number != 1)
					{
						return false;
					}
					this._number4579 = -3;
				}
				else
				{
					this._number4579 = -1;
					GClass228.Method12216(this._iEnumerable4582, "source");
					this._iEnumerator4584 = this._iEnumerable4582.GetEnumerator();
					this._number4579 = -3;
				}
				if (this._iEnumerator4584.MoveNext())
				{
					TItem titem = this._iEnumerator4584.Current;
					this._item4580 = titem.Method5762<GClass495, TItem2>();
					this._number4579 = 1;
					result = true;
				}
				else
				{
					this.Method5739();
					this._iEnumerator4584 = null;
					result = false;
				}
			}
			catch
			{
				this.Method5738();
				throw;
			}
			return result;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000088E1 File Offset: 0x00006AE1
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000088E9 File Offset: 0x00006AE9
		private void Method5739()
		{
			this._number4579 = -1;
			if (this._iEnumerator4584 != null)
			{
				this._iEnumerator4584.Dispose();
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00008905 File Offset: 0x00006B05
		[DebuggerHidden]
		[return: GAttribute17(2)]
		private TItem2 GetItem4580_5740()
		{
			return this._item4580;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0000890D File Offset: 0x00006B0D
		TItem2 IEnumerator<!1>.Current
		{
			get
			{
				return this.GetItem4580_5740();
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method5741()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00008915 File Offset: 0x00006B15
		void IEnumerator.Reset()
		{
			this.Method5741();
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0000891D File Offset: 0x00006B1D
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetItem4580_5742()
		{
			return this._item4580;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0000892A File Offset: 0x00006B2A
		object IEnumerator.Current
		{
			get
			{
				return this.GetItem4580_5742();
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00044AA8 File Offset: 0x00042CA8
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<TItem2> Method5743()
		{
			GClass72.GClass77<TItem, TItem2> gclass;
			if (this._number4579 == -2 && this._number4581 == Thread.CurrentThread.ManagedThreadId)
			{
				this._number4579 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass72.GClass77<TItem, TItem2>(0);
			}
			gclass._iEnumerable4582 = this._iEnumerable4583;
			return gclass;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00008932 File Offset: 0x00006B32
		IEnumerator<TItem2> IEnumerable<!1>.GetEnumerator()
		{
			return this.Method5743();
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00008932 File Offset: 0x00006B32
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method5744()
		{
			return this.Method5743();
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0000893A File Offset: 0x00006B3A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method5744();
		}

		// Token: 0x040003D1 RID: 977
		private int _number4579;

		// Token: 0x040003D2 RID: 978
		[GAttribute17(2)]
		private TItem2 _item4580;

		// Token: 0x040003D3 RID: 979
		private int _number4581;

		// Token: 0x040003D4 RID: 980
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<TItem> _iEnumerable4582;

		// Token: 0x040003D5 RID: 981
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<TItem> _iEnumerable4583;

		// Token: 0x040003D6 RID: 982
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<TItem> _iEnumerator4584;
	}

	// Token: 0x020000B7 RID: 183
	[Serializable]
	public sealed class GClass78<TItem> where TItem : GClass496
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x00008942 File Offset: 0x00006B42
		[GAttribute18(0)]
		internal IEnumerable<GClass495> Method5745(TItem gparam_0)
		{
			return gparam_0.Method7240();
		}

		// Token: 0x040003D7 RID: 983
		[GAttribute17(0)]
		public static readonly GClass72.GClass78<TItem> _recoveredType10254585 = new GClass72.GClass78<TItem>();

		// Token: 0x040003D8 RID: 984
		[GAttribute17(0)]
		public static Func<TItem, IEnumerable<GClass495>> _func4586;
	}

	// Token: 0x020000B8 RID: 184
	[Serializable]
	public sealed class GClass79<TItem, TItem2> where TItem : GClass495
	{
		// Token: 0x060004B3 RID: 1203 RVA: 0x0000895B File Offset: 0x00006B5B
		[GAttribute18(0)]
		internal IEnumerable<GClass495> Method5746(TItem gparam_0)
		{
			return gparam_0.Children();
		}

		// Token: 0x040003D9 RID: 985
		[GAttribute17(0)]
		public static readonly GClass72.GClass79<TItem, TItem2> _recoveredType10264587 = new GClass72.GClass79<TItem, TItem2>();

		// Token: 0x040003DA RID: 986
		[GAttribute17(0)]
		public static Func<TItem, IEnumerable<GClass495>> _func4588;
	}

	// Token: 0x020000B9 RID: 185
	[Serializable]
	public sealed class GClass80<TItem> where TItem : GClass496
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x00008979 File Offset: 0x00006B79
		[GAttribute18(0)]
		internal IEnumerable<GClass495> Method5747(TItem gparam_0)
		{
			return gparam_0.Method7239();
		}

		// Token: 0x040003DB RID: 987
		[GAttribute17(0)]
		public static readonly GClass72.GClass80<TItem> _recoveredType10274589 = new GClass72.GClass80<TItem>();

		// Token: 0x040003DC RID: 988
		[GAttribute17(0)]
		public static Func<TItem, IEnumerable<GClass495>> _func4590;
	}
}
