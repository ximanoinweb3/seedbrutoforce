using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Collections.Generic
{
	// Token: 0x0200048D RID: 1165
	[TypeDependency("System.Collections.Generic.ObjectComparer`1")]
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class Comparer<T> : IComparer, IComparer<!0>
	{
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x000D920E File Offset: 0x000D740E
		[__DynamicallyInvokable]
		public static Comparer<T> Default
		{
			[__DynamicallyInvokable]
			get
			{
				return Comparer<!0>.defaultComparer;
			}
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x000D9215 File Offset: 0x000D7415
		[__DynamicallyInvokable]
		public static Comparer<T> Create(Comparison<T> comparison)
		{
			if (comparison == null)
			{
				throw new ArgumentNullException("comparison");
			}
			return new ComparisonComparer<!0>(comparison);
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x000D922C File Offset: 0x000D742C
		[SecuritySafeCritical]
		private static Comparer<T> CreateComparer()
		{
			RuntimeType runtimeType = (RuntimeType)typeof(!0);
			if (typeof(IComparable<!0>).IsAssignableFrom(runtimeType))
			{
				return (Comparer<!0>)RuntimeTypeHandle.CreateInstanceForAnotherGenericParameter((RuntimeType)typeof(GenericComparer<int>), runtimeType);
			}
			if (runtimeType.IsGenericType && runtimeType.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				RuntimeType runtimeType2 = (RuntimeType)runtimeType.GetGenericArguments()[0];
				if (typeof(IComparable<>).MakeGenericType(new Type[]
				{
					runtimeType2
				}).IsAssignableFrom(runtimeType2))
				{
					return (Comparer<!0>)RuntimeTypeHandle.CreateInstanceForAnotherGenericParameter((RuntimeType)typeof(NullableComparer<int>), runtimeType2);
				}
			}
			return new ObjectComparer<!0>();
		}

		// Token: 0x060038FF RID: 14591
		[__DynamicallyInvokable]
		public abstract int Compare(T x, T y);

		// Token: 0x06003900 RID: 14592 RVA: 0x000D92E4 File Offset: 0x000D74E4
		[__DynamicallyInvokable]
		int IComparer.Compare(object x, object y)
		{
			if (x == null)
			{
				if (y != null)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (y == null)
				{
					return 1;
				}
				if (x is !0 && y is !0)
				{
					return this.Compare((!0)((object)x), (!0)((object)y));
				}
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArgumentForComparison);
				return 0;
			}
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x000D931F File Offset: 0x000D751F
		[__DynamicallyInvokable]
		protected Comparer()
		{
		}

		// Token: 0x04001885 RID: 6277
		private static readonly Comparer<T> defaultComparer = Comparer<!0>.CreateComparer();
	}
}
