using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x02000705 RID: 1797
	[ComVisible(true)]
	public interface IFormatter
	{
		// Token: 0x0600507E RID: 20606
		object Deserialize(Stream serializationStream);

		// Token: 0x0600507F RID: 20607
		void Serialize(Stream serializationStream, object graph);

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06005080 RID: 20608
		// (set) Token: 0x06005081 RID: 20609
		ISurrogateSelector SurrogateSelector { get; set; }

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06005082 RID: 20610
		// (set) Token: 0x06005083 RID: 20611
		SerializationBinder Binder { get; set; }

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06005084 RID: 20612
		// (set) Token: 0x06005085 RID: 20613
		StreamingContext Context { get; set; }
	}
}
