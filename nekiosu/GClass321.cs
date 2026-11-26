using System;
using System.Reflection;

// Token: 0x02000242 RID: 578
public sealed class GClass321 : GClass304
{
	// Token: 0x060011C7 RID: 4551 RVA: 0x00011B6B File Offset: 0x0000FD6B
	public GClass321(object object_0) : base(25)
	{
		if (object_0 != null && !(object_0 is ValueType))
		{
			throw new ArgumentException();
		}
		this.value2 = object_0;
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x00011B8D File Offset: 0x0000FD8D
	public object GetValue0626_1075()
	{
		return this.value2;
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x00011B95 File Offset: 0x0000FD95
	public void Method1076(object object_0)
	{
		if (object_0 != null && !(object_0 is ValueType))
		{
			throw new ArgumentException();
		}
		this.value2 = object_0;
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x00011BAF File Offset: 0x0000FDAF
	public override object Method1135()
	{
		return this.GetValue0626_1075();
	}

	// Token: 0x060011CB RID: 4555 RVA: 0x00011BB7 File Offset: 0x0000FDB7
	public override void Method1136(object object_0)
	{
		this.Method1076(object_0);
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x0006E7E8 File Offset: 0x0006C9E8
	private static bool Method1079(Type type_0)
	{
		if (type_0.IsGenericType && type_0.Namespace == "System")
		{
			string name = type_0.Name;
			if (name == "Span`1" || name == "ReadOnlySpan`1")
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x0006E834 File Offset: 0x0006CA34
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		int number0636_ = gclass304_0.GetNumber0636_1112();
		if (number0636_ != 7)
		{
			if (number0636_ == 25)
			{
				object value0626_ = ((GClass321)gclass304_0).GetValue0626_1075();
				object value0626_2 = this.GetValue0626_1075();
				if (value0626_2 != null && value0626_ != null)
				{
					Type type = value0626_2.GetType();
					if (!type.IsPrimitive && !type.IsEnum && type == value0626_.GetType() && GClass321.Method1079(type))
					{
						foreach (FieldInfo fieldInfo in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
						{
							fieldInfo.SetValue(value0626_2, fieldInfo.GetValue(value0626_));
						}
						return this;
					}
				}
				this.Method1076(value0626_);
			}
			else
			{
				this.Method1076(gclass304_0.Method1135());
			}
		}
		else
		{
			this.Method1076(((GClass324)gclass304_0).GetValue0650_1133());
		}
		return this;
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x00011BC0 File Offset: 0x0000FDC0
	public override GClass304 Method1138()
	{
		GClass321 gclass = new GClass321(this.value2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x040008C2 RID: 2242
	private object value2;
}
