using System;

// Token: 0x02000285 RID: 645
public sealed class GClass360
{
	// Token: 0x060013D9 RID: 5081 RVA: 0x00012BA2 File Offset: 0x00010DA2
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GDelegate51 gdelegate51_0)
	{
		return GClass360.Method8759(ginterface28_0, gclass347_0, gdelegate51_0, null);
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x00012BAD File Offset: 0x00010DAD
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GDelegate51 gdelegate51_0, GEnum59 genum59_0)
	{
		return GClass360.Method8759(ginterface28_0, gclass347_0, gdelegate51_0, null, genum59_0);
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x00012BB9 File Offset: 0x00010DB9
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GClass361 gclass361_0, GDelegate51 gdelegate51_0)
	{
		return GClass360.Method8759(ginterface28_0, gclass347_0, gclass361_0, gdelegate51_0, null);
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x000720BC File Offset: 0x000702BC
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GDelegate51 gdelegate51_0, object object_0)
	{
		GClass360.ValidateCallback(gdelegate51_0);
		GClass361 gclass = new GClass361();
		gclass.SetFlag7369_9482(gclass347_0.GetFlag5787_7488());
		gclass.SetFlag7370_9484(gclass347_0.GetFlag5788_7490());
		gclass.SetPostExecuteWorkItemCallback(gclass347_0.GetRecoveredType18075791_7496());
		gclass.SetCallToPostExecute(gclass347_0.GetRecoveredType13395790_7494());
		gclass.SetFlag7371_9486(gclass347_0.GetFlag5789_7492());
		gclass.SetWorkItemPriority(gclass347_0.GetRecoveredType16945793_7500());
		return new GClass351(ginterface28_0, gclass, gdelegate51_0, object_0);
	}

	// Token: 0x060013DD RID: 5085 RVA: 0x00072128 File Offset: 0x00070328
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GDelegate51 gdelegate51_0, object object_0, GEnum59 genum59_0)
	{
		GClass360.ValidateCallback(gdelegate51_0);
		GClass361 gclass = new GClass361();
		gclass.SetFlag7369_9482(gclass347_0.GetFlag5787_7488());
		gclass.SetFlag7370_9484(gclass347_0.GetFlag5788_7490());
		gclass.SetPostExecuteWorkItemCallback(gclass347_0.GetRecoveredType18075791_7496());
		gclass.SetCallToPostExecute(gclass347_0.GetRecoveredType13395790_7494());
		gclass.SetFlag7371_9486(gclass347_0.GetFlag5789_7492());
		gclass.SetWorkItemPriority(genum59_0);
		return new GClass351(ginterface28_0, gclass, gdelegate51_0, object_0);
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x00012BC5 File Offset: 0x00010DC5
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GClass361 gclass361_0, GDelegate51 gdelegate51_0, object object_0)
	{
		GClass360.ValidateCallback(gdelegate51_0);
		GClass360.ValidateCallback(gclass361_0.GetPostExecuteWorkItemCallback());
		return new GClass351(ginterface28_0, new GClass361(gclass361_0), gdelegate51_0, object_0);
	}

	// Token: 0x060013DF RID: 5087 RVA: 0x00072190 File Offset: 0x00070390
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GDelegate51 gdelegate51_0, object object_0, GDelegate53 gdelegate53_0)
	{
		GClass360.ValidateCallback(gdelegate51_0);
		GClass360.ValidateCallback(gdelegate53_0);
		GClass361 gclass = new GClass361();
		gclass.SetFlag7369_9482(gclass347_0.GetFlag5787_7488());
		gclass.SetFlag7370_9484(gclass347_0.GetFlag5788_7490());
		gclass.SetPostExecuteWorkItemCallback(gdelegate53_0);
		gclass.SetCallToPostExecute(gclass347_0.GetRecoveredType13395790_7494());
		gclass.SetFlag7371_9486(gclass347_0.GetFlag5789_7492());
		gclass.SetWorkItemPriority(gclass347_0.GetRecoveredType16945793_7500());
		return new GClass351(ginterface28_0, gclass, gdelegate51_0, object_0);
	}

	// Token: 0x060013E0 RID: 5088 RVA: 0x00072200 File Offset: 0x00070400
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GDelegate51 gdelegate51_0, object object_0, GDelegate53 gdelegate53_0, GEnum59 genum59_0)
	{
		GClass360.ValidateCallback(gdelegate51_0);
		GClass360.ValidateCallback(gdelegate53_0);
		GClass361 gclass = new GClass361();
		gclass.SetFlag7369_9482(gclass347_0.GetFlag5787_7488());
		gclass.SetFlag7370_9484(gclass347_0.GetFlag5788_7490());
		gclass.SetPostExecuteWorkItemCallback(gdelegate53_0);
		gclass.SetCallToPostExecute(gclass347_0.GetRecoveredType13395790_7494());
		gclass.SetFlag7371_9486(gclass347_0.GetFlag5789_7492());
		gclass.SetWorkItemPriority(genum59_0);
		return new GClass351(ginterface28_0, gclass, gdelegate51_0, object_0);
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x0007226C File Offset: 0x0007046C
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GDelegate51 gdelegate51_0, object object_0, GDelegate53 gdelegate53_0, GEnum58 genum58_0)
	{
		GClass360.ValidateCallback(gdelegate51_0);
		GClass360.ValidateCallback(gdelegate53_0);
		GClass361 gclass = new GClass361();
		gclass.SetFlag7369_9482(gclass347_0.GetFlag5787_7488());
		gclass.SetFlag7370_9484(gclass347_0.GetFlag5788_7490());
		gclass.SetPostExecuteWorkItemCallback(gdelegate53_0);
		gclass.SetCallToPostExecute(genum58_0);
		gclass.SetFlag7371_9486(gclass347_0.GetFlag5789_7492());
		gclass.SetWorkItemPriority(gclass347_0.GetRecoveredType16945793_7500());
		return new GClass351(ginterface28_0, gclass, gdelegate51_0, object_0);
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x000722D8 File Offset: 0x000704D8
	public static GClass351 Method8759(GInterface28 ginterface28_0, GClass347 gclass347_0, GDelegate51 gdelegate51_0, object object_0, GDelegate53 gdelegate53_0, GEnum58 genum58_0, GEnum59 genum59_0)
	{
		GClass360.ValidateCallback(gdelegate51_0);
		GClass360.ValidateCallback(gdelegate53_0);
		GClass361 gclass = new GClass361();
		gclass.SetFlag7369_9482(gclass347_0.GetFlag5787_7488());
		gclass.SetFlag7370_9484(gclass347_0.GetFlag5788_7490());
		gclass.SetPostExecuteWorkItemCallback(gdelegate53_0);
		gclass.SetCallToPostExecute(genum58_0);
		gclass.SetWorkItemPriority(genum59_0);
		gclass.SetFlag7371_9486(gclass347_0.GetFlag5789_7492());
		return new GClass351(ginterface28_0, gclass, gdelegate51_0, object_0);
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x00012BE7 File Offset: 0x00010DE7
	private static void ValidateCallback(Delegate delegate_0)
	{
		if (delegate_0 != null && delegate_0.GetInvocationList().Length > 1)
		{
			throw new NotSupportedException("SmartThreadPool doesn't support delegates chains");
		}
	}
}
