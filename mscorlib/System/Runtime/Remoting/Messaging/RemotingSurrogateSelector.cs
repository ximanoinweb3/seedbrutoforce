using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200084E RID: 2126
	[SecurityCritical]
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.Infrastructure)]
	public class RemotingSurrogateSelector : ISurrogateSelector
	{
		// Token: 0x06005B25 RID: 23333 RVA: 0x0013ECD3 File Offset: 0x0013CED3
		public RemotingSurrogateSelector()
		{
			this._messageSurrogate = new MessageSurrogate(this);
		}

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06005B27 RID: 23335 RVA: 0x0013ED06 File Offset: 0x0013CF06
		// (set) Token: 0x06005B26 RID: 23334 RVA: 0x0013ECFD File Offset: 0x0013CEFD
		public MessageSurrogateFilter Filter
		{
			get
			{
				return this._filter;
			}
			set
			{
				this._filter = value;
			}
		}

		// Token: 0x06005B28 RID: 23336 RVA: 0x0013ED10 File Offset: 0x0013CF10
		public void SetRootObject(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			this._rootObj = obj;
			SoapMessageSurrogate soapMessageSurrogate = this._messageSurrogate as SoapMessageSurrogate;
			if (soapMessageSurrogate != null)
			{
				soapMessageSurrogate.SetRootObject(this._rootObj);
			}
		}

		// Token: 0x06005B29 RID: 23337 RVA: 0x0013ED4D File Offset: 0x0013CF4D
		public object GetRootObject()
		{
			return this._rootObj;
		}

		// Token: 0x06005B2A RID: 23338 RVA: 0x0013ED55 File Offset: 0x0013CF55
		[SecurityCritical]
		public virtual void ChainSelector(ISurrogateSelector selector)
		{
			this._next = selector;
		}

		// Token: 0x06005B2B RID: 23339 RVA: 0x0013ED60 File Offset: 0x0013CF60
		[SecurityCritical]
		public virtual ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector ssout)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (type.IsMarshalByRef)
			{
				ssout = this;
				return this._remotingSurrogate;
			}
			if (RemotingSurrogateSelector.s_IMethodCallMessageType.IsAssignableFrom(type) || RemotingSurrogateSelector.s_IMethodReturnMessageType.IsAssignableFrom(type))
			{
				ssout = this;
				return this._messageSurrogate;
			}
			if (RemotingSurrogateSelector.s_ObjRefType.IsAssignableFrom(type))
			{
				ssout = this;
				return this._objRefSurrogate;
			}
			if (this._next != null)
			{
				return this._next.GetSurrogate(type, context, out ssout);
			}
			ssout = null;
			return null;
		}

		// Token: 0x06005B2C RID: 23340 RVA: 0x0013EDE9 File Offset: 0x0013CFE9
		[SecurityCritical]
		public virtual ISurrogateSelector GetNextSelector()
		{
			return this._next;
		}

		// Token: 0x06005B2D RID: 23341 RVA: 0x0013EDF1 File Offset: 0x0013CFF1
		public virtual void UseSoapFormat()
		{
			this._messageSurrogate = new SoapMessageSurrogate(this);
			((SoapMessageSurrogate)this._messageSurrogate).SetRootObject(this._rootObj);
		}

		// Token: 0x040028F3 RID: 10483
		private static Type s_IMethodCallMessageType = typeof(IMethodCallMessage);

		// Token: 0x040028F4 RID: 10484
		private static Type s_IMethodReturnMessageType = typeof(IMethodReturnMessage);

		// Token: 0x040028F5 RID: 10485
		private static Type s_ObjRefType = typeof(ObjRef);

		// Token: 0x040028F6 RID: 10486
		private object _rootObj;

		// Token: 0x040028F7 RID: 10487
		private ISurrogateSelector _next;

		// Token: 0x040028F8 RID: 10488
		private RemotingSurrogate _remotingSurrogate = new RemotingSurrogate();

		// Token: 0x040028F9 RID: 10489
		private ObjRefSurrogate _objRefSurrogate = new ObjRefSurrogate();

		// Token: 0x040028FA RID: 10490
		private ISerializationSurrogate _messageSurrogate;

		// Token: 0x040028FB RID: 10491
		private MessageSurrogateFilter _filter;
	}
}
