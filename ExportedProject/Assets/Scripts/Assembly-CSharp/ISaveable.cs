using System.Collections.Generic;
using Newtonsoft.Json.Linq;

public interface ISaveable
{
	Dictionary<string, object> OnSave();

	void OnLoad(JToken token);
}
