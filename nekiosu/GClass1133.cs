using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200085C RID: 2140
public abstract class GClass1133 : GClass1132
{
	// Token: 0x06003E0A RID: 15882 RVA: 0x0002C843 File Offset: 0x0002AA43
	protected GClass1133(GClass1051 gclass1051_1) : base(gclass1051_1)
	{
	}

	// Token: 0x06003E0B RID: 15883 RVA: 0x0019752C File Offset: 0x0019572C
	protected void method_9(List<GClass1142> list_1, GClass1155[] gclass1155_0)
	{
		Class117 @class = this.class117_0;
		if (@class != null && this.list_0 != null && this.list_0.Count != 0)
		{
			@class.list_0.Clear();
			@class.list_1.Clear();
			@class.list_0.AddRange(from gclass1142_0 in list_1
			select gclass1142_0.double_1 * this.double_0);
			@class.list_1.AddRange(from gclass1155_0 in gclass1155_
			select gclass1155_0.method_1().ToArray<double>());
			@class.double_0 = (double)this.list_0.Min((GClass1056 gclass1056_0) => gclass1056_0.int_0);
			@class.double_1 = (double)this.list_0.Max((GClass1056 gclass1056_0) => gclass1056_0.int_1);
			@class.double_2 = this.double_0;
			return;
		}
	}

	// Token: 0x06003E0C RID: 15884 RVA: 0x0002C84C File Offset: 0x0002AA4C
	protected virtual int GetSectionLength()
	{
		return 400;
	}

	// Token: 0x06003E0D RID: 15885 RVA: 0x0001502D File Offset: 0x0001322D
	protected override bool Method1820()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003E0E RID: 15886 RVA: 0x00197634 File Offset: 0x00195834
	protected GClass1127 method_10()
	{
		GClass1155[] array = this.CreateSkills(this.gclass1095_0.gclass615_0);
		if (!GClass14.ListHasItems<GClass1056>(this.list_0))
		{
			return this.CreateDifficultyAttributes(array);
		}
		List<GClass1142> list = this.SortObjects(this.CreateDifficultyHitObjects()).ToList<GClass1142>();
		double num = (double)this.GetSectionLength() * this.double_0;
		Math.Ceiling((double)this.list_0.First<GClass1056>().int_0 / num);
		foreach (GClass1142 gclass1142_ in list)
		{
			GClass1155[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].method_0(gclass1142_);
			}
			this.OnObjectProcessed(gclass1142_, array);
		}
		this.method_9(list, array);
		return this.CreateDifficultyAttributes(array);
	}

	// Token: 0x06003E0F RID: 15887 RVA: 0x0002C853 File Offset: 0x0002AA53
	protected virtual IEnumerable<GClass1142> SortObjects(IEnumerable<GClass1142> ienumerable_0)
	{
		return ienumerable_0.OrderBy(new Func<GClass1142, int>(GClass1133.GClass1170.instance.method_0));
	}

	// Token: 0x06003E10 RID: 15888 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void OnObjectProcessed(GClass1142 gclass1142_0, GClass1155[] gclass1155_0)
	{
	}

	// Token: 0x06003E11 RID: 15889
	protected abstract GClass1127 CreateDifficultyAttributes(GClass1155[] gclass1155_0);

	// Token: 0x06003E12 RID: 15890
	protected abstract IEnumerable<GClass1142> CreateDifficultyHitObjects();

	// Token: 0x06003E13 RID: 15891
	protected abstract GClass1155[] CreateSkills(GEnum148 genum148_0);

	// Token: 0x04002D7B RID: 11643
	internal Class117 class117_0;

	// Token: 0x0200085D RID: 2141
	[Serializable]
	public sealed class GClass1170
	{
		// Token: 0x06003E15 RID: 15893 RVA: 0x0002C87A File Offset: 0x0002AA7A
		internal int method_0(GClass1142 gclass1142_0)
		{
			return gclass1142_0.gclass1056_0.int_0;
		}

		// Token: 0x04002D7C RID: 11644
		public static readonly GClass1133.GClass1170 instance = new GClass1133.GClass1170();

		// Token: 0x04002D7D RID: 11645
		public static Func<GClass1142, int> func;
	}
}
