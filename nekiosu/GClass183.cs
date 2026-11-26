using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;

// Token: 0x02000179 RID: 377
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass183<[GAttribute17(2)] TItem> : DynamicMetaObject
{
	// Token: 0x06000C7E RID: 3198 RVA: 0x0000E0E8 File Offset: 0x0000C2E8
	internal GClass183(Expression expression_0, TItem gparam_0, GClass179<TItem> gclass179_0) : base(expression_0, BindingRestrictions.Empty, gparam_0)
	{
		this._recoveredType16067540 = gclass179_0;
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x0000E103 File Offset: 0x0000C303
	private bool Method9573(string string_0)
	{
		return GClass279.IsMethodOverridden(this._recoveredType16067540.GetType(), typeof(GClass179<TItem>), string_0);
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x0005DE9C File Offset: 0x0005C09C
	public override DynamicMetaObject BindGetMember(GetMemberBinder binder)
	{
		GClass183<TItem>.GClass195 gclass = new GClass183<TItem>.GClass195();
		gclass._getMemberBinder7533 = binder;
		gclass._recoveredType16987534 = this;
		if (!this.Method9573("TryGetMember"))
		{
			return base.BindGetMember(gclass._getMemberBinder7533);
		}
		return this.Method9579("TryGetMember", gclass._getMemberBinder7533, GClass183<TItem>.Method9574(), new GClass183<TItem>.GDelegate48(gclass.Method9570), null);
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x0005DEFC File Offset: 0x0005C0FC
	public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
	{
		GClass183<TItem>.GClass193 gclass = new GClass183<TItem>.GClass193();
		gclass._setMemberBinder7527 = binder;
		gclass._recoveredType16987528 = this;
		gclass._dynamicMetaObject7529 = value;
		if (!this.Method9573("TrySetMember"))
		{
			return base.BindSetMember(gclass._setMemberBinder7527, gclass._dynamicMetaObject7529);
		}
		return this.Method9581("TrySetMember", gclass._setMemberBinder7527, GClass183<TItem>.Method9575(new DynamicMetaObject[]
		{
			gclass._dynamicMetaObject7529
		}), new GClass183<TItem>.GDelegate48(gclass.Method9567));
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x0005DF78 File Offset: 0x0005C178
	public override DynamicMetaObject BindDeleteMember(DeleteMemberBinder binder)
	{
		GClass183<TItem>.GClass189 gclass = new GClass183<TItem>.GClass189();
		gclass._deleteMemberBinder7520 = binder;
		gclass._recoveredType16987521 = this;
		if (!this.Method9573("TryDeleteMember"))
		{
			return base.BindDeleteMember(gclass._deleteMemberBinder7520);
		}
		return this.Method9582("TryDeleteMember", gclass._deleteMemberBinder7520, GClass183<TItem>.Method9574(), new GClass183<TItem>.GDelegate48(gclass.Method9564));
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x0005DFD8 File Offset: 0x0005C1D8
	public override DynamicMetaObject BindConvert(ConvertBinder binder)
	{
		GClass183<TItem>.GClass197 gclass = new GClass183<TItem>.GClass197();
		gclass._convertBinder7538 = binder;
		gclass._recoveredType16987539 = this;
		if (!this.Method9573("TryConvert"))
		{
			return base.BindConvert(gclass._convertBinder7538);
		}
		return this.Method9579("TryConvert", gclass._convertBinder7538, GClass183<TItem>.Method9574(), new GClass183<TItem>.GDelegate48(gclass.Method9572), null);
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x0005E038 File Offset: 0x0005C238
	public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args)
	{
		GClass183<TItem>.GClass194 gclass = new GClass183<TItem>.GClass194();
		gclass._invokeMemberBinder7530 = binder;
		gclass._recoveredType16987531 = this;
		gclass._dynamicMetaObjectArray7532 = args;
		if (!this.Method9573("TryInvokeMember"))
		{
			return base.BindInvokeMember(gclass._invokeMemberBinder7530, gclass._dynamicMetaObjectArray7532);
		}
		GClass183<TItem>.GDelegate48 gdelegate = new GClass183<TItem>.GDelegate48(gclass.Method9568);
		return this.Method9580("TryInvokeMember", gclass._invokeMemberBinder7530, GClass183<TItem>.Method9576(gclass._dynamicMetaObjectArray7532), this.Method9580("TryGetMember", new GClass183<TItem>.GClass190(gclass._invokeMemberBinder7530), GClass183<TItem>.Method9574(), gdelegate(null), new GClass183<TItem>.GDelegate48(gclass.Method9569)), null);
	}

	// Token: 0x06000C85 RID: 3205 RVA: 0x0005E0D8 File Offset: 0x0005C2D8
	public override DynamicMetaObject BindCreateInstance(CreateInstanceBinder binder, DynamicMetaObject[] args)
	{
		GClass183<TItem>.GClass184 CS_0024_003C_003E8__locals10 = new GClass183<TItem>.GClass184();
		CS_0024_003C_003E8__locals10._createInstanceBinder7505 = binder;
		CS_0024_003C_003E8__locals10._recoveredType16987506 = this;
		CS_0024_003C_003E8__locals10._dynamicMetaObjectArray7507 = args;
		if (!this.Method9573("TryCreateInstance"))
		{
			return base.BindCreateInstance(CS_0024_003C_003E8__locals10._createInstanceBinder7505, CS_0024_003C_003E8__locals10._dynamicMetaObjectArray7507);
		}
		return this.Method9579("TryCreateInstance", CS_0024_003C_003E8__locals10._createInstanceBinder7505, GClass183<TItem>.Method9576(CS_0024_003C_003E8__locals10._dynamicMetaObjectArray7507), ([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0) => CS_0024_003C_003E8__locals10._createInstanceBinder7505.FallbackCreateInstance(CS_0024_003C_003E8__locals10._recoveredType16987506, CS_0024_003C_003E8__locals10._dynamicMetaObjectArray7507, dynamicMetaObject_0), null);
	}

	// Token: 0x06000C86 RID: 3206 RVA: 0x0005E178 File Offset: 0x0005C378
	public override DynamicMetaObject BindInvoke(InvokeBinder binder, DynamicMetaObject[] args)
	{
		GClass183<TItem>.GClass185 gclass = new GClass183<TItem>.GClass185();
		gclass._invokeBinder7508 = binder;
		gclass._recoveredType16987509 = this;
		gclass._dynamicMetaObjectArray7510 = args;
		if (!this.Method9573("TryInvoke"))
		{
			return base.BindInvoke(gclass._invokeBinder7508, gclass._dynamicMetaObjectArray7510);
		}
		return this.Method9579("TryInvoke", gclass._invokeBinder7508, GClass183<TItem>.Method9576(gclass._dynamicMetaObjectArray7510), new GClass183<TItem>.GDelegate48(gclass.Method9560), null);
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x0005E1EC File Offset: 0x0005C3EC
	public override DynamicMetaObject BindBinaryOperation(BinaryOperationBinder binder, DynamicMetaObject arg)
	{
		GClass183<TItem>.GClass188 gclass = new GClass183<TItem>.GClass188();
		gclass._binaryOperationBinder7517 = binder;
		gclass._recoveredType16987518 = this;
		gclass._dynamicMetaObject7519 = arg;
		if (!this.Method9573("TryBinaryOperation"))
		{
			return base.BindBinaryOperation(gclass._binaryOperationBinder7517, gclass._dynamicMetaObject7519);
		}
		return this.Method9579("TryBinaryOperation", gclass._binaryOperationBinder7517, GClass183<TItem>.Method9575(new DynamicMetaObject[]
		{
			gclass._dynamicMetaObject7519
		}), new GClass183<TItem>.GDelegate48(gclass.Method9563), null);
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x0005E268 File Offset: 0x0005C468
	public override DynamicMetaObject BindUnaryOperation(UnaryOperationBinder binder)
	{
		GClass183<TItem>.GClass191 CS_0024_003C_003E8__locals6 = new GClass183<TItem>.GClass191();
		CS_0024_003C_003E8__locals6._unaryOperationBinder7522 = binder;
		CS_0024_003C_003E8__locals6._recoveredType16987523 = this;
		if (!this.Method9573("TryUnaryOperation"))
		{
			return base.BindUnaryOperation(CS_0024_003C_003E8__locals6._unaryOperationBinder7522);
		}
		return this.Method9579("TryUnaryOperation", CS_0024_003C_003E8__locals6._unaryOperationBinder7522, GClass183<TItem>.Method9574(), ([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0) => CS_0024_003C_003E8__locals6._unaryOperationBinder7522.FallbackUnaryOperation(CS_0024_003C_003E8__locals6._recoveredType16987523, dynamicMetaObject_0), null);
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x0005E2E8 File Offset: 0x0005C4E8
	public override DynamicMetaObject BindGetIndex(GetIndexBinder binder, DynamicMetaObject[] indexes)
	{
		GClass183<TItem>.GClass192 gclass = new GClass183<TItem>.GClass192();
		gclass._getIndexBinder7524 = binder;
		gclass._recoveredType16987525 = this;
		gclass._dynamicMetaObjectArray7526 = indexes;
		if (!this.Method9573("TryGetIndex"))
		{
			return base.BindGetIndex(gclass._getIndexBinder7524, gclass._dynamicMetaObjectArray7526);
		}
		return this.Method9579("TryGetIndex", gclass._getIndexBinder7524, GClass183<TItem>.Method9576(gclass._dynamicMetaObjectArray7526), new GClass183<TItem>.GDelegate48(gclass.Method9566), null);
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x0005E35C File Offset: 0x0005C55C
	public override DynamicMetaObject BindSetIndex(SetIndexBinder binder, DynamicMetaObject[] indexes, DynamicMetaObject value)
	{
		GClass183<TItem>.GClass186 gclass = new GClass183<TItem>.GClass186();
		gclass._setIndexBinder7511 = binder;
		gclass._recoveredType16987512 = this;
		gclass._dynamicMetaObjectArray7513 = indexes;
		gclass._dynamicMetaObject7514 = value;
		if (!this.Method9573("TrySetIndex"))
		{
			return base.BindSetIndex(gclass._setIndexBinder7511, gclass._dynamicMetaObjectArray7513, gclass._dynamicMetaObject7514);
		}
		return this.Method9581("TrySetIndex", gclass._setIndexBinder7511, GClass183<TItem>.Method9576(gclass._dynamicMetaObjectArray7513, gclass._dynamicMetaObject7514), new GClass183<TItem>.GDelegate48(gclass.Method9561));
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x0005E3E0 File Offset: 0x0005C5E0
	public override DynamicMetaObject BindDeleteIndex(DeleteIndexBinder binder, DynamicMetaObject[] indexes)
	{
		GClass183<TItem>.GClass196 gclass = new GClass183<TItem>.GClass196();
		gclass._deleteIndexBinder7535 = binder;
		gclass._recoveredType16987536 = this;
		gclass._dynamicMetaObjectArray7537 = indexes;
		if (!this.Method9573("TryDeleteIndex"))
		{
			return base.BindDeleteIndex(gclass._deleteIndexBinder7535, gclass._dynamicMetaObjectArray7537);
		}
		return this.Method9582("TryDeleteIndex", gclass._deleteIndexBinder7535, GClass183<TItem>.Method9576(gclass._dynamicMetaObjectArray7537), new GClass183<TItem>.GDelegate48(gclass.Method9571));
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x0000E120 File Offset: 0x0000C320
	private static Expression[] Method9574()
	{
		return GClass131.GetItemArray2540_3182<Expression>();
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x0000E127 File Offset: 0x0000C327
	private static IEnumerable<Expression> Method9575(DynamicMetaObject[] dynamicMetaObject_0)
	{
		return dynamicMetaObject_.Select(delegate(DynamicMetaObject dynamicMetaObject_0)
		{
			Expression expression = dynamicMetaObject_0.Expression;
			if (expression.Type.Method6714())
			{
				return Expression.Convert(expression, typeof(object));
			}
			return expression;
		});
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0005E450 File Offset: 0x0005C650
	private static Expression[] Method9576(DynamicMetaObject[] dynamicMetaObject_0)
	{
		return new NewArrayExpression[]
		{
			Expression.NewArrayInit(typeof(object), GClass183<TItem>.Method9575(dynamicMetaObject_0))
		};
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x0005E480 File Offset: 0x0005C680
	private static Expression[] Method9576(DynamicMetaObject[] dynamicMetaObject_0, DynamicMetaObject dynamicMetaObject_1)
	{
		Expression expression = dynamicMetaObject_1.Expression;
		return new Expression[]
		{
			Expression.NewArrayInit(typeof(object), GClass183<TItem>.Method9575(dynamicMetaObject_0)),
			expression.Type.Method6714() ? Expression.Convert(expression, typeof(object)) : expression
		};
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x0005E4D8 File Offset: 0x0005C6D8
	private static ConstantExpression Method9578(DynamicMetaObjectBinder dynamicMetaObjectBinder_0)
	{
		Type type = dynamicMetaObjectBinder_0.GetType();
		while (!type.Method6713())
		{
			type = type.Method6707();
		}
		return Expression.Constant(dynamicMetaObjectBinder_0, type);
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x0005E504 File Offset: 0x0005C704
	private DynamicMetaObject Method9579(string string_0, DynamicMetaObjectBinder dynamicMetaObjectBinder_0, IEnumerable<Expression> ienumerable_0, [GAttribute17(new byte[]
	{
		1,
		0
	})] GClass183<TItem>.GDelegate48 gdelegate48_0, [GAttribute17(new byte[]
	{
		2,
		0
	})] GClass183<TItem>.GDelegate48 gdelegate48_1)
	{
		DynamicMetaObject dynamicMetaObject_ = gdelegate48_0(null);
		return this.Method9580(string_0, dynamicMetaObjectBinder_0, ienumerable_0, dynamicMetaObject_, gdelegate48_1);
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x0005E528 File Offset: 0x0005C728
	private DynamicMetaObject Method9580(string string_0, DynamicMetaObjectBinder dynamicMetaObjectBinder_0, IEnumerable<Expression> ienumerable_0, DynamicMetaObject dynamicMetaObject_0, [GAttribute17(new byte[]
	{
		2,
		0
	})] GClass183<TItem>.GDelegate48 gdelegate48_0)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object), null);
		IList<Expression> list = new List<Expression>();
		list.Add(Expression.Convert(base.Expression, typeof(TItem)));
		list.Add(GClass183<TItem>.Method9578(dynamicMetaObjectBinder_0));
		list.Method3166(ienumerable_0);
		list.Add(parameterExpression);
		DynamicMetaObject dynamicMetaObject = new DynamicMetaObject(parameterExpression, BindingRestrictions.Empty);
		if (dynamicMetaObjectBinder_0.ReturnType != typeof(object))
		{
			dynamicMetaObject = new DynamicMetaObject(Expression.Convert(dynamicMetaObject.Expression, dynamicMetaObjectBinder_0.ReturnType), dynamicMetaObject.Restrictions);
		}
		if (gdelegate48_0 != null)
		{
			dynamicMetaObject = gdelegate48_0(dynamicMetaObject);
		}
		return new DynamicMetaObject(Expression.Block(new ParameterExpression[]
		{
			parameterExpression
		}, new Expression[]
		{
			Expression.Condition(Expression.Call(Expression.Constant(this._recoveredType16067540), typeof(GClass179<TItem>).GetMethod(string_0), list), dynamicMetaObject.Expression, dynamicMetaObject_0.Expression, dynamicMetaObjectBinder_0.ReturnType)
		}), this.Method9583().Merge(dynamicMetaObject.Restrictions).Merge(dynamicMetaObject_0.Restrictions));
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x0005E644 File Offset: 0x0005C844
	private DynamicMetaObject Method9581(string string_0, DynamicMetaObjectBinder dynamicMetaObjectBinder_0, IEnumerable<Expression> ienumerable_0, [GAttribute17(new byte[]
	{
		1,
		0
	})] GClass183<TItem>.GDelegate48 gdelegate48_0)
	{
		DynamicMetaObject dynamicMetaObject = gdelegate48_0(null);
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object), null);
		IList<Expression> list = new List<Expression>();
		list.Add(Expression.Convert(base.Expression, typeof(TItem)));
		list.Add(GClass183<TItem>.Method9578(dynamicMetaObjectBinder_0));
		list.Method3166(ienumerable_0);
		list[list.Count - 1] = Expression.Assign(parameterExpression, list[list.Count - 1]);
		return new DynamicMetaObject(Expression.Block(new ParameterExpression[]
		{
			parameterExpression
		}, new Expression[]
		{
			Expression.Condition(Expression.Call(Expression.Constant(this._recoveredType16067540), typeof(GClass179<TItem>).GetMethod(string_0), list), parameterExpression, dynamicMetaObject.Expression, typeof(object))
		}), this.Method9583().Merge(dynamicMetaObject.Restrictions));
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x0005E728 File Offset: 0x0005C928
	private DynamicMetaObject Method9582(string string_0, DynamicMetaObjectBinder dynamicMetaObjectBinder_0, Expression[] expression_0, [GAttribute17(new byte[]
	{
		1,
		0
	})] GClass183<TItem>.GDelegate48 gdelegate48_0)
	{
		DynamicMetaObject dynamicMetaObject = gdelegate48_0(null);
		IList<Expression> list = new List<Expression>();
		list.Add(Expression.Convert(base.Expression, typeof(TItem)));
		list.Add(GClass183<TItem>.Method9578(dynamicMetaObjectBinder_0));
		list.Method3166(expression_0);
		return new DynamicMetaObject(Expression.Condition(Expression.Call(Expression.Constant(this._recoveredType16067540), typeof(GClass179<TItem>).GetMethod(string_0), list), Expression.Empty(), dynamicMetaObject.Expression, typeof(void)), this.Method9583().Merge(dynamicMetaObject.Restrictions));
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x0000E14E File Offset: 0x0000C34E
	private BindingRestrictions Method9583()
	{
		if (base.Value == null && base.HasValue)
		{
			return BindingRestrictions.GetInstanceRestriction(base.Expression, null);
		}
		return BindingRestrictions.GetTypeRestriction(base.Expression, base.LimitType);
	}

	// Token: 0x06000C96 RID: 3222 RVA: 0x0000E17E File Offset: 0x0000C37E
	public override IEnumerable<string> GetDynamicMemberNames()
	{
		return this._recoveredType16067540.Method14252((TItem)((object)base.Value));
	}

	// Token: 0x04000616 RID: 1558
	private readonly GClass179<TItem> _recoveredType16067540;

	// Token: 0x0200017A RID: 378
	public sealed class GClass184
	{
		// Token: 0x06000C97 RID: 3223 RVA: 0x0000E196 File Offset: 0x0000C396
		internal DynamicMetaObject Method9559([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._createInstanceBinder7505.FallbackCreateInstance(this._recoveredType16987506, this._dynamicMetaObjectArray7507, dynamicMetaObject_0);
		}

		// Token: 0x04000617 RID: 1559
		[GAttribute17(0)]
		public CreateInstanceBinder _createInstanceBinder7505;

		// Token: 0x04000618 RID: 1560
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987506;

		// Token: 0x04000619 RID: 1561
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public DynamicMetaObject[] _dynamicMetaObjectArray7507;
	}

	// Token: 0x0200017B RID: 379
	public sealed class GClass185
	{
		// Token: 0x06000C99 RID: 3225 RVA: 0x0000E1B0 File Offset: 0x0000C3B0
		internal DynamicMetaObject Method9560([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._invokeBinder7508.FallbackInvoke(this._recoveredType16987509, this._dynamicMetaObjectArray7510, dynamicMetaObject_0);
		}

		// Token: 0x0400061A RID: 1562
		[GAttribute17(0)]
		public InvokeBinder _invokeBinder7508;

		// Token: 0x0400061B RID: 1563
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987509;

		// Token: 0x0400061C RID: 1564
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public DynamicMetaObject[] _dynamicMetaObjectArray7510;
	}

	// Token: 0x0200017C RID: 380
	public sealed class GClass186
	{
		// Token: 0x06000C9B RID: 3227 RVA: 0x0000E1CA File Offset: 0x0000C3CA
		internal DynamicMetaObject Method9561([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._setIndexBinder7511.FallbackSetIndex(this._recoveredType16987512, this._dynamicMetaObjectArray7513, this._dynamicMetaObject7514, dynamicMetaObject_0);
		}

		// Token: 0x0400061D RID: 1565
		[GAttribute17(0)]
		public SetIndexBinder _setIndexBinder7511;

		// Token: 0x0400061E RID: 1566
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987512;

		// Token: 0x0400061F RID: 1567
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public DynamicMetaObject[] _dynamicMetaObjectArray7513;

		// Token: 0x04000620 RID: 1568
		[GAttribute17(0)]
		public DynamicMetaObject _dynamicMetaObject7514;
	}

	// Token: 0x0200017D RID: 381
	[Serializable]
	public sealed class GClass187
	{
		// Token: 0x06000C9D RID: 3229 RVA: 0x0005E7C4 File Offset: 0x0005C9C4
		[GAttribute18(0)]
		internal Expression Method9562(DynamicMetaObject dynamicMetaObject_0)
		{
			Expression expression = dynamicMetaObject_0.Expression;
			if (!expression.Type.Method6714())
			{
				return expression;
			}
			return Expression.Convert(expression, typeof(object));
		}

		// Token: 0x04000621 RID: 1569
		[GAttribute17(0)]
		public static readonly GClass183<TItem>.GClass187 _recoveredType17027515 = new GClass183<TItem>.GClass187();

		// Token: 0x04000622 RID: 1570
		[GAttribute17(0)]
		public static Func<DynamicMetaObject, Expression> _func7516;
	}

	// Token: 0x0200017E RID: 382
	public sealed class GClass188
	{
		// Token: 0x06000CA0 RID: 3232 RVA: 0x0000E1F6 File Offset: 0x0000C3F6
		internal DynamicMetaObject Method9563([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._binaryOperationBinder7517.FallbackBinaryOperation(this._recoveredType16987518, this._dynamicMetaObject7519, dynamicMetaObject_0);
		}

		// Token: 0x04000623 RID: 1571
		[GAttribute17(0)]
		public BinaryOperationBinder _binaryOperationBinder7517;

		// Token: 0x04000624 RID: 1572
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987518;

		// Token: 0x04000625 RID: 1573
		[GAttribute17(0)]
		public DynamicMetaObject _dynamicMetaObject7519;
	}

	// Token: 0x0200017F RID: 383
	public sealed class GClass189
	{
		// Token: 0x06000CA2 RID: 3234 RVA: 0x0000E210 File Offset: 0x0000C410
		internal DynamicMetaObject Method9564([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._deleteMemberBinder7520.FallbackDeleteMember(this._recoveredType16987521, dynamicMetaObject_0);
		}

		// Token: 0x04000626 RID: 1574
		[GAttribute17(0)]
		public DeleteMemberBinder _deleteMemberBinder7520;

		// Token: 0x04000627 RID: 1575
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987521;
	}

	// Token: 0x02000180 RID: 384
	[GAttribute17(0)]
	public sealed class GClass190 : GetMemberBinder
	{
		// Token: 0x06000CA4 RID: 3236 RVA: 0x0000E224 File Offset: 0x0000C424
		internal GClass190(InvokeMemberBinder invokeMemberBinder_0) : base(invokeMemberBinder_0.Name, invokeMemberBinder_0.IgnoreCase)
		{
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00006E76 File Offset: 0x00005076
		public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, [GAttribute17(2)] DynamicMetaObject errorSuggestion)
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x02000181 RID: 385
	public sealed class GClass191
	{
		// Token: 0x06000CA6 RID: 3238 RVA: 0x0000E238 File Offset: 0x0000C438
		internal DynamicMetaObject Method9565([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._unaryOperationBinder7522.FallbackUnaryOperation(this._recoveredType16987523, dynamicMetaObject_0);
		}

		// Token: 0x04000628 RID: 1576
		[GAttribute17(0)]
		public UnaryOperationBinder _unaryOperationBinder7522;

		// Token: 0x04000629 RID: 1577
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987523;
	}

	// Token: 0x02000182 RID: 386
	// (Invoke) Token: 0x06000CA9 RID: 3241
	[GAttribute18(0)]
	public delegate DynamicMetaObject GDelegate48([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0);

	// Token: 0x02000183 RID: 387
	public sealed class GClass192
	{
		// Token: 0x06000CAC RID: 3244 RVA: 0x0000E24C File Offset: 0x0000C44C
		internal DynamicMetaObject Method9566([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._getIndexBinder7524.FallbackGetIndex(this._recoveredType16987525, this._dynamicMetaObjectArray7526, dynamicMetaObject_0);
		}

		// Token: 0x0400062A RID: 1578
		[GAttribute17(0)]
		public GetIndexBinder _getIndexBinder7524;

		// Token: 0x0400062B RID: 1579
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987525;

		// Token: 0x0400062C RID: 1580
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public DynamicMetaObject[] _dynamicMetaObjectArray7526;
	}

	// Token: 0x02000184 RID: 388
	public sealed class GClass193
	{
		// Token: 0x06000CAE RID: 3246 RVA: 0x0000E266 File Offset: 0x0000C466
		internal DynamicMetaObject Method9567([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._setMemberBinder7527.FallbackSetMember(this._recoveredType16987528, this._dynamicMetaObject7529, dynamicMetaObject_0);
		}

		// Token: 0x0400062D RID: 1581
		[GAttribute17(0)]
		public SetMemberBinder _setMemberBinder7527;

		// Token: 0x0400062E RID: 1582
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987528;

		// Token: 0x0400062F RID: 1583
		[GAttribute17(0)]
		public DynamicMetaObject _dynamicMetaObject7529;
	}

	// Token: 0x02000185 RID: 389
	public sealed class GClass194
	{
		// Token: 0x06000CB0 RID: 3248 RVA: 0x0000E280 File Offset: 0x0000C480
		internal DynamicMetaObject Method9568([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._invokeMemberBinder7530.FallbackInvokeMember(this._recoveredType16987531, this._dynamicMetaObjectArray7532, dynamicMetaObject_0);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0000E29A File Offset: 0x0000C49A
		internal DynamicMetaObject Method9569([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._invokeMemberBinder7530.FallbackInvoke(dynamicMetaObject_0, this._dynamicMetaObjectArray7532, null);
		}

		// Token: 0x04000630 RID: 1584
		[GAttribute17(0)]
		public InvokeMemberBinder _invokeMemberBinder7530;

		// Token: 0x04000631 RID: 1585
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987531;

		// Token: 0x04000632 RID: 1586
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public DynamicMetaObject[] _dynamicMetaObjectArray7532;
	}

	// Token: 0x02000186 RID: 390
	public sealed class GClass195
	{
		// Token: 0x06000CB3 RID: 3251 RVA: 0x0000E2AF File Offset: 0x0000C4AF
		internal DynamicMetaObject Method9570([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._getMemberBinder7533.FallbackGetMember(this._recoveredType16987534, dynamicMetaObject_0);
		}

		// Token: 0x04000633 RID: 1587
		[GAttribute17(0)]
		public GetMemberBinder _getMemberBinder7533;

		// Token: 0x04000634 RID: 1588
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987534;
	}

	// Token: 0x02000187 RID: 391
	public sealed class GClass196
	{
		// Token: 0x06000CB5 RID: 3253 RVA: 0x0000E2C3 File Offset: 0x0000C4C3
		internal DynamicMetaObject Method9571([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._deleteIndexBinder7535.FallbackDeleteIndex(this._recoveredType16987536, this._dynamicMetaObjectArray7537, dynamicMetaObject_0);
		}

		// Token: 0x04000635 RID: 1589
		[GAttribute17(0)]
		public DeleteIndexBinder _deleteIndexBinder7535;

		// Token: 0x04000636 RID: 1590
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987536;

		// Token: 0x04000637 RID: 1591
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		public DynamicMetaObject[] _dynamicMetaObjectArray7537;
	}

	// Token: 0x02000188 RID: 392
	public sealed class GClass197
	{
		// Token: 0x06000CB7 RID: 3255 RVA: 0x0000E2DD File Offset: 0x0000C4DD
		internal DynamicMetaObject Method9572([GAttribute17(2)] DynamicMetaObject dynamicMetaObject_0)
		{
			return this._convertBinder7538.FallbackConvert(this._recoveredType16987539, dynamicMetaObject_0);
		}

		// Token: 0x04000638 RID: 1592
		[GAttribute17(0)]
		public ConvertBinder _convertBinder7538;

		// Token: 0x04000639 RID: 1593
		[GAttribute17(0)]
		public GClass183<TItem> _recoveredType16987539;
	}
}
