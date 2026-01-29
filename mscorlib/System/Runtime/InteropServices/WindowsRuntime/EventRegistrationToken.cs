using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009B3 RID: 2483
	[__DynamicallyInvokable]
	public struct EventRegistrationToken
	{
		// Token: 0x06006347 RID: 25415 RVA: 0x00151B9B File Offset: 0x0014FD9B
		internal EventRegistrationToken(ulong value)
		{
			this.m_value = value;
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x06006348 RID: 25416 RVA: 0x00151BA4 File Offset: 0x0014FDA4
		internal ulong Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x06006349 RID: 25417 RVA: 0x00151BAC File Offset: 0x0014FDAC
		[__DynamicallyInvokable]
		public static bool operator ==(EventRegistrationToken left, EventRegistrationToken right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600634A RID: 25418 RVA: 0x00151BC1 File Offset: 0x0014FDC1
		[__DynamicallyInvokable]
		public static bool operator !=(EventRegistrationToken left, EventRegistrationToken right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0600634B RID: 25419 RVA: 0x00151BDC File Offset: 0x0014FDDC
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return obj is EventRegistrationToken && ((EventRegistrationToken)obj).Value == this.Value;
		}

		// Token: 0x0600634C RID: 25420 RVA: 0x00151C09 File Offset: 0x0014FE09
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return this.m_value.GetHashCode();
		}

		// Token: 0x04002C34 RID: 11316
		internal ulong m_value;
	}
}
