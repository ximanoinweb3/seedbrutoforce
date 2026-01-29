using System;
using System.Collections;

namespace System.Security.AccessControl
{
	// Token: 0x0200020B RID: 523
	public abstract class GenericAcl : ICollection, IEnumerable
	{
		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06001E89 RID: 7817
		public abstract byte Revision { get; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06001E8A RID: 7818
		public abstract int BinaryLength { get; }

		// Token: 0x1700037E RID: 894
		public abstract GenericAce this[int index]
		{
			get;
			set;
		}

		// Token: 0x06001E8D RID: 7821
		public abstract void GetBinaryForm(byte[] binaryForm, int offset);

		// Token: 0x06001E8E RID: 7822 RVA: 0x0006ACF8 File Offset: 0x00068EF8
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new RankException(Environment.GetResourceString("Rank_MultiDimNotSupported"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (array.Length - index < this.Count)
			{
				throw new ArgumentOutOfRangeException("array", Environment.GetResourceString("ArgumentOutOfRange_ArrayTooSmall"));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index + i);
			}
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x0006AD8B File Offset: 0x00068F8B
		public void CopyTo(GenericAce[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001E90 RID: 7824
		public abstract int Count { get; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001E91 RID: 7825 RVA: 0x0006AD95 File Offset: 0x00068F95
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001E92 RID: 7826 RVA: 0x0006AD98 File Offset: 0x00068F98
		public virtual object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x0006AD9B File Offset: 0x00068F9B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new AceEnumerator(this);
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x0006ADA3 File Offset: 0x00068FA3
		public AceEnumerator GetEnumerator()
		{
			return ((IEnumerable)this).GetEnumerator() as AceEnumerator;
		}

		// Token: 0x04000B05 RID: 2821
		public static readonly byte AclRevision = 2;

		// Token: 0x04000B06 RID: 2822
		public static readonly byte AclRevisionDS = 4;

		// Token: 0x04000B07 RID: 2823
		public static readonly int MaxBinaryLength = 65535;

		// Token: 0x04000B08 RID: 2824
		internal const int HeaderLength = 8;
	}
}
