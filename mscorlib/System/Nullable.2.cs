using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000163 RID: 355
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public static class Nullable
	{
		// Token: 0x060015D7 RID: 5591 RVA: 0x00040486 File Offset: 0x0003E686
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public static int Compare<T>(T? n1, T? n2) where T : struct
		{
			if (n1 != null)
			{
				if (n2 != null)
				{
					return Comparer<!!0>.Default.Compare(n1.value, n2.value);
				}
				return 1;
			}
			else
			{
				if (n2 != null)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x000404BF File Offset: 0x0003E6BF
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public static bool Equals<T>(T? n1, T? n2) where T : struct
		{
			if (n1 != null)
			{
				return n2 != null && EqualityComparer<!!0>.Default.Equals(n1.value, n2.value);
			}
			return n2 == null;
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x000404F8 File Offset: 0x0003E6F8
		[__DynamicallyInvokable]
		public static Type GetUnderlyingType(Type nullableType)
		{
			if (nullableType == null)
			{
				throw new ArgumentNullException("nullableType");
			}
			Type result = null;
			if (nullableType.IsGenericType && !nullableType.IsGenericTypeDefinition)
			{
				Type genericTypeDefinition = nullableType.GetGenericTypeDefinition();
				if (genericTypeDefinition == typeof(Nullable<>))
				{
					result = nullableType.GetGenericArguments()[0];
				}
			}
			return result;
		}
	}
}
