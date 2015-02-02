using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web.Security;
using System.Web.UI;
using SDG.Componentes;

namespace SDG.Web.UI;

public class CompressedPage : Page
{
	protected override object LoadPageStateFromPersistenceMedium()
	{
		Type type = Type.GetType("Mono.Runtime");
		if (type != null)
		{
			string text = base.Request.Form["__VC"];
			if (!string.IsNullOrEmpty(text))
			{
				using (MemoryStream memoryStream = new MemoryStream(Serializar.Decompress(MachineKey.Decode(text, MachineKeyProtection.All))))
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					object result = binaryFormatter.Deserialize(memoryStream);
					memoryStream.Close();
					return result;
				}
			}
			return null;
		}
		PageStatePersister.Load();
		string s = PageStatePersister.ViewState.ToString();
		byte[] inArray = Serializar.Decompress(Convert.FromBase64String(s));
		string input = Convert.ToBase64String(inArray);
		object y = new LosFormatter().Deserialize(input);
		return new Pair(PageStatePersister.ControlState, y);
	}

	protected override void SavePageStateToPersistenceMedium(object state)
	{
		Type type = Type.GetType("Mono.Runtime");
		if (type != null)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, state);
			memoryStream.Flush();
			memoryStream.Position = 0L;
			base.ClientScript.RegisterHiddenField("__VC", MachineKey.Encode(Serializar.Compress(memoryStream.ToArray()), MachineKeyProtection.All));
			return;
		}
		object value = state;
		if (state is Pair pair)
		{
			PageStatePersister.ControlState = pair.First;
			value = pair.Second;
		}
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			new LosFormatter().Serialize(stringWriter, value);
			string s = stringWriter.ToString();
			byte[] inArray = Serializar.Compress(Convert.FromBase64String(s));
			PageStatePersister.ViewState = Convert.ToBase64String(inArray);
		}
		PageStatePersister.Save();
	}
}
