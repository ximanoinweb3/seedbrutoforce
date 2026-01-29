using System;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009A6 RID: 2470
	internal sealed class EnumeratorToIteratorAdapter<T> : IIterator<!0>, IBindableIterator
	{
		// Token: 0x060062DA RID: 25306 RVA: 0x001505FC File Offset: 0x0014E7FC
		internal EnumeratorToIteratorAdapter(IEnumerator<T> enumerator)
		{
			this.m_enumerator = enumerator;
		}

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x060062DB RID: 25307 RVA: 0x00150612 File Offset: 0x0014E812
		public T Current
		{
			get
			{
				if (this.m_firstItem)
				{
					this.m_firstItem = false;
					this.MoveNext();
				}
				if (!this.m_hasCurrent)
				{
					throw WindowsRuntimeMarshal.GetExceptionForHR(-2147483637, null);
				}
				return this.m_enumerator.Current;
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x060062DC RID: 25308 RVA: 0x00150649 File Offset: 0x0014E849
		object IBindableIterator.Current
		{
			get
			{
				return ((IIterator<!0>)this).Current;
			}
		}

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x060062DD RID: 25309 RVA: 0x00150656 File Offset: 0x0014E856
		public bool HasCurrent
		{
			get
			{
				if (this.m_firstItem)
				{
					this.m_firstItem = false;
					this.MoveNext();
				}
				return this.m_hasCurrent;
			}
		}

		// Token: 0x060062DE RID: 25310 RVA: 0x00150674 File Offset: 0x0014E874
		public bool MoveNext()
		{
			try
			{
				this.m_hasCurrent = this.m_enumerator.MoveNext();
			}
			catch (InvalidOperationException innerException)
			{
				throw WindowsRuntimeMarshal.GetExceptionForHR(-2147483636, innerException);
			}
			return this.m_hasCurrent;
		}

		// Token: 0x060062DF RID: 25311 RVA: 0x001506B8 File Offset: 0x0014E8B8
		public int GetMany(T[] items)
		{
			if (items == null)
			{
				return 0;
			}
			int num = 0;
			while (num < items.Length && this.HasCurrent)
			{
				items[num] = this.Current;
				this.MoveNext();
				num++;
			}
			if (typeof(!0) == typeof(string))
			{
				string[] array = items as string[];
				for (int i = num; i < items.Length; i++)
				{
					array[i] = string.Empty;
				}
			}
			return num;
		}

		// Token: 0x04002C30 RID: 11312
		private IEnumerator<T> m_enumerator;

		// Token: 0x04002C31 RID: 11313
		private bool m_firstItem = true;

		// Token: 0x04002C32 RID: 11314
		private bool m_hasCurrent;
	}
}
