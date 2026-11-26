using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

// Token: 0x020001BB RID: 443
public sealed class GClass122 : GClass113
{
	// Token: 0x06000E2B RID: 3627 RVA: 0x0000F634 File Offset: 0x0000D834
	public int? GetNullable9513_12176()
	{
		return this.nullable2;
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x0000F63C File Offset: 0x0000D83C
	public void SetNullable9513_12177(int? nullable_0)
	{
		this.nullable2 = nullable_0;
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x0000F645 File Offset: 0x0000D845
	[GAttribute18(1)]
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass122.GClass227(-2)
		{
			_recoveredType21959508 = this,
			iEnumerable2 = ienumerable_0,
			_recoveredType12049510 = gclass166_0
		};
	}

	// Token: 0x040006EE RID: 1774
	private int? nullable2;

	// Token: 0x020001BC RID: 444
	public sealed class GClass227 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000E2F RID: 3631 RVA: 0x0000F663 File Offset: 0x0000D863
		[DebuggerHidden]
		public GClass227(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000600DC File Offset: 0x0005E2DC
		[DebuggerHidden]
		private void Method12168()
		{
			int num = this.number2;
			if (num - -4 > 1 && num - 1 > 1)
			{
				return;
			}
			try
			{
				if (num == -4 || num == 2)
				{
					try
					{
					}
					finally
					{
						this.Method12170();
					}
				}
			}
			finally
			{
				this.Method12169();
			}
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0000F682 File Offset: 0x0000D882
		void IDisposable.Dispose()
		{
			this.Method12168();
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0006013C File Offset: 0x0005E33C
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass122 recoveredType = this._recoveredType21959508;
				switch (num)
				{
				case 0:
					this.number2 = -1;
					this.iEnumerator = this.iEnumerable.GetEnumerator();
					this.number2 = -3;
					break;
				case 1:
					this.number2 = -3;
					break;
				case 2:
					this.number2 = -4;
					goto IL_61;
				default:
					return false;
				}
				IL_103:
				while (this.iEnumerator.MoveNext())
				{
					GClass495 gclass = this.iEnumerator.Current;
					if (recoveredType.GetNullable9513_12176() != null)
					{
						GClass495 gclass2 = GClass113.Method1841(gclass, this._recoveredType12049509, recoveredType.GetNullable9513_12176().GetValueOrDefault());
						if (gclass2 != null)
						{
							this.jToken2 = gclass2;
							this.number2 = 1;
							return true;
						}
					}
					else
					{
						if (gclass is GClass497 || gclass is GClass498)
						{
							this.iEnumerator2 = ((IEnumerable<GClass495>)gclass).GetEnumerator();
							this.number2 = -4;
							goto IL_61;
						}
						GClass166 recoveredType2 = this._recoveredType12049509;
						if (recoveredType2 != null && recoveredType2.GetFlag5433_6846())
						{
							throw new GException0("Index * not valid on {0}.".Method6825(CultureInfo.InvariantCulture, gclass.GetType().Name));
						}
					}
				}
				this.Method12169();
				this.iEnumerator = null;
				return false;
				IL_61:
				if (!this.iEnumerator2.MoveNext())
				{
					this.Method12170();
					this.iEnumerator2 = null;
					goto IL_103;
				}
				GClass495 gclass3 = this.iEnumerator2.Current;
				this.jToken2 = gclass3;
				this.number2 = 2;
				result = true;
			}
			catch
			{
				this.Method12168();
				throw;
			}
			return result;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0000F68A File Offset: 0x0000D88A
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0000F692 File Offset: 0x0000D892
		private void Method12169()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0000F6AE File Offset: 0x0000D8AE
		private void Method12170()
		{
			this.number2 = -3;
			if (this.iEnumerator2 != null)
			{
				this.iEnumerator2.Dispose();
			}
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0000F6CB File Offset: 0x0000D8CB
		[DebuggerHidden]
		[return: GAttribute17(1)]
		private GClass495 GetJToken9504_12171()
		{
			return this.jToken2;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x0000F6D3 File Offset: 0x0000D8D3
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken9504_12171();
			}
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method12172()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0000F6DB File Offset: 0x0000D8DB
		void IEnumerator.Reset()
		{
			this.Method12172();
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0000F6CB File Offset: 0x0000D8CB
		[DebuggerHidden]
		private object GetJToken9504_12173()
		{
			return this.jToken2;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0000F6E3 File Offset: 0x0000D8E3
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken9504_12173();
			}
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x000602E8 File Offset: 0x0005E4E8
		[DebuggerHidden]
		private IEnumerator<GClass495> Method12174()
		{
			GClass122.GClass227 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass122.GClass227(0);
				gclass._recoveredType21959508 = this._recoveredType21959508;
			}
			gclass.iEnumerable = this.iEnumerable2;
			gclass._recoveredType12049509 = this._recoveredType12049510;
			return gclass;
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0000F6EB File Offset: 0x0000D8EB
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method12174();
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0000F6EB File Offset: 0x0000D8EB
		[DebuggerHidden]
		private IEnumerator Method12175()
		{
			return this.Method12174();
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x0000F6F3 File Offset: 0x0000D8F3
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method12175();
		}

		// Token: 0x040006EF RID: 1775
		private int number2;

		// Token: 0x040006F0 RID: 1776
		[GAttribute17(1)]
		private GClass495 jToken2;

		// Token: 0x040006F1 RID: 1777
		private int number3;

		// Token: 0x040006F2 RID: 1778
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x040006F3 RID: 1779
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x040006F4 RID: 1780
		public GClass122 _recoveredType21959508;

		// Token: 0x040006F5 RID: 1781
		private GClass166 _recoveredType12049509;

		// Token: 0x040006F6 RID: 1782
		public GClass166 _recoveredType12049510;

		// Token: 0x040006F7 RID: 1783
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x040006F8 RID: 1784
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator2;
	}
}
