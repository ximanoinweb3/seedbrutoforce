using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security.Principal
{
	// Token: 0x02000311 RID: 785
	[ComVisible(false)]
	[Serializable]
	public sealed class IdentityNotMappedException : SystemException
	{
		// Token: 0x0600282E RID: 10286 RVA: 0x000943A8 File Offset: 0x000925A8
		public IdentityNotMappedException() : base(Environment.GetResourceString("IdentityReference_IdentityNotMapped"))
		{
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x000943BA File Offset: 0x000925BA
		public IdentityNotMappedException(string message) : base(message)
		{
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x000943C3 File Offset: 0x000925C3
		public IdentityNotMappedException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x000943CD File Offset: 0x000925CD
		internal IdentityNotMappedException(string message, IdentityReferenceCollection unmappedIdentities) : this(message)
		{
			this.unmappedIdentities = unmappedIdentities;
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000943DD File Offset: 0x000925DD
		internal IdentityNotMappedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x000943E7 File Offset: 0x000925E7
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06002834 RID: 10292 RVA: 0x000943F1 File Offset: 0x000925F1
		public IdentityReferenceCollection UnmappedIdentities
		{
			get
			{
				if (this.unmappedIdentities == null)
				{
					this.unmappedIdentities = new IdentityReferenceCollection();
				}
				return this.unmappedIdentities;
			}
		}

		// Token: 0x0400104B RID: 4171
		private IdentityReferenceCollection unmappedIdentities;
	}
}
