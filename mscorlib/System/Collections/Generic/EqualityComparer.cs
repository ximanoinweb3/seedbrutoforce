using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Collections.Generic
{
	// Token: 0x02000493 RID: 1171
	[TypeDependency("System.Collections.Generic.ObjectEqualityComparer`1")]
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class EqualityComparer<T> : IEqualityComparer, IEqualityComparer<!0>
	{
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06003947 RID: 14663 RVA: 0x000DA37D File Offset: 0x000D857D
		[__DynamicallyInvokable]
		public static EqualityComparer<T> Default
		{
			[__DynamicallyInvokable]
			get
			{
				return EqualityComparer<!0>.defaultComparer;
			}
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x000DA384 File Offset: 0x000D8584
		[SecuritySafeCritical]
		private static EqualityComparer<T> CreateComparer()
		{
			RuntimeType runtimeType = (RuntimeType)typeof(!0);
			if (runtimeType == typeof(byte))
			{
				return (EqualityComparer<!0>)new ByteEqualityComparer();
			}
			if (typeof(IEquatable<!0>).IsAssignableFrom(runtimeType))
			{
				return (EqualityComparer<!0>)RuntimeTypeHandle.CreateInstanceForAnotherGenericParameter((RuntimeType)typeof(GenericEqualityComparer<int>), runtimeType);
			}
			if (runtimeType.IsGenericType && runtimeType.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				RuntimeType runtimeType2 = (RuntimeType)runtimeType.GetGenericArguments()[0];
				if (typeof(IEquatable<>).MakeGenericType(new Type[]
				{
					runtimeType2
				}).IsAssignableFrom(runtimeType2))
				{
					return (EqualityComparer<!0>)RuntimeTypeHandle.CreateInstanceForAnotherGenericParameter((RuntimeType)typeof(NullableEqualityComparer<int>), runtimeType2);
				}
			}
			if (runtimeType.IsEnum)
			{
				switch (Type.GetTypeCode(Enum.GetUnderlyingType(runtimeType)))
				{
				case TypeCode.SByte:
					return (EqualityComparer<!0>)RuntimeTypeHandle.CreateInstanceForAnotherGenericParameter((RuntimeType)typeof(SByteEnumEqualityComparer<sbyte>), runtimeType);
				case TypeCode.Byte:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
					return (EqualityComparer<!0>)RuntimeTypeHandle.CreateInstanceForAnotherGenericParameter((RuntimeType)typeof(EnumEqualityComparer<int>), runtimeType);
				case TypeCode.Int16:
					return (EqualityComparer<!0>)RuntimeTypeHandle.CreateInstanceForAnotherGenericParameter((RuntimeType)typeof(ShortEnumEqualityComparer<short>), runtimeType);
				case TypeCode.Int64:
				case TypeCode.UInt64:
					return (EqualityComparer<!0>)RuntimeTypeHandle.CreateInstanceForAnotherGenericParameter((RuntimeType)typeof(LongEnumEqualityComparer<long>), runtimeType);
				}
			}
			return new ObjectEqualityComparer<!0>();
		}

		// Token: 0x06003949 RID: 14665
		[__DynamicallyInvokable]
		public abstract bool Equals(T x, T y);

		// Token: 0x0600394A RID: 14666
		[__DynamicallyInvokable]
		public abstract int GetHashCode(T obj);

		// Token: 0x0600394B RID: 14667 RVA: 0x000DA508 File Offset: 0x000D8708
		internal virtual int IndexOf(T[] array, T value, int startIndex, int count)
		{
			int num = startIndex + count;
			for (int i = startIndex; i < num; i++)
			{
				if (this.Equals(array[i], value))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x000DA53C File Offset: 0x000D873C
		internal virtual int LastIndexOf(T[] array, T value, int startIndex, int count)
		{
			int num = startIndex - count + 1;
			for (int i = startIndex; i >= num; i--)
			{
				if (this.Equals(array[i], value))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x000DA56F File Offset: 0x000D876F
		[__DynamicallyInvokable]
		int IEqualityComparer.GetHashCode(object obj)
		{
			if (obj == null)
			{
				return 0;
			}
			if (obj is !0)
			{
				return this.GetHashCode((!0)((object)obj));
			}
			ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArgumentForComparison);
			return 0;
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x000DA592 File Offset: 0x000D8792
		[__DynamicallyInvokable]
		bool IEqualityComparer.Equals(object x, object y)
		{
			if (x == y)
			{
				return true;
			}
			if (x == null || y == null)
			{
				return false;
			}
			if (x is !0 && y is !0)
			{
				return this.Equals((!0)((object)x), (!0)((object)y));
			}
			ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArgumentForComparison);
			return false;
		}

		// Token: 0x0600394F RID: 14671 RVA: 0x000DA5CC File Offset: 0x000D87CC
		[__DynamicallyInvokable]
		protected EqualityComparer()
		{
		}

		// Token: 0x04001895 RID: 6293
		private static readonly EqualityComparer<T> defaultComparer = EqualityComparer<!0>.CreateComparer();
	}
}
