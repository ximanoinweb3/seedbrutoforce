using System;
using System.Globalization;

namespace System.Reflection
{
	// Token: 0x020005D2 RID: 1490
	internal class MetadataException : Exception
	{
		// Token: 0x060045A8 RID: 17832 RVA: 0x000FE4E2 File Offset: 0x000FC6E2
		internal MetadataException(int hr)
		{
			this.m_hr = hr;
		}

		// Token: 0x060045A9 RID: 17833 RVA: 0x000FE4F1 File Offset: 0x000FC6F1
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "MetadataException HResult = {0:x}.", this.m_hr);
		}

		// Token: 0x04001C9B RID: 7323
		private int m_hr;
	}
}
