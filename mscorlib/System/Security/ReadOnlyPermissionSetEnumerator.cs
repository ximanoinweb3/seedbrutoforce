using System;
using System.Collections;

namespace System.Security
{
	// Token: 0x020001E7 RID: 487
	internal sealed class ReadOnlyPermissionSetEnumerator : IEnumerator
	{
		// Token: 0x06001D82 RID: 7554 RVA: 0x00066D44 File Offset: 0x00064F44
		internal ReadOnlyPermissionSetEnumerator(IEnumerator permissionSetEnumerator)
		{
			this.m_permissionSetEnumerator = permissionSetEnumerator;
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x00066D54 File Offset: 0x00064F54
		public object Current
		{
			get
			{
				IPermission permission = this.m_permissionSetEnumerator.Current as IPermission;
				if (permission == null)
				{
					return null;
				}
				return permission.Copy();
			}
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x00066D7D File Offset: 0x00064F7D
		public bool MoveNext()
		{
			return this.m_permissionSetEnumerator.MoveNext();
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x00066D8A File Offset: 0x00064F8A
		public void Reset()
		{
			this.m_permissionSetEnumerator.Reset();
		}

		// Token: 0x04000A48 RID: 2632
		private IEnumerator m_permissionSetEnumerator;
	}
}
