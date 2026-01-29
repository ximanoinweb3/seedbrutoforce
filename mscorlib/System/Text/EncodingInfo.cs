using System;

namespace System.Text
{
	// Token: 0x02000A47 RID: 2631
	[Serializable]
	public sealed class EncodingInfo
	{
		// Token: 0x06006750 RID: 26448 RVA: 0x0015C052 File Offset: 0x0015A252
		internal EncodingInfo(int codePage, string name, string displayName)
		{
			this.iCodePage = codePage;
			this.strEncodingName = name;
			this.strDisplayName = displayName;
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06006751 RID: 26449 RVA: 0x0015C06F File Offset: 0x0015A26F
		public int CodePage
		{
			get
			{
				return this.iCodePage;
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06006752 RID: 26450 RVA: 0x0015C077 File Offset: 0x0015A277
		public string Name
		{
			get
			{
				return this.strEncodingName;
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06006753 RID: 26451 RVA: 0x0015C07F File Offset: 0x0015A27F
		public string DisplayName
		{
			get
			{
				return this.strDisplayName;
			}
		}

		// Token: 0x06006754 RID: 26452 RVA: 0x0015C087 File Offset: 0x0015A287
		public Encoding GetEncoding()
		{
			return Encoding.GetEncoding(this.iCodePage);
		}

		// Token: 0x06006755 RID: 26453 RVA: 0x0015C094 File Offset: 0x0015A294
		public override bool Equals(object value)
		{
			EncodingInfo encodingInfo = value as EncodingInfo;
			return encodingInfo != null && this.CodePage == encodingInfo.CodePage;
		}

		// Token: 0x06006756 RID: 26454 RVA: 0x0015C0BB File Offset: 0x0015A2BB
		public override int GetHashCode()
		{
			return this.CodePage;
		}

		// Token: 0x04002DFA RID: 11770
		private int iCodePage;

		// Token: 0x04002DFB RID: 11771
		private string strEncodingName;

		// Token: 0x04002DFC RID: 11772
		private string strDisplayName;
	}
}
