using System.Collections.Generic;
using Newtonsoft.Json.Linq;

public interface ISaveableArmsItem
{
	Dictionary<string, object> OnSave();

	void OnLoad(JToken token);
}
