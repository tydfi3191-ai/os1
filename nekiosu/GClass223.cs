using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

// Token: 0x020001B2 RID: 434
[GAttribute18(1)]
[GAttribute17(new byte[]
{
	0,
	1
})]
public sealed class GClass223 : Collection<GClass495>
{
	// Token: 0x170000C3 RID: 195
	public GClass495 this[string string_0]
	{
		get
		{
			if (string_0 == null)
			{
				throw new ArgumentNullException("#=zGDlk81Y=");
			}
			if (this.dictionary3 == null)
			{
				throw new KeyNotFoundException();
			}
			return this.dictionary3[string_0];
		}
	}

	// Token: 0x06000DEC RID: 3564 RVA: 0x0000F342 File Offset: 0x0000D542
	public GClass223() : base(new List<GClass495>())
	{
	}

	// Token: 0x06000DED RID: 3565 RVA: 0x0000F34F File Offset: 0x0000D54F
	private void Method11913(string string_0, GClass495 gclass495_0)
	{
		this.Method11917();
		this.dictionary3[string_0] = gclass495_0;
	}

	// Token: 0x06000DEE RID: 3566 RVA: 0x0005FB8C File Offset: 0x0005DD8C
	protected void Method11914(GClass495 gclass495_0, string string_0)
	{
		if (!this.Method11916(gclass495_0))
		{
			throw new ArgumentException("The specified item does not exist in this KeyedCollection.");
		}
		string text = this.Method11918(gclass495_0);
		if (!GClass223.iEqualityComparer.Equals(text, string_0))
		{
			if (string_0 != null)
			{
				this.Method11913(string_0, gclass495_0);
			}
			if (text != null)
			{
				this.Method11920(text);
			}
		}
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0000F364 File Offset: 0x0000D564
	protected override void ClearItems()
	{
		base.ClearItems();
		Dictionary<string, GClass495> dictionary = this.dictionary3;
		if (dictionary == null)
		{
			return;
		}
		dictionary.Clear();
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x0000F37C File Offset: 0x0000D57C
	public bool Method11915(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zGDlk81Y=");
		}
		return this.dictionary3 != null && this.dictionary3.ContainsKey(string_0);
	}

	// Token: 0x06000DF1 RID: 3569 RVA: 0x0005FBD8 File Offset: 0x0005DDD8
	private bool Method11916(GClass495 gclass495_0)
	{
		if (this.dictionary3 == null)
		{
			return false;
		}
		string key = this.Method11918(gclass495_0);
		GClass495 gclass;
		return this.dictionary3.TryGetValue(key, out gclass);
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x0000F3A2 File Offset: 0x0000D5A2
	private void Method11917()
	{
		if (this.dictionary3 == null)
		{
			this.dictionary3 = new Dictionary<string, GClass495>(GClass223.iEqualityComparer);
		}
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x0000F3BC File Offset: 0x0000D5BC
	private string Method11918(GClass495 gclass495_0)
	{
		return ((GClass500)gclass495_0).Name;
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x0000F3C9 File Offset: 0x0000D5C9
	protected override void InsertItem(int index, GClass495 item)
	{
		this.Method11913(this.Method11918(item), item);
		base.InsertItem(index, item);
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x0005FC08 File Offset: 0x0005DE08
	public bool Method11919(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zGDlk81Y=");
		}
		GClass495 item;
		return this.dictionary3 != null && this.dictionary3.TryGetValue(string_0, out item) && base.Remove(item);
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x0005FC48 File Offset: 0x0005DE48
	protected override void RemoveItem(int index)
	{
		string string_ = this.Method11918(base.Items[index]);
		this.Method11920(string_);
		base.RemoveItem(index);
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x0000F3E1 File Offset: 0x0000D5E1
	private void Method11920(string string_0)
	{
		Dictionary<string, GClass495> dictionary = this.dictionary3;
		if (dictionary == null)
		{
			return;
		}
		dictionary.Remove(string_0);
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x0005FC78 File Offset: 0x0005DE78
	protected override void SetItem(int index, GClass495 item)
	{
		string text = this.Method11918(item);
		string text2 = this.Method11918(base.Items[index]);
		if (GClass223.iEqualityComparer.Equals(text2, text))
		{
			if (this.dictionary3 != null)
			{
				this.dictionary3[text] = item;
			}
		}
		else
		{
			this.Method11913(text, item);
			if (text2 != null)
			{
				this.Method11920(text2);
			}
		}
		base.SetItem(index, item);
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x0000F3F5 File Offset: 0x0000D5F5
	public bool Method11921(string string_0, [GAttribute17(2)] [GAttribute16(true)] out GClass495 gclass495_0)
	{
		if (this.dictionary3 == null)
		{
			gclass495_0 = null;
			return false;
		}
		return this.dictionary3.TryGetValue(string_0, out gclass495_0);
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x0000F411 File Offset: 0x0000D611
	public ICollection<string> Method11922()
	{
		this.Method11917();
		return this.dictionary3.Keys;
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x0000F424 File Offset: 0x0000D624
	public ICollection<GClass495> Method11923()
	{
		this.Method11917();
		return this.dictionary3.Values;
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x0000F437 File Offset: 0x0000D637
	public int Method11924(GClass495 gclass495_0)
	{
		return ((List<GClass495>)base.Items).Method3176(gclass495_0);
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x0005FCE0 File Offset: 0x0005DEE0
	public bool Method11925(GClass223 gclass223_0)
	{
		if (this == gclass223_0)
		{
			return true;
		}
		Dictionary<string, GClass495> dictionary = this.dictionary3;
		Dictionary<string, GClass495> dictionary2 = gclass223_0.dictionary3;
		if (dictionary == null && dictionary2 == null)
		{
			return true;
		}
		if (dictionary == null)
		{
			return dictionary2.Count == 0;
		}
		if (dictionary2 == null)
		{
			return dictionary.Count == 0;
		}
		if (dictionary.Count != dictionary2.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, GClass495> keyValuePair in dictionary)
		{
			GClass495 gclass;
			if (!dictionary2.TryGetValue(keyValuePair.Key, out gclass))
			{
				return false;
			}
			GClass500 gclass2 = (GClass500)keyValuePair.Value;
			GClass500 gclass3 = (GClass500)gclass;
			if (gclass2.Value == null)
			{
				return gclass3.Value == null;
			}
			if (!gclass2.Value.Method14356(gclass3.Value))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006D5 RID: 1749
	private static readonly IEqualityComparer<string> iEqualityComparer = StringComparer.Ordinal;

	// Token: 0x040006D6 RID: 1750
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	private Dictionary<string, GClass495> dictionary3;
}
