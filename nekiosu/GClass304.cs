using System;

// Token: 0x02000244 RID: 580
public abstract class GClass304
{
	// Token: 0x060011D7 RID: 4567 RVA: 0x00011C5B File Offset: 0x0000FE5B
	protected GClass304(int int_0)
	{
		this.number3 = int_0;
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x0006E924 File Offset: 0x0006CB24
	public static GClass304 Method1109(object object_0, Type type_0)
	{
		GClass304 gclass = object_0 as GClass304;
		if (gclass != null)
		{
			return gclass;
		}
		if (type_0 == null)
		{
			if (object_0 == null)
			{
				return new GClass324();
			}
			type_0 = object_0.GetType();
		}
		type_0 = GClass302.Method0119(type_0);
		GClass304 gclass3;
		switch (GClass302.Method0123(type_0))
		{
		case 0:
		{
			GClass324 gclass2 = new GClass324();
			gclass2.SetType0637_1116(type_0);
			gclass3 = gclass2;
			goto IL_1D5;
		}
		case 2:
			gclass3 = new GClass317();
			goto IL_1D5;
		case 4:
			gclass3 = new GClass323();
			goto IL_1D5;
		case 5:
			gclass3 = new GClass313();
			goto IL_1D5;
		case 7:
			gclass3 = new GClass324();
			if (object_0 != null && object_0.GetType() != GClass302.type3)
			{
				gclass3.SetType0637_1116(object_0.GetType());
				goto IL_1D5;
			}
			goto IL_1D5;
		case 9:
			gclass3 = new GClass309();
			goto IL_1D5;
		case 10:
			return new GClass320((object_0 != null) ? ((Enum)Enum.ToObject(type_0, object_0)) : ((Enum)Activator.CreateInstance(type_0)));
		case 11:
			gclass3 = new GClass308();
			goto IL_1D5;
		case 14:
			gclass3 = new GClass316();
			goto IL_1D5;
		case 15:
			gclass3 = new GClass315();
			goto IL_1D5;
		case 17:
			gclass3 = new GClass306();
			goto IL_1D5;
		case 18:
			gclass3 = new GClass312();
			goto IL_1D5;
		case 19:
			gclass3 = new GClass318();
			goto IL_1D5;
		case 20:
			gclass3 = new GClass314();
			goto IL_1D5;
		case 21:
			gclass3 = new GClass310();
			goto IL_1D5;
		case 22:
			gclass3 = new GClass311();
			goto IL_1D5;
		case 23:
			gclass3 = new GClass319();
			goto IL_1D5;
		case 24:
			gclass3 = new GClass305();
			goto IL_1D5;
		case 25:
			if (object_0 == null)
			{
				if (type_0 != GClass302.type7)
				{
					object_0 = Activator.CreateInstance(type_0);
				}
			}
			else if (object_0.GetType() != type_0)
			{
				try
				{
					object_0 = Convert.ChangeType(object_0, type_0);
				}
				catch
				{
				}
			}
			return new GClass321(object_0);
		case 26:
			gclass3 = new GClass307();
			goto IL_1D5;
		}
		gclass3 = new GClass324();
		IL_1D5:
		if (object_0 != null)
		{
			gclass3.Method1136(object_0);
		}
		return gclass3;
	}

	// Token: 0x060011D9 RID: 4569
	public abstract object Method1135();

	// Token: 0x060011DA RID: 4570
	public abstract void Method1136(object object_0);

	// Token: 0x060011DB RID: 4571 RVA: 0x00011C6A File Offset: 0x0000FE6A
	public int GetNumber0636_1112()
	{
		return this.number3;
	}

	// Token: 0x060011DC RID: 4572
	public abstract GClass304 Method1137(GClass304 gclass304_0);

	// Token: 0x060011DD RID: 4573
	public abstract GClass304 Method1138();

	// Token: 0x060011DE RID: 4574 RVA: 0x00011C72 File Offset: 0x0000FE72
	public Type GetType0637_1115()
	{
		return this.type3;
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x00011C7A File Offset: 0x0000FE7A
	public void SetType0637_1116(Type type_0)
	{
		this.type3 = type_0;
	}

	// Token: 0x040008C4 RID: 2244
	private readonly int number3;

	// Token: 0x040008C5 RID: 2245
	private Type type3;
}
