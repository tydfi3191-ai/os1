using System;
using System.Collections.Generic;
using System.Drawing;

// Token: 0x02000ACB RID: 2763
public sealed class GClass1405 : IDisposable
{
	// Token: 0x06004CC0 RID: 19648 RVA: 0x00035925 File Offset: 0x00033B25
	internal GClass1405() : this(false)
	{
	}

	// Token: 0x06004CC1 RID: 19649 RVA: 0x001EF308 File Offset: 0x001ED508
	internal GClass1405(bool bool_18)
	{
		this.method_5(bool_18, null);
		GClass1187.smethod_59(new GDelegate130(this.method_6));
		List<GClass1405> obj = GClass1405.list_0;
		lock (obj)
		{
			GClass1405.int_2++;
			GClass1405.list_0.Add(this);
		}
	}

	// Token: 0x06004CC2 RID: 19650 RVA: 0x0003592E File Offset: 0x00033B2E
	internal bool method_0()
	{
		return this.bool_5;
	}

	// Token: 0x06004CC3 RID: 19651 RVA: 0x001EF438 File Offset: 0x001ED638
	internal void method_1(bool bool_18)
	{
		if (this.bool_5 && !bool_18)
		{
			int count = this.list_1.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					this.queue_0.Enqueue(this.list_1[i] as GClass1360);
				}
				this.list_1.Clear();
			}
		}
		this.bool_5 = bool_18;
	}

	// Token: 0x06004CC4 RID: 19652 RVA: 0x001EF49C File Offset: 0x001ED69C
	internal void method_2()
	{
		while (this.queue_0.Count > 0)
		{
			GClass1357 gclass = this.queue_0.Dequeue();
			if (gclass.list_0.Count == 0)
			{
				gclass.Dispose();
			}
			else
			{
				this.method_11(gclass);
			}
		}
	}

	// Token: 0x06004CC5 RID: 19653 RVA: 0x00035936 File Offset: 0x00033B36
	internal int method_3()
	{
		return this.list_2.Count + this.list_1.Count + this.queue_0.Count;
	}

	// Token: 0x06004CC6 RID: 19654 RVA: 0x001EF4E4 File Offset: 0x001ED6E4
	~GClass1405()
	{
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_35), false);
	}

	// Token: 0x06004CC7 RID: 19655 RVA: 0x0003595B File Offset: 0x00033B5B
	internal bool method_4()
	{
		return this.bool_11;
	}

	// Token: 0x06004CC8 RID: 19656 RVA: 0x001EF524 File Offset: 0x001ED724
	internal void method_5(bool bool_18, bool? nullable_0)
	{
		this.bool_11 = bool_18;
		this.bool_8 = (nullable_0 ?? (!bool_18));
		this.gstruct182_2 = (bool_18 ? GClass1405.gstruct182_0 : GClass1405.gstruct182_1);
	}

	// Token: 0x06004CC9 RID: 19657 RVA: 0x00035963 File Offset: 0x00033B63
	private void method_6()
	{
		if (!this.bool_3)
		{
			this.method_5(this.bool_11, new bool?(this.bool_8));
		}
	}

	// Token: 0x06004CCA RID: 19658 RVA: 0x001EF56C File Offset: 0x001ED76C
	internal void method_7()
	{
		List<GClass1405> obj = GClass1405.list_0;
		lock (obj)
		{
			GClass1405.list_0.Remove(this);
			GClass1405.list_0.Add(this);
		}
	}

	// Token: 0x06004CCB RID: 19659 RVA: 0x00035984 File Offset: 0x00033B84
	public void Dispose()
	{
		this.method_8(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004CCC RID: 19660 RVA: 0x001EF5BC File Offset: 0x001ED7BC
	private void method_8(bool bool_18)
	{
		if (this.bool_12)
		{
			return;
		}
		this.bool_12 = true;
		List<GClass1405> obj = GClass1405.list_0;
		lock (obj)
		{
			GClass1405.int_2--;
			GClass1405.list_0.Remove(this);
		}
		this.method_14(true);
		for (int i = 0; i < this.method_27().Length; i++)
		{
			if (this.method_27()[i] != null)
			{
				this.method_27()[i].method_2();
				this.method_27()[i] = null;
			}
		}
		GClass1187.smethod_60(new GDelegate130(this.method_6));
	}

	// Token: 0x06004CCD RID: 19661 RVA: 0x00035993 File Offset: 0x00033B93
	private void method_9()
	{
		this.gclass1360_1 = null;
	}

	// Token: 0x06004CCE RID: 19662 RVA: 0x001EF668 File Offset: 0x001ED868
	internal void method_10(GClass1360 gclass1360_2)
	{
		if (gclass1360_2 == null)
		{
			return;
		}
		Class49 @class = Class49.Current;
		if (@class != null)
		{
			@class.method_12(gclass1360_2);
		}
		object obj = GClass1405.object_0;
		lock (obj)
		{
			int num = this.list_2.BinarySearch(gclass1360_2, this.gclass1356_0);
			this.list_2.Insert((num < 0) ? (~num) : num, gclass1360_2);
		}
	}

	// Token: 0x06004CCF RID: 19663 RVA: 0x001EF6E0 File Offset: 0x001ED8E0
	internal void method_11(GClass1357 gclass1357_0)
	{
		if (gclass1357_0 == null)
		{
			return;
		}
		Class49 @class = Class49.Current;
		if (@class != null)
		{
			@class.method_12(gclass1357_0);
		}
		if (!this.method_0() || gclass1357_0.list_0.Count <= 0)
		{
			object obj = GClass1405.object_0;
			lock (obj)
			{
				int num = this.list_2.BinarySearch(gclass1357_0, this.gclass1356_0);
				this.list_2.Insert((num < 0) ? (~num) : num, gclass1357_0);
			}
			return;
		}
		int num2 = this.list_1.BinarySearch(gclass1357_0);
		if (num2 < 0)
		{
			this.list_1.Insert(~num2, gclass1357_0);
			return;
		}
		this.list_1.Insert(num2, gclass1357_0);
	}

	// Token: 0x06004CD0 RID: 19664 RVA: 0x001EF79C File Offset: 0x001ED99C
	internal void method_12()
	{
		List<GClass1357> obj = this.list_2;
		lock (obj)
		{
			this.list_2.Sort(this.gclass1356_0);
		}
	}

	// Token: 0x06004CD1 RID: 19665 RVA: 0x001EF7E8 File Offset: 0x001ED9E8
	internal void method_13<T>(IEnumerable<T> ienumerable_0) where T : GClass1357
	{
		foreach (T t in ienumerable_0)
		{
			if (t != null)
			{
				this.method_11(t);
			}
		}
	}

	// Token: 0x06004CD2 RID: 19666 RVA: 0x001EF840 File Offset: 0x001EDA40
	internal void method_14(bool bool_18)
	{
		this.method_9();
		object obj = GClass1405.object_0;
		lock (obj)
		{
			if (bool_18)
			{
				for (int i = 0; i < this.list_2.Count; i++)
				{
					this.list_2[i].Dispose();
				}
			}
			this.list_2.Clear();
			if (bool_18)
			{
				foreach (GClass1357 gclass in this.queue_0)
				{
					((GClass1360)gclass).Dispose();
				}
			}
			this.queue_0.Clear();
			if (bool_18)
			{
				for (int j = 0; j < this.list_1.Count; j++)
				{
					this.list_1[j].Dispose();
				}
			}
			this.list_1.Clear();
			if (bool_18)
			{
				while (this.stack_0.Count > 0)
				{
					this.stack_0.Pop().Dispose();
				}
			}
			this.stack_0.Clear();
		}
	}

	// Token: 0x06004CD3 RID: 19667 RVA: 0x001EF970 File Offset: 0x001EDB70
	internal List<GClass1357> method_15(object object_1)
	{
		GClass1405.GClass1406 findByTagClosure = new GClass1405.GClass1406();
		findByTagClosure.object_0 = object_1;
		object obj = GClass1405.object_0;
		List<GClass1357> result;
		lock (obj)
		{
			result = this.list_2.FindAll((GClass1357 gclass1357_0) => gclass1357_0.object_0 != null && gclass1357_0.object_0.Equals(findByTagClosure.object_0));
		}
		return result;
	}

	// Token: 0x06004CD4 RID: 19668 RVA: 0x001EF9E0 File Offset: 0x001EDBE0
	internal List<GClass1357> method_16()
	{
		object obj = GClass1405.object_0;
		List<GClass1357> result;
		lock (obj)
		{
			List<GClass1357> list = new List<GClass1357>(this.list_2);
			list.AddRange(this.list_1);
			list.AddRange(this.queue_0);
			result = list;
		}
		return result;
	}

	// Token: 0x06004CD5 RID: 19669 RVA: 0x001EFA40 File Offset: 0x001EDC40
	internal List<GClass1357> method_17(ICollection<GClass1357> icollection_0)
	{
		object obj = GClass1405.object_0;
		List<GClass1357> result;
		lock (obj)
		{
			List<GClass1357> list = this.list_2.FindAll(new Predicate<GClass1357>(icollection_0.Contains));
			this.list_2.RemoveAll(new Predicate<GClass1357>(icollection_0.Contains));
			result = list;
		}
		return result;
	}

	// Token: 0x06004CD6 RID: 19670 RVA: 0x001EFAAC File Offset: 0x001EDCAC
	internal void method_18(object object_1)
	{
		GClass1405.GClass1408 removeByTagClosure = new GClass1405.GClass1408();
		removeByTagClosure.object_0 = object_1;
		object obj = GClass1405.object_0;
		lock (obj)
		{
			List<GClass1357> list = this.list_2.FindAll((GClass1357 gclass1357_0) => gclass1357_0.object_0 != null && gclass1357_0.object_0.Equals(removeByTagClosure.object_0));
			list.ForEach(new Action<GClass1357>(GClass1405.GClass1407.spriteLayerCallbacks.method_0));
			this.method_19<GClass1357>(list);
		}
	}

	// Token: 0x06004CD7 RID: 19671 RVA: 0x001EFB38 File Offset: 0x001EDD38
	internal void Remove(GClass1357 gclass1357_0)
	{
		if (gclass1357_0 != null)
		{
			object obj = GClass1405.object_0;
			lock (obj)
			{
				this.list_2.Remove(gclass1357_0);
			}
			if (gclass1357_0.bool_6)
			{
				gclass1357_0.Dispose();
			}
			gclass1357_0.bool_3 = false;
		}
	}

	// Token: 0x06004CD8 RID: 19672 RVA: 0x001EFB98 File Offset: 0x001EDD98
	internal void method_19<T>(List<T> list_3) where T : GClass1357
	{
		if (list_3 == null)
		{
			return;
		}
		if (list_3.Count > 50)
		{
			int num = this.list_2.BinarySearch(list_3[0], this.gclass1356_0);
			if (num >= 0)
			{
				int num2 = num + list_3.Count - 1;
				if (num2 < this.list_2.Count && this.list_2[num2] == list_3[list_3.Count - 1])
				{
					for (int i = num; i < num2; i++)
					{
						if (this.list_2[i].bool_6)
						{
							this.list_2[i].Dispose();
						}
					}
					this.list_2.RemoveRange(num, list_3.Count);
					return;
				}
			}
		}
		int count = list_3.Count;
		object obj = GClass1405.object_0;
		lock (obj)
		{
			for (int j = 0; j < count; j++)
			{
				this.Remove(list_3[j]);
			}
		}
	}

	// Token: 0x06004CD9 RID: 19673 RVA: 0x001EFCB0 File Offset: 0x001EDEB0
	internal bool method_20(bool bool_18, bool bool_19)
	{
		if (!this.bool_6)
		{
			return false;
		}
		if (bool_18 != this.bool_15)
		{
			return false;
		}
		if (this.float_0 >= 0.01f && !this.bool_0)
		{
			GClass1360 gclass = this.gclass1360_1;
			this.method_9();
			List<GClass1357> obj = this.list_2;
			lock (obj)
			{
				for (int i = 0; i < this.list_2.Count; i++)
				{
					GClass1357 gclass2 = this.list_2[i];
					if (!gclass2.method_7())
					{
						if (!bool_19)
						{
							this.method_23<GClass1357>(gclass2);
						}
						else
						{
							gclass2.SetHovered(false);
						}
					}
				}
			}
			if (this.gclass1360_1 != null)
			{
				this.gclass1360_1.SetHovered(true);
			}
			if (gclass != null && gclass != this.gclass1360_1)
			{
				gclass.SetHovered(false);
			}
			return this.gclass1360_1 != null;
		}
		return false;
	}

	// Token: 0x06004CDA RID: 19674 RVA: 0x001EFD9C File Offset: 0x001EDF9C
	internal bool method_21()
	{
		object obj = GClass1405.object_0;
		lock (obj)
		{
			if (this.bool_1)
			{
				this.method_22();
			}
			int num = this.list_2.Count;
			this.int_3 = 0;
			if (this.bool_3)
			{
				this.gstruct182_3 = new GStruct182((float)Math.Floor((double)((float)(this.bool_8 ? GClass1187.gclass1433_0.method_3() : 0) + this.gstruct182_2.X * GClass1187.gclass1433_0.method_2())), (float)Math.Floor((double)(this.gstruct182_2.Y * GClass1187.gclass1433_0.method_2())), (float)Math.Ceiling((double)(this.gstruct182_2.Width * GClass1187.gclass1433_0.method_2())), (float)Math.Ceiling((double)(this.gstruct182_2.Height * GClass1187.gclass1433_0.method_2())));
			}
			else if (this.bool_8)
			{
				this.gstruct182_3 = new GStruct182((float)GClass1187.gclass1433_0.method_3() + GClass1405.gstruct182_1.X * GClass1187.gclass1433_0.method_2(), GClass1405.gstruct182_1.Y * GClass1187.gclass1433_0.method_2(), GClass1405.gstruct182_1.Width * GClass1187.gclass1433_0.method_2(), GClass1405.gstruct182_1.Height * GClass1187.gclass1433_0.method_2());
			}
			else
			{
				this.gstruct182_3 = new GStruct182(GClass1405.gstruct182_0.X * GClass1187.gclass1433_0.method_2(), GClass1405.gstruct182_0.Y * GClass1187.gclass1433_0.method_2(), GClass1405.gstruct182_0.Width * GClass1187.gclass1433_0.method_2(), GClass1405.gstruct182_0.Height * GClass1187.gclass1433_0.method_2());
			}
			this.gstruct83_0 = new GStruct83((int)this.gstruct182_3.X, (int)this.gstruct182_3.Y, (int)Math.Ceiling((double)this.gstruct182_3.Width), (int)Math.Ceiling((double)this.gstruct182_3.Height));
			if (num == 0 && !this.bool_4)
			{
				return false;
			}
			if ((this.float_0 < 0.01f && (!this.bool_9 || !Class49.AnyShownWithoutInterface)) || this.bool_0)
			{
				for (int i = 0; i < num; i++)
				{
					this.list_2[i].bool_3 = false;
				}
			}
			else
			{
				this.long_0 = GClass1187.long_1;
				if (this.float_5 >= 0f)
				{
					if (this.float_5 > this.float_1)
					{
						this.float_1 = Math.Min(this.float_5, this.float_1 + 0.018f * (float)GClass1187.double_0);
					}
					else if (this.float_5 < this.float_1)
					{
						this.float_1 = Math.Max(this.float_5, this.float_1 - 0.018f * (float)GClass1187.double_0);
					}
				}
				int num2 = GClass1187.int_2;
				int num3 = GClass1519.int_4;
				if (this.bool_4)
				{
					while (this.queue_0.Count > 0)
					{
						GClass1357 gclass = this.queue_0.Peek();
						if (gclass.list_0.Count > 0 && gclass.list_0[0].int_0 > ((gclass.genum263_0 == (GEnum263)0) ? num2 : num3))
						{
							break;
						}
						if (gclass.list_0.Count == 0)
						{
							this.queue_0.Dequeue().Dispose();
						}
						else
						{
							this.method_11(this.queue_0.Dequeue());
							num++;
						}
					}
				}
				this.method_32(false);
				try
				{
					GStruct83 gstruct = this.bool_7 ? this.gstruct83_0 : GControl1.smethod_17();
					GControl1.smethod_14(new Rectangle?(new Rectangle(GControl1.rectangle_1.Left + gstruct.GetLeft(), GControl1.rectangle_1.Top + GClass1187.gclass1433_0.int_1 - gstruct.GetBottom(), gstruct.Width, gstruct.Height)));
					if (this.method_28() != null)
					{
						this.method_28().Reset();
					}
					for (int j = 0; j < num; j++)
					{
						GClass1357 gclass2 = this.list_2[j];
						if (!gclass2.method_7())
						{
							GEnum273 genum = gclass2.Update();
							if (genum != (GEnum273)0)
							{
								if (genum == (GEnum273)2)
								{
									this.list_2.RemoveAt(j--);
									num--;
									if (this.bool_4 && gclass2.genum263_0 != (GEnum263)0 && this.bool_13)
									{
										this.stack_0.Push(gclass2);
									}
									else
									{
										gclass2.Dispose();
									}
								}
							}
							else
							{
								if (!gclass2.CanBatch())
								{
									this.method_33(false);
								}
								if (gstruct != gclass2.method_3())
								{
									this.method_28().method_5();
									gstruct = gclass2.method_3();
									GControl1.smethod_14(new Rectangle?(new Rectangle(GControl1.rectangle_1.Left + gstruct.GetLeft(), GControl1.rectangle_1.Top + GClass1187.gclass1433_0.int_1 - gstruct.GetBottom(), gstruct.Width, gstruct.Height)));
								}
								gclass2.Draw();
							}
						}
					}
					if (this.bool_14)
					{
						this.method_29(false);
					}
					this.method_33(true);
					GControl1.smethod_14(null);
					this.int_1 = 0;
					return true;
				}
				catch (Exception ex)
				{
					try
					{
						this.method_33(true);
					}
					catch
					{
					}
					if (ex is InvalidOperationException)
					{
						int num4 = this.int_1 + 1;
						this.int_1 = num4;
						if (num4 <= 1)
						{
							return true;
						}
					}
					throw;
				}
			}
			return false;
		}
		return true;
	}

	// Token: 0x06004CDB RID: 19675 RVA: 0x001F0370 File Offset: 0x001EE570
	internal void method_22()
	{
		GClass1405.GClass1409 gclass = new GClass1405.GClass1409();
		gclass.gclass1405_0 = this;
		if (this.bool_1)
		{
			if (GClass1187.int_2 != this.int_0)
			{
				gclass.int_0 = GClass1187.int_2 - this.int_0;
				this.list_2.FindAll(new Predicate<GClass1357>(GClass1405.GClass1407.spriteLayerCallbacks.method_1)).ForEach(new Action<GClass1357>(gclass.method_0));
			}
			this.bool_1 = false;
		}
	}

	// Token: 0x06004CDC RID: 19676 RVA: 0x001F03E4 File Offset: 0x001EE5E4
	internal void method_23<T>(T gparam_0) where T : GClass1357
	{
		if (gparam_0 != null && gparam_0.bool_3 && !gparam_0.method_7())
		{
			GClass1360 gclass = gparam_0 as GClass1360;
			if (gclass != null)
			{
				if (gclass.bool_1)
				{
					if (GClass1340.smethod_0() && (this.gclass1360_1 == null || gclass.float_4 < this.gclass1360_1.float_4) && gclass.ContainsPoint(GClass1340.smethod_20(), 0) && (!this.bool_7 || this.gstruct182_3.method_7(GClass1340.smethod_16())))
					{
						if (this.gclass1360_1 != null)
						{
							this.gclass1360_1.SetHovered(false);
						}
						this.gclass1360_1 = gclass;
						return;
					}
					if (gclass.IsHovered())
					{
						gclass.SetHovered(false);
						return;
					}
				}
				else if (gclass.IsHovered())
				{
					gclass.SetHovered(false);
				}
				return;
			}
		}
	}

	// Token: 0x06004CDD RID: 19677 RVA: 0x0003417A File Offset: 0x0003237A
	internal static int smethod_0(GClass1360 gclass1360_2)
	{
		if (gclass1360_2.genum263_0 != (GEnum263)0)
		{
			return GClass1519.int_4;
		}
		return GClass1187.int_2;
	}

	// Token: 0x06004CDE RID: 19678 RVA: 0x001F04BC File Offset: 0x001EE6BC
	internal void method_24(List<GClass1357> list_3)
	{
		if (list_3 == null || list_3.Count == 0)
		{
			return;
		}
		List<GClass1357> list = new List<GClass1357>(list_3);
		list.RemoveAll(new Predicate<GClass1357>(GClass1405.GClass1407.spriteLayerCallbacks.method_2));
		if (this.list_2.Count == 0)
		{
			this.list_2.AddRange(list);
			return;
		}
		int num = this.list_2.BinarySearch(list[list.Count - 1], this.gclass1356_0);
		if (num < 0)
		{
			num = ~num;
		}
		List<GClass1357> range = this.list_2.GetRange(num, this.list_2.Count - num);
		this.list_2.RemoveRange(num, this.list_2.Count - num);
		this.list_2.AddRange(list);
		this.list_2.AddRange(range);
	}

	// Token: 0x06004CDF RID: 19679 RVA: 0x0003599C File Offset: 0x00033B9C
	internal void method_25(GStruct182 gstruct182_4)
	{
		this.bool_3 = true;
		this.bool_7 = true;
		this.gstruct182_2 = gstruct182_4;
	}

	// Token: 0x06004CE0 RID: 19680 RVA: 0x000359B3 File Offset: 0x00033BB3
	internal static void smethod_1()
	{
		GClass1405.int_4 = (GClass1405.int_4 + 1) % GClass1405.smethod_5();
	}

	// Token: 0x06004CE1 RID: 19681 RVA: 0x000359C7 File Offset: 0x00033BC7
	internal void method_26()
	{
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_36), true);
	}

	// Token: 0x06004CE2 RID: 19682 RVA: 0x000359E1 File Offset: 0x00033BE1
	internal static float smethod_2(float float_6)
	{
		return float_6 % 1999999f / 10000000f;
	}

	// Token: 0x06004CE3 RID: 19683 RVA: 0x000359F0 File Offset: 0x00033BF0
	internal static float smethod_3(float float_6)
	{
		return 0.8f + float_6 % 6000000f / 30000000f;
	}

	// Token: 0x06004CE4 RID: 19684 RVA: 0x00035A05 File Offset: 0x00033C05
	internal static float smethod_4(float float_6)
	{
		return 0.8f - float_6 % 6000000f / 10000000f;
	}

	// Token: 0x06004CE5 RID: 19685 RVA: 0x00035A1A File Offset: 0x00033C1A
	private static int smethod_5()
	{
		if (!GClass1486.gclass1491_157)
		{
			return 3;
		}
		return 1;
	}

	// Token: 0x06004CE6 RID: 19686 RVA: 0x001F0588 File Offset: 0x001EE788
	internal GClass1426<GStruct140>[] method_27()
	{
		if (this.gclass1426_0 == null || this.gclass1426_0.Length != GClass1405.smethod_5())
		{
			int num = 0;
			for (;;)
			{
				int num2 = num;
				GClass1426<GStruct140>[] array = this.gclass1426_0;
				if (num2 >= ((array == null) ? 0 : array.Length))
				{
					break;
				}
				GClass1426<GStruct140> gclass = this.gclass1426_0[num];
				if (gclass != null)
				{
					gclass.method_2();
				}
				num++;
			}
			this.gclass1426_0 = new GClass1426<GStruct140>[GClass1405.smethod_5()];
		}
		return this.gclass1426_0;
	}

	// Token: 0x06004CE7 RID: 19687 RVA: 0x00035A2B File Offset: 0x00033C2B
	internal GClass1426<GStruct140> method_28()
	{
		return this.method_27()[GClass1405.int_4];
	}

	// Token: 0x06004CE8 RID: 19688 RVA: 0x001F05F0 File Offset: 0x001EE7F0
	internal void method_29(bool bool_18)
	{
		GEnum269 genum = (!bool_18) ? ((GEnum269)1) : ((GEnum269)2);
		if (this.genum269_0 != genum || !this.bool_14)
		{
			this.genum269_0 = genum;
			this.method_32(true);
		}
	}

	// Token: 0x06004CE9 RID: 19689 RVA: 0x00035A39 File Offset: 0x00033C39
	internal void method_30()
	{
		this.method_32(true);
	}

	// Token: 0x06004CEA RID: 19690 RVA: 0x00035A42 File Offset: 0x00033C42
	internal void method_31()
	{
		this.method_33(true);
	}

	// Token: 0x06004CEB RID: 19691 RVA: 0x001F0624 File Offset: 0x001EE824
	private void method_32(bool bool_18)
	{
		if (this.bool_14 && !bool_18)
		{
			return;
		}
		this.method_33(false);
		int num = GClass1614.smethod_17(this.list_2.Count, 1, 100);
		if (this.method_28() == null || this.method_28().method_0() < num)
		{
			for (int i = 0; i < this.method_27().Length; i++)
			{
				this.method_27()[i] = new GClass1427<GStruct140>(num * 2, 500);
			}
		}
		if (this.genum269_0 == (GEnum269)2)
		{
			GControl1.smethod_22(770, 1);
		}
		else
		{
			GControl1.smethod_22(770, 771);
		}
		this.bool_14 = true;
		GClass1405.gclass1405_0 = this;
		GClass1417.float_1 = this.float_3;
	}

	// Token: 0x06004CEC RID: 19692 RVA: 0x00035A4B File Offset: 0x00033C4B
	private void method_33(bool bool_18)
	{
		if (bool_18)
		{
			GClass1405.gclass1405_0 = null;
		}
		if (this.bool_14)
		{
			this.method_28().method_5();
			this.bool_14 = false;
			GClass1417.float_1 = 1f;
		}
	}

	// Token: 0x06004CED RID: 19693 RVA: 0x001F06D4 File Offset: 0x001EE8D4
	internal static GClass1405 smethod_6()
	{
		GClass1405 gclass = null;
		List<GClass1405> obj = GClass1405.list_0;
		GClass1405 result;
		lock (obj)
		{
			for (int i = GClass1405.list_0.Count - 1; i >= 0; i--)
			{
				GClass1405 gclass2 = GClass1405.list_0[i];
				if (gclass2.method_20(true, gclass != null))
				{
					gclass = gclass2;
				}
			}
			for (int j = GClass1405.list_0.Count - 1; j >= 0; j--)
			{
				GClass1405 gclass3 = GClass1405.list_0[j];
				if (gclass3.method_20(false, gclass != null))
				{
					gclass = gclass3;
				}
			}
			result = gclass;
		}
		return result;
	}

	// Token: 0x06004CEE RID: 19694 RVA: 0x001F0784 File Offset: 0x001EE984
	internal static void smethod_7()
	{
		List<GClass1405> obj = GClass1405.list_0;
		lock (obj)
		{
			GClass1405.list_0.ForEach(new Action<GClass1405>(GClass1405.GClass1407.spriteLayerCallbacks.method_3));
		}
		GClass1405.bool_16 = false;
	}

	// Token: 0x06004CEF RID: 19695 RVA: 0x00035A7A File Offset: 0x00033C7A
	internal static void smethod_8(bool bool_18)
	{
		if (!bool_18 || !GClass1405.bool_16)
		{
			GClass1405.bool_16 = true;
			GClass1405 gclass = GClass1405.smethod_6();
			if (gclass == null)
			{
				return;
			}
			gclass.method_34(bool_18);
		}
	}

	// Token: 0x06004CF0 RID: 19696 RVA: 0x001F07E0 File Offset: 0x001EE9E0
	private void method_34(bool bool_18)
	{
		if (this.float_0 == 0f || this.long_0 < GClass1187.long_1 - 1L)
		{
			this.bool_17 = true;
			return;
		}
		GClass1360 gclass = this.gclass1360_1;
		this.method_9();
		int count = this.list_2.Count;
		if (bool_18 && this.bool_17)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			this.method_23<GClass1357>(this.list_2[i]);
		}
		this.bool_17 = true;
		if (gclass != null && gclass != this.gclass1360_1)
		{
			gclass.SetHovered(false);
		}
		if (this.gclass1360_1 != null && this.bool_6 && GClass1405.gclass1360_0 == null && this.gclass1360_1.bool_1 && this.gclass1360_1.bool_3 && GClass1340.smethod_5() != GEnum103.Pressed)
		{
			if (this.gclass1360_1.method_0(false))
			{
				GClass1328.bool_29 = true;
			}
			GClass1405.gclass1360_0 = this.gclass1360_1;
		}
	}

	// Token: 0x06004CF1 RID: 19697 RVA: 0x00035A9C File Offset: 0x00033C9C
	private void method_35()
	{
		this.method_8(false);
	}

	// Token: 0x06004CF2 RID: 19698 RVA: 0x00035AA5 File Offset: 0x00033CA5
	private void method_36()
	{
		GClass1405.gclass1360_0 = null;
		this.bool_17 = false;
		GClass1405.bool_16 = false;
	}

	// Token: 0x04003928 RID: 14632
	internal static GClass1360 gclass1360_0;

	// Token: 0x04003929 RID: 14633
	internal static readonly object object_0 = new object();

	// Token: 0x0400392A RID: 14634
	internal static List<GClass1405> list_0 = new List<GClass1405>();

	// Token: 0x0400392B RID: 14635
	private readonly GClass1356 gclass1356_0 = new GClass1356();

	// Token: 0x0400392C RID: 14636
	internal float float_0 = 1f;

	// Token: 0x0400392D RID: 14637
	internal bool bool_0;

	// Token: 0x0400392E RID: 14638
	internal float float_1;

	// Token: 0x0400392F RID: 14639
	internal float float_2;

	// Token: 0x04003930 RID: 14640
	internal int int_0 = GClass1187.int_2;

	// Token: 0x04003931 RID: 14641
	internal bool bool_1 = true;

	// Token: 0x04003932 RID: 14642
	internal bool bool_2;

	// Token: 0x04003933 RID: 14643
	internal long long_0;

	// Token: 0x04003934 RID: 14644
	public float float_3 = 1f;

	// Token: 0x04003935 RID: 14645
	internal float float_4;

	// Token: 0x04003936 RID: 14646
	private bool bool_3;

	// Token: 0x04003937 RID: 14647
	internal bool bool_4;

	// Token: 0x04003938 RID: 14648
	private bool bool_5;

	// Token: 0x04003939 RID: 14649
	private int int_1;

	// Token: 0x0400393A RID: 14650
	private readonly List<GClass1357> list_1 = new List<GClass1357>();

	// Token: 0x0400393B RID: 14651
	private readonly Stack<GClass1357> stack_0 = new Stack<GClass1357>();

	// Token: 0x0400393C RID: 14652
	private readonly Queue<GClass1357> queue_0 = new Queue<GClass1357>();

	// Token: 0x0400393D RID: 14653
	internal bool bool_6 = true;

	// Token: 0x0400393E RID: 14654
	internal GClass1360 gclass1360_1;

	// Token: 0x0400393F RID: 14655
	internal bool bool_7;

	// Token: 0x04003940 RID: 14656
	internal bool bool_8 = true;

	// Token: 0x04003941 RID: 14657
	internal Class49 class49_0;

	// Token: 0x04003942 RID: 14658
	internal bool bool_9;

	// Token: 0x04003943 RID: 14659
	internal readonly List<GClass1357> list_2 = new List<GClass1357>();

	// Token: 0x04003944 RID: 14660
	internal GStruct84 gstruct84_0 = GStruct84.Zero;

	// Token: 0x04003945 RID: 14661
	internal GStruct84 gstruct84_1 = GStruct84.Zero;

	// Token: 0x04003946 RID: 14662
	internal static GStruct182 gstruct182_0 = new GStruct182(0f, 0f, 640f, 480f);

	// Token: 0x04003947 RID: 14663
	internal static GStruct182 gstruct182_1 = new GStruct182(0f, 0f, 640f, 480f);

	// Token: 0x04003948 RID: 14664
	internal GStruct84 gstruct84_2 = GStruct84.Zero;

	// Token: 0x04003949 RID: 14665
	internal GStruct182 gstruct182_2 = new GStruct182(0f, 0f, 640f, 480f);

	// Token: 0x0400394A RID: 14666
	internal GStruct182 gstruct182_3;

	// Token: 0x0400394B RID: 14667
	internal GStruct83 gstruct83_0;

	// Token: 0x0400394C RID: 14668
	internal bool bool_10;

	// Token: 0x0400394D RID: 14669
	internal float float_5 = -1f;

	// Token: 0x0400394E RID: 14670
	internal static int int_2;

	// Token: 0x0400394F RID: 14671
	internal static GClass1405 gclass1405_0;

	// Token: 0x04003950 RID: 14672
	private bool bool_11;

	// Token: 0x04003951 RID: 14673
	public bool bool_12;

	// Token: 0x04003952 RID: 14674
	internal int int_3;

	// Token: 0x04003953 RID: 14675
	internal bool bool_13;

	// Token: 0x04003954 RID: 14676
	private GEnum269 genum269_0;

	// Token: 0x04003955 RID: 14677
	private bool bool_14;

	// Token: 0x04003956 RID: 14678
	internal bool bool_15;

	// Token: 0x04003957 RID: 14679
	private static int int_4;

	// Token: 0x04003958 RID: 14680
	private GClass1426<GStruct140>[] gclass1426_0;

	// Token: 0x04003959 RID: 14681
	private static bool bool_16;

	// Token: 0x0400395A RID: 14682
	private bool bool_17;

	// Token: 0x02000ACC RID: 2764
	public sealed class GClass1406
	{
		// Token: 0x0400395B RID: 14683
		public object object_0;
	}

	// Token: 0x02000ACD RID: 2765
	[Serializable]
	public sealed class GClass1407
	{
		// Token: 0x06004CF5 RID: 19701 RVA: 0x00035ABA File Offset: 0x00033CBA
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.Dispose();
		}

		// Token: 0x06004CF6 RID: 19702 RVA: 0x00035AC2 File Offset: 0x00033CC2
		internal bool method_1(GClass1357 gclass1357_0)
		{
			return gclass1357_0.genum263_0 == (GEnum263)0;
		}

		// Token: 0x06004CF7 RID: 19703 RVA: 0x0003563A File Offset: 0x0003383A
		internal bool method_2(GClass1357 gclass1357_0)
		{
			return gclass1357_0 == null;
		}

		// Token: 0x06004CF8 RID: 19704 RVA: 0x00035ACD File Offset: 0x00033CCD
		internal void method_3(GClass1405 gclass1405_0)
		{
			gclass1405_0.method_26();
		}

		// Token: 0x0400395C RID: 14684
		public static readonly GClass1405.GClass1407 spriteLayerCallbacks = new GClass1405.GClass1407();

		// Token: 0x0400395D RID: 14685
		public static Action<GClass1357> action;

		// Token: 0x0400395E RID: 14686
		public static Predicate<GClass1357> predicate;

		// Token: 0x0400395F RID: 14687
		public static Predicate<GClass1357> predicate2;

		// Token: 0x04003960 RID: 14688
		public static Action<GClass1405> action2;
	}

	// Token: 0x02000ACE RID: 2766
	public sealed class GClass1408
	{
		// Token: 0x04003961 RID: 14689
		public object object_0;
	}

	// Token: 0x02000ACF RID: 2767
	public sealed class GClass1409
	{
		// Token: 0x06004CFC RID: 19708 RVA: 0x00035AE1 File Offset: 0x00033CE1
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.list_0.ForEach(new Action<GClass1413>(this.method_1));
		}

		// Token: 0x06004CFD RID: 19709 RVA: 0x001F0934 File Offset: 0x001EEB34
		internal void method_1(GClass1413 gclass1413_0)
		{
			if (gclass1413_0.int_0 - this.gclass1405_0.int_0 <= 5000)
			{
				gclass1413_0.int_0 += this.int_0;
				gclass1413_0.int_1 += this.int_0;
			}
		}

		// Token: 0x04003962 RID: 14690
		public GClass1405 gclass1405_0;

		// Token: 0x04003963 RID: 14691
		public int int_0;

		// Token: 0x04003964 RID: 14692
		public Action<GClass1413> action_0;
	}
}
