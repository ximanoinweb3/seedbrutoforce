using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002E9 RID: 745
	[ComVisible(true)]
	[Serializable]
	public sealed class KeyContainerPermissionAccessEntryCollection : ICollection, IEnumerable
	{
		// Token: 0x060026A4 RID: 9892 RVA: 0x0008C19D File Offset: 0x0008A39D
		private KeyContainerPermissionAccessEntryCollection()
		{
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x0008C1A5 File Offset: 0x0008A3A5
		internal KeyContainerPermissionAccessEntryCollection(KeyContainerPermissionFlags globalFlags)
		{
			this.m_list = new ArrayList();
			this.m_globalFlags = globalFlags;
		}

		// Token: 0x170004FF RID: 1279
		public KeyContainerPermissionAccessEntry this[int index]
		{
			get
			{
				if (index < 0)
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EnumNotStarted"));
				}
				if (index >= this.Count)
				{
					throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
				}
				return (KeyContainerPermissionAccessEntry)this.m_list[index];
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060026A7 RID: 9895 RVA: 0x0008C210 File Offset: 0x0008A410
		public int Count
		{
			get
			{
				return this.m_list.Count;
			}
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0008C220 File Offset: 0x0008A420
		public int Add(KeyContainerPermissionAccessEntry accessEntry)
		{
			if (accessEntry == null)
			{
				throw new ArgumentNullException("accessEntry");
			}
			int num = this.m_list.IndexOf(accessEntry);
			if (num != -1)
			{
				((KeyContainerPermissionAccessEntry)this.m_list[num]).Flags &= accessEntry.Flags;
				return num;
			}
			if (accessEntry.Flags != this.m_globalFlags)
			{
				return this.m_list.Add(accessEntry);
			}
			return -1;
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x0008C28D File Offset: 0x0008A48D
		public void Clear()
		{
			this.m_list.Clear();
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x0008C29A File Offset: 0x0008A49A
		public int IndexOf(KeyContainerPermissionAccessEntry accessEntry)
		{
			return this.m_list.IndexOf(accessEntry);
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x0008C2A8 File Offset: 0x0008A4A8
		public void Remove(KeyContainerPermissionAccessEntry accessEntry)
		{
			if (accessEntry == null)
			{
				throw new ArgumentNullException("accessEntry");
			}
			this.m_list.Remove(accessEntry);
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x0008C2C4 File Offset: 0x0008A4C4
		public KeyContainerPermissionAccessEntryEnumerator GetEnumerator()
		{
			return new KeyContainerPermissionAccessEntryEnumerator(this);
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x0008C2CC File Offset: 0x0008A4CC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new KeyContainerPermissionAccessEntryEnumerator(this);
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x0008C2D4 File Offset: 0x0008A4D4
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_RankMultiDimNotSupported"));
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
			}
			if (index + this.Count > array.Length)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidOffLen"));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
				index++;
			}
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x0008C36E File Offset: 0x0008A56E
		public void CopyTo(KeyContainerPermissionAccessEntry[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x0008C378 File Offset: 0x0008A578
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x0008C37B File Offset: 0x0008A57B
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04000EB4 RID: 3764
		private ArrayList m_list;

		// Token: 0x04000EB5 RID: 3765
		private KeyContainerPermissionFlags m_globalFlags;
	}
}
