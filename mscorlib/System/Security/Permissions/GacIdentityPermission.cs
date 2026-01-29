using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002E5 RID: 741
	[ComVisible(true)]
	[Serializable]
	public sealed class GacIdentityPermission : CodeAccessPermission, IBuiltInPermission
	{
		// Token: 0x06002685 RID: 9861 RVA: 0x0008BBE3 File Offset: 0x00089DE3
		public GacIdentityPermission(PermissionState state)
		{
			if (state != PermissionState.Unrestricted && state != PermissionState.None)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidPermissionState"));
			}
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x0008BC02 File Offset: 0x00089E02
		public GacIdentityPermission()
		{
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x0008BC0A File Offset: 0x00089E0A
		public override IPermission Copy()
		{
			return new GacIdentityPermission();
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x0008BC11 File Offset: 0x00089E11
		public override bool IsSubsetOf(IPermission target)
		{
			if (target == null)
			{
				return false;
			}
			if (!(target is GacIdentityPermission))
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_WrongType", new object[]
				{
					base.GetType().FullName
				}));
			}
			return true;
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x0008BC45 File Offset: 0x00089E45
		public override IPermission Intersect(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			if (!(target is GacIdentityPermission))
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_WrongType", new object[]
				{
					base.GetType().FullName
				}));
			}
			return this.Copy();
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x0008BC7E File Offset: 0x00089E7E
		public override IPermission Union(IPermission target)
		{
			if (target == null)
			{
				return this.Copy();
			}
			if (!(target is GacIdentityPermission))
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_WrongType", new object[]
				{
					base.GetType().FullName
				}));
			}
			return this.Copy();
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x0008BCBC File Offset: 0x00089EBC
		public override SecurityElement ToXml()
		{
			return CodeAccessPermission.CreatePermissionElement(this, "System.Security.Permissions.GacIdentityPermission");
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x0008BCD6 File Offset: 0x00089ED6
		public override void FromXml(SecurityElement securityElement)
		{
			CodeAccessPermission.ValidateElement(securityElement, this);
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x0008BCDF File Offset: 0x00089EDF
		int IBuiltInPermission.GetTokenIndex()
		{
			return GacIdentityPermission.GetTokenIndex();
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x0008BCE6 File Offset: 0x00089EE6
		internal static int GetTokenIndex()
		{
			return 15;
		}
	}
}
