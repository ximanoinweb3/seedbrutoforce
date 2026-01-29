using System;
using System.Collections;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x02000729 RID: 1833
	public sealed class SerializationObjectManager
	{
		// Token: 0x060051B3 RID: 20915 RVA: 0x0011E86E File Offset: 0x0011CA6E
		public SerializationObjectManager(StreamingContext context)
		{
			this.m_context = context;
			this.m_objectSeenTable = new Hashtable();
		}

		// Token: 0x060051B4 RID: 20916 RVA: 0x0011E894 File Offset: 0x0011CA94
		[SecurityCritical]
		public void RegisterObject(object obj)
		{
			SerializationEvents serializationEventsForType = SerializationEventsCache.GetSerializationEventsForType(obj.GetType());
			if (serializationEventsForType.HasOnSerializingEvents && this.m_objectSeenTable[obj] == null)
			{
				this.m_objectSeenTable[obj] = true;
				serializationEventsForType.InvokeOnSerializing(obj, this.m_context);
				this.AddOnSerialized(obj);
			}
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x0011E8E9 File Offset: 0x0011CAE9
		public void RaiseOnSerializedEvent()
		{
			if (this.m_onSerializedHandler != null)
			{
				this.m_onSerializedHandler(this.m_context);
			}
		}

		// Token: 0x060051B6 RID: 20918 RVA: 0x0011E904 File Offset: 0x0011CB04
		[SecuritySafeCritical]
		private void AddOnSerialized(object obj)
		{
			SerializationEvents serializationEventsForType = SerializationEventsCache.GetSerializationEventsForType(obj.GetType());
			this.m_onSerializedHandler = serializationEventsForType.AddOnSerialized(obj, this.m_onSerializedHandler);
		}

		// Token: 0x04002402 RID: 9218
		private Hashtable m_objectSeenTable = new Hashtable();

		// Token: 0x04002403 RID: 9219
		private SerializationEventHandler m_onSerializedHandler;

		// Token: 0x04002404 RID: 9220
		private StreamingContext m_context;
	}
}
