using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

// Token: 0x0200014B RID: 331
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass117 : GClass113
{
	// Token: 0x06000B4A RID: 2890 RVA: 0x0000D649 File Offset: 0x0000B849
	public GClass117(List<string> list_0)
	{
		this.list2 = list_0;
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x0000D658 File Offset: 0x0000B858
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass117.GClass153(-2)
		{
			_recoveredType09684270 = this,
			iEnumerable2 = ienumerable_0
		};
	}

	// Token: 0x04000593 RID: 1427
	private List<string> list2;

	// Token: 0x0200014C RID: 332
	public sealed class GClass153 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000B4C RID: 2892 RVA: 0x0000D66F File Offset: 0x0000B86F
		[DebuggerHidden]
		public GClass153(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0005C150 File Offset: 0x0005A350
		[DebuggerHidden]
		private void Method5441()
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
						this.Method5443();
					}
				}
			}
			finally
			{
				this.Method5442();
			}
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0000D68E File Offset: 0x0000B88E
		void IDisposable.Dispose()
		{
			this.Method5441();
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0005C1AC File Offset: 0x0005A3AC
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass117 recoveredType = this._recoveredType09684270;
				if (num == 0)
				{
					this.number2 = -1;
					this.iEnumerator = this.iEnumerable.GetEnumerator();
					this.number2 = -3;
					goto IL_125;
				}
				if (num != 1)
				{
					return false;
				}
				this.number2 = -4;
				IL_C2:
				while (this.enumerator.MoveNext())
				{
					string b = this.enumerator.Current;
					if (this.jProperty.Name == b)
					{
						this.jToken = this.jProperty.Value;
						this.number2 = 1;
						return true;
					}
				}
				this.Method5443();
				this.enumerator = default(List<string>.Enumerator);
				IL_E1:
				this.jProperty = null;
				IL_E8:
				GClass496 gclass495_ = this.jToken3 as GClass496;
				this.jToken3 = GClass113.Method1842(this.jToken2, gclass495_, this.jToken3);
				if (this.jToken3 == null)
				{
					this.jToken3 = null;
					this.jToken2 = null;
				}
				else
				{
					this.jProperty = (this.jToken3 as GClass500);
					if (this.jProperty != null)
					{
						this.enumerator = recoveredType.list2.GetEnumerator();
						this.number2 = -4;
						goto IL_C2;
					}
					goto IL_E1;
				}
				IL_125:
				if (this.iEnumerator.MoveNext())
				{
					this.jToken2 = this.iEnumerator.Current;
					this.jToken3 = this.jToken2;
					goto IL_E8;
				}
				this.Method5442();
				this.iEnumerator = null;
				result = false;
			}
			catch
			{
				this.Method5441();
				throw;
			}
			return result;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0000D696 File Offset: 0x0000B896
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0000D69E File Offset: 0x0000B89E
		private void Method5442()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0000D6BA File Offset: 0x0000B8BA
		private void Method5443()
		{
			this.number2 = -3;
			((IDisposable)this.enumerator).Dispose();
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0000D6D4 File Offset: 0x0000B8D4
		[DebuggerHidden]
		private GClass495 GetJToken4266_5444()
		{
			return this.jToken;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x0000D6DC File Offset: 0x0000B8DC
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken4266_5444();
			}
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method5445()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		void IEnumerator.Reset()
		{
			this.Method5445();
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0000D6D4 File Offset: 0x0000B8D4
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken4266_5446()
		{
			return this.jToken;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0000D6EC File Offset: 0x0000B8EC
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken4266_5446();
			}
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0005C344 File Offset: 0x0005A544
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method5447()
		{
			GClass117.GClass153 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass117.GClass153(0);
				gclass._recoveredType09684270 = this._recoveredType09684270;
			}
			gclass.iEnumerable = this.iEnumerable2;
			return gclass;
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0000D6F4 File Offset: 0x0000B8F4
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method5447();
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0000D6F4 File Offset: 0x0000B8F4
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method5448()
		{
			return this.Method5447();
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0000D6FC File Offset: 0x0000B8FC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method5448();
		}

		// Token: 0x04000594 RID: 1428
		private int number2;

		// Token: 0x04000595 RID: 1429
		private GClass495 jToken;

		// Token: 0x04000596 RID: 1430
		private int number3;

		// Token: 0x04000597 RID: 1431
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x04000598 RID: 1432
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x04000599 RID: 1433
		[GAttribute17(0)]
		public GClass117 _recoveredType09684270;

		// Token: 0x0400059A RID: 1434
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x0400059B RID: 1435
		[GAttribute17(0)]
		private GClass495 jToken2;

		// Token: 0x0400059C RID: 1436
		[GAttribute17(0)]
		private GClass495 jToken3;

		// Token: 0x0400059D RID: 1437
		[GAttribute17(0)]
		private GClass500 jProperty;

		// Token: 0x0400059E RID: 1438
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private List<string>.Enumerator enumerator;
	}
}
