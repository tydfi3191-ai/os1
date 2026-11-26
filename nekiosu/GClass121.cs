using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x020001B9 RID: 441
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass121 : GClass113
{
	// Token: 0x06000E18 RID: 3608 RVA: 0x0000F572 File Offset: 0x0000D772
	public GClass121(List<int> list_0)
	{
		this.list2 = list_0;
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x0000F581 File Offset: 0x0000D781
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass121.GClass226(-2)
		{
			_recoveredType21939496 = this,
			iEnumerable2 = ienumerable_0,
			_recoveredType12049498 = gclass166_0
		};
	}

	// Token: 0x040006E2 RID: 1762
	internal List<int> list2;

	// Token: 0x020001BA RID: 442
	public sealed class GClass226 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000E1A RID: 3610 RVA: 0x0000F59F File Offset: 0x0000D79F
		[DebuggerHidden]
		public GClass226(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0005FF04 File Offset: 0x0005E104
		[DebuggerHidden]
		private void Method12159()
		{
			int num = this.number2;
			if (num - -4 > 1 && num != 1)
			{
				return;
			}
			try
			{
				if (num == -4 || num == 1)
				{
					try
					{
					}
					finally
					{
						this.Method12161();
					}
				}
			}
			finally
			{
				this.Method12160();
			}
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0000F5BE File Offset: 0x0000D7BE
		void IDisposable.Dispose()
		{
			this.Method12159();
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0005FF60 File Offset: 0x0005E160
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass121 recoveredType = this._recoveredType21939496;
				if (num == 0)
				{
					this.number2 = -1;
					this.iEnumerator = this.iEnumerable.GetEnumerator();
					this.number2 = -3;
					goto IL_BE;
				}
				if (num != 1)
				{
					return false;
				}
				this.number2 = -4;
				IL_98:
				while (this.enumerator.MoveNext())
				{
					int int_ = this.enumerator.Current;
					GClass495 gclass = GClass113.Method1841(this.jToken3, this._recoveredType12049497, int_);
					if (gclass != null)
					{
						this.jToken2 = gclass;
						this.number2 = 1;
						return true;
					}
				}
				this.Method12161();
				this.enumerator = default(List<int>.Enumerator);
				this.jToken3 = null;
				IL_BE:
				if (this.iEnumerator.MoveNext())
				{
					this.jToken3 = this.iEnumerator.Current;
					this.enumerator = recoveredType.list2.GetEnumerator();
					this.number2 = -4;
					goto IL_98;
				}
				this.Method12160();
				this.iEnumerator = null;
				result = false;
			}
			catch
			{
				this.Method12159();
				throw;
			}
			return result;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0000F5C6 File Offset: 0x0000D7C6
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0000F5CE File Offset: 0x0000D7CE
		private void Method12160()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0000F5EA File Offset: 0x0000D7EA
		private void Method12161()
		{
			this.number2 = -3;
			((IDisposable)this.enumerator).Dispose();
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0000F604 File Offset: 0x0000D804
		[DebuggerHidden]
		private GClass495 GetJToken9492_12162()
		{
			return this.jToken2;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x0000F60C File Offset: 0x0000D80C
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken9492_12162();
			}
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method12163()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0000F614 File Offset: 0x0000D814
		void IEnumerator.Reset()
		{
			this.Method12163();
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0000F604 File Offset: 0x0000D804
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken9492_12164()
		{
			return this.jToken2;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0000F61C File Offset: 0x0000D81C
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken9492_12164();
			}
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0006007C File Offset: 0x0005E27C
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method12165()
		{
			GClass121.GClass226 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass121.GClass226(0);
				gclass._recoveredType21939496 = this._recoveredType21939496;
			}
			gclass.iEnumerable = this.iEnumerable2;
			gclass._recoveredType12049497 = this._recoveredType12049498;
			return gclass;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0000F624 File Offset: 0x0000D824
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method12165();
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0000F624 File Offset: 0x0000D824
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method12166()
		{
			return this.Method12165();
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0000F62C File Offset: 0x0000D82C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method12166();
		}

		// Token: 0x040006E3 RID: 1763
		private int number2;

		// Token: 0x040006E4 RID: 1764
		private GClass495 jToken2;

		// Token: 0x040006E5 RID: 1765
		private int number3;

		// Token: 0x040006E6 RID: 1766
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x040006E7 RID: 1767
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x040006E8 RID: 1768
		[GAttribute17(0)]
		public GClass121 _recoveredType21939496;

		// Token: 0x040006E9 RID: 1769
		[GAttribute17(0)]
		private GClass166 _recoveredType12049497;

		// Token: 0x040006EA RID: 1770
		[GAttribute17(0)]
		public GClass166 _recoveredType12049498;

		// Token: 0x040006EB RID: 1771
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x040006EC RID: 1772
		[GAttribute17(0)]
		private GClass495 jToken3;

		// Token: 0x040006ED RID: 1773
		[GAttribute17(0)]
		private List<int>.Enumerator enumerator;
	}
}
