using System;
using System.Reflection;

namespace System.Runtime.InteropServices.TCEAdapterGen
{
	// Token: 0x02000996 RID: 2454
	internal class EventItfInfo
	{
		// Token: 0x06006289 RID: 25225 RVA: 0x0014FA47 File Offset: 0x0014DC47
		public EventItfInfo(string strEventItfName, string strSrcItfName, string strEventProviderName, RuntimeAssembly asmImport, RuntimeAssembly asmSrcItf)
		{
			this.m_strEventItfName = strEventItfName;
			this.m_strSrcItfName = strSrcItfName;
			this.m_strEventProviderName = strEventProviderName;
			this.m_asmImport = asmImport;
			this.m_asmSrcItf = asmSrcItf;
		}

		// Token: 0x0600628A RID: 25226 RVA: 0x0014FA74 File Offset: 0x0014DC74
		public Type GetEventItfType()
		{
			Type type = this.m_asmImport.GetType(this.m_strEventItfName, true, false);
			if (type != null && !type.IsVisible)
			{
				type = null;
			}
			return type;
		}

		// Token: 0x0600628B RID: 25227 RVA: 0x0014FAAC File Offset: 0x0014DCAC
		public Type GetSrcItfType()
		{
			Type type = this.m_asmSrcItf.GetType(this.m_strSrcItfName, true, false);
			if (type != null && !type.IsVisible)
			{
				type = null;
			}
			return type;
		}

		// Token: 0x0600628C RID: 25228 RVA: 0x0014FAE1 File Offset: 0x0014DCE1
		public string GetEventProviderName()
		{
			return this.m_strEventProviderName;
		}

		// Token: 0x04002C15 RID: 11285
		private string m_strEventItfName;

		// Token: 0x04002C16 RID: 11286
		private string m_strSrcItfName;

		// Token: 0x04002C17 RID: 11287
		private string m_strEventProviderName;

		// Token: 0x04002C18 RID: 11288
		private RuntimeAssembly m_asmImport;

		// Token: 0x04002C19 RID: 11289
		private RuntimeAssembly m_asmSrcItf;
	}
}
