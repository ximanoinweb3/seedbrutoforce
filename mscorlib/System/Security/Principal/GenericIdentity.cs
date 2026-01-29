using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Claims;

namespace System.Security.Principal
{
	// Token: 0x020002F5 RID: 757
	[ComVisible(true)]
	[Serializable]
	public class GenericIdentity : ClaimsIdentity
	{
		// Token: 0x06002764 RID: 10084 RVA: 0x000901BD File Offset: 0x0008E3BD
		[SecuritySafeCritical]
		public GenericIdentity(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_name = name;
			this.m_type = "";
			this.AddNameClaim();
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x000901EB File Offset: 0x0008E3EB
		[SecuritySafeCritical]
		public GenericIdentity(string name, string type)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.m_name = name;
			this.m_type = type;
			this.AddNameClaim();
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x00090223 File Offset: 0x0008E423
		private GenericIdentity()
		{
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x0009022B File Offset: 0x0008E42B
		protected GenericIdentity(GenericIdentity identity) : base(identity)
		{
			this.m_name = identity.m_name;
			this.m_type = identity.m_type;
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x0009024C File Offset: 0x0008E44C
		public override ClaimsIdentity Clone()
		{
			return new GenericIdentity(this);
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x00090254 File Offset: 0x0008E454
		public override IEnumerable<Claim> Claims
		{
			get
			{
				return base.Claims;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600276A RID: 10090 RVA: 0x0009025C File Offset: 0x0008E45C
		public override string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x00090264 File Offset: 0x0008E464
		public override string AuthenticationType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600276C RID: 10092 RVA: 0x0009026C File Offset: 0x0008E46C
		public override bool IsAuthenticated
		{
			get
			{
				return !this.m_name.Equals("");
			}
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x00090284 File Offset: 0x0008E484
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			bool flag = false;
			using (IEnumerator<Claim> enumerator = base.Claims.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Claim claim = enumerator.Current;
					flag = true;
				}
			}
			if (!flag)
			{
				this.AddNameClaim();
			}
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x000902DC File Offset: 0x0008E4DC
		[SecuritySafeCritical]
		private void AddNameClaim()
		{
			if (this.m_name != null)
			{
				base.AddClaim(new Claim(base.NameClaimType, this.m_name, "http://www.w3.org/2001/XMLSchema#string", "LOCAL AUTHORITY", "LOCAL AUTHORITY", this));
			}
		}

		// Token: 0x04000F4F RID: 3919
		private string m_name;

		// Token: 0x04000F50 RID: 3920
		private string m_type;
	}
}
