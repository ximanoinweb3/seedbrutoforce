using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C2 RID: 1986
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapQName : ISoapXsd
	{
		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x0600568A RID: 22154 RVA: 0x001319F3 File Offset: 0x0012FBF3
		public static string XsdType
		{
			get
			{
				return "QName";
			}
		}

		// Token: 0x0600568B RID: 22155 RVA: 0x001319FA File Offset: 0x0012FBFA
		public string GetXsdType()
		{
			return SoapQName.XsdType;
		}

		// Token: 0x0600568C RID: 22156 RVA: 0x00131A01 File Offset: 0x0012FC01
		public SoapQName()
		{
		}

		// Token: 0x0600568D RID: 22157 RVA: 0x00131A09 File Offset: 0x0012FC09
		public SoapQName(string value)
		{
			this._name = value;
		}

		// Token: 0x0600568E RID: 22158 RVA: 0x00131A18 File Offset: 0x0012FC18
		public SoapQName(string key, string name)
		{
			this._name = name;
			this._key = key;
		}

		// Token: 0x0600568F RID: 22159 RVA: 0x00131A2E File Offset: 0x0012FC2E
		public SoapQName(string key, string name, string namespaceValue)
		{
			this._name = name;
			this._namespace = namespaceValue;
			this._key = key;
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06005690 RID: 22160 RVA: 0x00131A4B File Offset: 0x0012FC4B
		// (set) Token: 0x06005691 RID: 22161 RVA: 0x00131A53 File Offset: 0x0012FC53
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06005692 RID: 22162 RVA: 0x00131A5C File Offset: 0x0012FC5C
		// (set) Token: 0x06005693 RID: 22163 RVA: 0x00131A64 File Offset: 0x0012FC64
		public string Namespace
		{
			get
			{
				return this._namespace;
			}
			set
			{
				this._namespace = value;
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06005694 RID: 22164 RVA: 0x00131A6D File Offset: 0x0012FC6D
		// (set) Token: 0x06005695 RID: 22165 RVA: 0x00131A75 File Offset: 0x0012FC75
		public string Key
		{
			get
			{
				return this._key;
			}
			set
			{
				this._key = value;
			}
		}

		// Token: 0x06005696 RID: 22166 RVA: 0x00131A7E File Offset: 0x0012FC7E
		public override string ToString()
		{
			if (this._key == null || this._key.Length == 0)
			{
				return this._name;
			}
			return this._key + ":" + this._name;
		}

		// Token: 0x06005697 RID: 22167 RVA: 0x00131AB4 File Offset: 0x0012FCB4
		public static SoapQName Parse(string value)
		{
			if (value == null)
			{
				return new SoapQName();
			}
			string key = "";
			string name = value;
			int num = value.IndexOf(':');
			if (num > 0)
			{
				key = value.Substring(0, num);
				name = value.Substring(num + 1);
			}
			return new SoapQName(key, name);
		}

		// Token: 0x04002765 RID: 10085
		private string _name;

		// Token: 0x04002766 RID: 10086
		private string _namespace;

		// Token: 0x04002767 RID: 10087
		private string _key;
	}
}
