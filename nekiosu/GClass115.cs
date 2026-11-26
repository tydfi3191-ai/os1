using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x02000132 RID: 306
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass115 : GClass113
{
	// Token: 0x06000ACB RID: 2763 RVA: 0x0000D138 File Offset: 0x0000B338
	public GClass115(GClass232 gclass232_0)
	{
		this._recoveredType23363381 = gclass232_0;
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x0000D147 File Offset: 0x0000B347
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass115.GClass136(-2)
		{
			_recoveredType07613374 = this,
			jToken3 = gclass495_0,
			iEnumerable2 = ienumerable_0,
			_recoveredType12043378 = gclass166_0
		};
	}

	// Token: 0x04000550 RID: 1360
	internal GClass232 _recoveredType23363381;

	// Token: 0x02000133 RID: 307
	public sealed class GClass136 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000ACD RID: 2765 RVA: 0x0000D16C File Offset: 0x0000B36C
		[DebuggerHidden]
		public GClass136(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0005B12C File Offset: 0x0005932C
		[DebuggerHidden]
		private void Method4350()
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
						this.Method4352();
					}
				}
			}
			finally
			{
				this.Method4351();
			}
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0000D18B File Offset: 0x0000B38B
		void IDisposable.Dispose()
		{
			this.Method4350();
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0005B188 File Offset: 0x00059388
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass115 recoveredType = this._recoveredType07613374;
				if (num == 0)
				{
					this.number2 = -1;
					this.iEnumerator = this.iEnumerable.GetEnumerator();
					this.number2 = -3;
					goto IL_AC;
				}
				if (num != 1)
				{
					return false;
				}
				this.number2 = -4;
				IL_92:
				while (this.iEnumerator2.MoveNext())
				{
					GClass495 gclass495_ = this.iEnumerator2.Current;
					if (recoveredType._recoveredType23363381.Method12763(this.jToken2, gclass495_, this._recoveredType12043377))
					{
						this.jToken = gclass495_;
						this.number2 = 1;
						return true;
					}
				}
				this.Method4352();
				this.iEnumerator2 = null;
				IL_AC:
				if (this.iEnumerator.MoveNext())
				{
					GClass495 gclass = this.iEnumerator.Current;
					this.iEnumerator2 = ((IEnumerable<GClass495>)gclass).GetEnumerator();
					this.number2 = -4;
					goto IL_92;
				}
				this.Method4351();
				this.iEnumerator = null;
				result = false;
			}
			catch
			{
				this.Method4350();
				throw;
			}
			return result;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0000D193 File Offset: 0x0000B393
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0000D19B File Offset: 0x0000B39B
		private void Method4351()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0000D1B7 File Offset: 0x0000B3B7
		private void Method4352()
		{
			this.number2 = -3;
			if (this.iEnumerator2 != null)
			{
				this.iEnumerator2.Dispose();
			}
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0000D1D4 File Offset: 0x0000B3D4
		[DebuggerHidden]
		private GClass495 GetJToken3370_4353()
		{
			return this.jToken;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken3370_4353();
			}
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method4354()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0000D1E4 File Offset: 0x0000B3E4
		void IEnumerator.Reset()
		{
			this.Method4354();
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0000D1D4 File Offset: 0x0000B3D4
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken3370_4355()
		{
			return this.jToken;
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0000D1EC File Offset: 0x0000B3EC
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken3370_4355();
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0005B290 File Offset: 0x00059490
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method4356()
		{
			GClass115.GClass136 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass115.GClass136(0);
				gclass._recoveredType07613374 = this._recoveredType07613374;
			}
			gclass.jToken2 = this.jToken3;
			gclass.iEnumerable = this.iEnumerable2;
			gclass._recoveredType12043377 = this._recoveredType12043378;
			return gclass;
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method4356();
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method4357()
		{
			return this.Method4356();
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0000D1FC File Offset: 0x0000B3FC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method4357();
		}

		// Token: 0x04000551 RID: 1361
		private int number2;

		// Token: 0x04000552 RID: 1362
		private GClass495 jToken;

		// Token: 0x04000553 RID: 1363
		private int number3;

		// Token: 0x04000554 RID: 1364
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x04000555 RID: 1365
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x04000556 RID: 1366
		[GAttribute17(0)]
		public GClass115 _recoveredType07613374;

		// Token: 0x04000557 RID: 1367
		[GAttribute17(0)]
		private GClass495 jToken2;

		// Token: 0x04000558 RID: 1368
		[GAttribute17(0)]
		public GClass495 jToken3;

		// Token: 0x04000559 RID: 1369
		[GAttribute17(0)]
		private GClass166 _recoveredType12043377;

		// Token: 0x0400055A RID: 1370
		[GAttribute17(0)]
		public GClass166 _recoveredType12043378;

		// Token: 0x0400055B RID: 1371
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x0400055C RID: 1372
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator2;
	}
}
