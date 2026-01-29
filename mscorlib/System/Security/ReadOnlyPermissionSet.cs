using System;
using System.Collections;
using System.Runtime.Serialization;

namespace System.Security
{
	// Token: 0x020001E6 RID: 486
	[Serializable]
	public sealed class ReadOnlyPermissionSet : PermissionSet
	{
		// Token: 0x06001D76 RID: 7542 RVA: 0x00066C64 File Offset: 0x00064E64
		public ReadOnlyPermissionSet(SecurityElement permissionSetXml)
		{
			if (permissionSetXml == null)
			{
				throw new ArgumentNullException("permissionSetXml");
			}
			this.m_originXml = permissionSetXml.Copy();
			base.FromXml(this.m_originXml);
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00066C92 File Offset: 0x00064E92
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
			this.m_deserializing = true;
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x00066C9B File Offset: 0x00064E9B
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
			this.m_deserializing = false;
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x00066CA4 File Offset: 0x00064EA4
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x00066CA7 File Offset: 0x00064EA7
		public override PermissionSet Copy()
		{
			return new ReadOnlyPermissionSet(this.m_originXml);
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x00066CB4 File Offset: 0x00064EB4
		public override SecurityElement ToXml()
		{
			return this.m_originXml.Copy();
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x00066CC1 File Offset: 0x00064EC1
		protected override IEnumerator GetEnumeratorImpl()
		{
			return new ReadOnlyPermissionSetEnumerator(base.GetEnumeratorImpl());
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x00066CD0 File Offset: 0x00064ED0
		protected override IPermission GetPermissionImpl(Type permClass)
		{
			IPermission permissionImpl = base.GetPermissionImpl(permClass);
			if (permissionImpl == null)
			{
				return null;
			}
			return permissionImpl.Copy();
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x00066CF0 File Offset: 0x00064EF0
		protected override IPermission AddPermissionImpl(IPermission perm)
		{
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ModifyROPermSet"));
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x00066D01 File Offset: 0x00064F01
		public override void FromXml(SecurityElement et)
		{
			if (this.m_deserializing)
			{
				base.FromXml(et);
				return;
			}
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ModifyROPermSet"));
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x00066D22 File Offset: 0x00064F22
		protected override IPermission RemovePermissionImpl(Type permClass)
		{
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ModifyROPermSet"));
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x00066D33 File Offset: 0x00064F33
		protected override IPermission SetPermissionImpl(IPermission perm)
		{
			throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ModifyROPermSet"));
		}

		// Token: 0x04000A46 RID: 2630
		private SecurityElement m_originXml;

		// Token: 0x04000A47 RID: 2631
		[NonSerialized]
		private bool m_deserializing;
	}
}
