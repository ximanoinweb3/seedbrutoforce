using System;
using System.Collections;
using System.Globalization;

namespace System.Security
{
	// Token: 0x020001E0 RID: 480
	[Serializable]
	internal sealed class PermissionTokenKeyComparer : IEqualityComparer
	{
		// Token: 0x06001D21 RID: 7457 RVA: 0x00064F3A File Offset: 0x0006313A
		public PermissionTokenKeyComparer()
		{
			this._caseSensitiveComparer = new Comparer(CultureInfo.InvariantCulture);
			this._info = CultureInfo.InvariantCulture.TextInfo;
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x00064F64 File Offset: 0x00063164
		[SecuritySafeCritical]
		public int Compare(object a, object b)
		{
			string text = a as string;
			string text2 = b as string;
			if (text == null || text2 == null)
			{
				return this._caseSensitiveComparer.Compare(a, b);
			}
			int num = this._caseSensitiveComparer.Compare(a, b);
			if (num == 0)
			{
				return 0;
			}
			if (SecurityManager.IsSameType(text, text2))
			{
				return 0;
			}
			return num;
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x00064FB2 File Offset: 0x000631B2
		public bool Equals(object a, object b)
		{
			return a == b || (a != null && b != null && this.Compare(a, b) == 0);
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x00064FD0 File Offset: 0x000631D0
		public int GetHashCode(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			string text = obj as string;
			if (text == null)
			{
				return obj.GetHashCode();
			}
			int num = text.IndexOf(',');
			if (num == -1)
			{
				num = text.Length;
			}
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				num2 = (num2 << 7 ^ (int)text[i] ^ num2 >> 25);
			}
			return num2;
		}

		// Token: 0x04000A2B RID: 2603
		private Comparer _caseSensitiveComparer;

		// Token: 0x04000A2C RID: 2604
		private TextInfo _info;
	}
}
