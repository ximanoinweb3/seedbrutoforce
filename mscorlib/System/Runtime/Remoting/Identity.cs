using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Lifetime;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Cryptography;
using System.Threading;

namespace System.Runtime.Remoting
{
	// Token: 0x02000784 RID: 1924
	internal class Identity
	{
		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x0600541D RID: 21533 RVA: 0x0012A5B8 File Offset: 0x001287B8
		internal static string ProcessIDGuid
		{
			get
			{
				return SharedStatics.Remoting_Identity_IDGuid;
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x0600541E RID: 21534 RVA: 0x0012A5BF File Offset: 0x001287BF
		internal static string AppDomainUniqueId
		{
			get
			{
				if (Identity.s_configuredAppDomainGuid != null)
				{
					return Identity.s_configuredAppDomainGuid;
				}
				return Identity.s_originalAppDomainGuid;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x0600541F RID: 21535 RVA: 0x0012A5D3 File Offset: 0x001287D3
		internal static string IDGuidString
		{
			get
			{
				return Identity.s_IDGuidString;
			}
		}

		// Token: 0x06005420 RID: 21536 RVA: 0x0012A5DC File Offset: 0x001287DC
		internal static string RemoveAppNameOrAppGuidIfNecessary(string uri)
		{
			if (uri == null || uri.Length <= 1 || uri[0] != '/')
			{
				return uri;
			}
			string text;
			if (Identity.s_configuredAppDomainGuidString != null)
			{
				text = Identity.s_configuredAppDomainGuidString;
				if (uri.Length > text.Length && Identity.StringStartsWith(uri, text))
				{
					return uri.Substring(text.Length);
				}
			}
			text = Identity.s_originalAppDomainGuidString;
			if (uri.Length > text.Length && Identity.StringStartsWith(uri, text))
			{
				return uri.Substring(text.Length);
			}
			string applicationName = RemotingConfiguration.ApplicationName;
			if (applicationName != null && uri.Length > applicationName.Length + 2 && string.Compare(uri, 1, applicationName, 0, applicationName.Length, true, CultureInfo.InvariantCulture) == 0 && uri[applicationName.Length + 1] == '/')
			{
				return uri.Substring(applicationName.Length + 2);
			}
			uri = uri.Substring(1);
			return uri;
		}

		// Token: 0x06005421 RID: 21537 RVA: 0x0012A6B8 File Offset: 0x001288B8
		private static bool StringStartsWith(string s1, string prefix)
		{
			return s1.Length >= prefix.Length && string.CompareOrdinal(s1, 0, prefix, 0, prefix.Length) == 0;
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06005422 RID: 21538 RVA: 0x0012A6DC File Offset: 0x001288DC
		internal static string ProcessGuid
		{
			get
			{
				return Identity.ProcessIDGuid;
			}
		}

		// Token: 0x06005423 RID: 21539 RVA: 0x0012A6E3 File Offset: 0x001288E3
		private static int GetNextSeqNum()
		{
			return SharedStatics.Remoting_Identity_GetNextSeqNum();
		}

		// Token: 0x06005424 RID: 21540 RVA: 0x0012A6EC File Offset: 0x001288EC
		private static byte[] GetRandomBytes()
		{
			byte[] array = new byte[18];
			Identity.s_rng.GetBytes(array);
			return array;
		}

		// Token: 0x06005425 RID: 21541 RVA: 0x0012A70D File Offset: 0x0012890D
		internal Identity(string objURI, string URL)
		{
			if (URL != null)
			{
				this._flags |= 256;
				this._URL = URL;
			}
			this.SetOrCreateURI(objURI, true);
		}

		// Token: 0x06005426 RID: 21542 RVA: 0x0012A739 File Offset: 0x00128939
		internal Identity(bool bContextBound)
		{
			if (bContextBound)
			{
				this._flags |= 16;
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06005427 RID: 21543 RVA: 0x0012A753 File Offset: 0x00128953
		internal bool IsContextBound
		{
			get
			{
				return (this._flags & 16) == 16;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06005428 RID: 21544 RVA: 0x0012A762 File Offset: 0x00128962
		// (set) Token: 0x06005429 RID: 21545 RVA: 0x0012A76C File Offset: 0x0012896C
		internal bool IsInitializing
		{
			get
			{
				return this._initializing;
			}
			set
			{
				this._initializing = value;
			}
		}

		// Token: 0x0600542A RID: 21546 RVA: 0x0012A777 File Offset: 0x00128977
		internal bool IsWellKnown()
		{
			return (this._flags & 256) == 256;
		}

		// Token: 0x0600542B RID: 21547 RVA: 0x0012A78C File Offset: 0x0012898C
		internal void SetInIDTable()
		{
			int flags;
			int value;
			do
			{
				flags = this._flags;
				value = (this._flags | 4);
			}
			while (flags != Interlocked.CompareExchange(ref this._flags, value, flags));
		}

		// Token: 0x0600542C RID: 21548 RVA: 0x0012A7BC File Offset: 0x001289BC
		[SecurityCritical]
		internal void ResetInIDTable(bool bResetURI)
		{
			int flags;
			int value;
			do
			{
				flags = this._flags;
				value = (this._flags & -5);
			}
			while (flags != Interlocked.CompareExchange(ref this._flags, value, flags));
			if (bResetURI)
			{
				((ObjRef)this._objRef).URI = null;
				this._ObjURI = null;
			}
		}

		// Token: 0x0600542D RID: 21549 RVA: 0x0012A805 File Offset: 0x00128A05
		internal bool IsInIDTable()
		{
			return (this._flags & 4) == 4;
		}

		// Token: 0x0600542E RID: 21550 RVA: 0x0012A814 File Offset: 0x00128A14
		internal void SetFullyConnected()
		{
			int flags;
			int value;
			do
			{
				flags = this._flags;
				value = (this._flags & -4);
			}
			while (flags != Interlocked.CompareExchange(ref this._flags, value, flags));
		}

		// Token: 0x0600542F RID: 21551 RVA: 0x0012A842 File Offset: 0x00128A42
		internal bool IsFullyDisconnected()
		{
			return (this._flags & 1) == 1;
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x0012A84F File Offset: 0x00128A4F
		internal bool IsRemoteDisconnected()
		{
			return (this._flags & 2) == 2;
		}

		// Token: 0x06005431 RID: 21553 RVA: 0x0012A85C File Offset: 0x00128A5C
		internal bool IsDisconnected()
		{
			return this.IsFullyDisconnected() || this.IsRemoteDisconnected();
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06005432 RID: 21554 RVA: 0x0012A86E File Offset: 0x00128A6E
		internal string URI
		{
			get
			{
				if (this.IsWellKnown())
				{
					return this._URL;
				}
				return this._ObjURI;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06005433 RID: 21555 RVA: 0x0012A885 File Offset: 0x00128A85
		internal string ObjURI
		{
			get
			{
				return this._ObjURI;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06005434 RID: 21556 RVA: 0x0012A88D File Offset: 0x00128A8D
		internal MarshalByRefObject TPOrObject
		{
			get
			{
				return (MarshalByRefObject)this._tpOrObject;
			}
		}

		// Token: 0x06005435 RID: 21557 RVA: 0x0012A89A File Offset: 0x00128A9A
		internal object RaceSetTransparentProxy(object tpObj)
		{
			if (this._tpOrObject == null)
			{
				Interlocked.CompareExchange(ref this._tpOrObject, tpObj, null);
			}
			return this._tpOrObject;
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06005436 RID: 21558 RVA: 0x0012A8B8 File Offset: 0x00128AB8
		internal ObjRef ObjectRef
		{
			[SecurityCritical]
			get
			{
				return (ObjRef)this._objRef;
			}
		}

		// Token: 0x06005437 RID: 21559 RVA: 0x0012A8C5 File Offset: 0x00128AC5
		[SecurityCritical]
		internal ObjRef RaceSetObjRef(ObjRef objRefGiven)
		{
			if (this._objRef == null)
			{
				Interlocked.CompareExchange(ref this._objRef, objRefGiven, null);
			}
			return (ObjRef)this._objRef;
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06005438 RID: 21560 RVA: 0x0012A8E8 File Offset: 0x00128AE8
		internal IMessageSink ChannelSink
		{
			get
			{
				return (IMessageSink)this._channelSink;
			}
		}

		// Token: 0x06005439 RID: 21561 RVA: 0x0012A8F5 File Offset: 0x00128AF5
		internal IMessageSink RaceSetChannelSink(IMessageSink channelSink)
		{
			if (this._channelSink == null)
			{
				Interlocked.CompareExchange(ref this._channelSink, channelSink, null);
			}
			return (IMessageSink)this._channelSink;
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x0600543A RID: 21562 RVA: 0x0012A918 File Offset: 0x00128B18
		internal IMessageSink EnvoyChain
		{
			get
			{
				return (IMessageSink)this._envoyChain;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x0600543B RID: 21563 RVA: 0x0012A925 File Offset: 0x00128B25
		// (set) Token: 0x0600543C RID: 21564 RVA: 0x0012A92D File Offset: 0x00128B2D
		internal Lease Lease
		{
			get
			{
				return this._lease;
			}
			set
			{
				this._lease = value;
			}
		}

		// Token: 0x0600543D RID: 21565 RVA: 0x0012A936 File Offset: 0x00128B36
		internal IMessageSink RaceSetEnvoyChain(IMessageSink envoyChain)
		{
			if (this._envoyChain == null)
			{
				Interlocked.CompareExchange(ref this._envoyChain, envoyChain, null);
			}
			return (IMessageSink)this._envoyChain;
		}

		// Token: 0x0600543E RID: 21566 RVA: 0x0012A959 File Offset: 0x00128B59
		internal void SetOrCreateURI(string uri)
		{
			this.SetOrCreateURI(uri, false);
		}

		// Token: 0x0600543F RID: 21567 RVA: 0x0012A964 File Offset: 0x00128B64
		internal void SetOrCreateURI(string uri, bool bIdCtor)
		{
			if (!bIdCtor && this._ObjURI != null)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SetObjectUriForMarshal__UriExists"));
			}
			if (uri == null)
			{
				string text = Convert.ToBase64String(Identity.GetRandomBytes());
				this._ObjURI = string.Concat(new string[]
				{
					Identity.IDGuidString,
					text.Replace('/', '_'),
					"_",
					Identity.GetNextSeqNum().ToString(CultureInfo.InvariantCulture.NumberFormat),
					".rem"
				}).ToLower(CultureInfo.InvariantCulture);
				return;
			}
			if (this is ServerIdentity)
			{
				this._ObjURI = Identity.IDGuidString + uri;
				return;
			}
			this._ObjURI = uri;
		}

		// Token: 0x06005440 RID: 21568 RVA: 0x0012AA18 File Offset: 0x00128C18
		internal static string GetNewLogicalCallID()
		{
			return Identity.IDGuidString + Identity.GetNextSeqNum().ToString();
		}

		// Token: 0x06005441 RID: 21569 RVA: 0x0012AA3C File Offset: 0x00128C3C
		[SecurityCritical]
		[Conditional("_DEBUG")]
		internal virtual void AssertValid()
		{
			if (this.URI != null)
			{
				Identity identity = IdentityHolder.ResolveIdentity(this.URI);
			}
		}

		// Token: 0x06005442 RID: 21570 RVA: 0x0012AA60 File Offset: 0x00128C60
		[SecurityCritical]
		internal bool AddProxySideDynamicProperty(IDynamicProperty prop)
		{
			bool result;
			lock (this)
			{
				if (this._dph == null)
				{
					DynamicPropertyHolder dph = new DynamicPropertyHolder();
					lock (this)
					{
						if (this._dph == null)
						{
							this._dph = dph;
						}
					}
				}
				result = this._dph.AddDynamicProperty(prop);
			}
			return result;
		}

		// Token: 0x06005443 RID: 21571 RVA: 0x0012AAE8 File Offset: 0x00128CE8
		[SecurityCritical]
		internal bool RemoveProxySideDynamicProperty(string name)
		{
			bool result;
			lock (this)
			{
				if (this._dph == null)
				{
					throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_Contexts_NoProperty"), name));
				}
				result = this._dph.RemoveDynamicProperty(name);
			}
			return result;
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06005444 RID: 21572 RVA: 0x0012AB50 File Offset: 0x00128D50
		internal ArrayWithSize ProxySideDynamicSinks
		{
			[SecurityCritical]
			get
			{
				if (this._dph == null)
				{
					return null;
				}
				return this._dph.DynamicSinks;
			}
		}

		// Token: 0x04002687 RID: 9863
		private static string s_originalAppDomainGuid = Guid.NewGuid().ToString().Replace('-', '_');

		// Token: 0x04002688 RID: 9864
		private static string s_configuredAppDomainGuid = null;

		// Token: 0x04002689 RID: 9865
		private static string s_originalAppDomainGuidString = "/" + Identity.s_originalAppDomainGuid.ToLower(CultureInfo.InvariantCulture) + "/";

		// Token: 0x0400268A RID: 9866
		private static string s_configuredAppDomainGuidString = null;

		// Token: 0x0400268B RID: 9867
		private static string s_IDGuidString = "/" + Identity.s_originalAppDomainGuid.ToLower(CultureInfo.InvariantCulture) + "/";

		// Token: 0x0400268C RID: 9868
		private static RNGCryptoServiceProvider s_rng = new RNGCryptoServiceProvider();

		// Token: 0x0400268D RID: 9869
		protected const int IDFLG_DISCONNECTED_FULL = 1;

		// Token: 0x0400268E RID: 9870
		protected const int IDFLG_DISCONNECTED_REM = 2;

		// Token: 0x0400268F RID: 9871
		protected const int IDFLG_IN_IDTABLE = 4;

		// Token: 0x04002690 RID: 9872
		protected const int IDFLG_CONTEXT_BOUND = 16;

		// Token: 0x04002691 RID: 9873
		protected const int IDFLG_WELLKNOWN = 256;

		// Token: 0x04002692 RID: 9874
		protected const int IDFLG_SERVER_SINGLECALL = 512;

		// Token: 0x04002693 RID: 9875
		protected const int IDFLG_SERVER_SINGLETON = 1024;

		// Token: 0x04002694 RID: 9876
		internal int _flags;

		// Token: 0x04002695 RID: 9877
		internal object _tpOrObject;

		// Token: 0x04002696 RID: 9878
		protected string _ObjURI;

		// Token: 0x04002697 RID: 9879
		protected string _URL;

		// Token: 0x04002698 RID: 9880
		internal object _objRef;

		// Token: 0x04002699 RID: 9881
		internal object _channelSink;

		// Token: 0x0400269A RID: 9882
		internal object _envoyChain;

		// Token: 0x0400269B RID: 9883
		internal DynamicPropertyHolder _dph;

		// Token: 0x0400269C RID: 9884
		internal Lease _lease;

		// Token: 0x0400269D RID: 9885
		private volatile bool _initializing;
	}
}
