using System;
using System.Collections.Generic;

// Token: 0x020005DF RID: 1503
public abstract class GClass894
{
	// Token: 0x06002E48 RID: 11848 RVA: 0x000231B4 File Offset: 0x000213B4
	private GClass833 method_0()
	{
		if (this.list_0 != null && this.list_0.Count > 0)
		{
			return this.list_0[this.list_0.Count - 1];
		}
		return null;
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x000231E6 File Offset: 0x000213E6
	internal GEnum141 method_1()
	{
		if (this.method_0() != null)
		{
			return this.method_0().method_0();
		}
		return (GEnum141)36;
	}

	// Token: 0x06002E4A RID: 11850 RVA: 0x000231FE File Offset: 0x000213FE
	public GEnum142 method_2()
	{
		return this.genum142_0;
	}

	// Token: 0x06002E4B RID: 11851 RVA: 0x00023206 File Offset: 0x00021406
	protected void method_3(GEnum142 genum142_1)
	{
		this.genum142_0 = genum142_1;
	}

	// Token: 0x06002E4C RID: 11852 RVA: 0x0002320F File Offset: 0x0002140F
	internal bool method_4()
	{
		return this.bool_0;
	}

	// Token: 0x06002E4D RID: 11853 RVA: 0x00023217 File Offset: 0x00021417
	internal void method_5(bool bool_3)
	{
		this.bool_0 = bool_3;
		this.bool_1 = false;
		if (!this.bool_0)
		{
			this.list_4.Clear();
		}
	}

	// Token: 0x06002E4E RID: 11854 RVA: 0x0012214C File Offset: 0x0012034C
	internal static GClass894 Create(GEnum142 genum142_1, GClass902 gclass902_1)
	{
		GClass894 result;
		switch (genum142_1)
		{
		case (GEnum142)0:
			result = new GClass896(gclass902_1);
			break;
		case (GEnum142)1:
			result = new GClass899(gclass902_1);
			break;
		case (GEnum142)2:
			result = new GClass898(gclass902_1);
			break;
		case (GEnum142)3:
			result = new GClass895(gclass902_1);
			break;
		case (GEnum142)4:
			result = new GClass897(gclass902_1);
			break;
		default:
			result = null;
			break;
		}
		return result;
	}

	// Token: 0x06002E4F RID: 11855
	internal abstract GClass833 CreateAction(GEnum141 genum141_0, GEnum140 genum140_0);

	// Token: 0x06002E50 RID: 11856 RVA: 0x001221A4 File Offset: 0x001203A4
	protected void method_6(GEnum142 genum142_1, GClass902 gclass902_1)
	{
		this.method_3(genum142_1);
		this.gclass902_0 = gclass902_1;
		this.list_0 = new List<GClass833>();
		this.list_1 = new List<GEnum141>();
		this.list_2 = new List<GEnum141>();
		this.list_3 = new List<GEnum141>();
		this.list_4 = new List<GEnum141>();
		this.stack_0 = new Stack<GClass894.GClass900>();
		this.stack_1 = new Stack<GClass894.GClass900>();
		this.method_5(false);
	}

	// Token: 0x06002E51 RID: 11857 RVA: 0x0002323A File Offset: 0x0002143A
	internal void method_7(GEnum141 genum141_0)
	{
		if (this.method_17(genum141_0))
		{
			this.currentAction = this.method_12(genum141_0);
		}
	}

	// Token: 0x06002E52 RID: 11858 RVA: 0x00122214 File Offset: 0x00120414
	internal virtual void BeginAction(GEnum141 genum141_0, GEnum140 genum140_0)
	{
		try
		{
			this.method_9(genum141_0);
			if (this.currentAction == null)
			{
				this.method_8(this.CreateAction(genum141_0, genum140_0));
			}
			if (this.method_4() && !this.list_4.Contains(genum141_0))
			{
				if (this.bool_1)
				{
					this.method_5(false);
				}
				else
				{
					this.list_4.Add(genum141_0);
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1233.smethod_4("An error has occurred while setting state delegates.", GStruct88.YellowGreen, 1000, null);
			GClass1275.smethod_0(new GClass1274(exception_)
			{
				string_0 = "undo states"
			});
		}
	}

	// Token: 0x06002E53 RID: 11859 RVA: 0x001222B0 File Offset: 0x001204B0
	private void method_8(GClass833 gclass833_0)
	{
		if (gclass833_0 != null && gclass833_0.method_0() != (GEnum141)36)
		{
			this.list_1.Add(gclass833_0.method_0());
			this.list_3.Add(gclass833_0.method_0());
			this.list_0.Add(gclass833_0);
			this.stack_0.Push(new GClass894.GClass900(new GClass894.GDelegate80(gclass833_0.Apply)));
			this.stack_1.Clear();
			this.currentAction = gclass833_0;
		}
	}

	// Token: 0x06002E54 RID: 11860 RVA: 0x00122328 File Offset: 0x00120528
	private void method_9(GEnum141 genum141_0)
	{
		if (this.method_17(genum141_0))
		{
			if (this.currentAction == null || this.currentAction.method_0() != genum141_0)
			{
				this.currentAction = this.method_12(genum141_0);
			}
			if (this.currentAction == null)
			{
				throw new NullReferenceException("Action reference missing");
			}
		}
		else
		{
			this.currentAction = null;
		}
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x0012237C File Offset: 0x0012057C
	internal virtual void RecordObjects<T>(List<T> list_5, GEnum140 genum140_0)
	{
		if (this.method_4())
		{
			foreach (GEnum141 genum141_ in this.list_4)
			{
				this.method_7(genum141_);
				this.currentAction.RecordObjects<T>(list_5, genum140_0);
				if (this.currentAction.method_4())
				{
					this.list_3.Remove(this.currentAction.method_0());
				}
			}
			this.bool_1 = true;
			return;
		}
		if (this.currentAction != null)
		{
			this.currentAction.RecordObjects<T>(list_5, genum140_0);
			if (this.currentAction.method_4())
			{
				this.list_3.Remove(this.currentAction.method_0());
			}
		}
	}

	// Token: 0x06002E56 RID: 11862 RVA: 0x0012244C File Offset: 0x0012064C
	internal virtual void RecordObjects(object object_0, GEnum140 genum140_0)
	{
		if (this.method_4())
		{
			foreach (GEnum141 genum141_ in this.list_4)
			{
				this.method_7(genum141_);
				this.currentAction.RecordObjects(object_0, genum140_0);
				if (this.currentAction.method_4())
				{
					this.list_3.Remove(this.currentAction.method_0());
				}
			}
			this.bool_1 = true;
			return;
		}
		if (this.currentAction != null)
		{
			this.currentAction.RecordObjects(object_0, genum140_0);
			if (this.currentAction.method_4())
			{
				this.list_3.Remove(this.currentAction.method_0());
			}
		}
	}

	// Token: 0x06002E57 RID: 11863 RVA: 0x0012251C File Offset: 0x0012071C
	internal void method_10(object object_0)
	{
		this.method_5(false);
		while (this.list_3.Count > 0)
		{
			this.currentAction = this.method_12(this.list_3[0]);
			this.RecordObjects(object_0, (GEnum140)0);
			if (!this.currentAction.method_4())
			{
				this.list_3.Remove(this.currentAction.method_0());
			}
		}
	}

	// Token: 0x06002E58 RID: 11864 RVA: 0x00122584 File Offset: 0x00120784
	internal void method_11<T>(List<T> list_5)
	{
		this.method_5(false);
		while (this.list_3.Count > 0)
		{
			this.currentAction = this.method_12(this.list_3[0]);
			this.RecordObjects<T>(list_5, (GEnum140)0);
			if (!this.currentAction.method_4())
			{
				this.list_3.Remove(this.currentAction.method_0());
			}
		}
	}

	// Token: 0x06002E59 RID: 11865 RVA: 0x00023252 File Offset: 0x00021452
	internal virtual void ReplaceObjects<T>(List<T> list_5, GEnum140 genum140_0)
	{
		if (this.currentAction != null)
		{
			this.currentAction.ReplaceObjects<T>(list_5, genum140_0);
			if (this.currentAction.method_4())
			{
				this.list_3.Remove(this.currentAction.method_0());
			}
		}
	}

	// Token: 0x06002E5A RID: 11866 RVA: 0x0002328D File Offset: 0x0002148D
	internal virtual void ReplaceObjects(object object_0, GEnum140 genum140_0)
	{
		if (this.currentAction != null)
		{
			this.currentAction.ReplaceObjects(object_0, genum140_0);
			if (this.currentAction.method_4())
			{
				this.list_3.Remove(this.currentAction.method_0());
			}
		}
	}

	// Token: 0x06002E5B RID: 11867 RVA: 0x000232C8 File Offset: 0x000214C8
	internal virtual void MarkCurrentComplete()
	{
		if (this.currentAction != null)
		{
			this.currentAction.MarkComplete();
			if (this.currentAction.method_4())
			{
				this.list_3.Remove(this.currentAction.method_0());
			}
		}
	}

	// Token: 0x06002E5C RID: 11868 RVA: 0x001225EC File Offset: 0x001207EC
	internal GClass833 method_12(GEnum141 genum141_0)
	{
		GClass894.GClass901 gclass = new GClass894.GClass901();
		gclass.genum141_0 = genum141_0;
		return this.list_0.Find(new Predicate<GClass833>(gclass.method_0));
	}

	// Token: 0x06002E5D RID: 11869 RVA: 0x00023301 File Offset: 0x00021501
	internal GClass833 method_13(int int_0)
	{
		if (int_0 >= 0 && int_0 < this.list_0.Count)
		{
			return this.list_0[int_0];
		}
		return null;
	}

	// Token: 0x06002E5E RID: 11870 RVA: 0x00023323 File Offset: 0x00021523
	internal int method_14(GEnum141 genum141_0, bool bool_3)
	{
		if (bool_3)
		{
			return this.list_2.IndexOf(genum141_0);
		}
		return this.list_1.IndexOf(genum141_0);
	}

	// Token: 0x06002E5F RID: 11871 RVA: 0x00023341 File Offset: 0x00021541
	internal int method_15(bool bool_3)
	{
		if (!bool_3)
		{
			return this.stack_1.Count;
		}
		return this.stack_0.Count;
	}

	// Token: 0x06002E60 RID: 11872 RVA: 0x0002335D File Offset: 0x0002155D
	internal bool method_16()
	{
		return this.stack_0.Count > 0 || this.stack_1.Count > 0;
	}

	// Token: 0x06002E61 RID: 11873 RVA: 0x0002337D File Offset: 0x0002157D
	internal bool method_17(GEnum141 genum141_0)
	{
		return this.list_1.Contains(genum141_0);
	}

	// Token: 0x06002E62 RID: 11874 RVA: 0x00122620 File Offset: 0x00120820
	internal void method_18()
	{
		if (this.currentAction == null)
		{
			return;
		}
		GClass833 gclass = this.currentAction;
		try
		{
			this.list_3.Remove(gclass.method_0());
			int num = this.method_14(gclass.method_0(), true);
			if (gclass == this.method_0())
			{
				int i = this.list_1.Count - 1;
				int count = this.list_1.Count;
				int count2 = this.stack_0.Count;
				if (count == count2)
				{
					this.stack_0.Pop();
				}
				else
				{
					this.stack_1.Pop();
				}
				this.list_1.RemoveAt(i);
				if (num >= 0)
				{
					this.list_2.RemoveAt(num);
				}
			}
			else
			{
				int i = this.list_1.IndexOf(gclass.method_0());
				if (i < 0)
				{
					return;
				}
				this.list_1.RemoveAt(i);
				if (num >= 0)
				{
					this.list_2.RemoveAt(num);
				}
				int count3 = this.stack_0.Count;
				Stack<GClass894.GClass900> stack = new Stack<GClass894.GClass900>();
				if (i < count3)
				{
					i++;
					while (this.stack_0.Count > i)
					{
						stack.Push(this.stack_0.Pop());
					}
					this.stack_0.Pop();
					while (stack.Count > 0)
					{
						this.stack_0.Push(stack.Pop());
					}
				}
				else
				{
					for (i -= count3; i > 0; i--)
					{
						stack.Push(this.stack_1.Pop());
					}
					this.stack_1.Pop();
					while (stack.Count > 0)
					{
						this.stack_1.Push(stack.Pop());
					}
				}
			}
			gclass.Release();
		}
		catch (Exception exception_)
		{
			GClass1275.smethod_0(new GClass1274(exception_)
			{
				string_0 = "undo states"
			});
		}
	}

	// Token: 0x06002E63 RID: 11875 RVA: 0x001227F8 File Offset: 0x001209F8
	internal void method_19()
	{
		int num = this.list_1.Count - 1;
		int num2 = 0;
		for (GClass833 gclass = this.method_0(); gclass != null; gclass = this.method_13(num))
		{
			if (this.list_3.Contains(gclass.method_0()) || !gclass.HasChanged())
			{
				num2++;
				this.currentAction = gclass;
				this.method_18();
			}
			num--;
		}
	}

	// Token: 0x06002E64 RID: 11876 RVA: 0x0012285C File Offset: 0x00120A5C
	internal void method_20()
	{
		while (this.stack_0.Count > 0)
		{
			GClass894.GClass900 gclass = this.stack_0.Pop();
			gclass.Undo();
			this.stack_1.Push(gclass);
		}
	}

	// Token: 0x06002E65 RID: 11877 RVA: 0x00122898 File Offset: 0x00120A98
	internal void method_21()
	{
		while (this.stack_1.Count > 0)
		{
			GClass894.GClass900 gclass = this.stack_1.Pop();
			gclass.Redo();
			this.stack_0.Push(gclass);
		}
	}

	// Token: 0x040021DF RID: 8671
	internal GClass902 gclass902_0;

	// Token: 0x040021E0 RID: 8672
	internal List<GClass833> list_0;

	// Token: 0x040021E1 RID: 8673
	protected GClass833 currentAction;

	// Token: 0x040021E2 RID: 8674
	private GEnum142 genum142_0;

	// Token: 0x040021E3 RID: 8675
	private bool bool_0;

	// Token: 0x040021E4 RID: 8676
	protected bool bool_1;

	// Token: 0x040021E5 RID: 8677
	internal bool bool_2 = true;

	// Token: 0x040021E6 RID: 8678
	internal List<GEnum141> list_1;

	// Token: 0x040021E7 RID: 8679
	internal List<GEnum141> list_2;

	// Token: 0x040021E8 RID: 8680
	internal List<GEnum141> list_3;

	// Token: 0x040021E9 RID: 8681
	internal List<GEnum141> list_4;

	// Token: 0x040021EA RID: 8682
	private Stack<GClass894.GClass900> stack_0;

	// Token: 0x040021EB RID: 8683
	private Stack<GClass894.GClass900> stack_1;

	// Token: 0x020005E0 RID: 1504
	// (Invoke) Token: 0x06002E68 RID: 11880
	public delegate void GDelegate80(GEnum143 genum143_0);

	// Token: 0x020005E1 RID: 1505
	public sealed class GClass900
	{
		// Token: 0x06002E6B RID: 11883 RVA: 0x0002339A File Offset: 0x0002159A
		internal GClass900(GClass894.GDelegate80 gdelegate80_1)
		{
			if (gdelegate80_1 == null)
			{
				throw new ArgumentNullException("Error while setting action state");
			}
			this.gdelegate80_0 = gdelegate80_1;
			this.genum143_0 = (GEnum143)2;
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x001228D4 File Offset: 0x00120AD4
		internal void Undo()
		{
			if (this.genum143_0 == (GEnum143)1)
			{
				throw new Exception("Redo must be called before Undo can be called");
			}
			this.genum143_0 = (GEnum143)1;
			try
			{
				this.gdelegate80_0(this.genum143_0);
			}
			catch (Exception exception_)
			{
				GClass1275.smethod_0(new GClass1274(exception_)
				{
					string_0 = "undo states"
				});
			}
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x00122938 File Offset: 0x00120B38
		internal void Redo()
		{
			if (this.genum143_0 == (GEnum143)2)
			{
				throw new Exception("Undo must be called before Redo can be called");
			}
			this.genum143_0 = (GEnum143)2;
			try
			{
				this.gdelegate80_0(this.genum143_0);
			}
			catch (Exception exception_)
			{
				GClass1275.smethod_0(new GClass1274(exception_)
				{
					string_0 = "undo states"
				});
			}
		}

		// Token: 0x040021EC RID: 8684
		private GEnum143 genum143_0;

		// Token: 0x040021ED RID: 8685
		private GClass894.GDelegate80 gdelegate80_0;
	}

	// Token: 0x020005E2 RID: 1506
	public sealed class GClass901
	{
		// Token: 0x06002E6E RID: 11886 RVA: 0x000233BE File Offset: 0x000215BE
		internal bool method_0(GClass833 gclass833_0)
		{
			return gclass833_0.method_0() == this.genum141_0;
		}

		// Token: 0x040021EE RID: 8686
		public GEnum141 genum141_0;
	}
}
