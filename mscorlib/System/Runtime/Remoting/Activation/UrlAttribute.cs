using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Security;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x02000872 RID: 2162
	[SecurityCritical]
	[ComVisible(true)]
	[Serializable]
	public sealed class UrlAttribute : ContextAttribute
	{
		// Token: 0x06005C3D RID: 23613 RVA: 0x001444B0 File Offset: 0x001426B0
		[SecurityCritical]
		public UrlAttribute(string callsiteURL) : base(UrlAttribute.propertyName)
		{
			if (callsiteURL == null)
			{
				throw new ArgumentNullException("callsiteURL");
			}
			this.url = callsiteURL;
		}

		// Token: 0x06005C3E RID: 23614 RVA: 0x001444D2 File Offset: 0x001426D2
		[SecuritySafeCritical]
		public override bool Equals(object o)
		{
			return o is IContextProperty && o is UrlAttribute && ((UrlAttribute)o).UrlValue.Equals(this.url);
		}

		// Token: 0x06005C3F RID: 23615 RVA: 0x001444FC File Offset: 0x001426FC
		[SecuritySafeCritical]
		public override int GetHashCode()
		{
			return this.url.GetHashCode();
		}

		// Token: 0x06005C40 RID: 23616 RVA: 0x00144509 File Offset: 0x00142709
		[SecurityCritical]
		[ComVisible(true)]
		public override bool IsContextOK(Context ctx, IConstructionCallMessage msg)
		{
			return false;
		}

		// Token: 0x06005C41 RID: 23617 RVA: 0x0014450C File Offset: 0x0014270C
		[SecurityCritical]
		[ComVisible(true)]
		public override void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
		{
		}

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06005C42 RID: 23618 RVA: 0x0014450E File Offset: 0x0014270E
		public string UrlValue
		{
			[SecurityCritical]
			get
			{
				return this.url;
			}
		}

		// Token: 0x0400294F RID: 10575
		private string url;

		// Token: 0x04002950 RID: 10576
		private static string propertyName = "UrlAttribute";
	}
}
