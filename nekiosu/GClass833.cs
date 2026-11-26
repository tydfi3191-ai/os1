using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x020005DA RID: 1498
public abstract class GClass833
{
	// Token: 0x06002E26 RID: 11814 RVA: 0x00121F14 File Offset: 0x00120114
	internal GClass833(GClass894 gclass894_1, GEnum140 genum140_1 = (GEnum140)0)
	{
		if (gclass894_1 == null)
		{
			throw new ArgumentNullException();
		}
		this.method_5(false);
		this.gclass894_0 = gclass894_1;
		this.gclass902_0 = gclass894_1.gclass902_0;
		this.method_3(genum140_1);
		this.CreateLists();
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x00022FB9 File Offset: 0x000211B9
	public GEnum141 method_0()
	{
		return this.genum141_0;
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x00121F64 File Offset: 0x00120164
	protected void method_1(GEnum141 genum141_1)
	{
		if (genum141_1 != (GEnum141)8)
		{
			if (genum141_1 != (GEnum141)9)
			{
				this.list_1 = this.list_2;
			}
			else
			{
				this.list_1 = this.list_4;
			}
		}
		else
		{
			this.list_1 = this.list_3;
		}
		this.list_0 = this.list_1;
		this.genum141_0 = genum141_1;
	}

	// Token: 0x06002E29 RID: 11817 RVA: 0x00022FC1 File Offset: 0x000211C1
	public GEnum140 method_2()
	{
		return this.genum140_0;
	}

	// Token: 0x06002E2A RID: 11818 RVA: 0x00022FC9 File Offset: 0x000211C9
	protected void method_3(GEnum140 genum140_1)
	{
		this.genum140_0 = genum140_1;
	}

	// Token: 0x06002E2B RID: 11819 RVA: 0x00022FD2 File Offset: 0x000211D2
	public bool method_4()
	{
		return this.bool_0;
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x00022FDA File Offset: 0x000211DA
	protected void method_5(bool bool_1)
	{
		this.bool_0 = bool_1;
	}

	// Token: 0x06002E2D RID: 11821 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool UsesObjectLists()
	{
		return true;
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x00022FE3 File Offset: 0x000211E3
	protected bool method_6()
	{
		return this.UsesObjectLists() && (this.list_0 == null || this.list_0.Count == this.int_0);
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x0002300C File Offset: 0x0002120C
	protected int method_7()
	{
		if (this.UsesObjectLists() && this.list_0 != null)
		{
			return this.list_0.Count - this.int_0;
		}
		return -1;
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x00023032 File Offset: 0x00021232
	protected bool method_8()
	{
		return this.int_0 > 0 && this.int_0 <= this.list_0.Count;
	}

	// Token: 0x06002E31 RID: 11825 RVA: 0x00023055 File Offset: 0x00021255
	protected bool method_9()
	{
		return !this.UsesObjectLists() || (this.method_8() && this.list_0 == this.list_1);
	}

	// Token: 0x06002E32 RID: 11826 RVA: 0x000090C4 File Offset: 0x000072C4
	protected virtual bool SelectsListByFlags()
	{
		return false;
	}

	// Token: 0x06002E33 RID: 11827
	internal abstract bool CaptureBackup();

	// Token: 0x06002E34 RID: 11828
	internal abstract bool HasChanged();

	// Token: 0x06002E35 RID: 11829
	internal abstract void Apply(GEnum143 genum143_0);

	// Token: 0x06002E36 RID: 11830 RVA: 0x00023079 File Offset: 0x00021279
	internal virtual void CreateLists()
	{
		this.list_2 = new List<object>();
		this.list_3 = new List<object>();
		this.list_4 = new List<object>();
	}

	// Token: 0x06002E37 RID: 11831 RVA: 0x0002309C File Offset: 0x0002129C
	internal virtual void RecordObjects<T>(List<T> list_6, GEnum140 genum140_1)
	{
		this.method_13(genum140_1);
		this.AddObjects<T>(list_6);
		this.method_10(true);
	}

	// Token: 0x06002E38 RID: 11832 RVA: 0x000230B3 File Offset: 0x000212B3
	internal virtual void RecordObjects(object object_0, GEnum140 genum140_1)
	{
		this.method_13(genum140_1);
		this.AddObject(object_0);
		this.method_10(true);
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x000230CA File Offset: 0x000212CA
	internal virtual void ReplaceObjects<T>(List<T> list_6, GEnum140 genum140_1)
	{
		this.method_13(genum140_1);
		this.ReplaceTargetObjects<T>(list_6);
		this.method_10(true);
	}

	// Token: 0x06002E3A RID: 11834 RVA: 0x000230E1 File Offset: 0x000212E1
	internal virtual void ReplaceObjects(object object_0, GEnum140 genum140_1)
	{
		this.method_13(genum140_1);
		this.ReplaceTargetObjects(object_0);
		this.method_10(true);
	}

	// Token: 0x06002E3B RID: 11835 RVA: 0x000230F8 File Offset: 0x000212F8
	internal virtual void MarkComplete()
	{
		this.int_0 = this.list_0.Count;
		this.method_10(false);
	}

	// Token: 0x06002E3C RID: 11836 RVA: 0x00023112 File Offset: 0x00021312
	protected void method_10(bool bool_1)
	{
		if (this.method_9())
		{
			this.method_5(true);
			this.CaptureBackup();
		}
		this.int_0 = 0;
		if (bool_1)
		{
			this.list_0 = this.list_1;
		}
	}

	// Token: 0x06002E3D RID: 11837 RVA: 0x00121FB8 File Offset: 0x001201B8
	internal virtual void Release()
	{
		this.method_5(false);
		if (this.UsesObjectLists())
		{
			this.list_5.Add(this.list_3);
			this.list_5.Add(this.list_4);
			this.list_5.Add(this.list_2);
		}
		GClass15.ClearLists(this.list_5);
		this.list_5.Clear();
	}

	// Token: 0x06002E3E RID: 11838 RVA: 0x00122020 File Offset: 0x00120220
	protected virtual void AddObject(object object_0)
	{
		if (this.list_0.Contains(object_0))
		{
			return;
		}
		if (this.method_0() != (GEnum141)8)
		{
			GClass833 gclass = this.gclass894_0.method_12((GEnum141)8);
			if (gclass != null)
			{
				if (this.method_0() == (GEnum141)9)
				{
					if (gclass.list_0.Remove(object_0))
					{
						return;
					}
				}
				else if (gclass.method_11(object_0))
				{
					return;
				}
			}
		}
		this.int_0++;
		this.list_0.Add(object_0);
	}

	// Token: 0x06002E3F RID: 11839 RVA: 0x00122094 File Offset: 0x00120294
	protected virtual void AddObjects<T>(List<T> list_6)
	{
		if (list_6 == null)
		{
			return;
		}
		this.int_0 = 0;
		foreach (T t in list_6)
		{
			this.AddObject(t);
		}
	}

	// Token: 0x06002E40 RID: 11840 RVA: 0x00023140 File Offset: 0x00021340
	protected virtual void ReplaceTargetObjects(object object_0)
	{
		this.list_0.Clear();
		this.AddObject(object_0);
	}

	// Token: 0x06002E41 RID: 11841 RVA: 0x00023154 File Offset: 0x00021354
	protected virtual void ReplaceTargetObjects<T>(List<T> list_6)
	{
		this.list_0.Clear();
		this.AddObjects<T>(list_6);
	}

	// Token: 0x06002E42 RID: 11842 RVA: 0x00023168 File Offset: 0x00021368
	internal bool method_11(object object_0)
	{
		return this.UsesObjectLists() && this.list_0 != null && this.list_0.Contains(object_0);
	}

	// Token: 0x06002E43 RID: 11843 RVA: 0x00023188 File Offset: 0x00021388
	internal bool method_12(GEnum140 genum140_1)
	{
		if (genum140_1 == (GEnum140)0)
		{
			return this.method_2() == (GEnum140)0;
		}
		return (this.method_2() & genum140_1) > (GEnum140)0;
	}

	// Token: 0x06002E44 RID: 11844 RVA: 0x000231A2 File Offset: 0x000213A2
	internal void Undo()
	{
		this.Apply((GEnum143)1);
	}

	// Token: 0x06002E45 RID: 11845 RVA: 0x000231AB File Offset: 0x000213AB
	internal void Redo()
	{
		this.Apply((GEnum143)2);
	}

	// Token: 0x06002E46 RID: 11846 RVA: 0x001220F4 File Offset: 0x001202F4
	private void method_13(GEnum140 genum140_1)
	{
		if (this.SelectsListByFlags())
		{
			if ((genum140_1 & (GEnum140)32768) > (GEnum140)0)
			{
				this.list_0 = this.list_3;
			}
			else if ((genum140_1 & (GEnum140)65536) > (GEnum140)0)
			{
				this.list_0 = this.list_4;
			}
			else
			{
				this.list_0 = this.list_1;
			}
			this.int_0 = 0;
		}
	}

	// Token: 0x040021D0 RID: 8656
	private GEnum141 genum141_0;

	// Token: 0x040021D1 RID: 8657
	private GEnum140 genum140_0;

	// Token: 0x040021D2 RID: 8658
	protected GClass894 gclass894_0;

	// Token: 0x040021D3 RID: 8659
	protected GClass902 gclass902_0;

	// Token: 0x040021D4 RID: 8660
	private bool bool_0;

	// Token: 0x040021D5 RID: 8661
	private List<object> list_0;

	// Token: 0x040021D6 RID: 8662
	protected List<object> list_1;

	// Token: 0x040021D7 RID: 8663
	protected List<object> list_2;

	// Token: 0x040021D8 RID: 8664
	protected List<object> list_3;

	// Token: 0x040021D9 RID: 8665
	protected List<object> list_4;

	// Token: 0x040021DA RID: 8666
	protected List<IList> list_5 = new List<IList>();

	// Token: 0x040021DB RID: 8667
	protected int int_0;

	// Token: 0x020005DB RID: 1499
	public sealed class GException18 : Exception
	{
		// Token: 0x06002E47 RID: 11847 RVA: 0x000094EA File Offset: 0x000076EA
		internal GException18(string string_0 = "Not enough objects to initiate backup data") : base(string_0)
		{
		}
	}
}
