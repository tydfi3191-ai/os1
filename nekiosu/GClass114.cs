using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x0200012D RID: 301
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass114 : GClass113
{
	// Token: 0x06000AA5 RID: 2725 RVA: 0x0000CFA3 File Offset: 0x0000B1A3
	public GClass114(GClass232 gclass232_0)
	{
		this._recoveredType23363071 = gclass232_0;
	}

	// Token: 0x06000AA6 RID: 2726 RVA: 0x0000CFB2 File Offset: 0x0000B1B2
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass114.GClass135(-2)
		{
			_recoveredType06923064 = this,
			jToken3 = gclass495_0,
			iEnumerable2 = ienumerable_0,
			_recoveredType12043068 = gclass166_0
		};
	}

	// Token: 0x04000540 RID: 1344
	internal GClass232 _recoveredType23363071;

	// Token: 0x0200012E RID: 302
	public sealed class GClass135 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000AA7 RID: 2727 RVA: 0x0000CFD7 File Offset: 0x0000B1D7
		[DebuggerHidden]
		public GClass135(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0005AE10 File Offset: 0x00059010
		[DebuggerHidden]
		private void Method3935()
		{
			int num = this.number2;
			if (num - -4 > 1 && num - 1 > 1)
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
						this.Method3937();
					}
				}
			}
			finally
			{
				this.Method3936();
			}
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0000CFF6 File Offset: 0x0000B1F6
		void IDisposable.Dispose()
		{
			this.Method3935();
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0005AE70 File Offset: 0x00059070
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass114 recoveredType = this._recoveredType06923064;
				switch (num)
				{
				case 0:
					this.number2 = -1;
					this.iEnumerator = this.iEnumerable.GetEnumerator();
					this.number2 = -3;
					goto IL_F8;
				case 1:
					this.number2 = -4;
					break;
				case 2:
					this.number2 = -3;
					goto IL_F8;
				default:
					return false;
				}
				IL_DE:
				while (this.iEnumerator2.MoveNext())
				{
					GClass495 gclass495_ = this.iEnumerator2.Current;
					if (recoveredType._recoveredType23363071.Method12763(this.jToken2, gclass495_, this._recoveredType12043067))
					{
						this.jToken = gclass495_;
						this.number2 = 1;
						return true;
					}
				}
				this.Method3937();
				this.iEnumerator2 = null;
				IL_F8:
				while (this.iEnumerator.MoveNext())
				{
					GClass495 gclass = this.iEnumerator.Current;
					GClass496 gclass2 = gclass as GClass496;
					if (gclass2 != null)
					{
						this.iEnumerator2 = gclass2.Method7240().GetEnumerator();
						this.number2 = -4;
						goto IL_DE;
					}
					if (recoveredType._recoveredType23363071.Method12763(this.jToken2, gclass, this._recoveredType12043067))
					{
						this.jToken = gclass;
						this.number2 = 2;
						return true;
					}
				}
				this.Method3936();
				this.iEnumerator = null;
				result = false;
			}
			catch
			{
				this.Method3935();
				throw;
			}
			return result;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0000CFFE File Offset: 0x0000B1FE
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0000D006 File Offset: 0x0000B206
		private void Method3936()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0000D022 File Offset: 0x0000B222
		private void Method3937()
		{
			this.number2 = -3;
			if (this.iEnumerator2 != null)
			{
				this.iEnumerator2.Dispose();
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0000D03F File Offset: 0x0000B23F
		[DebuggerHidden]
		private GClass495 GetJToken3060_3938()
		{
			return this.jToken;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x0000D047 File Offset: 0x0000B247
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken3060_3938();
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method3939()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0000D04F File Offset: 0x0000B24F
		void IEnumerator.Reset()
		{
			this.Method3939();
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0000D03F File Offset: 0x0000B23F
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken3060_3940()
		{
			return this.jToken;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0000D057 File Offset: 0x0000B257
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken3060_3940();
			}
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0005AFE4 File Offset: 0x000591E4
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method3941()
		{
			GClass114.GClass135 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass114.GClass135(0);
				gclass._recoveredType06923064 = this._recoveredType06923064;
			}
			gclass.jToken2 = this.jToken3;
			gclass.iEnumerable = this.iEnumerable2;
			gclass._recoveredType12043067 = this._recoveredType12043068;
			return gclass;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0000D05F File Offset: 0x0000B25F
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method3941();
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0000D05F File Offset: 0x0000B25F
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method3942()
		{
			return this.Method3941();
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0000D067 File Offset: 0x0000B267
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method3942();
		}

		// Token: 0x04000541 RID: 1345
		private int number2;

		// Token: 0x04000542 RID: 1346
		private GClass495 jToken;

		// Token: 0x04000543 RID: 1347
		private int number3;

		// Token: 0x04000544 RID: 1348
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x04000545 RID: 1349
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x04000546 RID: 1350
		[GAttribute17(0)]
		public GClass114 _recoveredType06923064;

		// Token: 0x04000547 RID: 1351
		[GAttribute17(0)]
		private GClass495 jToken2;

		// Token: 0x04000548 RID: 1352
		[GAttribute17(0)]
		public GClass495 jToken3;

		// Token: 0x04000549 RID: 1353
		[GAttribute17(0)]
		private GClass166 _recoveredType12043067;

		// Token: 0x0400054A RID: 1354
		[GAttribute17(0)]
		public GClass166 _recoveredType12043068;

		// Token: 0x0400054B RID: 1355
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x0400054C RID: 1356
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator2;
	}
}
