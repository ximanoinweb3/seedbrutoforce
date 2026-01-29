using System;
using System.Security.Util;

namespace System.Security.Permissions
{
	// Token: 0x020002B0 RID: 688
	[Serializable]
	internal class EnvironmentStringExpressionSet : StringExpressionSet
	{
		// Token: 0x06002489 RID: 9353 RVA: 0x00084BDC File Offset: 0x00082DDC
		public EnvironmentStringExpressionSet() : base(true, null, false)
		{
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x00084BE7 File Offset: 0x00082DE7
		public EnvironmentStringExpressionSet(string str) : base(true, str, false)
		{
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x00084BF2 File Offset: 0x00082DF2
		protected override StringExpressionSet CreateNewEmpty()
		{
			return new EnvironmentStringExpressionSet();
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x00084BF9 File Offset: 0x00082DF9
		protected override bool StringSubsetString(string left, string right, bool ignoreCase)
		{
			if (!ignoreCase)
			{
				return string.Compare(left, right, StringComparison.Ordinal) == 0;
			}
			return string.Compare(left, right, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x00084C15 File Offset: 0x00082E15
		protected override string ProcessWholeString(string str)
		{
			return str;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x00084C18 File Offset: 0x00082E18
		protected override string ProcessSingleString(string str)
		{
			return str;
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x00084C1B File Offset: 0x00082E1B
		[SecuritySafeCritical]
		public override string ToString()
		{
			return base.UnsafeToString();
		}
	}
}
