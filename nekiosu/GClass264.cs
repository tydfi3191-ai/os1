using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x020001E6 RID: 486
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(2)]
public sealed class GClass264 : GClass263
{
	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06000F64 RID: 3940 RVA: 0x00010294 File Offset: 0x0000E494
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	internal GDelegate46<object> RecoveredType10454652
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			if (this.parameterizedCreator == null && this.parameterizedConstructor != null)
			{
				this.parameterizedCreator = GClass259.GetReflectionDelegateFactory().Method9974(this.parameterizedConstructor);
			}
			return this.parameterizedCreator;
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x06000F65 RID: 3941 RVA: 0x000102C8 File Offset: 0x0000E4C8
	// (set) Token: 0x06000F66 RID: 3942 RVA: 0x000102D0 File Offset: 0x0000E4D0
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	public GDelegate46<object> RecoveredType10454653
	{
		[return: GAttribute17(new byte[]
		{
			2,
			1
		})]
		get
		{
			return this.overrideCreator;
		}
		[param: GAttribute17(new byte[]
		{
			2,
			1
		})]
		set
		{
			this.overrideCreator = value;
			this.SetCanDeserialize(true);
		}
	}

	// Token: 0x06000F67 RID: 3943 RVA: 0x00063D80 File Offset: 0x00061F80
	[GAttribute18(1)]
	public GClass264(Type type_0) : base(type_0)
	{
		this._recoveredType17440783 = (GEnum44)2;
		this.isArrayLike = (base.GetCreatedType().IsArray || (this.nonNullableUnderlyingType.Method6705() && this.nonNullableUnderlyingType.GetGenericTypeDefinition().FullName == "System.Linq.EmptyPartition`1"));
		bool flag;
		Type type;
		if (this.GetIsArrayLike())
		{
			this.collectionItemType = GClass279.GetCollectionItemType(base.GetUnderlyingType());
			this.flag5 = true;
			this.genericCollectionDefinitionType = typeof(List<>).MakeGenericType(new Type[]
			{
				this.GetCollectionItemType()
			});
			flag = true;
			this.isMultidimensionalArray = (base.GetCreatedType().IsArray && base.GetUnderlyingType().GetArrayRank() > 1);
		}
		else if (typeof(IList).IsAssignableFrom(this.nonNullableUnderlyingType))
		{
			if (GClass279.Method3895(this.nonNullableUnderlyingType, typeof(ICollection<>), out this.genericCollectionDefinitionType))
			{
				this.collectionItemType = this.genericCollectionDefinitionType.GetGenericArguments()[0];
			}
			else
			{
				this.collectionItemType = GClass279.GetCollectionItemType(this.nonNullableUnderlyingType);
			}
			if (this.nonNullableUnderlyingType == typeof(IList))
			{
				base.SetCreatedType(typeof(List<object>));
			}
			if (this.GetCollectionItemType() != null)
			{
				this.parameterizedConstructor = GClass131.Method3168(this.nonNullableUnderlyingType, this.GetCollectionItemType());
			}
			this.flag5 = GClass279.Method3897(this.nonNullableUnderlyingType, typeof(ReadOnlyCollection<>));
			flag = true;
		}
		else if (GClass279.Method3895(this.nonNullableUnderlyingType, typeof(ICollection<>), out this.genericCollectionDefinitionType))
		{
			this.collectionItemType = this.genericCollectionDefinitionType.GetGenericArguments()[0];
			if (GClass279.IsGenericTypeOf(this.nonNullableUnderlyingType, typeof(ICollection<>)) || GClass279.IsGenericTypeOf(this.nonNullableUnderlyingType, typeof(IList<>)))
			{
				base.SetCreatedType(typeof(List<>).MakeGenericType(new Type[]
				{
					this.GetCollectionItemType()
				}));
			}
			if (GClass279.IsGenericTypeOf(this.nonNullableUnderlyingType, typeof(ISet<>)))
			{
				base.SetCreatedType(typeof(HashSet<>).MakeGenericType(new Type[]
				{
					this.GetCollectionItemType()
				}));
			}
			this.parameterizedConstructor = GClass131.Method3168(this.nonNullableUnderlyingType, this.GetCollectionItemType());
			flag = true;
			this.flag11 = true;
		}
		else if (GClass279.Method3895(this.nonNullableUnderlyingType, typeof(IEnumerable<>), out type))
		{
			this.collectionItemType = type.GetGenericArguments()[0];
			if (GClass279.IsGenericTypeOf(base.GetUnderlyingType(), typeof(IEnumerable<>)))
			{
				base.SetCreatedType(typeof(List<>).MakeGenericType(new Type[]
				{
					this.GetCollectionItemType()
				}));
			}
			this.parameterizedConstructor = GClass131.Method3168(this.nonNullableUnderlyingType, this.GetCollectionItemType());
			this.ConfigureFSharpListCreator(this.nonNullableUnderlyingType);
			if (this.nonNullableUnderlyingType.Method6705() && this.nonNullableUnderlyingType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
			{
				this.genericCollectionDefinitionType = type;
				this.flag5 = false;
				this.flag11 = false;
				flag = true;
			}
			else
			{
				this.genericCollectionDefinitionType = typeof(List<>).MakeGenericType(new Type[]
				{
					this.GetCollectionItemType()
				});
				this.flag5 = true;
				this.flag11 = true;
				flag = this.Method5836();
			}
		}
		else
		{
			flag = false;
			this.flag11 = true;
		}
		this.SetCanDeserialize(flag);
		Type createdType;
		GDelegate46<object> gdelegate;
		if (this.GetCollectionItemType() != null && GClass326.Method7896(this.nonNullableUnderlyingType, this.GetCollectionItemType(), out createdType, out gdelegate))
		{
			base.SetCreatedType(createdType);
			this.parameterizedCreator = gdelegate;
			this.flag5 = true;
			this.SetCanDeserialize(true);
		}
	}

	// Token: 0x06000F68 RID: 3944 RVA: 0x000102E0 File Offset: 0x0000E4E0
	public Type GetCollectionItemType()
	{
		return this.collectionItemType;
	}

	// Token: 0x06000F69 RID: 3945 RVA: 0x000102E8 File Offset: 0x0000E4E8
	public bool GetIsMultidimensionalArray()
	{
		return this.isMultidimensionalArray;
	}

	// Token: 0x06000F6A RID: 3946 RVA: 0x000102F0 File Offset: 0x0000E4F0
	internal bool GetIsArrayLike()
	{
		return this.isArrayLike;
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x000102F8 File Offset: 0x0000E4F8
	internal bool GetFlag4646_5831()
	{
		return this.flag11;
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x00010300 File Offset: 0x0000E500
	internal bool GetCanDeserialize()
	{
		return this.canDeserialize;
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x00010308 File Offset: 0x0000E508
	private void SetCanDeserialize(bool bool_0)
	{
		this.canDeserialize = bool_0;
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x00010311 File Offset: 0x0000E511
	public bool GetFlag4651_5834()
	{
		return this.flag13;
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x00010319 File Offset: 0x0000E519
	public void SetFlag4651_5835(bool bool_0)
	{
		this.flag13 = bool_0;
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x00010322 File Offset: 0x0000E522
	internal bool Method5836()
	{
		return this.GetFlag4651_5834() || this.parameterizedCreator != null || this.parameterizedConstructor != null;
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x00064150 File Offset: 0x00062350
	[GAttribute18(1)]
	internal GInterface9 CreateWrapper(object object_0)
	{
		if (this.genericWrapperCreator == null)
		{
			this.genericWrapperType = typeof(GClass218<>).MakeGenericType(new Type[]
			{
				this.GetCollectionItemType()
			});
			Type type = (GClass279.Method3897(this.genericCollectionDefinitionType, typeof(List<>)) || this.genericCollectionDefinitionType.GetGenericTypeDefinition() == typeof(IEnumerable<>)) ? typeof(ICollection<>).MakeGenericType(new Type[]
			{
				this.GetCollectionItemType()
			}) : this.genericCollectionDefinitionType;
			ConstructorInfo constructor = this.genericWrapperType.GetConstructor(new Type[]
			{
				type
			});
			this.genericWrapperCreator = GClass259.GetReflectionDelegateFactory().Method9974(constructor);
		}
		return (GInterface9)this.genericWrapperCreator(new object[]
		{
			object_0
		});
	}

	// Token: 0x06000F72 RID: 3954 RVA: 0x00064228 File Offset: 0x00062428
	[GAttribute18(1)]
	internal IList CreateTemporaryCollection()
	{
		if (this.genericTemporaryCollectionCreator == null)
		{
			Type type = (this.GetIsMultidimensionalArray() || this.GetCollectionItemType() == null) ? typeof(object) : this.GetCollectionItemType();
			Type type_ = typeof(List<>).MakeGenericType(new Type[]
			{
				type
			});
			this.genericTemporaryCollectionCreator = GClass259.GetReflectionDelegateFactory().Method9977<object>(type_);
		}
		return (IList)this.genericTemporaryCollectionCreator();
	}

	// Token: 0x06000F73 RID: 3955 RVA: 0x00010342 File Offset: 0x0000E542
	[GAttribute18(1)]
	private void ConfigureFSharpListCreator(Type type_0)
	{
		if (!this.Method5836() && type_0.Name == "FSharpList`1")
		{
			GClass144.Method4454(type_0.Method6708());
			this.parameterizedCreator = GClass144.GetRecoveredType07893454_4445().Method4457(this.GetCollectionItemType());
		}
	}

	// Token: 0x04000773 RID: 1907
	private readonly Type collectionItemType;

	// Token: 0x04000774 RID: 1908
	private readonly bool isMultidimensionalArray;

	// Token: 0x04000775 RID: 1909
	private readonly Type genericCollectionDefinitionType;

	// Token: 0x04000776 RID: 1910
	private Type genericWrapperType;

	// Token: 0x04000777 RID: 1911
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> genericWrapperCreator;

	// Token: 0x04000778 RID: 1912
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private Func<object> genericTemporaryCollectionCreator;

	// Token: 0x04000779 RID: 1913
	private readonly bool isArrayLike;

	// Token: 0x0400077A RID: 1914
	private readonly bool flag11;

	// Token: 0x0400077B RID: 1915
	private bool canDeserialize;

	// Token: 0x0400077C RID: 1916
	private readonly ConstructorInfo parameterizedConstructor;

	// Token: 0x0400077D RID: 1917
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> parameterizedCreator;

	// Token: 0x0400077E RID: 1918
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private GDelegate46<object> overrideCreator;

	// Token: 0x0400077F RID: 1919
	private bool flag13;
}
