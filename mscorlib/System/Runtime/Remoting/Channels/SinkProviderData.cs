using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000821 RID: 2081
	[ComVisible(true)]
	public class SinkProviderData
	{
		// Token: 0x0600590C RID: 22796 RVA: 0x00138CCB File Offset: 0x00136ECB
		public SinkProviderData(string name)
		{
			this._name = name;
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x0600590D RID: 22797 RVA: 0x00138CF5 File Offset: 0x00136EF5
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x0600590E RID: 22798 RVA: 0x00138CFD File Offset: 0x00136EFD
		public IDictionary Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x0600590F RID: 22799 RVA: 0x00138D05 File Offset: 0x00136F05
		public IList Children
		{
			get
			{
				return this._children;
			}
		}

		// Token: 0x04002843 RID: 10307
		private string _name;

		// Token: 0x04002844 RID: 10308
		private Hashtable _properties = new Hashtable(StringComparer.InvariantCultureIgnoreCase);

		// Token: 0x04002845 RID: 10309
		private ArrayList _children = new ArrayList();
	}
}
