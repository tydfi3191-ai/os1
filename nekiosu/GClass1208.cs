using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x020008B6 RID: 2230
public class GClass1208 : IDisposable, IComparable<GClass1208>
{
	// Token: 0x06003FCB RID: 16331 RVA: 0x0019C334 File Offset: 0x0019A534
	public GClass1208()
	{
		this.gclass1360_0 = new GClass1360(GClass1208.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(-5f, -5f))
		{
			float_2 = 1.6f,
			gstruct84_2 = new GStruct84(2f, 0f),
			bool_0 = true,
			bool_7 = true,
			float_3 = 0f,
			gstruct88_0 = GStruct88.White
		};
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.bool_2 = true;
		this.gclass1360_0.method_2(new EventHandler(this.method_15));
		this.gclass1405_0.method_11(this.gclass1360_0);
		this.method_0();
	}

	// Token: 0x06003FCC RID: 16332 RVA: 0x00009E06 File Offset: 0x00008006
	internal virtual bool IsDefaultValue()
	{
		return true;
	}

	// Token: 0x06003FCD RID: 16333 RVA: 0x0002D9FA File Offset: 0x0002BBFA
	protected void method_0()
	{
		if (this.IsDefaultValue())
		{
			this.gclass1360_0.method_15(100, (GEnum264)0, 0);
			return;
		}
		this.gclass1360_0.FadeIn(100, (GEnum264)0, 0);
	}

	// Token: 0x06003FCE RID: 16334 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void ResetToDefault()
	{
	}

	// Token: 0x06003FCF RID: 16335 RVA: 0x0002DA23 File Offset: 0x0002BC23
	internal GStruct84 method_1()
	{
		return this.gstruct84_0;
	}

	// Token: 0x06003FD0 RID: 16336 RVA: 0x0002DA2B File Offset: 0x0002BC2B
	internal void method_2(GStruct84 gstruct84_1)
	{
		if (!(gstruct84_1 == this.gstruct84_0))
		{
			float y = this.gstruct84_0.Y;
			this.gstruct84_0 = gstruct84_1;
			if (y != this.gstruct84_0.Y)
			{
				this.method_6();
			}
		}
	}

	// Token: 0x06003FD1 RID: 16337 RVA: 0x0002DA60 File Offset: 0x0002BC60
	internal float method_3()
	{
		return this.float_1;
	}

	// Token: 0x06003FD2 RID: 16338 RVA: 0x0002DA68 File Offset: 0x0002BC68
	internal void method_4(float float_2)
	{
		if (float_2 != this.float_1)
		{
			this.float_1 = float_2;
			this.method_6();
		}
	}

	// Token: 0x06003FD3 RID: 16339 RVA: 0x0019C428 File Offset: 0x0019A628
	internal void method_5(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003FD4 RID: 16340 RVA: 0x0019C460 File Offset: 0x0019A660
	protected void method_6()
	{
		this.gclass1360_0.gstruct84_2.Y = this.method_1().Y + 10f;
		this.gclass1360_0.gstruct84_1.Y = -5f;
		if (this.eventHandler_0 != null)
		{
			this.eventHandler_0(this, null);
		}
	}

	// Token: 0x06003FD5 RID: 16341 RVA: 0x0002DA80 File Offset: 0x0002BC80
	internal bool method_7()
	{
		return this.bool_0;
	}

	// Token: 0x06003FD6 RID: 16342 RVA: 0x0019C4B8 File Offset: 0x0019A6B8
	internal void method_8(bool bool_2)
	{
		this.bool_0 = bool_2;
		if (this.ienumerable_0 == null)
		{
			return;
		}
		foreach (GClass1208 gclass in this.ienumerable_0)
		{
			gclass.method_8(this.bool_0);
		}
	}

	// Token: 0x06003FD7 RID: 16343 RVA: 0x0002DA88 File Offset: 0x0002BC88
	internal virtual IEnumerable<GClass1208> GetChildren()
	{
		return this.ienumerable_0;
	}

	// Token: 0x06003FD8 RID: 16344 RVA: 0x0019C51C File Offset: 0x0019A71C
	internal virtual void SetChildren(IEnumerable<GClass1208> ienumerable_1)
	{
		this.ienumerable_0 = ienumerable_1;
		if (this.ienumerable_0 == null)
		{
			return;
		}
		foreach (GClass1208 gclass in this.ienumerable_0)
		{
			gclass.gclass1208_0 = this;
			if (this.method_7())
			{
				gclass.method_8(true);
			}
		}
	}

	// Token: 0x06003FD9 RID: 16345 RVA: 0x0002DA90 File Offset: 0x0002BC90
	protected void method_9(string string_0)
	{
		this.list_0.Add(string_0.ToLower());
	}

	// Token: 0x06003FDA RID: 16346 RVA: 0x0019C58C File Offset: 0x0019A78C
	public bool method_10(string string_0)
	{
		if (string_0.Length == 0)
		{
			return true;
		}
		string_0 = string_0.ToLower();
		using (List<string>.Enumerator enumerator = this.list_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Contains(string_0))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003FDB RID: 16347 RVA: 0x000090C4 File Offset: 0x000072C4
	private int method_11(GClass1208 gclass1208_1)
	{
		return 0;
	}

	// Token: 0x06003FDC RID: 16348 RVA: 0x0002DAA3 File Offset: 0x0002BCA3
	int IComparable<GClass1208>.CompareTo(GClass1208 other)
	{
		return this.method_11(other);
	}

	// Token: 0x06003FDD RID: 16349 RVA: 0x0019C5FC File Offset: 0x0019A7FC
	internal void Show(bool bool_2)
	{
		if (bool_2 && this.GetChildren() != null)
		{
			foreach (GClass1208 gclass in this.GetChildren())
			{
				gclass.Show(false);
			}
		}
		this.gclass1405_0.bool_0 = false;
		this.method_0();
	}

	// Token: 0x06003FDE RID: 16350 RVA: 0x0002DAAC File Offset: 0x0002BCAC
	internal void Hide()
	{
		this.gclass1405_0.bool_0 = true;
	}

	// Token: 0x06003FDF RID: 16351 RVA: 0x0002DABA File Offset: 0x0002BCBA
	internal GClass1357 method_12()
	{
		return this.gclass1405_0.list_2.Find(new Predicate<GClass1357>(this.method_16));
	}

	// Token: 0x06003FE0 RID: 16352 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnLayoutUpdated()
	{
	}

	// Token: 0x06003FE1 RID: 16353 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual bool IsHeader()
	{
		return false;
	}

	// Token: 0x06003FE2 RID: 16354 RVA: 0x0019C668 File Offset: 0x0019A868
	public IEnumerable<GClass1208> method_13()
	{
		List<GClass1208> list = new List<GClass1208>();
		if (this.GetChildren() != null)
		{
			foreach (GClass1208 gclass in this.GetChildren())
			{
				list.Add(gclass);
				list.AddRange(gclass.method_13());
			}
		}
		return list;
	}

	// Token: 0x06003FE3 RID: 16355 RVA: 0x0019C6D4 File Offset: 0x0019A8D4
	public virtual void Dispose()
	{
		this.gclass1405_0.Dispose();
		foreach (GClass1208 gclass in this.method_13())
		{
			gclass.Dispose();
		}
	}

	// Token: 0x06003FE4 RID: 16356 RVA: 0x000090C4 File Offset: 0x000072C4
	internal virtual int GetSpacingBefore()
	{
		return 0;
	}

	// Token: 0x06003FE5 RID: 16357 RVA: 0x0019C72C File Offset: 0x0019A92C
	public string method_14()
	{
		GClass1360 gclass = this.gclass1405_0.list_2.FindLast(new Predicate<GClass1357>(GClass1208.GClass1220.optionItemCallbacks.method_0)) as GClass1360;
		if (gclass != null)
		{
			return gclass.string_0;
		}
		return null;
	}

	// Token: 0x06003FE6 RID: 16358 RVA: 0x0002DAD8 File Offset: 0x0002BCD8
	private void method_15(object sender, EventArgs e)
	{
		this.ResetToDefault();
	}

	// Token: 0x06003FE7 RID: 16359 RVA: 0x0002DAE0 File Offset: 0x0002BCE0
	private bool method_16(GClass1357 gclass1357_0)
	{
		return gclass1357_0 != this.gclass1360_0 && gclass1357_0.bool_1;
	}

	// Token: 0x04002EA7 RID: 11943
	internal GClass1405 gclass1405_0 = new GClass1405(true)
	{
		bool_7 = true
	};

	// Token: 0x04002EA8 RID: 11944
	internal float float_0;

	// Token: 0x04002EA9 RID: 11945
	private GClass1360 gclass1360_0;

	// Token: 0x04002EAA RID: 11946
	private static GClass1380 gclass1380_0 = GClass1380.smethod_7(new byte[]
	{
		byte.MaxValue,
		186,
		0,
		byte.MaxValue,
		byte.MaxValue,
		186,
		0,
		160,
		byte.MaxValue,
		186,
		0,
		120,
		byte.MaxValue,
		186,
		0,
		80,
		byte.MaxValue,
		186,
		0,
		40,
		byte.MaxValue,
		186,
		0,
		5
	}, 6, 1);

	// Token: 0x04002EAB RID: 11947
	private GStruct84 gstruct84_0 = new GStruct84(244f, 13.125f);

	// Token: 0x04002EAC RID: 11948
	private float float_1;

	// Token: 0x04002EAD RID: 11949
	internal List<string> list_0 = new List<string>();

	// Token: 0x04002EAE RID: 11950
	private EventHandler eventHandler_0;

	// Token: 0x04002EAF RID: 11951
	private bool bool_0;

	// Token: 0x04002EB0 RID: 11952
	public GClass1208 gclass1208_0;

	// Token: 0x04002EB1 RID: 11953
	private IEnumerable<GClass1208> ienumerable_0;

	// Token: 0x04002EB2 RID: 11954
	internal bool bool_1;

	// Token: 0x020008B7 RID: 2231
	[Serializable]
	public sealed class GClass1220
	{
		// Token: 0x06003FE9 RID: 16361 RVA: 0x0019C76C File Offset: 0x0019A96C
		internal bool method_0(GClass1357 gclass1357_0)
		{
			GClass1360 gclass = gclass1357_0 as GClass1360;
			return gclass != null && !string.IsNullOrEmpty(gclass.string_0);
		}

		// Token: 0x04002EB3 RID: 11955
		public static readonly GClass1208.GClass1220 optionItemCallbacks = new GClass1208.GClass1220();

		// Token: 0x04002EB4 RID: 11956
		public static Predicate<GClass1357> predicate;
	}
}
