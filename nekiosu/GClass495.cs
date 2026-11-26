using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x020003BA RID: 954
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public abstract class GClass495 : IEnumerable, IDynamicMetaObjectProvider, IEnumerable<GClass495>, GInterface5, ICloneable, GInterface6<GClass495>
{
	// Token: 0x170001FC RID: 508
	// (get) Token: 0x06001D8A RID: 7562 RVA: 0x00018C73 File Offset: 0x00016E73
	public static GClass236 EqualityComparer
	{
		get
		{
			if (GClass495._recoveredType234810892 == null)
			{
				GClass495._recoveredType234810892 = new GClass236();
			}
			return GClass495._recoveredType234810892;
		}
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06001D8B RID: 7563 RVA: 0x00018C8B File Offset: 0x00016E8B
	// (set) Token: 0x06001D8C RID: 7564 RVA: 0x00018C93 File Offset: 0x00016E93
	[GAttribute17(2)]
	public GClass496 Parent
	{
		[DebuggerStepThrough]
		[GAttribute18(2)]
		get
		{
			return this.jContainer3;
		}
		[GAttribute18(2)]
		internal set
		{
			this.jContainer3 = value;
		}
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06001D8D RID: 7565 RVA: 0x0009A370 File Offset: 0x00098570
	public GClass495 Root
	{
		get
		{
			GClass496 parent = this.Parent;
			if (parent == null)
			{
				return this;
			}
			while (parent.Parent != null)
			{
				parent = parent.Parent;
			}
			return parent;
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06001D8E RID: 7566
	public abstract GEnum49 Type { get; }

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06001D8F RID: 7567
	public abstract bool HasValues { get; }

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x06001D90 RID: 7568 RVA: 0x00018C9C File Offset: 0x00016E9C
	// (set) Token: 0x06001D91 RID: 7569 RVA: 0x00018CA4 File Offset: 0x00016EA4
	[GAttribute17(2)]
	public GClass495 Next
	{
		[GAttribute18(2)]
		get
		{
			return this.jToken6;
		}
		[GAttribute18(2)]
		internal set
		{
			this.jToken6 = value;
		}
	}

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06001D92 RID: 7570 RVA: 0x00018CAD File Offset: 0x00016EAD
	// (set) Token: 0x06001D93 RID: 7571 RVA: 0x00018CB5 File Offset: 0x00016EB5
	[GAttribute17(2)]
	public GClass495 Previous
	{
		[GAttribute18(2)]
		get
		{
			return this.jToken5;
		}
		[GAttribute18(2)]
		internal set
		{
			this.jToken5 = value;
		}
	}

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06001D94 RID: 7572 RVA: 0x0009A39C File Offset: 0x0009859C
	public string Path
	{
		get
		{
			if (this.Parent == null)
			{
				return string.Empty;
			}
			List<GStruct29> list = new List<GStruct29>();
			GClass495 gclass = null;
			for (GClass495 gclass2 = this; gclass2 != null; gclass2 = gclass2.Parent)
			{
				GEnum49 type = gclass2.Type;
				if (type - GEnum49.Array > 1)
				{
					if (type == GEnum49.Property)
					{
						GClass500 gclass3 = (GClass500)gclass2;
						List<GStruct29> list2 = list;
						GStruct29 item = new GStruct29(GEnum21.Object)
						{
							text3 = gclass3.Name
						};
						list2.Add(item);
					}
				}
				else if (gclass != null)
				{
					int number = ((IList<GClass495>)gclass2).IndexOf(gclass);
					List<GStruct29> list3 = list;
					GStruct29 item = new GStruct29(GEnum21.Array)
					{
						number = number
					};
					list3.Add(item);
				}
				gclass = gclass2;
			}
			list.Method3177<GStruct29>();
			return GStruct29.Method3521(list, null);
		}
	}

	// Token: 0x17000204 RID: 516
	[GAttribute17(2)]
	public virtual GClass495 this[object object_0]
	{
		[return: GAttribute17(2)]
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".Method6825(CultureInfo.InvariantCulture, base.GetType()));
		}
		[param: GAttribute17(2)]
		set
		{
			throw new InvalidOperationException("Cannot set child value on {0}.".Method6825(CultureInfo.InvariantCulture, base.GetType()));
		}
	}

	// Token: 0x17000205 RID: 517
	// (get) Token: 0x06001D97 RID: 7575 RVA: 0x00018CBE File Offset: 0x00016EBE
	[GAttribute17(2)]
	public virtual GClass495 First
	{
		[GAttribute18(2)]
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".Method6825(CultureInfo.InvariantCulture, base.GetType()));
		}
	}

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06001D98 RID: 7576 RVA: 0x00018CBE File Offset: 0x00016EBE
	[GAttribute17(2)]
	public virtual GClass495 Last
	{
		[GAttribute18(2)]
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".Method6825(CultureInfo.InvariantCulture, base.GetType()));
		}
	}

	// Token: 0x06001D99 RID: 7577 RVA: 0x00006D4B File Offset: 0x00004F4B
	internal GClass495()
	{
	}

	// Token: 0x06001D9A RID: 7578
	internal abstract GClass495 Method14299([GAttribute17(2)] GClass150 gclass150_0);

	// Token: 0x06001D9B RID: 7579
	internal abstract bool Method14356(GClass495 gclass495_0);

	// Token: 0x06001D9C RID: 7580 RVA: 0x00018CF6 File Offset: 0x00016EF6
	[GAttribute18(2)]
	public static bool DeepEquals(GClass495 gclass495_0, GClass495 gclass495_1)
	{
		return gclass495_0 == gclass495_1 || (gclass495_0 != null && gclass495_1 != null && gclass495_0.Method14356(gclass495_1));
	}

	// Token: 0x06001D9D RID: 7581 RVA: 0x0009A448 File Offset: 0x00098648
	[GAttribute18(2)]
	public void AddAfterSelf(object object_0)
	{
		if (this.jContainer3 == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		int num = this.jContainer3.Method14291(this);
		this.jContainer3.Method7260(num + 1, object_0, false, true);
	}

	// Token: 0x06001D9E RID: 7582 RVA: 0x0009A488 File Offset: 0x00098688
	[GAttribute18(2)]
	public void AddBeforeSelf(object object_0)
	{
		if (this.jContainer3 == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		int int_ = this.jContainer3.Method14291(this);
		this.jContainer3.Method7260(int_, object_0, false, true);
	}

	// Token: 0x06001D9F RID: 7583 RVA: 0x00018D0D File Offset: 0x00016F0D
	public IEnumerable<GClass495> Ancestors()
	{
		return this.Method14332(false);
	}

	// Token: 0x06001DA0 RID: 7584 RVA: 0x00018D16 File Offset: 0x00016F16
	public IEnumerable<GClass495> AncestorsAndSelf()
	{
		return this.Method14332(true);
	}

	// Token: 0x06001DA1 RID: 7585 RVA: 0x00018D1F File Offset: 0x00016F1F
	internal IEnumerable<GClass495> Method14332(bool bool_0)
	{
		return new GClass495.GClass508(-2)
		{
			jToken3 = this,
			flag2 = bool_0
		};
	}

	// Token: 0x06001DA2 RID: 7586 RVA: 0x00018D36 File Offset: 0x00016F36
	public IEnumerable<GClass495> AfterSelf()
	{
		return new GClass495.GClass504(-2)
		{
			jToken3 = this
		};
	}

	// Token: 0x06001DA3 RID: 7587 RVA: 0x00018D46 File Offset: 0x00016F46
	public IEnumerable<GClass495> BeforeSelf()
	{
		return new GClass495.GClass507(-2)
		{
			jToken3 = this
		};
	}

	// Token: 0x06001DA4 RID: 7588 RVA: 0x0009A4C8 File Offset: 0x000986C8
	[GAttribute18(2)]
	public virtual T Value<T>([GAttribute17(1)] object object_0)
	{
		GClass495 gclass = this[object_0];
		if (gclass != null)
		{
			return gclass.Method5762<GClass495, T>();
		}
		return default(T);
	}

	// Token: 0x06001DA5 RID: 7589 RVA: 0x00018D56 File Offset: 0x00016F56
	[return: GAttribute17(new byte[]
	{
		0,
		1
	})]
	public virtual GStruct34<GClass495> Children()
	{
		return GStruct34<GClass495>._recoveredType235310041;
	}

	// Token: 0x06001DA6 RID: 7590 RVA: 0x00018D5D File Offset: 0x00016F5D
	[GAttribute18(0)]
	[return: GAttribute17(new byte[]
	{
		0,
		1
	})]
	public GStruct34<T> Children<T>() where T : GClass495
	{
		return new GStruct34<T>(this.Children().OfType<T>());
	}

	// Token: 0x06001DA7 RID: 7591 RVA: 0x00018CBE File Offset: 0x00016EBE
	[GAttribute18(2)]
	[return: GAttribute17(new byte[]
	{
		1,
		2
	})]
	public virtual IEnumerable<T> Values<T>()
	{
		throw new InvalidOperationException("Cannot access child value on {0}.".Method6825(CultureInfo.InvariantCulture, base.GetType()));
	}

	// Token: 0x06001DA8 RID: 7592 RVA: 0x00018D74 File Offset: 0x00016F74
	public void Remove()
	{
		if (this.jContainer3 == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		this.jContainer3.Method14289(this);
	}

	// Token: 0x06001DA9 RID: 7593 RVA: 0x00018D96 File Offset: 0x00016F96
	public void Replace(GClass495 gclass495_0)
	{
		if (this.jContainer3 == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		this.jContainer3.Method7251(this, gclass495_0);
	}

	// Token: 0x06001DAA RID: 7594
	public abstract void WriteTo(GClass92 gclass92_0, params GClass470[] gclass470_0);

	// Token: 0x06001DAB RID: 7595 RVA: 0x00018DB8 File Offset: 0x00016FB8
	public override string ToString()
	{
		return this.ToString((GEnum20)1, Array.Empty<GClass470>());
	}

	// Token: 0x06001DAC RID: 7596 RVA: 0x0009A4F0 File Offset: 0x000986F0
	public string ToString(GEnum20 genum20_0, params GClass470[] gclass470_0)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		string result;
		try
		{
			GClass94 gclass = new GClass94(stringWriter);
			gclass.SetFormatting(genum20_0);
			this.WriteTo(gclass, gclass470_0);
			result = stringWriter.ToString();
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
		return result;
	}

	// Token: 0x06001DAD RID: 7597 RVA: 0x0009A540 File Offset: 0x00098740
	[return: GAttribute17(2)]
	private static GClass501 Method14333(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			throw new ArgumentNullException("#=zUkSU2UA=");
		}
		GClass500 gclass = gclass495_0 as GClass500;
		if (gclass != null)
		{
			gclass495_0 = gclass.Value;
		}
		return gclass495_0 as GClass501;
	}

	// Token: 0x06001DAE RID: 7598 RVA: 0x0009A574 File Offset: 0x00098774
	private static string Method14334(GClass495 gclass495_0)
	{
		GClass228.Method12216(gclass495_0, "token");
		GClass500 gclass = gclass495_0 as GClass500;
		if (gclass != null)
		{
			gclass495_0 = gclass.Value;
		}
		return gclass495_0.Type.ToString();
	}

	// Token: 0x06001DAF RID: 7599 RVA: 0x00018DC6 File Offset: 0x00016FC6
	private static bool Method14335(GClass495 gclass495_0, GEnum49[] genum49_0, bool bool_0)
	{
		return Array.IndexOf<GEnum49>(genum49_0, gclass495_0.Type) != -1 || (bool_0 && (gclass495_0.Type == GEnum49.Null || gclass495_0.Type == GEnum49.Undefined));
	}

	// Token: 0x06001DB0 RID: 7600 RVA: 0x0009A5B4 File Offset: 0x000987B4
	public static explicit operator bool(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10897, false))
		{
			throw new ArgumentException("Can not convert {0} to Boolean.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return Convert.ToBoolean((int)value2);
		}
		return Convert.ToBoolean(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DB1 RID: 7601 RVA: 0x0009A628 File Offset: 0x00098828
	public static explicit operator DateTimeOffset(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10905, false))
		{
			throw new ArgumentException("Can not convert {0} to DateTimeOffset.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is DateTimeOffset)
		{
			return (DateTimeOffset)value;
		}
		string text = gclass.Value as string;
		if (text != null)
		{
			return DateTimeOffset.Parse(text, CultureInfo.InvariantCulture);
		}
		return new DateTimeOffset(Convert.ToDateTime(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DB2 RID: 7602 RVA: 0x0009A6B0 File Offset: 0x000988B0
	[GAttribute18(2)]
	public static explicit operator bool?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10897, true))
		{
			throw new ArgumentException("Can not convert {0} to Boolean.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new bool?(Convert.ToBoolean((int)value2));
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new bool?(Convert.ToBoolean(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DB3 RID: 7603 RVA: 0x0009A74C File Offset: 0x0009894C
	public static explicit operator long(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to Int64.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (long)value2;
		}
		return Convert.ToInt64(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DB4 RID: 7604 RVA: 0x0009A7BC File Offset: 0x000989BC
	[GAttribute18(2)]
	public static explicit operator DateTime?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10905, true))
		{
			throw new ArgumentException("Can not convert {0} to DateTime.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is DateTimeOffset)
		{
			return new DateTime?(((DateTimeOffset)value).DateTime);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new DateTime?(Convert.ToDateTime(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DB5 RID: 7605 RVA: 0x0009A854 File Offset: 0x00098A54
	[GAttribute18(2)]
	public static explicit operator DateTimeOffset?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10905, true))
		{
			throw new ArgumentException("Can not convert {0} to DateTimeOffset.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		if (gclass.Value == null)
		{
			return null;
		}
		object value = gclass.Value;
		if (value is DateTimeOffset)
		{
			return new DateTimeOffset?((DateTimeOffset)value);
		}
		string text = gclass.Value as string;
		if (text != null)
		{
			return new DateTimeOffset?(DateTimeOffset.Parse(text, CultureInfo.InvariantCulture));
		}
		return new DateTimeOffset?(new DateTimeOffset(Convert.ToDateTime(gclass.Value, CultureInfo.InvariantCulture)));
	}

	// Token: 0x06001DB6 RID: 7606 RVA: 0x0009A908 File Offset: 0x00098B08
	[GAttribute18(2)]
	public static explicit operator decimal?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to Decimal.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new decimal?((decimal)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new decimal?(Convert.ToDecimal(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DB7 RID: 7607 RVA: 0x0009A9A0 File Offset: 0x00098BA0
	[GAttribute18(2)]
	public static explicit operator double?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to Double.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new double?((double)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new double?(Convert.ToDouble(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DB8 RID: 7608 RVA: 0x0009AA38 File Offset: 0x00098C38
	[GAttribute18(2)]
	public static explicit operator char?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10904, true))
		{
			throw new ArgumentException("Can not convert {0} to Char.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new char?((char)((ushort)value2));
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new char?(Convert.ToChar(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DB9 RID: 7609 RVA: 0x0009AAD0 File Offset: 0x00098CD0
	public static explicit operator int(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to Int32.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (int)value2;
		}
		return Convert.ToInt32(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DBA RID: 7610 RVA: 0x0009AB40 File Offset: 0x00098D40
	public static explicit operator short(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to Int16.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (short)value2;
		}
		return Convert.ToInt16(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DBB RID: 7611 RVA: 0x0009ABB0 File Offset: 0x00098DB0
	[CLSCompliant(false)]
	public static explicit operator ushort(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to UInt16.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (ushort)value2;
		}
		return Convert.ToUInt16(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DBC RID: 7612 RVA: 0x0009AC20 File Offset: 0x00098E20
	[CLSCompliant(false)]
	public static explicit operator char(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10904, false))
		{
			throw new ArgumentException("Can not convert {0} to Char.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (char)((ushort)value2);
		}
		return Convert.ToChar(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DBD RID: 7613 RVA: 0x0009AC90 File Offset: 0x00098E90
	public static explicit operator byte(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to Byte.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (byte)value2;
		}
		return Convert.ToByte(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DBE RID: 7614 RVA: 0x0009AD00 File Offset: 0x00098F00
	[CLSCompliant(false)]
	public static explicit operator sbyte(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to SByte.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (sbyte)value2;
		}
		return Convert.ToSByte(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DBF RID: 7615 RVA: 0x0009AD70 File Offset: 0x00098F70
	[GAttribute18(2)]
	public static explicit operator int?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to Int32.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new int?((int)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new int?(Convert.ToInt32(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DC0 RID: 7616 RVA: 0x0009AE08 File Offset: 0x00099008
	[GAttribute18(2)]
	public static explicit operator short?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to Int16.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new short?((short)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new short?(Convert.ToInt16(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DC1 RID: 7617 RVA: 0x0009AEA0 File Offset: 0x000990A0
	[GAttribute18(2)]
	[CLSCompliant(false)]
	public static explicit operator ushort?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to UInt16.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new ushort?((ushort)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new ushort?(Convert.ToUInt16(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DC2 RID: 7618 RVA: 0x0009AF38 File Offset: 0x00099138
	[GAttribute18(2)]
	public static explicit operator byte?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to Byte.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new byte?((byte)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new byte?(Convert.ToByte(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DC3 RID: 7619 RVA: 0x0009AFD0 File Offset: 0x000991D0
	[GAttribute18(2)]
	[CLSCompliant(false)]
	public static explicit operator sbyte?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to SByte.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new sbyte?((sbyte)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new sbyte?(Convert.ToSByte(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DC4 RID: 7620 RVA: 0x0009B068 File Offset: 0x00099268
	public static explicit operator DateTime(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10905, false))
		{
			throw new ArgumentException("Can not convert {0} to DateTime.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is DateTimeOffset)
		{
			return ((DateTimeOffset)value).DateTime;
		}
		return Convert.ToDateTime(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DC5 RID: 7621 RVA: 0x0009B0D8 File Offset: 0x000992D8
	[GAttribute18(2)]
	public static explicit operator long?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to Int64.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new long?((long)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new long?(Convert.ToInt64(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DC6 RID: 7622 RVA: 0x0009B170 File Offset: 0x00099370
	[GAttribute18(2)]
	public static explicit operator float?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to Single.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new float?((float)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new float?(Convert.ToSingle(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DC7 RID: 7623 RVA: 0x0009B208 File Offset: 0x00099408
	public static explicit operator decimal(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to Decimal.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (decimal)value2;
		}
		return Convert.ToDecimal(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DC8 RID: 7624 RVA: 0x0009B278 File Offset: 0x00099478
	[GAttribute18(2)]
	[CLSCompliant(false)]
	public static explicit operator uint?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to UInt32.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new uint?((uint)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new uint?(Convert.ToUInt32(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DC9 RID: 7625 RVA: 0x0009B310 File Offset: 0x00099510
	[CLSCompliant(false)]
	[GAttribute18(2)]
	public static explicit operator ulong?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, true))
		{
			throw new ArgumentException("Can not convert {0} to UInt64.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return new ulong?((ulong)value2);
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new ulong?(Convert.ToUInt64(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x0009B3A8 File Offset: 0x000995A8
	public static explicit operator double(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to Double.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (double)value2;
		}
		return Convert.ToDouble(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DCB RID: 7627 RVA: 0x0009B418 File Offset: 0x00099618
	public static explicit operator float(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to Single.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (float)value2;
		}
		return Convert.ToSingle(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DCC RID: 7628 RVA: 0x0009B488 File Offset: 0x00099688
	[GAttribute18(2)]
	public static explicit operator string(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10900, true))
		{
			throw new ArgumentException("Can not convert {0} to String.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		if (gclass.Value == null)
		{
			return null;
		}
		byte[] array = gclass.Value as byte[];
		if (array != null)
		{
			return Convert.ToBase64String(array);
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			return ((BigInteger)value).ToString(CultureInfo.InvariantCulture);
		}
		return Convert.ToString(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DCD RID: 7629 RVA: 0x0009B520 File Offset: 0x00099720
	[CLSCompliant(false)]
	public static explicit operator uint(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to UInt32.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (uint)value2;
		}
		return Convert.ToUInt32(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DCE RID: 7630 RVA: 0x0009B590 File Offset: 0x00099790
	[CLSCompliant(false)]
	public static explicit operator ulong(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10898, false))
		{
			throw new ArgumentException("Can not convert {0} to UInt64.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			BigInteger value2 = (BigInteger)value;
			return (ulong)value2;
		}
		return Convert.ToUInt64(gclass.Value, CultureInfo.InvariantCulture);
	}

	// Token: 0x06001DCF RID: 7631 RVA: 0x0009B600 File Offset: 0x00099800
	[GAttribute18(2)]
	public static explicit operator byte[](GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10906, false))
		{
			throw new ArgumentException("Can not convert {0} to byte array.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		if (gclass.Value is string)
		{
			return Convert.FromBase64String(Convert.ToString(gclass.Value, CultureInfo.InvariantCulture));
		}
		object value = gclass.Value;
		if (value is BigInteger)
		{
			return ((BigInteger)value).ToByteArray();
		}
		byte[] array = gclass.Value as byte[];
		if (array == null)
		{
			throw new ArgumentException("Can not convert {0} to byte array.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		return array;
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x0009B6B4 File Offset: 0x000998B4
	public static explicit operator Guid(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10901, false))
		{
			throw new ArgumentException("Can not convert {0} to Guid.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		byte[] array = gclass.Value as byte[];
		if (array != null)
		{
			return new Guid(array);
		}
		object value = gclass.Value;
		if (value is Guid)
		{
			return (Guid)value;
		}
		return new Guid(Convert.ToString(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DD1 RID: 7633 RVA: 0x0009B738 File Offset: 0x00099938
	[GAttribute18(2)]
	public static explicit operator Guid?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10901, true))
		{
			throw new ArgumentException("Can not convert {0} to Guid.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		if (gclass.Value == null)
		{
			return null;
		}
		byte[] array = gclass.Value as byte[];
		if (array != null)
		{
			return new Guid?(new Guid(array));
		}
		object value = gclass.Value;
		Guid value2;
		if (value is Guid)
		{
			Guid guid = (Guid)value;
			value2 = guid;
		}
		else
		{
			value2 = new Guid(Convert.ToString(gclass.Value, CultureInfo.InvariantCulture));
		}
		return new Guid?(value2);
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x0009B7EC File Offset: 0x000999EC
	public static explicit operator TimeSpan(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10902, false))
		{
			throw new ArgumentException("Can not convert {0} to TimeSpan.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		object value = gclass.Value;
		if (value is TimeSpan)
		{
			return (TimeSpan)value;
		}
		return GClass111.Method1494(Convert.ToString(gclass.Value, CultureInfo.InvariantCulture));
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x0009B858 File Offset: 0x00099A58
	[GAttribute18(2)]
	public static explicit operator TimeSpan?(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10902, true))
		{
			throw new ArgumentException("Can not convert {0} to TimeSpan.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		if (gclass.Value == null)
		{
			return null;
		}
		object value = gclass.Value;
		TimeSpan value2;
		if (value is TimeSpan)
		{
			TimeSpan timeSpan = (TimeSpan)value;
			value2 = timeSpan;
		}
		else
		{
			value2 = GClass111.Method1494(Convert.ToString(gclass.Value, CultureInfo.InvariantCulture));
		}
		return new TimeSpan?(value2);
	}

	// Token: 0x06001DD4 RID: 7636 RVA: 0x0009B8EC File Offset: 0x00099AEC
	[GAttribute18(2)]
	public static explicit operator Uri(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return null;
		}
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10903, true))
		{
			throw new ArgumentException("Can not convert {0} to Uri.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		if (gclass.Value == null)
		{
			return null;
		}
		Uri uri = gclass.Value as Uri;
		if (uri == null)
		{
			return new Uri(Convert.ToString(gclass.Value, CultureInfo.InvariantCulture));
		}
		return uri;
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x0009B964 File Offset: 0x00099B64
	private static BigInteger Method14336(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10899, false))
		{
			throw new ArgumentException("Can not convert {0} to BigInteger.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		return GClass111.Method1496(gclass.Value);
	}

	// Token: 0x06001DD6 RID: 7638 RVA: 0x0009B9B0 File Offset: 0x00099BB0
	private static BigInteger? Method14337(GClass495 gclass495_0)
	{
		GClass501 gclass = GClass495.Method14333(gclass495_0);
		if (gclass == null || !GClass495.Method14335(gclass, GClass495._recoveredType1971Array10899, true))
		{
			throw new ArgumentException("Can not convert {0} to BigInteger.".Method6825(CultureInfo.InvariantCulture, GClass495.Method14334(gclass495_0)));
		}
		if (gclass.Value == null)
		{
			return null;
		}
		return new BigInteger?(GClass111.Method1496(gclass.Value));
	}

	// Token: 0x06001DD7 RID: 7639 RVA: 0x00018DF4 File Offset: 0x00016FF4
	public static implicit operator GClass495(bool bool_0)
	{
		return new GClass501(bool_0);
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x00018DFC File Offset: 0x00016FFC
	public static implicit operator GClass495(DateTimeOffset dateTimeOffset_0)
	{
		return new GClass501(dateTimeOffset_0);
	}

	// Token: 0x06001DD9 RID: 7641 RVA: 0x00018E04 File Offset: 0x00017004
	public static implicit operator GClass495(byte byte_0)
	{
		return new GClass501((long)((ulong)byte_0));
	}

	// Token: 0x06001DDA RID: 7642 RVA: 0x00018E0D File Offset: 0x0001700D
	public static implicit operator GClass495(byte? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DDB RID: 7643 RVA: 0x00018E1A File Offset: 0x0001701A
	[CLSCompliant(false)]
	public static implicit operator GClass495(sbyte sbyte_0)
	{
		return new GClass501((long)sbyte_0);
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x00018E23 File Offset: 0x00017023
	[CLSCompliant(false)]
	public static implicit operator GClass495(sbyte? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x00018E30 File Offset: 0x00017030
	public static implicit operator GClass495(bool? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x00018E3D File Offset: 0x0001703D
	public static implicit operator GClass495(long long_0)
	{
		return new GClass501(long_0);
	}

	// Token: 0x06001DDF RID: 7647 RVA: 0x00018E45 File Offset: 0x00017045
	public static implicit operator GClass495(DateTime? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DE0 RID: 7648 RVA: 0x00018E52 File Offset: 0x00017052
	public static implicit operator GClass495(DateTimeOffset? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DE1 RID: 7649 RVA: 0x00018E5F File Offset: 0x0001705F
	public static implicit operator GClass495(decimal? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x00018E6C File Offset: 0x0001706C
	public static implicit operator GClass495(double? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x00018E1A File Offset: 0x0001701A
	[CLSCompliant(false)]
	public static implicit operator GClass495(short short_0)
	{
		return new GClass501((long)short_0);
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x00018E04 File Offset: 0x00017004
	[CLSCompliant(false)]
	public static implicit operator GClass495(ushort ushort_0)
	{
		return new GClass501((long)((ulong)ushort_0));
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x00018E1A File Offset: 0x0001701A
	public static implicit operator GClass495(int int_0)
	{
		return new GClass501((long)int_0);
	}

	// Token: 0x06001DE6 RID: 7654 RVA: 0x00018E79 File Offset: 0x00017079
	public static implicit operator GClass495(int? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DE7 RID: 7655 RVA: 0x00018E86 File Offset: 0x00017086
	public static implicit operator GClass495(DateTime dateTime_0)
	{
		return new GClass501(dateTime_0);
	}

	// Token: 0x06001DE8 RID: 7656 RVA: 0x00018E8E File Offset: 0x0001708E
	public static implicit operator GClass495(long? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DE9 RID: 7657 RVA: 0x00018E9B File Offset: 0x0001709B
	public static implicit operator GClass495(float? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DEA RID: 7658 RVA: 0x00018EA8 File Offset: 0x000170A8
	public static implicit operator GClass495(decimal decimal_0)
	{
		return new GClass501(decimal_0);
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x00018EB0 File Offset: 0x000170B0
	[CLSCompliant(false)]
	public static implicit operator GClass495(short? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x00018EBD File Offset: 0x000170BD
	[CLSCompliant(false)]
	public static implicit operator GClass495(ushort? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x00018ECA File Offset: 0x000170CA
	[CLSCompliant(false)]
	public static implicit operator GClass495(uint? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x00018ED7 File Offset: 0x000170D7
	[CLSCompliant(false)]
	public static implicit operator GClass495(ulong? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x00018EE4 File Offset: 0x000170E4
	public static implicit operator GClass495(double double_0)
	{
		return new GClass501(double_0);
	}

	// Token: 0x06001DF0 RID: 7664 RVA: 0x00018EEC File Offset: 0x000170EC
	public static implicit operator GClass495(float float_0)
	{
		return new GClass501(float_0);
	}

	// Token: 0x06001DF1 RID: 7665 RVA: 0x00018EF4 File Offset: 0x000170F4
	public static implicit operator GClass495([GAttribute17(2)] string string_0)
	{
		return new GClass501(string_0);
	}

	// Token: 0x06001DF2 RID: 7666 RVA: 0x00018E04 File Offset: 0x00017004
	[CLSCompliant(false)]
	public static implicit operator GClass495(uint uint_0)
	{
		return new GClass501((long)((ulong)uint_0));
	}

	// Token: 0x06001DF3 RID: 7667 RVA: 0x00018EFC File Offset: 0x000170FC
	[CLSCompliant(false)]
	public static implicit operator GClass495(ulong ulong_0)
	{
		return new GClass501(ulong_0);
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x00018F04 File Offset: 0x00017104
	public static implicit operator GClass495(byte[] byte_0)
	{
		return new GClass501(byte_0);
	}

	// Token: 0x06001DF5 RID: 7669 RVA: 0x00018F0C File Offset: 0x0001710C
	public static implicit operator GClass495([GAttribute17(2)] Uri uri_0)
	{
		return new GClass501(uri_0);
	}

	// Token: 0x06001DF6 RID: 7670 RVA: 0x00018F14 File Offset: 0x00017114
	public static implicit operator GClass495(TimeSpan timeSpan_0)
	{
		return new GClass501(timeSpan_0);
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x00018F1C File Offset: 0x0001711C
	public static implicit operator GClass495(TimeSpan? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x00018F29 File Offset: 0x00017129
	public static implicit operator GClass495(Guid guid_0)
	{
		return new GClass501(guid_0);
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x00018F31 File Offset: 0x00017131
	public static implicit operator GClass495(Guid? nullable_0)
	{
		return new GClass501(nullable_0);
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x00018F3E File Offset: 0x0001713E
	private IEnumerator Method14338()
	{
		return ((IEnumerable<GClass495>)this).GetEnumerator();
	}

	// Token: 0x06001DFB RID: 7675 RVA: 0x00018F46 File Offset: 0x00017146
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.Method14338();
	}

	// Token: 0x06001DFC RID: 7676 RVA: 0x0004DC14 File Offset: 0x0004BE14
	private IEnumerator<GClass495> Method14339()
	{
		return this.Children().GetEnumerator();
	}

	// Token: 0x06001DFD RID: 7677 RVA: 0x00018F4E File Offset: 0x0001714E
	IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
	{
		return this.Method14339();
	}

	// Token: 0x06001DFE RID: 7678
	internal abstract int Method14364();

	// Token: 0x06001DFF RID: 7679 RVA: 0x00018F56 File Offset: 0x00017156
	private GInterface6<GClass495> Method14341(object object_0)
	{
		return this[object_0];
	}

	// Token: 0x17000207 RID: 519
	GInterface6<GClass495> GInterface6<GClass495>.this[object object_0]
	{
		get
		{
			return this.Method14341(object_0);
		}
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x00018F68 File Offset: 0x00017168
	public GClass86 CreateReader()
	{
		return new GClass89(this);
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x0009BA14 File Offset: 0x00099C14
	internal static GClass495 Method14342(object object_0, GClass102 gclass102_0)
	{
		GClass228.Method12216(object_0, "o");
		GClass228.Method12216(gclass102_0, "jsonSerializer");
		GClass95 gclass = new GClass95();
		GClass495 result;
		try
		{
			gclass102_0.Method3848(gclass, object_0);
			result = gclass.Method11875();
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		return result;
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x00018F70 File Offset: 0x00017170
	public static GClass495 FromObject(object object_0)
	{
		return GClass495.Method14342(object_0, GClass102.Method3835());
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x00018F7D File Offset: 0x0001717D
	public static GClass495 FromObject(object object_0, GClass102 gclass102_0)
	{
		return GClass495.Method14342(object_0, gclass102_0);
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x00018F86 File Offset: 0x00017186
	[GAttribute18(2)]
	public T ToObject<T>()
	{
		return (T)((object)this.ToObject(typeof(T)));
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x0009BA68 File Offset: 0x00099C68
	[return: GAttribute17(2)]
	public object ToObject(Type type_0)
	{
		if (GClass67.DefaultSettings == null)
		{
			bool flag;
			GEnum50 genum = GClass111.Method1490(type_0, out flag);
			if (flag)
			{
				if (this.Type == GEnum49.String)
				{
					object result;
					try
					{
						result = this.ToObject(type_0, GClass102.Method3835());
					}
					catch (Exception innerException)
					{
						Type type = type_0.Method6709() ? type_0 : Nullable.GetUnderlyingType(type_0);
						throw new ArgumentException("Could not convert '{0}' to {1}.".Method6825(CultureInfo.InvariantCulture, (string)this, type.Name), innerException);
					}
					return result;
				}
				if (this.Type == GEnum49.Integer)
				{
					return Enum.ToObject(type_0.Method6709() ? type_0 : Nullable.GetUnderlyingType(type_0), ((GClass501)this).Value);
				}
			}
			switch (genum)
			{
			case GEnum50.Char:
				return (char)this;
			case GEnum50.CharNullable:
				return (char?)this;
			case GEnum50.Boolean:
				return (bool)this;
			case GEnum50.BooleanNullable:
				return (bool?)this;
			case GEnum50.SByte:
				return (sbyte)this;
			case GEnum50.SByteNullable:
				return (sbyte?)this;
			case GEnum50.Int16:
				return (short)this;
			case GEnum50.Int16Nullable:
				return (short?)this;
			case GEnum50.UInt16:
				return (ushort)this;
			case GEnum50.UInt16Nullable:
				return (ushort?)this;
			case GEnum50.Int32:
				return (int)this;
			case GEnum50.Int32Nullable:
				return (int?)this;
			case GEnum50.Byte:
				return (byte)this;
			case GEnum50.ByteNullable:
				return (byte?)this;
			case GEnum50.UInt32:
				return (uint)this;
			case GEnum50.UInt32Nullable:
				return (uint?)this;
			case GEnum50.Int64:
				return (long)this;
			case GEnum50.Int64Nullable:
				return (long?)this;
			case GEnum50.UInt64:
				return (ulong)this;
			case GEnum50.UInt64Nullable:
				return (ulong?)this;
			case GEnum50.Single:
				return (float)this;
			case GEnum50.SingleNullable:
				return (float?)this;
			case GEnum50.Double:
				return (double)this;
			case GEnum50.DoubleNullable:
				return (double?)this;
			case GEnum50.DateTime:
				return (DateTime)this;
			case GEnum50.DateTimeNullable:
				return (DateTime?)this;
			case GEnum50.DateTimeOffset:
				return (DateTimeOffset)this;
			case GEnum50.DateTimeOffsetNullable:
				return (DateTimeOffset?)this;
			case GEnum50.Decimal:
				return (decimal)this;
			case GEnum50.DecimalNullable:
				return (decimal?)this;
			case GEnum50.Guid:
				return (Guid)this;
			case GEnum50.GuidNullable:
				return (Guid?)this;
			case GEnum50.TimeSpan:
				return (TimeSpan)this;
			case GEnum50.TimeSpanNullable:
				return (TimeSpan?)this;
			case GEnum50.BigInteger:
				return GClass495.Method14336(this);
			case GEnum50.BigIntegerNullable:
				return GClass495.Method14337(this);
			case GEnum50.Uri:
				return (Uri)this;
			case GEnum50.String:
				return (string)this;
			}
		}
		return this.ToObject(type_0, GClass102.Method3835());
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x00018F9D File Offset: 0x0001719D
	[GAttribute18(2)]
	public T ToObject<T>([GAttribute17(1)] GClass102 gclass102_0)
	{
		return (T)((object)this.ToObject(typeof(T), gclass102_0));
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x0009BD88 File Offset: 0x00099F88
	[GAttribute18(2)]
	public object ToObject(Type type_0, [GAttribute17(1)] GClass102 gclass102_0)
	{
		GClass228.Method12216(gclass102_0, "jsonSerializer");
		GClass89 gclass = new GClass89(this);
		object result;
		try
		{
			GClass103 gclass2 = gclass102_0 as GClass103;
			if (gclass2 != null)
			{
				CultureInfo cultureInfo;
				GEnum16? genum;
				GEnum15? genum2;
				GEnum19? genum3;
				int? num;
				string text;
				gclass2.jsonSerializer.Method3846(gclass, out cultureInfo, out genum, out genum2, out genum3, out num, out text);
			}
			result = gclass102_0.Method3841(gclass, type_0);
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		return result;
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x00018FB5 File Offset: 0x000171B5
	public static GClass495 ReadFrom(GClass86 gclass86_0)
	{
		return GClass495.ReadFrom(gclass86_0, null);
	}

	// Token: 0x06001E0A RID: 7690 RVA: 0x0009BDF0 File Offset: 0x00099FF0
	public static GClass495 ReadFrom(GClass86 gclass86_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		GClass228.Method12216(gclass86_0, "reader");
		if (!((gclass86_0.GetTokenType() == GEnum108.None) ? ((gclass168_0 == null || gclass168_0.GetRecoveredType15785743_7441() != (GEnum42)0) ? gclass86_0.Read() : gclass86_0.Method2846()) : (gclass86_0.GetTokenType() != GEnum108.Comment || gclass168_0 == null || gclass168_0.GetRecoveredType15785743_7441() != (GEnum42)0 || gclass86_0.Method2846())))
		{
			throw GException2.Method12886(gclass86_0, "Error reading JToken from JsonReader.");
		}
		GInterface5 ginterface5_ = gclass86_0 as GInterface5;
		switch (gclass86_0.GetTokenType())
		{
		case GEnum108.StartObject:
			return GClass499.Load(gclass86_0, gclass168_0);
		case GEnum108.StartArray:
			return GClass497.Method1939(gclass86_0, gclass168_0);
		case GEnum108.StartConstructor:
			return GClass498.Method1287(gclass86_0, gclass168_0);
		case GEnum108.PropertyName:
			return GClass500.Load(gclass86_0, gclass168_0);
		case GEnum108.Comment:
		{
			GClass501 gclass = GClass501.CreateComment(gclass86_0.GetValue().ToString());
			gclass.Method14343(ginterface5_, gclass168_0);
			return gclass;
		}
		case GEnum108.Integer:
		case GEnum108.Float:
		case GEnum108.String:
		case GEnum108.Boolean:
		case GEnum108.Date:
		case GEnum108.Bytes:
		{
			GClass501 gclass2 = new GClass501(gclass86_0.GetValue());
			gclass2.Method14343(ginterface5_, gclass168_0);
			return gclass2;
		}
		case GEnum108.Null:
		{
			GClass501 gclass3 = GClass501.CreateNull();
			gclass3.Method14343(ginterface5_, gclass168_0);
			return gclass3;
		}
		case GEnum108.Undefined:
		{
			GClass501 gclass4 = GClass501.CreateUndefined();
			gclass4.Method14343(ginterface5_, gclass168_0);
			return gclass4;
		}
		}
		throw GException2.Method12886(gclass86_0, "Error reading JToken from JsonReader. Unexpected token: {0}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
	}

	// Token: 0x06001E0B RID: 7691 RVA: 0x00018FBE File Offset: 0x000171BE
	public static GClass495 Parse(string string_0)
	{
		return GClass495.Parse(string_0, null);
	}

	// Token: 0x06001E0C RID: 7692 RVA: 0x0009BF3C File Offset: 0x0009A13C
	public static GClass495 Parse(string string_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		GClass86 gclass = new GClass88(new StringReader(string_0));
		GClass495 result;
		try
		{
			GClass495 gclass2 = GClass495.Load(gclass, gclass168_0);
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

	// Token: 0x06001E0D RID: 7693 RVA: 0x00018FC7 File Offset: 0x000171C7
	public static GClass495 Load(GClass86 gclass86_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		return GClass495.ReadFrom(gclass86_0, gclass168_0);
	}

	// Token: 0x06001E0E RID: 7694 RVA: 0x00018FD0 File Offset: 0x000171D0
	public static GClass495 Load(GClass86 gclass86_0)
	{
		return GClass495.Load(gclass86_0, null);
	}

	// Token: 0x06001E0F RID: 7695 RVA: 0x00018FD9 File Offset: 0x000171D9
	[GAttribute18(2)]
	internal void Method14343(GInterface5 ginterface5_0, GClass168 gclass168_0)
	{
		if ((gclass168_0 == null || gclass168_0.GetRecoveredType20645744_7443() == (GEnum51)1) && ginterface5_0 != null && ginterface5_0.HasLineInfo())
		{
			this.Method14343(ginterface5_0.GetLineNumber(), ginterface5_0.GetLinePosition());
		}
	}

	// Token: 0x06001E10 RID: 7696 RVA: 0x00019004 File Offset: 0x00017204
	internal void Method14343(int int_0, int int_1)
	{
		this.AddAnnotation(new GClass495.GClass506(int_0, int_1));
	}

	// Token: 0x06001E11 RID: 7697 RVA: 0x00019013 File Offset: 0x00017213
	private bool Method14345()
	{
		return this.Annotation<GClass495.GClass506>() != null;
	}

	// Token: 0x06001E12 RID: 7698 RVA: 0x0001901E File Offset: 0x0001721E
	bool GInterface5.HasLineInfo()
	{
		return this.Method14345();
	}

	// Token: 0x06001E13 RID: 7699 RVA: 0x00019026 File Offset: 0x00017226
	private int Method14347()
	{
		GClass495.GClass506 gclass = this.Annotation<GClass495.GClass506>();
		if (gclass == null)
		{
			return 0;
		}
		return gclass.number3;
	}

	// Token: 0x06001E14 RID: 7700 RVA: 0x00019039 File Offset: 0x00017239
	int GInterface5.GetLineNumber()
	{
		return this.Method14347();
	}

	// Token: 0x06001E15 RID: 7701 RVA: 0x00019041 File Offset: 0x00017241
	private int Method14349()
	{
		GClass495.GClass506 gclass = this.Annotation<GClass495.GClass506>();
		if (gclass == null)
		{
			return 0;
		}
		return gclass.number4;
	}

	// Token: 0x06001E16 RID: 7702 RVA: 0x00019054 File Offset: 0x00017254
	int GInterface5.GetLinePosition()
	{
		return this.Method14349();
	}

	// Token: 0x06001E17 RID: 7703 RVA: 0x0001905C File Offset: 0x0001725C
	[return: GAttribute17(2)]
	public GClass495 SelectToken(string string_0)
	{
		return this.SelectToken(string_0, null);
	}

	// Token: 0x06001E18 RID: 7704 RVA: 0x0009BF84 File Offset: 0x0009A184
	[return: GAttribute17(2)]
	public GClass495 SelectToken(string string_0, bool bool_0)
	{
		object obj;
		if (!bool_0)
		{
			obj = null;
		}
		else
		{
			obj = new GClass166();
			((GClass166)obj).SetFlag5433_6847(true);
		}
		GClass166 gclass166_ = (GClass166)obj;
		return this.SelectToken(string_0, gclass166_);
	}

	// Token: 0x06001E19 RID: 7705 RVA: 0x0009BFBC File Offset: 0x0009A1BC
	[GAttribute18(2)]
	public GClass495 SelectToken([GAttribute17(1)] string string_0, GClass166 gclass166_0)
	{
		GClass98 gclass = new GClass98(string_0);
		GClass495 gclass2 = null;
		foreach (GClass495 gclass3 in gclass.Method12272(this, this, gclass166_0))
		{
			if (gclass2 != null)
			{
				throw new GException0("Path returned multiple tokens.");
			}
			gclass2 = gclass3;
		}
		return gclass2;
	}

	// Token: 0x06001E1A RID: 7706 RVA: 0x00019066 File Offset: 0x00017266
	public IEnumerable<GClass495> SelectTokens(string string_0)
	{
		return this.SelectTokens(string_0, null);
	}

	// Token: 0x06001E1B RID: 7707 RVA: 0x0009C020 File Offset: 0x0009A220
	public IEnumerable<GClass495> SelectTokens(string string_0, bool bool_0)
	{
		object obj;
		if (!bool_0)
		{
			obj = null;
		}
		else
		{
			obj = new GClass166();
			((GClass166)obj).SetFlag5433_6847(true);
		}
		GClass166 gclass166_ = (GClass166)obj;
		return this.SelectTokens(string_0, gclass166_);
	}

	// Token: 0x06001E1C RID: 7708 RVA: 0x00019070 File Offset: 0x00017270
	public IEnumerable<GClass495> SelectTokens(string string_0, [GAttribute17(2)] GClass166 gclass166_0)
	{
		return new GClass98(string_0).Method12272(this, this, gclass166_0);
	}

	// Token: 0x06001E1D RID: 7709 RVA: 0x00019080 File Offset: 0x00017280
	protected virtual DynamicMetaObject GetMetaObject(Expression expression_0)
	{
		return new GClass183<GClass495>(expression_0, this, new GClass179<GClass495>());
	}

	// Token: 0x06001E1E RID: 7710 RVA: 0x0001908E File Offset: 0x0001728E
	private DynamicMetaObject Method14351(Expression expression_0)
	{
		return this.GetMetaObject(expression_0);
	}

	// Token: 0x06001E1F RID: 7711 RVA: 0x00019097 File Offset: 0x00017297
	DynamicMetaObject IDynamicMetaObjectProvider.GetMetaObject(Expression parameter)
	{
		return this.Method14351(parameter);
	}

	// Token: 0x06001E20 RID: 7712 RVA: 0x000190A0 File Offset: 0x000172A0
	private object Method14352()
	{
		return this.DeepClone();
	}

	// Token: 0x06001E21 RID: 7713 RVA: 0x000190A8 File Offset: 0x000172A8
	object ICloneable.Clone()
	{
		return this.Method14352();
	}

	// Token: 0x06001E22 RID: 7714 RVA: 0x000190B0 File Offset: 0x000172B0
	public GClass495 DeepClone()
	{
		return this.Method14299(null);
	}

	// Token: 0x06001E23 RID: 7715 RVA: 0x000190B9 File Offset: 0x000172B9
	public GClass495 DeepClone(GClass150 gclass150_0)
	{
		return this.Method14299(gclass150_0);
	}

	// Token: 0x06001E24 RID: 7716 RVA: 0x0009C058 File Offset: 0x0009A258
	public void AddAnnotation(object object_0)
	{
		if (object_0 == null)
		{
			throw new ArgumentNullException("annotation");
		}
		if (this.value7 == null)
		{
			object[] array;
			if (object_0 is object[])
			{
				(array = new object[1])[0] = object_0;
			}
			else
			{
				array = object_0;
			}
			this.value7 = array;
			return;
		}
		object[] array2 = this.value7 as object[];
		if (array2 == null)
		{
			this.value7 = new object[]
			{
				this.value7,
				object_0
			};
			return;
		}
		int num = 0;
		while (num < array2.Length && array2[num] != null)
		{
			num++;
		}
		if (num == array2.Length)
		{
			Array.Resize<object>(ref array2, num * 2);
			this.value7 = array2;
		}
		array2[num] = object_0;
	}

	// Token: 0x06001E25 RID: 7717 RVA: 0x0009C0F0 File Offset: 0x0009A2F0
	[return: GAttribute17(2)]
	public T Annotation<T>() where T : class
	{
		if (this.value7 != null)
		{
			object[] array = this.value7 as object[];
			if (array == null)
			{
				return this.value7 as T;
			}
			foreach (object obj in array)
			{
				if (obj == null)
				{
					break;
				}
				T t = obj as T;
				if (t != null)
				{
					return t;
				}
			}
		}
		return default(T);
	}

	// Token: 0x06001E26 RID: 7718 RVA: 0x0009C164 File Offset: 0x0009A364
	[return: GAttribute17(2)]
	public object Annotation(Type type_0)
	{
		if (type_0 == null)
		{
			throw new ArgumentNullException("type");
		}
		if (this.value7 != null)
		{
			object[] array = this.value7 as object[];
			if (array == null)
			{
				if (type_0.IsInstanceOfType(this.value7))
				{
					return this.value7;
				}
			}
			else
			{
				foreach (object obj in array)
				{
					if (obj == null)
					{
						break;
					}
					if (type_0.IsInstanceOfType(obj))
					{
						return obj;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06001E27 RID: 7719 RVA: 0x000190C2 File Offset: 0x000172C2
	public IEnumerable<T> Annotations<T>() where T : class
	{
		return new GClass495.GClass505<T>(-2)
		{
			_jToken10875 = this
		};
	}

	// Token: 0x06001E28 RID: 7720 RVA: 0x000190D2 File Offset: 0x000172D2
	public IEnumerable<object> Annotations(Type type_0)
	{
		return new GClass495.GClass503(-2)
		{
			jToken2 = this,
			type2 = type_0
		};
	}

	// Token: 0x06001E29 RID: 7721 RVA: 0x0009C1D8 File Offset: 0x0009A3D8
	public void RemoveAnnotations<T>() where T : class
	{
		if (this.value7 == null)
		{
			return;
		}
		object[] array = this.value7 as object[];
		if (array == null)
		{
			if (this.value7 is T)
			{
				this.value7 = null;
			}
			return;
		}
		int i = 0;
		int j = 0;
		while (i < array.Length)
		{
			object obj = array[i];
			if (obj == null)
			{
				break;
			}
			if (!(obj is T))
			{
				array[j++] = obj;
			}
			i++;
		}
		if (j != 0)
		{
			while (j < i)
			{
				array[j++] = null;
			}
			return;
		}
		this.value7 = null;
	}

	// Token: 0x06001E2A RID: 7722 RVA: 0x0009C254 File Offset: 0x0009A454
	public void RemoveAnnotations(Type type_0)
	{
		if (type_0 == null)
		{
			throw new ArgumentNullException("type");
		}
		if (this.value7 == null)
		{
			return;
		}
		object[] array = this.value7 as object[];
		if (array == null)
		{
			if (type_0.IsInstanceOfType(this.value7))
			{
				this.value7 = null;
			}
			return;
		}
		int i = 0;
		int j = 0;
		while (i < array.Length)
		{
			object obj = array[i];
			if (obj == null)
			{
				break;
			}
			if (!type_0.IsInstanceOfType(obj))
			{
				array[j++] = obj;
			}
			i++;
		}
		if (j != 0)
		{
			while (j < i)
			{
				array[j++] = null;
			}
			return;
		}
		this.value7 = null;
	}

	// Token: 0x06001E2B RID: 7723 RVA: 0x0009C2E4 File Offset: 0x0009A4E4
	internal void Method14353(GClass495 gclass495_0, GClass495 gclass495_1)
	{
		object[] array = gclass495_1.value7 as object[];
		if (array != null)
		{
			gclass495_0.value7 = array.ToArray<object>();
			return;
		}
		gclass495_0.value7 = gclass495_1.value7;
	}

	// Token: 0x04000EA9 RID: 3753
	[GAttribute17(2)]
	private static GClass236 _recoveredType234810892;

	// Token: 0x04000EAA RID: 3754
	[GAttribute17(2)]
	private GClass496 jContainer3;

	// Token: 0x04000EAB RID: 3755
	[GAttribute17(2)]
	private GClass495 jToken5;

	// Token: 0x04000EAC RID: 3756
	[GAttribute17(2)]
	private GClass495 jToken6;

	// Token: 0x04000EAD RID: 3757
	[GAttribute17(2)]
	private object value7;

	// Token: 0x04000EAE RID: 3758
	private static readonly GEnum49[] _recoveredType1971Array10897 = new GEnum49[]
	{
		GEnum49.Integer,
		GEnum49.Float,
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw,
		GEnum49.Boolean
	};

	// Token: 0x04000EAF RID: 3759
	private static readonly GEnum49[] _recoveredType1971Array10898 = new GEnum49[]
	{
		GEnum49.Integer,
		GEnum49.Float,
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw,
		GEnum49.Boolean
	};

	// Token: 0x04000EB0 RID: 3760
	private static readonly GEnum49[] _recoveredType1971Array10899 = new GEnum49[]
	{
		GEnum49.Integer,
		GEnum49.Float,
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw,
		GEnum49.Boolean,
		GEnum49.Bytes
	};

	// Token: 0x04000EB1 RID: 3761
	private static readonly GEnum49[] _recoveredType1971Array10900 = new GEnum49[]
	{
		GEnum49.Date,
		GEnum49.Integer,
		GEnum49.Float,
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw,
		GEnum49.Boolean,
		GEnum49.Bytes,
		GEnum49.Guid,
		GEnum49.TimeSpan,
		GEnum49.Uri
	};

	// Token: 0x04000EB2 RID: 3762
	private static readonly GEnum49[] _recoveredType1971Array10901 = new GEnum49[]
	{
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw,
		GEnum49.Guid,
		GEnum49.Bytes
	};

	// Token: 0x04000EB3 RID: 3763
	private static readonly GEnum49[] _recoveredType1971Array10902 = new GEnum49[]
	{
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw,
		GEnum49.TimeSpan
	};

	// Token: 0x04000EB4 RID: 3764
	private static readonly GEnum49[] _recoveredType1971Array10903 = new GEnum49[]
	{
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw,
		GEnum49.Uri
	};

	// Token: 0x04000EB5 RID: 3765
	private static readonly GEnum49[] _recoveredType1971Array10904 = new GEnum49[]
	{
		GEnum49.Integer,
		GEnum49.Float,
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw
	};

	// Token: 0x04000EB6 RID: 3766
	private static readonly GEnum49[] _recoveredType1971Array10905 = new GEnum49[]
	{
		GEnum49.Date,
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw
	};

	// Token: 0x04000EB7 RID: 3767
	private static readonly GEnum49[] _recoveredType1971Array10906 = new GEnum49[]
	{
		GEnum49.Bytes,
		GEnum49.String,
		GEnum49.Comment,
		GEnum49.Raw,
		GEnum49.Integer
	};

	// Token: 0x020003BB RID: 955
	public sealed class GClass503 : IDisposable, IEnumerable, IEnumerator, IEnumerable<object>, IEnumerator<object>
	{
		// Token: 0x06001E2D RID: 7725 RVA: 0x000190E9 File Offset: 0x000172E9
		[DebuggerHidden]
		public GClass503(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void Method14300()
		{
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x00019108 File Offset: 0x00017308
		void IDisposable.Dispose()
		{
			this.Method14300();
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x0009C408 File Offset: 0x0009A608
		private bool MoveNext()
		{
			int num = this.number2;
			GClass495 gclass = this.jToken2;
			switch (num)
			{
			case 0:
			{
				this.number2 = -1;
				if (this.type == null)
				{
					throw new ArgumentNullException("type");
				}
				if (gclass.value7 == null)
				{
					return false;
				}
				object value = gclass.value7;
				this.valueArray = (value as object[]);
				if (this.valueArray != null)
				{
					this.number4 = 0;
				}
				else
				{
					if (!this.type.IsInstanceOfType(gclass.value7))
					{
						return false;
					}
					this.value2 = gclass.value7;
					this.number2 = 2;
					return true;
				}
				break;
			}
			case 1:
				this.number2 = -1;
				goto IL_D2;
			case 2:
				this.number2 = -1;
				return false;
			default:
				return false;
			}
			IL_A3:
			if (this.number4 < this.valueArray.Length)
			{
				object obj = this.valueArray[this.number4];
				if (obj != null)
				{
					if (!this.type.IsInstanceOfType(obj))
					{
						goto IL_D2;
					}
					this.value2 = obj;
					this.number2 = 1;
					return true;
				}
			}
			return false;
			IL_D2:
			this.number4++;
			goto IL_A3;
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x00019110 File Offset: 0x00017310
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x00019118 File Offset: 0x00017318
		[DebuggerHidden]
		private object GetValue10860_14301()
		{
			return this.value2;
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00019120 File Offset: 0x00017320
		object IEnumerator<object>.Current
		{
			get
			{
				return this.GetValue10860_14301();
			}
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method14302()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x00019128 File Offset: 0x00017328
		void IEnumerator.Reset()
		{
			this.Method14302();
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x00019118 File Offset: 0x00017318
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetValue10860_14303()
		{
			return this.value2;
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x00019130 File Offset: 0x00017330
		object IEnumerator.Current
		{
			get
			{
				return this.GetValue10860_14303();
			}
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x0009C514 File Offset: 0x0009A714
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<object> Method14304()
		{
			GClass495.GClass503 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass495.GClass503(0);
				gclass.jToken2 = this.jToken2;
			}
			gclass.type = this.type2;
			return gclass;
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x00019138 File Offset: 0x00017338
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			return this.Method14304();
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x00019138 File Offset: 0x00017338
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method14305()
		{
			return this.Method14304();
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x00019140 File Offset: 0x00017340
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method14305();
		}

		// Token: 0x04000EB8 RID: 3768
		private int number2;

		// Token: 0x04000EB9 RID: 3769
		private object value2;

		// Token: 0x04000EBA RID: 3770
		private int number3;

		// Token: 0x04000EBB RID: 3771
		[GAttribute17(0)]
		private Type type;

		// Token: 0x04000EBC RID: 3772
		[GAttribute17(0)]
		public Type type2;

		// Token: 0x04000EBD RID: 3773
		[GAttribute17(0)]
		public GClass495 jToken2;

		// Token: 0x04000EBE RID: 3774
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private object[] valueArray;

		// Token: 0x04000EBF RID: 3775
		private int number4;
	}

	// Token: 0x020003BC RID: 956
	public sealed class GClass504 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06001E3C RID: 7740 RVA: 0x00019148 File Offset: 0x00017348
		[DebuggerHidden]
		public GClass504(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void Method14306()
		{
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x00019167 File Offset: 0x00017367
		void IDisposable.Dispose()
		{
			this.Method14306();
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x0009C568 File Offset: 0x0009A768
		private bool MoveNext()
		{
			int num = this.number2;
			GClass495 gclass = this.jToken3;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				this.number2 = -1;
				this.jToken4 = this.jToken4.Next;
			}
			else
			{
				this.number2 = -1;
				if (gclass.Parent == null)
				{
					return false;
				}
				this.jToken4 = gclass.Next;
			}
			if (this.jToken4 != null)
			{
				this.jToken2 = this.jToken4;
				this.number2 = 1;
				return true;
			}
			this.jToken4 = null;
			return false;
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x0001916F File Offset: 0x0001736F
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x00019177 File Offset: 0x00017377
		[DebuggerHidden]
		private GClass495 GetJToken10868_14307()
		{
			return this.jToken2;
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x0001917F File Offset: 0x0001737F
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken10868_14307();
			}
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method14308()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x00019187 File Offset: 0x00017387
		void IEnumerator.Reset()
		{
			this.Method14308();
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x00019177 File Offset: 0x00017377
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken10868_14309()
		{
			return this.jToken2;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x0001918F File Offset: 0x0001738F
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken10868_14309();
			}
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x0009C5E8 File Offset: 0x0009A7E8
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method14310()
		{
			GClass495.GClass504 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass495.GClass504(0);
				gclass.jToken3 = this.jToken3;
			}
			return gclass;
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x00019197 File Offset: 0x00017397
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method14310();
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x00019197 File Offset: 0x00017397
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method14311()
		{
			return this.Method14310();
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x0001919F File Offset: 0x0001739F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method14311();
		}

		// Token: 0x04000EC0 RID: 3776
		private int number2;

		// Token: 0x04000EC1 RID: 3777
		private GClass495 jToken2;

		// Token: 0x04000EC2 RID: 3778
		private int number3;

		// Token: 0x04000EC3 RID: 3779
		[GAttribute17(0)]
		public GClass495 jToken3;

		// Token: 0x04000EC4 RID: 3780
		[GAttribute17(0)]
		private GClass495 jToken4;
	}

	// Token: 0x020003BD RID: 957
	public sealed class GClass505<TItem> : IDisposable, IEnumerable<TItem>, IEnumerator<!0>, IEnumerable, IEnumerator where TItem : class
	{
		// Token: 0x06001E4B RID: 7755 RVA: 0x000191A7 File Offset: 0x000173A7
		[DebuggerHidden]
		public GClass505(int int_0)
		{
			this._number10872 = int_0;
			this._number10874 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void Method14312()
		{
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000191C6 File Offset: 0x000173C6
		void IDisposable.Dispose()
		{
			this.Method14312();
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x0009C630 File Offset: 0x0009A830
		private bool MoveNext()
		{
			int number = this._number10872;
			GClass495 jToken = this._jToken10875;
			switch (number)
			{
			case 0:
			{
				this._number10872 = -1;
				if (jToken.value7 == null)
				{
					return false;
				}
				object value = jToken.value7;
				this._valueArray10876 = (value as object[]);
				if (this._valueArray10876 != null)
				{
					this._number10877 = 0;
				}
				else
				{
					TItem titem = jToken.value7 as TItem;
					if (titem == null)
					{
						return false;
					}
					this._item10873 = titem;
					this._number10872 = 2;
					return true;
				}
				break;
			}
			case 1:
				this._number10872 = -1;
				goto IL_C5;
			case 2:
				this._number10872 = -1;
				return false;
			default:
				return false;
			}
			IL_8B:
			if (this._number10877 < this._valueArray10876.Length)
			{
				object obj = this._valueArray10876[this._number10877];
				if (obj != null)
				{
					TItem titem2 = obj as TItem;
					if (titem2 == null)
					{
						goto IL_C5;
					}
					this._item10873 = titem2;
					this._number10872 = 1;
					return true;
				}
			}
			return false;
			IL_C5:
			this._number10877++;
			goto IL_8B;
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000191CE File Offset: 0x000173CE
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x000191D6 File Offset: 0x000173D6
		[DebuggerHidden]
		private TItem GetItem10873_14313()
		{
			return this._item10873;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06001E51 RID: 7761 RVA: 0x000191DE File Offset: 0x000173DE
		TItem IEnumerator<!0>.Current
		{
			get
			{
				return this.GetItem10873_14313();
			}
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method14314()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x000191E6 File Offset: 0x000173E6
		void IEnumerator.Reset()
		{
			this.Method14314();
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x000191EE File Offset: 0x000173EE
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetItem10873_14315()
		{
			return this._item10873;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x000191FB File Offset: 0x000173FB
		object IEnumerator.Current
		{
			get
			{
				return this.GetItem10873_14315();
			}
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0009C730 File Offset: 0x0009A930
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<TItem> Method14316()
		{
			GClass495.GClass505<TItem> gclass;
			if (this._number10872 == -2 && this._number10874 == Thread.CurrentThread.ManagedThreadId)
			{
				this._number10872 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass495.GClass505<TItem>(0);
				gclass._jToken10875 = this._jToken10875;
			}
			return gclass;
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x00019203 File Offset: 0x00017403
		IEnumerator<TItem> IEnumerable<!0>.GetEnumerator()
		{
			return this.Method14316();
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x00019203 File Offset: 0x00017403
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method14317()
		{
			return this.Method14316();
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x0001920B File Offset: 0x0001740B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method14317();
		}

		// Token: 0x04000EC5 RID: 3781
		private int _number10872;

		// Token: 0x04000EC6 RID: 3782
		private TItem _item10873;

		// Token: 0x04000EC7 RID: 3783
		private int _number10874;

		// Token: 0x04000EC8 RID: 3784
		[GAttribute17(0)]
		public GClass495 _jToken10875;

		// Token: 0x04000EC9 RID: 3785
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private object[] _valueArray10876;

		// Token: 0x04000ECA RID: 3786
		private int _number10877;
	}

	// Token: 0x020003BE RID: 958
	[GAttribute18(0)]
	public sealed class GClass506
	{
		// Token: 0x06001E5A RID: 7770 RVA: 0x00019213 File Offset: 0x00017413
		public GClass506(int int_0, int int_1)
		{
			this.number3 = int_0;
			this.number4 = int_1;
		}

		// Token: 0x04000ECB RID: 3787
		internal readonly int number3;

		// Token: 0x04000ECC RID: 3788
		internal readonly int number4;
	}

	// Token: 0x020003BF RID: 959
	public sealed class GClass507 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06001E5B RID: 7771 RVA: 0x00019229 File Offset: 0x00017429
		[DebuggerHidden]
		public GClass507(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void Method14318()
		{
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x00019248 File Offset: 0x00017448
		void IDisposable.Dispose()
		{
			this.Method14318();
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x0009C778 File Offset: 0x0009A978
		private bool MoveNext()
		{
			int num = this.number2;
			GClass495 gclass = this.jToken3;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				this.number2 = -1;
				this.jToken4 = this.jToken4.Next;
			}
			else
			{
				this.number2 = -1;
				if (gclass.Parent == null)
				{
					return false;
				}
				this.jToken4 = gclass.Parent.First;
			}
			if (this.jToken4 != gclass && this.jToken4 != null)
			{
				this.jToken2 = this.jToken4;
				this.number2 = 1;
				return true;
			}
			this.jToken4 = null;
			return false;
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x00019250 File Offset: 0x00017450
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x00019258 File Offset: 0x00017458
		[DebuggerHidden]
		private GClass495 GetJToken10881_14319()
		{
			return this.jToken2;
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06001E61 RID: 7777 RVA: 0x00019260 File Offset: 0x00017460
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken10881_14319();
			}
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method14320()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x00019268 File Offset: 0x00017468
		void IEnumerator.Reset()
		{
			this.Method14320();
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x00019258 File Offset: 0x00017458
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken10881_14321()
		{
			return this.jToken2;
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06001E65 RID: 7781 RVA: 0x00019270 File Offset: 0x00017470
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken10881_14321();
			}
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x0009C808 File Offset: 0x0009AA08
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method14322()
		{
			GClass495.GClass507 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass495.GClass507(0);
				gclass.jToken3 = this.jToken3;
			}
			return gclass;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x00019278 File Offset: 0x00017478
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method14322();
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x00019278 File Offset: 0x00017478
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method14323()
		{
			return this.Method14322();
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x00019280 File Offset: 0x00017480
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method14323();
		}

		// Token: 0x04000ECD RID: 3789
		private int number2;

		// Token: 0x04000ECE RID: 3790
		private GClass495 jToken2;

		// Token: 0x04000ECF RID: 3791
		private int number3;

		// Token: 0x04000ED0 RID: 3792
		[GAttribute17(0)]
		public GClass495 jToken3;

		// Token: 0x04000ED1 RID: 3793
		[GAttribute17(0)]
		private GClass495 jToken4;
	}

	// Token: 0x020003C0 RID: 960
	public sealed class GClass508 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x06001E6A RID: 7786 RVA: 0x00019288 File Offset: 0x00017488
		[DebuggerHidden]
		public GClass508(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void Method14324()
		{
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000192A7 File Offset: 0x000174A7
		void IDisposable.Dispose()
		{
			this.Method14324();
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x0009C850 File Offset: 0x0009AA50
		private bool MoveNext()
		{
			int num = this.number2;
			GClass495 gclass = this.jToken3;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				this.number2 = -1;
				this.jToken4 = this.jToken4.Parent;
			}
			else
			{
				this.number2 = -1;
				this.jToken4 = (this.flag ? gclass : gclass.Parent);
			}
			if (this.jToken4 != null)
			{
				this.jToken2 = this.jToken4;
				this.number2 = 1;
				return true;
			}
			this.jToken4 = null;
			return false;
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x000192AF File Offset: 0x000174AF
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x000192B7 File Offset: 0x000174B7
		[DebuggerHidden]
		private GClass495 GetJToken10886_14325()
		{
			return this.jToken2;
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06001E70 RID: 7792 RVA: 0x000192BF File Offset: 0x000174BF
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken10886_14325();
			}
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method14326()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000192C7 File Offset: 0x000174C7
		void IEnumerator.Reset()
		{
			this.Method14326();
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000192B7 File Offset: 0x000174B7
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken10886_14327()
		{
			return this.jToken2;
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x000192CF File Offset: 0x000174CF
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken10886_14327();
			}
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x0009C8D4 File Offset: 0x0009AAD4
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method14328()
		{
			GClass495.GClass508 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass495.GClass508(0);
				gclass.jToken3 = this.jToken3;
			}
			gclass.flag = this.flag2;
			return gclass;
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x000192D7 File Offset: 0x000174D7
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method14328();
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x000192D7 File Offset: 0x000174D7
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method14329()
		{
			return this.Method14328();
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x000192DF File Offset: 0x000174DF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method14329();
		}

		// Token: 0x04000ED2 RID: 3794
		private int number2;

		// Token: 0x04000ED3 RID: 3795
		private GClass495 jToken2;

		// Token: 0x04000ED4 RID: 3796
		private int number3;

		// Token: 0x04000ED5 RID: 3797
		private bool flag;

		// Token: 0x04000ED6 RID: 3798
		public bool flag2;

		// Token: 0x04000ED7 RID: 3799
		[GAttribute17(0)]
		public GClass495 jToken3;

		// Token: 0x04000ED8 RID: 3800
		[GAttribute17(0)]
		private GClass495 jToken4;
	}
}
