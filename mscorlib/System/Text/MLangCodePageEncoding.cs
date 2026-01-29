using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Text
{
	// Token: 0x02000A4C RID: 2636
	[Serializable]
	internal sealed class MLangCodePageEncoding : ISerializable, IObjectReference
	{
		// Token: 0x0600678A RID: 26506 RVA: 0x0015D650 File Offset: 0x0015B850
		internal MLangCodePageEncoding(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_codePage = (int)info.GetValue("m_codePage", typeof(int));
			try
			{
				this.m_isReadOnly = (bool)info.GetValue("m_isReadOnly", typeof(bool));
				this.encoderFallback = (EncoderFallback)info.GetValue("encoderFallback", typeof(EncoderFallback));
				this.decoderFallback = (DecoderFallback)info.GetValue("decoderFallback", typeof(DecoderFallback));
			}
			catch (SerializationException)
			{
				this.m_deserializedFromEverett = true;
				this.m_isReadOnly = true;
			}
		}

		// Token: 0x0600678B RID: 26507 RVA: 0x0015D714 File Offset: 0x0015B914
		[SecurityCritical]
		public object GetRealObject(StreamingContext context)
		{
			this.realEncoding = Encoding.GetEncoding(this.m_codePage);
			if (!this.m_deserializedFromEverett && !this.m_isReadOnly)
			{
				this.realEncoding = (Encoding)this.realEncoding.Clone();
				this.realEncoding.EncoderFallback = this.encoderFallback;
				this.realEncoding.DecoderFallback = this.decoderFallback;
			}
			return this.realEncoding;
		}

		// Token: 0x0600678C RID: 26508 RVA: 0x0015D780 File Offset: 0x0015B980
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new ArgumentException(Environment.GetResourceString("Arg_ExecutionEngineException"));
		}

		// Token: 0x04002E1B RID: 11803
		[NonSerialized]
		private int m_codePage;

		// Token: 0x04002E1C RID: 11804
		[NonSerialized]
		private bool m_isReadOnly;

		// Token: 0x04002E1D RID: 11805
		[NonSerialized]
		private bool m_deserializedFromEverett;

		// Token: 0x04002E1E RID: 11806
		[NonSerialized]
		private EncoderFallback encoderFallback;

		// Token: 0x04002E1F RID: 11807
		[NonSerialized]
		private DecoderFallback decoderFallback;

		// Token: 0x04002E20 RID: 11808
		[NonSerialized]
		private Encoding realEncoding;

		// Token: 0x02000C7E RID: 3198
		[Serializable]
		internal sealed class MLangEncoder : ISerializable, IObjectReference
		{
			// Token: 0x06007052 RID: 28754 RVA: 0x00181D40 File Offset: 0x0017FF40
			internal MLangEncoder(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				this.realEncoding = (Encoding)info.GetValue("m_encoding", typeof(Encoding));
			}

			// Token: 0x06007053 RID: 28755 RVA: 0x00181D76 File Offset: 0x0017FF76
			[SecurityCritical]
			public object GetRealObject(StreamingContext context)
			{
				return this.realEncoding.GetEncoder();
			}

			// Token: 0x06007054 RID: 28756 RVA: 0x00181D83 File Offset: 0x0017FF83
			[SecurityCritical]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_ExecutionEngineException"));
			}

			// Token: 0x040037D0 RID: 14288
			[NonSerialized]
			private Encoding realEncoding;
		}

		// Token: 0x02000C7F RID: 3199
		[Serializable]
		internal sealed class MLangDecoder : ISerializable, IObjectReference
		{
			// Token: 0x06007055 RID: 28757 RVA: 0x00181D94 File Offset: 0x0017FF94
			internal MLangDecoder(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				this.realEncoding = (Encoding)info.GetValue("m_encoding", typeof(Encoding));
			}

			// Token: 0x06007056 RID: 28758 RVA: 0x00181DCA File Offset: 0x0017FFCA
			[SecurityCritical]
			public object GetRealObject(StreamingContext context)
			{
				return this.realEncoding.GetDecoder();
			}

			// Token: 0x06007057 RID: 28759 RVA: 0x00181DD7 File Offset: 0x0017FFD7
			[SecurityCritical]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_ExecutionEngineException"));
			}

			// Token: 0x040037D1 RID: 14289
			[NonSerialized]
			private Encoding realEncoding;
		}
	}
}
