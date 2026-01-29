using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200074C RID: 1868
	[ComVisible(true)]
	public sealed class BinaryFormatter : IRemotingFormatter, IFormatter
	{
		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x0600520E RID: 21006 RVA: 0x0011F4D4 File Offset: 0x0011D6D4
		// (set) Token: 0x0600520F RID: 21007 RVA: 0x0011F4DC File Offset: 0x0011D6DC
		public FormatterTypeStyle TypeFormat
		{
			get
			{
				return this.m_typeFormat;
			}
			set
			{
				this.m_typeFormat = value;
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06005210 RID: 21008 RVA: 0x0011F4E5 File Offset: 0x0011D6E5
		// (set) Token: 0x06005211 RID: 21009 RVA: 0x0011F4ED File Offset: 0x0011D6ED
		public FormatterAssemblyStyle AssemblyFormat
		{
			get
			{
				return this.m_assemblyFormat;
			}
			set
			{
				this.m_assemblyFormat = value;
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06005212 RID: 21010 RVA: 0x0011F4F6 File Offset: 0x0011D6F6
		// (set) Token: 0x06005213 RID: 21011 RVA: 0x0011F4FE File Offset: 0x0011D6FE
		public TypeFilterLevel FilterLevel
		{
			get
			{
				return this.m_securityLevel;
			}
			set
			{
				this.m_securityLevel = value;
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06005214 RID: 21012 RVA: 0x0011F507 File Offset: 0x0011D707
		// (set) Token: 0x06005215 RID: 21013 RVA: 0x0011F50F File Offset: 0x0011D70F
		public ISurrogateSelector SurrogateSelector
		{
			get
			{
				return this.m_surrogates;
			}
			set
			{
				this.m_surrogates = value;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06005216 RID: 21014 RVA: 0x0011F518 File Offset: 0x0011D718
		// (set) Token: 0x06005217 RID: 21015 RVA: 0x0011F520 File Offset: 0x0011D720
		public SerializationBinder Binder
		{
			get
			{
				return this.m_binder;
			}
			set
			{
				this.m_binder = value;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06005218 RID: 21016 RVA: 0x0011F529 File Offset: 0x0011D729
		// (set) Token: 0x06005219 RID: 21017 RVA: 0x0011F531 File Offset: 0x0011D731
		public StreamingContext Context
		{
			get
			{
				return this.m_context;
			}
			set
			{
				this.m_context = value;
			}
		}

		// Token: 0x0600521A RID: 21018 RVA: 0x0011F53A File Offset: 0x0011D73A
		public BinaryFormatter()
		{
			this.m_surrogates = null;
			this.m_context = new StreamingContext(StreamingContextStates.All);
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x0011F567 File Offset: 0x0011D767
		public BinaryFormatter(ISurrogateSelector selector, StreamingContext context)
		{
			this.m_surrogates = selector;
			this.m_context = context;
		}

		// Token: 0x0600521C RID: 21020 RVA: 0x0011F58B File Offset: 0x0011D78B
		public object Deserialize(Stream serializationStream)
		{
			return this.Deserialize(serializationStream, null);
		}

		// Token: 0x0600521D RID: 21021 RVA: 0x0011F595 File Offset: 0x0011D795
		[SecurityCritical]
		internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck)
		{
			return this.Deserialize(serializationStream, handler, fCheck, null);
		}

		// Token: 0x0600521E RID: 21022 RVA: 0x0011F5A1 File Offset: 0x0011D7A1
		[SecuritySafeCritical]
		public object Deserialize(Stream serializationStream, HeaderHandler handler)
		{
			return this.Deserialize(serializationStream, handler, true);
		}

		// Token: 0x0600521F RID: 21023 RVA: 0x0011F5AC File Offset: 0x0011D7AC
		[SecuritySafeCritical]
		public object DeserializeMethodResponse(Stream serializationStream, HeaderHandler handler, IMethodCallMessage methodCallMessage)
		{
			return this.Deserialize(serializationStream, handler, true, methodCallMessage);
		}

		// Token: 0x06005220 RID: 21024 RVA: 0x0011F5B8 File Offset: 0x0011D7B8
		[SecurityCritical]
		[ComVisible(false)]
		public object UnsafeDeserialize(Stream serializationStream, HeaderHandler handler)
		{
			return this.Deserialize(serializationStream, handler, false);
		}

		// Token: 0x06005221 RID: 21025 RVA: 0x0011F5C3 File Offset: 0x0011D7C3
		[SecurityCritical]
		[ComVisible(false)]
		public object UnsafeDeserializeMethodResponse(Stream serializationStream, HeaderHandler handler, IMethodCallMessage methodCallMessage)
		{
			return this.Deserialize(serializationStream, handler, false, methodCallMessage);
		}

		// Token: 0x06005222 RID: 21026 RVA: 0x0011F5CF File Offset: 0x0011D7CF
		[SecurityCritical]
		internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck, IMethodCallMessage methodCallMessage)
		{
			return this.Deserialize(serializationStream, handler, fCheck, false, methodCallMessage);
		}

		// Token: 0x06005223 RID: 21027 RVA: 0x0011F5E0 File Offset: 0x0011D7E0
		[SecurityCritical]
		internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck, bool isCrossAppDomain, IMethodCallMessage methodCallMessage)
		{
			if (serializationStream == null)
			{
				throw new ArgumentNullException("serializationStream", Environment.GetResourceString("ArgumentNull_WithParamName", new object[]
				{
					serializationStream
				}));
			}
			if (serializationStream.CanSeek && serializationStream.Length == 0L)
			{
				throw new SerializationException(Environment.GetResourceString("Serialization_Stream"));
			}
			InternalFE internalFE = new InternalFE();
			internalFE.FEtypeFormat = this.m_typeFormat;
			internalFE.FEserializerTypeEnum = InternalSerializerTypeE.Binary;
			internalFE.FEassemblyFormat = this.m_assemblyFormat;
			internalFE.FEsecurityLevel = this.m_securityLevel;
			ObjectReader objectReader = new ObjectReader(serializationStream, this.m_surrogates, this.m_context, internalFE, this.m_binder);
			objectReader.crossAppDomainArray = this.m_crossAppDomainArray;
			return objectReader.Deserialize(handler, new __BinaryParser(serializationStream, objectReader), fCheck, isCrossAppDomain, methodCallMessage);
		}

		// Token: 0x06005224 RID: 21028 RVA: 0x0011F699 File Offset: 0x0011D899
		public void Serialize(Stream serializationStream, object graph)
		{
			this.Serialize(serializationStream, graph, null);
		}

		// Token: 0x06005225 RID: 21029 RVA: 0x0011F6A4 File Offset: 0x0011D8A4
		[SecuritySafeCritical]
		public void Serialize(Stream serializationStream, object graph, Header[] headers)
		{
			this.Serialize(serializationStream, graph, headers, true);
		}

		// Token: 0x06005226 RID: 21030 RVA: 0x0011F6B0 File Offset: 0x0011D8B0
		[SecurityCritical]
		internal void Serialize(Stream serializationStream, object graph, Header[] headers, bool fCheck)
		{
			if (serializationStream == null)
			{
				throw new ArgumentNullException("serializationStream", Environment.GetResourceString("ArgumentNull_WithParamName", new object[]
				{
					serializationStream
				}));
			}
			InternalFE internalFE = new InternalFE();
			internalFE.FEtypeFormat = this.m_typeFormat;
			internalFE.FEserializerTypeEnum = InternalSerializerTypeE.Binary;
			internalFE.FEassemblyFormat = this.m_assemblyFormat;
			ObjectWriter objectWriter = new ObjectWriter(this.m_surrogates, this.m_context, internalFE, this.m_binder);
			__BinaryWriter serWriter = new __BinaryWriter(serializationStream, objectWriter, this.m_typeFormat);
			objectWriter.Serialize(graph, headers, serWriter, fCheck);
			this.m_crossAppDomainArray = objectWriter.crossAppDomainArray;
		}

		// Token: 0x06005227 RID: 21031 RVA: 0x0011F744 File Offset: 0x0011D944
		internal static TypeInformation GetTypeInformation(Type type)
		{
			if (AppContextSwitches.UseConcurrentFormatterTypeCache)
			{
				return BinaryFormatter.concurrentTypeNameCache.Value.GetOrAdd(type, delegate(Type t)
				{
					bool hasTypeForwardedFrom2;
					string clrAssemblyName2 = FormatterServices.GetClrAssemblyName(t, out hasTypeForwardedFrom2);
					return new TypeInformation(FormatterServices.GetClrTypeFullName(t), clrAssemblyName2, hasTypeForwardedFrom2);
				});
			}
			Dictionary<Type, TypeInformation> obj = BinaryFormatter.typeNameCache;
			TypeInformation result;
			lock (obj)
			{
				TypeInformation typeInformation = null;
				if (!BinaryFormatter.typeNameCache.TryGetValue(type, out typeInformation))
				{
					bool hasTypeForwardedFrom;
					string clrAssemblyName = FormatterServices.GetClrAssemblyName(type, out hasTypeForwardedFrom);
					typeInformation = new TypeInformation(FormatterServices.GetClrTypeFullName(type), clrAssemblyName, hasTypeForwardedFrom);
					BinaryFormatter.typeNameCache.Add(type, typeInformation);
				}
				result = typeInformation;
			}
			return result;
		}

		// Token: 0x040024BF RID: 9407
		internal ISurrogateSelector m_surrogates;

		// Token: 0x040024C0 RID: 9408
		internal StreamingContext m_context;

		// Token: 0x040024C1 RID: 9409
		internal SerializationBinder m_binder;

		// Token: 0x040024C2 RID: 9410
		internal FormatterTypeStyle m_typeFormat = FormatterTypeStyle.TypesAlways;

		// Token: 0x040024C3 RID: 9411
		internal FormatterAssemblyStyle m_assemblyFormat;

		// Token: 0x040024C4 RID: 9412
		internal TypeFilterLevel m_securityLevel = TypeFilterLevel.Full;

		// Token: 0x040024C5 RID: 9413
		internal object[] m_crossAppDomainArray;

		// Token: 0x040024C6 RID: 9414
		private static Dictionary<Type, TypeInformation> typeNameCache = new Dictionary<Type, TypeInformation>();

		// Token: 0x040024C7 RID: 9415
		private static Lazy<ConcurrentDictionary<Type, TypeInformation>> concurrentTypeNameCache = new Lazy<ConcurrentDictionary<Type, TypeInformation>>(() => new ConcurrentDictionary<Type, TypeInformation>());
	}
}
