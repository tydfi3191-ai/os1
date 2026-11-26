using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000022 RID: 34
public sealed class GClass18<TItem> : IEnumerable<TItem>, IEnumerable
{
	// Token: 0x1700000B RID: 11
	public TItem this[int int_0]
	{
		get
		{
			if (int_0 >= 0 && int_0 <= this.GetNumber4528_5711() - 1)
			{
				int_0 += this._number4531;
				if (int_0 > this._number4530 - 1)
				{
					int_0 -= this._number4530;
				}
				return this._itemArray4529[int_0];
			}
			throw new ArgumentOutOfRangeException("#=zQ759Q9c=");
		}
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00006DE4 File Offset: 0x00004FE4
	public GClass18(int int_0)
	{
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zcawKLn0=");
		}
		this._number4530 = int_0;
		this._itemArray4529 = new TItem[int_0];
		this._number4531 = int_0;
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00006E15 File Offset: 0x00005015
	public int GetNumber4528_5711()
	{
		return this._number4528;
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00006E1D File Offset: 0x0000501D
	private void SetNumber4528_5712(int int_0)
	{
		this._number4528 = int_0;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x0003DE58 File Offset: 0x0003C058
	public void Method5713(TItem gparam_0)
	{
		if (this._number4531 == 0)
		{
			this._number4531 = this._number4530 - 1;
		}
		else
		{
			this._number4531--;
		}
		this._itemArray4529[this._number4531] = gparam_0;
		if (this.GetNumber4528_5711() < this._number4530)
		{
			int number4528_ = this.GetNumber4528_5711() + 1;
			this.SetNumber4528_5712(number4528_);
		}
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00006E26 File Offset: 0x00005026
	public IEnumerator<TItem> GetEnumerator()
	{
		return new GClass18<TItem>.GClass19(0)
		{
			_recoveredType10144526 = this
		};
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00006E35 File Offset: 0x00005035
	private IEnumerator Method5714()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00006E3D File Offset: 0x0000503D
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.Method5714();
	}

	// Token: 0x04000057 RID: 87
	private int _number4528;

	// Token: 0x04000058 RID: 88
	private readonly TItem[] _itemArray4529;

	// Token: 0x04000059 RID: 89
	private readonly int _number4530;

	// Token: 0x0400005A RID: 90
	private int _number4531;

	// Token: 0x02000023 RID: 35
	public sealed class GClass19 : IDisposable, IEnumerator<TItem>, IEnumerator
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00006E45 File Offset: 0x00005045
		[DebuggerHidden]
		public GClass19(int int_0)
		{
			this._number4524 = int_0;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void Method5707()
		{
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006E56 File Offset: 0x00005056
		void IDisposable.Dispose()
		{
			this.Method5707();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0003DEBC File Offset: 0x0003C0BC
		private bool MoveNext()
		{
			int number = this._number4524;
			GClass18<TItem> recoveredType = this._recoveredType10144526;
			switch (number)
			{
			case 0:
				this._number4524 = -1;
				this._number4527 = recoveredType._number4531;
				break;
			case 1:
			{
				this._number4524 = -1;
				int number2 = this._number4527 + 1;
				this._number4527 = number2;
				break;
			}
			case 2:
			{
				this._number4524 = -1;
				int number3 = this._number4527 + 1;
				this._number4527 = number3;
				goto IL_AA;
			}
			default:
				return false;
			}
			if (this._number4527 < recoveredType._number4530)
			{
				this._item4525 = recoveredType._itemArray4529[this._number4527];
				this._number4524 = 1;
				return true;
			}
			if (recoveredType.GetNumber4528_5711() != recoveredType._number4530)
			{
				return false;
			}
			this._number4527 = 0;
			IL_AA:
			if (this._number4527 < recoveredType._number4531)
			{
				this._item4525 = recoveredType._itemArray4529[this._number4527];
				this._number4524 = 2;
				return true;
			}
			return false;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00006E5E File Offset: 0x0000505E
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006E66 File Offset: 0x00005066
		[DebuggerHidden]
		private TItem GetItem4525_5708()
		{
			return this._item4525;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00006E6E File Offset: 0x0000506E
		TItem IEnumerator<!0>.Current
		{
			get
			{
				return this.GetItem4525_5708();
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method5709()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006E7D File Offset: 0x0000507D
		void IEnumerator.Reset()
		{
			this.Method5709();
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006E85 File Offset: 0x00005085
		[DebuggerHidden]
		private object GetItem4525_5710()
		{
			return this._item4525;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006E92 File Offset: 0x00005092
		object IEnumerator.Current
		{
			get
			{
				return this.GetItem4525_5710();
			}
		}

		// Token: 0x0400005B RID: 91
		private int _number4524;

		// Token: 0x0400005C RID: 92
		private TItem _item4525;

		// Token: 0x0400005D RID: 93
		public GClass18<TItem> _recoveredType10144526;

		// Token: 0x0400005E RID: 94
		private int _number4527;
	}
}
