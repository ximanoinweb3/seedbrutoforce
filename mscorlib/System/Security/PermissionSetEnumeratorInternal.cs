using System;
using System.Security.Util;

namespace System.Security
{
	// Token: 0x020001DC RID: 476
	internal struct PermissionSetEnumeratorInternal
	{
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001CBD RID: 7357 RVA: 0x000624A7 File Offset: 0x000606A7
		public object Current
		{
			get
			{
				return this.enm.Current;
			}
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x000624B4 File Offset: 0x000606B4
		internal PermissionSetEnumeratorInternal(PermissionSet permSet)
		{
			this.m_permSet = permSet;
			this.enm = new TokenBasedSetEnumerator(permSet.m_permSet);
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x000624CE File Offset: 0x000606CE
		public int GetCurrentIndex()
		{
			return this.enm.Index;
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x000624DB File Offset: 0x000606DB
		public void Reset()
		{
			this.enm.Reset();
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x000624E8 File Offset: 0x000606E8
		public bool MoveNext()
		{
			while (this.enm.MoveNext())
			{
				object current = this.enm.Current;
				IPermission permission = current as IPermission;
				if (permission != null)
				{
					this.enm.Current = permission;
					return true;
				}
				SecurityElement securityElement = current as SecurityElement;
				if (securityElement != null)
				{
					permission = this.m_permSet.CreatePermission(securityElement, this.enm.Index);
					if (permission != null)
					{
						this.enm.Current = permission;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04000A09 RID: 2569
		private PermissionSet m_permSet;

		// Token: 0x04000A0A RID: 2570
		private TokenBasedSetEnumerator enm;
	}
}
