using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x020003B1 RID: 945
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public class GClass499 : GClass496, IEnumerable, ICustomTypeDescriptor, INotifyPropertyChanged, INotifyPropertyChanging, IDictionary<string, GClass495>, ICollection<KeyValuePair<string, GClass495>>, IEnumerable<KeyValuePair<string, GClass495>>
{
	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x0001868C File Offset: 0x0001688C
	protected override IList<GClass495> ChildrenTokens
	{
		get
		{
			return this._recoveredType216010849;
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x00009E06 File Offset: 0x00008006
	public override GEnum49 Type
	{
		get
		{
			return GEnum49.Object;
		}
	}

	// Token: 0x170001EB RID: 491
	[GAttribute17(2)]
	public override GClass495 this[object object_0]
	{
		[return: GAttribute17(2)]
		get
		{
			GClass228.Method12216(object_0, "key");
			string text = object_0 as string;
			if (text == null)
			{
				throw new ArgumentException("Accessed JObject values with invalid key value: {0}. Object property name expected.".Method6825(CultureInfo.InvariantCulture, GClass221.Method11630(object_0)));
			}
			return this[text];
		}
		[param: GAttribute17(2)]
		set
		{
			GClass228.Method12216(object_0, "key");
			string text = object_0 as string;
			if (text == null)
			{
				throw new ArgumentException("Set JObject values with invalid key value: {0}. Object property name expected.".Method6825(CultureInfo.InvariantCulture, GClass221.Method11630(object_0)));
			}
			this[text] = value;
		}
	}

	// Token: 0x170001EC RID: 492
	[GAttribute17(2)]
	public GClass495 this[string key]
	{
		[return: GAttribute17(2)]
		get
		{
			GClass228.Method12216(key, "propertyName");
			GClass500 gclass = this.Property(key, StringComparison.Ordinal);
			if (gclass == null)
			{
				return null;
			}
			return gclass.Value;
		}
		[param: GAttribute17(2)]
		set
		{
			GClass500 gclass = this.Property(key, StringComparison.Ordinal);
			if (gclass != null)
			{
				gclass.Value = value;
				return;
			}
			this.OnPropertyChanging(key);
			this.Add(key, value);
			this.OnPropertyChanged(key);
		}
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06001CEA RID: 7402 RVA: 0x0001502D File Offset: 0x0001322D
	[GAttribute17(new byte[]
	{
		1,
		2
	})]
	private ICollection<GClass495> ICollection10852
	{
		[return: GAttribute17(new byte[]
		{
			1,
			2
		})]
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06001CEB RID: 7403 RVA: 0x000998C0 File Offset: 0x00097AC0
	// (remove) Token: 0x06001CEC RID: 7404 RVA: 0x000998F8 File Offset: 0x00097AF8
	[GAttribute17(2)]
	public event PropertyChangedEventHandler PropertyChanged
	{
		[GAttribute18(2)]
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler3;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler3, value2, propertyChangedEventHandler2);
			}
			while (propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[GAttribute18(2)]
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler3;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler3, value2, propertyChangedEventHandler2);
			}
			while (propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x06001CED RID: 7405 RVA: 0x00099930 File Offset: 0x00097B30
	// (remove) Token: 0x06001CEE RID: 7406 RVA: 0x00099968 File Offset: 0x00097B68
	[GAttribute17(2)]
	public event PropertyChangingEventHandler PropertyChanging
	{
		[GAttribute18(2)]
		[CompilerGenerated]
		add
		{
			PropertyChangingEventHandler propertyChangingEventHandler = this.propertyChangingEventHandler3;
			PropertyChangingEventHandler propertyChangingEventHandler2;
			do
			{
				propertyChangingEventHandler2 = propertyChangingEventHandler;
				PropertyChangingEventHandler value2 = (PropertyChangingEventHandler)Delegate.Combine(propertyChangingEventHandler2, value);
				propertyChangingEventHandler = Interlocked.CompareExchange<PropertyChangingEventHandler>(ref this.propertyChangingEventHandler3, value2, propertyChangingEventHandler2);
			}
			while (propertyChangingEventHandler != propertyChangingEventHandler2);
		}
		[GAttribute18(2)]
		[CompilerGenerated]
		remove
		{
			PropertyChangingEventHandler propertyChangingEventHandler = this.propertyChangingEventHandler3;
			PropertyChangingEventHandler propertyChangingEventHandler2;
			do
			{
				propertyChangingEventHandler2 = propertyChangingEventHandler;
				PropertyChangingEventHandler value2 = (PropertyChangingEventHandler)Delegate.Remove(propertyChangingEventHandler2, value);
				propertyChangingEventHandler = Interlocked.CompareExchange<PropertyChangingEventHandler>(ref this.propertyChangingEventHandler3, value2, propertyChangingEventHandler2);
			}
			while (propertyChangingEventHandler != propertyChangingEventHandler2);
		}
	}

	// Token: 0x06001CEF RID: 7407 RVA: 0x000186B4 File Offset: 0x000168B4
	public GClass499()
	{
	}

	// Token: 0x06001CF0 RID: 7408 RVA: 0x000186C7 File Offset: 0x000168C7
	public GClass499(GClass499 gclass499_0) : base(gclass499_0, null)
	{
	}

	// Token: 0x06001CF1 RID: 7409 RVA: 0x000186DC File Offset: 0x000168DC
	internal GClass499(GClass499 gclass499_0, [GAttribute17(2)] GClass150 gclass150_0) : base(gclass499_0, gclass150_0)
	{
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x000186F1 File Offset: 0x000168F1
	public GClass499(params object[] object_0) : this(object_0)
	{
	}

	// Token: 0x06001CF3 RID: 7411 RVA: 0x000186FA File Offset: 0x000168FA
	public GClass499(object object_0)
	{
		this.Method7256(object_0);
	}

	// Token: 0x06001CF4 RID: 7412 RVA: 0x000999A0 File Offset: 0x00097BA0
	internal override bool Method14356(GClass495 gclass495_0)
	{
		GClass499 gclass = gclass495_0 as GClass499;
		return gclass != null && this._recoveredType216010849.Method11925(gclass._recoveredType216010849);
	}

	// Token: 0x06001CF5 RID: 7413 RVA: 0x00018714 File Offset: 0x00016914
	[GAttribute18(2)]
	internal override int Method14291(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return -1;
		}
		return this._recoveredType216010849.Method11924(gclass495_0);
	}

	// Token: 0x06001CF6 RID: 7414 RVA: 0x00018727 File Offset: 0x00016927
	[GAttribute18(2)]
	internal override bool Method14292(int int_0, GClass495 gclass495_0, bool bool_0, bool bool_1)
	{
		return (gclass495_0 == null || gclass495_0.Type != GEnum49.Comment) && base.Method14292(int_0, gclass495_0, bool_0, bool_1);
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x000999CC File Offset: 0x00097BCC
	internal override void Method14256(GClass495 gclass495_0, [GAttribute17(2)] GClass495 gclass495_1)
	{
		GClass228.Method12216(gclass495_0, "o");
		if (gclass495_0.Type != GEnum49.Property)
		{
			throw new ArgumentException("Can not add {0} to {1}.".Method6825(CultureInfo.InvariantCulture, gclass495_0.GetType(), base.GetType()));
		}
		GClass500 gclass = (GClass500)gclass495_0;
		if (gclass495_1 != null)
		{
			GClass500 gclass2 = (GClass500)gclass495_1;
			if (gclass.Name == gclass2.Name)
			{
				return;
			}
		}
		if (this._recoveredType216010849.Method11921(gclass.Name, out gclass495_1))
		{
			throw new ArgumentException("Can not add property {0} to {1}. Property with the same name already exists on object.".Method6825(CultureInfo.InvariantCulture, gclass.Name, base.GetType()));
		}
	}

	// Token: 0x06001CF8 RID: 7416 RVA: 0x00099A6C File Offset: 0x00097C6C
	internal override void Method14294(object object_0, [GAttribute17(2)] GClass237 gclass237_0)
	{
		GClass499 gclass = object_0 as GClass499;
		if (gclass == null)
		{
			return;
		}
		foreach (KeyValuePair<string, GClass495> keyValuePair in gclass)
		{
			GClass500 gclass2 = this.Property(keyValuePair.Key, (gclass237_0 != null) ? gclass237_0.GetStringComparison10102_12950() : StringComparison.Ordinal);
			if (gclass2 == null)
			{
				this.Add(keyValuePair.Key, keyValuePair.Value);
			}
			else if (keyValuePair.Value != null)
			{
				GClass496 gclass3 = gclass2.Value as GClass496;
				if (gclass3 != null)
				{
					if (gclass3.Type == keyValuePair.Value.Type)
					{
						gclass3.Method7266(keyValuePair.Value, gclass237_0);
						continue;
					}
				}
				if (!GClass499.Method14258(keyValuePair.Value) || (gclass237_0 != null && gclass237_0.GetRecoveredType025710101_12948() == (GEnum32)1))
				{
					gclass2.Value = keyValuePair.Value;
				}
			}
		}
	}

	// Token: 0x06001CF9 RID: 7417 RVA: 0x00099B5C File Offset: 0x00097D5C
	private static bool Method14258(GClass495 gclass495_0)
	{
		if (gclass495_0.Type == GEnum49.Null)
		{
			return true;
		}
		GClass501 gclass = gclass495_0 as GClass501;
		return gclass != null && gclass.Value == null;
	}

	// Token: 0x06001CFA RID: 7418 RVA: 0x00099B8C File Offset: 0x00097D8C
	internal void Method14259(GClass500 gclass500_0)
	{
		this.OnPropertyChanged(gclass500_0.Name);
		if (this.listChangedEventHandler2 != null)
		{
			this.Method7236(new ListChangedEventArgs(ListChangedType.ItemChanged, this.Method14291(gclass500_0)));
		}
		if (this.notifyCollectionChangedEventHandler2 != null)
		{
			this.Method7237(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, gclass500_0, gclass500_0, this.Method14291(gclass500_0)));
		}
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x00018742 File Offset: 0x00016942
	internal void Method14260(GClass500 gclass500_0)
	{
		this.OnPropertyChanging(gclass500_0.Name);
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x00018750 File Offset: 0x00016950
	internal override GClass495 Method14299([GAttribute17(2)] GClass150 gclass150_0)
	{
		return new GClass499(this, gclass150_0);
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x00018759 File Offset: 0x00016959
	public IEnumerable<GClass500> Properties()
	{
		return this._recoveredType216010849.Cast<GClass500>();
	}

	// Token: 0x06001CFE RID: 7422 RVA: 0x00018766 File Offset: 0x00016966
	[return: GAttribute17(2)]
	public GClass500 Property(string string_0)
	{
		return this.Property(string_0, StringComparison.Ordinal);
	}

	// Token: 0x06001CFF RID: 7423 RVA: 0x00099BE0 File Offset: 0x00097DE0
	[return: GAttribute17(2)]
	public GClass500 Property(string string_0, StringComparison stringComparison_0)
	{
		if (string_0 == null)
		{
			return null;
		}
		GClass495 gclass;
		if (this._recoveredType216010849.Method11921(string_0, out gclass))
		{
			return (GClass500)gclass;
		}
		if (stringComparison_0 != StringComparison.Ordinal)
		{
			for (int i = 0; i < this._recoveredType216010849.Count; i++)
			{
				GClass500 gclass2 = (GClass500)this._recoveredType216010849[i];
				if (string.Equals(gclass2.Name, string_0, stringComparison_0))
				{
					return gclass2;
				}
			}
		}
		return null;
	}

	// Token: 0x06001D00 RID: 7424 RVA: 0x00018770 File Offset: 0x00016970
	[return: GAttribute17(new byte[]
	{
		0,
		1
	})]
	public GStruct34<GClass495> PropertyValues()
	{
		return new GStruct34<GClass495>(this.Properties().Select(new Func<GClass500, GClass495>(GClass499.GClass490.instance.Method14243)));
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x00018792 File Offset: 0x00016992
	public new static GClass499 Load(GClass86 gclass86_0)
	{
		return GClass499.Load(gclass86_0, null);
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x00099C4C File Offset: 0x00097E4C
	public new static GClass499 Load(GClass86 gclass86_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		if (gclass86_0.GetTokenType() == GEnum108.None && !gclass86_0.Read())
		{
			throw GException2.Method12886(gclass86_0, "Error reading JObject from JsonReader.");
		}
		gclass86_0.Method2847();
		if (gclass86_0.GetTokenType() != GEnum108.StartObject)
		{
			throw GException2.Method12886(gclass86_0, "Error reading JObject from JsonReader. Current JsonReader item is not an object: {0}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
		}
		GClass499 gclass = new GClass499();
		gclass.Method14343(gclass86_0 as GInterface5, gclass168_0);
		gclass.Method7269(gclass86_0, gclass168_0);
		return gclass;
	}

	// Token: 0x06001D03 RID: 7427 RVA: 0x0001879B File Offset: 0x0001699B
	public new static GClass499 Parse(string string_0)
	{
		return GClass499.Parse(string_0, null);
	}

	// Token: 0x06001D04 RID: 7428 RVA: 0x00099CCC File Offset: 0x00097ECC
	public new static GClass499 Parse(string string_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		GClass86 gclass = new GClass88(new StringReader(string_0));
		GClass499 result;
		try
		{
			GClass499 gclass2 = GClass499.Load(gclass, gclass168_0);
			while (gclass.Read())
			{
			}
			result = gclass2;
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		return result;
	}

	// Token: 0x06001D05 RID: 7429 RVA: 0x000187A4 File Offset: 0x000169A4
	public new static GClass499 FromObject(object object_0)
	{
		return GClass499.FromObject(object_0, GClass102.Method3835());
	}

	// Token: 0x06001D06 RID: 7430 RVA: 0x00099D14 File Offset: 0x00097F14
	public new static GClass499 FromObject(object object_0, GClass102 gclass102_0)
	{
		GClass495 gclass = GClass495.Method14342(object_0, gclass102_0);
		if (gclass.Type != GEnum49.Object)
		{
			throw new ArgumentException("Object serialized to {0}. JObject instance expected.".Method6825(CultureInfo.InvariantCulture, gclass.Type));
		}
		return (GClass499)gclass;
	}

	// Token: 0x06001D07 RID: 7431 RVA: 0x00099D58 File Offset: 0x00097F58
	public override void WriteTo(GClass92 gclass92_0, params GClass470[] gclass470_0)
	{
		gclass92_0.WriteStartObject();
		for (int i = 0; i < this._recoveredType216010849.Count; i++)
		{
			this._recoveredType216010849[i].WriteTo(gclass92_0, gclass470_0);
		}
		gclass92_0.WriteEndObject();
	}

	// Token: 0x06001D08 RID: 7432 RVA: 0x000187B1 File Offset: 0x000169B1
	[GAttribute18(2)]
	public GClass495 GetValue(string string_0)
	{
		return this.GetValue(string_0, StringComparison.Ordinal);
	}

	// Token: 0x06001D09 RID: 7433 RVA: 0x000187BB File Offset: 0x000169BB
	[GAttribute18(2)]
	public GClass495 GetValue(string string_0, StringComparison stringComparison_0)
	{
		if (string_0 == null)
		{
			return null;
		}
		GClass500 gclass = this.Property(string_0, stringComparison_0);
		if (gclass == null)
		{
			return null;
		}
		return gclass.Value;
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x000187D5 File Offset: 0x000169D5
	public bool TryGetValue(string string_0, StringComparison stringComparison_0, [GAttribute16(true)] [GAttribute17(2)] out GClass495 gclass495_0)
	{
		gclass495_0 = this.GetValue(string_0, stringComparison_0);
		return gclass495_0 != null;
	}

	// Token: 0x06001D0B RID: 7435 RVA: 0x000187E6 File Offset: 0x000169E6
	public void Add(string key, [GAttribute17(2)] GClass495 value)
	{
		this.Method7256(new GClass500(key, value));
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x000187F5 File Offset: 0x000169F5
	public bool ContainsKey(string key)
	{
		GClass228.Method12216(key, "propertyName");
		return this._recoveredType216010849.Method11915(key);
	}

	// Token: 0x06001D0D RID: 7437 RVA: 0x0001880E File Offset: 0x00016A0E
	private ICollection<string> Method14262()
	{
		return this._recoveredType216010849.Method11922();
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x06001D0E RID: 7438 RVA: 0x0001881B File Offset: 0x00016A1B
	ICollection<string> IDictionary<string, GClass495>.Keys
	{
		get
		{
			return this.Method14262();
		}
	}

	// Token: 0x06001D0F RID: 7439 RVA: 0x00099D9C File Offset: 0x00097F9C
	public bool Remove(string key)
	{
		GClass500 gclass = this.Property(key, StringComparison.Ordinal);
		if (gclass == null)
		{
			return false;
		}
		gclass.Remove();
		return true;
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x00099DC0 File Offset: 0x00097FC0
	public bool TryGetValue(string key, [GAttribute16(true)] [GAttribute17(2)] out GClass495 value)
	{
		GClass500 gclass = this.Property(key, StringComparison.Ordinal);
		if (gclass == null)
		{
			value = null;
			return false;
		}
		value = gclass.Value;
		return true;
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x00018823 File Offset: 0x00016A23
	private void Method14263([GAttribute17(new byte[]
	{
		0,
		1,
		2
	})] KeyValuePair<string, GClass495> keyValuePair_0)
	{
		this.Method7256(new GClass500(keyValuePair_0.Key, keyValuePair_0.Value));
	}

	// Token: 0x06001D12 RID: 7442 RVA: 0x0001883E File Offset: 0x00016A3E
	void ICollection<KeyValuePair<string, GClass495>>.Add([GAttribute17(new byte[]
	{
		0,
		1,
		2
	})] KeyValuePair<string, GClass495> item)
	{
		this.Method14263(item);
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x00018847 File Offset: 0x00016A47
	private void Method14264()
	{
		base.Method7264();
	}

	// Token: 0x06001D14 RID: 7444 RVA: 0x0001884F File Offset: 0x00016A4F
	void ICollection<KeyValuePair<string, GClass495>>.Clear()
	{
		this.Method14264();
	}

	// Token: 0x06001D15 RID: 7445 RVA: 0x00099DE8 File Offset: 0x00097FE8
	private bool Method14265([GAttribute17(new byte[]
	{
		0,
		1,
		2
	})] KeyValuePair<string, GClass495> keyValuePair_0)
	{
		GClass500 gclass = this.Property(keyValuePair_0.Key, StringComparison.Ordinal);
		return gclass != null && gclass.Value == keyValuePair_0.Value;
	}

	// Token: 0x06001D16 RID: 7446 RVA: 0x00018857 File Offset: 0x00016A57
	bool ICollection<KeyValuePair<string, GClass495>>.Contains([GAttribute17(new byte[]
	{
		0,
		1,
		2
	})] KeyValuePair<string, GClass495> item)
	{
		return this.Method14265(item);
	}

	// Token: 0x06001D17 RID: 7447 RVA: 0x00099E18 File Offset: 0x00098018
	private void Method14266([GAttribute17(new byte[]
	{
		1,
		0,
		1,
		2
	})] KeyValuePair<string, GClass495>[] keyValuePair_0, int int_0)
	{
		if (keyValuePair_0 == null)
		{
			throw new ArgumentNullException("#=zf5dqUaI=");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=z23ac_4Y=", "arrayIndex is less than 0.");
		}
		if (int_0 >= keyValuePair_0.Length && int_0 != 0)
		{
			throw new ArgumentException("arrayIndex is equal to or greater than the length of array.");
		}
		if (base.Count > keyValuePair_0.Length - int_0)
		{
			throw new ArgumentException("The number of elements in the source JObject is greater than the available space from arrayIndex to the end of the destination array.");
		}
		int num = 0;
		foreach (GClass495 gclass in this._recoveredType216010849)
		{
			GClass500 gclass2 = (GClass500)gclass;
			keyValuePair_0[int_0 + num] = new KeyValuePair<string, GClass495>(gclass2.Name, gclass2.Value);
			num++;
		}
	}

	// Token: 0x06001D18 RID: 7448 RVA: 0x00018860 File Offset: 0x00016A60
	void ICollection<KeyValuePair<string, GClass495>>.CopyTo([GAttribute17(new byte[]
	{
		1,
		0,
		1,
		2
	})] KeyValuePair<string, GClass495>[] array, int arrayIndex)
	{
		this.Method14266(array, arrayIndex);
	}

	// Token: 0x06001D19 RID: 7449 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method14267()
	{
		return false;
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x06001D1A RID: 7450 RVA: 0x0001886A File Offset: 0x00016A6A
	bool ICollection<KeyValuePair<string, GClass495>>.IsReadOnly
	{
		get
		{
			return this.Method14267();
		}
	}

	// Token: 0x06001D1B RID: 7451 RVA: 0x00018872 File Offset: 0x00016A72
	private bool Method14268([GAttribute17(new byte[]
	{
		0,
		1,
		2
	})] KeyValuePair<string, GClass495> keyValuePair_0)
	{
		if (!((ICollection<KeyValuePair<string, GClass495>>)this).Contains(keyValuePair_0))
		{
			return false;
		}
		((IDictionary<string, GClass495>)this).Remove(keyValuePair_0.Key);
		return true;
	}

	// Token: 0x06001D1C RID: 7452 RVA: 0x0001888E File Offset: 0x00016A8E
	bool ICollection<KeyValuePair<string, GClass495>>.Remove([GAttribute17(new byte[]
	{
		0,
		1,
		2
	})] KeyValuePair<string, GClass495> item)
	{
		return this.Method14268(item);
	}

	// Token: 0x06001D1D RID: 7453 RVA: 0x0000A9D9 File Offset: 0x00008BD9
	internal override int Method14364()
	{
		return base.Method7272();
	}

	// Token: 0x06001D1E RID: 7454 RVA: 0x00018897 File Offset: 0x00016A97
	[return: GAttribute17(new byte[]
	{
		1,
		0,
		1,
		2
	})]
	public IEnumerator<KeyValuePair<string, GClass495>> GetEnumerator()
	{
		return new GClass499.GClass491(0)
		{
			jObject2 = this
		};
	}

	// Token: 0x06001D1F RID: 7455 RVA: 0x000188A6 File Offset: 0x00016AA6
	protected virtual void OnPropertyChanged(string string_0)
	{
		PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler3;
		if (propertyChangedEventHandler == null)
		{
			return;
		}
		propertyChangedEventHandler(this, new PropertyChangedEventArgs(string_0));
	}

	// Token: 0x06001D20 RID: 7456 RVA: 0x000188BF File Offset: 0x00016ABF
	protected virtual void OnPropertyChanging(string string_0)
	{
		PropertyChangingEventHandler propertyChangingEventHandler = this.propertyChangingEventHandler3;
		if (propertyChangingEventHandler == null)
		{
			return;
		}
		propertyChangingEventHandler(this, new PropertyChangingEventArgs(string_0));
	}

	// Token: 0x06001D21 RID: 7457 RVA: 0x000188D8 File Offset: 0x00016AD8
	private PropertyDescriptorCollection Method14270()
	{
		return ((ICustomTypeDescriptor)this).GetProperties(null);
	}

	// Token: 0x06001D22 RID: 7458 RVA: 0x000188E1 File Offset: 0x00016AE1
	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return this.Method14270();
	}

	// Token: 0x06001D23 RID: 7459 RVA: 0x00099ED4 File Offset: 0x000980D4
	private PropertyDescriptorCollection Method14270([GAttribute17(new byte[]
	{
		2,
		1
	})] Attribute[] attribute_0)
	{
		PropertyDescriptor[] array = new PropertyDescriptor[base.Count];
		int num = 0;
		using (IEnumerator<KeyValuePair<string, GClass495>> enumerator = this.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				PropertyDescriptor[] array2 = array;
				int num2 = num;
				KeyValuePair<string, GClass495> keyValuePair = enumerator.Current;
				array2[num2] = new GClass178(keyValuePair.Key);
				num++;
			}
		}
		return new PropertyDescriptorCollection(array);
	}

	// Token: 0x06001D24 RID: 7460 RVA: 0x000188E9 File Offset: 0x00016AE9
	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties([GAttribute17(new byte[]
	{
		2,
		1
	})] Attribute[] attributes)
	{
		return this.Method14270(attributes);
	}

	// Token: 0x06001D25 RID: 7461 RVA: 0x000188F2 File Offset: 0x00016AF2
	private AttributeCollection GetEmpty_14272()
	{
		return AttributeCollection.Empty;
	}

	// Token: 0x06001D26 RID: 7462 RVA: 0x000188F9 File Offset: 0x00016AF9
	AttributeCollection ICustomTypeDescriptor.GetAttributes()
	{
		return this.GetEmpty_14272();
	}

	// Token: 0x06001D27 RID: 7463 RVA: 0x0000798A File Offset: 0x00005B8A
	[GAttribute18(2)]
	private string Method14273()
	{
		return null;
	}

	// Token: 0x06001D28 RID: 7464 RVA: 0x00018901 File Offset: 0x00016B01
	string ICustomTypeDescriptor.GetClassName()
	{
		return this.Method14273();
	}

	// Token: 0x06001D29 RID: 7465 RVA: 0x0000798A File Offset: 0x00005B8A
	[GAttribute18(2)]
	private string Method14274()
	{
		return null;
	}

	// Token: 0x06001D2A RID: 7466 RVA: 0x00018909 File Offset: 0x00016B09
	string ICustomTypeDescriptor.GetComponentName()
	{
		return this.Method14274();
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x00018911 File Offset: 0x00016B11
	private TypeConverter Method14275()
	{
		return new TypeConverter();
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x00018918 File Offset: 0x00016B18
	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return this.Method14275();
	}

	// Token: 0x06001D2D RID: 7469 RVA: 0x0000798A File Offset: 0x00005B8A
	[GAttribute18(2)]
	private EventDescriptor Method14276()
	{
		return null;
	}

	// Token: 0x06001D2E RID: 7470 RVA: 0x00018920 File Offset: 0x00016B20
	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return this.Method14276();
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x0000798A File Offset: 0x00005B8A
	[GAttribute18(2)]
	private PropertyDescriptor Method14277()
	{
		return null;
	}

	// Token: 0x06001D30 RID: 7472 RVA: 0x00018928 File Offset: 0x00016B28
	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return this.Method14277();
	}

	// Token: 0x06001D31 RID: 7473 RVA: 0x0000798A File Offset: 0x00005B8A
	[return: GAttribute17(2)]
	private object Method14278(Type type_0)
	{
		return null;
	}

	// Token: 0x06001D32 RID: 7474 RVA: 0x00018930 File Offset: 0x00016B30
	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		return this.Method14278(editorBaseType);
	}

	// Token: 0x06001D33 RID: 7475 RVA: 0x00018939 File Offset: 0x00016B39
	private EventDescriptorCollection GetEmpty_14279([GAttribute17(new byte[]
	{
		2,
		1
	})] Attribute[] attribute_0)
	{
		return EventDescriptorCollection.Empty;
	}

	// Token: 0x06001D34 RID: 7476 RVA: 0x00018940 File Offset: 0x00016B40
	EventDescriptorCollection ICustomTypeDescriptor.GetEvents([GAttribute17(new byte[]
	{
		2,
		1
	})] Attribute[] attributes)
	{
		return this.GetEmpty_14279(attributes);
	}

	// Token: 0x06001D35 RID: 7477 RVA: 0x00018939 File Offset: 0x00016B39
	private EventDescriptorCollection GetEmpty_14279()
	{
		return EventDescriptorCollection.Empty;
	}

	// Token: 0x06001D36 RID: 7478 RVA: 0x00018949 File Offset: 0x00016B49
	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return this.GetEmpty_14279();
	}

	// Token: 0x06001D37 RID: 7479 RVA: 0x00018951 File Offset: 0x00016B51
	[GAttribute18(2)]
	private object Method14281(PropertyDescriptor propertyDescriptor_0)
	{
		if (propertyDescriptor_0 is GClass178)
		{
			return this;
		}
		return null;
	}

	// Token: 0x06001D38 RID: 7480 RVA: 0x0001895E File Offset: 0x00016B5E
	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		return this.Method14281(pd);
	}

	// Token: 0x06001D39 RID: 7481 RVA: 0x00018967 File Offset: 0x00016B67
	protected override DynamicMetaObject GetMetaObject(Expression expression_0)
	{
		return new GClass183<GClass499>(expression_0, this, new GClass499.GClass180());
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06001D3A RID: 7482 RVA: 0x00018975 File Offset: 0x00016B75
	ICollection<GClass495> IDictionary<string, GClass495>.Values
	{
		get
		{
			return this.ICollection10852;
		}
	}

	// Token: 0x04000E98 RID: 3736
	private readonly GClass223 _recoveredType216010849 = new GClass223();

	// Token: 0x04000E99 RID: 3737
	[GAttribute17(2)]
	private PropertyChangedEventHandler propertyChangedEventHandler3;

	// Token: 0x04000E9A RID: 3738
	[GAttribute17(2)]
	private PropertyChangingEventHandler propertyChangingEventHandler3;

	// Token: 0x020003B2 RID: 946
	[Serializable]
	public sealed class GClass490
	{
		// Token: 0x06001D3B RID: 7483 RVA: 0x0001897D File Offset: 0x00016B7D
		[GAttribute18(0)]
		internal GClass495 Method14243(GClass500 gclass500_0)
		{
			return gclass500_0.Value;
		}

		// Token: 0x04000E9B RID: 3739
		[GAttribute17(0)]
		public static readonly GClass499.GClass490 instance = new GClass499.GClass490();

		// Token: 0x04000E9C RID: 3740
		[GAttribute17(0)]
		public static Func<GClass500, GClass495> func;
	}

	// Token: 0x020003B3 RID: 947
	public sealed class GClass491 : IDisposable, IEnumerator, IEnumerator<KeyValuePair<string, GClass495>>
	{
		// Token: 0x06001D3E RID: 7486 RVA: 0x00018991 File Offset: 0x00016B91
		[DebuggerHidden]
		public GClass491(int int_0)
		{
			this.number2 = int_0;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x00099F40 File Offset: 0x00098140
		[DebuggerHidden]
		private void Method14244()
		{
			int num = this.number2;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					this.Method14245();
				}
			}
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x000189A0 File Offset: 0x00016BA0
		void IDisposable.Dispose()
		{
			this.Method14244();
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x00099F78 File Offset: 0x00098178
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass499 gclass = this.jObject2;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					this.number2 = -3;
				}
				else
				{
					this.number2 = -1;
					this.iEnumerator = gclass._recoveredType216010849.GetEnumerator();
					this.number2 = -3;
				}
				if (this.iEnumerator.MoveNext())
				{
					GClass500 gclass2 = (GClass500)this.iEnumerator.Current;
					this.keyValuePair = new KeyValuePair<string, GClass495>(gclass2.Name, gclass2.Value);
					this.number2 = 1;
					result = true;
				}
				else
				{
					this.Method14245();
					this.iEnumerator = null;
					result = false;
				}
			}
			catch
			{
				this.Method14244();
				throw;
			}
			return result;
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x000189A8 File Offset: 0x00016BA8
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x000189B0 File Offset: 0x00016BB0
		private void Method14245()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x000189CC File Offset: 0x00016BCC
		[DebuggerHidden]
		[return: GAttribute17(new byte[]
		{
			0,
			1,
			2
		})]
		private KeyValuePair<string, GClass495> GetKeyValuePair10844_14246()
		{
			return this.keyValuePair;
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06001D45 RID: 7493 RVA: 0x000189D4 File Offset: 0x00016BD4
		KeyValuePair<string, GClass495> IEnumerator<KeyValuePair<string, GClass495>>.Current
		{
			get
			{
				return this.GetKeyValuePair10844_14246();
			}
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method14247()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000189DC File Offset: 0x00016BDC
		void IEnumerator.Reset()
		{
			this.Method14247();
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x000189E4 File Offset: 0x00016BE4
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetKeyValuePair10844_14248()
		{
			return this.keyValuePair;
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x000189F1 File Offset: 0x00016BF1
		object IEnumerator.Current
		{
			get
			{
				return this.GetKeyValuePair10844_14248();
			}
		}

		// Token: 0x04000E9D RID: 3741
		private int number2;

		// Token: 0x04000E9E RID: 3742
		[GAttribute17(new byte[]
		{
			0,
			1,
			2
		})]
		private KeyValuePair<string, GClass495> keyValuePair;

		// Token: 0x04000E9F RID: 3743
		[GAttribute17(0)]
		public GClass499 jObject2;

		// Token: 0x04000EA0 RID: 3744
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;
	}

	// Token: 0x020003B4 RID: 948
	[GAttribute17(new byte[]
	{
		0,
		1
	})]
	public sealed class GClass180 : GClass179<GClass499>
	{
		// Token: 0x06001D4A RID: 7498 RVA: 0x000189F9 File Offset: 0x00016BF9
		public override bool Method14250(GClass499 gclass499_0, GetMemberBinder getMemberBinder_0, [GAttribute17(2)] out object object_0)
		{
			object_0 = gclass499_0[getMemberBinder_0.Name];
			return true;
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0009A038 File Offset: 0x00098238
		public override bool Method14251(GClass499 gclass499_0, SetMemberBinder setMemberBinder_0, object object_0)
		{
			GClass495 gclass = object_0 as GClass495;
			if (gclass == null)
			{
				gclass = new GClass501(object_0);
			}
			gclass499_0[setMemberBinder_0.Name] = gclass;
			return true;
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x00018A0A File Offset: 0x00016C0A
		public override IEnumerable<string> Method14252(GClass499 gclass499_0)
		{
			return gclass499_0.Properties().Select(new Func<GClass500, string>(GClass499.GClass180.GClass492.instance.Method14249));
		}

		// Token: 0x020003B5 RID: 949
		[Serializable]
		public sealed class GClass492
		{
			// Token: 0x06001D4E RID: 7502 RVA: 0x00018A2F File Offset: 0x00016C2F
			[GAttribute18(0)]
			internal string Method14249(GClass500 gclass500_0)
			{
				return gclass500_0.Name;
			}

			// Token: 0x04000EA1 RID: 3745
			[GAttribute17(0)]
			public static readonly GClass499.GClass180.GClass492 instance = new GClass499.GClass180.GClass492();

			// Token: 0x04000EA2 RID: 3746
			[GAttribute17(0)]
			public static Func<GClass500, string> func;
		}
	}
}
