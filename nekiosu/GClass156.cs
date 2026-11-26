using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

// Token: 0x0200011A RID: 282
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass156 : GClass155
{
	// Token: 0x06000A44 RID: 2628 RVA: 0x0000CCEA File Offset: 0x0000AEEA
	internal static GClass155 GetRecoveredType04551976_2510()
	{
		return GClass156._recoveredType04551976;
	}

	// Token: 0x06000A45 RID: 2629 RVA: 0x000598C8 File Offset: 0x00057AC8
	public override GDelegate46<object> Method9974(MethodBase methodBase_0)
	{
		GClass228.Method12216(methodBase_0, "method");
		Type typeFromHandle = typeof(object);
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object[]), "args");
		Expression body = this.Method2513(methodBase_0, typeFromHandle, null, parameterExpression);
		return (GDelegate46<object>)Expression.Lambda(typeof(GDelegate46<object>), body, new ParameterExpression[]
		{
			parameterExpression
		}).Compile();
	}

	// Token: 0x06000A46 RID: 2630 RVA: 0x00059930 File Offset: 0x00057B30
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override GDelegate44<T, object> Method9975<[GAttribute17(2)] T>(MethodBase methodBase_0)
	{
		GClass228.Method12216(methodBase_0, "method");
		Type typeFromHandle = typeof(object);
		ParameterExpression parameterExpression = Expression.Parameter(typeFromHandle, "target");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object[]), "args");
		Expression body = this.Method2513(methodBase_0, typeFromHandle, parameterExpression, parameterExpression2);
		return (GDelegate44<T, object>)Expression.Lambda(typeof(GDelegate44<T, object>), body, new ParameterExpression[]
		{
			parameterExpression,
			parameterExpression2
		}).Compile();
	}

	// Token: 0x06000A47 RID: 2631 RVA: 0x000599A8 File Offset: 0x00057BA8
	private Expression Method2513(MethodBase methodBase_0, Type type_0, [GAttribute17(2)] ParameterExpression parameterExpression_0, ParameterExpression parameterExpression_1)
	{
		ParameterInfo[] parameters = methodBase_0.GetParameters();
		Expression[] array;
		IList<GClass156.GClass126> list;
		if (parameters.Length == 0)
		{
			array = GClass131.GetItemArray2540_3182<Expression>();
			list = GClass131.GetItemArray2540_3182<GClass156.GClass126>();
		}
		else
		{
			array = new Expression[parameters.Length];
			list = new List<GClass156.GClass126>();
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				Type type = parameterInfo.ParameterType;
				bool flag = false;
				if (type.IsByRef)
				{
					type = type.GetElementType();
					flag = true;
				}
				Expression index = Expression.Constant(i);
				Expression expression_ = Expression.ArrayIndex(parameterExpression_1, index);
				Expression expression = this.Method2519(expression_, type, !flag);
				if (flag)
				{
					ParameterExpression parameterExpression = Expression.Variable(type);
					list.Add(new GClass156.GClass126(expression, parameterExpression, parameterInfo.IsOut));
					expression = parameterExpression;
				}
				array[i] = expression;
			}
		}
		Expression expression2 = methodBase_0.IsConstructor ? Expression.New((ConstructorInfo)methodBase_0, array) : ((!methodBase_0.IsStatic) ? Expression.Call(this.Method2519(parameterExpression_0, methodBase_0.DeclaringType, false), (MethodInfo)methodBase_0, array) : Expression.Call((MethodInfo)methodBase_0, array));
		MethodInfo methodInfo = methodBase_0 as MethodInfo;
		expression2 = ((methodInfo == null) ? this.Method2519(expression2, type_0, false) : ((!(methodInfo.ReturnType != typeof(void))) ? Expression.Block(expression2, Expression.Constant(null)) : this.Method2519(expression2, type_0, false)));
		if (list.Count > 0)
		{
			IList<ParameterExpression> list2 = new List<ParameterExpression>();
			IList<Expression> list3 = new List<Expression>();
			foreach (GClass156.GClass126 gclass in list)
			{
				if (!gclass.flag2)
				{
					list3.Add(Expression.Assign(gclass.parameterExpression2, gclass.expression2));
				}
				list2.Add(gclass.parameterExpression2);
			}
			list3.Add(expression2);
			expression2 = Expression.Block(list2, list3);
		}
		return expression2;
	}

	// Token: 0x06000A48 RID: 2632 RVA: 0x00059B9C File Offset: 0x00057D9C
	public override Func<T> Method9977<[GAttribute17(2)] T>(Type type_0)
	{
		GClass156.GClass127<T> CS_0024_003C_003E8__locals6 = new GClass156.GClass127<T>();
		CS_0024_003C_003E8__locals6._type1975 = type_0;
		GClass228.Method12216(CS_0024_003C_003E8__locals6._type1975, "type");
		if (CS_0024_003C_003E8__locals6._type1975.Method6712())
		{
			return () => (T)((object)Activator.CreateInstance(CS_0024_003C_003E8__locals6._type1975));
		}
		Func<T> result;
		try
		{
			Type typeFromHandle = typeof(T);
			Expression expression = Expression.New(CS_0024_003C_003E8__locals6._type1975);
			expression = this.Method2519(expression, typeFromHandle, false);
			result = (Func<T>)Expression.Lambda(typeof(Func<T>), expression, Array.Empty<ParameterExpression>()).Compile();
		}
		catch
		{
			result = new Func<T>(CS_0024_003C_003E8__locals6.Method2509);
		}
		return result;
	}

	// Token: 0x06000A49 RID: 2633 RVA: 0x00059C6C File Offset: 0x00057E6C
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Func<T, object> Method99792<[GAttribute17(2)] T>(PropertyInfo propertyInfo_0)
	{
		GClass228.Method12216(propertyInfo_0, "propertyInfo");
		Type typeFromHandle = typeof(T);
		Type typeFromHandle2 = typeof(object);
		ParameterExpression parameterExpression = Expression.Parameter(typeFromHandle, "instance");
		MethodInfo getMethod = propertyInfo_0.GetGetMethod(true);
		if (getMethod == null)
		{
			throw new ArgumentException("Property does not have a getter.");
		}
		Expression expression = (!getMethod.IsStatic) ? Expression.MakeMemberAccess(this.Method2519(parameterExpression, propertyInfo_0.DeclaringType, false), propertyInfo_0) : Expression.MakeMemberAccess(null, propertyInfo_0);
		expression = this.Method2519(expression, typeFromHandle2, false);
		return (Func<T, object>)Expression.Lambda(typeof(Func<T, object>), expression, new ParameterExpression[]
		{
			parameterExpression
		}).Compile();
	}

	// Token: 0x06000A4A RID: 2634 RVA: 0x00059D14 File Offset: 0x00057F14
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Func<T, object> Method99792<[GAttribute17(2)] T>(FieldInfo fieldInfo_0)
	{
		GClass228.Method12216(fieldInfo_0, "fieldInfo");
		ParameterExpression parameterExpression = Expression.Parameter(typeof(T), "source");
		Expression expression = (!fieldInfo_0.IsStatic) ? Expression.Field(this.Method2519(parameterExpression, fieldInfo_0.DeclaringType, false), fieldInfo_0) : Expression.Field(null, fieldInfo_0);
		expression = this.Method2519(expression, typeof(object), false);
		return Expression.Lambda<Func<T, object>>(expression, new ParameterExpression[]
		{
			parameterExpression
		}).Compile();
	}

	// Token: 0x06000A4B RID: 2635 RVA: 0x00059D90 File Offset: 0x00057F90
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Action<T, object> Method99832<[GAttribute17(2)] T>(FieldInfo fieldInfo_0)
	{
		GClass228.Method12216(fieldInfo_0, "fieldInfo");
		if (!fieldInfo_0.DeclaringType.Method6714() && !fieldInfo_0.IsInitOnly)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(T), "source");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object), "value");
			Expression expression = (!fieldInfo_0.IsStatic) ? Expression.Field(this.Method2519(parameterExpression, fieldInfo_0.DeclaringType, false), fieldInfo_0) : Expression.Field(null, fieldInfo_0);
			Expression right = this.Method2519(parameterExpression2, expression.Type, false);
			BinaryExpression body = Expression.Assign(expression, right);
			return (Action<T, object>)Expression.Lambda(typeof(Action<T, object>), body, new ParameterExpression[]
			{
				parameterExpression,
				parameterExpression2
			}).Compile();
		}
		return GClass157.GetRecoveredType07673403_4375().Method99832<T>(fieldInfo_0);
	}

	// Token: 0x06000A4C RID: 2636 RVA: 0x00059E60 File Offset: 0x00058060
	[return: GAttribute17(new byte[]
	{
		1,
		1,
		2
	})]
	public override Action<T, object> Method99832<[GAttribute17(2)] T>(PropertyInfo propertyInfo_0)
	{
		GClass228.Method12216(propertyInfo_0, "propertyInfo");
		if (propertyInfo_0.DeclaringType.Method6714())
		{
			return GClass157.GetRecoveredType07673403_4375().Method99832<T>(propertyInfo_0);
		}
		Type typeFromHandle = typeof(T);
		Type typeFromHandle2 = typeof(object);
		ParameterExpression parameterExpression = Expression.Parameter(typeFromHandle, "instance");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeFromHandle2, "value");
		Expression expression = this.Method2519(parameterExpression2, propertyInfo_0.PropertyType, false);
		MethodInfo setMethod = propertyInfo_0.GetSetMethod(true);
		if (setMethod == null)
		{
			throw new ArgumentException("Property does not have a setter.");
		}
		Expression body = (!setMethod.IsStatic) ? Expression.Call(this.Method2519(parameterExpression, propertyInfo_0.DeclaringType, false), setMethod, new Expression[]
		{
			expression
		}) : Expression.Call(setMethod, expression);
		return (Action<T, object>)Expression.Lambda(typeof(Action<T, object>), body, new ParameterExpression[]
		{
			parameterExpression,
			parameterExpression2
		}).Compile();
	}

	// Token: 0x06000A4D RID: 2637 RVA: 0x00059F48 File Offset: 0x00058148
	private Expression Method2519(Expression expression_0, Type type_0, bool bool_0)
	{
		Type type = expression_0.Type;
		if (type == type_0 || (!type.Method6714() && type_0.IsAssignableFrom(type)))
		{
			return expression_0;
		}
		if (type_0.Method6714())
		{
			Expression expression = Expression.Unbox(expression_0, type_0);
			if (bool_0 && type_0.Method6715())
			{
				MethodInfo method = typeof(Convert).GetMethod("To" + type_0.Name, new Type[]
				{
					typeof(object)
				});
				if (method != null)
				{
					expression = Expression.Condition(Expression.TypeIs(expression_0, type_0), expression, Expression.Call(method, expression_0));
				}
			}
			return Expression.Condition(Expression.Equal(expression_0, Expression.Constant(null, typeof(object))), Expression.Default(type_0), expression);
		}
		return Expression.Convert(expression_0, type_0);
	}

	// Token: 0x04000517 RID: 1303
	private static readonly GClass156 _recoveredType04551976 = new GClass156();

	// Token: 0x0200011B RID: 283
	[GAttribute17(0)]
	public sealed class GClass126
	{
		// Token: 0x06000A50 RID: 2640 RVA: 0x0000CD05 File Offset: 0x0000AF05
		public GClass126(Expression expression_0, ParameterExpression parameterExpression_0, bool bool_0)
		{
			this.expression2 = expression_0;
			this.parameterExpression2 = parameterExpression_0;
			this.flag2 = bool_0;
		}

		// Token: 0x04000518 RID: 1304
		public Expression expression2;

		// Token: 0x04000519 RID: 1305
		public ParameterExpression parameterExpression2;

		// Token: 0x0400051A RID: 1306
		public bool flag2;
	}

	// Token: 0x0200011C RID: 284
	public sealed class GClass127<TItem>
	{
		// Token: 0x06000A51 RID: 2641 RVA: 0x0000CD22 File Offset: 0x0000AF22
		[GAttribute18(0)]
		internal TItem Method2508()
		{
			return (TItem)((object)Activator.CreateInstance(this._type1975));
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0000CD22 File Offset: 0x0000AF22
		[GAttribute18(0)]
		internal TItem Method2509()
		{
			return (TItem)((object)Activator.CreateInstance(this._type1975));
		}

		// Token: 0x0400051B RID: 1307
		[GAttribute17(0)]
		public Type _type1975;
	}
}
