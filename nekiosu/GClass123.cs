using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

// Token: 0x020001C1 RID: 449
public sealed class GClass123 : GClass113
{
	// Token: 0x06000E56 RID: 3670 RVA: 0x0000F7AA File Offset: 0x0000D9AA
	public int? GetNullable9986_12755()
	{
		return this.nullable2;
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x0000F7B2 File Offset: 0x0000D9B2
	public void SetNullable9986_12756(int? nullable_0)
	{
		this.nullable2 = nullable_0;
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x0000F7BB File Offset: 0x0000D9BB
	public int? GetNullable9987_12757()
	{
		return this.nullable3;
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x0000F7C3 File Offset: 0x0000D9C3
	public void SetNullable9987_12758(int? nullable_0)
	{
		this.nullable3 = nullable_0;
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x0000F7CC File Offset: 0x0000D9CC
	public int? GetNullable9988_12759()
	{
		return this.nullable4;
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x0000F7D4 File Offset: 0x0000D9D4
	public void SetNullable9988_12760(int? nullable_0)
	{
		this.nullable4 = nullable_0;
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x0000F7DD File Offset: 0x0000D9DD
	[GAttribute18(1)]
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass123.GClass231(-2)
		{
			_recoveredType23349975 = this,
			iEnumerable2 = ienumerable_0,
			_recoveredType12049979 = gclass166_0
		};
	}

	// Token: 0x06000E5D RID: 3677 RVA: 0x0000F7FB File Offset: 0x0000D9FB
	private bool Method12762(int int_0, int int_1, bool bool_0)
	{
		if (bool_0)
		{
			return int_0 < int_1;
		}
		return int_0 > int_1;
	}

	// Token: 0x04000703 RID: 1795
	private int? nullable2;

	// Token: 0x04000704 RID: 1796
	private int? nullable3;

	// Token: 0x04000705 RID: 1797
	private int? nullable4;

	// Token: 0x020001C2 RID: 450
	public sealed class GClass231 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000E5F RID: 3679 RVA: 0x0000F809 File Offset: 0x0000DA09
		[DebuggerHidden]
		public GClass231(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00060438 File Offset: 0x0005E638
		[DebuggerHidden]
		private void Method12748()
		{
			int num = this.number2;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					this.Method12749();
				}
			}
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0000F828 File Offset: 0x0000DA28
		void IDisposable.Dispose()
		{
			this.Method12748();
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00060470 File Offset: 0x0005E670
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass123 recoveredType = this._recoveredType23349975;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					this.number2 = -3;
					this.number6 += this.number4;
				}
				else
				{
					this.number2 = -1;
					int? num2 = recoveredType.GetNullable9988_12759();
					if (num2.GetValueOrDefault() == 0 & num2 != null)
					{
						throw new GException0("Step cannot be zero.");
					}
					this.iEnumerator = this.iEnumerable.GetEnumerator();
					this.number2 = -3;
					goto IL_285;
				}
				IL_233:
				if (recoveredType.Method12762(this.number6, this.number5, this.flag))
				{
					this.jToken = this.jArray[this.number6];
					this.number2 = 1;
					return true;
				}
				IL_27E:
				this.jArray = null;
				IL_285:
				if (this.iEnumerator.MoveNext())
				{
					GClass495 gclass = this.iEnumerator.Current;
					this.jArray = (gclass as GClass497);
					if (this.jArray != null)
					{
						this.number4 = recoveredType.GetNullable9988_12759().GetValueOrDefault(1);
						int num3 = recoveredType.GetNullable9986_12755() ?? ((this.number4 <= 0) ? (this.jArray.Count - 1) : 0);
						this.number5 = (recoveredType.GetNullable9987_12757() ?? ((this.number4 > 0) ? this.jArray.Count : -1));
						int? num2 = recoveredType.GetNullable9986_12755();
						if (num2.GetValueOrDefault() < 0 & num2 != null)
						{
							num3 = this.jArray.Count + num3;
						}
						num2 = recoveredType.GetNullable9987_12757();
						if (num2.GetValueOrDefault() < 0 & num2 != null)
						{
							this.number5 = this.jArray.Count + this.number5;
						}
						num3 = Math.Max(num3, (this.number4 <= 0) ? int.MinValue : 0);
						num3 = Math.Min(num3, (this.number4 > 0) ? this.jArray.Count : (this.jArray.Count - 1));
						this.number5 = Math.Max(this.number5, -1);
						this.number5 = Math.Min(this.number5, this.jArray.Count);
						this.flag = (this.number4 > 0);
						if (recoveredType.Method12762(num3, this.number5, this.flag))
						{
							this.number6 = num3;
							goto IL_233;
						}
						GClass166 recoveredType2 = this._recoveredType12049978;
						if (recoveredType2 != null && recoveredType2.GetFlag5433_6846())
						{
							throw new GException0("Array slice of {0} to {1} returned no results.".Method6825(CultureInfo.InvariantCulture, (recoveredType.GetNullable9986_12755() != null) ? recoveredType.GetNullable9986_12755().GetValueOrDefault().ToString(CultureInfo.InvariantCulture) : "*", (recoveredType.GetNullable9987_12757() != null) ? recoveredType.GetNullable9987_12757().GetValueOrDefault().ToString(CultureInfo.InvariantCulture) : "*"));
						}
						goto IL_27E;
					}
					else
					{
						GClass166 recoveredType3 = this._recoveredType12049978;
						if (recoveredType3 == null || !recoveredType3.GetFlag5433_6846())
						{
							goto IL_27E;
						}
						throw new GException0("Array slice is not valid on {0}.".Method6825(CultureInfo.InvariantCulture, gclass.GetType().Name));
					}
				}
				else
				{
					this.Method12749();
					this.iEnumerator = null;
					result = false;
				}
			}
			catch
			{
				this.Method12748();
				throw;
			}
			return result;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0000F830 File Offset: 0x0000DA30
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0000F838 File Offset: 0x0000DA38
		private void Method12749()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0000F854 File Offset: 0x0000DA54
		[DebuggerHidden]
		[return: GAttribute17(1)]
		private GClass495 GetJToken9973_12750()
		{
			return this.jToken;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x0000F85C File Offset: 0x0000DA5C
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken9973_12750();
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method12751()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0000F864 File Offset: 0x0000DA64
		void IEnumerator.Reset()
		{
			this.Method12751();
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0000F854 File Offset: 0x0000DA54
		[DebuggerHidden]
		private object GetJToken9973_12752()
		{
			return this.jToken;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x0000F86C File Offset: 0x0000DA6C
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken9973_12752();
			}
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00060810 File Offset: 0x0005EA10
		[DebuggerHidden]
		private IEnumerator<GClass495> Method12753()
		{
			GClass123.GClass231 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass123.GClass231(0);
				gclass._recoveredType23349975 = this._recoveredType23349975;
			}
			gclass.iEnumerable = this.iEnumerable2;
			gclass._recoveredType12049978 = this._recoveredType12049979;
			return gclass;
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0000F874 File Offset: 0x0000DA74
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method12753();
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0000F874 File Offset: 0x0000DA74
		[DebuggerHidden]
		private IEnumerator Method12754()
		{
			return this.Method12753();
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x0000F87C File Offset: 0x0000DA7C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method12754();
		}

		// Token: 0x04000706 RID: 1798
		private int number2;

		// Token: 0x04000707 RID: 1799
		[GAttribute17(1)]
		private GClass495 jToken;

		// Token: 0x04000708 RID: 1800
		private int number3;

		// Token: 0x04000709 RID: 1801
		public GClass123 _recoveredType23349975;

		// Token: 0x0400070A RID: 1802
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x0400070B RID: 1803
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x0400070C RID: 1804
		private GClass166 _recoveredType12049978;

		// Token: 0x0400070D RID: 1805
		public GClass166 _recoveredType12049979;

		// Token: 0x0400070E RID: 1806
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x0400070F RID: 1807
		private GClass497 jArray;

		// Token: 0x04000710 RID: 1808
		private int number4;

		// Token: 0x04000711 RID: 1809
		private int number5;

		// Token: 0x04000712 RID: 1810
		private bool flag;

		// Token: 0x04000713 RID: 1811
		private int number6;
	}
}
