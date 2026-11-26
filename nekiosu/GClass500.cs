using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020003B6 RID: 950
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(1)]
public class GClass500 : GClass496
{
	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06001D51 RID: 7505 RVA: 0x00018A43 File Offset: 0x00016C43
	protected override IList<GClass495> ChildrenTokens
	{
		get
		{
			return this._recoveredType253810857;
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06001D52 RID: 7506 RVA: 0x00018A4B File Offset: 0x00016C4B
	public string Name
	{
		[DebuggerStepThrough]
		get
		{
			return this.text2;
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06001D53 RID: 7507 RVA: 0x00018A53 File Offset: 0x00016C53
	// (set) Token: 0x06001D54 RID: 7508 RVA: 0x0009A064 File Offset: 0x00098264
	public new GClass495 Value
	{
		[DebuggerStepThrough]
		get
		{
			return this._recoveredType253810857.jToken2;
		}
		set
		{
			base.Method7233();
			GClass495 gclass495_ = value ?? GClass501.CreateNull();
			if (this._recoveredType253810857.jToken2 == null)
			{
				this.Method14292(0, gclass495_, false, true);
				return;
			}
			this.Method14288(0, gclass495_);
		}
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x06001D55 RID: 7509 RVA: 0x0000835D File Offset: 0x0000655D
	public override GEnum49 Type
	{
		[DebuggerStepThrough]
		get
		{
			return GEnum49.Property;
		}
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x00018A60 File Offset: 0x00016C60
	public GClass500(GClass500 gclass500_0) : base(gclass500_0, null)
	{
		this.text2 = gclass500_0.Name;
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x00018A81 File Offset: 0x00016C81
	internal GClass500(GClass500 gclass500_0, [GAttribute17(2)] GClass150 gclass150_0) : base(gclass500_0, gclass150_0)
	{
		this.text2 = gclass500_0.Name;
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x00018AA2 File Offset: 0x00016CA2
	internal GClass500(string string_0)
	{
		GClass228.Method12216(string_0, "name");
		this.text2 = string_0;
	}

	// Token: 0x06001D59 RID: 7513 RVA: 0x00018AC7 File Offset: 0x00016CC7
	public GClass500(string string_0, params object[] object_0) : this(string_0, object_0)
	{
	}

	// Token: 0x06001D5A RID: 7514 RVA: 0x0009A0A4 File Offset: 0x000982A4
	public GClass500(string string_0, [GAttribute17(2)] object object_0)
	{
		GClass228.Method12216(string_0, "name");
		this.text2 = string_0;
		this.Value = (base.Method7242(object_0) ? new GClass497(object_0) : GClass496.Method7261(object_0));
	}

	// Token: 0x06001D5B RID: 7515 RVA: 0x00018AD1 File Offset: 0x00016CD1
	internal override GClass495 Method14287(int int_0)
	{
		if (int_0 != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		return this.Value;
	}

	// Token: 0x06001D5C RID: 7516 RVA: 0x0009A0F4 File Offset: 0x000982F4
	[GAttribute18(2)]
	internal override void Method14288(int int_0, GClass495 gclass495_0)
	{
		if (int_0 != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (!GClass496.Method7254(this.Value, gclass495_0))
		{
			GClass499 gclass = (GClass499)base.Parent;
			if (gclass != null)
			{
				gclass.Method14260(this);
			}
			base.Method14288(0, gclass495_0);
			GClass499 gclass2 = (GClass499)base.Parent;
			if (gclass2 == null)
			{
				return;
			}
			gclass2.Method14259(this);
		}
	}

	// Token: 0x06001D5D RID: 7517 RVA: 0x00018AE2 File Offset: 0x00016CE2
	[GAttribute18(2)]
	internal override bool Method14289(GClass495 gclass495_0)
	{
		throw new GException0("Cannot add or remove items from {0}.".Method6825(CultureInfo.InvariantCulture, typeof(GClass500)));
	}

	// Token: 0x06001D5E RID: 7518 RVA: 0x00018AE2 File Offset: 0x00016CE2
	internal override void Method14290(int int_0)
	{
		throw new GException0("Cannot add or remove items from {0}.".Method6825(CultureInfo.InvariantCulture, typeof(GClass500)));
	}

	// Token: 0x06001D5F RID: 7519 RVA: 0x00018B02 File Offset: 0x00016D02
	[GAttribute18(2)]
	internal override int Method14291(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return -1;
		}
		return this._recoveredType253810857.IndexOf(gclass495_0);
	}

	// Token: 0x06001D60 RID: 7520 RVA: 0x0009A150 File Offset: 0x00098350
	[GAttribute18(2)]
	internal override bool Method14292(int int_0, GClass495 gclass495_0, bool bool_0, bool bool_1)
	{
		if (gclass495_0 != null && gclass495_0.Type == GEnum49.Comment)
		{
			return false;
		}
		if (this.Value != null)
		{
			throw new GException0("{0} cannot have multiple values.".Method6825(CultureInfo.InvariantCulture, typeof(GClass500)));
		}
		return base.Method14292(0, gclass495_0, false, bool_1);
	}

	// Token: 0x06001D61 RID: 7521 RVA: 0x00018B15 File Offset: 0x00016D15
	[GAttribute18(2)]
	internal override bool Method14293(GClass495 gclass495_0)
	{
		return this.Value == gclass495_0;
	}

	// Token: 0x06001D62 RID: 7522 RVA: 0x0009A1A0 File Offset: 0x000983A0
	internal override void Method14294(object object_0, [GAttribute17(2)] GClass237 gclass237_0)
	{
		GClass500 gclass = object_0 as GClass500;
		GClass495 gclass2 = (gclass != null) ? gclass.Value : null;
		if (gclass2 != null && gclass2.Type != GEnum49.Null)
		{
			this.Value = gclass2;
		}
	}

	// Token: 0x06001D63 RID: 7523 RVA: 0x00018AE2 File Offset: 0x00016CE2
	internal override void Method14295()
	{
		throw new GException0("Cannot add or remove items from {0}.".Method6825(CultureInfo.InvariantCulture, typeof(GClass500)));
	}

	// Token: 0x06001D64 RID: 7524 RVA: 0x0009A1D4 File Offset: 0x000983D4
	internal override bool Method14356(GClass495 gclass495_0)
	{
		GClass500 gclass = gclass495_0 as GClass500;
		return gclass != null && this.text2 == gclass.Name && base.Method7238(gclass);
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x00018B20 File Offset: 0x00016D20
	internal override GClass495 Method14299([GAttribute17(2)] GClass150 gclass150_0)
	{
		return new GClass500(this, gclass150_0);
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x0009A208 File Offset: 0x00098408
	public override void WriteTo(GClass92 gclass92_0, params GClass470[] gclass470_0)
	{
		gclass92_0.WritePropertyName(this.text2);
		GClass495 value = this.Value;
		if (value != null)
		{
			value.WriteTo(gclass92_0, gclass470_0);
			return;
		}
		gclass92_0.WriteNull();
	}

	// Token: 0x06001D67 RID: 7527 RVA: 0x00018B29 File Offset: 0x00016D29
	internal override int Method14364()
	{
		int hashCode = this.text2.GetHashCode();
		GClass495 value = this.Value;
		return hashCode ^ ((value != null) ? value.Method14364() : 0);
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x00018B49 File Offset: 0x00016D49
	public new static GClass500 Load(GClass86 gclass86_0)
	{
		return GClass500.Load(gclass86_0, null);
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x0009A23C File Offset: 0x0009843C
	public new static GClass500 Load(GClass86 gclass86_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		if (gclass86_0.GetTokenType() == GEnum108.None && !gclass86_0.Read())
		{
			throw GException2.Method12886(gclass86_0, "Error reading JProperty from JsonReader.");
		}
		gclass86_0.Method2847();
		if (gclass86_0.GetTokenType() != GEnum108.PropertyName)
		{
			throw GException2.Method12886(gclass86_0, "Error reading JProperty from JsonReader. Current JsonReader item is not a property: {0}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
		}
		GClass500 gclass = new GClass500((string)gclass86_0.GetValue());
		gclass.Method14343(gclass86_0 as GInterface5, gclass168_0);
		gclass.Method7269(gclass86_0, gclass168_0);
		return gclass;
	}

	// Token: 0x04000EA3 RID: 3747
	private readonly GClass500.GClass493 _recoveredType253810857 = new GClass500.GClass493();

	// Token: 0x04000EA4 RID: 3748
	private readonly string text2;

	// Token: 0x020003B7 RID: 951
	[GAttribute17(0)]
	public sealed class GClass493 : IEnumerable, IList<GClass495>, ICollection<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x00018B52 File Offset: 0x00016D52
		public int Count
		{
			get
			{
				if (this.jToken2 == null)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x000090C4 File Offset: 0x000072C4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001F9 RID: 505
		public GClass495 this[int index]
		{
			get
			{
				if (index != 0)
				{
					throw new IndexOutOfRangeException();
				}
				return this.jToken2;
			}
			set
			{
				if (index != 0)
				{
					throw new IndexOutOfRangeException();
				}
				this.jToken2 = value;
			}
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x00018B82 File Offset: 0x00016D82
		public IEnumerator<GClass495> GetEnumerator()
		{
			return new GClass500.GClass493.GClass494(0)
			{
				_recoveredType253810855 = this
			};
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x00018B91 File Offset: 0x00016D91
		private IEnumerator Method14286()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x00018B99 File Offset: 0x00016D99
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method14286();
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x00018BA1 File Offset: 0x00016DA1
		public void Add(GClass495 item)
		{
			this.jToken2 = item;
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x00018BAA File Offset: 0x00016DAA
		public void Clear()
		{
			this.jToken2 = null;
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x00018BB3 File Offset: 0x00016DB3
		public bool Contains(GClass495 item)
		{
			return this.jToken2 == item;
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x00018BBE File Offset: 0x00016DBE
		public void CopyTo(GClass495[] array, int arrayIndex)
		{
			if (this.jToken2 != null)
			{
				array[arrayIndex] = this.jToken2;
			}
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x00018BD1 File Offset: 0x00016DD1
		public bool Remove(GClass495 item)
		{
			if (this.jToken2 == item)
			{
				this.jToken2 = null;
				return true;
			}
			return false;
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x00018BE6 File Offset: 0x00016DE6
		public int IndexOf(GClass495 item)
		{
			if (this.jToken2 != item)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00018BF4 File Offset: 0x00016DF4
		public void Insert(int index, GClass495 item)
		{
			if (index == 0)
			{
				this.jToken2 = item;
			}
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x00018C00 File Offset: 0x00016E00
		public void RemoveAt(int index)
		{
			if (index == 0)
			{
				this.jToken2 = null;
			}
		}

		// Token: 0x04000EA5 RID: 3749
		[GAttribute17(2)]
		internal GClass495 jToken2;

		// Token: 0x020003B8 RID: 952
		public sealed class GClass494 : IDisposable, IEnumerator, IEnumerator<GClass495>
		{
			// Token: 0x06001D7A RID: 7546 RVA: 0x00018C0C File Offset: 0x00016E0C
			[DebuggerHidden]
			public GClass494(int int_0)
			{
				this.number2 = int_0;
			}

			// Token: 0x06001D7B RID: 7547 RVA: 0x00006E54 File Offset: 0x00005054
			[DebuggerHidden]
			private void Method14282()
			{
			}

			// Token: 0x06001D7C RID: 7548 RVA: 0x00018C1B File Offset: 0x00016E1B
			void IDisposable.Dispose()
			{
				this.Method14282();
			}

			// Token: 0x06001D7D RID: 7549 RVA: 0x0009A2BC File Offset: 0x000984BC
			private bool MoveNext()
			{
				int num = this.number2;
				GClass500.GClass493 recoveredType = this._recoveredType253810855;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					this.number2 = -1;
				}
				else
				{
					this.number2 = -1;
					if (recoveredType.jToken2 != null)
					{
						this.jToken = recoveredType.jToken2;
						this.number2 = 1;
						return true;
					}
				}
				return false;
			}

			// Token: 0x06001D7E RID: 7550 RVA: 0x00018C23 File Offset: 0x00016E23
			bool IEnumerator.MoveNext()
			{
				return this.MoveNext();
			}

			// Token: 0x06001D7F RID: 7551 RVA: 0x00018C2B File Offset: 0x00016E2B
			[DebuggerHidden]
			private GClass495 GetJToken10854_14283()
			{
				return this.jToken;
			}

			// Token: 0x170001FA RID: 506
			// (get) Token: 0x06001D80 RID: 7552 RVA: 0x00018C33 File Offset: 0x00016E33
			GClass495 IEnumerator<GClass495>.Current
			{
				get
				{
					return this.GetJToken10854_14283();
				}
			}

			// Token: 0x06001D81 RID: 7553 RVA: 0x00006E76 File Offset: 0x00005076
			[DebuggerHidden]
			private void Method14284()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001D82 RID: 7554 RVA: 0x00018C3B File Offset: 0x00016E3B
			void IEnumerator.Reset()
			{
				this.Method14284();
			}

			// Token: 0x06001D83 RID: 7555 RVA: 0x00018C2B File Offset: 0x00016E2B
			[DebuggerHidden]
			[return: GAttribute17(0)]
			private object GetJToken10854_14285()
			{
				return this.jToken;
			}

			// Token: 0x170001FB RID: 507
			// (get) Token: 0x06001D84 RID: 7556 RVA: 0x00018C43 File Offset: 0x00016E43
			object IEnumerator.Current
			{
				get
				{
					return this.GetJToken10854_14285();
				}
			}

			// Token: 0x04000EA6 RID: 3750
			private int number2;

			// Token: 0x04000EA7 RID: 3751
			private GClass495 jToken;

			// Token: 0x04000EA8 RID: 3752
			[GAttribute17(0)]
			public GClass500.GClass493 _recoveredType253810855;
		}
	}
}
