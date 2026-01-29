using System;

namespace System.Runtime.InteropServices.TCEAdapterGen
{
	// Token: 0x02000997 RID: 2455
	internal static class NameSpaceExtractor
	{
		// Token: 0x0600628D RID: 25229 RVA: 0x0014FAEC File Offset: 0x0014DCEC
		public static string ExtractNameSpace(string FullyQualifiedTypeName)
		{
			int num = FullyQualifiedTypeName.LastIndexOf(NameSpaceExtractor.NameSpaceSeperator);
			if (num == -1)
			{
				return "";
			}
			return FullyQualifiedTypeName.Substring(0, num);
		}

		// Token: 0x04002C1A RID: 11290
		private static char NameSpaceSeperator = '.';
	}
}
