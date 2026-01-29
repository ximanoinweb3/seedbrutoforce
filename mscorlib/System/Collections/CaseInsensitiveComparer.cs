using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x0200045D RID: 1117
	[ComVisible(true)]
	[Serializable]
	public class CaseInsensitiveComparer : IComparer
	{
		// Token: 0x06003645 RID: 13893 RVA: 0x000D0AAE File Offset: 0x000CECAE
		public CaseInsensitiveComparer()
		{
			this.m_compareInfo = CultureInfo.CurrentCulture.CompareInfo;
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000D0AC6 File Offset: 0x000CECC6
		public CaseInsensitiveComparer(CultureInfo culture)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			this.m_compareInfo = culture.CompareInfo;
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06003647 RID: 13895 RVA: 0x000D0AE8 File Offset: 0x000CECE8
		public static CaseInsensitiveComparer Default
		{
			get
			{
				return new CaseInsensitiveComparer(CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06003648 RID: 13896 RVA: 0x000D0AF4 File Offset: 0x000CECF4
		public static CaseInsensitiveComparer DefaultInvariant
		{
			get
			{
				if (CaseInsensitiveComparer.m_InvariantCaseInsensitiveComparer == null)
				{
					CaseInsensitiveComparer.m_InvariantCaseInsensitiveComparer = new CaseInsensitiveComparer(CultureInfo.InvariantCulture);
				}
				return CaseInsensitiveComparer.m_InvariantCaseInsensitiveComparer;
			}
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000D0B18 File Offset: 0x000CED18
		public int Compare(object a, object b)
		{
			string text = a as string;
			string text2 = b as string;
			if (text != null && text2 != null)
			{
				return this.m_compareInfo.Compare(text, text2, CompareOptions.IgnoreCase);
			}
			return Comparer.Default.Compare(a, b);
		}

		// Token: 0x040017F9 RID: 6137
		private CompareInfo m_compareInfo;

		// Token: 0x040017FA RID: 6138
		private static volatile CaseInsensitiveComparer m_InvariantCaseInsensitiveComparer;
	}
}
