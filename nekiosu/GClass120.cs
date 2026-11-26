using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;

// Token: 0x020001A6 RID: 422
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass120 : GClass113
{
	// Token: 0x06000DB9 RID: 3513 RVA: 0x0000F1B6 File Offset: 0x0000D3B6
	public GClass120(List<string> list_0)
	{
		this.list2 = list_0;
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x0000F1C5 File Offset: 0x0000D3C5
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass120.GClass220(-2)
		{
			_recoveredType19888684 = this,
			iEnumerable2 = ienumerable_0,
			_recoveredType12048686 = gclass166_0
		};
	}

	// Token: 0x04000694 RID: 1684
	internal List<string> list2;

	// Token: 0x020001A7 RID: 423
	[Serializable]
	public sealed class GClass219
	{
		// Token: 0x06000DBB RID: 3515 RVA: 0x0000F1E3 File Offset: 0x0000D3E3
		[GAttribute18(0)]
		internal string Method11010(string string_0)
		{
			return "'" + string_0 + "'";
		}

		// Token: 0x04000695 RID: 1685
		[GAttribute17(0)]
		public static readonly GClass120.GClass219 instance = new GClass120.GClass219();

		// Token: 0x04000696 RID: 1686
		[GAttribute17(0)]
		public static Func<string, string> func;
	}

	// Token: 0x020001A8 RID: 424
	public sealed class GClass220 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000DBE RID: 3518 RVA: 0x0000F201 File Offset: 0x0000D401
		[DebuggerHidden]
		public GClass220(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0005F600 File Offset: 0x0005D800
		[DebuggerHidden]
		private void Method11011()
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
						this.Method11013();
					}
				}
			}
			finally
			{
				this.Method11012();
			}
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0000F220 File Offset: 0x0000D420
		void IDisposable.Dispose()
		{
			this.Method11011();
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0005F65C File Offset: 0x0005D85C
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass120 recoveredType = this._recoveredType19888684;
				if (num == 0)
				{
					this.number2 = -1;
					this.iEnumerator = this.iEnumerable.GetEnumerator();
					this.number2 = -3;
					goto IL_109;
				}
				if (num != 1)
				{
					return false;
				}
				this.number2 = -4;
				IL_B3:
				GClass166 recoveredType2 = this._recoveredType12048685;
				if (recoveredType2 != null && recoveredType2.GetFlag5433_6846())
				{
					throw new GException0("Property '{0}' does not exist on JObject.".Method6825(CultureInfo.InvariantCulture, this.text));
				}
				this.text = null;
				IL_CC:
				if (!this.enumerator.MoveNext())
				{
					this.Method11013();
					this.enumerator = default(List<string>.Enumerator);
				}
				else
				{
					this.text = this.enumerator.Current;
					GClass495 gclass = this.jObject[this.text];
					if (gclass == null)
					{
						goto IL_B3;
					}
					this.jToken2 = gclass;
					this.number2 = 1;
					return true;
				}
				IL_102:
				this.jObject = null;
				IL_109:
				if (this.iEnumerator.MoveNext())
				{
					GClass495 gclass2 = this.iEnumerator.Current;
					this.jObject = (gclass2 as GClass499);
					if (this.jObject != null)
					{
						this.enumerator = recoveredType.list2.GetEnumerator();
						this.number2 = -4;
						goto IL_CC;
					}
					GClass166 recoveredType3 = this._recoveredType12048685;
					if (recoveredType3 == null || !recoveredType3.GetFlag5433_6846())
					{
						goto IL_102;
					}
					throw new GException0("Properties {0} not valid on {1}.".Method6825(CultureInfo.InvariantCulture, string.Join(", ", recoveredType.list2.Select(new Func<string, string>(GClass120.GClass219.instance.Method11010))), gclass2.GetType().Name));
				}
				else
				{
					this.Method11012();
					this.iEnumerator = null;
					result = false;
				}
			}
			catch
			{
				this.Method11011();
				throw;
			}
			return result;
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0000F228 File Offset: 0x0000D428
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0000F230 File Offset: 0x0000D430
		private void Method11012()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0000F24C File Offset: 0x0000D44C
		private void Method11013()
		{
			this.number2 = -3;
			((IDisposable)this.enumerator).Dispose();
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0000F266 File Offset: 0x0000D466
		[DebuggerHidden]
		private GClass495 GetJToken8680_11014()
		{
			return this.jToken2;
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0000F26E File Offset: 0x0000D46E
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken8680_11014();
			}
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method11015()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0000F276 File Offset: 0x0000D476
		void IEnumerator.Reset()
		{
			this.Method11015();
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0000F266 File Offset: 0x0000D466
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken8680_11016()
		{
			return this.jToken2;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0000F27E File Offset: 0x0000D47E
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken8680_11016();
			}
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0005F830 File Offset: 0x0005DA30
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method11017()
		{
			GClass120.GClass220 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass120.GClass220(0);
				gclass._recoveredType19888684 = this._recoveredType19888684;
			}
			gclass.iEnumerable = this.iEnumerable2;
			gclass._recoveredType12048685 = this._recoveredType12048686;
			return gclass;
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0000F286 File Offset: 0x0000D486
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method11017();
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0000F286 File Offset: 0x0000D486
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method11018()
		{
			return this.Method11017();
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0000F28E File Offset: 0x0000D48E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method11018();
		}

		// Token: 0x04000697 RID: 1687
		private int number2;

		// Token: 0x04000698 RID: 1688
		private GClass495 jToken2;

		// Token: 0x04000699 RID: 1689
		private int number3;

		// Token: 0x0400069A RID: 1690
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x0400069B RID: 1691
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x0400069C RID: 1692
		[GAttribute17(0)]
		public GClass120 _recoveredType19888684;

		// Token: 0x0400069D RID: 1693
		[GAttribute17(0)]
		private GClass166 _recoveredType12048685;

		// Token: 0x0400069E RID: 1694
		[GAttribute17(0)]
		public GClass166 _recoveredType12048686;

		// Token: 0x0400069F RID: 1695
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x040006A0 RID: 1696
		[GAttribute17(0)]
		private GClass499 jObject;

		// Token: 0x040006A1 RID: 1697
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private List<string>.Enumerator enumerator;

		// Token: 0x040006A2 RID: 1698
		[GAttribute17(0)]
		private string text;
	}
}
