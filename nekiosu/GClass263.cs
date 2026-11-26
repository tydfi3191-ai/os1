using System;
using System.Runtime.InteropServices;

// Token: 0x020001E7 RID: 487
[GAttribute18(2)]
[GAttribute17(0)]
[ComVisible(false)]
public class GClass263 : GClass262
{
	// Token: 0x06000F74 RID: 3956 RVA: 0x000642A4 File Offset: 0x000624A4
	[GAttribute18(1)]
	internal GClass263(Type type_0) : base(type_0)
	{
		GAttribute0 attribute = GClass259.GetAttribute<GAttribute0>(type_0);
		if (attribute != null)
		{
			if (attribute.ItemConverterType != null)
			{
				this.SetItemConverter(GClass259.CreateJsonConverterInstance(attribute.ItemConverterType, attribute.ItemConverterParameters));
			}
			this.SetItemIsReference(attribute.itemIsReference);
			this.SetItemReferenceLoopHandling(attribute.itemReferenceLoopHandling);
			this.SetItemTypeNameHandling(attribute.itemTypeNameHandling);
		}
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x0001037F File Offset: 0x0000E57F
	internal GClass262 GetItemContract()
	{
		return this.itemContract;
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x00010387 File Offset: 0x0000E587
	internal void SetItemContract(GClass262 gclass262_0)
	{
		this.itemContract = gclass262_0;
		if (this.itemContract != null)
		{
			this.finalItemContract = (this.itemContract.GetUnderlyingType().Method6711() ? this.itemContract : null);
			return;
		}
		this.finalItemContract = null;
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x000103C1 File Offset: 0x0000E5C1
	internal GClass262 GetFinalItemContract()
	{
		return this.finalItemContract;
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x000103C9 File Offset: 0x0000E5C9
	public GClass470 GetItemConverter()
	{
		return this.itemConverter;
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x000103D1 File Offset: 0x0000E5D1
	public void SetItemConverter(GClass470 gclass470_0)
	{
		this.itemConverter = gclass470_0;
	}

	// Token: 0x06000F7A RID: 3962 RVA: 0x000103DA File Offset: 0x0000E5DA
	public bool? GetItemIsReference()
	{
		return this.itemIsReference;
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x000103E2 File Offset: 0x0000E5E2
	public void SetItemIsReference(bool? nullable_0)
	{
		this.itemIsReference = nullable_0;
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x000103EB File Offset: 0x0000E5EB
	public GEnum26? GetItemReferenceLoopHandling()
	{
		return this.itemReferenceLoopHandling;
	}

	// Token: 0x06000F7D RID: 3965 RVA: 0x000103F3 File Offset: 0x0000E5F3
	public void SetItemReferenceLoopHandling(GEnum26? nullable_0)
	{
		this.itemReferenceLoopHandling = nullable_0;
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x000103FC File Offset: 0x0000E5FC
	public GEnum30? GetItemTypeNameHandling()
	{
		return this.itemTypeNameHandling;
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x00010404 File Offset: 0x0000E604
	public void SetItemTypeNameHandling(GEnum30? nullable_0)
	{
		this.itemTypeNameHandling = nullable_0;
	}

	// Token: 0x04000780 RID: 1920
	private GClass262 itemContract;

	// Token: 0x04000781 RID: 1921
	private GClass262 finalItemContract;

	// Token: 0x04000782 RID: 1922
	private GClass470 itemConverter;

	// Token: 0x04000783 RID: 1923
	private bool? itemIsReference;

	// Token: 0x04000784 RID: 1924
	private GEnum26? itemReferenceLoopHandling;

	// Token: 0x04000785 RID: 1925
	private GEnum30? itemTypeNameHandling;
}
