using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x02000144 RID: 324
[GAttribute18(2)]
[GAttribute17(0)]
public sealed class GClass116 : GClass113
{
	// Token: 0x06000B2B RID: 2859 RVA: 0x0000D522 File Offset: 0x0000B722
	public GClass116(string string_0)
	{
		this.text2 = string_0;
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x0000D531 File Offset: 0x0000B731
	[GAttribute18(1)]
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass116.GClass149(-2)
		{
			_recoveredType08063504 = this,
			iEnumerable2 = ienumerable_0
		};
	}

	// Token: 0x04000581 RID: 1409
	internal string text2;

	// Token: 0x02000145 RID: 325
	public sealed class GClass149 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000B2D RID: 2861 RVA: 0x0000D548 File Offset: 0x0000B748
		[DebuggerHidden]
		public GClass149(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0005BE38 File Offset: 0x0005A038
		[DebuggerHidden]
		private void Method4514()
		{
			int num = this.number2;
			if (num == -3 || num - 1 <= 2)
			{
				try
				{
				}
				finally
				{
					this.Method4515();
				}
			}
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0000D567 File Offset: 0x0000B767
		void IDisposable.Dispose()
		{
			this.Method4514();
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0005BE74 File Offset: 0x0005A074
		private bool MoveNext()
		{
			try
			{
				int num = this.number2;
				GClass116 recoveredType = this._recoveredType08063504;
				switch (num)
				{
				case 0:
					this.number2 = -1;
					this.iEnumerator = this.iEnumerable.GetEnumerator();
					this.number2 = -3;
					goto IL_7C;
				case 1:
					this.number2 = -3;
					goto IL_A8;
				case 2:
					this.number2 = -3;
					break;
				case 3:
					this.number2 = -3;
					break;
				default:
					return false;
				}
				GClass500 gclass;
				for (;;)
				{
					IL_E5:
					GClass496 gclass495_ = this.jToken3 as GClass496;
					this.jToken3 = GClass113.Method1842(this.jToken2, gclass495_, this.jToken3);
					if (this.jToken3 == null)
					{
						break;
					}
					gclass = (this.jToken3 as GClass500);
					if (gclass != null)
					{
						if (gclass.Name == recoveredType.text2)
						{
							goto Block_5;
						}
					}
					else if (recoveredType.text2 == null)
					{
						goto IL_12E;
					}
				}
				this.jToken3 = null;
				this.jToken2 = null;
				goto IL_7C;
				Block_5:
				this.jToken = gclass.Value;
				this.number2 = 2;
				return true;
				IL_12E:
				this.jToken = this.jToken3;
				this.number2 = 3;
				return true;
				IL_7C:
				if (!this.iEnumerator.MoveNext())
				{
					this.Method4515();
					this.iEnumerator = null;
					return false;
				}
				this.jToken2 = this.iEnumerator.Current;
				if (recoveredType.text2 == null)
				{
					this.jToken = this.jToken2;
					this.number2 = 1;
					return true;
				}
				IL_A8:
				this.jToken3 = this.jToken2;
				goto IL_E5;
			}
			catch
			{
				this.Method4514();
				throw;
			}
			bool result;
			return result;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0000D56F File Offset: 0x0000B76F
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0000D577 File Offset: 0x0000B777
		private void Method4515()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0000D593 File Offset: 0x0000B793
		[DebuggerHidden]
		[return: GAttribute17(1)]
		private GClass495 GetJToken3500_4516()
		{
			return this.jToken;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0000D59B File Offset: 0x0000B79B
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken3500_4516();
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method4517()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0000D5A3 File Offset: 0x0000B7A3
		void IEnumerator.Reset()
		{
			this.Method4517();
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0000D593 File Offset: 0x0000B793
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken3500_4518()
		{
			return this.jToken;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x0000D5AB File Offset: 0x0000B7AB
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken3500_4518();
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0005C014 File Offset: 0x0005A214
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method4519()
		{
			GClass116.GClass149 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass116.GClass149(0);
				gclass._recoveredType08063504 = this._recoveredType08063504;
			}
			gclass.iEnumerable = this.iEnumerable2;
			return gclass;
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0000D5B3 File Offset: 0x0000B7B3
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method4519();
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0000D5B3 File Offset: 0x0000B7B3
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method4520()
		{
			return this.Method4519();
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0000D5BB File Offset: 0x0000B7BB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method4520();
		}

		// Token: 0x04000582 RID: 1410
		private int number2;

		// Token: 0x04000583 RID: 1411
		[GAttribute17(1)]
		private GClass495 jToken;

		// Token: 0x04000584 RID: 1412
		private int number3;

		// Token: 0x04000585 RID: 1413
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x04000586 RID: 1414
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x04000587 RID: 1415
		[GAttribute17(0)]
		public GClass116 _recoveredType08063504;

		// Token: 0x04000588 RID: 1416
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x04000589 RID: 1417
		[GAttribute17(0)]
		private GClass495 jToken2;

		// Token: 0x0400058A RID: 1418
		[GAttribute17(0)]
		private GClass495 jToken3;
	}
}
