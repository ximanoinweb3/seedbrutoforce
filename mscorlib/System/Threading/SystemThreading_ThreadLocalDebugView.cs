using System;
using System.Collections.Generic;

namespace System.Threading
{
	// Token: 0x02000514 RID: 1300
	internal sealed class SystemThreading_ThreadLocalDebugView<T>
	{
		// Token: 0x06003DD7 RID: 15831 RVA: 0x000E5C97 File Offset: 0x000E3E97
		public SystemThreading_ThreadLocalDebugView(ThreadLocal<T> tlocal)
		{
			this.m_tlocal = tlocal;
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06003DD8 RID: 15832 RVA: 0x000E5CA6 File Offset: 0x000E3EA6
		public bool IsValueCreated
		{
			get
			{
				return this.m_tlocal.IsValueCreated;
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06003DD9 RID: 15833 RVA: 0x000E5CB3 File Offset: 0x000E3EB3
		public T Value
		{
			get
			{
				return this.m_tlocal.ValueForDebugDisplay;
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06003DDA RID: 15834 RVA: 0x000E5CC0 File Offset: 0x000E3EC0
		public List<T> Values
		{
			get
			{
				return this.m_tlocal.ValuesForDebugDisplay;
			}
		}

		// Token: 0x040019C4 RID: 6596
		private readonly ThreadLocal<T> m_tlocal;
	}
}
