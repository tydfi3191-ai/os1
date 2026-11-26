using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000437 RID: 1079
public sealed class GClass608 : IEnumerable, IEnumerable<GClass1611>
{
	// Token: 0x17000235 RID: 565
	internal object this[string string_0]
	{
		get
		{
			GClass1611 result = null;
			if (!this.dictionary_0.TryGetValue(string_0, out result))
			{
				return null;
			}
			return result;
		}
		set
		{
			if (!this.gclass1399_0.bool_0)
			{
				return;
			}
			GClass1611 gclass = null;
			if (!this.dictionary_0.TryGetValue(string_0, out gclass))
			{
				return;
			}
			object obj;
			if (value.GetType() != gclass.type_0)
			{
				try
				{
					obj = Convert.ChangeType(value, gclass.type_0, GClass1187.numberFormatInfo_0);
					goto IL_4D;
				}
				catch
				{
					return;
				}
			}
			obj = value;
			IL_4D:
			if (gclass.object_0 == null || !gclass.object_0.Equals(obj))
			{
				gclass.object_0 = obj;
				if (this.gclass1399_0.bool_1)
				{
					gclass.method_0();
					return;
				}
				this.method_1(true);
			}
		}
	}

	// Token: 0x0600219A RID: 8602 RVA: 0x0001AF3A File Offset: 0x0001913A
	internal GClass608(GClass1399 gclass1399_1)
	{
		this.gclass1399_0 = gclass1399_1;
	}

	// Token: 0x0600219B RID: 8603 RVA: 0x0001AF54 File Offset: 0x00019154
	internal bool method_0()
	{
		return this.bool_0;
	}

	// Token: 0x0600219C RID: 8604 RVA: 0x0001AF5C File Offset: 0x0001915C
	private void method_1(bool bool_1)
	{
		this.bool_0 = bool_1;
	}

	// Token: 0x0600219D RID: 8605 RVA: 0x000B5090 File Offset: 0x000B3290
	internal void method_2()
	{
		if (!this.method_0())
		{
			return;
		}
		foreach (KeyValuePair<string, GClass1611> keyValuePair in this.dictionary_0)
		{
			keyValuePair.Value.method_0();
		}
		this.method_1(false);
	}

	// Token: 0x0600219E RID: 8606 RVA: 0x0001AF65 File Offset: 0x00019165
	internal void method_3()
	{
		this.method_1(true);
		this.dictionary_0.Clear();
	}

	// Token: 0x0600219F RID: 8607 RVA: 0x0001AF79 File Offset: 0x00019179
	internal void method_4(GClass1611 gclass1611_0)
	{
		this.dictionary_0[gclass1611_0.string_0] = gclass1611_0;
	}

	// Token: 0x060021A0 RID: 8608 RVA: 0x0001AF8D File Offset: 0x0001918D
	internal bool Remove(string string_0)
	{
		return this.dictionary_0.Remove(string_0);
	}

	// Token: 0x060021A1 RID: 8609 RVA: 0x0001AF9B File Offset: 0x0001919B
	internal bool method_5(string string_0)
	{
		return this.dictionary_0.ContainsKey(string_0);
	}

	// Token: 0x060021A2 RID: 8610 RVA: 0x0001AFA9 File Offset: 0x000191A9
	public IEnumerator<GClass1611> GetEnumerator()
	{
		return new GClass608.GClass609(0)
		{
			gclass608_0 = this
		};
	}

	// Token: 0x060021A3 RID: 8611 RVA: 0x0001AFB8 File Offset: 0x000191B8
	private IEnumerator method_6()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060021A4 RID: 8612 RVA: 0x0001AFC0 File Offset: 0x000191C0
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.method_6();
	}

	// Token: 0x04001215 RID: 4629
	private Dictionary<string, GClass1611> dictionary_0 = new Dictionary<string, GClass1611>();

	// Token: 0x04001216 RID: 4630
	private GClass1399 gclass1399_0;

	// Token: 0x04001217 RID: 4631
	private bool bool_0;

	// Token: 0x02000438 RID: 1080
	public sealed class GClass609 : IDisposable, IEnumerator, IEnumerator<GClass1611>
	{
		// Token: 0x060021A5 RID: 8613 RVA: 0x0001AFC8 File Offset: 0x000191C8
		[DebuggerHidden]
		public GClass609(int int_1)
		{
			this.int_0 = int_1;
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x000B50FC File Offset: 0x000B32FC
		[DebuggerHidden]
		private void method_0()
		{
			int num = this.int_0;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					this.method_2();
				}
			}
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x0001AFD7 File Offset: 0x000191D7
		void IDisposable.Dispose()
		{
			this.method_0();
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x000B5134 File Offset: 0x000B3334
		private bool method_1()
		{
			bool result;
			try
			{
				int num = this.int_0;
				GClass608 gclass = this.gclass608_0;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					this.int_0 = -3;
				}
				else
				{
					this.int_0 = -1;
					this.enumerator_0 = gclass.dictionary_0.GetEnumerator();
					this.int_0 = -3;
				}
				if (this.enumerator_0.MoveNext())
				{
					KeyValuePair<string, GClass1611> keyValuePair = this.enumerator_0.Current;
					this.gclass1611_0 = keyValuePair.Value;
					this.int_0 = 1;
					result = true;
				}
				else
				{
					this.method_2();
					this.enumerator_0 = default(Dictionary<string, GClass1611>.Enumerator);
					result = false;
				}
			}
			catch
			{
				this.method_0();
				throw;
			}
			return result;
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x0001AFDF File Offset: 0x000191DF
		bool IEnumerator.MoveNext()
		{
			return this.method_1();
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x0001AFE7 File Offset: 0x000191E7
		private void method_2()
		{
			this.int_0 = -1;
			((IDisposable)this.enumerator_0).Dispose();
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x0001B000 File Offset: 0x00019200
		[DebuggerHidden]
		private GClass1611 method_3()
		{
			return this.gclass1611_0;
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x0001B008 File Offset: 0x00019208
		GClass1611 IEnumerator<GClass1611>.Current
		{
			get
			{
				return this.method_3();
			}
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void method_4()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x0001B010 File Offset: 0x00019210
		void IEnumerator.Reset()
		{
			this.method_4();
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x0001B000 File Offset: 0x00019200
		[DebuggerHidden]
		private object method_5()
		{
			return this.gclass1611_0;
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x0001B018 File Offset: 0x00019218
		object IEnumerator.Current
		{
			get
			{
				return this.method_5();
			}
		}

		// Token: 0x04001218 RID: 4632
		private int int_0;

		// Token: 0x04001219 RID: 4633
		private GClass1611 gclass1611_0;

		// Token: 0x0400121A RID: 4634
		public GClass608 gclass608_0;

		// Token: 0x0400121B RID: 4635
		private Dictionary<string, GClass1611>.Enumerator enumerator_0;
	}
}
