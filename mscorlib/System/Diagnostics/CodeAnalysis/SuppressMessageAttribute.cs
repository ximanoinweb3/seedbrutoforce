using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x020003ED RID: 1005
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
	[Conditional("CODE_ANALYSIS")]
	[__DynamicallyInvokable]
	public sealed class SuppressMessageAttribute : Attribute
	{
		// Token: 0x06003306 RID: 13062 RVA: 0x000C2291 File Offset: 0x000C0491
		[__DynamicallyInvokable]
		public SuppressMessageAttribute(string category, string checkId)
		{
			this.category = category;
			this.checkId = checkId;
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06003307 RID: 13063 RVA: 0x000C22A7 File Offset: 0x000C04A7
		[__DynamicallyInvokable]
		public string Category
		{
			[__DynamicallyInvokable]
			get
			{
				return this.category;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06003308 RID: 13064 RVA: 0x000C22AF File Offset: 0x000C04AF
		[__DynamicallyInvokable]
		public string CheckId
		{
			[__DynamicallyInvokable]
			get
			{
				return this.checkId;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x000C22B7 File Offset: 0x000C04B7
		// (set) Token: 0x0600330A RID: 13066 RVA: 0x000C22BF File Offset: 0x000C04BF
		[__DynamicallyInvokable]
		public string Scope
		{
			[__DynamicallyInvokable]
			get
			{
				return this.scope;
			}
			[__DynamicallyInvokable]
			set
			{
				this.scope = value;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x0600330B RID: 13067 RVA: 0x000C22C8 File Offset: 0x000C04C8
		// (set) Token: 0x0600330C RID: 13068 RVA: 0x000C22D0 File Offset: 0x000C04D0
		[__DynamicallyInvokable]
		public string Target
		{
			[__DynamicallyInvokable]
			get
			{
				return this.target;
			}
			[__DynamicallyInvokable]
			set
			{
				this.target = value;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x0600330D RID: 13069 RVA: 0x000C22D9 File Offset: 0x000C04D9
		// (set) Token: 0x0600330E RID: 13070 RVA: 0x000C22E1 File Offset: 0x000C04E1
		[__DynamicallyInvokable]
		public string MessageId
		{
			[__DynamicallyInvokable]
			get
			{
				return this.messageId;
			}
			[__DynamicallyInvokable]
			set
			{
				this.messageId = value;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x0600330F RID: 13071 RVA: 0x000C22EA File Offset: 0x000C04EA
		// (set) Token: 0x06003310 RID: 13072 RVA: 0x000C22F2 File Offset: 0x000C04F2
		[__DynamicallyInvokable]
		public string Justification
		{
			[__DynamicallyInvokable]
			get
			{
				return this.justification;
			}
			[__DynamicallyInvokable]
			set
			{
				this.justification = value;
			}
		}

		// Token: 0x04001666 RID: 5734
		private string category;

		// Token: 0x04001667 RID: 5735
		private string justification;

		// Token: 0x04001668 RID: 5736
		private string checkId;

		// Token: 0x04001669 RID: 5737
		private string scope;

		// Token: 0x0400166A RID: 5738
		private string target;

		// Token: 0x0400166B RID: 5739
		private string messageId;
	}
}
