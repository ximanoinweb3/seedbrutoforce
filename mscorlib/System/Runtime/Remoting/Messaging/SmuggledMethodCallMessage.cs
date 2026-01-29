using System;
using System.Collections;
using System.IO;
using System.Runtime.Remoting.Channels;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200084A RID: 2122
	internal class SmuggledMethodCallMessage : MessageSmuggler
	{
		// Token: 0x06005B09 RID: 23305 RVA: 0x0013E7C8 File Offset: 0x0013C9C8
		[SecurityCritical]
		internal static SmuggledMethodCallMessage SmuggleIfPossible(IMessage msg)
		{
			IMethodCallMessage methodCallMessage = msg as IMethodCallMessage;
			if (methodCallMessage == null)
			{
				return null;
			}
			return new SmuggledMethodCallMessage(methodCallMessage);
		}

		// Token: 0x06005B0A RID: 23306 RVA: 0x0013E7E7 File Offset: 0x0013C9E7
		private SmuggledMethodCallMessage()
		{
		}

		// Token: 0x06005B0B RID: 23307 RVA: 0x0013E7F0 File Offset: 0x0013C9F0
		[SecurityCritical]
		private SmuggledMethodCallMessage(IMethodCallMessage mcm)
		{
			this._uri = mcm.Uri;
			this._methodName = mcm.MethodName;
			this._typeName = mcm.TypeName;
			ArrayList arrayList = null;
			IInternalMessage internalMessage = mcm as IInternalMessage;
			if (internalMessage == null || internalMessage.HasProperties())
			{
				this._propertyCount = MessageSmuggler.StoreUserPropertiesForMethodMessage(mcm, ref arrayList);
			}
			if (mcm.MethodBase.IsGenericMethod)
			{
				Type[] genericArguments = mcm.MethodBase.GetGenericArguments();
				if (genericArguments != null && genericArguments.Length != 0)
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					this._instantiation = new MessageSmuggler.SerializedArg(arrayList.Count);
					arrayList.Add(genericArguments);
				}
			}
			if (RemotingServices.IsMethodOverloaded(mcm))
			{
				if (arrayList == null)
				{
					arrayList = new ArrayList();
				}
				this._methodSignature = new MessageSmuggler.SerializedArg(arrayList.Count);
				arrayList.Add(mcm.MethodSignature);
			}
			LogicalCallContext logicalCallContext = mcm.LogicalCallContext;
			if (logicalCallContext == null)
			{
				this._callContext = null;
			}
			else if (logicalCallContext.HasInfo)
			{
				if (arrayList == null)
				{
					arrayList = new ArrayList();
				}
				this._callContext = new MessageSmuggler.SerializedArg(arrayList.Count);
				arrayList.Add(logicalCallContext);
			}
			else
			{
				this._callContext = logicalCallContext.RemotingData.LogicalCallID;
			}
			this._args = MessageSmuggler.FixupArgs(mcm.Args, ref arrayList);
			if (arrayList != null)
			{
				MemoryStream memoryStream = CrossAppDomainSerializer.SerializeMessageParts(arrayList);
				this._serializedArgs = memoryStream.GetBuffer();
			}
		}

		// Token: 0x06005B0C RID: 23308 RVA: 0x0013E938 File Offset: 0x0013CB38
		[SecurityCritical]
		internal ArrayList FixupForNewAppDomain()
		{
			ArrayList result = null;
			if (this._serializedArgs != null)
			{
				result = CrossAppDomainSerializer.DeserializeMessageParts(new MemoryStream(this._serializedArgs));
				this._serializedArgs = null;
			}
			return result;
		}

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06005B0D RID: 23309 RVA: 0x0013E968 File Offset: 0x0013CB68
		internal string Uri
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06005B0E RID: 23310 RVA: 0x0013E970 File Offset: 0x0013CB70
		internal string MethodName
		{
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06005B0F RID: 23311 RVA: 0x0013E978 File Offset: 0x0013CB78
		internal string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x06005B10 RID: 23312 RVA: 0x0013E980 File Offset: 0x0013CB80
		internal Type[] GetInstantiation(ArrayList deserializedArgs)
		{
			if (this._instantiation != null)
			{
				return (Type[])deserializedArgs[this._instantiation.Index];
			}
			return null;
		}

		// Token: 0x06005B11 RID: 23313 RVA: 0x0013E9A2 File Offset: 0x0013CBA2
		internal object[] GetMethodSignature(ArrayList deserializedArgs)
		{
			if (this._methodSignature != null)
			{
				return (object[])deserializedArgs[this._methodSignature.Index];
			}
			return null;
		}

		// Token: 0x06005B12 RID: 23314 RVA: 0x0013E9C4 File Offset: 0x0013CBC4
		[SecurityCritical]
		internal object[] GetArgs(ArrayList deserializedArgs)
		{
			return MessageSmuggler.UndoFixupArgs(this._args, deserializedArgs);
		}

		// Token: 0x06005B13 RID: 23315 RVA: 0x0013E9D4 File Offset: 0x0013CBD4
		[SecurityCritical]
		internal LogicalCallContext GetCallContext(ArrayList deserializedArgs)
		{
			if (this._callContext == null)
			{
				return null;
			}
			if (this._callContext is string)
			{
				return new LogicalCallContext
				{
					RemotingData = 
					{
						LogicalCallID = (string)this._callContext
					}
				};
			}
			return (LogicalCallContext)deserializedArgs[((MessageSmuggler.SerializedArg)this._callContext).Index];
		}

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06005B14 RID: 23316 RVA: 0x0013EA31 File Offset: 0x0013CC31
		internal int MessagePropertyCount
		{
			get
			{
				return this._propertyCount;
			}
		}

		// Token: 0x06005B15 RID: 23317 RVA: 0x0013EA3C File Offset: 0x0013CC3C
		internal void PopulateMessageProperties(IDictionary dict, ArrayList deserializedArgs)
		{
			for (int i = 0; i < this._propertyCount; i++)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)deserializedArgs[i];
				dict[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x040028E4 RID: 10468
		private string _uri;

		// Token: 0x040028E5 RID: 10469
		private string _methodName;

		// Token: 0x040028E6 RID: 10470
		private string _typeName;

		// Token: 0x040028E7 RID: 10471
		private object[] _args;

		// Token: 0x040028E8 RID: 10472
		private byte[] _serializedArgs;

		// Token: 0x040028E9 RID: 10473
		private MessageSmuggler.SerializedArg _methodSignature;

		// Token: 0x040028EA RID: 10474
		private MessageSmuggler.SerializedArg _instantiation;

		// Token: 0x040028EB RID: 10475
		private object _callContext;

		// Token: 0x040028EC RID: 10476
		private int _propertyCount;
	}
}
