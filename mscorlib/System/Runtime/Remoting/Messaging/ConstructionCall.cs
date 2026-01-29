using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200083D RID: 2109
	[SecurityCritical]
	[CLSCompliant(false)]
	[ComVisible(true)]
	[Serializable]
	public class ConstructionCall : MethodCall, IConstructionCallMessage, IMethodCallMessage, IMethodMessage, IMessage
	{
		// Token: 0x06005A6B RID: 23147 RVA: 0x0013C89F File Offset: 0x0013AA9F
		public ConstructionCall(Header[] headers) : base(headers)
		{
		}

		// Token: 0x06005A6C RID: 23148 RVA: 0x0013C8A8 File Offset: 0x0013AAA8
		public ConstructionCall(IMessage m) : base(m)
		{
		}

		// Token: 0x06005A6D RID: 23149 RVA: 0x0013C8B1 File Offset: 0x0013AAB1
		internal ConstructionCall(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06005A6E RID: 23150 RVA: 0x0013C8BC File Offset: 0x0013AABC
		[SecurityCritical]
		internal override bool FillSpecialHeader(string key, object value)
		{
			if (key != null)
			{
				if (key.Equals("__ActivationType"))
				{
					this._activationType = null;
				}
				else if (key.Equals("__ContextProperties"))
				{
					this._contextProperties = (IList)value;
				}
				else if (key.Equals("__CallSiteActivationAttributes"))
				{
					this._callSiteActivationAttributes = (object[])value;
				}
				else if (key.Equals("__Activator"))
				{
					this._activator = (IActivator)value;
				}
				else
				{
					if (!key.Equals("__ActivationTypeName"))
					{
						return base.FillSpecialHeader(key, value);
					}
					this._activationTypeName = (string)value;
				}
			}
			return true;
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06005A6F RID: 23151 RVA: 0x0013C95B File Offset: 0x0013AB5B
		public object[] CallSiteActivationAttributes
		{
			[SecurityCritical]
			get
			{
				return this._callSiteActivationAttributes;
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06005A70 RID: 23152 RVA: 0x0013C963 File Offset: 0x0013AB63
		public Type ActivationType
		{
			[SecurityCritical]
			get
			{
				if (this._activationType == null && this._activationTypeName != null)
				{
					this._activationType = RemotingServices.InternalGetTypeFromQualifiedTypeName(this._activationTypeName, false);
				}
				return this._activationType;
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06005A71 RID: 23153 RVA: 0x0013C993 File Offset: 0x0013AB93
		public string ActivationTypeName
		{
			[SecurityCritical]
			get
			{
				return this._activationTypeName;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06005A72 RID: 23154 RVA: 0x0013C99B File Offset: 0x0013AB9B
		public IList ContextProperties
		{
			[SecurityCritical]
			get
			{
				if (this._contextProperties == null)
				{
					this._contextProperties = new ArrayList();
				}
				return this._contextProperties;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06005A73 RID: 23155 RVA: 0x0013C9B8 File Offset: 0x0013ABB8
		public override IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				IDictionary externalProperties;
				lock (this)
				{
					if (this.InternalProperties == null)
					{
						this.InternalProperties = new Hashtable();
					}
					if (this.ExternalProperties == null)
					{
						this.ExternalProperties = new CCMDictionary(this, this.InternalProperties);
					}
					externalProperties = this.ExternalProperties;
				}
				return externalProperties;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06005A74 RID: 23156 RVA: 0x0013CA24 File Offset: 0x0013AC24
		// (set) Token: 0x06005A75 RID: 23157 RVA: 0x0013CA2C File Offset: 0x0013AC2C
		public IActivator Activator
		{
			[SecurityCritical]
			get
			{
				return this._activator;
			}
			[SecurityCritical]
			set
			{
				this._activator = value;
			}
		}

		// Token: 0x040028B0 RID: 10416
		internal Type _activationType;

		// Token: 0x040028B1 RID: 10417
		internal string _activationTypeName;

		// Token: 0x040028B2 RID: 10418
		internal IList _contextProperties;

		// Token: 0x040028B3 RID: 10419
		internal object[] _callSiteActivationAttributes;

		// Token: 0x040028B4 RID: 10420
		internal IActivator _activator;
	}
}
