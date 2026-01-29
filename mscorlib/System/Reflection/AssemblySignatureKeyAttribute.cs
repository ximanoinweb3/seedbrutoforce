using System;

namespace System.Reflection
{
	// Token: 0x02000598 RID: 1432
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false, AllowMultiple = false)]
	[__DynamicallyInvokable]
	public sealed class AssemblySignatureKeyAttribute : Attribute
	{
		// Token: 0x06004350 RID: 17232 RVA: 0x000F7AC9 File Offset: 0x000F5CC9
		[__DynamicallyInvokable]
		public AssemblySignatureKeyAttribute(string publicKey, string countersignature)
		{
			this._publicKey = publicKey;
			this._countersignature = countersignature;
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06004351 RID: 17233 RVA: 0x000F7ADF File Offset: 0x000F5CDF
		[__DynamicallyInvokable]
		public string PublicKey
		{
			[__DynamicallyInvokable]
			get
			{
				return this._publicKey;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06004352 RID: 17234 RVA: 0x000F7AE7 File Offset: 0x000F5CE7
		[__DynamicallyInvokable]
		public string Countersignature
		{
			[__DynamicallyInvokable]
			get
			{
				return this._countersignature;
			}
		}

		// Token: 0x04001B54 RID: 6996
		private string _publicKey;

		// Token: 0x04001B55 RID: 6997
		private string _countersignature;
	}
}
