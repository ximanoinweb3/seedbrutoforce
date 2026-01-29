using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x0200071B RID: 1819
	[CLSCompliant(false)]
	[ComVisible(true)]
	[Serializable]
	public abstract class Formatter : IFormatter
	{
		// Token: 0x06005114 RID: 20756 RVA: 0x0011C211 File Offset: 0x0011A411
		protected Formatter()
		{
			this.m_objectQueue = new Queue();
			this.m_idGenerator = new ObjectIDGenerator();
		}

		// Token: 0x06005115 RID: 20757
		public abstract object Deserialize(Stream serializationStream);

		// Token: 0x06005116 RID: 20758 RVA: 0x0011C230 File Offset: 0x0011A430
		protected virtual object GetNext(out long objID)
		{
			if (this.m_objectQueue.Count == 0)
			{
				objID = 0L;
				return null;
			}
			object obj = this.m_objectQueue.Dequeue();
			bool flag;
			objID = this.m_idGenerator.HasId(obj, out flag);
			if (flag)
			{
				throw new SerializationException(Environment.GetResourceString("Serialization_NoID"));
			}
			return obj;
		}

		// Token: 0x06005117 RID: 20759 RVA: 0x0011C280 File Offset: 0x0011A480
		protected virtual long Schedule(object obj)
		{
			if (obj == null)
			{
				return 0L;
			}
			bool flag;
			long id = this.m_idGenerator.GetId(obj, out flag);
			if (flag)
			{
				this.m_objectQueue.Enqueue(obj);
			}
			return id;
		}

		// Token: 0x06005118 RID: 20760
		public abstract void Serialize(Stream serializationStream, object graph);

		// Token: 0x06005119 RID: 20761
		protected abstract void WriteArray(object obj, string name, Type memberType);

		// Token: 0x0600511A RID: 20762
		protected abstract void WriteBoolean(bool val, string name);

		// Token: 0x0600511B RID: 20763
		protected abstract void WriteByte(byte val, string name);

		// Token: 0x0600511C RID: 20764
		protected abstract void WriteChar(char val, string name);

		// Token: 0x0600511D RID: 20765
		protected abstract void WriteDateTime(DateTime val, string name);

		// Token: 0x0600511E RID: 20766
		protected abstract void WriteDecimal(decimal val, string name);

		// Token: 0x0600511F RID: 20767
		protected abstract void WriteDouble(double val, string name);

		// Token: 0x06005120 RID: 20768
		protected abstract void WriteInt16(short val, string name);

		// Token: 0x06005121 RID: 20769
		protected abstract void WriteInt32(int val, string name);

		// Token: 0x06005122 RID: 20770
		protected abstract void WriteInt64(long val, string name);

		// Token: 0x06005123 RID: 20771
		protected abstract void WriteObjectRef(object obj, string name, Type memberType);

		// Token: 0x06005124 RID: 20772 RVA: 0x0011C2B4 File Offset: 0x0011A4B4
		protected virtual void WriteMember(string memberName, object data)
		{
			if (data == null)
			{
				this.WriteObjectRef(data, memberName, typeof(object));
				return;
			}
			Type type = data.GetType();
			if (type == typeof(bool))
			{
				this.WriteBoolean(Convert.ToBoolean(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(char))
			{
				this.WriteChar(Convert.ToChar(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(sbyte))
			{
				this.WriteSByte(Convert.ToSByte(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(byte))
			{
				this.WriteByte(Convert.ToByte(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(short))
			{
				this.WriteInt16(Convert.ToInt16(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(int))
			{
				this.WriteInt32(Convert.ToInt32(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(long))
			{
				this.WriteInt64(Convert.ToInt64(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(float))
			{
				this.WriteSingle(Convert.ToSingle(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(double))
			{
				this.WriteDouble(Convert.ToDouble(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(DateTime))
			{
				this.WriteDateTime(Convert.ToDateTime(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(decimal))
			{
				this.WriteDecimal(Convert.ToDecimal(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(ushort))
			{
				this.WriteUInt16(Convert.ToUInt16(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(uint))
			{
				this.WriteUInt32(Convert.ToUInt32(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(ulong))
			{
				this.WriteUInt64(Convert.ToUInt64(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type.IsArray)
			{
				this.WriteArray(data, memberName, type);
				return;
			}
			if (type.IsValueType)
			{
				this.WriteValueType(data, memberName, type);
				return;
			}
			this.WriteObjectRef(data, memberName, type);
		}

		// Token: 0x06005125 RID: 20773
		[CLSCompliant(false)]
		protected abstract void WriteSByte(sbyte val, string name);

		// Token: 0x06005126 RID: 20774
		protected abstract void WriteSingle(float val, string name);

		// Token: 0x06005127 RID: 20775
		protected abstract void WriteTimeSpan(TimeSpan val, string name);

		// Token: 0x06005128 RID: 20776
		[CLSCompliant(false)]
		protected abstract void WriteUInt16(ushort val, string name);

		// Token: 0x06005129 RID: 20777
		[CLSCompliant(false)]
		protected abstract void WriteUInt32(uint val, string name);

		// Token: 0x0600512A RID: 20778
		[CLSCompliant(false)]
		protected abstract void WriteUInt64(ulong val, string name);

		// Token: 0x0600512B RID: 20779
		protected abstract void WriteValueType(object obj, string name, Type memberType);

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x0600512C RID: 20780
		// (set) Token: 0x0600512D RID: 20781
		public abstract ISurrogateSelector SurrogateSelector { get; set; }

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x0600512E RID: 20782
		// (set) Token: 0x0600512F RID: 20783
		public abstract SerializationBinder Binder { get; set; }

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06005130 RID: 20784
		// (set) Token: 0x06005131 RID: 20785
		public abstract StreamingContext Context { get; set; }

		// Token: 0x040023B2 RID: 9138
		protected ObjectIDGenerator m_idGenerator;

		// Token: 0x040023B3 RID: 9139
		protected Queue m_objectQueue;
	}
}
