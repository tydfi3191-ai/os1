using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

// Token: 0x02000170 RID: 368
[GAttribute17(0)]
[GAttribute18(2)]
public sealed class GClass118 : GClass113
{
	// Token: 0x06000C45 RID: 3141 RVA: 0x0000DFB3 File Offset: 0x0000C1B3
	public GClass118(string string_0)
	{
		this.text2 = string_0;
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x0000DFC2 File Offset: 0x0000C1C2
	[GAttribute18(1)]
	public override IEnumerable<GClass495> Method12761(GClass495 gclass495_0, IEnumerable<GClass495> ienumerable_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass118.GClass177(-2)
		{
			_recoveredType14446382 = this,
			iEnumerable2 = ienumerable_0,
			_recoveredType12046384 = gclass166_0
		};
	}

	// Token: 0x04000608 RID: 1544
	internal string text2;

	// Token: 0x02000171 RID: 369
	public sealed class GClass177 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06000C47 RID: 3143 RVA: 0x0000DFE0 File Offset: 0x0000C1E0
		[DebuggerHidden]
		public GClass177(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0005DABC File Offset: 0x0005BCBC
		[DebuggerHidden]
		private void Method8163()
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
						this.Method8165();
					}
				}
			}
			finally
			{
				this.Method8164();
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0000DFFF File Offset: 0x0000C1FF
		void IDisposable.Dispose()
		{
			this.Method8163();
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0005DB1C File Offset: 0x0005BD1C
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass118 recoveredType = this._recoveredType14446382;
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
				IL_105:
				while (this.iEnumerator.MoveNext())
				{
					GClass495 gclass = this.iEnumerator.Current;
					GClass499 gclass2 = gclass as GClass499;
					if (gclass2 != null)
					{
						if (recoveredType.text2 == null)
						{
							this.iEnumerator2 = gclass2.GetEnumerator();
							this.number2 = -4;
							goto IL_61;
						}
						GClass495 gclass3 = gclass2[recoveredType.text2];
						if (gclass3 != null)
						{
							this.jToken2 = gclass3;
							this.number2 = 1;
							return true;
						}
						GClass166 recoveredType2 = this._recoveredType12046383;
						if (recoveredType2 != null && recoveredType2.GetFlag5433_6846())
						{
							throw new GException0("Property '{0}' does not exist on JObject.".Method6825(CultureInfo.InvariantCulture, recoveredType.text2));
						}
					}
					else
					{
						GClass166 recoveredType3 = this._recoveredType12046383;
						if (recoveredType3 != null && recoveredType3.GetFlag5433_6846())
						{
							throw new GException0("Property '{0}' not valid on {1}.".Method6825(CultureInfo.InvariantCulture, recoveredType.text2 ?? "*", gclass.GetType().Name));
						}
					}
				}
				this.Method8164();
				this.iEnumerator = null;
				return false;
				IL_61:
				if (!this.iEnumerator2.MoveNext())
				{
					this.Method8165();
					this.iEnumerator2 = null;
					goto IL_105;
				}
				KeyValuePair<string, GClass495> keyValuePair = this.iEnumerator2.Current;
				this.jToken2 = keyValuePair.Value;
				this.number2 = 2;
				result = true;
			}
			catch
			{
				this.Method8163();
				throw;
			}
			return result;
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0000E007 File Offset: 0x0000C207
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0000E00F File Offset: 0x0000C20F
		private void Method8164()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0000E02B File Offset: 0x0000C22B
		private void Method8165()
		{
			this.number2 = -3;
			if (this.iEnumerator2 != null)
			{
				this.iEnumerator2.Dispose();
			}
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0000E048 File Offset: 0x0000C248
		[DebuggerHidden]
		[return: GAttribute17(1)]
		private GClass495 GetJToken6378_8166()
		{
			return this.jToken2;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0000E050 File Offset: 0x0000C250
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken6378_8166();
			}
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method8167()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0000E058 File Offset: 0x0000C258
		void IEnumerator.Reset()
		{
			this.Method8167();
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0000E048 File Offset: 0x0000C248
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken6378_8168()
		{
			return this.jToken2;
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x0000E060 File Offset: 0x0000C260
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken6378_8168();
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0005DD00 File Offset: 0x0005BF00
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method8169()
		{
			GClass118.GClass177 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass118.GClass177(0);
				gclass._recoveredType14446382 = this._recoveredType14446382;
			}
			gclass.iEnumerable = this.iEnumerable2;
			gclass._recoveredType12046383 = this._recoveredType12046384;
			return gclass;
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0000E068 File Offset: 0x0000C268
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method8169();
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0000E068 File Offset: 0x0000C268
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method8170()
		{
			return this.Method8169();
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0000E070 File Offset: 0x0000C270
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method8170();
		}

		// Token: 0x04000609 RID: 1545
		private int number2;

		// Token: 0x0400060A RID: 1546
		[GAttribute17(1)]
		private GClass495 jToken2;

		// Token: 0x0400060B RID: 1547
		private int number3;

		// Token: 0x0400060C RID: 1548
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerable<GClass495> iEnumerable;

		// Token: 0x0400060D RID: 1549
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public IEnumerable<GClass495> iEnumerable2;

		// Token: 0x0400060E RID: 1550
		[GAttribute17(0)]
		public GClass118 _recoveredType14446382;

		// Token: 0x0400060F RID: 1551
		[GAttribute17(0)]
		private GClass166 _recoveredType12046383;

		// Token: 0x04000610 RID: 1552
		[GAttribute17(0)]
		public GClass166 _recoveredType12046384;

		// Token: 0x04000611 RID: 1553
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x04000612 RID: 1554
		[GAttribute17(new byte[]
		{
			0,
			0,
			1,
			2
		})]
		private IEnumerator<KeyValuePair<string, GClass495>> iEnumerator2;
	}
}
