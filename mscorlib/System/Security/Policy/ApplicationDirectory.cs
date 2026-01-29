using System;
using System.Runtime.InteropServices;
using System.Security.Util;

namespace System.Security.Policy
{
	// Token: 0x02000314 RID: 788
	[ComVisible(true)]
	[Serializable]
	public sealed class ApplicationDirectory : EvidenceBase
	{
		// Token: 0x06002844 RID: 10308 RVA: 0x00094584 File Offset: 0x00092784
		public ApplicationDirectory(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.m_appDirectory = new URLString(name);
		}

		// Token: 0x06002845 RID: 10309 RVA: 0x000945A6 File Offset: 0x000927A6
		private ApplicationDirectory(URLString appDirectory)
		{
			this.m_appDirectory = appDirectory;
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x000945B5 File Offset: 0x000927B5
		public string Directory
		{
			get
			{
				return this.m_appDirectory.ToString();
			}
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x000945C4 File Offset: 0x000927C4
		public override bool Equals(object o)
		{
			ApplicationDirectory applicationDirectory = o as ApplicationDirectory;
			return applicationDirectory != null && this.m_appDirectory.Equals(applicationDirectory.m_appDirectory);
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x000945EE File Offset: 0x000927EE
		public override int GetHashCode()
		{
			return this.m_appDirectory.GetHashCode();
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x000945FB File Offset: 0x000927FB
		public override EvidenceBase Clone()
		{
			return new ApplicationDirectory(this.m_appDirectory);
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x00094608 File Offset: 0x00092808
		public object Copy()
		{
			return this.Clone();
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x00094610 File Offset: 0x00092810
		internal SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.ApplicationDirectory");
			securityElement.AddAttribute("version", "1");
			if (this.m_appDirectory != null)
			{
				securityElement.AddChild(new SecurityElement("Directory", this.m_appDirectory.ToString()));
			}
			return securityElement;
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x0009465C File Offset: 0x0009285C
		public override string ToString()
		{
			return this.ToXml().ToString();
		}

		// Token: 0x0400104E RID: 4174
		private URLString m_appDirectory;
	}
}
